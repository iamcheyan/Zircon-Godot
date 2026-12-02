using System;
using System.Linq;
using Godot;
using Library;
using Library.Network;
using ZirconClient.Controls;
using ZirconClient.Network;
using Point = System.Drawing.Point;
using Time = Godot.Time;
using S = Library.Network.ServerPackets;

namespace ZirconClient.Scripts;

public partial class GameScene
{
    private GmInspectionPanel _gmInspection;
    private ServerConnection _gmConnection;
    private int _gmMapIndex = -1;
    private ulong _gmRequestAt;
    private S.GmInspectResult _gmRendered;
    private string _gmRecordsPath;
    private GmInspectionRecordFile _gmRecords = new();
    private (GmInspectTravelKind Kind, int Map, int Target, Point Anchor, ulong End)? _gmTravel;
    private (int Map, int Target, GmInspectPort Port)? _gmPortalWatch;
    private string _gmFeedback = "";
    private bool GmInspectionOpen => _gmInspection?.Visible == true;
    private bool GmInspectionAllowed => _startGameShown && !_leavingGame && !IsObserver &&
        _net?.Connection is { Connected: true, GmInspectionAllowed: true } connection && connection == _gmConnection;

    private void ProcessGmInspection()
    {
        var connection = _net?.Connection;
        if (connection != _gmConnection)
        {
            CloseGmInspection();
            if (_gmConnection != null) _gmConnection.GmInspectPortalCrossedEvent -= ObserveGmPortalCrossing;
            _gmConnection = connection;
            if (connection != null) connection.GmInspectPortalCrossedEvent += ObserveGmPortalCrossing;
            _gmRecordsPath = null;
            _gmTravel = null;
            _gmPortalWatch = null;
            ClearGmNpcWatch();
        }
        if (_startGameShown && !_leavingGame && !IsObserver && connection?.Connected == true)
            connection.ProbeGmInspection();
        if (!GmInspectionAllowed)
        {
            CloseGmInspection();
            _gmTravel = null;
            _gmPortalWatch = null;
            ClearGmNpcWatch();
            return;
        }
        ulong now = Time.GetTicksMsec();
        if (_gmTravel is { } travel && (connection.LastGmInspectTravel != null || now > travel.End))
            FinishGmInspectionTravel(connection.LastGmInspectTravel, travel);
        WatchGmNpcVisibility();
        ProcessGmPurchase(now);
        if (!GmInspectionOpen) return;
        var result = connection.LastGmInspection;
        if (result?.MapIndex == _gmMapIndex && !ReferenceEquals(_gmRendered, result))
            PresentGmInspection(result);
        if (_gmMapIndex >= 0 && now >= _gmRequestAt)
        {
            connection.QueryGmInspection(_gmMapIndex, now);
            _gmRequestAt = now + 3000;
        }
    }

    private void OpenGmInspection()
    {
        if (!GmInspectionAllowed || HandheldHasModalWindow() || _bigMap?.Visible == true || HandheldWorldMapOpen || HandheldActionBindingsOpen) return;
        if (_gmInspection == null)
        {
            var layer = new CanvasLayer { Name = "GmInspectionLayer", Layer = 85 };
            AddChild(layer);
            _gmInspection = new GmInspectionPanel(AutoLoginArgs.Handheld);
            layer.AddChild(_gmInspection);
            _gmInspection.CloseRequested += CloseGmInspection;
            _gmInspection.MapSelected += SelectGmInspectionMap;
            _gmInspection.MapFavoritesRequested += ToggleGmFavorite;
            _gmInspection.TravelRequested += RequestGmInspectionTravel;
            _gmInspection.RecordRequested += RecordGmInspectionItem;
        }
        if (JournalOpen) CloseJournal();
        StopHandheldMovement();
        ClearHandheldFocus();
        _pendingMagicPacket = null;
        _pendingNpcClickObjectId = 0;
        GetViewport()?.GuiGetFocusOwner()?.ReleaseFocus();
        string path = GmInspectionRecords.PathFor(AutoLoginArgs.ServerAddress ?? ClientSettings.IPAddress,
            AutoLoginArgs.ServerPort ?? ClientSettings.Port, _gmConnection.GmInspectionDatabaseVersion);
        if (path != _gmRecordsPath)
        {
            _gmRecordsPath = path;
            _gmRecords = GmInspectionRecords.Load(path);
        }
        _gmInspection.Show();
        _gmMapIndex = -1;
        int resume = GetMapInfo(_gmRecords.LastMapIndex) != null ? _gmRecords.LastMapIndex : _playerMapIndex;
        SelectGmInspectionMap(resume);
        _gmInspection.RestoreBookmark(_gmRecords.LastTab, _gmRecords.LastSelection);
    }

