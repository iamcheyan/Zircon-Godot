using System;
using System.Collections.Generic;
using Godot;
using System.Linq;
using Library;
using ZirconClient.Scripts;

namespace ZirconClient.Controls;

/// <summary>原版 TradeDialog(Interface 125)：双方 5×2 物品区、金币、确认状态。</summary>
public partial class TradeDialog : DXWindow
{
    private readonly DXImageControl _background;
    private readonly DXButton _closeButton;
    /// <summary>legacy（EI F1050）布局已应用；用于关闭热区等「原版不做事」的行为分支。</summary>
    private bool _legacyEiLayout;
    private readonly DXItemGrid _playerGrid;
    private readonly DXItemGrid _userGrid;
    private readonly ClientUserItem[] _playerItems = new ClientUserItem[10];
    private readonly Dictionary<(GridType Grid, int Slot), ClientUserItem> _pendingSources = new();
    private readonly DXLabel _userGold;
    private readonly DXLabel _playerGold;
    private DXButton _confirm;

    public TradeDialog()
    {
        HasTitle = false; HasFooter = false; Movable = true; Size = new Vector2I(428, 244);
        _background = new DXImageControl { LibraryFile = LibraryFile.Interface, Index = 125, FixedSize = true, Size = Size, MouseFilter = MouseFilterEnum.Ignore };
        AddControl(_background);
        _closeButton = new DXButton { LibraryFile = LibraryFile.Interface, Index = 15 };
        _closeButton.Location = new Vector2I((int)Size.X - (int)_closeButton.Size.X - 3, 3);
        // 原版该热区命中后「只播音 + 消费点击」，窗口不关
        // （trade-window-render-evidence.json::buttons.close.behavior）。
        // 且其窗口相对坐标 (532,350) 在 484 宽的窗口矩形之外，原版窗口命中测试
        //  0x42AAB0 按窗口 rect 分派 → 该热区实际不可达。
        // legacy 下按原版：不关窗（Esc / WindowManager.CloseTop 仍是关闭入口）。
        _closeButton.MouseClick += (o, e) => { if (_legacyEiLayout) return; CloseTrade(); };
        AddControl(_closeButton);
        AddControl(new DXLabel { Text = Lang.TradeUi349Label, FontSize = 10, TextColour = new Color(1f, .85f, .3f), DrawOutline = true, OutlineColour = Colors.Black, Align = HorizontalAlignment.Center, VAlign = VerticalAlignment.Center, AutoSize = false, Location = new Vector2I(0, 8), Size = new Vector2I(428, 18), IsControl = false });
        AddControl(new DXLabel { Text = Lang.TradeDialogUserLabel, FontSize = 11, TextColour = new Color(1f, .85f, .3f), Align = HorizontalAlignment.Center, AutoSize = false, Size = new Vector2I(186, 20), Location = new Vector2I(15, 38), IsControl = false });
        AddControl(new DXLabel { Text = Lang.TradeDialogPlayerLabel, FontSize = 11, TextColour = new Color(1f, .85f, .3f), Align = HorizontalAlignment.Center, AutoSize = false, Size = new Vector2I(186, 20), Location = new Vector2I(226, 38), IsControl = false });
        _userGrid = new DXItemGrid { GridSize = new Vector2I(5, 2), Location = new Vector2I(15, 73), GridType = GridType.TradeUser, Linked = true, GridPadding = 1, Border = false }; AddControl(_userGrid);
        BindTradeSources();
        _playerGrid = new DXItemGrid { GridSize = new Vector2I(5, 2), Location = new Vector2I(226, 73), GridType = GridType.TradePlayer, ItemGrid = _playerItems, ReadOnly = true, GridPadding = 1, Border = false }; AddControl(_playerGrid);
        AddControl(new DXLabel { Text = Lang.TradeDialogGoldLabel, FontSize = 8, TextColour = new Color(1f, .85f, .3f), Location = new Vector2I(11, 168), Size = new Vector2I(58, 16), IsControl = false });
        AddControl(new DXLabel { Text = Lang.TradeDialogGoldLabel, FontSize = 8, TextColour = new Color(1f, .85f, .3f), Location = new Vector2I(222, 168), Size = new Vector2I(58, 16), IsControl = false });
        _userGold = AddValue("0", 75, 168); _playerGold = AddValue("0", 286, 168);
        _userGold.IsControl = true;
        _userGold.MouseClick += (o, e) =>
        {
            if (GameScene.Game?.IsObserver == true) return;
            long available = GameScene.Game?.Currencies?.FirstOrDefault(x => x?.Info?.Type == CurrencyType.Gold)?.Amount ?? 0;
            if (!CanOfferGold(available)) return;
            long revision = JournalRevision;
            var dialog = new ItemAmountDialog(Lang.TradeGoldLabel, available, 1, amount =>
            {
                long current = GameScene.Game?.Currencies?.FirstOrDefault(x => x?.Info?.Type == CurrencyType.Gold)?.Amount ?? 0;
                if (GameScene.Game?.TradePromptCurrent(this, revision) == true && CanOfferGold(current) && amount <= current)
                {
                    _awaitingGoldAck = true;
                    JournalRevision++;
                    GameScene.Game.SendTradeGold(amount);
                }
            });
            WindowManager.Open(dialog, GameScene.Game?.UILayer ?? GetParent());
        };
        _confirm = new DXButton { Text = Lang.TradeConfirmLabel, FontSize = 10, LibraryFile = LibraryFile.Interface, Index = -1, Location = new Vector2I(126, 203), Size = new Vector2I(80, 25) };
        _confirm.MouseClick += (o, e) =>
        {
            if (GameScene.Game?.IsObserver == true) return;
            _confirm.Enabled = false;
            GameScene.Game?.SendTradeConfirm();
        }; AddControl(_confirm);
    }

