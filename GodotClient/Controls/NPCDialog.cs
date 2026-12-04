using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Godot;
using Library;
using Library.SystemModels;
using MirDB;
using S = Library.Network.ServerPackets;
using ZirconClient.Scripts;

namespace ZirconClient.Controls;

/// <summary>NPC 对话：现代布局使用 GameInter 380/381/382；legacy EI 使用 F1100/F1101/F1102 三段式。</summary>
public partial class NPCDialog : DXWindow
{
    private readonly DXControl _textArea;
    private readonly NPCTextControl _text;
    private DXImageControl _legacyNpcFace;
    private int _legacyNpcFaceFrame = -1;
    private readonly DXVScrollBar _scroll;
    private readonly DXButton _scrollUp;
    private readonly DXButton _scrollDown;
    private readonly List<DXButton> _buttons = new();
    private readonly List<DXImageControl> _rowBackgrounds = new();
    private readonly DXImageControl _headerBackground;
    private readonly DXImageControl _footerBackground;
    private DXButton _closeButton;
    private NPCPage _page;
    private readonly NPCGoodsPanel _goods;
    private readonly NPCRepairPanel _repair;
    private readonly NPCAdvancedPanel _advanced;
    private bool _legacyLayout;
    private int _scrollLine;

    // 原版 Legacy 三段式素材几何实测值:
    // F1100 (Header 顶段): 512x256, bbox=(64, 59, 448, 197), 可见尺寸=384x138, 锚点=(-64, -59)
    // F1101 (Middle 中段行): 512x32, bbox=(64, 7, 447, 25), 可见尺寸=384x18, 锚点=(-64, -7)
    // F1102 (Footer 底段): 512x64, bbox=(64, 10, 448, 54), 可见尺寸=384x44, 锚点=(-64, -10)
    // F1102 自带右下角圆形关闭按钮 (中心约 355, 20)
    private const int LegacyHeaderHeight = 138;
    private const int LegacyRowHeight = 18;
    private const int LegacyFooterHeight = 44;
    private const int LegacyWidth = 384;
    // legacy 窗口中段行数上限（每行 18px）。20 行 → 正文上限约 470px（约 23 行 @21），
    // 覆盖常见页（实测最长常规页「武功目录」19 行）并让末尾选项行留在窗口内；
    // 帮助类超长页（最长实测 84 行）超出部分仍由右侧箭头滚动兜底 ——
    // 原版那类页用「第二列」消化，本移植的第二列尚未实现（见
    // docs/NPC/LEGACY_DIALOG_GEOMETRY.md §2.4 未解矛盾）。
    private const int LegacyMaxExtraRows = 20;
    private const int LegacyFontSize = 10;
    private const int LegacyLinePitch = 21;
    private const int LegacyLinePitchCompact = 14;
    private const int LegacyScannerHeaderSegments = 6;
    private const int LegacyScannerOverflowLimit = 16;
    // legacy 正文列起点 (窗口坐标)。参考 NPC 头像帧可见区为 (64,46)-(161,168)
    // （docs/NPC/LEGACY_DIALOG_GEOMETRY.md §2.2 实测），原扫描器给的 150 会压进
    // 头像 11px；这里按"最宽头像也压不到正文"取值，保证所有行左边界一致。
    private const int LegacyBodyTextLeftWithFace = 167;
    private const int LegacyBodyTextLeftPlain = 20;
    private const int LegacyBodyTextRightMargin = 16;

    /// <summary>
    /// legacy 行距：按原版扫描器规则从正文推导（21 为默认，14 为「有 NPCIMG 且段数溢出」）。
    /// </summary>
    private static int ComputeLegacyLinePitch(string raw)
    {
        if (string.IsNullOrEmpty(raw) || raw.IndexOf("{NPCIMG", StringComparison.Ordinal) < 0)
            return LegacyLinePitch;
        int segments = 1;
        foreach (char c in raw)
            if (c == '\n' || c == '\r') segments++;
        return (segments - LegacyScannerHeaderSegments) > LegacyScannerOverflowLimit
            ? LegacyLinePitchCompact
            : LegacyLinePitch;
    }

    private int _legacyPitch = LegacyLinePitch;