    private void CloseGmInspection()
    {
        if (!GmInspectionOpen) return;
        _gmRecords.LastTab = _gmInspection.CurrentTab;
        int selection = _gmInspection.SelectedId;
        if (selection >= 0) _gmRecords.LastSelection = selection;
        SaveGmInspectionRecords();
        _gmInspection.Hide();
        StopHandheldMovement();
        ResetJournalNavigation();
    }

    private void SelectGmInspectionMap(int index)
    {
        if (!GmInspectionAllowed || !GmInspectionOpen || GetMapInfo(index) == null || _gmMapIndex == index) return;
        _gmMapIndex = index;
        _gmRecords.LastMapIndex = index;
        _gmRecords.Recent.Remove(index);
        _gmRecords.Recent.Insert(0, index);
        if (_gmRecords.Recent.Count > 24) _gmRecords.Recent.RemoveRange(24, _gmRecords.Recent.Count - 24);
        ulong now = Time.GetTicksMsec();
        _gmRequestAt = Math.Max(now, _gmConnection.LastGmInspectionRequestAt + 600);
        PresentGmInspection(null);
    }

    private void ToggleGmFavorite(int index)
    {
        if (!GmInspectionAllowed || GetMapInfo(index) == null) return;
        if (!_gmRecords.Favorites.Remove(index)) _gmRecords.Favorites.Add(index);
        SaveGmInspectionRecords();
        PresentGmInspection(_gmRendered);
    }

    private bool HandleGmInspectionInput(InputEvent action)
    {
        if (GmInspectionOpen && !GmInspectionAllowed) CloseGmInspection();
        if (action is not InputEventKey key) return false;
        bool shortcut = !AutoLoginArgs.Handheld && key.Keycode == Key.F8 && key.CtrlPressed && key.ShiftPressed && !key.AltPressed && !key.MetaPressed;
        if (shortcut && GmInspectionAllowed)
        {
            if (key.Pressed && !key.Echo)
            {
                if (GmInspectionOpen) CloseGmInspection();
                else if (GetViewport()?.GuiGetFocusOwner() is not (LineEdit or TextEdit) &&
                    _legacyChatDialog?.InputHasFocus != true && _chatTextBox?.InputHasFocus != true)
                    OpenGmInspection();
                else return false;
            }
            return true;
        }
        if (!GmInspectionOpen || AutoLoginArgs.Handheld) return false; // Handheld routes after tracking press/release ownership.
        return _gmInspection.HandleKey(key);
    }

    private void RequestGmInspectionTravel(GmInspectTravelKind kind, int target)
    {
        if (!GmInspectionAllowed || !_gmConnection.GmInspectionTravelAllowed || _gmTravel != null || _gmRendered?.MapIndex != _gmMapIndex) return;
        var port = _gmRendered.Ports.FirstOrDefault(p => p.MovementIndex == target);
        var npc = _gmRendered.Npcs.FirstOrDefault(n => n.NpcIndex == target);
        if (kind == GmInspectTravelKind.NpcNearby ? npc?.HasLocation != true : port == null) return;
        int map = kind == GmInspectTravelKind.Destination ? port.DestinationMapIndex : _gmMapIndex;
        if (map < 0) return;
        Point anchor = kind == GmInspectTravelKind.NpcNearby ? npc.Location : port.SourcePoints.FirstOrDefault();
        _gmTravel = (kind, _gmMapIndex, target, anchor, Time.GetTicksMsec() + 5000);
        ClearGmNpcWatch();
        _gmPortalWatch = kind == GmInspectTravelKind.PortalEntrance ? (_gmMapIndex, target, port) : null;
        _gmConnection.RequestGmTravel(kind, map, kind == GmInspectTravelKind.NpcNearby ? -1 : target,
            kind == GmInspectTravelKind.NpcNearby ? target : -1, Point.Empty);
        _gmFeedback = "等待定位回报…";
        PresentGmInspection(_gmRendered);
    }