    private DXLabel AddValue(string text, int x, int y)
    {
        var label = new DXLabel { Text = text, FontSize = 10, TextColour = Colors.White, DrawOutline = true, OutlineColour = Colors.Black, Align = HorizontalAlignment.Right, AutoSize = false, Size = new Vector2I(130, 16), Location = new Vector2I(x, y), IsControl = false }; AddControl(label); return label;
    }
    public void OpenTrade(string name) { JournalRevision++; JournalTrading = true; Text = name; _confirm.Enabled = true; WindowManager.Open(this, GameScene.Game?.UILayer ?? GetParent()); }
    /// <summary>
    /// 对方请求交易时的确认面板。同组队/行会邀请一样必须去重：服务端可重复发
    /// S.TradeRequest（对方反复点交易），每次 new 一块面板会让**多个确认框叠在
    /// 同一位置**（用户报告的「重复弹出/重复出现」）。旧面板先摘除再建新的。
    /// </summary>
    private DXControl _requestPanel;
    public void ShowRequest(string name)
    {
        if (_requestPanel != null)
        {
            RemoveControl(_requestPanel);
            _requestPanel.QueueFree();
        }
        var panel = new DXControl { Location = new Vector2I(12, 36), Size = new Vector2I(300, 72), BackColour = new Color(.05f, .03f, .02f, .98f), Border = true, BorderColour = new Color(1f, .75f, .25f) };
        _requestPanel = panel;
        panel.AddControl(new DXLabel { Text = $"{name ?? Lang.GroupUnknownLabel} 请求交易", Location = new Vector2I(8, 7), Size = new Vector2I(280, 20), IsControl = false });
        var yes = new DXButton { Text = Lang.GroupAcceptLabel, Location = new Vector2I(60, 38), Size = new Vector2I(70, 24), Index = -1 };
        yes.MouseClick += (o, e) => { GameScene.Game?.SendTradeRequestResponse(true); RemoveControl(panel); panel.QueueFree(); _requestPanel = null; };
        var no = new DXButton { Text = Lang.GroupDeclineLabel, Location = new Vector2I(170, 38), Size = new Vector2I(70, 24), Index = -1 };
        // 拒绝后服务器不会再发 TradeOpen；请求面板所在的交易窗必须一起关掉，
        // 否则会留下一个空的交易窗口（JournalTrading 仍未开始，Close 不会回发 TradeClose）。
        no.MouseClick += (o, e) => {
            GameScene.Game?.SendTradeRequestResponse(false);
            RemoveControl(panel);
            panel.QueueFree();
            _requestPanel = null;
            WindowManager.Close(this);
        };
        panel.AddControl(yes); panel.AddControl(no); AddControl(panel);
        // 确认面板挂在交易窗内部；交易窗默认隐藏（DXWindow 构造 Visible=false）。
        // 不显式打开时，对方收到 S.TradeRequest 后看不到确认面板，无法接受/拒绝。
        WindowManager.Open(this, GameScene.Game?.UILayer ?? GetParent());
    }
    public void SetOtherItem(ClientUserItem item)
    {
        if (item == null) return;
        int slot = Array.FindIndex(_playerItems, x => x == null);
        if (slot < 0) return;
        JournalRevision++;
        _playerItems[slot] = item;
        _playerGrid.RefreshGrid();
    }
    /// <summary>原版 S.TradeAddGold：刷新本地玩家提交的金币。</summary>
    public void SetPlayerGold(long gold) { JournalRevision++; _awaitingGoldAck = false; _userGold.Text = gold.ToString("#,##0"); }

