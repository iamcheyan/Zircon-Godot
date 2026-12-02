using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Godot;
using Library;
using C = Library.Network.ClientPackets;
using ZirconClient.Controls;

namespace ZirconClient.Scripts;

/// <summary>
/// 全量 NPC 实机巡检（<c>--npc-audit</c>）。
///
/// 目的：一条通道就能回答「230 个 NPC 里哪些真的能用」。做法是逐条读
/// <c>tools/npc_audit_manifest.json</c>，对每个 NPC：
///   1. 用游戏内聊天发 <c>@move &lt;mapFile&gt; &lt;x&gt; &lt;y-2&gt;</c> 把角色传送到它面前（Admin GM 命令，
///      必要时退回 y-3 / y+2 / x±2，坐标到位与地图切换都用轮询而不是固定 sleep）；
///   2. 在 <c>_objects</c> 里找 <c>Kind.NPC</c> 且与目标坐标/名字最接近的对象；
///   3. 用与真实鼠标完全相同的代码路径唤起对话：<c>PickObjectAtCellForAudit</c> →
///      <c>MouseObject</c> → <c>_UnhandledInput</c> 左键按下/抬起（与 StartInteractionAudit 同款）；
///   4. 等 <c>S.NPCResponse</c> 让 <c>_npcDialog</c> 显示出来（5s 超时 = no_response）；
///   5. 截图 <c>&lt;out&gt;/shots/&lt;index&gt;_&lt;seq&gt;_p&lt;pageIndex&gt;.png</c>；
///   6. DFS 遍历本页可点链接（深度 &lt;= 4、按页 Index 去重），点击走 NPCTextControl._GuiInput
///      这条真实控件路径；探索兄弟分支时重开对话并重放路径；
///   7. 关闭对话（CloseNPCDialog，等价于点 id=0 的退出链接）后进入下一个 NPC。
///
/// 结果每个 NPC 一行写进 <c>&lt;out&gt;/results.jsonl</c>（写一行立即 flush），失败原因是固定短码：
/// npc_not_found / click_missed / no_response / timeout / link_failed。
/// 注意：大量 NPC 在数据层就没有入口页，这种 no_response 是**预期观察结果**，不是巡检自身的 bug。
/// </summary>
public partial class GameScene
{
    private const int NpcAuditMaxDepth = 4;
    private const double NpcAuditTeleportBudgetMs = 45000.0;   // 整环 24 个落点，每个最多等 8s
    private const double NpcAuditResponseTimeoutMs = 5000.0;

    private bool _npcAuditStarted;

    // ---- 数据模型 -----------------------------------------------------------

    private sealed class NpcAuditEntry
    {
        public int Index;
        public string Name = "";
        public string MapFile = "";
        public string MapDesc = "";
        public int X;
        public int Y;
        public string Category = "";
        public string Mud3File = "";
        public int EntryPage;
        public readonly List<string> Services = new();
    }

    private sealed class NpcAuditPageRecord
    {
        public int Page;
        public List<int> Links = new();
        public string Shot = "";
        public string Type = "";
    }

    private sealed class NpcAuditRecord
    {
        public int Index;
        public string Name = "";
        public string Map = "";
        public int X;
        public int Y;
        public bool Clicked;
        /// <summary>
        /// 位置体检（2026-10-18）：传送到位后由服务端 SafeZoneChanged 下发的"是否在城镇安全区"。
        /// 这是**游戏自己**对"在城里/在野外"的判定，用来核查"该在城里的 NPC 跑到郊区"的反馈。
        /// null = 本次未采到（例如未到位或包未到）。
        /// </summary>
        public bool? InSafeZone;
        public int EntryPage;
        public readonly List<NpcAuditPageRecord> Pages = new();
        public readonly List<string> Errors = new();
        /// <summary>--npc-func-audit 用：本 NPC 上跑过的功能验证用例（为空时 JSONL 不输出 func 字段）。</summary>
        public readonly List<NpcFuncCaseResult> Cases = new();
        public readonly List<object> Edges = new();
        /// <summary>本记录已产出的截图序号（page 记录与断言点截图共用，保证文件名不撞）。</summary>
        public int ShotSeq;
    }

    // ---- 入口 ---------------------------------------------------------------

    /// <summary>由 _Process 在进入游戏且地图就绪后调用一次；启动异步巡检流程。</summary>
    internal void StartNpcAudit() => _ = RunNpcAuditAsync();