    public NPCDialog()
    {
        HasTitle = false;
        HasFooter = false;
        Movable = false;
        Size = new Vector2I(380, 204);

        _headerBackground = new DXImageControl
        {
            LibraryFile = LibraryFile.GameInter,
            Index = 380,
            FixedSize = true,
            Size = new Vector2I(380, 140),
            MouseFilter = MouseFilterEnum.Ignore
        };
        AddControl(_headerBackground);

        _footerBackground = new DXImageControl
        {
            LibraryFile = LibraryFile.GameInter,
            Index = 382,
            FixedSize = true,
            Size = new Vector2I(380, 64),
            Location = new Vector2I(0, 140),
            MouseFilter = MouseFilterEnum.Ignore
        };
        AddControl(_footerBackground);

        _closeButton = new DXButton
        {
            LibraryFile = LibraryFile.Interface,
            Index = 15,
            Location = new Vector2I(350, 3)
        };
        _closeButton.MouseClick += (o, e) => CloseNpc();
        AddControl(_closeButton);

        _textArea = new DXControl
        {
            Location = new Vector2I(15, 45),
            Size = new Vector2I(350, 95),
            Clip = true
        };
        AddControl(_textArea);
        _textArea.MouseWheel += (_, e) =>
        {
            int direction = -Math.Sign(e.Delta);
            if (_legacyLayout) ScrollLegacy(direction);
            else _scroll.Value += direction * _legacyPitch;
        };

        _text = new NPCTextControl
        {
            Size = new Vector2I(340, 1000)
        };
        _textArea.AddControl(_text);

        _scroll = new DXVScrollBar
        {
            Location = new Vector2I(350, 45),
            Size = new Vector2I(14, 95),
            VisibleSize = 95,
            Change = 1,
            HideWhenNoScroll = false,
            BackColour = Colors.Transparent,
            Border = false
        };
        _scroll.UpButton.LibraryFile = LibraryFile.GameInter;
        _scroll.UpButton.Index = 387;
        _scroll.DownButton.LibraryFile = LibraryFile.GameInter;
        _scroll.DownButton.Index = 385;
        _scroll.PositionBar.LibraryFile = LibraryFile.None;
        _scroll.PositionBar.Index = -1;
        _scroll.ValueChanged += (o, e) => _text.Position = new Vector2(0, -_scroll.Value);
        AddControl(_scroll);

        _scrollUp = new DXButton
        {
            LibraryFile = LibraryFile.GameInter,
            Index = 52,
            HoverIndex = 53,
            PressedIndex = 53,
            FixedSize = true,
            Size = new Vector2I(12, 8),
            Visible = false,
            Sound = SoundIndex.None
        };
        _scrollUp.MouseClick += (o, e) => ScrollLegacy(-1);

        _scrollDown = new DXButton
        {
            LibraryFile = LibraryFile.GameInter,
            Index = 54,
            HoverIndex = 55,
            PressedIndex = 55,
            FixedSize = true,
            Size = new Vector2I(12, 8),
            Visible = false,
            Sound = SoundIndex.None
        };
        _scrollDown.MouseClick += (o, e) => ScrollLegacy(1);

        AddControl(_scrollUp);
        AddControl(_scrollDown);

        _goods = new NPCGoodsPanel { Location = new Vector2I(0, 204), Visible = false };
        AddControl(_goods);
        _repair = new NPCRepairPanel { Location = new Vector2I(0, 204), Visible = false };
        AddControl(_repair);
        _advanced = new NPCAdvancedPanel { Location = new Vector2I(0, 204), Visible = false };
        AddControl(_advanced);
    }