    /// <summary>原版 S.TradeGoldAdded：刷新交易对方的金币。</summary>
    public void SetOtherGold(long gold) { JournalRevision++; _playerGold.Text = gold.ToString("#,##0"); }

    public bool AuditGoldRouting(out string details)
    {
        SetPlayerGold(1234);
        SetOtherGold(5678);
        details = $"player={_userGold.Text} other={_playerGold.Text}";
        bool valid = _userGold.Text == "1,234" && _playerGold.Text == "5,678";
        _userGold.Text = Lang.TradeGoldLabel2;
        _playerGold.Text = Lang.TradeGoldLabel2;
        return valid;
    }
    public static bool CanOfferGold(long amount) => amount > 0;

    /// <summary>旧版 EI F1050：484×330，双方各 5×6 格。</summary>
    public void ApplyLegacyEiLayout()
    {
        _legacyEiLayout = true;
        Size = new Vector2I(484, 330);
        _background.LibraryFile = LibraryFile.GameInter;
        _background.Index = 1050;
        _background.FixedSize = true;
        _background.StretchImage = false;
        _background.Size = MirSkin.GetSize(LibraryFile.GameInter, 1050);
        // 与 InventoryDialog/CharacterDialog/GroupDialog/QuestDialog/MagicDialog/ConfigDialog
        // 相同的约定：把该帧 alpha 可见区原点对齐到窗口 (0,0)。
        // 素材实测 F1050 画布 512x512、alpha bbox (14,91)-(497,421)，故取 -(14,91)。
        _background.Location = new Vector2I(-14, -91);
        _closeButton.LibraryFile = LibraryFile.GameInter;
                // 原版关闭钮实参 (arg2,arg3,arg8) = (161,162,-1)、arg9=0：
        // 普通态与悬停态都不画帧（✕ 美术已烘焙进该窗口背景帧，见报告 §10/§10.1 的模板搜索证据），
        // 只有按下态画 arg3=162。
        _closeButton.Index = -1;
        _closeButton.HoverIndex = -1;
        _closeButton.PressedIndex = 162;
        _closeButton.Modulate = new Color(1, 1, 1, 0);  // 不绘制（含 fallback 底色框）
        // 原版关闭键是**不可见热区**，位置 (x+0x214, y+0x15E) = (532,350)
        // （trade-window-render-evidence.json::buttons.close.args：
        //   0x417550(0, 161, 162, 532, 350, 0, 1, -1, 0) @ 0x415A4D-0x415A6D）。
        // 该坐标**超出 484x330 的 UI 矩形**，也超出 F1050 的可见美术区 (483x330) ——
        // 这是原版设计：证据 conclusions 明写
        //   \"the UI hit rect is only 484x330, so the art overflows the rect\"、
        //   \"close/accept/cancel button art ... is baked into frame 1050\"、
        //   \"buttons are never drawn\"（button render 0x417640 零直接 xref）。
        // 即：按钮图形在贴图里，代码只放热区。故此处按证据值放热区，不画按钮。
        //
        // 原版 close 命中后「只播音 + 消费点击」、窗口不关（buttons.close.behavior），
        // 且该热区在窗口矩形之外不可达。2026-09-30 起 legacy 下按原版**不关窗**
        // （见构造函数里的守卫）；关闭入口保留 Esc / WindowManager.CloseTop。
        _closeButton.Location = new Vector2I(532, 350);
        _closeButton.Size = new Vector2I(28, 26);
        // 证据给的是**首格**左上角（trade-window-render-evidence.json：
        // 左 (x+0x15,y+0x30)..(x+0xC9,y+0x108) = (21,48)-(201,264)，右 (253,48)-(397,264)，
        // cell 36x36、stride 36、5 列 x 6 行）。
        // 我方 DXItemGrid 的格子按 GridPadding 内缩，故首格 = 网格原点 + padding(1,1)，
        // 网格原点应为 (20,47) / (252,47)。原值 (14,91)/(246,91) 使首格落在 (15,92)/(247,92)，
        // 相对证据偏 (-6,+44)。
        _userGrid.GridSize = new Vector2I(5, 6);
        BindTradeSources();
        _userGrid.Location = new Vector2I(20, 47);
        // 证据 stride = 36（不是 37）：见 DXItemGrid.LegacyCellStep 的说明。
        _userGrid.LegacyCellStep = 36;
        _playerGrid.GridSize = new Vector2I(5, 6);
        _playerGrid.Location = new Vector2I(252, 47);
        _playerGrid.LegacyCellStep = 36;
        _userGrid.RefreshGrid();
        _playerGrid.RefreshGrid();
        // 原版 accept/cancel 是**不可见热区**，图形烘焙在 F1050 贴图里
        // （trade-window-render-evidence.json::buttons，click_handler_0x416EF0_flow）：
        //   accept 帧 1061/1062 @ (x+0xB9, y+0x14C) = (185,332) 48x20
        //          命中 -> 发 msg 0x406（= TradeConfirm）+ 置 [+0x13644]=1 finalize
        //   cancel 帧 1064/1065 @ (x+0xE1, y+0x14C) = (225,332)
        //          1064/1065 在 GameInter.wil 里 **MISSING** -> 原版就是不可见热区 + 仅音效
        //   state_gate: [+0x13644]!=0 之后不再接受点击
        // 我方原先只有一个可见文字按钮 _confirm @(126,203)，位置无证据支撑且与贴图里的
        // 烘焙按钮不重合，故改为与原版一致：隐藏 _confirm，放两个不可见热区。
        _confirm.Visible = false;
        EnsureLegacyTradeButtons();
        UpdateClientAreaForLegacySkin();
    }