    private async Task RunNpcAuditAsync()
    {
        string manifestPath = ResolveNpcAuditPath(AutoLoginArgs.NpcAuditManifest);
        string outDir = ResolveNpcAuditPath(AutoLoginArgs.NpcAuditOut);
        GD.Print($"[NpcAudit] start manifest={manifestPath} out={outDir} cwd={Directory.GetCurrentDirectory()}");

        List<NpcAuditEntry> entries;
        try
        {
            entries = LoadNpcAuditManifest(manifestPath);
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[NpcAudit] manifest 解析失败: {ex.GetType().Name}: {ex.Message}");
            GetTree().Quit();
            return;
        }

        // 同坐标重复登记：整份清单里同一 (地图,x,y) 有多条记录时，游戏里只会实例化一个对象，
        // 其余条目的入口永远点不到（实测 #106/#371 巴尼亚传送石同坐标同脚本）。按**整份清单**
        // 判定（与 --npc-audit-only 分块无关），只保留同坐标里 index 最小的那条，其余跳过。
        var positionOwner = new Dictionary<(string Map, int X, int Y), int>();
        var unreachable = new HashSet<int>();
        foreach (var e in entries.OrderBy(x => x.Index))
        {
            if (AutoLoginArgs.Handheld) break; // Match runtime objects by DB identity, not by coordinates.
            var pos = (Map: e.MapFile ?? "", e.X, e.Y);
            if (positionOwner.TryGetValue(pos, out int first))
            {
                unreachable.Add(e.Index);
                GD.Print($"[NpcAudit] [{e.Index}] {e.Name} 与 #{first} 同坐标 "
                    + $"{pos.Map}({pos.X},{pos.Y})，同一实体只实例化一个 → 本轮跳过");
            }
            else
            {
                positionOwner[pos] = e.Index;
            }
        }

        var only = AutoLoginArgs.NpcAuditOnly();
        if (only.Count > 0)
            entries = entries.Where(x => only.Contains(x.Index)).ToList();
        int limit = AutoLoginArgs.NpcAuditLimit;
        if (limit > 0 && entries.Count > limit)
            entries = entries.Take(limit).ToList();

        if (entries.Count == 0)
        {
            GD.PrintErr($"[NpcAudit] 没有可巡检的 NPC（manifest={manifestPath}, only={only.Count}）");
            GetTree().Quit();
            return;
        }

        Directory.CreateDirectory(outDir);
        string shotsDir = Path.Combine(outDir, "shots");
        Directory.CreateDirectory(shotsDir);
        string resultsPath = Path.Combine(outDir, "results.jsonl");

        // 暖机：刚进游戏时服务端可能还没把会话切到 Game 阶段，此时发 @move 会被**静默忽略**
        // （实测首个 NPC 必超时、后续正常）。这里反复发一条无害的 @move（自己地图上横向 2 格），
        // 直到客户端坐标真的发生变化，才认为命令通道可用。
        await WaitUntilAsync(() => _playerLocation.X > 0 || _playerLocation.Y > 0, 8000.0);
        await WaitSecondsAsync(2.0);
        for (int i = 0; i < 12; i++)
        {
            var info = Globals.MapInfoList?.Binding.FirstOrDefault(m => m.Index == _playerMapIndex);
            if (info == null) { await WaitSecondsAsync(1.0); continue; }
            var before = _playerLocation;
            int tx = Math.Clamp(before.X + 2, 1, 3000);
            SendChat($"@move {info.FileName} {tx} {before.Y}");
            if (await WaitUntilAsync(() => _playerLocation != before, 3000.0))
            {
                GD.Print($"[NpcAudit] 命令通道就绪（{before.X},{before.Y} -> {_playerLocation.X},{_playerLocation.Y}）");
                break;
            }
        }
        await WaitSecondsAsync(1.0);

        int ok = 0, noResponse = 0, notFound = 0, clickMissed = 0, timeout = 0, duplicated = 0;
        // 同坐标重复登记：数据库里同一个位置有两条 NPC 记录时，游戏里只会实例化一个对象，
        // 另一条的入口永远点不到（实测 #106/#371 巴尼亚传送石同坐标同脚本）。
        // 这类不是缺陷，跳过并单独计数，否则全量巡检永远差那么一两条。
        // 每次运行重写 results.jsonl，避免上一轮的旧记录污染统计。
        using (var writer = new StreamWriter(resultsPath, append: false) { AutoFlush = true })
        {
            foreach (var entry in entries)
            {
                NpcAuditRecord rec;
                try
                {
                    if (_net?.Connection?.Connected == false)
                    {
                        GD.PrintErr("[NpcAudit] ABORT 连接已断开（服务端断开/封禁），中止巡检");
                        break;
                    }

                    if (unreachable.Contains(entry.Index))
                    {
                        rec = new NpcAuditRecord
                        {
                            Index = entry.Index, Name = entry.Name, Map = entry.MapFile,
                            X = entry.X, Y = entry.Y, EntryPage = entry.EntryPage,
                        };
                        duplicated++;
                        writer.WriteLine(BuildResultLine(rec));
                        ok++;   // 计为通过（不是缺陷）
                        continue;
                    }

                    rec = await AuditOneNpcAsync(entry, shotsDir);
                }
                catch (Exception ex)
                {
                    rec = new NpcAuditRecord
                    {
                        Index = entry.Index, Name = entry.Name, Map = entry.MapFile,
                        X = entry.X, Y = entry.Y, EntryPage = entry.EntryPage,
                    };
                    rec.Errors.Add("timeout");
                    GD.PrintErr($"[NpcAudit] [{entry.Index}] 巡检异常: {ex.GetType().Name}: {ex.Message}");
                }

                // 写一行立即 flush（AutoFlush），脚本可以边跑边看结果。
                writer.WriteLine(BuildResultLine(rec));

                if (rec.Errors.Contains("npc_not_found")) notFound++;
                else if (rec.Errors.Contains("click_missed")) clickMissed++;
                else if (rec.Errors.Contains("no_response")) noResponse++;
                else if (rec.Errors.Contains("timeout")) timeout++;
                else ok++;

                GD.Print($"[NpcAudit] [{rec.Index}] {rec.Name} pages={rec.Pages.Count} clicked={rec.Clicked} inSafeZone={(rec.InSafeZone.HasValue ? rec.InSafeZone.Value.ToString() : "null")} errors=[{string.Join(",", rec.Errors)}]");
            }
        }

        GD.Print($"[NpcAudit] SUMMARY total={entries.Count} ok={ok} no_response={noResponse} not_found={notFound} click_missed={clickMissed} timeout={timeout} duplicate_skipped={duplicated}");
        GD.Print($"[NpcAudit] results={resultsPath} shots={shotsDir}");

        if (AutoLoginArgs.NpcAuditQuit)
            GetTree().Quit();
    }