    /// <summary>
    /// 旧版 EI NPC 对话框三段式初始化 (F1100 顶段 + F1101 中段平铺 + F1102 底段带关闭钮)。
    /// </summary>
    public void ApplyLegacyEiLayout()
    {
        _legacyLayout = true;
        Size = new Vector2I(LegacyWidth, LegacyHeaderHeight + LegacyFooterHeight);

        _headerBackground.LibraryFile = LibraryFile.GameInter;
        _headerBackground.Index = 1100;
        _headerBackground.Location = new Vector2I(-64, -59);
        _headerBackground.Size = new Vector2I(LegacyWidth, LegacyHeaderHeight);
        _headerBackground.StretchImage = false;
        _headerBackground.Visible = true;

        _footerBackground.LibraryFile = LibraryFile.GameInter;
        _footerBackground.Index = 1102;
        _footerBackground.Location = new Vector2I(-64, LegacyHeaderHeight - 10);
        _footerBackground.Size = new Vector2I(LegacyWidth, LegacyFooterHeight);
        _footerBackground.StretchImage = false;
        _footerBackground.Visible = true;

        // F1102 自带右下角圆圈关闭按钮，透明热区精准覆盖
        _closeButton.LibraryFile = LibraryFile.None;
        _closeButton.Index = -1;
        _closeButton.HoverIndex = -1;
        _closeButton.PressedIndex = -1;
        // 这个按钮的"美术"是 F1102 上的 ✕，按钮自己没有任何帧；不关掉兜底绘制
        // 会盖上一块灰块（悬停变蓝），正是实机上看到的"右下角一团灰"。
        _closeButton.SuppressFallbackDraw = true;
        _closeButton.Location = new Vector2I(342, LegacyHeaderHeight + 8);
        _closeButton.Size = new Vector2I(28, 28);
        _closeButton.Visible = true;

        _scroll.Visible = false;
        _scrollUp.Visible = false;
        _scrollDown.Visible = false;

        _scrollLine = 0;
        _text.Position = Vector2.Zero;

        UpdateClientAreaForLegacySkin();
        _goods.ApplyLegacyEiLayout();
        _legacyGoodsPlaced = true;
        PlaceGoodsPanel();
        // 修理面板过去在 legacy 模式下没有任何处理（现代外框 + 无美术按钮），
        // 与旁边的 EI 商品面板/对话框不是一套皮 —— 见 NPCRepairPanel.ApplyLegacyEiLayout。
        _repair.ApplyLegacyEiLayout();
    }

    private void PlaceGoodsPanel()
    {
        _goods.Location = new Vector2I(0, (int)Size.Y);
    }

    public static readonly Vector2I LegacyStoreScreen = new(0, 184);
    private bool _legacyGoodsPlaced;

    private void ScrollLegacy(int delta)
    {
        if (!_legacyLayout) return;
        int maxScroll = GetLegacyMaxScroll();
        _scrollLine = Mathf.Clamp(_scrollLine + delta, 0, maxScroll);
        _text.Position = new Vector2(0, -_scrollLine * _legacyPitch);
        UpdateLegacyScrollEnabled();
    }

    private int GetLegacyMaxScroll()
    {
        int visibleLines = Math.Max(1, (int)_textArea.Size.Y / _legacyPitch);
        return Math.Max(0, _text.LineCount - visibleLines);
    }

    private void UpdateLegacyScrollEnabled()
    {
        int maxScroll = GetLegacyMaxScroll();
        _scrollUp.Enabled = maxScroll > 0 && _scrollLine > 0;
        _scrollDown.Enabled = maxScroll > 0 && _scrollLine < maxScroll;
    }

    public bool AuditLegacyGoods(out string details)
    {
        bool own = _goods.AuditLegacyEiLayout(out string ownDetails);
        details = $"placed={_legacyGoodsPlaced} | {ownDetails}";
        return own;
    }

    public void ShowGoodsForTest()
    {
        _goods.ApplyLegacyEiLayout();
        _goods.Visible = true;
    }

    public bool AuditLegacyEiLayout(out string details)
    {
        int rowCount = _rowBackgrounds.Count;
        int expectedH = LegacyHeaderHeight + rowCount * LegacyRowHeight + LegacyFooterHeight;
        bool ok = (int)Size.X == LegacyWidth
            && (int)Size.Y >= LegacyHeaderHeight + LegacyFooterHeight
            && _headerBackground.Index == 1100
            && _footerBackground.Index == 1102;
        details = $"size={Size} expectedH={expectedH} bg=F{_headerBackground.Index} footer=F{_footerBackground.Index} rows={rowCount}";
        return ok;
    }

    public (bool Ok, string Details, int Line, int MaxLine, float TextOffsetY) LegacyEiSelfState()
    {
        bool ok = AuditLegacyEiLayout(out string details);
        return (ok, details, _scrollLine, GetLegacyMaxScroll(), _text.Position.Y);
    }

    public DXButton LegacyCloseButton => _closeButton;
    public DXButton LegacyScrollUpButton => _scrollUp;
    public DXButton LegacyScrollDownButton => _scrollDown;
    public NPCTextControl LegacyText => _text;