    private DXButton _legacyAccept, _legacyCancel;

    /// <summary>原版 accept/cancel 热区（图形在 F1050 里，此处不绘制）。</summary>
    private void EnsureLegacyTradeButtons()
    {
        if (_legacyAccept == null)
        {
            _legacyAccept = new DXButton { LibraryFile = LibraryFile.GameInter, Index = 1061, HoverIndex = 1062, PressedIndex = 1062, Size = new Vector2I(48, 20) };
            // 命中即确认（对应原版 msg 0x406）；_confirm.Enabled 由服务端 Unlock 控制。
            _legacyAccept.MouseClick += (_, _) => { if (_confirm.Enabled) { _confirm.Enabled = false; GameScene.Game?.SendTradeConfirm(); } };
            AddControl(_legacyAccept);
        }
        if (_legacyCancel == null)
        {
            // 原版 cancel 帧 1064/1065 在 WIL 里不存在、行为是「仅音效并消费点击」，
            // 即**有意无功能**；此处忠实保留为不做事的热区，不臆造取消逻辑。
            _legacyCancel = new DXButton { LibraryFile = LibraryFile.GameInter, Index = -1, Size = new Vector2I(48, 20) };
            AddControl(_legacyCancel);
        }
        _legacyAccept.Location = new Vector2I(185, 332);
        _legacyCancel.Location = new Vector2I(225, 332);
        _legacyAccept.Modulate = new Color(1, 1, 1, 0);
        _legacyCancel.Modulate = new Color(1, 1, 1, 0);
        _legacyAccept.Visible = true;
        _legacyCancel.Visible = true;
    }