    private void FinishGmInspectionTravel(S.GmInspectTravelResult reply, (GmInspectTravelKind Kind, int Map, int Target, Point Anchor, ulong End) travel)
    {
        _gmTravel = null;
        bool success = reply?.Success == true && reply.Kind == travel.Kind;
        string type = travel.Kind == GmInspectTravelKind.NpcNearby ? "NPC" : "传送点";
        string action = travel.Kind switch { GmInspectTravelKind.PortalEntrance => "到入口旁", GmInspectTravelKind.NpcNearby => "到 NPC 附近", _ => "直达目的地（仅布置场景）" };
        _gmFeedback = success ? $"{action}：{GetMapInfo(reply.MapIndex)?.FileName} {CellText(reply.Location)}。" : $"定位未完成：{GmInspectionReason(reply?.Reason ?? "Timeout")}";
        if (!success) _gmPortalWatch = null;
        if (success && travel.Kind == GmInspectTravelKind.NpcNearby) _gmNpcWatch = (travel.Map, travel.Target, travel.Anchor);
        AddGmInspectionRecord(type, travel.Map, travel.Target, travel.Anchor, action, _gmFeedback,
            !success ? "受阻" : travel.Kind switch { GmInspectTravelKind.PortalEntrance => "已到入口", GmInspectTravelKind.NpcNearby => "已到现场", _ => "直达布置（不计通过）" });
        if (success)
        {
            CloseGmInspection();
            string hint = travel.Kind switch { GmInspectTravelKind.PortalEntrance => $"请自己踩入口 {CellText(travel.Anchor)}", GmInspectTravelKind.NpcNearby => "请用正常交互验收 NPC", _ => "直达不计为踩门通过" };
            if (AutoLoginArgs.Handheld) _handheldHud?.ShowToast(hint);
            else ReceiveChat(hint, MessageType.System);
        }
    }

    private void ObserveGmPortalCrossing(S.GmInspectPortalCrossed reply)
    {
        if (!GmInspectionAllowed || _gmPortalWatch is not { } watch) return;
        if (watch.Map != reply.SourceMapIndex || watch.Target != reply.MovementIndex)
        {
            GD.Print($"[GM巡检] 踩门返回不同连接：请求 #{watch.Target}，实际 #{reply.MovementIndex}，入口 {CellText(reply.SourceLocation)}");
            return;
        }
        _gmPortalWatch = null;
        var port = watch.Port;
        bool expected = reply.DestinationMapIndex == port.DestinationMapIndex && port.Destinations.Any(p => p.Location == reply.DestinationLocation);
        AddGmInspectionRecord("传送点", watch.Map, watch.Target, reply.SourceLocation,
            $"踩门到 {port.DestinationMapFileName}：{string.Join("、", port.Destinations.Select(p => CellText(p.Location)))}",
            $"服务器确认玩家移动触发 #{reply.MovementIndex} → {GetMapInfo(reply.DestinationMapIndex)?.FileName} {CellText(reply.DestinationLocation)} · 副本 {reply.DestinationInstanceIndex}",
            expected ? "踩门通过" : "落点异常");
    }

    private string GmLastStatus(string type, int map, int target) => _gmRecords.Records.FindLast(record =>
        record.TargetIndex == target && record.Type == type && record.Map == GetMapInfo(map)?.FileName)?.Status ?? "未测";