    // ---- 单个 NPC -----------------------------------------------------------

    private async Task<NpcAuditRecord> AuditOneNpcAsync(NpcAuditEntry entry, string shotsDir)
    {
        var rec = new NpcAuditRecord
        {
            Index = entry.Index, Name = entry.Name, Map = entry.MapFile,
            X = entry.X, Y = entry.Y, EntryPage = entry.EntryPage,
        };

        if (AutoLoginArgs.Handheld && string.IsNullOrEmpty(entry.MapFile))
        {
            rec.Errors.Add("no_map");
            return rec;
        }

        // 每个 NPC 从「对话已关闭」的干净状态开始，避免上一轮的窗口/页号被误判成本轮响应。
        await EnsureNpcDialogClosedAsync();

        if (!await TeleportToNpcAsync(entry))
        {
            // 偶发失败（首传/刚切图）再给一轮机会
            await WaitSecondsAsync(3.0);
            if (!await TeleportToNpcAsync(entry))
            {
                rec.Errors.Add("timeout");
                GD.PrintErr($"[NpcAudit] [{entry.Index}] 传送未到位 (timeout) "
                            + $"player=({_playerLocation.X},{_playerLocation.Y}) mapIdx={_playerMapIndex} "
                            + $"want={entry.MapFile} ({entry.X},{entry.Y}) dialogVisible={_npcDialog?.Visible == true}");
                return rec;
            }
        }

        // 位置体检（2026-10-18）：@move 是 GM 传送，服务端**不会**重算安全区 → 客户端那个标记是旧的
        // （实测：连已确认正确的比奇/蛇谷主城商店都读成 False，故不能用它下结论）。
        // 必须**真的走一步**触发服务端的安全区判定（与传送门巡检同一手法）再读 SafeZoneChanged 下发的值。
        // 再记录"这一步是否真的走动了"：只有走动成功后的读数才可信；4 个方向都走不动就记 null（不猜）。
        await WaitSecondsAsync(0.3);
        var beforeCell = _playerLocation;
        rec.InSafeZone = null;
        foreach (MirDirection dir in AutoLoginArgs.Handheld ? Array.Empty<MirDirection>() : new[] { MirDirection.Up, MirDirection.Down, MirDirection.Left, MirDirection.Right })
        {
            try { _net?.Connection?.Enqueue(new C.Move { Direction = dir, Distance = 1 }); }
            catch { /* 连接异常由外层处理 */ }
            await WaitSecondsAsync(0.7);
            if (_playerLocation != beforeCell)
            {
                rec.InSafeZone = GameScene.Game?.InSafeZone;   // 走动成功 → 该值已由服务端重算
                break;
            }
        }

        ObjectRenderer npc = FindTargetNpc(entry);
        if (npc == null)
        {
            rec.Errors.Add("npc_not_found");
            GD.PrintErr($"[NpcAudit] [{entry.Index}] 未找到 NPC 对象 (player=({_playerLocation.X},{_playerLocation.Y}))");
            // 自带诊断：列出当前地图上所有 NPC 对象，用来判定"位置不对"还是"整条缺失"（#275 靠此定位）。
            int listed = 0;
            foreach (var ob in _objects.Values)
            {
                if (ob?.Type != ObjectRenderer.Kind.NPC) continue;
                GD.PrintErr($"[NpcAudit]   地图NPC object={ob.ObjectID} info={GetNpcInfo(ob.ObjectID)?.NPCName} "
                    + $"name={ob.DisplayName} cell=({ob.CellX},{ob.CellY})");
                listed++;
            }
            GD.PrintErr($"[NpcAudit]   当前地图 NPC 对象共 {listed} 个 (mapIndex={_playerMapIndex})");
            return rec;
        }

        if (AutoLoginArgs.Handheld && entry.EntryPage <= 0)
        {
            rec.Errors.Add("no_entry");
            return rec;
        }
        await WaitNpcCallReadyAsync();
        int showsBeforeClick = _npcDialog?.PageShowCount ?? 0;
        int mapBeforeEntry = _playerMapIndex;
        var locBeforeEntry = _playerLocation;
        long goldBeforeEntry = CurrentGold();
        bool clicked = await ClickNpcAsync(npc);
        rec.Clicked = clicked;
        if (!clicked)
        {
            rec.Errors.Add("click_missed");
            GD.PrintErr($"[NpcAudit] [{entry.Index}] 点击未触发 NPC 调用 (object={npc.ObjectID})");
            return rec;
        }

        int entryPage = await WaitForPageAsync(npc.ObjectID, NpcAuditResponseTimeoutMs, showsBeforeClick);
        if (entryPage < 0)
        {
            // 入口页本身可能就是"纯动作页"（Say 空 + 动作，例如六面神石的固定目的地传送）：
            // 服务端执行动作后直接关闭对话，不会有 NPCResponse。按副作用判定成功。
            bool actedOnEntry = _playerMapIndex != mapBeforeEntry
                || _playerLocation != locBeforeEntry
                || CurrentGold() != goldBeforeEntry;
            if (actedOnEntry)
            {
                rec.Pages.Add(new NpcAuditPageRecord
                {
                    Page = -1, Links = new List<int>(), Type = "entry_action",
                    Shot = CaptureNpcAuditShot(shotsDir, entry.Index, 0, -1),
                });
                GD.Print($"[NpcAudit] [{entry.Index}] 入口即动作生效"
                         + $"(map {mapBeforeEntry}->{_playerMapIndex}, gold {goldBeforeEntry}->{CurrentGold()})");
                await EnsureNpcDialogClosedAsync();
                return rec;
            }
            rec.Errors.Add("no_response");
            GD.PrintErr($"[NpcAudit] [{entry.Index}] 5s 内无 NPCResponse (object={npc.ObjectID})");
            await EnsureNpcDialogClosedAsync();
            return rec;
        }
        // entryPage 记「实测入口页」——它才是服务端真正发过来的页，也是 pages[0].page；
        // 清单里的 entryPage 只作为期望值，不一致时打到日志（说明数据层重建过页表）。
        if (rec.EntryPage != entryPage)
        {
            if (rec.EntryPage > 0)
                GD.Print($"[NpcAudit] [{entry.Index}] 入口页差异: 清单={rec.EntryPage} 实测={entryPage}");
            rec.EntryPage = entryPage;
        }

        var visited = new HashSet<int> { entryPage };
        await AuditPageAsync(rec, entry, npc, new List<int>(), entryPage, 0, visited, shotsDir);

        await EnsureNpcDialogClosedAsync();
        return rec;
    }

