using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Library;
using Library.SystemModels;
using ZirconClient.Scripts;

namespace ZirconClient.Controls;

/// <summary>原版 NPCGoodsDialog：227px 商品列表、7 行可视区域、滚动与购买。</summary>
public partial class NPCGoodsPanel : DXControl
{
    private readonly DXControl _list;
    private readonly DXVScrollBar _scroll;
    private readonly List<DXButton> _rows = new();
    private readonly List<NPCGood> _goods = new();
    private readonly DXButton _buy;
    private readonly DXButton _close;
    private readonly DXButton _sell;
    private readonly DXLabel _title;
    private ItemAmountDialog _purchasePrompt;
    private readonly DXCheckButton _guildFunds;
    private readonly LegacyWindowFrame _frame;
    private readonly List<CellLinkInfo> _sellLinks = new();
    private readonly List<CellLinkInfo> _pendingSellLinks = new();
    private readonly HashSet<ItemType> _sellableTypes = new();
    private bool _hasSellableTypes;
    private CurrencyInfo _currency;
    private int _selected = -1;

    // ── 旧版 EI 商店窗（窗口 id2）几何 ───────────────────────────────────────
    // 证据：store-window-render-evidence.json / store-window-content-verification-evidence.json
    //   · BUY uses GameInter F1000: 512x512 canvas with alpha bbox (106,102)-(406,409).
    //   · The decoded artwork's five slots start at (22,22) and repeat every 48px;
    //     the 46px offsets in content-verification evidence describe the simulator candidate.
    //   · Close and confirm hit rectangles: window-control-position-analysis.json.
    private bool _legacyEiLayout;
    private int _rowHeight = 43;
    private int _rowInsetY = 1;    // 首行在列表内的 y 偏移
    private int _visibleRows = 7;
    private int _rowWidth = 204;
    private DXImageControl _legacyBackground;

