using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Library;
using ZirconClient.Scripts;
using S = Library.Network.ServerPackets;

namespace ZirconClient.Controls;

public partial class TradeDialog : DXWindow
{
    // PlayerObject.TradeAddItem caps offers at 15 per side. F1050 has more painted cells.
    private const int OfferLimit = 15;
    private const int LegacyColumns = 5, LegacyPaintedRows = 6, LegacyStep = 36;
    private static readonly Vector2I LegacyCellSize = new(34, 34);
    // Original GameInter.wil F1050: first interiors at (36,139) and (268,139),
    // minus the alpha origin (14,91). Adjacent interiors leave 2px baked seams.
    private static readonly Vector2I LegacyUserOrigin = new(22, 48), LegacyPlayerOrigin = new(254, 48);
    private readonly DXImageControl _background;
    private readonly DXButton _closeButton, _confirm;
    private readonly DXItemGrid _playerGrid, _userGrid;
    private readonly ClientUserItem[] _playerItems = new ClientUserItem[OfferLimit];
    private readonly Dictionary<(GridType Grid, int Slot), ClientUserItem> _pendingSources = new();
    private readonly DXLabel _title, _userName, _playerName, _userGoldTitle, _playerGoldTitle, _userGold, _playerGold;
    private DXControl _requestPanel;
    private bool _confirmed;
    private long _offeredGold;
    private DXControl _unusedLegacyRows;

    public TradeDialog()
    {
        HasTitle = false;
        HasFooter = false;
        ShowCloseButton = false;
        Movable = true;
        Size = new Vector2I(428, 282);
        _background = new DXImageControl { LibraryFile = LibraryFile.Interface, Index = 125, FixedSize = true, StretchImage = true, Size = Size, MouseFilter = MouseFilterEnum.Ignore };
        AddControl(_background);
        _closeButton = new DXButton { LibraryFile = LibraryFile.Interface, Index = 15, TooltipText = Lang.CommonControlClose };
        _closeButton.Location = new Vector2I((int)Size.X - (int)_closeButton.Size.X - 3, 3);
        _closeButton.MouseClick += (_, _) => WindowManager.Close(this);
        AddControl(_closeButton);

        _title = AddLabel(Lang.TradeUi349Label, 0, 8, 428, 18);
        _userName = AddLabel(Lang.TradeDialogUserLabel, 15, 38, 186, 20);
        _playerName = AddLabel(Lang.TradeDialogPlayerLabel, 226, 38, 186, 20);
        _userGrid = new DXItemGrid { GridSize = new Vector2I(5, 3), Location = new Vector2I(15, 73), GridType = GridType.TradeUser, Linked = true, GridPadding = 1, Border = false };
        AddControl(_userGrid);
        BindTradeSources();
        _playerGrid = new DXItemGrid { GridSize = new Vector2I(5, 3), Location = new Vector2I(226, 73), GridType = GridType.TradePlayer, ItemGrid = _playerItems, ReadOnly = true, GridPadding = 1, Border = false };
        AddControl(_playerGrid);
        _userGoldTitle = AddLabel(Lang.TradeDialogGoldLabel, 11, 206, 58, 16);
        _playerGoldTitle = AddLabel(Lang.TradeDialogGoldLabel, 222, 206, 58, 16);
        _userGold = AddLabel("0", 75, 206, 130, 16, HorizontalAlignment.Right);
        _playerGold = AddLabel("0", 286, 206, 130, 16, HorizontalAlignment.Right);
        _userGold.IsControl = true;
        _userGold.TooltipText = Lang.TradeGoldLabel;
        _userGold.MouseClick += (_, _) => PromptForGold();
        _confirm = new DXButton { Type = DXButton.ButtonType.SmallButton, Text = Lang.TradeConfirmLabel, FontSize = 10, Location = new Vector2I(126, 241), Size = new Vector2I(110, 25) };
        _confirm.MouseClick += (_, _) =>
        {
            var game = GameScene.Game;
            if (game?.TradePromptCurrent(this, JournalRevision) != true) return;
            _confirmed = true;
            JournalRevision++;
            UpdateTradeControls();
            game.SendTradeConfirm();
        };
        AddControl(_confirm);
        UpdateTradeControls();
    }