    /// <summary>当前显示页的 NPCPage.Index（未显示任何页时为 -1）。供实机巡检记录页号。</summary>
    public int CurrentPageIndex => _page?.Index ?? -1;

    /// <summary>当前显示页的 DialogType（未显示任何页时为 None）。</summary>
    public NPCDialogType CurrentPageDialogType => _page?.DialogType ?? NPCDialogType.None;

    /// <summary>
    /// 累计 ShowPage 次数。巡检点击链接后用它判断「服务器确实回了新页」——
    /// 仅仅比较页号不可靠：同一页自环/回退也会产生新响应。
    /// </summary>
    public int PageShowCount { get; private set; }

    public void ShowPage(S.NPCResponse response)
    {
        PageShowCount++;
        _page = response?.Page;
        if (_page == null)
        {
            ClearHandheldPage();
            _text.SetContent(string.Empty, (int)_textArea.Size.X);
            foreach (var button in _buttons) { RemoveControl(button); button.QueueFree(); }
            _buttons.Clear();
            if (!AutoLoginArgs.Handheld) Visible = false;
            CancelUnsubmittedLinks();
            _goods.Visible = false;
            _repair.Visible = false;
            _advanced.HidePanel();
            GameScene.Game?.EndInventoryNpcSale();
            GameScene.Game?.CloseNPCSocketDialogs();
            GameScene.Game?.CloseNPCCompanionStorage();
            GameScene.Game?.CloseNPCQuestDialogs();
            return;
        }

        var service = _page.DialogType;
        bool selling = service == NPCDialogType.BuySell && _page.Types is { Count: > 0 };
        bool buying = service == NPCDialogType.BuySell && _page.Goods?.Any(good => good?.Item != null) == true;
        if (!selling) GameScene.Game?.EndInventoryNpcSale();
        CancelUnsubmittedLinks();
        _advanced.HidePanel();
        if (ShowsAdvancedPanel(service)) _advanced.Configure(service);

        string raw = _page.Say ?? string.Empty;
        raw = Regex.Replace(raw, @"\<(?<Text>.*?):(?<Default>.+?)\>", match =>
        {
            string id = match.Groups["Text"].Value;
            var value = response.Values?.Find(x => x.ID.ToString() == id);
            return value?.Value ?? match.Groups["Default"].Value;
        });
        // ID 必须是整数：`[文字:ID]` 的文字里可能含冒号（如"移动至比奇城所需金钱 : 500 钱"），
        // 用 (?<ID>.+?) 会截错，导致选项解析不出、点了没反应。
        // 头像判定：原版由脚本 {NPCIMG/N} 指定（N = NPCface 裸帧号，绘制在 (40,30)）。
        // 本移植额外允许用 NPC 自身的 NPCInfo.FaceImage 兜底 —— 原版服务端的
        // Merchant.txt 其实也有 Face 列（本机可达的三份配置全为 0），Zircon 库该字段
        // 同样是 0，故 2026-10-05 按「NPC 外观 body → 头像帧」补齐了 294 个 NPC
        // （见 Tools/npc_faces.py）。这样没有 NPCIMG 脚本的 NPC 也有头像。
        raw = NormalizeNpcScript(raw, out _legacyNpcFaceFrame);
        if ((_legacyLayout || AutoLoginArgs.Handheld) && _legacyNpcFaceFrame < 0)
        {
            NPCInfo npc = GameScene.Game?.GetNpcInfo(response.ObjectID);
            if (npc != null) _legacyNpcFaceFrame = npc.FaceImage;
        }

        bool hasFace = _legacyLayout && _legacyNpcFaceFrame >= 0 &&
            MirSkin.GetTexture(LibraryFile.NPCImage, _legacyNpcFaceFrame) != null;
        ApplyLegacyNpcFace(hasFace);

        // 排版参数：左对齐
        _legacyPitch = _legacyLayout ? ComputeLegacyLinePitch(_page.Say) : 18;
        int textTop = _legacyLayout ? 20 : 45;
        int textWidth;   // 换行右界（控件局部坐标）
        int areaW;       // 文本区宽度（= 面板内宽，菜单条靠它才不被裁）
        if (_legacyLayout)
        {
            // legacy EI：文本区横跨整个面板内宽 (窗口 x=1..383)，正文用 LeftIndent
            // 缩进到头像右侧。原因见 docs/NPC/LEGACY_DIALOG_GEOMETRY.md：
            //   - 头像可见区右缘 = 161，正文列起点 167 → 所有行左边界一致（不再被头像压住）
            //   - F1101 菜单条 383 宽、从控件 x=0 起画，控件/父区必须够宽才不会被裁短
            _text.LeftIndent = (hasFace ? LegacyBodyTextLeftWithFace : LegacyBodyTextLeftPlain) - 1;
            _text.DrawWidth = LegacyWidth - 2;
            areaW = LegacyWidth - 2;
            textWidth = areaW - LegacyBodyTextRightMargin;
        }
        else
        {
            _text.LeftIndent = 0;
            _text.DrawWidth = 0;
            areaW = 350;
            textWidth = 350;
        }
        int textLeft = _legacyLayout ? 1 : 15;

        _textArea.Location = new Vector2I(textLeft, textTop);
        // 新页面一律回到顶部（原版 0x440630: [0x3BC]=0），否则沿用上一页的滚动偏移，正文被推出可视区。
        _scrollLine = 0;
        _text.Position = Vector2.Zero;
        _scroll.Value = 0;
        if (Scripts.AutoLoginArgs.Handheld) PrepareHandheldPage(response, raw);
        int fontSize = _legacyLayout ? LegacyFontSize : 10;
        _text.SetContent(raw, textWidth, fontSize, _legacyPitch);
        if (_text.ButtonAreas.Count == 0 && _page.Buttons is { Count: > 0 })
        {
            // Fallback links share the clipped, scrollable body with regular links.
            string fallback = string.Join('\n', _page.Buttons.Where(option => option.ButtonID >= 0)
                .Select(option => $"[{string.Format(Lang.NPCUi357Label, option.ButtonID)}:{option.ButtonID}]"));
            if (fallback.Length > 0) _text.SetContent(raw + "\n\n" + fallback, textWidth, fontSize, _legacyPitch);
        }
        LogLegacyLinkRects();
        int pageTextHeight = _text.ContentHeight;

        // 清理旧的中段行
        foreach (var row in _rowBackgrounds) { RemoveControl(row); row.QueueFree(); }
        _rowBackgrounds.Clear();

        if (_legacyLayout)
        {
            // 基础可用文本高度 (避开底边框)
            int baseTextH = hasFace ? 110 : 85;
            int overflow = pageTextHeight - baseTextH;
            // 行数上限：必须够长正文 + 末尾若干选项行全部落在窗口内。
            // 旧上限 6 行（=108px）会把「9 行正文 + 3 行选项」这类常见页的最后两行
            // 裁在 F1102 底下——实机只看见第一个选项，其余要滚才出来，这正是
            // 「里边的位置都不对」的来源。14 行 = 上限 362px 正文（约 17 行 @21），
            // 仍留滚动兜底（矮屏放不下时才滚）。
            int extraRows = LegacyMaxExtraRows;
            if (IsInsideTree() && !AutoLoginArgs.Handheld)
            {
                Vector2 available = AvailableScreenArea();
                DXControl panel = buying ? _goods : service == NPCDialogType.Repair ? _repair :
                    _advanced.Visible ? _advanced : null;
                bool roomBeside = panel != null && available.X >= LegacyWidth + 8 + panel.Size.X;
                int below = panel != null && !roomBeside ? (int)panel.Size.Y : 0;
                extraRows = Math.Clamp(((int)available.Y - below - LegacyHeaderHeight - LegacyFooterHeight) / LegacyRowHeight, 0, LegacyMaxExtraRows);
            }
            int rowCount = Math.Clamp((Math.Max(0, overflow) + LegacyRowHeight - 1) / LegacyRowHeight, 0, extraRows);

            int totalH = LegacyHeaderHeight + rowCount * LegacyRowHeight + LegacyFooterHeight;
            Size = new Vector2I(LegacyWidth, totalH);

            _headerBackground.Location = new Vector2I(-64, -59);
            _headerBackground.Size = new Vector2I(LegacyWidth, LegacyHeaderHeight);
            _headerBackground.Visible = true;

            for (int i = 0; i < rowCount; i++)
            {
                var row = new DXImageControl
                {
                    LibraryFile = LibraryFile.GameInter,
                    Index = 1101,
                    FixedSize = true,
                    Size = new Vector2I(LegacyWidth, LegacyRowHeight),
                    Location = new Vector2I(-64, LegacyHeaderHeight + i * LegacyRowHeight - 7),
                    MouseFilter = MouseFilterEnum.Ignore,
                    ZIndex = -10
                };
                AddControl(row);
                _rowBackgrounds.Add(row);
            }

            int footerY = LegacyHeaderHeight + rowCount * LegacyRowHeight;
            _footerBackground.Location = new Vector2I(-64, footerY - 10);
            _footerBackground.Size = new Vector2I(LegacyWidth, LegacyFooterHeight);
            _footerBackground.Visible = true;

            // 关闭按钮定位在 F1102 右下角圆钮处
            _closeButton.Location = new Vector2I(342, footerY + 8);
            _closeButton.Size = new Vector2I(28, 28);
            _closeButton.Visible = true;

            const int textBottomMargin = 42;
            int areaH = Math.Max(0, totalH - textTop - textBottomMargin);
            _textArea.Size = new Vector2I(areaW, areaH);
            int maxScroll = GetLegacyMaxScroll();
            _scroll.Visible = false;
            _scrollUp.Location = new Vector2I(300, footerY + 14);
            _scrollDown.Location = new Vector2I(318, footerY + 14);
            _scrollUp.Visible = maxScroll > 0;
            _scrollDown.Visible = maxScroll > 0;
            UpdateLegacyScrollEnabled();
        }
        else
        {
            int rowCount = Math.Clamp((pageTextHeight - 124) / 20, 0, 6);
            int footerY = 140 + rowCount * 20;
            Size = new Vector2I(380, footerY + 64);
            for (int i = 0; i < rowCount; i++)
            {
                var row = new DXImageControl
                {
                    LibraryFile = LibraryFile.GameInter,
                    Index = 381,
                    FixedSize = true,
                    Size = new Vector2I(380, 20),
                    Location = new Vector2I(0, 140 + i * 20),
                    MouseFilter = MouseFilterEnum.Ignore,
                    ZIndex = -10
                };
                AddControl(row);
                _rowBackgrounds.Add(row);
            }
            _footerBackground.Location = new Vector2I(0, footerY);
            _footerBackground.Visible = true;
            _closeButton.Location = new Vector2I(350, 3);
            _textArea.Size = new Vector2I(350, Math.Max(0, (int)Size.Y - 59));
            _scroll.Size = new Vector2I(14, Math.Max(0, (int)Size.Y - 59));
            _scroll.VisibleSize = (int)_textArea.Size.Y;
            _scroll.MaxValue = Math.Max(0, pageTextHeight - (int)_textArea.Size.Y + 14);
            _scroll.Visible = _scroll.MaxValue > 0;
        }

        UpdateClientAreaForLegacySkin();
        _goods.SetGoods(_page.Goods, _page.Currency, _page.Types?.Select(x => x.ItemType));
        // The desktop sale interface is the bag; an empty purchase panel is not a service.
        _goods.Visible = buying || (selling && AutoLoginArgs.Handheld);
        if (selling) GameScene.Game?.ShowInventoryForNpcSale(_page.Currency, _page.Types.Select(x => x.ItemType));

        _repair.AllowedTypes = _page.Types?.Select(x => x.ItemType);
        _repair.Visible = _page.DialogType == NPCDialogType.Repair;
        if (_repair.Visible)
            GameScene.Game?.SetInventoryLegacyMode(InventoryMode.Repair);

        PlaceServicePanel(_goods);
        PlaceServicePanel(_repair);
        PlaceServicePanel(_advanced);
        GameScene.Game?.CloseNPCCompanionStorage();
        if (service == NPCDialogType.CompanionManage && _advanced.Visible)
            GameScene.Game?.OpenNPCCompanionStorage();
        if (_page.DialogType == NPCDialogType.Consignment && GameScene.IsConsignmentEnabled)
            GameScene.Game?.OpenConsignmentDialog();

        WindowManager.Open(this, GameScene.Game?.UILayer ?? GetParent());

        // 暂停 NPC 对话附带的任务列表与详情窗口；任务数据和任务系统保留。
        // 原版 NPC 对话通过脚本中的 NPCIMG/<frame> 指定头像，不能用 NPCInfo
        // 的 FaceImage 默认值代替，否则所有未显式配置的 NPC 都显示帧 0。
        GameScene.Game?.CloseNPCQuestDialogs();
        GameScene.Game?.CloseNPCSocketDialogs();
        if (service == NPCDialogType.Socketing)
            GameScene.Game?.OpenNPCSocketDialog();
        else if (service == NPCDialogType.SocketCombine)
            GameScene.Game?.OpenNPCSocketCombineDialog();
    }