    private void RecordGmInspectionItem(string type, int target)
    {
        if (!GmInspectionAllowed || _gmRendered?.MapIndex != _gmMapIndex) return;
        if (type == "传送点" && _gmRendered.Ports.FirstOrDefault(p => p.MovementIndex == target) is { } port)
        {
            var bad = port.Destinations.FirstOrDefault(p => p.Reason is "BlockedTerrain" or "OutOfBounds");
            string latest = GmLastStatus(type, _gmMapIndex, target);
            if (latest == "踩门通过" && bad == null) return;
            AddGmInspectionRecord(type, _gmMapIndex, target, port.SourcePoints.FirstOrDefault(), "正常踩门并落在有效地形",
                bad == null ? GmInspectionReason(port.Reason) : $"{port.DestinationMapFileName} {CellText(bad.Location)}：{GmInspectionReason(bad.Reason)}",
                bad != null ? "落点异常" : latest);
        }
        else if (type == "NPC" && _gmRendered.Npcs.FirstOrDefault(n => n.NpcIndex == target) is { } npc)
        {
            _gmFeedback = GmLastStatus(type, _gmMapIndex, target) is "能看见" or "能对话" or "功能生效" ? "NPC 现场结果已自动记录" : "已记配置；到 NPC 附近后再用正常交互验证";
            if (GmLastStatus(type, _gmMapIndex, target) == "未测")
                AddGmInspectionRecord(type, _gmMapIndex, target, npc.Location, "看见、对话、验证 NPC 服务", "只确认配置，未验证交互", "未测");
            else PresentGmInspection(_gmRendered);
        }
    }

    private void AddGmInspectionRecord(string type, int map, int target, Point point, string expected, string actual, string status, string note = "")
    {
        if (_gmRecordsPath == null) return;
        var record = GmInspectionRecords.Add(_gmRecords, type, target, GetMapInfo(map)?.FileName ?? $"#{map}", point.X, point.Y,
            expected, actual, status, note, _gmConnection.GmInspectionDatabaseVersion, "records.json");
        if (SaveGmInspectionRecords()) GD.Print($"[GM巡检] {record.Type} #{target} {record.Map} {CellText(point)} {status} · {actual}");
        if (GmInspectionOpen) PresentGmInspection(_gmRendered);
    }

    private bool SaveGmInspectionRecords()
    {
        if (_gmRecordsPath == null) return false;
        if (GmInspectionRecords.Save(_gmRecordsPath, _gmRecords)) return true;
        _gmFeedback = "巡检记录未写入磁盘";
        return false;
    }