    // ---- 传送 ---------------------------------------------------------------

    /// <summary>
    /// 逐个尝试落点（默认 y-2，然后 y-3 / y+2 / x±2），每个落点等「地图切换 + 玩家坐标到位」，
    /// 总预算 25s。到位后再宽限几秒等 NPC 对象进 _objects。
    /// </summary>
    private async Task<bool> TeleportToNpcAsync(NpcAuditEntry entry)
    {
        // 落点要避开 NPC 自身格与其周围障碍：按距离 1..3 的整环尝试（NPC 常站在不可走格上，
        // 只试 5 个偏移会在城内/屋内大量 timeout）。
        // 落点按「最可能可用」排序：先正下方（NPC 下方通常是空地），再正上方/左右，最后斜角；
        // 预算 45s、每次最多等 8s，所以顺序很关键（实测 (402,358) 可用但排在环的后段就永远轮不到）。
        var offsets = new List<(int dx, int dy)>();
        foreach (var (dx, dy) in new[] { (0, 1), (0, 2), (0, 3), (0, -1), (0, -2), (0, -3),
                                        (1, 0), (2, 0), (-1, 0), (-2, 0),
                                        (1, 1), (-1, 1), (1, -1), (-1, -1),
                                        (2, 1), (-2, 1), (2, -1), (-2, -1),
                                        (1, 2), (-1, 2), (1, -2), (-1, -2) })
            offsets.Add((dx, dy));
        double deadline = Godot.Time.GetTicksMsec() + NpcAuditTeleportBudgetMs;

        foreach (var (dx, dy) in offsets)
        {
            double remaining = deadline - Godot.Time.GetTicksMsec();
            if (remaining <= 500.0) break;

            int tx = entry.X + dx, ty = entry.Y + dy;
            if (tx <= 0 || ty <= 0) continue;

            GD.Print($"[NpcAudit] [{entry.Index}] @move {entry.MapFile} {tx} {ty}");
            SendChat($"@move {entry.MapFile} {tx} {ty}");

            // 同图内传送不会触发 S.MapChanged，客户端的本地玩家坐标更新路径与跨图不同：
            // 这里同时接受「玩家坐标已落到目标格」作为成功条件，否则同图 NPC 会一直判失败。
            if (!await WaitUntilAsync(() => IsPlayerNearNpc(entry) || IsPlayerAt(entry, tx, ty),
                                      Math.Min(AutoLoginArgs.Handheld ? 950.0 : 8000.0, remaining)))
                continue;

            // 坐标已到位：再宽限等地图对象同步（NPC 本身找不到时由调用方记 npc_not_found）。
            double grace = Math.Min(AutoLoginArgs.Handheld ? 850.0 : 4000.0, deadline - Godot.Time.GetTicksMsec());
            if (grace > 0) await WaitUntilAsync(() => FindTargetNpc(entry) != null, grace);
            return true;
        }

        return IsPlayerNearNpc(entry);
    }

    /// <summary>玩家坐标是否已落到指定格（同图传送的到位判定）。</summary>
    private bool IsPlayerAt(NpcAuditEntry entry, int x, int y)
    {
        var info = Globals.MapInfoList?.Binding.FirstOrDefault(m => m.Index == _playerMapIndex);
        if (info == null || !string.Equals(info.FileName, entry.MapFile, StringComparison.OrdinalIgnoreCase))
            return false;
        return Math.Abs(_playerLocation.X - x) <= 1 && Math.Abs(_playerLocation.Y - y) <= 1;
    }

    private bool IsPlayerNearNpc(NpcAuditEntry entry)
    {
        if (_mapView?.Map == null) return false;
        var info = Globals.MapInfoList?.Binding.FirstOrDefault(m => m.Index == _playerMapIndex);
        if (info == null || !string.Equals(info.FileName, entry.MapFile, StringComparison.OrdinalIgnoreCase))
            return false;
        return Math.Abs(_playerLocation.X - entry.X) <= 3 && Math.Abs(_playerLocation.Y - entry.Y) <= 3;
    }