    public void SubmitRepair() => _repair.SubmitLegacyAction();
    public void RepairResult(Library.Network.ServerPackets.NPCRepair packet) => _repair.RepairResult(packet);
    public void ClearAdvancedLinks(IEnumerable<CellLinkInfo> links) => _advanced.CompleteLinks(links);
    public void CancelPendingLinks()
    {
        var links = _repair.CancelLinks();
        links.AddRange(_advanced.CancelLinks());
        links.AddRange(_goods.CancelAllLinks());
        foreach (var link in links)
            GameScene.Game?.UnlockItemLink(link);
    }
    public void CancelUnsubmittedLinks()
    {
        var links = _repair.CancelDisplayedLinks();
        links.AddRange(_advanced.CancelUnsubmittedLinks());
        links.AddRange(_goods.CancelUnsubmittedLinks());
        foreach (var link in links)
            GameScene.Game?.UnlockItemLink(link);
    }
    public void ItemsChanged(IEnumerable<CellLinkInfo> links) => _goods.ItemsChanged(links);
    public void SetRefineList(IEnumerable<ClientRefineInfo> list) => _advanced.SetRefineList(list);
    public void RemoveRefine(int index) => _advanced.RemoveRefine(index);
    public void RefreshRefineList() => _advanced.RefreshRefineList();
    public void ShowRollResult(int type, int result) => _advanced.ShowRollResult(type, result);