    public NPCGoodsPanel()
    {
        Size = new Vector2I(245, 402);
        _frame = new LegacyWindowFrame { Size = Size, HasTitle = true, HasFooter = true };
        AddControl(_frame);
        // legacy 背景（默认隐藏；ApplyLegacyEiLayout 时替换掉 _frame 的 Interface 外框）。
        _legacyBackground = new DXImageControl
        {
            LibraryFile = LibraryFile.GameInter,
            Index = 1000,
            FixedSize = true,
            StretchImage = false,
            Size = new Vector2I(300, 307),
            Location = new Vector2I(-106, -102),
            Visible = false,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        AddControl(_legacyBackground);
        _title = new DXLabel { Text = "商品", FontSize = 10, TextColour = new Color(1f, .85f, .3f), DrawOutline = true, OutlineColour = Colors.Black, Align = HorizontalAlignment.Center, VAlign = VerticalAlignment.Center, AutoSize = false, Location = new Vector2I(0, 4), Size = new Vector2I(245, DXWindow.TitleHeight - 4), IsControl = false };
        AddControl(_title);
        _list = new DXControl { Location = new Vector2I(9, 37), Size = new Vector2I(227, 302), Clip = true }; AddControl(_list);
        _scroll = new DXVScrollBar { Location = new Vector2I(217, 38), Size = new Vector2I(19, 301), VisibleSize = 302, Change = 43, HideWhenNoScroll = true };
        _scroll.UpButton.LibraryFile = LibraryFile.Interface; _scroll.UpButton.Index = 61;
        _scroll.DownButton.LibraryFile = LibraryFile.Interface; _scroll.DownButton.Index = 62;
        _scroll.PositionBar.LibraryFile = LibraryFile.Interface; _scroll.PositionBar.Index = 60;
        _scroll.ValueChanged += (o, e) => RefreshRows(); AddControl(_scroll);
        _list.MouseWheel += _scroll.DoMouseWheel;
        _buy = new DXButton { Text = "购买", Type = DXButton.ButtonType.Default, FontSize = 10, LibraryFile = LibraryFile.Interface, Index = -1, Location = new Vector2I(40, 359), Size = new Vector2I(80, 25), Enabled = false };
        _buy.MouseClick += (o, e) => BuySelected(); AddControl(_buy);
        _close = new DXButton
        {
            FixedSize = true, LibraryFile = LibraryFile.GameInter, PressedIndex = 1011,
            // F1000 already paints the idle X; only overlay its pressed frame.
            Location = new Vector2I(266, 270), Size = new Vector2I(28, 26), Visible = false,
            SuppressFallbackDraw = true, TooltipText = Lang.CommonControlClose,
        };
        _close.MouseClick += (_, _) =>
        {
            // EI window id 2 closes independently of the parent dialogue (id 9).
            CancelUnsubmittedLinks();
            GameScene.Game?.EndInventoryNpcSale();
            Visible = false;
        };
        AddControl(_close);
        VisibilityChanged += () => { if (!IsVisibleInTree()) CancelPurchasePrompt(); };
        _guildFunds = new DXCheckButton("使用行会资金:") { Location = new Vector2I(120, 362), Size = new Vector2I(110, 19), FontSize = 9, Enabled = false }; AddControl(_guildFunds);
        // 原版 BuySell 页的出售状态由独立 InventoryDialog.SellMode 负责；
        // 这里保留内部链接逻辑作为旧调用兼容，但不在商品面板绘制出售按钮。
        _sell = new DXButton
        {
            Text = "出售所选", FontSize = 9, LibraryFile = LibraryFile.Interface, Index = -1,
            Location = new Vector2I(150, 359), Size = new Vector2I(85, 25), Enabled = false, Visible = false
        };
        _sell.MouseClick += (o, e) => SellSelected();
        AddControl(_sell);
    }

    public override void _ExitTree()
    {
        CancelPurchasePrompt();
        base._ExitTree();
    }

    public void SetGoods(IEnumerable<NPCGood> goods, CurrencyInfo currency, IEnumerable<ItemType> sellableTypes = null)
    {
        CancelPurchasePrompt();
        ClearSaleVisuals(_sellLinks);
        _goods.Clear();
        if (goods != null) foreach (var good in goods) if (good?.Item != null) _goods.Add(good);
        _currency = currency ?? Globals.CurrencyInfoList?.Binding.FirstOrDefault(x => x.Type == CurrencyType.Gold);
        _sellableTypes.Clear();
        if (sellableTypes != null) _sellableTypes.UnionWith(sellableTypes);
        _hasSellableTypes = sellableTypes != null;
        _selected = -1;
        _sellLinks.Clear();
        // 已发送的 NPCSell 不能因 NPC 翻页而丢掉 pending；服务端的
        // ItemsChanged 可能在新页面响应之后到达，必须仍能解锁来源格。
        _buy.Enabled = false;
        _sell.Enabled = false;
        // 原版出售状态由独立 InventoryDialog.SellMode 绘制；商品面板只有购买区。
        _sell.Visible = false;
        _guildFunds.Checked = false;
        _guildFunds.Visible = !_legacyEiLayout && _currency?.Type == CurrencyType.Gold;
        _guildFunds.Enabled = _guildFunds.Visible && GameScene.Game?.HasGuild == true;
        _scroll.Value = 0;
        // legacy（旧版 EI 商店窗）的根尺寸/列表/按钮几何由 ApplyLegacyEiLayout 固定，
        // 这里不能按现代公式重算，否则会覆盖掉 F1000 五行布局。
        if (_legacyEiLayout)
        {
            _scroll.MaxValue = _goods.Count * _rowHeight;
            RefreshRows();
            Visible = _goods.Count > 0 || _hasSellableTypes;
            return;
        }
        int clientHeight = Math.Clamp(_goods.Count * 43 - 1, 42, 299);
        Size = new Vector2I(245, clientHeight + 100);
        _frame.Size = Size;
        _list.Size = new Vector2I(227, clientHeight);
        _scroll.Position = new Vector2(217, 38);
        _scroll.Size = new Vector2I(19, clientHeight - 2);
        _scroll.VisibleSize = clientHeight;
        _buy.Position = new Vector2(30, Size.Y - 43);
        _guildFunds.Position = new Vector2(120, Size.Y - 40);
        _sell.Position = new Vector2(150, Size.Y - 43);
        // This list pages in whole rows, unlike the pixel-scrolled DX version.
        _scroll.MaxValue = Math.Max(0, _goods.Count - _visibleRows) * _rowHeight + clientHeight;
        RefreshRows();
        Visible = _goods.Count > 0 || _hasSellableTypes;
    }

    /// <summary>
    /// 旧版 EI 商店窗（窗口 id2）的购买态（state0 BUY）几何。
    /// 详见类顶部 _legacyEiLayout 附近的证据注释。
    /// </summary>
    public void ApplyLegacyEiLayout()
    {
        CancelPurchasePrompt();
        _legacyEiLayout = true;
        _title.Visible = false;
        _close.Visible = true;
        _rowHeight = 48;
        _rowInsetY = 0;
        _visibleRows = 5;
        _rowWidth = 238;
        // 2026-10-04: 素材实测 F1000 alpha 可见区 300x307（wilsdk 解码 bbox
        // (106,102,406,409)），窗口原写 304 会切掉底部 3px 底框。
        Size = new Vector2I(300, 307);
        _frame.Visible = false;
        _legacyBackground.Visible = true;
        // Keep the rows aligned to the five slots baked into F1000.
        _list.Location = new Vector2I(21, 22);
        _list.Size = new Vector2I(240, 240);
        _scroll.Location = new Vector2I(264, 22);
        _scroll.Size = new Vector2I(19, 238);
        _scroll.VisibleSize = 240;
        _scroll.Change = _rowHeight;
        // close 帧 1010/1011 @ (266,270) 28x26；confirm 帧 1012/1013 @ (127,267) 48x20。
        _buy.Location = new Vector2I(127, 267);
        _buy.Size = new Vector2I(48, 20);
        _buy.LibraryFile = LibraryFile.GameInter;
        // The idle checkmark is baked into F1000; don't cover it with text or a fallback quad.
        _buy.Text = string.Empty;
        _buy.TooltipText = Lang.NPCGoodsPanelBuyLabel;
        _buy.PressedIndex = 1013;
        _buy.SuppressFallbackDraw = true;
        _guildFunds.Visible = false;
        _guildFunds.Checked = false;
        _scroll.MaxValue = _goods.Count * _rowHeight;
        RefreshRows();
    }

    public bool AuditLegacyEiLayout(out string details)
    {
        bool ok = _legacyEiLayout
            && Size == new Vector2I(300, 307)
            && _legacyBackground.Visible && !_frame.Visible && !_title.Visible
            && _close.Visible && _close.Location == new Vector2I(266, 270)
            && _close.Size == new Vector2I(28, 26) && _close.PressedIndex == 1011
            && _legacyBackground.LibraryFile == LibraryFile.GameInter
            && _legacyBackground.Index == 1000
            && _legacyBackground.Location == new Vector2I(-106, -102)
            && _rowHeight == 48
            && _visibleRows == 5
            && _rowWidth == 238
            && _list.Location == new Vector2I(21, 22)
            && _list.Size == new Vector2I(240, 240)
            && _scroll.Location == new Vector2I(264, 22)
            && _scroll.Size == new Vector2I(19, 238)
            && _scroll.VisibleSize == 240 && _scroll.Change == 48
            && _buy.Location == new Vector2I(127, 267)
            && _buy.Size == new Vector2I(48, 20)
            // 2026-10-01：原版 arg8=-1（换 F1012 美术已烘焙进 F1000）-> 端口不叠画，
            // 只保留按下态 1013。判据随之更正（原断言 _buy.Index==1012 编码的是叠画行为）。
            && _buy.Index == -1 && _buy.HoverIndex == -1 && _buy.PressedIndex == 1013;
        details = $"size={Size} frame={_legacyBackground.Index}@{_legacyBackground.Location} rows={_visibleRows} rowHeight={_rowHeight} list={_list.Location}/{_list.Size} buy={_buy.Location}/{_buy.Size}#{_buy.Index}";
        return ok;
    }

    /// <summary>
    /// 审计用：当前渲染出来的商品行（顺序 = good 下标，起点 <see cref="FirstVisibleRowIndex"/>）。
    /// 存在的意义是让实机验证能走**真实行按钮的双击路径**（DXControl.MouseDoubleClick →
    /// NPCGoodsPanel.BuySelected），而不是绕过 UI 直接调 GameScene.SendNPCBuy。
    /// </summary>
    public IReadOnlyList<DXButton> VisibleRows => _rows;

    /// <summary>审计用：第一个可见行的 good 下标（滚动位置 / 行高）。</summary>
    public int FirstVisibleRowIndex => _rowHeight > 0 ? _scroll.Value / _rowHeight : 0;

    /// <summary>审计用：当前选中的 good 下标（-1 = 未选中）。</summary>
    public int SelectedIndex => _selected;

    /// <summary>审计用：本页商品总数。</summary>
    public int GoodCount => _goods.Count;

    public bool TrySelectForSale(DXItemCell source)
    {
        // 原版 DXItemCell 的 NPC 买卖分支只在 GridType.Inventory 中切换
        // SelectedItems；伙伴背包右键仍走伙伴/普通物品处理，不会伪造 NPCSell。
        if (!Visible || !_hasSellableTypes || source?.Item == null || source.GridType != GridType.Inventory) return false;
        if (_hasSellableTypes && !_sellableTypes.Contains(source.Item.Info.ItemType)) return true;
        if (!source.Item.Info.CanSell || source.Item.Flags.HasFlag(UserItemFlags.Locked) ||
            source.Item.Flags.HasFlag(UserItemFlags.Worthless) || source.Item.Flags.HasFlag(UserItemFlags.Marriage)) return true;
        var existing = _sellLinks.FindIndex(x => x.GridType == source.GridType && x.Slot == source.Slot);
        if (existing >= 0)
        {
            _sellLinks.RemoveAt(existing);
            source.SaleSelected = false;
        }
        else
        {
            _sellLinks.Add(new CellLinkInfo { GridType = source.GridType, Slot = source.Slot, Count = source.Item.Count });
            // 原版通过 DXItemCell.SelectedChanged 显示出售选中边框；
            // Godot 的出售清单独立维护，因此使用独立 SaleSelected，不能
            // 改写表示普通拿起状态的全局 SelectedCell。
            source.SaleSelected = true;
        }
        _sell.Enabled = _sellLinks.Count > 0;
        return true;
    }

    public bool AuditSaleSelection(out string details)
    {
        var info = Globals.ItemInfoList?.Binding?.FirstOrDefault(x => x?.ItemType == ItemType.Weapon);
        if (info == null)
        {
            details = "no weapon ItemInfo in loaded database";
            return false;
        }
        info.ItemType = ItemType.Weapon;
        info.CanSell = true;
        info.StackSize = 10;
        var item = new ClientUserItem(info, 2);
        var cell = new DXItemCell
        {
            GridType = GridType.Inventory,
            Slot = 0,
            ItemGrid = new[] { item },
        };
        SetGoods(Array.Empty<NPCGood>(), null, new[] { ItemType.Weapon });
        bool first = TrySelectForSale(cell) && cell.SaleSelected;
        bool second = TrySelectForSale(cell) && !cell.SaleSelected;
        details = $"first={first} toggleOff={second} visible={Visible}";
        CancelUnsubmittedLinks();
        cell.QueueFree();
        return first && second;
    }

    public static bool CanAttemptPurchase(bool observer, int selected, int goodsCount)
        => !observer && selected >= 0 && selected < goodsCount;

    private void SellSelected()
    {
        if (_sellLinks.Count == 0) return;
        var links = _sellLinks.ToList();
        foreach (var link in links)
        {
            var source = (sourceGrid(link.GridType))
                .FirstOrDefault(c => c.GridType == link.GridType && c.Slot == link.Slot);
            if (source != null)
            {
                source.Locked = true;
                source.UpdateBorder();
            }
        }
        _pendingSellLinks.Clear();
        _pendingSellLinks.AddRange(links);
        GameScene.Game?.SendNPCSell(links);
        _sellLinks.Clear();
        _sell.Enabled = false;
    }

    private static DXItemCell[] sourceGrid(GridType grid) => grid switch
    {
        GridType.Inventory => GameScene.Game?.InventoryCells ?? Array.Empty<DXItemCell>(),
        GridType.CompanionInventory => GameScene.Game?.CompanionInventoryCells ?? Array.Empty<DXItemCell>(),
        _ => Array.Empty<DXItemCell>(),
    };

    public void ItemsChanged(IEnumerable<CellLinkInfo> links)
    {
        var keys = new HashSet<(GridType Grid, int Slot)>((links ?? Enumerable.Empty<CellLinkInfo>())
            .Where(x => x != null).Select(x => (x.GridType, x.Slot)));
        foreach (var link in _pendingSellLinks.Where(x => keys.Contains((x.GridType, x.Slot))).ToList())
        {
            FindSource(link)?.SaleSelected = false;
            GameScene.Game?.UnlockItemLink(link);
        }
        _pendingSellLinks.RemoveAll(x => keys.Contains((x.GridType, x.Slot)));
    }

    public List<CellLinkInfo> CancelUnsubmittedLinks()
    {
        CancelPurchasePrompt();
        var links = _sellLinks.ToList();
        ClearSaleVisuals(links);
        _sellLinks.Clear();
        _sell.Enabled = false;
        return links;
    }

    private static DXItemCell FindSource(CellLinkInfo link)
    {
        var cells = sourceGrid(link == null ? GridType.None : link.GridType);
        return cells.FirstOrDefault(c => c != null && c.Slot == link?.Slot);
    }

    private static void ClearSaleVisuals(IEnumerable<CellLinkInfo> links)
    {
        foreach (var link in links ?? Enumerable.Empty<CellLinkInfo>())
            FindSource(link)?.SaleSelected = false;
    }

    public List<CellLinkInfo> CancelAllLinks()
    {
        var links = CancelUnsubmittedLinks();
        ClearSaleVisuals(_pendingSellLinks);
        links.AddRange(_pendingSellLinks);
        _pendingSellLinks.Clear();
        return links;
    }

    private void RefreshRows()
    {
        foreach (var row in _rows) { _list.RemoveControl(row); row.QueueFree(); } _rows.Clear();
        int first = _scroll.Value / _rowHeight;
        for (int i = first; i < _goods.Count && i < first + _visibleRows; i++)
        {
            var good = _goods[i];
            long cost = good.CostFor(_currency, 1);
            var row = new DXButton
            {
                BorderColour = new Color(1f, .85f, .3f),
                // A row is a hit area, not an Interface skinned push button.
                LibraryFile = LibraryFile.GameInter, SuppressFallbackDraw = true, Clip = true,
                Location = new Vector2I(_legacyEiLayout ? 0 : 1, (i - first) * _rowHeight + _rowInsetY),
                Size = new Vector2I(_rowWidth, _legacyEiLayout ? 46 : 40),
                TooltipText = good.Item.Local(),
            };
            row.AddControl(CreateIcon(LibraryFile.StoreItem, good.Item.Image,
                _legacyEiLayout ? new Vector2I(6, 6) : new Vector2I(2, 2), 36));
            row.AddControl(new DXLabel
            {
                Text = good.Item.Local(), FontSize = 9, DrawOutline = true, Clip = true,
                Location = _legacyEiLayout ? new Vector2I(50, 4) : new Vector2I(41, 3),
                Size = new Vector2I(_legacyEiLayout ? 180 : 160, 17), IsControl = false,
            });
            var dropItem = _currency?.DropItem;
            row.AddControl(CreateIcon(dropItem == null ? LibraryFile.Inventory : LibraryFile.Ground,
                dropItem?.Image ?? 121, _legacyEiLayout ? new Vector2I(50, 25) : new Vector2I(187, 23), 16));
            // 旧版 NPCGoodsPanel.UpdateCosts：余额不足时价格变红，否则黄色。
            long balance = GameScene.Game?.Currencies.FirstOrDefault(x =>
                x?.Info == _currency || x?.Info?.Type == _currency?.Type)?.Amount ?? 0;
            bool afford = cost <= balance;
            row.AddControl(new DXLabel
            {
                Text = $"{cost:#,##0}", FontSize = 9,
                TextColour = afford ? new Color(1f, .85f, .3f) : Colors.Red,
                Location = _legacyEiLayout ? new Vector2I(70, 25) : new Vector2I(41, 26),
                Size = new Vector2I(_legacyEiLayout ? 150 : 143, _legacyEiLayout ? 17 : 13),
                Align = _legacyEiLayout ? HorizontalAlignment.Left : HorizontalAlignment.Right,
                Clip = true, IsControl = false,
            });
            // 旧版 UpdateColours 的 RequirementLabel：可装备/使用物品显示 Can use Item（青绿），
            // 否则 Cannot use Item（红）。
            if (!_legacyEiLayout && good.Item.ItemType is ItemType.Consumable or ItemType.Scroll or ItemType.Weapon
                or ItemType.Armour or ItemType.Helmet or ItemType.Necklace or ItemType.Bracelet
                or ItemType.Ring or ItemType.Shoes or ItemType.Poison or ItemType.Amulet
                or ItemType.DarkStone or ItemType.Bundle or ItemType.Torch)
            {
                bool canUse = GameScene.Game?.CanUseItem(new ClientUserItem(good.Item, 1)) == true;
                row.AddControl(new DXLabel
                {
                    Text = canUse ? Lang.GoodsCanUseItemLabel : Lang.GoodsCannotUseItemLabel,
                    FontSize = 8,
                    TextColour = canUse ? Colors.Aquamarine : Colors.Red,
                    Location = new Vector2I(41, 15), Size = new Vector2I(160, 11), Clip = true, IsControl = false,
                });
            }
            int index = i;
            row.MouseClick += (_, _) => SelectRow(index);
            row.MouseDoubleClick += (_, _) => { SelectRow(index); BuySelected(); };
            StyleRow(row, i == _selected);
            _list.AddControl(row); _rows.Add(row);
        }
    }

    private static DXImageControl CreateIcon(LibraryFile library, int index, Vector2I origin, int maxSize)
    {
        var size = MirSkin.GetSize(library, index);
        int largest = Math.Max(size.X, size.Y);
        if (largest > maxSize)
            size = new Vector2I(Math.Max(1, size.X * maxSize / largest), Math.Max(1, size.Y * maxSize / largest));
        return new DXImageControl
        {
            LibraryFile = library, Index = index, FixedSize = true, StretchImage = true,
            Location = origin + (new Vector2I(maxSize, maxSize) - size) / 2,
            Size = size, IsControl = false,
        };
    }

    private void SelectRow(int index)
    {
        if (_selected == index) return;
        CancelPurchasePrompt();
        _selected = index;
        _buy.Enabled = true;
        for (int i = 0; i < _rows.Count; i++)
            StyleRow(_rows[i], FirstVisibleRowIndex + i == index);
    }

    private static void StyleRow(DXButton row, bool selected)
    {
        row.Border = selected;
        row.BackColour = selected ? new Color(.22f, .16f, .07f, .55f) : Colors.Transparent;
    }

    private void CancelPurchasePrompt()
    {
        var prompt = _purchasePrompt;
        _purchasePrompt = null;
        if (!IsInstanceValid(prompt) || prompt.IsQueuedForDeletion()) return;
        if (WindowManager.OpenWindows.Contains(prompt)) WindowManager.Close(prompt);
        prompt.QueueFree();
    }

    private void BuySelected(Func<bool> stillCurrent = null)
    {
        if (!IsVisibleInTree() || stillCurrent?.Invoke() == false ||
            !CanAttemptPurchase(GameScene.Game?.IsObserver == true, _selected, _goods.Count)) return;
        var game = GameScene.Game;
        var good = _goods[_selected];
        if (game == null || game.IsObserver || good?.Item == null) return;

        CancelPurchasePrompt();
        var currency = _currency;
        bool useGuildFunds = _guildFunds.Visible && _guildFunds.Checked;
        long balance = game.Currencies.FirstOrDefault(x => x?.Info?.Type == (currency?.Type ?? CurrencyType.Gold))?.Amount ?? 0;
        if (useGuildFunds)
        {
            if (game.HasGuild == false) return;
            balance = game.GuildFunds;
        }

        long maxAmount = good.IsCurrencyGood ? long.MaxValue : Math.Max(1, good.Item.StackSize);
        maxAmount = good.MaxAmountFor(currency, balance, maxAmount);
        if (maxAmount <= 0)
        {
            // 原版：余额不足以购买时提示。
            GameScene.Game?.ReceiveChat($"你没有足够的{currency?.Name ?? "金币"}来购买'{good.Item.Local()}'。", MessageType.System);
            return;
        }

        if (!good.IsCurrencyGood && good.Item.Weight > 0)
        {
            int freeWeight = (game.PlayerStats?[Stat.BagWeight] ?? 0) - game.BagWeight;
            if (good.Item.ItemType is ItemType.Amulet or ItemType.Poison)
            {
                if (freeWeight < good.Item.Weight)
                {
                    GameScene.Game?.ReceiveChat($"你的负重不够，无法购买'{good.Item.Local()}'。", MessageType.System);
                    return;
                }
            }
            else
                maxAmount = Math.Min(maxAmount, Math.Max(0, freeWeight / good.Item.Weight));

            // 背包没有可用重量时不应打开一个 Amount=0 的确认框；原版超重时直接提示终止。
            if (maxAmount <= 0)
            {
                GameScene.Game?.ReceiveChat($"你的负重不够，无法购买'{good.Item.Local()}'。", MessageType.System);
                return;
            }
        }

        if (good.Item.StackSize > 1 || good.IsCurrencyGood)
        {
            long initial = good.IsCurrencyGood ? good.NormaliseCurrencyPurchaseAmount(currency, 1) : 1;
            if (game.UILayer == null) return;
            var amount = new ItemAmountDialog(Lang.NPCGoodsPanelBuyLabel, maxAmount, Math.Min(maxAmount, Math.Max(1, initial)), count =>
            {
                game.SendNPCBuy(good.Index, count, useGuildFunds);
                _guildFunds.Checked = false;
            });
            amount.ContextValid = () => IsInstanceValid(this) && IsVisibleInTree() && _purchasePrompt == amount
                && GameScene.Game == game && !game.IsObserver && (!useGuildFunds || game.HasGuild)
                && stillCurrent?.Invoke() != false;
            _purchasePrompt = amount;
            amount.TreeExited += () =>
            {
                if (_purchasePrompt == amount) _purchasePrompt = null;
                amount.QueueFree();
            };
            WindowManager.Open(amount, game.UILayer);
            return;
        }

        if (good.Item.Weight > 0 && (game.PlayerStats?[Stat.BagWeight] ?? 0) - game.BagWeight < good.Item.Weight)
        {
            GameScene.Game?.ReceiveChat($"你的负重不够，无法购买'{good.Item.Local()}'。", MessageType.System);
            return;
        }
        if (good.CostFor(currency, 1) > balance)
        {
            GameScene.Game?.ReceiveChat($"你没有足够的{currency?.Name ?? "金币"}来购买'{good.Item.Local()}'。", MessageType.System);
            return;
        }
        game.SendNPCBuy(good.Index, 1, useGuildFunds);
        _guildFunds.Checked = false;
    }
}