    private DXLabel AddLabel(string text, int x, int y, int width, int height, HorizontalAlignment align = HorizontalAlignment.Center)
    {
        var label = new DXLabel
        {
            Text = text, FontSize = 10, TextColour = Colors.White, DrawOutline = true,
            Align = align, VAlign = VerticalAlignment.Center, AutoSize = false, Clip = true,
            Size = new Vector2I(width, height), Location = new Vector2I(x, y), IsControl = false,
        };
        AddControl(label);
        return label;
    }

    private static long GoldBalance(GameScene game) => game?.Currencies?.FirstOrDefault(x => x?.Info?.Type == CurrencyType.Gold)?.Amount ?? 0;

    private void PromptForGold()
    {
        var game = GameScene.Game;
        long revision = JournalRevision;
        long available = GoldBalance(game);
        if (game?.TradePromptCurrent(this, revision) != true || available <= _offeredGold) return;

        // The server accepts only an increase to the total offer, never a delta or withdrawal.
        var dialog = new ItemAmountDialog(Lang.TradeGoldLabel, available, _offeredGold + 1, amount =>
        {
            if (!ReferenceEquals(game, GameScene.Game) || !game.TradePromptCurrent(this, revision)
                || amount <= _offeredGold || amount > GoldBalance(game)) return;
            _awaitingGoldAck = true;
            JournalRevision++;
            UpdateTradeControls();
            game.SendTradeGold(amount);
        });
        WindowManager.Open(dialog, game.UILayer ?? GetParent());
    }

    public void OpenTrade(string name)
    {
        RemoveRequest();
        JournalRevision++;
        JournalTrading = true;
        _confirmed = false;
        Text = name;
        _playerName.Text = name ?? Lang.TradeDialogPlayerLabel;
        UpdateTradeControls();
        WindowManager.Open(this, GameScene.Game?.UILayer ?? GetParent());
    }

    public void ShowRequest(string name)
    {
        if (JournalTrading) return;
        RemoveRequest(); // A repeated invitation replaces, rather than stacks over, the previous one.
        var panel = new DXControl { Size = Size, BackColour = new Color(.05f, .03f, .02f, .98f), Border = true, BorderColour = LegacyUiSkin.LegacyGold };
        _requestPanel = panel;
        int center = (int)Size.X / 2;
        int top = (int)Size.Y / 2 - 35;
        panel.AddControl(new DXLabel { Text = $"{name ?? Lang.GroupUnknownLabel} 请求交易", Location = new Vector2I(12, top), Size = new Vector2I((int)Size.X - 24, 24), Align = HorizontalAlignment.Center, VAlign = VerticalAlignment.Center, AutoSize = false, IsControl = false });
        var yes = new DXButton { Text = Lang.GroupAcceptLabel, Location = new Vector2I(center - 90, top + 35), Size = new Vector2I(80, 24) };
        yes.MouseClick += (_, _) => RespondToRequest(panel, true);
        var no = new DXButton { Text = Lang.GroupDeclineLabel, Location = new Vector2I(center + 10, top + 35), Size = new Vector2I(80, 24) };
        no.MouseClick += (_, _) => RespondToRequest(panel, false);
        panel.AddControl(yes);
        panel.AddControl(no);
        AddControl(panel);
        WindowManager.Open(this, GameScene.Game?.UILayer ?? GetParent());
    }

    private void RespondToRequest(DXControl panel, bool accept)
    {
        if (_requestPanel != panel) return;
        RemoveRequest();
        GameScene.Game?.SendTradeRequestResponse(accept);
        WindowManager.Close(this);
    }

    private void RemoveRequest()
    {
        if (_requestPanel == null) return;
        RemoveControl(_requestPanel);
        _requestPanel.QueueFree();
        _requestPanel = null;
    }