    public bool TryRouteItem(DXItemCell source)
    {
        if (!Visible || source?.Item == null) return false;
        if (GameScene.Game?.TryRouteItemToSocket(source) == true) return true;
        if (_repair.Visible && _repair.TryRouteItem(source)) return true;
        if (_goods.Visible && _goods.TrySelectForSale(source)) return true;
        if (_advanced.Visible && _advanced.TryRouteItem(source)) return true;
        return false;
    }

    public bool TrySelectItemForSale(DXItemCell source)
        => Visible && _goods.TrySelectForSale(source);

    public bool CanAcceptAdvancedLink(DXItemCell source, DXItemCell target)
        => Visible && _advanced.Visible && _advanced.CanAcceptLink(source, target);

    public bool CanAcceptRepairLink(DXItemCell source)
        => Visible && _repair.Visible && _repair.CanAcceptSource(source);

    private void CloseNpc()
    {
        CancelUnsubmittedLinks();
        _advanced.HidePanel();
        if (GameScene.Game != null)
            GameScene.Game.CloseNPCDialog();
        else
            WindowManager.Close(this);
    }

    private static bool ShowsAdvancedPanel(NPCDialogType service) =>
        service is not (NPCDialogType.None or NPCDialogType.BuySell or NPCDialogType.Repair or
            NPCDialogType.Socketing or NPCDialogType.SocketCombine or NPCDialogType.Consignment) &&
        (service != NPCDialogType.CompanionManage || GameScene.IsCompanionEnabled);