    public bool AuditLegacyEiLayout(out string details)
    {
        bool ok = Size == new Vector2I(484, 330)
            && _background.LibraryFile == LibraryFile.GameInter && _background.Index == 1050
            && _userGrid.GridSize == new Vector2I(5, 6)
            && _playerGrid.GridSize == new Vector2I(5, 6)
            && _userGrid.Location == new Vector2(20, 47)
            && _playerGrid.Location == new Vector2(252, 47)
            // 证据 stride = 36；首格 = 原点 + padding(1,1) = (21,48)/(253,48)。
            && _userGrid.LegacyCellStep == 36 && _playerGrid.LegacyCellStep == 36
            // 关闭键为原版不可见热区，位置 (532,350)（超出 484x330 UI 矩形属原版设计，
            // 按钮图形烘焙在 F1050 里）。
            && _closeButton.Location == new Vector2(532, 350)
            // 原版 accept/cancel 不可见热区（图形烘焙在 F1050 里）：
            // accept F1061/1062 @(185,332) 48x20、cancel F1064/1065 @(225,332)。
            && !_confirm.Visible
            && _legacyAccept != null && _legacyAccept.Location == new Vector2I(185, 332)
            && _legacyAccept.Index == 1061 && _legacyAccept.Size == new Vector2I(48, 20)
            && _legacyCancel != null && _legacyCancel.Location == new Vector2I(225, 332)
            && _legacyCancel.Size == new Vector2I(48, 20);
        // details 里同时给出首格（= 原点 + padding），便于与证据的 (21,48)/(253,48) 直接比对。
        details = $"size={Size} frame={_background.Index} bg={_background.Location} userGrid={_userGrid.GridSize}@{_userGrid.Location} playerGrid={_playerGrid.GridSize}@{_playerGrid.Location} close={_closeButton.Location} accept={_legacyAccept?.Location}#{_legacyAccept?.Index} cancel={_legacyCancel?.Location}";
        return ok;
    }
    public void Unlock() { JournalRevision++; _confirm.Enabled = true; }
    public void ClearTrade()
    {
        JournalRevision++; JournalTrading = false;
        _awaitingTradeAck.Clear();
        _awaitingGoldAck = false;
        for (int i = 0; i < _playerItems.Length; i++) _playerItems[i] = null;
        foreach (var cell in _userGrid.Cells ?? System.Array.Empty<DXItemCell>())
        {
            if (cell.LinkedSourceSlot >= 0)
            {
                var link = (cell.LinkedSourceGrid, cell.LinkedSourceSlot);
                var source = GetSourceCell(new CellLinkInfo { GridType = link.Item1, Slot = link.Item2 });
                if (!_pendingSources.TryGetValue(link, out var expected) || ShouldUnlockTradeSource(source?.Item, expected))
                    source?.UnlockForTrade();
                _pendingSources.Remove(link);
            }
            cell.Item = null;
            cell.LinkedSourceGrid = GridType.None;
            cell.LinkedSourceSlot = -1;
        }
        _playerGrid.RefreshGrid();
        _userGold.Text = "0";
        _playerGold.Text = "0";
        _confirm.Enabled = true;
        _pendingSources.Clear();
        WindowManager.Close(this);
    }