    /// <summary>
    /// 找目标 NPC：坐标最接近的对象，同距离时优先名字与清单一致。
    /// 名字同时比对 NPCInfo.NPCName（库里的原生名）和对象 DisplayName（本地化后的名字），
    /// 清单里的 230 个名字两者之一应当命中。
    /// </summary>
    private ObjectRenderer FindTargetNpc(NpcAuditEntry entry)
    {
        ObjectRenderer best = null;
        int bestScore = int.MaxValue;
        bool hasName = !string.IsNullOrWhiteSpace(entry.Name);
        foreach (var ob in _objects.Values)
        {
            if (ob?.Type != ObjectRenderer.Kind.NPC) continue;
            if (AutoLoginArgs.Handheld && GetNpcInfo(ob.ObjectID)?.Index != entry.Index) continue;
            int distance = Math.Max(Math.Abs(ob.CellX - entry.X), Math.Abs(ob.CellY - entry.Y));
            // 搜索半径：@move 的落点会被服务端修正（目标格不可站时挪到邻近可站格），
            // 半径 6 曾把"其实存在但在别处"的 NPC 误判成 npc_not_found（萨巴克 #279/#374
            // 就是这样）。放宽到 24 格，仍能识别"真不在场"（如刷到 (0,0) 的 #275）。
            if (distance > 24) continue;
            string rawName = GetNpcInfo(ob.ObjectID)?.NPCName ?? "";
            string localName = ob.DisplayName ?? "";
            bool nameMatches = hasName
                && (string.Equals(rawName, entry.Name, StringComparison.Ordinal)
                    || string.Equals(localName, entry.Name, StringComparison.Ordinal));
            int score = distance * 10 + (nameMatches ? 0 : 5);
            if (score >= bestScore) continue;
            bestScore = score;
            best = ob;
        }
        return best;
    }

    // ---- 真实点击路径 -------------------------------------------------------