    private Vector2 AvailableScreenArea() =>
        GetViewportRect().Size / Mathf.Max(0.1f, GetGlobalTransformWithCanvas().Y.Length()) - Position;

    private void PlaceServicePanel(DXControl panel)
    {
        bool beside = false;
        if (panel.Visible && IsInsideTree() && !AutoLoginArgs.Handheld)
        {
            Vector2 available = AvailableScreenArea();
            beside = Size.Y + panel.Size.Y > available.Y && Size.X + 8 + panel.Size.X <= available.X;
        }
        panel.Position = beside ? new Vector2(Size.X + 8, 0) : new Vector2(0, Size.Y);
    }

    private static string NormalizeNpcScript(string raw, out int frame)
    {
        int portrait = -1;
        raw = raw.Replace("\r\n", "\n").Replace('\r', '\n');
        raw = Regex.Replace(raw, @"^[ \t]*FCOLOR[ \t]+(\d+)[ \t]*(?:\n|$)", "{FCOLOR/$1}", RegexOptions.Multiline | RegexOptions.IgnoreCase);
        raw = Regex.Replace(raw, @"^[ \t]*\{NPCIMG[/:= \t]+(\d+)\}[ \t]*(?:\n|$)|^[ \t]*NPCIMG[/:= \t]+(\d+)[ \t]*(?:\n|$)|\{NPCIMG[/:= \t]+(\d+)\}", match =>
        {
            for (int i = 1; i < match.Groups.Count; i++)
                if (int.TryParse(match.Groups[i].Value, out int value)) portrait = value;
            return string.Empty;
        }, RegexOptions.Multiline | RegexOptions.IgnoreCase);
        frame = portrait;
        return raw;
    }