    private void PresentGmInspection(S.GmInspectResult result)
    {
        _gmRendered = result;
        var standing = GetMapInfo(_playerMapIndex);
        var inspected = GetMapInfo(_gmMapIndex);
        string state = _gmFeedback.Length > 0 ? _gmFeedback : result == null ? "等待服务器回报" : result.Reason?.Length > 0 ? GmInspectionReason(result.Reason)
            : result.Truncated ? "结果已截断" : "按现场证据判定";
        string summary = $"{standing?.Local()} [{standing?.FileName}] {CellText(_playerLocation)} · Lv.{PlayerLevel} · 技能 {UserMagics.Count} · 已穿 {Equipment.Count(item => item != null)}\n" +
            $"查看 {inspected?.FileName} · 数据库 {_gmConnection.GmInspectionDatabaseVersion} · {state}\n{GmInspectionRecords.Summary(_gmRecords)}";
        int[] nearby = standing?.Regions?.SelectMany(r => (r.SourceMovements ?? Enumerable.Empty<Library.SystemModels.MovementInfo>())
            .Select(m => m.DestinationRegion?.Map?.Index ?? -1).Concat((r.DestinationMovements ?? Enumerable.Empty<Library.SystemModels.MovementInfo>())
            .Select(m => m.SourceRegion?.Map?.Index ?? -1))).Append(_playerMapIndex).Distinct().ToArray() ?? [_playerMapIndex];
        _gmInspection.TravelEnabled = _gmConnection.GmInspectionTravelAllowed;
        _gmInspection.SetMapFilters(nearby, _gmRecords.Favorites, _gmRecords.Recent, _playerMapIndex);
        var maps = Globals.MapInfoList?.Binding.OrderByDescending(map => map.Index == _playerMapIndex)
            .ThenBy(map => map.FileName, StringComparer.OrdinalIgnoreCase)
            .Select(map => new GmInspectionRow($"{(_gmRecords.Favorites.Contains(map.Index) ? "★ " : "")}{(map.Index == _playerMapIndex ? "当前 · " : "")}{map.Local()} [{map.FileName}]",
                $"{map.Description} · 地图编号 #{map.Index}。选中只查询。", map.Index)).ToArray() ?? [];
        _gmInspection.Present(summary, maps,
            result?.Ports.Select(port => new GmInspectionRow($"{GmPortalStatus(port)} · #{port.MovementIndex} → {port.DestinationMapName} [{port.DestinationMapFileName}]",
                $"入口：{string.Join("、", port.SourcePoints.Select(p => CellText(p)))}\n" +
                $"目标落点：{string.Join("、", port.Destinations.Select(p => $"{CellText(p.Location)} {GmInspectionReason(p.Reason)}"))}\n" +
                $"等级：{port.MinimumLevel}–{(port.MaximumLevel <= 0 ? "无上限" : port.MaximumLevel.ToString())} · 职业：{port.RequiredClass}\n" +
                $"道具：{GmValue(port.NeedItem)} · 刷怪条件：{(port.NeedSpawnIndex < 0 ? "无" : $"#{port.NeedSpawnIndex}")}\n" +
                $"穴口：{(port.NeedHole ? "需要" : "无")} · 副本：{GmValue(port.NeedInstance)}\n{GmInspectionReason(port.Reason)}",
                port.MovementIndex)).ToArray() ?? [],
            result?.Npcs.Select(npc => new GmInspectionRow($"{GmLastStatus("NPC", _gmMapIndex, npc.NpcIndex)} · #{npc.NpcIndex} {npc.Name}",
                $"坐标：{(npc.HasLocation ? CellText(npc.Location) : "无")} · {(npc.IsSpawned ? "服务端已生成" : "未确认生成；坐标取自配置")}\n" +
                $"入口页：{(npc.EntryPageIndex < 0 ? "无" : $"#{npc.EntryPageIndex} {npc.EntryPage}")}\n服务（配置）：{string.Join("、", npc.Services.Select(GmServiceLabel).DefaultIfEmpty("未识别"))}\n定位后用正常交互。商店会核对货币与数量，仓库会核对存取格。",
                npc.NpcIndex)).ToArray() ?? [],
            _gmRecords.Records.Select((r, i) => new GmInspectionRow($"{r.Status} · {r.Map} · {r.Type} #{r.TargetIndex}",
                $"{r.TimeUtc:u} · 数据库 {r.DatabaseVersion}\n位置：({r.X},{r.Y})\n预期：{r.Expected}\n实际：{r.Actual}\n备注：{r.Note}\n证据：{r.Evidence}", i)).Reverse().ToArray());
    }

    private string GmPortalStatus(GmInspectPort port) => port.Reason is "BlockedTerrain" or "OutOfBounds" ? "落点异常" : GmLastStatus("传送点", _gmMapIndex, port.MovementIndex);
    private static string GmServiceLabel(string value) => value switch { "BuySell" => "商店 (BuySell)", "Storage" => "仓库 (Storage)", "Teleport" => "传送 (Teleport)", _ => value };
    private static string CellText(Point point) => $"({point.X},{point.Y})";
    private static string GmValue(string value) => string.IsNullOrWhiteSpace(value) ? "无" : value;
    private static string GmInspectionReason(string value) => value switch
    {
        null or "" => "静态检查未发现障碍；未实测",
        "Timeout" => "服务器未回报",
        "TerrainUnknown" => "目标地形未加载；未验证",
        "BlockedTerrain" => "落点在障碍上",
        "OutOfBounds" => "落点越界",
        "InvalidSourceTerrain" => "入口在障碍上或越界",
        "MissingDestinationMap" => "缺少目标地图",
        "MapNotFound" => "服务器没有这张地图",
        "CoordinatesUnavailable" => "坐标暂不可用",
        "NoWalkableNearbyCell" => "目标旁没有可站的非传送格",
        "NoPoints" => "没有配置坐标",
        _ => value,
    };
}