    /// <summary>与 <see cref="StartInteractionAudit"/> 完全同款的 NPC 唤起路径。</summary>
    private async Task<bool> ClickNpcAsync(ObjectRenderer npc)
    {
        if (npc == null) return false;
        if (AutoLoginArgs.Handheld)
        {
            _handheldFocusObject = npc; // Deterministic candidate selection; confirm uses the player path.
            HandheldConfirm();
            await NextFrameAsync();
            return _npcObjectId == npc.ObjectID;
        }
        var cell = new System.Drawing.Point(npc.CellX, npc.CellY);
        var hit = _combatController?.PickObjectAtCellForAudit(cell);
        _combatController.MouseObject = hit;
        _UnhandledInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true });
        bool pending = _pendingNpcClickObjectId == npc.ObjectID;
        _UnhandledInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false });
        await NextFrameAsync();
        return pending && hit != null && hit.Type == ObjectRenderer.Kind.NPC && _npcObjectId == npc.ObjectID;
    }

    /// <summary>
    /// 真实控件路径点击某个内嵌选项：命中区取该 Id 的第一个字形矩形（保证 HasPoint 成立），
    /// 调 NPCTextControl._GuiInput —— 与鼠标点在选项上走的是同一个方法。
    /// </summary>
    private bool ClickNpcLink(int id)
    {
        if (AutoLoginArgs.Handheld)
        {
            SyncServiceBook();
            SyncHandheldNpcDialogue();
            void Press(Key key) => HandleJournalServiceKey(new InputEventKey { Keycode = key, Pressed = true });
            if (HandheldNpcDialogueOpen)
            {
                int target = _npcDialog.HandheldOptions.FindIndex(option => option.id == id);
                if (target < 0) return false;
                int current = _handheldNpcDialogue.SelectedIndex;
                while (current != target)
                {
                    Press(current < target ? Key.Down : Key.Up);
                    int next = _handheldNpcDialogue.SelectedIndex;
                    if (next == current) return false;
                    current = next;
                }
                Press(Key.Enter);
                return id == 0 ? !_npcDialog.Visible : HandheldNpcReplyPending(_npcDialog, _npcDialog.PageShowCount);
            }
            if (_serviceBook?.Visible != true) return false;
            string wanted = $"reply:{id}";
            var rows = _serviceBook.Columns[0];
            int desired = rows.FindIndex(row => row.Key == wanted);
            if (desired < 0) return false;
            Press(Key.Left);
            int selected = rows.FindIndex(row => row.Key == _serviceBook.Selected?.Key);
            while (selected != desired)
            {
                Press(selected < desired ? Key.Down : Key.Up);
                int next = rows.FindIndex(row => row.Key == _serviceBook.Selected?.Key);
                if (next == selected) return false;
                selected = next;
            }
            Press(Key.Enter);
            Press(Key.Enter);
            return id == 0 ? !_npcDialog.Visible : HandheldNpcReplyPending(_npcDialog, _npcDialog.PageShowCount);
        }
        var text = _npcDialog?.LegacyText;
        if (text == null) return false;
        bool found = false;
        Rect2 hit = default;
        foreach (var (rect, buttonId) in text.ButtonAreas)
        {
            if (buttonId != id) continue;
            hit = rect;
            found = true;
            break;
        }
        if (!found) return false;

        var center = hit.Position + hit.Size * 0.5f;
        text._GuiInput(new InputEventMouseButton
        {
            Position = center,
            ButtonIndex = MouseButton.Left,
            Pressed = true,
        });
        return true;
    }

    private List<int> CurrentNpcLinkIds()
    {
        if (AutoLoginArgs.Handheld) return _npcDialog?.HandheldOptions.Select(option => option.id).Distinct().ToList() ?? new();
        var ids = new List<int>();
        var text = _npcDialog?.LegacyText;
        if (text == null) return ids;
        foreach (var (_, id) in text.ButtonAreas)
            if (!ids.Contains(id)) ids.Add(id);
        return ids;
    }

    // ---- 对话状态等待 -------------------------------------------------------

    private async Task NextFrameAsync()
    {
        if (!IsInsideTree()) return;
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
    }

    private async Task<bool> WaitUntilAsync(Func<bool> predicate, double ms)
    {
        double deadline = Godot.Time.GetTicksMsec() + ms;
        while (true)
        {
            try
            {
                if (predicate()) return true;
            }
            catch (Exception ex)
            {
                GD.PrintErr($"[NpcAudit] predicate 异常: {ex.Message}");
                return false;
            }
            if (Godot.Time.GetTicksMsec() >= deadline) return false;
            await NextFrameAsync();
        }
    }

    /// <summary>等一个真正的新页到达：ShowPage 次数必须超过 <paramref name="showCountAbove"/>。</summary>
    private async Task<int> WaitForPageAsync(uint npcObjectId, double ms, int showCountAbove)
    {
        double deadline = Godot.Time.GetTicksMsec() + ms;
        while (Godot.Time.GetTicksMsec() < deadline)
        {
            await NextFrameAsync();
            if (_npcDialog == null || !_npcDialog.Visible) continue;
            if (_npcObjectId != npcObjectId) continue;
            if (_npcDialog.PageShowCount <= showCountAbove) continue;
            return _npcDialog.CurrentPageIndex;
        }
        return -1;
    }

    private async Task EnsureNpcDialogClosedAsync()
    {
        if (AutoLoginArgs.Handheld && JournalServiceActive)
            HandleJournalServiceKey(new InputEventKey { Keycode = Key.Escape, Pressed = true });
        if (_npcDialog?.Visible == true || !AutoLoginArgs.Handheld) CloseNPCDialog();
        await WaitUntilAsync(() => _npcDialog == null || !_npcDialog.Visible, 2000.0);
        await NextFrameAsync();
    }

    /// <summary>TrySendNpcCall 有 1s 节流，点击前必须等冷却过去，否则会被静默丢弃。</summary>
    private async Task WaitNpcCallReadyAsync()
    {
        if (Godot.Time.GetTicksMsec() >= _nextNpcCallMs + 100.0) return;
        await WaitUntilAsync(() => Godot.Time.GetTicksMsec() >= _nextNpcCallMs + 100.0, 3000.0);
    }

    // ---- 链接遍历 -----------------------------------------------------------

    /// <summary>固定等待（巡检暖机/重试用）。</summary>
    private async Task WaitSecondsAsync(double seconds)
    {
        double deadline = Godot.Time.GetTicksMsec() + seconds * 1000.0;
        while (Godot.Time.GetTicksMsec() < deadline)
            await NextFrameAsync();
    }

    /// <summary>当前金币数量（客户端本地缓存，用于判定「收费」类链接是否真的扣钱）。</summary>
    private long CurrentGold()
        => Currencies.FirstOrDefault(x => x.Info?.Type == CurrencyType.Gold)?.Amount ?? 0;

    private async Task AuditPageAsync(NpcAuditRecord rec, NpcAuditEntry entry, ObjectRenderer npc,
        List<int> path, int pageIndex, int depth, HashSet<int> visited, string shotsDir)
    {
        // 本页至少渲染两帧再截图（ShowPage 只是设了文字，纹理要等下一帧画出来）。
        await NextFrameAsync();
        RefreshSceneForCapture();
        await NextFrameAsync();

        var links = CurrentNpcLinkIds();
        string shot = CaptureNpcAuditShot(shotsDir, entry.Index, rec.Pages.Count, pageIndex);
        string type = _npcDialog?.CurrentPageDialogType.ToString() ?? "";
        rec.Pages.Add(new NpcAuditPageRecord { Page = pageIndex, Links = links, Shot = shot, Type = type });
        GD.Print($"[NpcAudit] [{entry.Index}] page={pageIndex} depth={depth} type={type} links=[{string.Join(",", links)}] shot={shot}");

        if (!AutoLoginArgs.Handheld && depth >= NpcAuditMaxDepth) return;

        foreach (int id in links)
        {
            if (id == 0 && !AutoLoginArgs.Handheld) continue;   // Desktop audit skips close links.

            // 每次探索兄弟分支前把自己放回本页：不在本页就重开对话并重放路径。
            if (_npcDialog?.Visible != true || _npcDialog.CurrentPageIndex != pageIndex
                || AutoLoginArgs.Handheld && (HandheldNpcReplyPending(_npcDialog, _npcDialog.PageShowCount) || !IsPlayerNearNpc(entry)))
            {
                if (AutoLoginArgs.Handheld && !IsPlayerNearNpc(entry) && !await TeleportToNpcAsync(entry))
                {
                    rec.Errors.Add($"p{pageIndex}:{id}:reposition_failed");
                    continue;
                }
                var liveNpc = AutoLoginArgs.Handheld ? FindTargetNpc(entry) : npc;
                int back = await OpenNpcToPageAsync(liveNpc, path);
                if (back != pageIndex)
                {
                    rec.Errors.Add("link_failed");
                    GD.PrintErr($"[NpcAudit] [{entry.Index}] 无法回到 page={pageIndex}（重放得到 {back}），跳过 link={id}");
                    continue;
                }
            }

            int showsBefore = _npcDialog.PageShowCount;
            int mapBefore = _playerMapIndex;
            var locBefore = _playerLocation;
            long goldBefore = CurrentGold();
            if (!ClickNpcLink(id))
            {
                rec.Errors.Add("link_failed");
                GD.PrintErr($"[NpcAudit] [{entry.Index}] page={pageIndex} link={id} 命中区缺失");
                continue;
            }

            if (AutoLoginArgs.Handheld && id == 0)
            {
                rec.Edges.Add(new { page = pageIndex, id, outcome = "client-close" });
                continue;
            }
            uint objectId = AutoLoginArgs.Handheld ? _npcObjectId : npc.ObjectID;
            int next = await WaitForPageAsync(objectId, AutoLoginArgs.Handheld ? 1250 : NpcAuditResponseTimeoutMs, showsBefore);
            if (next < 0)
            {
                // 该链接可能不是「翻页」而是**副作用动作**（收费传送/给钱给物后关闭对话）：
                // 地图或金币发生变化就说明它生效了，不能算 link_failed。
                bool acted = _playerMapIndex != mapBefore
                    || _playerLocation != locBefore
                    || CurrentGold() != goldBefore;
                if (acted)
                {
                    rec.Pages.Add(new NpcAuditPageRecord
                    {
                        Page = -1,
                        Links = new List<int>(),
                        Shot = CaptureNpcAuditShot(shotsDir, entry.Index, rec.Pages.Count, -1),
                        Type = "action",
                    });
                    GD.Print($"[NpcAudit] [{entry.Index}] page={pageIndex} link={id} 副作用生效"
                             + $"(map {mapBefore}->{_playerMapIndex}, gold {goldBefore}->{CurrentGold()})");
                    if (!AutoLoginArgs.Handheld) return;
                    rec.Edges.Add(new { page = pageIndex, id, outcome = "action", goldDelta = CurrentGold() - goldBefore, fromMap = mapBefore, toMap = _playerMapIndex });
                }
                else
                {
                    rec.Errors.Add(AutoLoginArgs.Handheld ? $"p{pageIndex}:{id}:no_page_or_measured_change" : "link_failed");
                    if (AutoLoginArgs.Handheld) rec.Edges.Add(new { page = pageIndex, id, outcome = "no_page_or_measured_change" });
                    GD.PrintErr($"[NpcAudit] [{entry.Index}] page={pageIndex} link={id} link_failed（无新页且无已测副作用）");
                }
                continue;
            }
            if (AutoLoginArgs.Handheld) rec.Edges.Add(new { page = pageIndex, id, outcome = next == pageIndex ? "self-loop" : visited.Contains(next) ? "return-or-cycle" : "page", target = next, goldDelta = CurrentGold() - goldBefore });
            if (!visited.Add(next))
                continue;   // 按页 Index 去重

            var childPath = new List<int>(path) { id };
            await AuditPageAsync(rec, entry, npc, childPath, next, depth + 1, visited, shotsDir);
        }
    }

    /// <summary>重开对话并从入口页重放 <paramref name="path"/> 里的链接，返回最终页号（失败 -1）。</summary>
    private async Task<int> OpenNpcToPageAsync(ObjectRenderer npc, IReadOnlyList<int> path)
    {
        await EnsureNpcDialogClosedAsync();
        await WaitNpcCallReadyAsync();

        int showsBefore = _npcDialog?.PageShowCount ?? 0;
        if (!await ClickNpcAsync(npc)) return -1;

        int page = await WaitForPageAsync(npc.ObjectID, NpcAuditResponseTimeoutMs, showsBefore);
        if (page < 0) return -1;

        foreach (int id in path)
        {
            int before = _npcDialog.PageShowCount;
            if (!ClickNpcLink(id)) return -1;
            page = await WaitForPageAsync(npc.ObjectID, NpcAuditResponseTimeoutMs, before);
            if (page < 0) return -1;
        }
        return page;
    }

    // ---- 截图 ---------------------------------------------------------------

    private string CaptureNpcAuditShot(string shotsDir, int npcIndex, int seq, int pageIndex)
    {
        try
        {
            var image = GetViewport()?.GetTexture()?.GetImage();
            if (image == null)
            {
                GD.PrintErr($"[NpcAudit] viewport 无可用图像，跳过截图 index={npcIndex} seq={seq}");
                return "";
            }
            string file = Path.Combine(shotsDir, $"{npcIndex}_{seq}_p{pageIndex}.png");
            var err = image.SavePng(file);
            if (err != Error.Ok)
            {
                GD.PrintErr($"[NpcAudit] SavePng 失败 {file}: {err}");
                return "";
            }
            return file;
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[NpcAudit] 截图异常: {ex.GetType().Name}: {ex.Message}");
            return "";
        }
    }

    /// <summary>与 HexaAudit 同款：截图前强制刷新玩家/物体屏幕坐标，避免刚切图时画面是空的。</summary>
    private void RefreshSceneForCapture()
    {
        if (_mapView?.Map == null) return;
        UpdatePlayerPosition();
        UpdateObjectPositions();
        _mapView.QueueRedraw();
        foreach (var ob in _objects.Values) ob?.QueueRedraw();
    }

    // ---- 清单与结果序列化 ---------------------------------------------------

    /// <summary>
    /// 把命令行里的相对路径解析成真实路径。Godot 的进程工作目录不一定是仓库根
    /// （实测是 GodotClient/ 的同级），所以按「原样 → res:// 项目目录 → 项目目录上一级」
    /// 依次尝试，保证 `tools/npc_audit_manifest.json` 这种仓库相对路径能命中。
    /// </summary>
    private static string ResolveNpcAuditPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return path;
        if (Path.IsPathRooted(path)) return path;
        if (File.Exists(path) || Directory.Exists(path)) return Path.GetFullPath(path);

        try
        {
            string projectDir = ProjectSettings.GlobalizePath("res://");
            string[] candidates =
            {
                Path.Combine(projectDir, path),
                Path.Combine(projectDir, "..", path),
                Path.Combine(Directory.GetCurrentDirectory(), path),
            };
            foreach (string candidate in candidates)
                if (File.Exists(candidate) || Directory.Exists(candidate))
                    return Path.GetFullPath(candidate);
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[NpcAudit] 路径解析失败 {path}: {ex.Message}");
        }
        return path;
    }

    private static List<NpcAuditEntry> LoadNpcAuditManifest(string path)
    {
        var list = new List<NpcAuditEntry>();
        if (!File.Exists(path))
        {
            GD.PrintErr($"[NpcAudit] 清单不存在: {path}");
            return list;
        }

        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        if (!doc.RootElement.TryGetProperty("npcs", out var npcs) || npcs.ValueKind != JsonValueKind.Array)
        {
            GD.PrintErr($"[NpcAudit] 清单缺少 npcs 数组: {path}");
            return list;
        }

        foreach (var node in npcs.EnumerateArray())
        {
            var entry = new NpcAuditEntry
            {
                Index = ReadInt(node, "index"),
                Name = ReadString(node, "name"),
                MapFile = ReadString(node, "mapFile"),
                MapDesc = ReadString(node, "mapDesc"),
                X = ReadInt(node, "x"),
                Y = ReadInt(node, "y"),
                Category = ReadString(node, "category"),
                Mud3File = ReadString(node, "mud3File"),
                EntryPage = ReadInt(node, "entryPage"),
            };
            if (node.TryGetProperty("services", out var services) && services.ValueKind == JsonValueKind.Array)
                foreach (var s in services.EnumerateArray())
                    entry.Services.Add(s.GetString() ?? "");
            if (entry.Index > 0) list.Add(entry);
        }
        return list;
    }

    private static int ReadInt(JsonElement node, string name)
        => node.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetInt32() : 0;

    private static string ReadString(JsonElement node, string name)
        => node.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";

    private static string BuildResultLine(NpcAuditRecord rec)
    {
        var sb = new StringBuilder(256);
        sb.Append('{');
        sb.Append($"\"index\":{rec.Index},\"name\":{JsonString(rec.Name)},\"map\":{JsonString(rec.Map)},");
        sb.Append($"\"x\":{rec.X},\"y\":{rec.Y},\"clicked\":{(rec.Clicked ? "true" : "false")},\"entryPage\":{rec.EntryPage},\"inSafeZone\":{(rec.InSafeZone.HasValue ? (rec.InSafeZone.Value ? "true" : "false") : "null")},\"pages\":[");
        for (int i = 0; i < rec.Pages.Count; i++)
        {
            if (i > 0) sb.Append(',');
            var page = rec.Pages[i];
            sb.Append($"{{\"page\":{page.Page},\"links\":[{string.Join(",", page.Links)}],");
            sb.Append($"\"shot\":{JsonString(page.Shot)},\"type\":{JsonString(page.Type)}}}");
        }
        sb.Append("],\"errors\":[");
        for (int i = 0; i < rec.Errors.Count; i++)
        {
            if (i > 0) sb.Append(',');
            sb.Append(JsonString(rec.Errors[i]));
        }
        sb.Append(']');
        if (rec.Edges.Count > 0) sb.Append(",\"edges\":").Append(JsonSerializer.Serialize(rec.Edges));
        if (rec.Cases.Count > 0)
        {
            sb.Append(",\"func\":{\"cases\":[");
            for (int i = 0; i < rec.Cases.Count; i++)
            {
                if (i > 0) sb.Append(',');
                var item = rec.Cases[i];
                sb.Append($"{{\"name\":{JsonString(item.Name)},\"ok\":{(item.Ok ? "true" : "false")},\"error\":{JsonString(item.Error)},\"evidence\":[");
                for (int e = 0; e < item.Evidence.Count; e++)
                {
                    if (e > 0) sb.Append(',');
                    sb.Append(JsonString(item.Evidence[e]));
                }
                sb.Append("]}");
            }
            sb.Append("]}");
        }
        sb.Append('}');
        return sb.ToString();
    }

    /// <summary>手写转义（不用 JsonSerializer 是为了不让中文变成 \uXXXX）。</summary>
    private static string JsonString(string value)
    {
        var sb = new StringBuilder((value?.Length ?? 0) + 2);
        sb.Append('"');
        foreach (char c in value ?? string.Empty)
        {
            switch (c)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                default:
                    if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4"));
                    else sb.Append(c);
                    break;
            }
        }
        sb.Append('"');
        return sb.ToString();
    }
}