    public void SetOtherItem(ClientUserItem item)
    {
        if (!JournalTrading || item == null) return;
        int slot = Array.FindIndex(_playerItems, x => x == null);
        if (slot < 0) return;
        JournalRevision++;
        _playerItems[slot] = item;
        _playerGrid.Cells[slot].RefreshItem();
    }

    // S.TradeAddGold acknowledges our total; S.TradeGoldAdded supplies the peer's total.
    public void SetPlayerGold(long gold)
    {
        JournalRevision++;
        _awaitingGoldAck = false;
        _offeredGold = gold;
        _userGold.Text = gold.ToString("#,##0");
        UpdateTradeControls();
    }

    public void SetOtherGold(long gold) { JournalRevision++; _playerGold.Text = gold.ToString("#,##0"); }

    public bool AuditGoldRouting(out string details)
    {
        long previous = _offeredGold;
        string own = _userGold.Text, other = _playerGold.Text;
        bool awaiting = _awaitingGoldAck;
        SetPlayerGold(1234);
        SetOtherGold(5678);
        details = $"player={_userGold.Text} other={_playerGold.Text}";
        bool valid = _userGold.Text == 1234L.ToString("#,##0") && _playerGold.Text == 5678L.ToString("#,##0");
        _offeredGold = previous;
        _userGold.Text = own;
        _playerGold.Text = other;
        _awaitingGoldAck = awaiting;
        UpdateTradeControls();
        return valid;
    }

    public static bool CanOfferGold(long amount) => amount > 0;

    public void ApplyLegacyEiLayout()
    {
        Size = new Vector2I(484, 330);
        DrawChrome = false;
        DropShadow = false;
        _background.LibraryFile = LibraryFile.GameInter;
        _background.Index = 1050;
        _background.LegacyTextWindow = nameof(TradeDialog);
        _background.StretchImage = false;
        // Mir3-Research: artifacts/trade-frame1050.png, 512x512, alpha bbox (14,91)-(497,421).
        _background.Location = new Vector2I(-14, -91);
        _background.Size = new Vector2I(512, 512);

        // Pixel bounds in the alpha-normalized art, NOT the unreachable constructor hit zones
        // (532,350)/(185,332)/(225,332) in trade-window-render-evidence.json.
        PlaceBakedButton(_closeButton, new Vector2I(441, 290), new Vector2I(34, 34));
        PlaceBakedButton(_confirm, new Vector2I(359, 22), new Vector2I(97, 22));
        _confirm.Text = string.Empty;
        if (_confirm.Label != null) _confirm.Label.Text = string.Empty;
        _confirm.TooltipText = Lang.TradeConfirmLabel;

        _title.Visible = false;
        _userName.Location = new Vector2I(20, 23);
        _playerName.Location = new Vector2I(252, 23);
        _userName.Size = _playerName.Size = new Vector2I(102, 21);
        _userGoldTitle.Visible = _playerGoldTitle.Visible = false;
        // The visible black amount insets are at the foot of the panel, under the coin art.
        _userGold.Location = new Vector2I(23, 266);
        _playerGold.Location = new Vector2I(255, 266);
        _userGold.Size = _playerGold.Size = new Vector2I(143, 46);
        _userGold.TextPadding = _playerGold.TextPadding = new Vector2I(16, 0);
        _userGold.TextOffsetY = _playerGold.TextOffsetY = 8;

        PlaceLegacyGrid(_userGrid, LegacyUserOrigin);
        PlaceLegacyGrid(_playerGrid, LegacyPlayerOrigin);
        if (_unusedLegacyRows == null)
        {
            // Shade only the painted interiors of rows 4–6, leaving seams and trim intact.
            // These are art only: there are no extra offer cells or mouse targets.
            _unusedLegacyRows = new DXControl { IsControl = false, Size = Size };
            _unusedLegacyRows.BeforeDraw += (_, _) =>
            {
                var shade = new Color(0, 0, 0, .55f);
                foreach (var origin in new[] { LegacyUserOrigin, LegacyPlayerOrigin })
                    for (int row = OfferLimit / LegacyColumns; row < LegacyPaintedRows; row++)
                        for (int col = 0; col < LegacyColumns; col++)
                            _unusedLegacyRows.DrawRect(new Rect2(origin + new Vector2I(col * LegacyStep, row * LegacyStep), LegacyCellSize), shade);
            };
            AddControl(_unusedLegacyRows);
        }
        _requestPanel?.BringToFront();
        UpdateClientAreaForLegacySkin();
        UpdateTradeControls();
    }