    public void ApplyTradeAddItem(Library.Network.ServerPackets.TradeAddItem packet)
    {
        var link = packet?.Cell;
        if (link == null) return;
        JournalRevision++;
        _awaitingTradeAck.Remove((link.GridType, link.Slot));
        var source = GetSourceCell(link);
        var key = (link.GridType, link.Slot);
        _pendingSources.TryGetValue(key, out var expectedSource);
        var target = _userGrid.Cells?.FirstOrDefault(c => c.LinkedSourceGrid == link.GridType && c.LinkedSourceSlot == link.Slot);
        if (!packet.Success)
        {
            if (target != null)
            {
                target.Item = null;
                target.LinkedSourceGrid = GridType.None;
                target.LinkedSourceSlot = -1;
                target.LinkChanged?.Invoke(target);
            }
            if (expectedSource == null || ShouldUnlockTradeSource(source?.Item, expectedSource))
                source?.UnlockForTrade();
            _pendingSources.Remove(key);
            return;
        }

        if (expectedSource != null && !ShouldUnlockTradeSource(source?.Item, expectedSource))
        {
            _pendingSources.Remove(key);
            return;
        }
        if (source == null || target == null)
        {
            // 成功回包可能晚于窗口清理/重复回包；来源不能因找不到展示格而永久保持交易锁。
            if (expectedSource == null || ShouldUnlockTradeSource(source?.Item, expectedSource))
                source?.UnlockForTrade();
            _pendingSources.Remove(key);
            return;
        }
        DXItemCell.SetCellItem(target, new ClientUserItem(source.Item, Math.Clamp(link.Count, 1, source.Item.Count)));
        target.RefreshItem();
        source.Locked = true;
        source.UpdateBorder();
    }

    private static DXItemCell GetSourceCell(CellLinkInfo link)
    {
        var game = GameScene.Game;
        if (game == null || link == null) return null;
        var cells = link.GridType switch
        {
            GridType.Inventory => game.InventoryCells,
            GridType.Equipment => game.EquipmentCells,
            GridType.Storage => game.StorageCells,
            GridType.PartsStorage => game.PartsStorageCells,
            GridType.CompanionInventory => game.CompanionInventoryCells,
            GridType.CompanionEquipment => game.CompanionEquipmentCells,
            _ => System.Array.Empty<DXItemCell>(),
        };
        if (link.GridType == GridType.Inventory) return cells.FirstOrDefault(c => c?.Slot == link.Slot && !c.IsLegacyFootprintPlaceholder);
        return link.Slot >= 0 && link.Slot < cells.Length ? cells[link.Slot] : null;
    }

    public bool TryRouteItem(DXItemCell source)
    {
        if (GameScene.Game?.IsObserver == true) return false;
        var target = _userGrid.Cells?.FirstOrDefault(c => c.Item == null && c.LinkedSourceSlot < 0);
        if (target == null || source?.Item == null || source.GridType is not (GridType.Inventory or GridType.Storage or GridType.PartsStorage or GridType.Equipment) ||
            source.Item.Flags.HasFlag(UserItemFlags.Marriage)) return false;
        source.MoveItem(target);
        return true;
    }
    public static bool ShouldUnlockTradeSource(ClientUserItem current, ClientUserItem expected)
        => ReferenceEquals(current, expected);
    // 原版 OnIsVisibleChanged：关闭窗口时清除链接，且仅非观察者且交易中才发 TradeClose。
    private void CloseTrade()
    {
        WindowManager.Close(this);
    }

    /// <summary>
    /// 任何关闭路径（✕ 热区、Escape、WindowManager.CloseTop）都必须通知服务端，
    /// 否则对端窗口与服务端 TradePartner 会一直保留。ClearTrade 已先把
    /// JournalTrading 置 false，因此收到 S.TradeClose 引起的关闭不会回发。
    /// </summary>
    public override void Close()
    {
        if (JournalTrading && GameScene.Game?.IsObserver != true)
            GameScene.Game?.SendTradeClose();
        base.Close();
    }
}