    internal static bool TryGetNpcPaletteColour(int index, out Color colour)
    {
        bool valid = (uint)index < LegacyFColorPalette.Length;
        colour = valid ? LegacyFColorPalette[index] : Colors.White;
        return valid;
    }

    private void ApplyLegacyNpcFace(bool hasFace)
    {
        if (!hasFace || _legacyNpcFaceFrame < 0)
        {
            if (_legacyNpcFace != null) _legacyNpcFace.Visible = false;
            return;
        }
        _legacyNpcFace ??= new DXImageControl
        {
            LibraryFile = LibraryFile.NPCImage,
            FixedSize = true,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        _legacyNpcFace.Index = _legacyNpcFaceFrame;
        var size = MirSkin.GetSize(LibraryFile.NPCImage, _legacyNpcFaceFrame);
        _legacyNpcFace.Size = size;
        // 原版 NPCIMG 帧绘制在 NPC 对话窗局部坐标 (40,30)。
        _legacyNpcFace.Location = new Vector2I(40, 30);
        if (_legacyNpcFace.GetParent() == null) AddControl(_legacyNpcFace);
        _legacyNpcFace.Visible = true;
    }
    /// <summary>
    /// 诊断为「链接到底在屏幕哪里」：按 ButtonID 汇总字形命中区，换算成**屏幕**矩形打印。
    /// 选项文本形如 `[出售:2]物品`，链接只覆盖方括号里的锚点，后缀是普通文字；
    /// 靠肉眼估坐标极易点到后缀而静默无响应。此日志给出可直接点击的中心点。
    /// </summary>
    private void LogLegacyLinkRects()
    {
        if (_text?.ButtonAreas == null || _text.ButtonAreas.Count == 0) return;
        var byId = new Dictionary<int, Rect2>();
        foreach (var (rect, id) in _text.ButtonAreas)
        {
            if (id < 0) continue;
            byId[id] = byId.TryGetValue(id, out var acc) ? acc.Merge(rect) : rect;
        }
        var origin = _text.GetGlobalTransformWithCanvas().Origin;
        foreach (var kv in byId.OrderBy(k => k.Key))
        {
            var r = kv.Value;
            var center = origin + r.Position + r.Size * 0.5f;
            GD.Print($"[NpcLinkRect] id={kv.Key} local=({r.Position.X:F0},{r.Position.Y:F0}) {r.Size.X:F0}x{r.Size.Y:F0} "
                + $"screenCenter=({center.X:F0},{center.Y:F0})");
        }
    }

    private static readonly Color[] LegacyFColorPalette =
    {
        Color.Color8(0x00, 0x00, 0x00),
        Color.Color8(0xFF, 0x00, 0x00),
        Color.Color8(0x00, 0x80, 0x00),
        Color.Color8(0x80, 0x80, 0x00),
        Color.Color8(0x80, 0x80, 0x80),
        Color.Color8(0x80, 0x00, 0x00),
        Color.Color8(0x00, 0x80, 0x80),
        Color.Color8(0x00, 0x00, 0x80),
        Color.Color8(0xC0, 0xC0, 0xC0),
        Color.Color8(0x80, 0x00, 0x80),
        Color.Color8(0x00, 0xFF, 0x00),
        Color.Color8(0x00, 0x00, 0xFF),
        Color.Color8(0xFF, 0xFF, 0xFF),
        Color.Color8(0xFF, 0x00, 0xFF),
        Color.Color8(0x00, 0xFF, 0xFF),
        Color.Color8(0xFF, 0xFF, 0x00),
    };

    public override void Close()
    {
        base.Close();
        GameScene.Game?.SendNPCClose();
    }
}