    private static void PlaceLegacyGrid(DXItemGrid grid, Vector2I origin)
    {
        // The first cell is inset by GridPadding. Resize in place so offer links survive.
        var padding = Vector2I.One * (int)grid.GridPadding;
        grid.Location = origin - padding;
        grid.LegacyCellStep = LegacyStep;
        grid.LegacyCellSize = LegacyCellSize;
        grid.FitItemIcons = true;
    }

    private static bool MatchesLegacyGrid(DXItemGrid grid, Vector2I origin) =>
        grid.Cells.Length == OfferLimit && grid.LegacyCellStep == LegacyStep
        && grid.Cells.Select((cell, slot) => cell.Slot == slot && cell.Size == (Vector2)LegacyCellSize
            && grid.Position + cell.Position == (Vector2)(origin + new Vector2I(slot % LegacyColumns, slot / LegacyColumns) * LegacyStep)).All(ok => ok);

    private static void PlaceBakedButton(DXButton button, Vector2I location, Vector2I size)
    {
        button.FixedSize = true;
        button.LibraryFile = LibraryFile.GameInter;
        button.Index = -1;
        button.Location = location;
        button.Size = size;
    }

    public bool AuditLegacyEiLayout(out string details)
    {
        var bounds = new Rect2(Vector2.Zero, Size);
        bool ok = Size == new Vector2I(484, 330)
            && _background.LibraryFile == LibraryFile.GameInter && _background.Index == 1050
            && _background.Location == new Vector2I(-14, -91)
            && MatchesLegacyGrid(_userGrid, LegacyUserOrigin)
            && MatchesLegacyGrid(_playerGrid, LegacyPlayerOrigin)
            && _closeButton.Visible && bounds.Encloses(_closeButton.GetRect())
            && _confirm.Visible && bounds.Encloses(_confirm.GetRect())
            && !_confirm.GetRect().Intersects(_playerGrid.GetRect())
            && !_userGold.GetRect().Intersects(_userGrid.GetRect());
        details = $"size={Size} frame={_background.Index} bg={_background.Location} userGrid={_userGrid.GridSize}@{_userGrid.Location} playerGrid={_playerGrid.GridSize}@{_playerGrid.Location} close={_closeButton.GetRect()} confirm={_confirm.GetRect()} gold={_userGold.GetRect()}";
        return ok;
    }

    public void Unlock() { JournalRevision++; _confirmed = false; UpdateTradeControls(); }

    public void ClearTrade()
    {
        ResetTrade(); // Server close/disconnect must not echo C.TradeClose or decline a request.
        WindowManager.Close(this);
    }

    private void ResetTrade()
    {
        RemoveRequest();
        JournalRevision++;
        JournalTrading = false;
        _awaitingTradeAck.Clear();
        _awaitingGoldAck = false;
        _confirmed = false;
        _offeredGold = 0;
        Array.Clear(_playerItems);
        foreach (var cell in _userGrid.Cells)
        {
            if (cell.LinkedSourceSlot >= 0)
            {
                var link = (cell.LinkedSourceGrid, cell.LinkedSourceSlot);
                var source = GetSourceCell(new CellLinkInfo { GridType = link.Item1, Slot = link.Item2 });
                if (_pendingSources.TryGetValue(link, out var expected) && ShouldUnlockTradeSource(source?.Item, expected))
                    source?.UnlockForTrade();
            }
            ClearOfferCell(cell);
        }
        _playerGrid.RefreshGrid();
        _userGold.Text = _playerGold.Text = "0";
        _pendingSources.Clear();
        UpdateTradeControls();
    }

    public override void Close()
    {
        // Both the baked X and WindowManager.CloseTop (Esc) end an active negotiation.
        if (GameScene.Game is { IsObserver: false } game)
        {
            if (JournalTrading) game.SendTradeClose();
            else if (_requestPanel != null) game.SendTradeRequestResponse(false);
        }
        if (JournalTrading || _requestPanel != null) ResetTrade();
        base.Close();
    }

    public void ApplyTradeAddItem(S.TradeAddItem packet)
    {
        var link = packet?.Cell;
        if (!JournalTrading || link == null) return;
        JournalRevision++;
        var key = (link.GridType, link.Slot);
        _awaitingTradeAck.Remove(key);
        var source = GetSourceCell(link);
        _pendingSources.TryGetValue(key, out var expectedSource);
        var target = _userGrid.Cells.FirstOrDefault(c => c.LinkedSourceGrid == link.GridType && c.LinkedSourceSlot == link.Slot);
        if (!packet.Success || source?.Item == null || (expectedSource != null && !ShouldUnlockTradeSource(source.Item, expectedSource)))
        {
            if (target != null) ClearOfferCell(target);
            if (expectedSource != null && ShouldUnlockTradeSource(source?.Item, expectedSource)) source?.UnlockForTrade();
            _pendingSources.Remove(key);
        }
        else
        {
            // S.TradeOpen may be followed by already accepted offers (observer state replay).
            target ??= FindEmptyOfferCell();
            if (target != null)
            {
                target.LinkedSourceGrid = link.GridType;
                target.LinkedSourceSlot = link.Slot;
                DXItemCell.SetCellItem(target, new ClientUserItem(source.Item, Math.Clamp(link.Count, 1, source.Item.Count)));
                target.RefreshItem();
                _pendingSources[key] = source.Item;
                source.Locked = true;
                source.UpdateBorder();
            }
        }
        UpdateTradeControls();
    }

    private static void ClearOfferCell(DXItemCell cell)
    {
        cell.LinkedSourceGrid = GridType.None;
        cell.LinkedSourceSlot = -1;
        cell.Item = null;
        cell.RefreshItem();
    }

    private DXItemCell FindEmptyOfferCell() => _userGrid.Cells.FirstOrDefault(c => c.Item == null && c.LinkedSourceSlot < 0);

    private void UpdateTradeControls()
    {
        bool editable = JournalTrading && !_confirmed && GameScene.Game?.IsObserver != true;
        _confirm.Enabled = editable;
        _confirm.CanBePressed = editable && !JournalAwaitingAck;
        _userGold.IsControl = editable && !JournalAwaitingAck;
        if (_background.Index == 1050)
            _confirm.BackColour = _confirm.CanBePressed ? Colors.Transparent : new Color(0, 0, 0, .6f);
        foreach (var cell in _userGrid.Cells)
        {
            // Zircon has no remove-offer packet. Do not allow DXItemCell to clear occupied
            // links locally; that would hide an item the server is still going to transfer.
            cell.ReadOnly = !editable || JournalAwaitingAck || cell.LinkedSourceSlot >= 0;
        }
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
            _ => Array.Empty<DXItemCell>(),
        };
        if (link.GridType == GridType.Inventory) return cells.FirstOrDefault(c => c?.Slot == link.Slot && !c.IsLegacyFootprintPlaceholder);
        return link.Slot >= 0 && link.Slot < cells.Length ? cells[link.Slot] : null;
    }

    public bool TryRouteItem(DXItemCell source)
    {
        var target = FindEmptyOfferCell();
        if (target == null || target.ReadOnly || source is not { Locked: false, ReadOnly: false }
            || !source.CanLinkToSpecialGrid(GridType.TradeUser)) return false;
        source.MoveItem(target);
        return true;
    }

    public static bool ShouldUnlockTradeSource(ClientUserItem current, ClientUserItem expected)
        => ReferenceEquals(current, expected);
}
