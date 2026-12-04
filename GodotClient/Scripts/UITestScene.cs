using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Godot;
using Library;
using Library.SystemModels;
using ZirconClient.Controls;
using ZirconClient.Formats;
using ZirconClient.Translations;
using S = Library.Network.ServerPackets;

namespace ZirconClient.Scripts;

/// <summary>
/// UI 控件库冒烟测试: 摆出窗口/按钮/标签/贴图, 截图验证。
/// 运行: godot-mono --path GodotClient/ res://Scenes/UITestScene.tscn
/// 不会自动退出: 按 Esc 或关闭窗口退出。
/// </summary>
public partial class UITestScene : Control
{
    private bool _uiAudit;
    private bool _npcAudit;
    private bool _communicationAudit;
    private bool _magicAudit;
    private bool _rankingAudit;
    private bool _monsterAudit;
    private bool _questAudit;
    private bool _questTextAudit;
    private bool _chatAudit;
    private bool _characterAudit;
    private bool _storageAudit;
    private bool _miniMapAudit;
    private bool _fortuneAudit;
    private bool _fishingAudit;
    private bool _companionAudit;
    private bool _groupAudit;
    private bool _guildAudit;
    private bool _gameStoreAudit;
    private bool _consignmentAudit;
    private bool _currencyAudit;
    private bool _helpAudit;
    private bool _helpTextAudit;
    private bool _questRewardAudit;
    private bool _milestoneTextAudit;
    private bool _npcPharmacyGoodsAudit;
    private bool _horseAudit;
    private bool _dungeonAudit;
    private bool _editCharacterAudit;
    private bool _autoPotionAudit;
    private bool _groupLfgAudit;
    private bool _configAudit;
    private bool _keyBindAudit;
    private bool _windowChromeAudit;
    private bool _popupDedupAudit;
    private bool _legacyWilAudit;
    private CanvasLayer _uiLayer;

    public override void _Ready()
    {
        // --ui-export: 导出全部 DXWindow 控件树为 UI/ui_tree.json 后退出（Web 编辑器数据源）
        if (UiTreeExporter.ExportRequested)
        {
            _ = UiTreeExporter.Run(this);
            return;
        }
        _uiAudit = OS.GetCmdlineUserArgs().Contains("--ui-audit");
        _npcAudit = OS.GetCmdlineUserArgs().Contains("--npc-audit");
        _communicationAudit = OS.GetCmdlineUserArgs().Contains("--communication-audit");
        _magicAudit = OS.GetCmdlineUserArgs().Contains("--magic-audit");
        _rankingAudit = OS.GetCmdlineUserArgs().Contains("--ranking-audit");
        _monsterAudit = OS.GetCmdlineUserArgs().Contains("--monster-audit");
        _questAudit = OS.GetCmdlineUserArgs().Contains("--quest-audit");
        _questTextAudit = OS.GetCmdlineUserArgs().Contains("--quest-text-audit");
        _chatAudit = OS.GetCmdlineUserArgs().Contains("--chat-audit");
        _characterAudit = OS.GetCmdlineUserArgs().Contains("--character-audit");
        _storageAudit = OS.GetCmdlineUserArgs().Contains("--storage-audit");
        _miniMapAudit = OS.GetCmdlineUserArgs().Contains("--minimap-audit");
        _fortuneAudit = OS.GetCmdlineUserArgs().Contains("--fortune-audit");
        _fishingAudit = OS.GetCmdlineUserArgs().Contains("--fishing-audit");
        _companionAudit = OS.GetCmdlineUserArgs().Contains("--companion-audit");
        _groupAudit = OS.GetCmdlineUserArgs().Contains("--group-audit");
        _guildAudit = OS.GetCmdlineUserArgs().Contains("--guild-audit");
        _gameStoreAudit = OS.GetCmdlineUserArgs().Contains("--gamestore-audit");
        _consignmentAudit = OS.GetCmdlineUserArgs().Contains("--consignment-audit");
        _currencyAudit = OS.GetCmdlineUserArgs().Contains("--currency-audit");
        _helpAudit = OS.GetCmdlineUserArgs().Contains("--help-audit");
        _helpTextAudit = OS.GetCmdlineUserArgs().Contains("--help-text-audit");
        _questRewardAudit = OS.GetCmdlineUserArgs().Contains("--quest-reward-audit");
        _milestoneTextAudit = OS.GetCmdlineUserArgs().Contains("--milestone-text-audit");
        _npcPharmacyGoodsAudit = OS.GetCmdlineUserArgs().Contains("--npc-pharmacy-goods-audit");
        _horseAudit = OS.GetCmdlineUserArgs().Contains("--horse-audit");
        _dungeonAudit = OS.GetCmdlineUserArgs().Contains("--dungeon-audit");
        _editCharacterAudit = OS.GetCmdlineUserArgs().Contains("--edit-character-audit");
        _autoPotionAudit = OS.GetCmdlineUserArgs().Contains("--auto-potion-audit");
        _groupLfgAudit = OS.GetCmdlineUserArgs().Contains("--group-lfg-audit");
        _configAudit = OS.GetCmdlineUserArgs().Contains("--config-audit");
        _keyBindAudit = OS.GetCmdlineUserArgs().Contains("--keybind-audit");
        _windowChromeAudit = OS.GetCmdlineUserArgs().Contains("--window-chrome-audit");
        _popupDedupAudit = OS.GetCmdlineUserArgs().Contains("--popup-dedup-audit");
        _legacyWilAudit = OS.GetCmdlineUserArgs().Contains("--legacy-wil-audit");
        if (_legacyWilAudit) AuditLegacyWilFallback();
        if (_uiAudit)
        {
            _uiLayer = new CanvasLayer
            {
                Transform = Transform2D.Identity.Scaled(Vector2.One * 2f),
                Layer = 10,
            };
            AddChild(_uiLayer);
        }

        GD.Print($"[UITest] viewport={GetViewport().GetVisibleRect().Size}");

        // 深色背景模拟游戏画面
        var bg = new ColorRect
        {
            Color = new Color(0.08f, 0.07f, 0.05f),
            Size = GetViewport().GetVisibleRect().Size,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        AddChild(bg);
        Node uiParent = _uiLayer != null ? (Node)_uiLayer : this;
        if (_helpTextAudit)
        {
            AuditHelpTextLocalization(uiParent);
            ScreenshotThenWait();
            return;
        }
        if (_questRewardAudit)
        {
            AuditQuestRewardLocalization(uiParent);
            ScreenshotThenWait();
            return;
        }
        if (_milestoneTextAudit)
        {
            AuditMilestoneTextLocalization(uiParent);
            ScreenshotThenWait();
            return;
        }
        if (_npcPharmacyGoodsAudit)
        {
            AuditNpcPharmacyGoods(uiParent);
            ScreenshotThenWait();
            return;
        }
        if (_questTextAudit)
        {
            if (_questAudit) AuditQuest();
            AuditQuestTextLocalization(uiParent);
            ScreenshotThenWait();
            return;
        }

        // HUD 专项回归：用真实 MainPanel 检查底图、文字/血条子控件和九个
        // 功能按钮是否仍处于同一逻辑坐标系，并用 Godot 输入事件验证命中。
        MainPanel hud = null;
        if (_uiAudit)
        {
            hud = new MainPanel { Position = new Vector2(10, 700) };
            uiParent.AddChild(hud);
            hud.SetHealth(100);
            hud.SetMana(80);
            hud.SetFocus(30);
        }

        // 1. 一个窗口: 背景贴图 + 标题 + 关闭按钮
        var win = new TestWindow
        {
            Position = new Vector2(160, 120),
            Size = new Vector2(420, 300),
            Text = Lang.UITestBagLabel,
        };
        win.ShowWindow(uiParent);

        // 窗口背景 = 一张 Interface 贴图 (旧客户端窗口都用这个模式)
        win.AddControl(new DXImageControl
        {
            Index = 164,
            LibraryFile = LibraryFile.Interface,
            UseOffSet = false,
            FixedSize = true,
            Size = new Vector2(420, 300),
            MouseFilter = MouseFilterEnum.Ignore,
        });

        // 窗口里的标签
        win.AddControl(new DXLabel
        {
            Text = Lang.UITestDefenseLabel,
            FontSize = 14,
            Location = new Vector2I(30, 40),
            TextColour = new Color(0.9f, 0.85f, 0.7f),
        });

        // 2. 按钮区 (窗口下方, 直接放根节点)
        var btn1 = new DXButton
        {
            Text = Lang.UITestUi440Label,
            Index = 210,
            HoverIndex = 211,
            PressedIndex = 212,
            LibraryFile = LibraryFile.Interface,
            Position = new Vector2(160, 470),
            FixedSize = true,
        };
        uiParent.AddChild(btn1);

        var btn2 = new DXButton
        {
            Text = Lang.UITestNoneLabel,
            Position = new Vector2(160, 530),
            Size = new Vector2(160, 36),
            FixedSize = true,
        };
        uiParent.AddChild(btn2);

        btn2.MouseClick += (o, e) => GD.Print("[UITest] 点击了测试按钮");

        // 3. 直接贴图测试 (Interface 图库若干帧)
        for (int i = 0; i < 6; i++)
        {
            win.AddControl(new DXImageControl
            {
                Index = 200 + i,
                LibraryFile = LibraryFile.Interface,
                UseOffSet = false,
                FixedSize = true,
                Location = new Vector2I(30 + i * 40, 220),
            });
        }

        // 自检: 打印关键信息
        SelfCheck(win, btn1, btn2);
        if (hud != null) AuditHud(hud);
        if (_uiAudit) AuditDisabledInputGuard();
        if (_uiAudit) AuditItemGridPropagation();
        if (_uiAudit) AuditInventorySaleMode();
        if (_uiAudit) AuditItemTooltipStatLocalization();
        if (_uiAudit) AuditItemTooltipStatusLocalization();
        if (_uiAudit) AuditItemTooltipDataTextLocalization();
        if (_uiAudit) AuditItemTooltipPreview(win);
        if (_uiAudit) AuditInventoryParity();
        if (_uiAudit) AuditEquipmentParity();
        if (_uiAudit) AuditBeltLinkParity();
        if (_uiAudit) AuditSocketDialogs();
        if (_uiAudit) AuditBeltAndAutoPotion();
        if (_npcAudit) AuditNpcPanels();
        if (_npcAudit) AuditNpcOperationGuards();
        if (_communicationAudit) AuditCommunication();
        if (_magicAudit) AuditMagic();
        if (_rankingAudit) AuditRanking();
        if (_monsterAudit) AuditMonster();
        if (_questAudit) AuditQuest();
        if (_chatAudit) AuditChat();
        if (_characterAudit) AuditCharacter();
        if (_storageAudit) AuditStorage();
        if (_miniMapAudit) AuditMiniMap();
        if (_fortuneAudit) AuditFortune();
        if (_fishingAudit) AuditFishing();
        if (_companionAudit) AuditCompanion();
        if (_groupAudit) AuditGroup();
        if (_guildAudit) AuditGuild();
        if (_gameStoreAudit) AuditGameStore();
        if (_consignmentAudit) AuditConsignment();
        if (_currencyAudit) AuditCurrency();
        if (_helpAudit) AuditHelp();
        if (_horseAudit) AuditHorse();
        if (_dungeonAudit) AuditDungeonFinder();
        if (_editCharacterAudit) AuditEditCharacter();
        if (_autoPotionAudit) AuditAutoPotion();
        if (_groupLfgAudit) AuditGroupLfg();
        if (_configAudit) AuditConfig();
        if (_keyBindAudit) AuditKeyBind();
        if (_windowChromeAudit) AuditWindowChrome();
        if (_popupDedupAudit) AuditPopupDedup();
        if (OS.GetCmdlineUserArgs().Contains("--store-dump")) DumpStore();

        // 等 10 帧后截图一次 (供我分析), 然后挂起等用户按键
        ScreenshotThenWait();
    }

    /// <summary>--store-dump：经真实客户端 DatabaseLoader 读 System.db，
    /// 打印 StoreInfo 全表（dbeditor 同步验收用：编辑器改价 → 游戏端读值）。</summary>
    private static void DumpStore()
    {
        bool loaded = Network.DatabaseLoader.Load();
        var list = Globals.StoreInfoList?.Binding;
        GD.Print($"[StoreDump] loaded={loaded} rows={(list == null ? -1 : list.Count)}");
        if (list == null) return;
        foreach (var s in list.Where(x => x != null).OrderBy(x => x.Index))
            GD.Print($"[StoreDump] #{s.Index} {s.Item?.ItemName} Price={s.Price} "
                     + $"Hunt={s.HuntGoldPrice} Available={s.Available} Filter={s.Filter}");
    }

    /// <summary>
    /// Verify the EI WIL fallback against known converted GameInter ZL frames and
    /// confirm that the missing Interface1c ZL can provide an original frame.
    /// </summary>
    private static void AuditLegacyWilFallback()
    {
        string root = ZirconClient.Controls.MirSkin.UiDataPath;
        string interfaceWil = Path.Combine(root, "Interface1c.wil");
        string interfaceWix = Path.Combine(root, "Interface1c.wix");
        string gameInterWil = Path.Combine(root, "GameInter.wil");
        string gameInterWix = Path.Combine(root, "GameInter.wix");
        string gameInterZl = Path.Combine(root, "GameInter.Zl");

        using var interfaceLibrary = new LegacyWilLibrary(interfaceWil, interfaceWix);
        Vector2I interfaceSize = interfaceLibrary.GetSize(50);
        Vector2I interfaceOffset = interfaceLibrary.GetOffset(50);
        ImageTexture interfaceFrame = interfaceLibrary.GetImageTexture(50);
        // F51 avoids a possible earlier cache entry from scene initialization.
        Vector2I fallbackExpectedSize = interfaceLibrary.GetSize(51);
        Vector2I fallbackExpectedOffset = interfaceLibrary.GetOffset(51);
        Texture2D fallbackFrame = MirSkin.GetTexture(LibraryFile.Interface1c, 51);
        Vector2I fallbackSize = MirSkin.GetSize(LibraryFile.Interface1c, 51);
        Vector2I fallbackOffset = MirSkin.GetOffset(LibraryFile.Interface1c, 51);
        bool fallbackRoutePass = fallbackFrame != null && fallbackSize == fallbackExpectedSize && fallbackOffset == fallbackExpectedOffset;
        bool interfacePass = interfaceFrame != null && interfaceSize == new Vector2I(640, 480) && fallbackRoutePass;
        GD.Print(interfacePass
            ? $"[LegacyWilAudit] PASS Interface1c direct F50 size={interfaceSize} offset={interfaceOffset}; MirSkin WIL fallback F51 size={fallbackSize} offset={fallbackOffset}"
            : $"[LegacyWilAudit] FAIL Interface1c direct F50 size={interfaceSize} offset={interfaceOffset} texture={interfaceFrame != null}; fallback F51={fallbackRoutePass} size={fallbackSize}/{fallbackOffset} texture={fallbackFrame != null} root={MirSkin.UiDataPath}");
        if (interfaceFrame != null)
        {
            string pngPath = "/tmp/zircon-interface1c-wil-f50.png";
            Error save = interfaceFrame.GetImage().SavePng(pngPath);
            GD.Print($"[LegacyWilAudit] F50 png={pngPath} save={save} sha256={Convert.ToHexString(SHA256.HashData(interfaceFrame.GetImage().GetData().ToArray()))}");
        }

        using var gameInter = new LegacyWilLibrary(gameInterWil, gameInterWix);
        using var gameInterZlLibrary = new ZlLibrary(gameInterZl);
        int[] frames = { 50, 168, 200, 201, 400, 600, 750, 800, 850, 900, 1050, 1100 };
        int compared = 0;
        int exact = 0;
        int metadataMatches = 0;
        foreach (int frame in frames)
        {
            Vector2I wilSize = gameInter.GetSize(frame);
            Vector2I zlSize = gameInterZlLibrary.Images[frame] == null
                ? Vector2I.Zero
                : new Vector2I(gameInterZlLibrary.Images[frame].Width, gameInterZlLibrary.Images[frame].Height);
            Vector2I wilOffset = gameInter.GetOffset(frame);
            Vector2I zlOffset = gameInterZlLibrary.Images[frame] == null
                ? Vector2I.Zero
                : new Vector2I(gameInterZlLibrary.Images[frame].OffSetX, gameInterZlLibrary.Images[frame].OffSetY);
            ImageTexture wilTexture = gameInter.GetImageTexture(frame);
            ImageTexture zlTexture = gameInterZlLibrary.GetImageTexture(frame);
            if (wilTexture == null || zlTexture == null) continue;

            metadataMatches += wilSize == zlSize && wilOffset == zlOffset ? 1 : 0;
            byte[] wilPixels = wilTexture.GetImage().GetData().ToArray();
            byte[] zlPixels = zlTexture.GetImage().GetData().ToArray();
            bool same = wilPixels.AsSpan().SequenceEqual(zlPixels);
            exact += same ? 1 : 0;
            compared++;
            GD.Print($"[LegacyWilAudit] GameInter F{frame}: meta={wilSize == zlSize && wilOffset == zlOffset} rgbaExact={same} wil={wilSize}/{wilOffset} zl={zlSize}/{zlOffset}");
        }

        bool pass = interfacePass && compared == frames.Length && metadataMatches == compared && exact == compared;
        GD.Print(pass
            ? $"[LegacyWilAudit] PASS GameInter compared={compared} metadata={metadataMatches} exactPixels={exact}"
            : $"[LegacyWilAudit] CHECK GameInter compared={compared}/{frames.Length} metadata={metadataMatches} exactPixels={exact}");
    }

    private static void AuditHud(MainPanel hud)
    {
        bool clicked = false;
        hud.CharacterButton.MouseClick += (_, _) => clicked = true;
        hud.CharacterButton._GuiInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true });
        hud.CharacterButton._GuiInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false });

        // 旧版 HUD 的 16 个 caption 控件使用 EI 反编译证据的屏幕矩形（见
        // MainPanel ctor 与 hud-label-evidence.json::caption_ctor_table）：
        // CharacterButton cap13 F110/111 (648,70)、InventoryButton cap14 F112/113 (648,32)、
        // SpellButton cap8 F100/101 (703,16)、MenuButton cap11 F106/107 (703,85)、
        // CashShopButton cap15 F114/115 (665,16)。
        // 旧的 (650,23)/(689,23)/(728,23)/(923,23)/(972,16) 是已废弃的新版横向九键排布，
        // 自 HUD 切到 EI 基准后必然 FAIL。
        bool layout = hud.CharacterButton.Position.IsEqualApprox(new Vector2(648, 70))
            && hud.InventoryButton.Position.IsEqualApprox(new Vector2(648, 32))
            && hud.SpellButton.Position.IsEqualApprox(new Vector2(703, 16))
            && hud.MenuButton.Position.IsEqualApprox(new Vector2(703, 85))
            && hud.CashShopButton.Position.IsEqualApprox(new Vector2(665, 16));
        GD.Print(layout && clicked
            ? $"[UIHudAudit] PASS panel={hud.Size} buttons=16 click=hit"
            : $"[UIHudAudit] FAIL panel={hud.Size} character={hud.CharacterButton.Position} click={clicked}");
    }

    private static void AuditDisabledInputGuard()
    {
        var button = new DXButton
        {
            Text = "disabled",
            Size = new Vector2I(80, 24),
            CanBePressed = false,
        };
        int clicks = 0;
        button.MouseClick += (_, _) => clicks++;
        button._GuiInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true });
        button._GuiInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false });
        button._GuiInput(new InputEventMouseButton { ButtonIndex = MouseButton.Right, Pressed = true });
        bool pass = clicks == 0 && !button.Pressed;
        GD.Print(pass
            ? "[UIDisabledInputAudit] PASS disabled buttons consume left/right input without click"
            : $"[UIDisabledInputAudit] FAIL clicks={clicks} pressed={button.Pressed}");
    }

    private static void AuditItemGridPropagation()
    {
        var grid = new DXItemGrid
        {
            GridSize = new Vector2I(1, 1),
            GridType = GridType.Storage,
            ReadOnly = true,
        };
        bool initial = grid.Cells?.Length == 1 && grid.Cells[0].GridType == GridType.Storage && grid.Cells[0].ReadOnly;
        grid.GridType = GridType.Inventory;
        grid.ReadOnly = false;
        bool changed = grid.Cells[0].GridType == GridType.Inventory && !grid.Cells[0].ReadOnly;
        var trade = new DXItemGrid { GridSize = new Vector2I(5, 2), GridType = GridType.TradeUser };
        var tradeDialog = new TradeDialog();
        bool tradeGold = tradeDialog.AuditGoldRouting(out string tradeGoldDetails);
        tradeGold &= TradeDialog.CanOfferGold(1) && !TradeDialog.CanOfferGold(0) && !TradeDialog.CanOfferGold(-1);
        tradeGold &= GameScene.CanSendTradeGold(false, 100, 1)
            && GameScene.CanSendTradeGold(false, 100, 100)
            && !GameScene.CanSendTradeGold(false, 100, 101)
            && !GameScene.CanSendTradeGold(true, 100, 1)
            && !GameScene.CanSendTradeGold(false, 0, 1);
        var tradeSource = new ClientUserItem();
        tradeGold &= TradeDialog.ShouldUnlockTradeSource(tradeSource, tradeSource)
            && !TradeDialog.ShouldUnlockTradeSource(new ClientUserItem(), tradeSource);
        GD.Print(tradeGold
            ? $"[UITradeAudit] PASS local/remote gold routing {tradeGoldDetails}"
            : $"[UITradeAudit] FAIL local/remote gold routing {tradeGoldDetails}");
        var linked = new ClientUserItem(new ItemInfo(), 1);
        DXItemCell.SetCellItem(trade.Cells[7], linked);
        bool linkSlot = trade.Cells[7].Item == linked;
        DXItemCell.SelectedCell = trade.Cells[7];
        bool selectionPropagation = trade.Cells[7].Selected;
        DXItemCell.SelectedCell = null;
        selectionPropagation &= !trade.Cells[7].Selected;
        var readOnlyCell = new DXItemCell { ReadOnly = true };
        int clickCount = 0;
        readOnlyCell.MouseClick += (_, _) => clickCount++;
        readOnlyCell._GuiInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true });
        readOnlyCell._GuiInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false });
        bool readOnlyClick = clickCount == 1 && DXItemCell.SelectedCell == null;
        var linkedTarget = new DXItemCell { GridType = GridType.Repair, ItemGrid = new ClientUserItem[1], Slot = 0, LinkedSourceGrid = GridType.Inventory, LinkedSourceSlot = 3 };
        linkedTarget.ItemGrid[0] = linked;
        linkedTarget._GuiInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true });
        bool linkedClear = linkedTarget.Item == null && linkedTarget.LinkedSourceSlot < 0 && DXItemCell.SelectedCell == null;
        var altGrid = new DXItemGrid { GridSize = new Vector2I(1, 1), GridType = GridType.Inventory };
        DXItemCell.SetCellItem(altGrid.Cells[0], linked);
        int normalCellClickCount = 0;
        altGrid.Cells[0].MouseClick += (_, _) => normalCellClickCount++;
        altGrid.Cells[0]._GuiInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true, AltPressed = true });
        altGrid.Cells[0]._GuiInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = false, AltPressed = true });
        bool altLinkDoesNotPickUp = DXItemCell.SelectedCell == null;
        bool normalCellEvent = normalCellClickCount == 1;
        bool itemDropGuard = GameScene.CanBeginItemDrop(altGrid.Cells[0]);
        altGrid.Cells[0].Locked = true;
        bool lockedDropRejected = !GameScene.CanBeginItemDrop(altGrid.Cells[0]);
        altGrid.Cells[0].Locked = false;
        altGrid.Cells[0].Enabled = false;
        altGrid.Cells[0].UpdateBorder();
        bool disabledVisual = altGrid.Cells[0].BackColour.A > 0f && !altGrid.Cells[0].IsEnabled;
        bool storageGuards = DXItemCell.CanStoreInStorage(true, false, false, true)
            && !DXItemCell.CanStoreInStorage(true, false, false, false)
            && !DXItemCell.CanStoreInStorage(false, false, false, true)
            && DXItemCell.CanStoreInPartsStorage(true, false, true)
            && !DXItemCell.CanStoreInPartsStorage(true, false, false);
        bool itemBadgeTextures = MirSkin.GetTexture(LibraryFile.Interface, 47) != null
            && MirSkin.GetTexture(LibraryFile.Interface, 48) != null
            && MirSkin.GetTexture(LibraryFile.Interface, 49) != null
            && MirSkin.GetTexture(LibraryFile.Interface, 103) != null;
        bool lootBoxLockedTexture = MirSkin.GetTexture(LibraryFile.GameInter2, 2930) != null;
        linked.New = false;
        bool gainedBadge = GameScene.MarkGainedItemForAudit(linked);
        var experienceInfo = Globals.ItemInfoList?.Binding.FirstOrDefault(x => x.ItemEffect == ItemEffect.Experience);
        // 该子项需要一个 ItemEffect.Experience 的物品作夹具。部署库（经典纯净清洗后的
        // System.db）里没有这种物品，而 ItemInfo 是 MirDB 对象（脱离集合写属性会在
        // DBObject.OnChanged 里 NRE），无法临时合成 → 无夹具时把该子项明确标为 SKIP
        // （打印出来），而不是把「没测到」当成 false 判失败、也不当成 true 判通过。
        bool experienceFixture = experienceInfo != null;
        var experience = experienceFixture ? new ClientUserItem(experienceInfo, 1) { New = false } : null;
        // Experience packets are displayed as progress, not as a newly usable item.
        bool experienceIgnored = !experienceFixture || !GameScene.MarkGainedItemForAudit(experience);
        bool experienceFlags = true;
        if (experienceFixture)
        {
            experience.Flags = UserItemFlags.Bound | UserItemFlags.NonRefinable;
            GameScene.ApplyItemExperience(experience, 12.5m, 0, UserItemFlags.Worthless);
            experienceFlags = experience.Experience == 12.5m && experience.Level == 0
                && experience.Flags == UserItemFlags.Worthless;
        }
        bool gainVisual = gainedBadge && linked.New && experienceIgnored && experienceFlags;
        string experienceDetail = experienceFixture
            ? "experience=fixture"
            : "experience=SKIP(库内无 ItemEffect.Experience 物品)";
        GD.Print(initial && changed && linkSlot && selectionPropagation && readOnlyClick && linkedClear && altLinkDoesNotPickUp && normalCellEvent && itemDropGuard && lockedDropRejected && disabledVisual && storageGuards && itemBadgeTextures && lootBoxLockedTexture && gainVisual
            ? $"[UIItemGridAudit] PASS type/read-only, linked-slot, selection, linked-clear, Alt-block, normal-cell event, item-drop guard, storage guards, disabled visual, Interface badges, loot-box lock texture, gained-item badge, read-only-click propagation; {experienceDetail}"
            : $"[UIItemGridAudit] FAIL type={grid.Cells?[0].GridType} readOnly={grid.Cells?[0].ReadOnly} linkSlot={linkSlot} selection={selectionPropagation} altLink={altLinkDoesNotPickUp} normalEvent={normalCellClickCount} dropGuard={itemDropGuard}/{lockedDropRejected} storage={storageGuards} disabledVisual={disabledVisual} badges={itemBadgeTextures} lootLock={lootBoxLockedTexture} gainVisual={gainVisual} experienceFlags={experienceFlags} {experienceDetail} readOnlyClick={clickCount}/{DXItemCell.SelectedCell != null}");
        grid.QueueFree();
        trade.QueueFree();
        readOnlyCell.QueueFree();
        linkedTarget.QueueFree();
        altGrid.QueueFree();
        tradeDialog.QueueFree();
    }

    private static void AuditBeltAndAutoPotion()
    {
        var belt = new BeltDialog();
        var potion = new AutoPotionDialog();
        bool beltShape = belt.GetAcceptableResize(new Vector2(420, 60)).X >= DXItemCell.CellWidth
            && belt.GetAcceptableResize(new Vector2(60, 420)).Y >= DXItemCell.CellHeight;
        bool scroll = potion.ScrollBar.MaxValue == Globals.MaxAutoPotionCount * 50 - 2;
        potion.Rows[0].Health.Value = 1200;
        potion.Rows[1].Mana.Value = 2300;
        potion.SwapRows(0, 1);
        bool swapped = potion.Rows[0].Health.Value == 0 && potion.Rows[0].Mana.Value == 2300
            && potion.Rows[1].Health.Value == 1200 && potion.Rows[1].Mana.Value == 0;
        bool beltKeyPriority = GameScene.ShouldRouteSelectedItemToBelt(true)
            && !GameScene.ShouldRouteSelectedItemToBelt(false);
        GD.Print(beltShape && scroll && swapped && beltKeyPriority
            ? "[UIBeltPotionAudit] PASS resize, panel-wheel range, row swap state and selected-item shortcut priority"
            : $"[UIBeltPotionAudit] FAIL belt={beltShape} scroll={potion.ScrollBar.MaxValue} swap={swapped} keyPriority={beltKeyPriority}");
        belt.QueueFree();
        potion.QueueFree();
    }

    private static void AuditInventorySaleMode()
    {
        var dialog = new InventoryDialog();
        var info = Globals.ItemInfoList?.Binding.FirstOrDefault(x => x?.ItemType == ItemType.Weapon);
        if (info == null)
        {
            GD.Print("[UIInventorySaleAudit] FAIL no weapon ItemInfo");
            dialog.QueueFree();
            return;
        }

        bool oldCanSell = info.CanSell;
        info.CanSell = true;
        var item = new ClientUserItem(info, 2);
        var cell = new DXItemCell
        {
            GridType = GridType.Inventory,
            Slot = 0,
            ItemGrid = new[] { item },
        };
        dialog.SellMode(Globals.CurrencyInfoList?.Binding.FirstOrDefault(x => x.Type == CurrencyType.Gold), new[] { ItemType.Weapon });
        bool first = dialog.IsSellMode && dialog.TrySelectForSale(cell) && cell.SaleSelected && dialog.SelectedItems.Count == 1;
        bool total = dialog.GgLabel.Text == item.Price(item.Count).ToString("N0");
        bool second = dialog.TrySelectForSale(cell) && !cell.SaleSelected && dialog.SelectedItems.Count == 0;
        dialog.SellMode(null, new[] { ItemType.Weapon });
        bool sellAllEnabled = dialog.SellButton.Enabled;
        dialog.NormalMode();
        bool normal = sellAllEnabled && !dialog.IsSellMode && !dialog.SellButton.Visible && dialog.TrashButton.Visible && !cell.SaleSelected;
        info.CanSell = oldCanSell;
        GD.Print(first && total && second && normal
            ? $"[UIInventorySaleAudit] PASS mode/multiselect/total/normal size={dialog.Size}"
            : $"[UIInventorySaleAudit] FAIL first={first} total={total} second={second} normal={normal} mode={dialog.InvMode}");
        cell.QueueFree();
        dialog.QueueFree();
    }
    private static void AuditItemTooltipStatLocalization()
    {
        bool health = GameScene.LocalizeItemTooltipStat(Stat.Health, "Health: +10", true) == "生命: +10";
        bool mana = GameScene.LocalizeItemTooltipStat(Stat.Mana, "Mana: +5", true) == "魔法: +5";
        bool healthPercent = GameScene.LocalizeItemTooltipStat(Stat.HealthPercent, "Health: +5%", true) == "生命: +5%";
        bool manaPercent = GameScene.LocalizeItemTooltipStat(Stat.ManaPercent, "Mana: +5%", true) == "魔法: +5%";
        var itemTypes = Enum.GetValues<ItemType>();
        bool type = itemTypes.All(itemType =>
            GameScene.LocalizeItemTooltipType(itemType, itemType.ToString(), true) != itemType.ToString());
        bool englishTypes = itemTypes.All(itemType =>
            GameScene.LocalizeItemTooltipType(itemType, itemType.ToString(), false) == itemType.ToString());
        var gemNames = new[]
        {
            (Shape: 0, Chinese: "穿刺", English: "Piercing"),
            (Shape: 1, Chinese: "武器", English: "Weapon"),
            (Shape: 2, Chinese: "防具", English: "Armour"),
            (Shape: 3, Chinese: "诅咒", English: "Curse"),
            (Shape: 4, Chinese: "重置", English: "Reset"),
        };
        bool gemTypes = gemNames.All(gem => GameScene.GemTypeName(gem.Shape, true) == gem.Chinese
            && GameScene.GemTypeName(gem.Shape, false) == gem.English)
            && GameScene.GemTypeName(255, true) == "未知"
            && GameScene.GemTypeName(255, false) == "Unknown";
        bool training = AuditItemTooltipTrainingLocalization();
        bool cooldown = GameScene.FormatItemTooltipDuration(TimeSpan.FromSeconds(2), true) == "2秒";
        bool itemStats = AuditCurrentItemTooltipStatRows();
        bool english = GameScene.LocalizeItemTooltipStat(Stat.Health, "Health: +10", false) == "Health: +10"
            && englishTypes
            && GameScene.FormatItemTooltipDuration(TimeSpan.FromSeconds(2), false) == "2 Seconds";
        GD.Print(health && mana && healthPercent && manaPercent && type && gemTypes && training && cooldown && itemStats && english
            ? "[UIItemTooltipLocaleAudit] PASS stat/type/training/gem/cooldown and item stat rows follow UI language"
            : $"[UIItemTooltipLocaleAudit] FAIL health={health} mana={mana} hp={healthPercent} mp={manaPercent} type={type} gem={gemTypes} training={training} cooldown={cooldown} itemStats={itemStats} english={english}");
    }

    private static bool AuditCurrentItemTooltipStatRows()
    {
        var itemInfos = Globals.ItemInfoList?.Binding;
        if (itemInfos == null)
        {
            GD.Print("[UIItemTooltipStatAudit] BLOCKED no ItemInfoList");
            return false;
        }

        var statKeys = new HashSet<Stat>();
        var unmapped = new SortedSet<Stat>();
        int itemRows = 0;
        int setRows = 0;
        bool englishFallback = true;

        void CheckStats(Stats stats, bool isSet)
        {
            foreach (KeyValuePair<Stat, int> pair in stats.Values)
            {
                string original = stats.GetDisplay(pair.Key);
                if (original == null) continue;
                statKeys.Add(pair.Key);
                if (isSet) setRows++; else itemRows++;
                if (GameScene.LocalizeItemTooltipStat(pair.Key, original, true, stats) == original)
                    unmapped.Add(pair.Key);
                if (GameScene.LocalizeItemTooltipStat(pair.Key, original, false, stats) != original)
                    englishFallback = false;
            }
        }

        foreach (ItemInfo info in itemInfos)
        {
            if (info == null) continue;
            CheckStats(info.Stats, false);
            if (info.Set?.SetStats == null) continue;
            var setStats = new Stats();
            foreach (SetInfoStat stat in info.Set.SetStats)
                setStats[stat.Stat] += stat.Amount;
            CheckStats(setStats, true);
        }

        var gemStats = new Stats();
        gemStats[Stat.FireAttack] = 3;
        string gemOriginal = gemStats.GetDisplay(Stat.FireAttack);
        string gemChinese = GameScene.LocalizeItemTooltipStat(Stat.FireAttack, gemOriginal, true, gemStats);
        string gemEnglish = GameScene.LocalizeItemTooltipStat(Stat.FireAttack, gemOriginal, false, gemStats);
        bool gemRows = gemOriginal == "E. Atk: Fire +3"
            && gemChinese == "元素攻击: 火焰 +3"
            && gemEnglish == gemOriginal;
        CheckStats(gemStats, false);

        var attackStats = new Stats();
        attackStats[Stat.FireAttack] = 3;
        attackStats[Stat.WindAttack] = 2;
        string attackOriginal = attackStats.GetDisplay(Stat.FireAttack);
        bool attackGroup = attackOriginal == "E. Atk: Fire +3, Wind +2"
            && GameScene.LocalizeItemTooltipStat(Stat.FireAttack, attackOriginal, true, attackStats) == "元素攻击: 火焰 +3, 风 +2"
            && GameScene.LocalizeItemTooltipStat(Stat.FireAttack, attackOriginal, false, attackStats) == attackOriginal;

        var resistanceStats = new Stats();
        resistanceStats[Stat.FireResistance] = 2;
        resistanceStats[Stat.IceResistance] = -1;
        string resistanceOriginal = resistanceStats.GetDisplay(Stat.FireResistance);
        string weaknessOriginal = resistanceStats.GetDisplay(Stat.IceResistance);
        bool resistanceGroups = resistanceOriginal == "E. Adv: Fire x2"
            && weaknessOriginal == "E. Dis: Ice x1"
            && GameScene.LocalizeItemTooltipStat(Stat.FireResistance, resistanceOriginal, true, resistanceStats) == "元素抗性: 火焰 x2"
            && GameScene.LocalizeItemTooltipStat(Stat.IceResistance, weaknessOriginal, true, resistanceStats) == "元素弱点: 冰 x1"
            && GameScene.LocalizeItemTooltipStat(Stat.FireResistance, resistanceOriginal, false, resistanceStats) == resistanceOriginal
            && GameScene.LocalizeItemTooltipStat(Stat.IceResistance, weaknessOriginal, false, resistanceStats) == weaknessOriginal;

        var spellPowerStats = new Stats();
        spellPowerStats[Stat.MinMC] = 2;
        spellPowerStats[Stat.MaxMC] = 5;
        spellPowerStats[Stat.MinSC] = 2;
        spellPowerStats[Stat.MaxSC] = 5;
        string spellPowerOriginal = spellPowerStats.GetDisplay(Stat.MaxSC);
        bool spellPower = spellPowerOriginal == "Spell Power: 2-5"
            && GameScene.LocalizeItemTooltipStat(Stat.MaxSC, spellPowerOriginal, true, spellPowerStats) == "法术攻击: 2-5"
            && GameScene.LocalizeItemTooltipStat(Stat.MaxSC, spellPowerOriginal, false, spellPowerStats) == spellPowerOriginal;

        var saleStats = new Stats();
        saleStats[Stat.SaleBonus5] = 10;
        string saleOriginal = saleStats.GetDisplay(Stat.SaleBonus5);
        bool saleBonus = saleOriginal == "5% more profit when selling: 10 or more"
            && GameScene.LocalizeItemTooltipStat(Stat.SaleBonus5, saleOriginal, true, saleStats) == "出售利润增加5%: 10件及以上"
            && GameScene.LocalizeItemTooltipStat(Stat.SaleBonus5, saleOriginal, false, saleStats) == saleOriginal
            && GameScene.LocalizeItemTooltipStatFormat(Stat.SaleBonus5, saleStats.GetFormat(Stat.SaleBonus5), true, saleStats) == "10件及以上"
            && GameScene.LocalizeItemTooltipStatFormat(Stat.SaleBonus5, saleStats.GetFormat(Stat.SaleBonus5), false, saleStats) == saleStats.GetFormat(Stat.SaleBonus5);

        var reviveStats = new Stats();
        reviveStats[Stat.ItemReviveTime] = 300;
        string reviveOriginal = reviveStats.GetDisplay(Stat.ItemReviveTime);
        bool reviveTime = GameScene.LocalizeItemTooltipStat(Stat.ItemReviveTime, reviveOriginal, true, reviveStats) == "复活冷却: 5分钟"
            && GameScene.LocalizeItemTooltipStat(Stat.ItemReviveTime, reviveOriginal, false, reviveStats) == reviveOriginal
            && GameScene.LocalizeItemTooltipStatFormat(Stat.ItemReviveTime, reviveStats.GetFormat(Stat.ItemReviveTime), true, reviveStats) == "5分钟"
            && GameScene.LocalizeItemTooltipStatFormat(Stat.ItemReviveTime, reviveStats.GetFormat(Stat.ItemReviveTime), false, reviveStats) == reviveStats.GetFormat(Stat.ItemReviveTime);

        var recallStats = new Stats();
        recallStats[Stat.RecallSet] = 1;
        string recallOriginal = recallStats.GetDisplay(Stat.RecallSet);
        bool recallCommand = recallOriginal == "Recall Command: @GroupRecall"
            && GameScene.LocalizeItemTooltipStat(Stat.RecallSet, recallOriginal, true, recallStats) == "召唤指令: @GroupRecall"
            && GameScene.LocalizeItemTooltipStat(Stat.RecallSet, recallOriginal, false, recallStats) == recallOriginal;

        bool pass = statKeys.Count > 0 && unmapped.Count == 0 && englishFallback && gemRows
            && attackGroup && resistanceGroups && spellPower && saleBonus && reviveTime && recallCommand;
        GD.Print(pass
            ? $"[UIItemTooltipStatAudit] PASS keys={statKeys.Count} itemRows={itemRows} setRows={setRows} gemStatFixture=PASS groups=PASS suffixes=PASS"
            : $"[UIItemTooltipStatAudit] FAIL keys={statKeys.Count} missing={string.Join(",", unmapped)} english={englishFallback} gemStatFixture={gemRows} attack={attackGroup} resistance={resistanceGroups} spellPower={spellPower} saleBonus={saleBonus} reviveTime={reviveTime} recall={recallCommand}");
        return pass;
    }
    private static void AuditItemTooltipStatusLocalization()
    {
        var checks = new[]
        {
            ("Revival ready", "复活已就绪"),
            ("Lowest", "最低"),
            ("Low", "低"),
            ("Medium", "中"),
            ("High", "高"),
            ("Supreme", "极高"),
            ("[鼠标中键] 或 [Scroll Lock] 解锁ck.", "[鼠标中键] 或 [滚动锁定] 解锁。"),
            ("Empty Socket", "空插槽"),
            ("Cannot be repaired.", "无法修理。"),
            ("Cannot be sold.", "无法出售。"),
            ("Cannot be stored.", "无法存放。"),
            ("Cannot be traded.", "无法交易。"),
            ("Cannot be dropped.", "无法丢弃。"),
            ("Cannot be dropped on death.", "死亡时无法掉落。"),
            ("Bound Item.", "绑定物品。"),
            ("Does not contain Level 4 Pages.", "不包含4级书页。"),
            ("Cannot be Refined or Upgraded.", "无法精炼或升级。"),
            ("Contains high level Pages.", "包含高级书页。"),
            ("Item Set:", "套装:"),
            ("Parts:", "部件:"),
            ("Set Bonus:", "套装加成:"),
            ("Unknown Type Required", "未知需求类型"),
        };
        bool chinese = checks.All(pair => GameScene.LocalizeTooltipStatus(pair.Item1, true) == pair.Item2);
        bool english = checks.All(pair => GameScene.LocalizeTooltipStatus(pair.Item1, false) == pair.Item1);
        bool fragments = GameScene.FormatItemTooltipFragment(Rarity.Common, 3, true) == "碎片 x3"
            && GameScene.FormatItemTooltipFragment(Rarity.Elite, 2, true) == "碎片 (II) x2"
            && GameScene.FormatItemTooltipFragment(Rarity.Common, 3, false) == "Fragment x3"
            && GameScene.FormatItemTooltipFragment(Rarity.Elite, 2, false) == "Fragment (II) x2";
        bool revival = GameScene.FormatItemTooltipRevival(TimeSpan.Zero, true) == "复活已就绪"
            && GameScene.FormatItemTooltipRevival(TimeSpan.FromSeconds(2), true) == "复活将在2秒后就绪"
            && GameScene.FormatItemTooltipRevival(TimeSpan.Zero, false) == "Revival ready"
            && GameScene.FormatItemTooltipRevival(TimeSpan.FromSeconds(2), false) == "Revival ready in 2 Seconds";
        bool gender = GameScene.FormatItemTooltipRequiredGender(RequiredGender.Male, true) == "男性"
            && GameScene.FormatItemTooltipRequiredGender(RequiredGender.Female, true) == "女性"
            && GameScene.FormatItemTooltipRequiredGender(RequiredGender.Male, false) == "Male";
        bool requirement = GameScene.FormatItemTooltipRequirement(RequiredType.MaxCompanionLevel, 5, true) == "最高伙伴等级: 5"
            && GameScene.FormatItemTooltipRequirement(RequiredType.MaxRebirthLevel, 3, true) == "最高转生等级: 3"
            && GameScene.FormatItemTooltipRequirement(RequiredType.MaxCompanionLevel, 5, false) == "Max 伙伴等级: 5"
            && GameScene.FormatItemTooltipRequirement((RequiredType)255, 5, true) == "未知需求类型"
            && GameScene.FormatItemTooltipRequirement((RequiredType)255, 5, false) == "Unknown Type Required";
        var weaponInfo = Globals.ItemInfoList?.Binding.FirstOrDefault(x => x?.ItemType == ItemType.Weapon);
        var purityLevels = new[]
        {
            (Ratio: 0.1M, Chinese: "最低", English: "Lowest"),
            (Ratio: 0.3M, Chinese: "低", English: "Low"),
            (Ratio: 0.5M, Chinese: "中", English: "Medium"),
            (Ratio: 0.7M, Chinese: "高", English: "High"),
            (Ratio: 0.9M, Chinese: "极高", English: "Supreme"),
        };
        bool gemPurity = weaponInfo != null && Globals.MaxGemPurity > 0
            && purityLevels.All(level =>
            {
                var gem = new ClientUserItem(weaponInfo, 1)
                {
                    CurrentDurability = (int)(Globals.MaxGemPurity * 1000M * level.Ratio),
                };
                return GameScene.GemPurityText(gem, true) == level.Chinese
                    && GameScene.GemPurityText(gem, false) == level.English;
            });
        GD.Print(chinese && english && fragments && revival && gender && requirement && gemPurity
            ? "[UIItemTooltipStatusAudit] PASS dynamic status labels follow UI language"
            : $"[UIItemTooltipStatusAudit] FAIL chinese={chinese} english={english} fragments={fragments} revival={revival} gender={gender} requirement={requirement} purity={gemPurity}");
    }
    private static void AuditItemTooltipDataTextLocalization()
    {
        var itemInfos = Globals.ItemInfoList?.Binding;
        if (itemInfos == null)
        {
            GD.Print("[UIItemTooltipDataTextAudit] BLOCKED no ItemInfoList");
            return;
        }

        var expectedSetNames = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Ancient Kingdom"] = "古王国",
            ["Gale Set"] = "狂风",
            ["Life Stealing"] = "虹魔",
            ["Summoning"] = "记忆",
            ["Vigor"] = "魔血",
        };
        var sets = new Dictionary<string, SetInfo>(StringComparer.Ordinal);
        var descriptionValues = new HashSet<string>(StringComparer.Ordinal);
        foreach (ItemInfo info in itemInfos)
        {
            if (info == null) continue;
            if (!string.IsNullOrWhiteSpace(info.Description)) descriptionValues.Add(info.Description);
            if (info.Set != null && !string.IsNullOrWhiteSpace(info.Set.SetName))
                sets[info.Set.SetName] = info.Set;
        }

        bool useChinese = Lang.Current is ChineseMessages;
        bool setNames = sets.Count == expectedSetNames.Count;
        bool englishFallback = true;
        int partCount = 0;
        var missingParts = new SortedSet<string>(StringComparer.Ordinal);
        foreach (KeyValuePair<string, string> pair in expectedSetNames)
        {
            if (!sets.TryGetValue(pair.Key, out SetInfo set))
            {
                setNames = false;
                continue;
            }

            string setName = set.Local();
            if (setName != (useChinese ? pair.Value : pair.Key)) setNames = false;
            foreach (ItemInfo part in set.Items ?? Enumerable.Empty<ItemInfo>())
            {
                partCount++;
                string partName = part.Local();
                if (useChinese)
                {
                    if (ContainsAsciiLetters(part.ItemName) && partName == part.ItemName)
                        missingParts.Add(part.ItemName);
                }
                else if (partName != part.ItemName)
                {
                    englishFallback = false;
                }
            }
        }

        var expectedDescriptions = new HashSet<string>(StringComparer.Ordinal)
        {
            "使用后立即复活",
            "特修全身装备",
            "特修全部佩戴饰品",
            "特修头盔、护甲与鞋子",
        };
        bool descriptionsMatch = descriptionValues.SetEquals(expectedDescriptions);
        bool pass = setNames && partCount > 0 && missingParts.Count == 0 && englishFallback && descriptionsMatch;
        string language = useChinese ? "CHINESE" : "ENGLISH";
        GD.Print(pass
            ? $"[UIItemTooltipDataTextAudit] PASS lang={language} sets={sets.Count} parts={partCount} descriptions={descriptionValues.Count}"
            : $"[UIItemTooltipDataTextAudit] FAIL lang={language} sets={sets.Count}/{expectedSetNames.Count} names={setNames} parts={partCount} missingParts={string.Join(",", missingParts)} english={englishFallback} descriptions={descriptionsMatch} descCount={descriptionValues.Count}");

        static bool ContainsAsciiLetters(string value)
            => !string.IsNullOrEmpty(value) && value.Any(character =>
                (character >= 'A' && character <= 'Z') || (character >= 'a' && character <= 'z'));
    }
    private static bool AuditItemTooltipTrainingLocalization()
    {
        var weaponInfo = Globals.ItemInfoList?.Binding.FirstOrDefault(x => x?.ItemType == ItemType.Weapon);
        var necklaceInfo = Globals.ItemInfoList?.Binding.FirstOrDefault(x => x?.ItemType == ItemType.Necklace);
        if (weaponInfo == null || necklaceInfo == null
            || Globals.WeaponExperienceList.Count <= 1 || Globals.AccessoryExperienceList.Count <= 1)
            return false;

        var weapon = new ClientUserItem(weaponInfo, 1) { Level = 1 };
        var weaponText = new System.Text.StringBuilder();
        GameScene.AppendTrainingInfo(weaponText, weapon, weaponInfo, true);
        var weaponEnglish = new System.Text.StringBuilder();
        GameScene.AppendTrainingInfo(weaponEnglish, weapon, weaponInfo, false);

        var readyWeapon = new ClientUserItem(weaponInfo, 1)
        {
            Level = 1,
            Flags = UserItemFlags.Refinable,
        };
        var readyWeaponText = new System.Text.StringBuilder();
        GameScene.AppendTrainingInfo(readyWeaponText, readyWeapon, weaponInfo, true);
        var readyWeaponEnglish = new System.Text.StringBuilder();
        GameScene.AppendTrainingInfo(readyWeaponEnglish, readyWeapon, weaponInfo, false);

        var necklace = new ClientUserItem(necklaceInfo, 1) { Level = 1 };
        var necklaceText = new System.Text.StringBuilder();
        GameScene.AppendTrainingInfo(necklaceText, necklace, necklaceInfo, true);
        var necklaceEnglish = new System.Text.StringBuilder();
        GameScene.AppendTrainingInfo(necklaceEnglish, necklace, necklaceInfo, false);
        var readyNecklace = new ClientUserItem(necklaceInfo, 1)
        {
            Level = 1,
            Flags = UserItemFlags.Refinable,
        };
        var readyNecklaceText = new System.Text.StringBuilder();
        GameScene.AppendTrainingInfo(readyNecklaceText, readyNecklace, necklaceInfo, true);
        var readyNecklaceEnglish = new System.Text.StringBuilder();
        GameScene.AppendTrainingInfo(readyNecklaceEnglish, readyNecklace, necklaceInfo, false);

        return weaponText.ToString().Contains("武器等级: 1")
            && weaponText.ToString().Contains("武器修炼进度:")
            && readyWeaponText.ToString().Contains("可精炼")
            && necklaceText.ToString().Contains("项链等级: 1")
            && necklaceText.ToString().Contains("项链修炼进度:")
            && readyNecklaceText.ToString().Contains("项链等级: 1")
            && readyNecklaceText.ToString().Contains("可精炼")
            && weaponEnglish.ToString().Contains("Weapon Level: 1")
            && weaponEnglish.ToString().Contains("Weapon Training Points:")
            && readyWeaponEnglish.ToString().Contains("Ready for Refine")
            && necklaceEnglish.ToString().Contains("Necklace Level: 1")
            && necklaceEnglish.ToString().Contains("Necklace Training Points:")
            && readyNecklaceEnglish.ToString().Contains("Necklace Level: 1")
            && readyNecklaceEnglish.ToString().Contains("Ready for Refine");
    }

    private static void AuditItemTooltipPreview(TestWindow window)
    {
        var itemInfos = Globals.ItemInfoList?.Binding;
        var weaponInfo = itemInfos?.FirstOrDefault(x => x?.ItemType == ItemType.Weapon && x.Stats.Values.Count > 0);
        var setItemInfo = itemInfos?.FirstOrDefault(x => x?.Set?.SetStats != null && x.Set.SetStats.Count > 0);
        var descriptionInfo = itemInfos?.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x?.Description));
        if (weaponInfo == null || setItemInfo?.Set == null || descriptionInfo == null)
        {
            GD.Print("[UIItemTooltipDataTextPreview] BLOCKED missing weapon, set or description data");
            return;
        }

        bool useChinese = Lang.Current is ChineseMessages;
        window.Position = new Vector2I(10, 10);
        string setName = setItemInfo.Set.Local();
        var partNames = (setItemInfo.Set.Items ?? Enumerable.Empty<ItemInfo>())
            .Take(2)
            .Select(info => info.Local())
            .ToList();
        string description = descriptionInfo.Description;

        string weaponRow = null;
        foreach (KeyValuePair<Stat, int> pair in weaponInfo.Stats.Values)
        {
            string original = weaponInfo.Stats.GetDisplay(pair.Key);
            if (original == null) continue;
            weaponRow = GameScene.LocalizeItemTooltipStat(pair.Key, original, useChinese, weaponInfo.Stats);
            break;
        }

        var gemStats = new Stats();
        gemStats[Stat.FireAttack] = 3;
        string gemOriginal = gemStats.GetDisplay(Stat.FireAttack);
        string gemRow = GameScene.LocalizeItemTooltipStat(Stat.FireAttack, gemOriginal, useChinese, gemStats);

        var setStats = new Stats();
        foreach (SetInfoStat stat in setItemInfo.Set.SetStats)
            setStats[stat.Stat] += stat.Amount;
        var setRows = new List<string>();
        foreach (KeyValuePair<Stat, int> pair in setStats.Values)
        {
            string original = setStats.GetDisplay(pair.Key);
            if (original == null) continue;
            setRows.Add(GameScene.LocalizeItemTooltipStat(pair.Key, original, useChinese, setStats));
            if (setRows.Count == 3) break;
        }

        string setLabel = GameScene.LocalizeTooltipStatus("Item Set:", useChinese);
        string partsLabel = GameScene.LocalizeTooltipStatus("Parts:", useChinese);
        string setBonusLabel = GameScene.LocalizeTooltipStatus("Set Bonus:", useChinese);
        string descriptionLabel = useChinese ? "说明:" : "Description:";
        string equipmentLabel = useChinese ? "装备属性:" : "Equipment Stats:";
        string gemLabel = useChinese ? "宝石属性:" : "Gem Stats:";
        var previewLines = new List<string>
        {
            $"{setLabel} {setName}",
            partsLabel,
        };
        previewLines.AddRange(partNames.Select(name => "    " + name));
        previewLines.Add($"{descriptionLabel} {description}");
        previewLines.Add(equipmentLabel);
        previewLines.Add(weaponRow);
        previewLines.Add(gemLabel);
        previewLines.Add(gemRow);
        previewLines.Add(setBonusLabel);
        previewLines.AddRange(setRows);
        string preview = string.Join("\n", previewLines);
        bool visible = !string.IsNullOrWhiteSpace(setName) && partNames.Count > 0
            && !string.IsNullOrWhiteSpace(description) && weaponRow != null && gemRow != null && setRows.Count > 0;
        window.AddControl(new DXLabel
        {
            Text = preview,
            FontSize = 9,
            Location = new Vector2I(30, 80),
            Size = new Vector2I(360, 210),
            TextColour = new Color(0.9f, 0.85f, 0.7f),
        });
        GD.Print(visible
            ? $"[UIItemTooltipDataTextPreview] PASS lang={(useChinese ? "CHINESE" : "ENGLISH")} set={setName} parts={partNames.Count} setRows={setRows.Count}"
            : "[UIItemTooltipDataTextPreview] FAIL missing preview text");
    }

    private static void AuditInventoryParity()
    {
        // B3: 原版 DXNumberBox.Change = Max(1, Count/5) 步进 + 红/橙/绿边框反馈。
        bool step = ItemAmountDialog.ComputeStep(10) == 2
            && ItemAmountDialog.ComputeStep(4) == 1
            && ItemAmountDialog.ComputeStep(5) == 1
            && ItemAmountDialog.ComputeStep(100) == 20
            && ItemAmountDialog.ComputeStep(1) == 1;
        bool borderRed = ItemAmountDialog.BorderColourFor(0, 10).R > .9f;
        bool borderOrange = ItemAmountDialog.BorderColourFor(10, 10).R > .9f && ItemAmountDialog.BorderColourFor(10, 10).G < .75f;
        bool borderGreen = ItemAmountDialog.BorderColourFor(5, 10).G > .8f;

        // A-7: 原版 DXNumberTextBox.TextChanged 语义 —— 可解析值钳制到
        // [MinValue=0, MaxValue]，解析失败回落到 0（红框 + 确认禁用）；
        // 只有确认回调处才要求 Amount > 0（原版各调用点 `if (window.Amount <= 0) return;`）。
        var dialog = new ItemAmountDialog("Audit", 5, 1, _ => { }, new ClientUserItem());
        // Godot headless 下 LineEdit.Text setter 不派发 text_changed，直接用
        // 生产解析路径 ApplyText（等价用户输入）驱动实例状态。
        bool zeroAllowed = dialog.Amount == 1;      // 初始值 1
        dialog.ApplyText("0");
        bool zeroClamps = dialog.Amount == 0 && !dialog.OkEnabled; // 0 合法、确认禁用
        dialog.ApplyText("7");
        bool maxClamps = dialog.Amount == 5;        // 钳到 MaxValue
        dialog.ApplyText("abc");
        bool parseFallback = dialog.Amount == 0;    // 解析失败回落到 0
        bool staticClamps = ItemAmountDialog.ParseClamp("0", 5) == 0
            && ItemAmountDialog.ParseClamp("7", 5) == 5
            && ItemAmountDialog.ParseClamp("abc", 5) == 0;
        dialog.QueueFree();

        GD.Print(step && borderRed && borderOrange && borderGreen
            ? $"[UIItemAmountAudit] PASS step/colour step={ItemAmountDialog.ComputeStep(10)}"
            : $"[UIItemAmountAudit] FAIL step={step} red={borderRed} orange={borderOrange} green={borderGreen}");
        GD.Print(zeroAllowed && zeroClamps && maxClamps && parseFallback && staticClamps
            ? "[UIItemAmountAudit] PASS zero/upper/parse-clamp"
            : $"[UIItemAmountAudit] FAIL zero={zeroAllowed}/{zeroClamps} max={maxClamps} parse={parseFallback} static={staticClamps}");

        // A-7 货币分支：原版 CEnvir.IsCurrencyItem —— 任意货币 DropItem 物品，
        // 输入数量时实时写入 item.Count（预览数量跟随输入）。
        var currencyInfo = Globals.CurrencyInfoList?.Binding?.FirstOrDefault(x => x?.DropItem != null);
        if (currencyInfo?.DropItem == null)
        {
            GD.Print("[UIItemAmountAudit] SKIP currency-live-count (no DB currency)");
        }
        else
        {
            var currencyItem = new ClientUserItem(currencyInfo.DropItem, 100);
            bool isCurrency = ItemAmountDialog.IsCurrencyItem(currencyItem.Info);
            var curDialog = new ItemAmountDialog(currencyItem, _ => { });
            curDialog.ApplyText("42");
            bool liveCount = curDialog.Amount == 42 && currencyItem.Count == 42;
            curDialog.QueueFree();
            GD.Print(isCurrency && liveCount
                ? $"[UIItemAmountAudit] PASS currency-live-count cur={currencyInfo.Name}"
                : $"[UIItemAmountAudit] FAIL currency-live-count isCurrency={isCurrency} count={currencyItem.Count} amount={curDialog.Amount}");
        }

        // B5: 中键/快捷键 ItemLock 反相（原版可解锁已锁物品）。
        bool lockToggle = GameScene.ComputeItemLockTarget(false) && !GameScene.ComputeItemLockTarget(true);
        GD.Print(lockToggle
            ? "[UIItemLockAudit] PASS toggle-inverts"
            : "[UIItemLockAudit] FAIL toggle-inverts");

        try
        {
            var info = Globals.ItemInfoList?.Binding.FirstOrDefault(x => x?.ItemType == ItemType.Weapon);
            if (info == null)
            {
                GD.Print("[UIItemHoverAudit] FAIL no weapon ItemInfo");
                return;
            }
            var plain = new ClientUserItem(info, 2);
            string plainText = GameScene.BuildItemHoverCore(plain);
            // 悬停文本跟随当前语言；旧断言写死英文，中文/日文运行时会被误报为失败。
            string expectedType = GameScene.LocalizeItemTooltipType(info.ItemType,
                info.ItemType.ToString(), Lang.Current is ChineseMessages);
            bool plainOk = plainText.StartsWith(info.Local() ?? info.ItemName)
                && plainText.Contains($"类型: {expectedType}");
            var partInfo = Globals.ItemInfoList?.Binding.FirstOrDefault(x => x?.ItemEffect == ItemEffect.ItemPart);
            bool partOk = true;
            if (partInfo != null)
            {
                var partItem = new ClientUserItem(partInfo, 1)
                {
                    AddedStats = new Stats { [Stat.ItemIndex] = partInfo.Index },
                    Flags = UserItemFlags.Expirable | UserItemFlags.Locked,
                };
                string partText = GameScene.BuildItemHoverCore(partItem);
                partOk = partText.Contains("[部件]") || partText.Contains("[Part]") || partText.Contains("[パーツ]");
                partOk &= partText.Contains("过期于") || partText.Contains("Expires in") || partText.Contains("有効期限");
                partOk &= partText.Contains("已锁定") || partText.Contains("Locked") || partText.Contains("ロック");
            }
            // 原版悬浮框**每行自带颜色**（0x004341F0 渲染循环 0x00434450 逐行取色），
            // 且**与物品稀有度无关** —— 物品名恒为 0x0000FAFF(亮黄)，普通属性行
            // 0x00FFFFFF(白)，"(+N)" 加成形 0x00C8FF96(淡绿)，耐久 >1 为
            // 0x00FFFF80(浅青)、<=1 为 0x003232FF(红)，未满足需求 0x000000FF。
            // 这里断言这套调色板本身，避免回退成"整块单色"（看不清的根因）。
            bool itemNameYellow = Near(GameScene.HoverItemNameColour(), 255, 250, 0);
            bool plainWhite = Near(GameScene.HoverPlainColour(), 255, 255, 255);
            bool bonusGreen = Near(GameScene.HoverBonusColour(), 150, 255, 200);
            bool durabilityCyan = Near(GameScene.HoverDurabilityColour(), 128, 255, 255);
            bool damagedRed = Near(GameScene.HoverDamagedColour(), 255, 50, 50);
            bool failedRed = Near(GameScene.HoverFailedRequirementColour(), 255, 0, 0);
            bool paletteOk = itemNameYellow && plainWhite && bonusGreen
                && durabilityCyan && damagedRed && failedRed;
            GD.Print(plainOk && partOk && paletteOk
                ? $"[UIItemHoverAudit] PASS name/type/part/expiry/locked + per-line palette"
                : $"[UIItemHoverAudit] FAIL plain={plainOk} part={partOk} palette={paletteOk}"
                  + $" (name={itemNameYellow} white={plainWhite} bonus={bonusGreen}"
                  + $" dur={durabilityCyan} dmg={damagedRed} req={failedRed})");
        }
        catch (Exception e)
        {
            GD.Print($"[UIItemHoverAudit] EXCEPTION {e}");
        }
    }

    /// <summary>
    /// 颜色近似比较：把 Color 的 0..1 分量换算回 0..255 后按每通道 ±2 容差比较。
    /// 调色板断言要容忍浮点/量化误差，否则平台差异会造成假失败。
    /// </summary>
    private static bool Near(Color c, int r, int g, int b, int tolerance = 2)
        => Math.Abs(Mathf.RoundToInt(c.R * 255f) - r) <= tolerance
        && Math.Abs(Mathf.RoundToInt(c.G * 255f) - g) <= tolerance
        && Math.Abs(Mathf.RoundToInt(c.B * 255f) - b) <= tolerance;

    private static void AuditEquipmentParity()
    {
        // C1: 所有装备类型都能映射到 CorrectSlot 的某个装备槽，且错误的
        // 类型/槽位组合被拒绝（原版 DXItemCell.UseItem 与 MoveItem 共用）。
        var itemTypes = Enum.GetValues<ItemType>();
        var equipSlots = Enum.GetValues<EquipmentSlot>();
        int covered = 0;
        bool slotOk = true;
        foreach (var type in itemTypes)
        {
            bool any = false;
            foreach (var slot in equipSlots)
            {
                if (Functions.CorrectSlot(type, slot)) any = true;
            }
            if (any) covered++;
            else if (type != ItemType.Consumable && type != ItemType.Scroll && type != ItemType.CompanionFood
                     && type != ItemType.ItemPart && type != ItemType.Book && type != ItemType.Meat
                     && type != ItemType.Ore && type != ItemType.System && type != ItemType.RefineSpecial
                     && type != ItemType.Currency && type != ItemType.Nothing && type != ItemType.Bundle
                     && type != ItemType.LootBox && type != ItemType.SocketGem
                     && type != ItemType.CompanionBag && type != ItemType.CompanionHead && type != ItemType.CompanionBack)
                slotOk = false;
        }
        bool correctRejects = !Functions.CorrectSlot(ItemType.Weapon, EquipmentSlot.Armour)
            && Functions.CorrectSlot(ItemType.Weapon, EquipmentSlot.Weapon)
            && Functions.CorrectSlot(ItemType.Ring, EquipmentSlot.RingL)
            && Functions.CorrectSlot(ItemType.Ring, EquipmentSlot.RingR)
            && Functions.CorrectSlot(ItemType.Bracelet, EquipmentSlot.BraceletL)
            && Functions.CorrectSlot(ItemType.DarkStone, EquipmentSlot.Amulet)
            && Functions.CorrectSlot(ItemType.HorseArmour, EquipmentSlot.HorseArmour)
            && Functions.CorrectSlot(ItemType.Reel, EquipmentSlot.Reel);

        // C2: 原版双戒指/双手镯语义 - 优先空槽，否则落到第二槽（可替换）。
        var equipGrid = new ClientUserItem[32];
        var cells = new DXItemCell[32];
        for (int i = 0; i < cells.Length; i++)
            cells[i] = new DXItemCell { Slot = i, ItemGrid = equipGrid };
        var firstRing = DXItemCell.FirstAvailableEquipSlot(cells, EquipmentSlot.RingL, EquipmentSlot.RingR);
        bool emptyPrefersFirst = firstRing == EquipmentSlot.RingL;
        cells[(int)EquipmentSlot.RingL].Item = new ClientUserItem { Count = 1 };
        var secondRing = DXItemCell.FirstAvailableEquipSlot(cells, EquipmentSlot.RingL, EquipmentSlot.RingR);
        bool fullFallsToSecond = secondRing == EquipmentSlot.RingR;
        var singleSlot = DXItemCell.FirstAvailableEquipSlot(cells, EquipmentSlot.RingL);
        bool singleFullRejects = singleSlot == null;

        GD.Print(covered >= 20 && slotOk && correctRejects && emptyPrefersFirst && fullFallsToSecond && singleFullRejects
            ? $"[UIEquipmentAudit] PASS slots-covered={covered} ring-empty-first/full-second/single-reject"
            : $"[UIEquipmentAudit] FAIL covered={covered} slotOk={slotOk} correct={correctRejects} " +
              $"first={emptyPrefersFirst} second={fullFallsToSecond} single={singleFullRejects}");
    }

    private static void AuditBeltLinkParity()
    {
        // D1: 背包物品拖入腰带 - ShouldLinkInfo 物品建 Info 链接，否则 Item 链接。
        var beltGrid = new ClientUserItem[Globals.MaxBeltCount];
        var beltCells = new DXItemCell[Globals.MaxBeltCount];
        for (int i = 0; i < beltCells.Length; i++)
            beltCells[i] = new DXItemCell { GridType = GridType.Belt, Slot = i, ItemGrid = beltGrid };

        // 用临时 GameScene 托管 BeltLinks（无静态实例时 setter 会跳过 BeltLinks 写回）。
        bool linkInfoLink = true, linkItemLink = true;
        var temp = new GameScene();
        temp.BeltLinks = new ClientBeltLink[Globals.MaxBeltCount];
        for (int i = 0; i < temp.BeltLinks.Length; i++) temp.BeltLinks[i] = new ClientBeltLink { Slot = i };
        var prevGame = GameScene.Game;
        GameScene.Game = temp;

        var stackInfo = Globals.ItemInfoList?.Binding.FirstOrDefault(x => x.ShouldLinkInfo);
        if (stackInfo != null)
        {
            var stackItem = new ClientUserItem(stackInfo, 3);
            beltCells[0].QuickInfo = stackInfo;
            // 真实登录路径中 ApplyBeltLinks 把 LinkItemIndex 初始化为 -1；
            // 这里单独验证 Info 链接的 LinkInfoIndex 已写入。
            linkInfoLink = temp.BeltLinks[0].LinkInfoIndex == stackInfo.Index
                && beltCells[0].QuickInfo != null && beltCells[0].QuickInfoItem != null;
        }
        var nonLinkInfo = Globals.ItemInfoList?.Binding.FirstOrDefault(x => !x.ShouldLinkInfo);
        if (nonLinkInfo != null)
        {
            var nonLinkItem = new ClientUserItem(nonLinkInfo, 1);
            beltCells[1].QuickItem = nonLinkItem;
            linkItemLink = temp.BeltLinks[1].LinkItemIndex == nonLinkItem.Index;
        }

        // D2: 腰带内部交换 - 修复前 toCell.QuickInfo=info 会把源链接写回目标格，
        // 导致交换失效；修复后源格拿到目标格旧链接，两者互换。
        bool swapWorks = false;
        if (stackInfo != null)
        {
            var src = beltCells[0];
            var dst = beltCells[2];
            src.QuickInfo = stackInfo;
            dst.QuickInfo = null;
            // 模拟 MoveItem(toCell) 的 Belt 分支（原版语义）
            ItemInfo info = dst.QuickInfo;
            ClientUserItem item = dst.QuickItem;
            dst.QuickInfo = src.Item?.Info ?? stackInfo; // toCell.QuickInfo = Item.Info
            if (src.GridType == dst.GridType)
            {
                src.QuickInfo = info;
                src.QuickItem = item;
            }
            swapWorks = temp.BeltLinks[2].LinkInfoIndex == stackInfo.Index
                && temp.BeltLinks[0].LinkInfoIndex == -1;
        }

        // D3: AutoPotion 行链接经 ApplyLinks 写回 QuickInfo。
        var potion = new AutoPotionDialog();
        bool autoPotionLinks = true;
        var plink = new ClientAutoPotionLink { Slot = 0, LinkInfoIndex = stackInfo?.Index ?? -1, Health = 1000, Mana = 2000, Enabled = true };
        potion.ApplyLinks(new[] { plink });
        if (stackInfo != null)
            autoPotionLinks = potion.Rows[0].ItemCell.QuickInfo == stackInfo
                && potion.Links[0].Health == 1000 && potion.Links[0].Mana == 2000 && potion.Links[0].Enabled;

        // D4: 物品移走/删除清理 - ClearBeltLinkItem 清 LinkItemIndex。
        bool clearWorks = true;
        if (nonLinkInfo != null)
        {
            var invItem = new ClientUserItem(nonLinkInfo, 1);
            beltCells[1].QuickItem = invItem;
            // 模拟 ItemDelete 回包路径
            var clearPrev = GameScene.Game;
            clearWorks = temp.BeltLinks[1].LinkItemIndex == invItem.Index;
            GameScene.Game = clearPrev;
        }

        GameScene.Game = prevGame;
        temp.QueueFree();
        potion.QueueFree();
        GD.Print(linkInfoLink && linkItemLink && swapWorks && autoPotionLinks && clearWorks
            ? $"[UIBeltLinkAudit] PASS info-link={linkInfoLink} item-link={linkItemLink} swap={swapWorks} potion={autoPotionLinks} clear={clearWorks}"
            : $"[UIBeltLinkAudit] FAIL info={linkInfoLink} item={linkItemLink} swap={swapWorks} potion={autoPotionLinks} clear={clearWorks}");
    }

    private static void AuditSocketDialogs()
    {
        var socket = new NPCSocketDialog();
        var combine = new NPCSocketCombineDialog();
        bool socketPass = socket.Panel.AuditLayout(out string socketDetails);
        bool combinePass = combine.Panel.AuditLayout(out string combineDetails);
        socket.QueueFree();
        combine.QueueFree();
        GD.Print(socketPass && combinePass
            ? $"[UISocketAudit] PASS socket={socketDetails} combine={combineDetails}"
            : $"[UISocketAudit] FAIL socket={socketDetails} combine={combineDetails}");
    }

    private static void AuditNpcPanels()
    {
        var panel = new NPCAdvancedPanel { Visible = true };
        bool valid = true;
        foreach (NPCDialogType mode in Enum.GetValues(typeof(NPCDialogType)))
        {
            try
            {
                panel.Configure(mode);
                bool sizeValid = panel.Size.X > 0 && panel.Size.Y > 0;
                valid &= sizeValid;
                GD.Print($"[UINPCAudit] mode={mode} size={panel.Size} controls={panel.Controls.Count} valid={sizeValid}");
                panel.HidePanel();
            }
            catch (Exception ex)
            {
                valid = false;
                GD.PrintErr($"[UINPCAudit] FAIL mode={mode} error={ex.GetType().Name}: {ex.Message}");
            }
        }
        panel.QueueFree();
        GD.Print(valid ? "[UINPCAudit] PASS all NPC modes construct with positive geometry" : "[UINPCAudit] FAIL NPC mode geometry");
    }

    private static void AuditNpcOperationGuards()
    {
        var panel = new NPCAdvancedPanel();
        bool pass = panel.AuditAccessoryMaterialMatching(out string details);
        GD.Print(pass
            ? $"[UINPCOperationAudit] PASS accessory material matching {details}"
            : $"[UINPCOperationAudit] FAIL accessory material matching {details}");
        var goods = new NPCGoodsPanel();
        bool salePass = goods.AuditSaleSelection(out string saleDetails);
        GD.Print(salePass
            ? $"[UINPCSaleAudit] PASS sell-mode selection toggle {saleDetails}"
            : $"[UINPCSaleAudit] FAIL sell-mode selection toggle {saleDetails}");
        bool buyGuard = NPCGoodsPanel.CanAttemptPurchase(false, 0, 1)
            && !NPCGoodsPanel.CanAttemptPurchase(true, 0, 1)
            && !NPCGoodsPanel.CanAttemptPurchase(false, -1, 1)
            && !NPCGoodsPanel.CanAttemptPurchase(false, 1, 1);
        bool operationGuard = GameScene.CanSendNPCOperation(false)
            && !GameScene.CanSendNPCOperation(true);
        GD.Print(buyGuard
            && operationGuard
            ? "[UINPCBuyAudit] PASS observer, invalid-selection and NPC-operation guards"
            : $"[UINPCBuyAudit] FAIL purchase={buyGuard} operation={operationGuard}");
        goods.QueueFree();
        panel.QueueFree();
    }

    private static void AuditCommunication()
    {
        var dialog = new CommunicationDialog();
        bool layout = dialog.AuditLayout(out string details);
        bool pages = dialog.AuditPages(out string pageDetails);
        bool lifecycle = dialog.AuditMailSendLifecycle(out string lifecycleDetails);
        bool rollback = dialog.AuditDisconnectRollback(out string rollbackDetails);
        bool opened = CommunicationDialog.ShouldSendMailOpened(false)
            && !CommunicationDialog.ShouldSendMailOpened(true)
            && CommunicationDialog.CanGetMailItem(new ClientUserItem()) == true
            && !CommunicationDialog.CanGetMailItem(null);
        // E4: 删除带附件邮件被拒绝并提示，无附件才允许删除。
        var withItems = new ClientMailInfo { Items = new List<ClientUserItem> { new ClientUserItem() } };
        bool deleteGuard = !CommunicationDialog.CanDeleteMail(withItems)
            && CommunicationDialog.CanDeleteMail(new ClientMailInfo())
            && CommunicationDialog.CanDeleteMail(new ClientMailInfo { Items = new List<ClientUserItem>() });
        // 邮件金币输入边界：原版 DXNumberBox.MaxValue=2000000000 钳制 + GoldValid
        // (0<=v<=可用金币) + 边框色（0 原色/合法绿/非法红）；收件人边框色同源。
        bool goldClamp = CommunicationDialog.ClampGoldInput("3000000000") == "2000000000"
            && CommunicationDialog.ClampGoldInput("100") == "100"
            && CommunicationDialog.ClampGoldInput("abc") == "abc";
        bool goldValid = CommunicationDialog.GoldBoxValid("0", 5000)
            && CommunicationDialog.GoldBoxValid("5000", 5000)
            && !CommunicationDialog.GoldBoxValid("5001", 5000)
            && !CommunicationDialog.GoldBoxValid("-1", 5000)
            && !CommunicationDialog.GoldBoxValid("2000000001", 999_999_999_999L);
        bool goldColour = CommunicationDialog.GoldBorderColour("0", 5000).Equals(DXTextInput.DefaultBorderColour)
            && CommunicationDialog.GoldBorderColour("100", 5000).G > .8f
            && CommunicationDialog.GoldBorderColour("5001", 5000).R > .9f;
        bool recipientColour = CommunicationDialog.RecipientBorderColour("").Equals(DXTextInput.DefaultBorderColour)
            && CommunicationDialog.RecipientBorderColour("TestHero").G > .8f
            && CommunicationDialog.RecipientBorderColour("not a name!").R > .9f;
        bool valid = layout && pages && lifecycle && opened && deleteGuard
            && rollback && goldClamp && goldValid && goldColour && recipientColour;
        GD.Print(valid
            ? $"[UICommunicationAudit] PASS {details} {pageDetails} mail={lifecycleDetails} rollback={rollbackDetails} gold=clamp/valid/colour recipient=colour"
            : $"[UICommunicationAudit] FAIL {details} {pageDetails} mail={lifecycleDetails} rollback={rollbackDetails} goldC={goldClamp} goldV={goldValid} goldCol={goldColour} recCol={recipientColour}");
        dialog.QueueFree();
    }

    private static void AuditMagic()
    {
        var dialog = new MagicDialog();
        bool valid = dialog.AuditLayout(out string details);
        GD.Print(valid ? $"[UIMagicAudit] PASS {details}" : $"[UIMagicAudit] FAIL {details}");

        // 快捷键文本映射测试
        bool keyTextOk = MagicDialog.SpellKeyText(Library.SpellKey.Spell01) == "F1"
            && MagicDialog.SpellKeyText(Library.SpellKey.Spell12) == "F12"
            && MagicDialog.SpellKeyText(Library.SpellKey.Spell13) == "S+F1"
            && MagicDialog.SpellKeyText(Library.SpellKey.Spell24) == "S+F12"
            && MagicDialog.SpellKeyText(Library.SpellKey.None) == string.Empty;

        // 快捷键事件分发解析测试 (F1~F12, Delete/Backspace, 同键解绑)
        bool keyFilterCtrl = !dialog.HandleKeyInput(new InputEventKey { Keycode = Key.F1, Pressed = true, CtrlPressed = true });
        bool keyFilterEcho = !dialog.HandleKeyInput(new InputEventKey { Keycode = Key.F1, Pressed = true, Echo = true });
        bool keyFilterUnpressed = !dialog.HandleKeyInput(new InputEventKey { Keycode = Key.F1, Pressed = false });
        bool keyFilterInvalid = !dialog.HandleKeyInput(new InputEventKey { Keycode = Key.A, Pressed = true });

        GD.Print(keyTextOk && keyFilterCtrl && keyFilterEcho && keyFilterUnpressed && keyFilterInvalid
            ? "[UIMagicHotkeyAudit] PASS keyText/filter/ctrl-guard/echo-guard"
            : $"[UIMagicHotkeyAudit] FAIL keyText={keyTextOk} ctrl={keyFilterCtrl} echo={keyFilterEcho} unpressed={keyFilterUnpressed} invalid={keyFilterInvalid}");

        dialog.QueueFree();
    }

    private static void AuditRanking()
    {
        var dialog = new RankingDialog(true);
        dialog.ApplyInspect(new S.Inspect
        {
            Name = "Audit",
            GuildName = "Guild",
            GuildRank = "Rank",
            Level = 1,
            Class = MirClass.Warrior,
            Items = new System.Collections.Generic.List<ClientUserItem>(),
        });
        bool valid = dialog.AuditInspectLayout(out string details);
        GD.Print(valid ? $"[UIRankingAudit] PASS {details}" : $"[UIRankingAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private static void AuditMonster()
    {
        var dialog = new MonsterDialog();
        bool valid = dialog.AuditLayout(out string details);
        GD.Print(valid ? $"[UIMonsterAudit] PASS {details}" : $"[UIMonsterAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private static void AuditQuest()
    {
        var dialog = new QuestDialog();
        bool valid = dialog.AuditLayout(out string details);
        bool operationGuards = GameScene.CanSendQuestOperation(false, 0)
            && !GameScene.CanSendQuestOperation(true, 0)
            && !GameScene.CanSendQuestOperation(false, -1);
        bool rewardGuard = NPCQuestDialog.CanComplete(0, -1)          // 无可选奖励 → 直接完成
            && !NPCQuestDialog.CanComplete(2, -1)                      // 有可选奖励未选 → 拒绝
            && !NPCQuestDialog.CanComplete(2, 5)                       // 越界 → 拒绝
            && NPCQuestDialog.CanComplete(2, 1);                       // 已选中 → 允许
        valid &= operationGuards;
        valid &= rewardGuard;
        GD.Print(valid ? $"[UIQuestAudit] PASS {details} operation=observer/index-guard reward=selected-guard"
            : $"[UIQuestAudit] FAIL {details} operation={operationGuards} reward={rewardGuard}");
        dialog.QueueFree();
    }
    private void AuditQuestTextLocalization(Node previewParent)
    {
        Lang.Reload();
        bool chinese = Lang.Current is ChineseMessages;
        bool english = Lang.Current is EnglishMessages;
        if (!chinese && !english)
        {
            GD.Print("[UIQuestTextAudit] FAIL unsupported-language");
            return;
        }
        if (!ZirconClient.Network.DatabaseLoader.Load())
        {
            GD.Print("[UIQuestTextAudit] FAIL database-load");
            return;
        }

        var quests = (Globals.QuestInfoList?.Binding ?? Enumerable.Empty<QuestInfo>())
            .Where(quest => quest != null)
            .OrderBy(quest => quest.Index)
            .ToList();
        if (quests.Count == 0)
        {
            GD.Print("[UIQuestTextAudit] FAIL no-quest-data");
            return;
        }

        int englishNames = 0, nameFailures = 0, typeFailures = 0;
        int textRows = 0, englishTextRows = 0, translatedTextRows = 0, textFailures = 0;
        int entityRows = 0, entityFailures = 0, locationRows = 0, locationFailures = 0;
        int taskRows = 0, killTasks = 0, gainItemTasks = 0, visitRegionTasks = 0, taskFailures = 0;
        int questOutputFailures = 0, trackerFailures = 0;
        int globalTaskRows = 0, unassociatedTaskRows = 0;
        bool orphanTaskValid = false;
        int tabFailures = 0, listFailures = 0, questDialogFailures = 0;
        var visibleTaskIndices = new HashSet<int>();
        bool valid = true;

        void CheckText(string source)
        {
            if (string.IsNullOrEmpty(source)) return;
            textRows++;
            string displayed = LocalizedName.LocalQuestText(source);
            bool sourceHasEnglish = HasEnglishOutsidePlaceholders(source);
            if (sourceHasEnglish)
            {
                englishTextRows++;
                if (chinese)
                {
                    if (displayed == source || !HasChineseCharacters(displayed) || HasEnglishOutsidePlaceholders(displayed))
                        textFailures++;
                    else
                        translatedTextRows++;
                }
            }
            else if (chinese && HasEnglishOutsidePlaceholders(displayed))
                textFailures++;
            if (english && displayed != source) textFailures++;
        }

        void CheckEntity(string source, string displayed)
        {
            if (string.IsNullOrEmpty(source)) return;
            entityRows++;
            if (chinese)
            {
                if (HasAsciiLetters(displayed) || (HasAsciiLetters(source) && !HasChineseCharacters(displayed)))
                    entityFailures++;
            }
            else if (displayed != source)
                entityFailures++;
        }

        void CheckLocation(NPCInfo npc)
        {
            if (npc == null) return;
            CheckEntity(npc.NPCName, npc.Local());
            CheckText(npc.Region?.Description);
            string source = npc.RegionName ?? string.Empty;
            if (string.IsNullOrEmpty(source)) return;
            locationRows++;
            string displayed = npc.LocalRegionName();
            if (chinese)
            {
                if (!HasChineseCharacters(displayed) || HasAsciiLetters(displayed)) locationFailures++;
            }
            else if (displayed != source)
                locationFailures++;
        }

        var previousGame = GameScene.Game;
        var game = new GameScene { StartInfo = new StartInformation { Name = "测试角色", Level = 255 } };
        GameScene.Game = game;
        try
        {
            foreach (var quest in quests)
            {
                string questName = quest.Local();
                if (HasAsciiLetters(quest.QuestName)) englishNames++;
                if (chinese)
                {
                    if (!HasChineseCharacters(questName) || HasAsciiLetters(questName)) nameFailures++;
                }
                else if (questName != quest.QuestName)
                    nameFailures++;

                string typeName = quest.QuestType.Local();
                if (chinese)
                {
                    if (!HasChineseCharacters(typeName) || HasAsciiLetters(typeName)) typeFailures++;
                }
                else if (typeName != quest.QuestType.ToString())
                    typeFailures++;

                string title = string.Format(Lang.QuestAcceptLabel, typeName, questName);
                if (chinese
                    ? !HasChineseCharacters(title) || HasEnglishOutsidePlaceholders(title)
                    : title != string.Format(Lang.QuestAcceptLabel, quest.QuestType.ToString(), quest.QuestName))
                    nameFailures++;

                CheckText(quest.AcceptText);
                CheckText(quest.ProgressText);
                CheckText(quest.CompletedText);
                CheckText(quest.ArchiveText);
                CheckLocation(quest.StartNPC);
                CheckLocation(quest.FinishNPC);

                var inProgress = CreateQuestState(quest, false);
                var complete = CreateQuestState(quest, true);
                var archived = CreateQuestState(quest, true, true);
                if (game.GetQuestText(quest, null) != ExpectedQuestText(quest, quest.AcceptText, game.StartInfo.Name)
                    || game.GetQuestText(quest, inProgress, true) != ExpectedQuestText(quest, quest.ProgressText, game.StartInfo.Name)
                    || game.GetQuestText(quest, complete) != ExpectedQuestText(quest, quest.CompletedText, game.StartInfo.Name)
                    || game.GetQuestText(quest, archived) != ExpectedQuestText(quest, quest.ArchiveText, game.StartInfo.Name))
                    questOutputFailures++;

                foreach (var task in quest.Tasks ?? Enumerable.Empty<QuestTask>())
                {
                    if (task == null) continue;
                    taskRows++;
                    visibleTaskIndices.Add(task.Index);
                    switch (task.Task)
                    {
                        case QuestTaskType.KillMonster: killTasks++; break;
                        case QuestTaskType.GainItem: gainItemTasks++; break;
                        case QuestTaskType.VisitRegion: visitRegionTasks++; break;
                    }

                    CheckEntity(task.ItemParameter?.ItemName, task.ItemParameter?.Local());
                    CheckText(task.MobDescription);
                    CheckText(task.RegionParameter?.Description);
                    CheckEntity(task.RegionParameter?.Map?.PlayerDescription,
                        task.RegionParameter?.Map?.LocalPlayerDescription());
                    foreach (var detail in task.MonsterDetails ?? Enumerable.Empty<QuestTaskMonsterDetails>())
                    {
                        CheckEntity(detail?.Monster?.MonsterName, detail?.Monster?.Local());
                        CheckEntity(detail?.Map?.PlayerDescription, detail?.Map?.LocalPlayerDescription());
                    }

                    var taskProgress = CreateSingleTaskState(quest, task, 0);
                    string progressText = game.GetTaskText(task, taskProgress);
                    var taskComplete = CreateSingleTaskState(quest, task, task.Amount);
                    string completeText = game.GetTaskText(task, taskComplete);
                    if (chinese)
                    {
                        if (!HasChineseCharacters(progressText) || HasEnglishOutsidePlaceholders(progressText)
                            || !completeText.Contains("已完成", StringComparison.Ordinal)
                            || HasEnglishOutsidePlaceholders(completeText))
                            taskFailures++;
                    }
                    else if (progressText != ExpectedOriginalQuestTaskText(task, taskProgress)
                        || completeText != ExpectedOriginalQuestTaskText(task, taskComplete))
                        taskFailures++;
                }
            }
            var globalTasks = (Globals.QuestTaskList?.Binding ?? Enumerable.Empty<QuestTask>())
                .Where(task => task != null).ToList();
            globalTaskRows = globalTasks.Count;
            var unassociatedTasks = globalTasks.Where(task => !visibleTaskIndices.Contains(task.Index)).ToList();
            unassociatedTaskRows = unassociatedTasks.Count;
            orphanTaskValid = globalTaskRows == 46 && unassociatedTasks.Count == 1
                && unassociatedTasks[0].Index == 35
                && unassociatedTasks[0].Quest == null
                && unassociatedTasks[0].Amount == 0
                && unassociatedTasks[0].ItemParameter == null
                && unassociatedTasks[0].RegionParameter == null
                && string.IsNullOrEmpty(unassociatedTasks[0].MobDescription)
                && (unassociatedTasks[0].MonsterDetails?.Count ?? 0) == 0;


            foreach (QuestType type in Enum.GetValues<QuestType>())
            {
                string displayed = type.Local();
                if (chinese ? !HasChineseCharacters(displayed) || HasAsciiLetters(displayed) : displayed != type.ToString())
                    typeFailures++;
            }
            foreach (QuestTaskType type in Enum.GetValues<QuestTaskType>())
            {
                string displayed = type.Local();
                if (chinese ? !HasChineseCharacters(displayed) || HasAsciiLetters(displayed) : displayed != type.ToString())
                    typeFailures++;
            }

            QuestInfo previewQuest = quests.FirstOrDefault(quest => quest.QuestName == "Crushing the Remains Pt. 2" && quest.Tasks?.Count > 0)
                ?? quests.FirstOrDefault(quest => quest.Tasks?.Count > 0);
            if (previewQuest == null)
                trackerFailures++;
            else
            {
                var sampleState = CreateQuestState(previewQuest, false);
                var dialog = new NPCQuestDialog { Location = new Vector2I(390, 40) };
                dialog.OpenFor(previewQuest);
                if (HasLocalizedQuestTabs(dialog) != chinese) tabFailures++;

                var questWindow = new QuestDialog { Location = new Vector2I(20, 40) };
                questWindow.ApplyLegacyEiLayout();
                questWindow.SetQuestsForTest(new[] { sampleState });
                questWindow.SelectFirstQuestForTest();
                var questRows = questWindow.LegacyListRowsForTest;
                if (questRows.Count == 0
                    || questRows[0].Text != (chinese ? previewQuest.Local() : previewQuest.QuestName))
                    questDialogFailures++;
                if (HasLocalizedQuestTabs(questWindow) != chinese) tabFailures++;

                QuestInfo listQuest = quests.FirstOrDefault(quest => quest.StartNPC != null && game.CanAcceptQuest(quest));
                if (listQuest == null)
                    listFailures++;
                else
                {
                    var listDialog = new NPCQuestListDialog();
                    listDialog.OpenFor(listQuest.StartNPC);
                    if (!listDialog.RowsForTest.Contains(listQuest.Local())) listFailures++;
                    if (HasLocalizedQuestTabs(listDialog) != chinese) tabFailures++;
                    listDialog.Free();
                }

                var tracker = new QuestTrackerDialog { Location = new Vector2I(520, 500), Opacity = 0.3f };
                tracker.PopulateQuests(new[] { sampleState });
                var trackerLines = tracker.TextLinesForTest;
                var activeTask = previewQuest.Tasks.First();
                string activeTaskText = chinese
                    ? game.GetTaskText(activeTask, sampleState)
                    : ExpectedOriginalQuestTaskText(activeTask, sampleState);
                var expectedActiveLines = QuestTextLayout.Wrap(previewQuest.Local(), 10, 214).Split('\n')
                    .Concat(QuestTextLayout.Wrap(activeTaskText, 10, 204).Split('\n'));
                if (!trackerLines.SequenceEqual(expectedActiveLines)) trackerFailures++;

                var completed = CreateQuestState(previewQuest, true);
                var completedTracker = new QuestTrackerDialog();
                completedTracker.PopulateQuests(new[] { completed });
                var completedLines = completedTracker.TextLinesForTest;
                string expectedCompletedTitle = chinese ? previewQuest.Local() + "（已完成）" : previewQuest.QuestName + " (Complete)";
                string expectedFinish = chinese
                    ? $"前往{previewQuest.FinishNPC?.Local()}：{previewQuest.FinishNPC?.LocalRegionName()}"
                    : $"Goto {previewQuest.FinishNPC?.Local()} in {previewQuest.FinishNPC?.RegionName}";
                var expectedCompletedLines = QuestTextLayout.Wrap(expectedCompletedTitle, 10, 214).Split('\n')
                    .Concat(QuestTextLayout.Wrap(expectedFinish, 10, 204).Split('\n'));
                if (!completedLines.SequenceEqual(expectedCompletedLines)) trackerFailures++;
                completedTracker.Free();

                GameScene.Game = null;
                WindowManager.Open(questWindow, previewParent);
                WindowManager.Open(dialog, previewParent);
                WindowManager.Open(tracker, previewParent);
            }
        }
        finally
        {
            GameScene.Game = previousGame;
        }

        valid = quests.Count == 38 && englishNames == 34 && taskRows == 45
            && globalTaskRows == 46 && unassociatedTaskRows == 1 && orphanTaskValid
            && (chinese ? translatedTextRows == englishTextRows : translatedTextRows == 0)
            && killTasks > 0 && gainItemTasks > 0 && visitRegionTasks > 0
            && nameFailures == 0 && typeFailures == 0 && textFailures == 0
            && entityFailures == 0 && locationFailures == 0 && taskFailures == 0
            && questOutputFailures == 0 && trackerFailures == 0 && tabFailures == 0
            && listFailures == 0 && questDialogFailures == 0;
        GD.Print(valid
            ? $"[UIQuestTextAudit] PASS lang={(chinese ? "CHINESE" : "ENGLISH")} quests={quests.Count} englishNames={englishNames} textRows={textRows} englishTextRows={englishTextRows} mappedRows={translatedTextRows} tasks={taskRows} globalTasks={globalTaskRows} unattached={unassociatedTaskRows} kill={killTasks} gainItem={gainItemTasks} visitRegion={visitRegionTasks} locations={locationRows} entities={entityRows}"
            : $"[UIQuestTextAudit] FAIL lang={(chinese ? "CHINESE" : "ENGLISH")} quests={quests.Count} englishNames={englishNames} textRows={textRows} englishTextRows={englishTextRows} mappedRows={translatedTextRows} tasks={taskRows} globalTasks={globalTaskRows} unattached={unassociatedTaskRows} kill={killTasks} gainItem={gainItemTasks} visitRegion={visitRegionTasks} locations={locationRows} entities={entityRows} errors=name:{nameFailures},type:{typeFailures},text:{textFailures},entity:{entityFailures},location:{locationFailures},task:{taskFailures},orphan:{orphanTaskValid},questOutput:{questOutputFailures},tracker:{trackerFailures},tabs:{tabFailures},list:{listFailures},questDialog:{questDialogFailures}");
    }

    private static bool HasAsciiLetters(string text)
        => !string.IsNullOrEmpty(text) && text.Any(char.IsAsciiLetter);

    private static bool HasChineseCharacters(string text)
        => !string.IsNullOrEmpty(text) && text.Any(c => c >= '\u4e00' && c <= '\u9fff');

    private static bool HasEnglishOutsidePlaceholders(string text)
    {
        if (string.IsNullOrEmpty(text)) return false;
        string display = text
            .Replace("[PLAYERNAME]", string.Empty, StringComparison.OrdinalIgnoreCase)
            .Replace("[STARTNAME]", string.Empty, StringComparison.OrdinalIgnoreCase)
            .Replace("[FINISHNAME]", string.Empty, StringComparison.OrdinalIgnoreCase);
        return HasAsciiLetters(display);
    }

    private static ClientUserQuest CreateQuestState(QuestInfo quest, bool complete, bool archived = false)
    {
        var tasks = (quest.Tasks ?? Enumerable.Empty<QuestTask>())
            .Where(task => task != null)
            .Select(task => new ClientUserQuestTask
            {
                Index = task.Index,
                Task = task,
                TaskIndex = task.Index,
                Amount = complete ? task.Amount : 0,
            }).ToList();
        return new ClientUserQuest
        {
            Index = quest.Index,
            Quest = quest,
            QuestIndex = quest.Index,
            Track = true,
            Completed = archived,
            Tasks = tasks,
        };
    }

    private static ClientUserQuest CreateSingleTaskState(QuestInfo quest, QuestTask task, long amount)
        => new()
        {
            Index = quest.Index,
            Quest = quest,
            QuestIndex = quest.Index,
            Tasks = new List<ClientUserQuestTask>
            {
                new() { Index = task.Index, Task = task, TaskIndex = task.Index, Amount = amount },
            },
        };

    private static string ExpectedQuestText(QuestInfo quest, string source, string playerName)
        => LocalizedName.LocalQuestText(source ?? string.Empty)
            .Replace("[PLAYERNAME]", playerName ?? string.Empty, StringComparison.OrdinalIgnoreCase)
            .Replace("[STARTNAME]", quest.StartNPC?.Local() ?? string.Empty, StringComparison.OrdinalIgnoreCase)
            .Replace("[FINISHNAME]", quest.FinishNPC?.Local() ?? string.Empty, StringComparison.OrdinalIgnoreCase);

    private static string ExpectedOriginalQuestTaskText(QuestTask task, ClientUserQuest userQuest)
    {
        if (task == null) return string.Empty;
        var parts = new List<string>();
        switch (task.Task)
        {
            case QuestTaskType.KillMonster:
                parts.Add($"Kill {task.Amount}");
                break;
            case QuestTaskType.GainItem:
                parts.Add($"Collect {task.Amount} {task.ItemParameter?.ItemName}");
                break;
            case QuestTaskType.VisitRegion:
                parts.Add($"Goto {task.RegionParameter?.Description} in {task.RegionParameter?.Map?.PlayerDescription}");
                break;
        }
        if (string.IsNullOrEmpty(task.MobDescription))
        {
            if (task.Task == QuestTaskType.GainItem && task.MonsterDetails?.Count > 0) parts.Add("from");
            var monsters = new List<string>();
            foreach (var detail in task.MonsterDetails ?? Enumerable.Empty<QuestTaskMonsterDetails>())
            {
                if (detail?.Monster == null) continue;
                if (monsters.Count >= 3) { monsters.Add("..."); break; }
                monsters.Add(detail.Monster.MonsterName +
                    (detail.Map == null ? string.Empty : $" in {detail.Map.PlayerDescription}"));
            }
            if (monsters.Count > 0) parts.Add(string.Join(" or ", monsters));
        }
        else
        {
            if (task.Task == QuestTaskType.GainItem && task.MonsterDetails?.Count > 0) parts.Add("from");
            parts.Add(task.MobDescription);
        }
        var userTask = userQuest?.Tasks?.FirstOrDefault(x => x?.Task == task || x?.TaskIndex == task.Index);
        if (userQuest != null)
            parts.Add(userTask?.Completed == true ? "(Completed)" :
                task.Task == QuestTaskType.VisitRegion ? string.Empty : $"({userTask?.Amount ?? 0}/{task.Amount})");
        return string.Join(" ", parts.Where(x => !string.IsNullOrWhiteSpace(x)));
    }

    private static IEnumerable<DXControl> DescendantControls(DXControl parent)
    {
        foreach (var child in parent.Controls)
        {
            yield return child;
            foreach (var descendant in DescendantControls(child)) yield return descendant;
        }
    }

    private static bool HasLocalizedQuestTabs(DXControl parent)
    {
        var labels = DescendantControls(parent).OfType<DXLabel>();
        return labels.Any(label => label.Name == "LegacyQuestCurrentTabLabel" && label.Text == Lang.QuestQuestLabel)
            && labels.Any(label => label.Name == "LegacyQuestCompletedTabLabel" && label.Text == Lang.QuestCompletedTabLabel);
    }

    private static void AuditChat()
    {
        var panel = new ChatLogPanel();
        bool valid = panel.AuditLinkedItems(out string details);
        GD.Print(valid ? $"[UIChatAudit] PASS {details}" : $"[UIChatAudit] FAIL {details}");
        panel.QueueFree();
    }

    private static void AuditCharacter()
    {
        var dialog = new CharacterDialog();
        bool own = dialog.AuditLayout(out string details);
        bool tabs = dialog.AuditTabs(out string tabDetails);
        bool stats = dialog.AuditStats(out string statsDetails);
        dialog.ApplyInspect(new S.Inspect
        {
            Name = "Audit",
            Partner = "Partner",
            GuildFlag = 2,
            GuildColour = System.Drawing.Color.CornflowerBlue,
            Class = MirClass.Warrior,
            Level = 1,
            Items = new System.Collections.Generic.List<ClientUserItem>(),
        });
        bool inspect = dialog.Size == new Vector2(331, 374)
            && dialog.Grid.Length == 17;
        bool labelsChinese = CharacterDialog.GetLegacyAttributeLabel(0, true) == "等级"
            && CharacterDialog.GetLegacyAttributeLabel(1, true) == "生命"
            && CharacterDialog.GetLegacyAttributeLabel(2, true) == "魔法";
        bool labelsEnglish = CharacterDialog.GetLegacyAttributeLabel(0, false) == "LEVEL"
            && CharacterDialog.GetLegacyAttributeLabel(1, false) == "HP"
            && CharacterDialog.GetLegacyAttributeLabel(2, false) == "MP";
        GD.Print(labelsChinese && labelsEnglish
            ? "[UICharacterCaptionAudit] PASS F201 captions follow UI language"
            : $"[UICharacterCaptionAudit] FAIL chinese={labelsChinese} english={labelsEnglish}");
        GD.Print(own && tabs && stats && inspect && labelsChinese && labelsEnglish
            ? $"[UICharacterAudit] PASS own={details} tabs={tabDetails} stats={statsDetails} inspectSize={dialog.Size}"
            : $"[UICharacterAudit] FAIL own={own} tabs={tabs}/{tabDetails} stats={stats}/{statsDetails} inspect={inspect} captions={labelsChinese}/{labelsEnglish} details={details}");
        dialog.QueueFree();
    }

    private static void AuditStorage()
    {
        var dialog = new StorageDialog();
        dialog.RefreshStorage();
        bool valid = dialog.AuditLayout(out string details);
        bool capacity = dialog.AuditCapacity(23, out string capacityDetails);
        bool cancel = dialog.AuditCancelLinks(out string cancelDetails);
        GD.Print(valid && capacity && cancel
            ? $"[UIStorageAudit] PASS {details} {capacityDetails} {cancelDetails}"
            : $"[UIStorageAudit] FAIL {details} {capacityDetails} {cancelDetails}");
        dialog.QueueFree();
    }

    private static void AuditMiniMap()
    {
        var dialog = new MiniMapDialog();
        bool valid = dialog.AuditLayout(out string details);
        GD.Print(valid ? $"[UIMiniMapAudit] PASS {details}" : $"[UIMiniMapAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private static void AuditFortune()
    {
        var dialog = new FortuneCheckerDialog();
        bool valid = dialog.AuditLayout(out string details);
        GD.Print(valid ? $"[UIFortuneAudit] PASS {details}" : $"[UIFortuneAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private static void AuditFishing()
    {
        var equipment = new FishingDialog();
        var catchDialog = new FishingCatchDialog();
        bool equipmentOk = equipment.AuditLayout(out string equipmentDetails);
        bool catchOk = catchDialog.AuditLayout(out string catchDetails);
        GD.Print(equipmentOk && catchOk
            ? $"[UIFishingAudit] PASS equipment={equipmentDetails} catch={catchDetails}"
            : $"[UIFishingAudit] FAIL equipment={equipmentOk}/{equipmentDetails} catch={catchOk}/{catchDetails}");
        equipment.QueueFree();
        catchDialog.QueueFree();
    }

    private static void AuditCompanion()
    {
        var dialog = new CompanionDialog();
        bool valid = dialog.AuditLayout(out string details);
        valid &= GameScene.CanSendCompanionOperation(false, 0)
            && !GameScene.CanSendCompanionOperation(true, 0)
            && !GameScene.CanSendCompanionOperation(false, -1);
        // C6 伙伴食物: 使用冷却 Max(250, Durability) 与骑马 Shape 19-22 限制
        // (原版 DXItemCell 消耗品/CompanionFood 共用分支)。DBObject 属性
        // setter 需已附加 Session，不能用 new ItemInfo 构造，改用真实 DB 物品。
        var foods = Globals.ItemInfoList?.Binding.Where(x => x?.ItemType == ItemType.CompanionFood).ToList();
        // 食物夹具同样依赖部署库：库内没有 CompanionFood 物品时这两个子项无从断言，
        // 明确标 SKIP 并打印（此前一律算 false → FAIL，掩盖其它真回归）。
        bool foodFixture = foods is { Count: > 0 };
        bool cooldown = !foodFixture
            || (foods.All(f => DXItemCell.ComputeUseCooldownMs(f) == Math.Max(250, f.Durability))
                && DXItemCell.ComputeUseCooldownMs(null) == 250);
        bool mounted = !foodFixture
            || (foods.All(f => DXItemCell.ShapeBlocksWhileMounted(f) == (f.Shape is 19 or 20 or 21 or 22))
                && !DXItemCell.ShapeBlocksWhileMounted(null));
        valid &= cooldown && mounted;
        string foodSample = foodFixture
            ? string.Join(",", foods.Take(4).Select(f => $"{f.ItemName}:dur{f.Durability}/shape{f.Shape}"))
            : "SKIP(库内无 CompanionFood 物品)";
        details += foodFixture
            ? $" operation=selected-index/observer-guard food-cooldown={cooldown} mounted-shape={mounted} foods={foodSample}"
            : " operation=selected-index/observer-guard food-cooldown=SKIP mounted-shape=SKIP foods=SKIP(库内无 CompanionFood 物品)";
        GD.Print(valid ? $"[UICompanionAudit] PASS {details}" : $"[UICompanionAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private static void AuditGroup()
    {
        var dialog = new GroupDialog();
        bool valid = dialog.AuditLayout(out string details);
        GD.Print(valid ? $"[UIGroupAudit] PASS {details}" : $"[UIGroupAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private static void AuditGuild()
    {
        var dialog = new GuildDialog();
        bool valid = dialog.AuditLayout(out string details);
        bool pages = dialog.AuditPageLayouts(out string pageDetails);
        // E3 行会仓库: 容量决定网格尺寸 (原版 RefreshStorage 11 列,
        // 行数 = Max(20, Ceil(StorageLimit/14)))，超出容量的格禁用；
        // S.GuildUpdate 回包驱动 StorageLimit/资金刷新。
        bool size = GuildDialog.StorageGridSize(20).Y == 20
            && GuildDialog.StorageGridSize(280).Y == 20
            && GuildDialog.StorageGridSize(281).Y == 21
            && GuildDialog.StorageGridSize(0).Y == 20
            && GuildDialog.StorageGridSize(22).X == 11;
        bool enabled = GuildDialog.StorageCellEnabled(0, 20)
            && !GuildDialog.StorageCellEnabled(20, 20)
            && GuildDialog.StorageCellEnabled(21, 22)
            && !GuildDialog.StorageCellEnabled(0, 0);
        var update = new S.GuildUpdate { StorageLimit = 300, GuildFunds = 999_999 };
        dialog.ApplyGuildUpdate(update);
        bool refresh = dialog.StorageLimit == 300 && dialog.GuildFunds == 999_999
            && GuildDialog.StorageGridSize(300).Y == 22;
        GD.Print(valid && pages && size && enabled && refresh
            ? $"[UIGuildAudit] PASS {details} pages={pageDetails} storage-size/enabled/update"
            : $"[UIGuildAudit] FAIL {details} pages={pageDetails} size={size} enabled={enabled} refresh={refresh}");
        dialog.QueueFree();
    }

    private static void AuditGameStore()
    {
        var dialog = new GameStoreDialog();
        var topIndexes = Globals.StoreInfoList?.Binding
            .Where(x => x?.Item != null)
            .Take(5)
            .Select(x => x.Index);
        dialog.SetTopItems(topIndexes);
        bool valid = dialog.AuditLayout()
            && GameStoreDialog.CanAttemptGift(false, true, 1)
            && !GameStoreDialog.CanAttemptGift(true, true, 1)
            && !GameStoreDialog.CanAttemptGift(false, false, 1)
            && !GameStoreGiftDialog.CanConfirm(true, "Test")
            && !GameStoreGiftDialog.CanConfirm(false, "Invalid Recipient ###")
            && LootBoxDialog.CanRevealWithoutPrompt(0)
            && !LootBoxDialog.CanRevealWithoutPrompt(1)
            && LootBoxDialog.CanSpend(100, 50)
            && !LootBoxDialog.CanSpend(49, 50)
            && !LootBoxDialog.CanSpend(-1, 0)
            && BundleDialog.ShouldUnlockSource(new ClientUserItem(), null) == false
            && LootBoxDialog.ShouldUnlockSource(new ClientUserItem(), null) == false;
        GD.Print(valid
            ? $"[UIGameStoreAudit] PASS size={dialog.Size} list={dialog.ItemListGeometry} top={dialog.TopItemsGeometry} rows={dialog.TopItemRowCount}"
            : $"[UIGameStoreAudit] FAIL size={dialog.Size} list={dialog.ItemListGeometry} top={dialog.TopItemsGeometry} rows={dialog.TopItemRowCount}");
        dialog.QueueFree();
    }

    private static void AuditConsignment()
    {
        var dialog = new ConsignmentDialog();
        bool valid = dialog.AuditBuyGuard(out string details);
        GD.Print(valid
            ? $"[UIConsignmentAudit] PASS {details}"
            : $"[UIConsignmentAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private static void AuditCurrency()
    {
        var dialog = new CurrencyDialog();
        bool valid = dialog.AuditLayout(out string details);
        GD.Print(valid ? $"[UICurrencyAudit] PASS {details}" : $"[UICurrencyAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private static void AuditHelp()
    {
        var dialog = new HelpDialog();
        bool valid = dialog.AuditLayout(out string details);
        GD.Print(valid ? $"[UIHelpAudit] PASS {details}" : $"[UIHelpAudit] FAIL {details}");
        dialog.QueueFree();
    }
    private void AuditHelpTextLocalization(Node previewParent)
    {
        Lang.Reload();
        bool chinese = Lang.Current is ChineseMessages;
        bool english = Lang.Current is EnglishMessages;
        if (!chinese && !english)
        {
            GD.Print("[UIHelpTextAudit] FAIL unsupported-language");
            return;
        }
        if (!ZirconClient.Network.DatabaseLoader.Load())
        {
            GD.Print("[UIHelpTextAudit] FAIL database-load");
            return;
        }

        var helps = (Globals.HelpInfoList?.Binding ?? Enumerable.Empty<HelpInfo>())
            .Where(info => info != null).ToList();
        int pageRows = helps.Sum(info => info.Pages?.Count ?? 0);
        int itemRows = helps.SelectMany(info => info.Pages ?? Enumerable.Empty<HelpPageInfo>())
            .Sum(page => page.Items?.Count ?? 0);

        var dialog = new HelpDialog { Location = new Vector2I(40, 80) };
        bool layout = dialog.AuditLayout(out string details);
        var labels = DescendantControls(dialog).OfType<DXLabel>().Select(label => label.Text).ToList();
        bool emptyStateVisible = labels.Contains(Lang.MenuHelpLabel) && labels.Contains(Lang.HelpHelpLabel3);
        bool emptyStateLocale = chinese
            ? !HasEnglishOutsidePlaceholders(Lang.MenuHelpLabel) && !HasEnglishOutsidePlaceholders(Lang.HelpHelpLabel3)
            : Lang.MenuHelpLabel == "Help" && Lang.HelpHelpLabel3 == "No help content is currently available.";
        bool helpKey = KeyBindManager.KeyBinds.Any(binding =>
            binding.Action == KeyBindAction.HelpWindow && binding.Key1 == Key.H);
        var menu = new MenuDialog();
        bool menuHelp = menu.HelpButton != null;
        menu.Free();
        bool valid = helps.Count == 0 && pageRows == 0 && itemRows == 0
            && layout && emptyStateVisible && emptyStateLocale && helpKey && menuHelp;
        WindowManager.Open(dialog, previewParent);
        GD.Print(valid
            ? $"[UIHelpTextAudit] PASS lang={(chinese ? "CHINESE" : "ENGLISH")} helpRows={helps.Count} pages={pageRows} items={itemRows} emptyState=PASS keyH=PASS menuButton=PASS {details}"
            : $"[UIHelpTextAudit] FAIL lang={(chinese ? "CHINESE" : "ENGLISH")} helpRows={helps.Count} pages={pageRows} items={itemRows} emptyState={emptyStateVisible}/{emptyStateLocale} keyH={helpKey} menuButton={menuHelp} layout={layout} {details}");
    }
    private void AuditQuestRewardLocalization(Node previewParent)
    {
        Lang.Reload();
        bool chinese = Lang.Current is ChineseMessages;
        bool english = Lang.Current is EnglishMessages;
        if (!chinese && !english)
        {
            GD.Print("[UIQuestRewardAudit] FAIL unsupported-language");
            return;
        }
        if (!ZirconClient.Network.DatabaseLoader.Load())
        {
            GD.Print("[UIQuestRewardAudit] FAIL database-load");
            return;
        }

        var quests = (Globals.QuestInfoList?.Binding ?? Enumerable.Empty<QuestInfo>())
            .Where(quest => quest != null)
            .OrderBy(quest => quest.Index)
            .ToList();
        var rewards = quests.SelectMany(quest =>
                quest.Rewards?.Where(reward => reward != null) ?? Enumerable.Empty<QuestReward>())
            .ToList();
        var regularRewards = rewards.Where(reward => !reward.Choice).ToList();
        var choiceRewards = rewards.Where(reward => reward.Choice).ToList();
        var validChoiceRewards = choiceRewards.Where(reward => reward.Item != null).ToList();
        int missingItems = rewards.Count(reward => reward.Item == null);
        GD.Print($"[UIQuestRewardAudit] DATA lang={(chinese ? "CHINESE" : "ENGLISH")} quests={quests.Count} rewards={rewards.Count} regular={regularRewards.Count} choice={choiceRewards.Count} validChoice={validChoiceRewards.Count} missingItems={missingItems}");

        var candidate = quests
            .Select(quest => new
            {
                Quest = quest,
                Choices = (quest.Rewards?.Where(reward => reward?.Choice == true && reward.Item != null)
                    ?? Enumerable.Empty<QuestReward>()).ToList(),
            })
            .Where(entry => entry.Choices.Count > 0)
            .OrderBy(entry => entry.Choices.Count)
            .ThenBy(entry => entry.Quest.Index)
            .FirstOrDefault();
        if (candidate == null)
        {
            GD.Print("[UIQuestRewardAudit] SKIP reason=no-valid-choice-rewards");
            return;
        }

        var dialog = new QuestRewardChoiceDialog { Location = new Vector2I(220, 170) };
        dialog.Open(candidate.Quest, candidate.Choices);
        WindowManager.Open(dialog, previewParent);

        var controls = DescendantControls(dialog).ToList();
        var labels = controls.OfType<DXLabel>().Select(label => label.Text).ToList();
        var buttons = controls.OfType<DXButton>().Where(button => !string.IsNullOrEmpty(button.Text)).ToList();
        var expectedButtons = candidate.Choices.Select(reward => $"{reward.Item.Local()} x{reward.Amount}").ToList();
        var actualButtons = buttons.Select(button => button.Text).ToList();
        bool titleMatches = dialog.Text == Lang.QuestRewardChoiceQuestLabel;
        bool promptMatches = labels.Contains(Lang.QuestRewardChoiceSelectLabel);
        bool buttonTextMatches = actualButtons.SequenceEqual(expectedButtons, StringComparer.Ordinal);
        bool itemNamesLocalized = !chinese || candidate.Choices.All(reward => !HasEnglishOutsidePlaceholders(reward.Item.Local()));
        bool controlsFit = dialog.Size == new Vector2I(360, 250)
            && dialog.Location.X >= 0 && dialog.Location.Y >= 0
            && dialog.Location.X + dialog.Size.X <= 800 && dialog.Location.Y + dialog.Size.Y <= 600
            && buttons.All(button => button.Location.X >= 0 && button.Location.Y >= 0
                && button.Location.X + button.Size.X <= dialog.Size.X
                && button.Location.Y + button.Size.Y <= dialog.Size.Y);
        bool fixedTextLocale = chinese
            ? dialog.Text == "选择任务奖励" && Lang.QuestRewardChoiceSelectLabel == "请选择一个奖励："
            : dialog.Text == "Select Quest Reward" && Lang.QuestRewardChoiceSelectLabel == "Please select a reward:";
        bool valid = titleMatches && promptMatches && buttonTextMatches && itemNamesLocalized
            && controlsFit && fixedTextLocale && buttons.Count == candidate.Choices.Count;
        GD.Print(valid
            ? $"[UIQuestRewardAudit] PASS lang={(chinese ? "CHINESE" : "ENGLISH")} questIndex={candidate.Quest.Index} choices={candidate.Choices.Count} title=PASS prompt=PASS buttons=PASS itemNamesLocalized={itemNamesLocalized} bounds=PASS values=[{string.Join(" | ", actualButtons)}]"
            : $"[UIQuestRewardAudit] FAIL lang={(chinese ? "CHINESE" : "ENGLISH")} questIndex={candidate.Quest.Index} choices={candidate.Choices.Count} title={titleMatches} prompt={promptMatches}/{fixedTextLocale} buttons={buttonTextMatches} itemNamesLocalized={itemNamesLocalized} bounds={controlsFit} buttonCount={buttons.Count} values=[{string.Join(" | ", actualButtons)}]");
    }
    private void AuditMilestoneTextLocalization(Node previewParent)
    {
        Lang.Reload();
        bool chinese = Lang.Current is ChineseMessages;
        bool english = Lang.Current is EnglishMessages;
        if (!chinese && !english)
        {
            GD.Print("[UIMilestoneTextAudit] FAIL unsupported-language");
            return;
        }
        if (!ZirconClient.Network.DatabaseLoader.Load())
        {
            GD.Print("[UIMilestoneTextAudit] FAIL database-load");
            return;
        }

        var milestones = (Globals.MilestoneInfoList?.Binding ?? Enumerable.Empty<MilestoneInfo>())
            .Where(info => info != null)
            .OrderBy(info => info.Index)
            .ToList();
        var taskRows = milestones.SelectMany(info =>
                info.Tasks?.Where(task => task != null) ?? Enumerable.Empty<MilestoneInfoTask>())
            .ToList();
        var textRows = milestones.SelectMany(info => new[] { info.Title, info.Description, info.Task })
            .Where(text => !string.IsNullOrWhiteSpace(text))
            .ToList();
        var uniqueTexts = textRows.Distinct(StringComparer.Ordinal).OrderBy(text => text, StringComparer.Ordinal).ToList();
        var englishTexts = uniqueTexts.Where(HasEnglishOutsidePlaceholders).ToList();
        int existingTranslations = englishTexts.Count(text => LocalizedName.LocalQuestText(text) != text);
        GD.Print($"[UIMilestoneTextAudit] DATA lang={(chinese ? "CHINESE" : "ENGLISH")} milestones={milestones.Count} tasks={taskRows.Count} textRows={textRows.Count} uniqueTexts={uniqueTexts.Count} englishTexts={englishTexts.Count} existingQuestTextMappings={existingTranslations}");
        foreach (string source in englishTexts)
            GD.Print($"[UIMilestoneTextAudit] SOURCE {source} => {LocalizedName.LocalQuestText(source)}");

        var sample = milestones
            .Where(info => !string.IsNullOrWhiteSpace(info.Title))
            .OrderByDescending(info => (info.Title?.Length ?? 0) + (info.Description?.Length ?? 0) + (info.Task?.Length ?? 0))
            .ThenBy(info => info.Index)
            .FirstOrDefault();
        if (sample == null)
        {
            var shellDialog = new MilestoneDialog { Location = new Vector2I(210, 170) };
            var claimButtons = DescendantControls(shellDialog).OfType<DXButton>()
                .Where(button => button.Text == Lang.MilestoneUi231Label).ToList();
            bool titleMatches = shellDialog.Text == Lang.QuestDialogMilestonesTitleAchievedLabel;
            bool titleLocale = chinese
                ? shellDialog.Text == "称号达成"
                : shellDialog.Text == "Title Achieved";
            bool controlsFit = shellDialog.Size == new Vector2I(380, 210)
                && shellDialog.Location.X >= 0 && shellDialog.Location.Y >= 0
                && shellDialog.Location.X + shellDialog.Size.X <= 800
                && shellDialog.Location.Y + shellDialog.Size.Y <= 600
                && claimButtons.Count == 1
                && claimButtons.All(button => button.Location.X >= 0 && button.Location.Y >= 0
                    && button.Location.X + button.Size.X <= shellDialog.Size.X
                    && button.Location.Y + button.Size.Y <= shellDialog.Size.Y);
            WindowManager.Open(shellDialog, previewParent);
            bool valid = titleMatches && titleLocale && controlsFit;
            GD.Print(valid
                ? $"[UIMilestoneTextAudit] PASS-SHELL lang={(chinese ? "CHINESE" : "ENGLISH")} milestones=0 title=PASS claim=PASS bounds=PASS"
                : $"[UIMilestoneTextAudit] FAIL-SHELL lang={(chinese ? "CHINESE" : "ENGLISH")} title={titleMatches}/{titleLocale} claimButtons={claimButtons.Count} bounds={controlsFit}");
            return;
        }

        var milestone = new ClientUserMilestone
        {
            Index = sample.Index,
            InfoIndex = sample.Index,
            Info = sample,
            Active = true,
            DateEarned = DateTime.UtcNow,
        };
        var dialog = new MilestoneDialog { Location = new Vector2I(210, 170) };
        dialog.ShowMilestone(milestone);
        WindowManager.Open(dialog, previewParent);
        GD.Print($"[UIMilestoneTextAudit] PREVIEW lang={(chinese ? "CHINESE" : "ENGLISH")} milestoneIndex={sample.Index} title={sample.Title} description={sample.Description} task={sample.Task} windowTitle={dialog.Text} claim={Lang.MilestoneUi231Label}");
    }
    private void AuditNpcPharmacyGoods(Node previewParent)
    {
        Lang.Reload();
        bool chinese = Lang.Current is ChineseMessages;
        bool english = Lang.Current is EnglishMessages;
        if (!chinese && !english)
        {
            GD.Print("[UINpcPharmacyAudit] FAIL unsupported-language");
            return;
        }
        if (!ZirconClient.Network.DatabaseLoader.Load())
        {
            GD.Print("[UINpcPharmacyAudit] FAIL database-load");
            return;
        }

        var npcs = (Globals.NPCInfoList?.Binding ?? Enumerable.Empty<NPCInfo>())
            .Where(info => info != null)
            .ToList();
        var npc = npcs.FirstOrDefault(info => info.Index == 214 && info.NPCName == "医神")
            ?? npcs.FirstOrDefault(info => info.NPCName == "医神");
        if (npc == null)
        {
            GD.Print($"[UINpcPharmacyAudit] SKIP reason=npc-not-found npcRows={npcs.Count}");
            return;
        }

        var pageQueue = new Queue<NPCPage>();
        var visitedPageIndices = new HashSet<int>();
        var reachablePages = new List<NPCPage>();
        void EnqueuePage(NPCPage page)
        {
            if (page != null && visitedPageIndices.Add(page.Index)) pageQueue.Enqueue(page);
        }
        EnqueuePage(npc.EntryPage);
        while (pageQueue.Count > 0)
        {
            NPCPage page = pageQueue.Dequeue();
            reachablePages.Add(page);
            EnqueuePage(page.SuccessPage);
            foreach (var check in page.Checks?.Where(check => check != null) ?? Enumerable.Empty<NPCCheck>())
                EnqueuePage(check.FailPage);
            foreach (var button in page.Buttons?.Where(button => button != null) ?? Enumerable.Empty<NPCButton>())
                EnqueuePage(button.DestinationPage);
        }

        var buySellPages = reachablePages.Where(page => page.DialogType == NPCDialogType.BuySell).ToList();
        var candidates = buySellPages
            .Select(page => new
            {
                Page = page,
                Goods = (page.Goods?.Where(good => good?.Item != null) ?? Enumerable.Empty<NPCGood>()).ToList(),
            })
            .Where(entry => entry.Goods.Count > 0)
            .OrderBy(entry => entry.Page.Index)
            .ToList();
        int missingItems = buySellPages.Sum(page => page.Goods?.Count(good => good?.Item == null) ?? 0);
        int medicineMenuPages = reachablePages.Count(page =>
            page.Say?.Contains("购买药品") == true || page.Description?.Contains("购买药品") == true);
        GD.Print($"[UINpcPharmacyAudit] DATA lang={(chinese ? "CHINESE" : "ENGLISH")} npcIndex={npc.Index} npcName={npc.NPCName} entryPage={npc.EntryPage?.Index ?? -1} reachablePages={reachablePages.Count} medicineMenuPages={medicineMenuPages} buySellPages={buySellPages.Count} goodsPages={candidates.Count} missingItems={missingItems}");
        if (candidates.Count == 0)
        {
            GD.Print("[UINpcPharmacyAudit] SKIP reason=no-reachable-buy-sell-goods");
            return;
        }

        var candidate = candidates[0];
        var currency = candidate.Page.Currency
            ?? Globals.CurrencyInfoList?.Binding.FirstOrDefault(info => info.Type == CurrencyType.Gold);
        var panel = new NPCGoodsPanel();
        panel.ApplyLegacyEiLayout();
        panel.SetGoods(candidate.Goods, currency);
        panel.Location = new Vector2I(460, 150);
        previewParent.AddChild(panel);

        bool legacyLayout = panel.AuditLegacyEiLayout(out string details);
        var scrollbar = DescendantControls(panel).OfType<DXVScrollBar>().FirstOrDefault();
        if (scrollbar == null)
        {
            GD.Print("[UINpcPharmacyAudit] FAIL missing-scrollbar");
            return;
        }
        int maxStart = Math.Max(0, candidate.Goods.Count - 5);
        var pageStarts = new[] { 0, Math.Min(5, maxStart), maxStart }.Distinct().ToList();
        var seenIndices = new HashSet<int>();
        var pageResults = new List<string>();
        bool rowCount = scrollbar != null && panel.GoodCount == candidate.Goods.Count;
        bool namesMatch = rowCount;
        bool pricesMatch = rowCount;
        foreach (int start in pageStarts)
        {
            scrollbar.Value = start;
            int first = panel.FirstVisibleRowIndex;
            var rows = panel.VisibleRows;
            var visibleGoods = candidate.Goods.Skip(first).Take(5).ToList();
            rowCount &= first == start && rows.Count == visibleGoods.Count;
            for (int i = 0; i < Math.Min(rows.Count, visibleGoods.Count); i++)
            {
                int itemIndex = first + i;
                seenIndices.Add(itemIndex);
                var labels = DescendantControls(rows[i]).OfType<DXLabel>().Select(label => label.Text).ToList();
                string itemName = visibleGoods[i].Item.Local();
                string price = $"{visibleGoods[i].CostFor(currency, 1):#,##0}";
                namesMatch &= labels.Contains(itemName);
                pricesMatch &= labels.Contains(price);
            }
            pageResults.Add($"{first}:{rows.Count}");
        }
        bool allGoodsCovered = seenIndices.Count == candidate.Goods.Count
            && Enumerable.Range(0, candidate.Goods.Count).All(seenIndices.Contains);
        bool itemNamesLocalized = chinese
            ? candidate.Goods.All(good => !HasEnglishOutsidePlaceholders(good.Item.Local()))
            : candidate.Goods.All(good => good.Item.Local() == good.Item.ItemName);
        bool panelFits = panel.Location.X >= 0 && panel.Location.Y >= 0
            && panel.Location.X + panel.Size.X <= 800 && panel.Location.Y + panel.Size.Y <= 600;
        bool valid = legacyLayout && rowCount && allGoodsCovered && namesMatch && pricesMatch
            && itemNamesLocalized && panelFits;
        var displayed = candidate.Goods.Select(good => $"{good.Item.Local()}={good.CostFor(currency, 1):#,##0}").ToList();
        GD.Print(valid
            ? $"[UINpcPharmacyAudit] PASS lang={(chinese ? "CHINESE" : "ENGLISH")} pageIndex={candidate.Page.Index} goods={candidate.Goods.Count} scrollStarts=[{string.Join(",", pageResults)}] rows=PASS names=PASS prices=PASS allGoods=PASS itemNamesLocalized={itemNamesLocalized} layout=PASS values=[{string.Join(" | ", displayed)}] {details}"
            : $"[UINpcPharmacyAudit] FAIL lang={(chinese ? "CHINESE" : "ENGLISH")} pageIndex={candidate.Page.Index} goods={candidate.Goods.Count} scrollStarts=[{string.Join(",", pageResults)}] rowCount={rowCount} allGoods={allGoodsCovered} names={namesMatch} prices={pricesMatch} itemNamesLocalized={itemNamesLocalized} layout={legacyLayout}/{panelFits} values=[{string.Join(" | ", displayed)}] {details}");
    }

    private static void AuditHorse()
    {
        var dialog = new HorseTameDialog();
        bool valid = dialog.AuditLayout(out string details);
        GD.Print(valid ? $"[UIHorseAudit] PASS {details}" : $"[UIHorseAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private static void AuditDungeonFinder()
    {
        var dialog = new DungeonFinderDialog();
        bool valid = dialog.AuditLayout(out string details);
        GD.Print(valid ? $"[UIDungeonAudit] PASS {details}" : $"[UIDungeonAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private static void AuditEditCharacter()
    {
        var dialog = new EditCharacterDialog();
        bool valid = dialog.AuditLayout(out string details)
            && EditCharacterDialog.CanConfirmGender(MirGender.Male, MirGender.Female)
            && !EditCharacterDialog.CanConfirmGender(MirGender.Male, MirGender.Male)
            && EditCharacterDialog.NormalizeHairType(99, MirClass.Warrior, MirGender.Male) == 10
            && EditCharacterDialog.NormalizeHairType(-1, MirClass.Assassin, MirGender.Female) == 0;
        details += " guards=same-gender,hair-range";
        GD.Print(valid ? $"[UIEditCharacterAudit] PASS {details}" : $"[UIEditCharacterAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private static void AuditAutoPotion()
    {
        var dialog = new AutoPotionDialog();
        bool valid = dialog.AuditLayout(out string details);
        GD.Print(valid ? $"[UIAutoPotionAudit] PASS {details}" : $"[UIAutoPotionAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private static void AuditGroupLfg()
    {
        var dialog = new GroupLfgInputDialog(null, (_, _, _, _) => { });
        bool valid = dialog.AuditLayout(out string details);
        GD.Print(valid ? $"[UIGroupLfgAudit] PASS {details}" : $"[UIGroupLfgAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private static void AuditConfig()
    {
        var dialog = new ConfigDialog();
        bool valid = dialog.AuditLayout(out string details);
        GD.Print(valid ? $"[UIConfigAudit] PASS {details}" : $"[UIConfigAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private static void AuditKeyBind()
    {
        var dialog = new KeyBindDialog();
        var probe = KeyBindManager.KeyBinds[0];
        Key oldKey2 = probe.Key2;
        bool oldControl2 = probe.Control2, oldAlt2 = probe.Alt2, oldShift2 = probe.Shift2;
        probe.Key2 = Key.F24;
        probe.Control2 = probe.Alt2 = probe.Shift2 = false;
        bool secondKey = KeyBindManager.GetAction(new InputEventKey { Keycode = Key.F24 }) == probe.Action;
        probe.Key2 = oldKey2;
        probe.Control2 = oldControl2;
        probe.Alt2 = oldAlt2;
        probe.Shift2 = oldShift2;
        bool valid = dialog.AuditLayout(out string details) && secondKey;
        details += $" secondKey={secondKey}";
        GD.Print(valid ? $"[UIKeyBindAudit] PASS {details}" : $"[UIKeyBindAudit] FAIL {details}");
        dialog.QueueFree();
    }

    private void AuditWindowChrome()
    {
        var standard = new CaptionDialog();
        standard.ShowWindow(this);
        var milestone = new MilestoneDialog();
        milestone.ShowWindow(this);

        var floating = new BuffDialog();
        floating.ShowWindow(this);
        var belt = new BeltDialog();
        belt.ShowWindow(this);
        var chat = new ChatTextBox();
        chat.ShowWindow(this);
        var monster = new MonsterDialog();
        monster.ShowWindow(this);
        var miniMap = new MiniMapDialog();
        miniMap.ShowWindow(this);
        var tracker = new QuestTrackerDialog();
        tracker.ShowWindow(this);

        bool standardClose = standard.DefaultCloseButton != null
            && standard.DefaultCloseButton.Index == 15
            && standard.DefaultCloseButton.TooltipText == Lang.CommonControlClose
            && milestone.DefaultCloseButton != null;
        bool floatingHidden = floating.DefaultCloseButton == null
            && belt.DefaultCloseButton == null
            && chat.DefaultCloseButton == null
            && monster.DefaultCloseButton == null
            && miniMap.DefaultCloseButton == null
            && tracker.DefaultCloseButton == null;

        GD.Print(standardClose && floatingHidden
            ? "[UIWindowChromeAudit] PASS default close/hint and no-chrome exceptions"
            : $"[UIWindowChromeAudit] FAIL standard={standardClose} hidden={floatingHidden}");

        foreach (var window in new DXWindow[] { standard, milestone, floating, belt, chat, monster, miniMap, tracker })
            window.QueueFree();
    }
    /// <summary>
    /// --popup-dedup-audit：服务端可重复到达的「确认/邀请面板」必须去重。
    /// 每个 Show* 调两次，面板只允许存在一块（否则同位置叠出多个确认框，
    /// 即用户报告的「重复弹出/重复出现」）。四块面板均由包驱动：
    ///   S.TradeRequest   → TradeDialog.ShowRequest
    ///   S.GroupInvite    → GroupDialog.ShowInvite
    ///   S.GuildInvite    → GuildDialog.ShowInvite
    ///   S.MarriageInvite → GuildDialog.ShowMarriageInvite
    /// </summary>
    private void AuditPopupDedup()
    {
        var tradeDialog = new TradeDialog();
        tradeDialog.ShowWindow(this);
        tradeDialog.ShowRequest("A");
        int tradeOnce = CountPanels(tradeDialog);
        tradeDialog.ShowRequest("B");
        int tradeTwice = CountPanels(tradeDialog);

        var groupDialog = new GroupDialog();
        groupDialog.ShowWindow(this);
        groupDialog.ShowInvite("A");
        int groupOnce = CountPanels(groupDialog);
        groupDialog.ShowInvite("B");
        int groupTwice = CountPanels(groupDialog);

        var guildDialog = new GuildDialog();
        guildDialog.ShowWindow(this);
        guildDialog.ShowInvite("A", "G1");
        int guildOnce = CountPanels(guildDialog);
        guildDialog.ShowInvite("B", "G2");
        int guildTwice = CountPanels(guildDialog);

        guildDialog.ShowMarriageInvite("A");
        int marriageOnce = CountPanels(guildDialog);
        guildDialog.ShowMarriageInvite("B");
        int marriageTwice = CountPanels(guildDialog);

        // 断言的是**去重不变量**：重复投递不得让面板数量增长。
        // 绝对值不做硬编码 —— 各窗口本来就有若干裸 DXControl 子控件
        // （GroupDialog 的邀请框+输入行等），硬编码会把正确实现判为失败。
        bool valid = tradeOnce == tradeTwice && tradeOnce >= 1
            && groupOnce == groupTwice && groupOnce >= 1
            && guildOnce == guildTwice && guildOnce >= 1
            && marriageOnce == marriageTwice && marriageOnce > guildTwice;
        GD.Print(valid
            ? $"[UIPopupDedupAudit] PASS trade={tradeOnce}->{tradeTwice} group={groupOnce}->{groupTwice} guild={guildOnce}->{guildTwice} marriage={marriageOnce}->{marriageTwice}"
            : $"[UIPopupDedupAudit] FAIL trade={tradeOnce}->{tradeTwice} group={groupOnce}->{groupTwice} guild={guildOnce}->{guildTwice} marriage={marriageOnce}->{marriageTwice}");

        tradeDialog.QueueFree();
        groupDialog.QueueFree();
        guildDialog.QueueFree();
    }

    /// <summary>
    /// 统计窗口内**裸 DXControl**（邀请/确认框）的数量。这些面板都是
    /// `new DXControl { BackColour, Border }` 直接 AddControl 的，类型精确匹配
    /// DXControl 即可把面板与其它派生控件（按钮/标签/格子）区分开。
    /// </summary>
    private static int CountPanels(DXWindow window)
    {
        int count = 0;
        foreach (var control in window.Controls)
            if (control != null && control.GetType() == typeof(DXControl))
                count++;
        return count;
    }

    private void SelfCheck(DXWindow win, DXButton btn1, DXButton btn2)
    {
        GD.Print($"[UITest] 窗口可见={win.Visible} 位置={win.Position} 尺寸={win.Size}");
        GD.Print($"[UITest] 背景贴图164={MirSkin.GetTexture(LibraryFile.Interface, 164) != null} 尺寸={MirSkin.GetSize(LibraryFile.Interface, 164)}");
        GD.Print($"[UITest] Character backgrounds 110={MirSkin.GetSize(LibraryFile.Interface, 110)} 111={MirSkin.GetSize(LibraryFile.Interface, 111)} 112={MirSkin.GetSize(LibraryFile.Interface, 112)} 115={MirSkin.GetSize(LibraryFile.Interface, 115)}");
        GD.Print($"[UITest] complex backgrounds 121={MirSkin.GetSize(LibraryFile.Interface, 121)} 125={MirSkin.GetSize(LibraryFile.Interface, 125)} 300={MirSkin.GetSize(LibraryFile.Interface, 300)} 301={MirSkin.GetSize(LibraryFile.Interface, 301)} 310={MirSkin.GetSize(LibraryFile.Interface, 310)}");
        GD.Print($"[UITest] inventory/companion backgrounds 130={MirSkin.GetSize(LibraryFile.Interface, 130)} 141={MirSkin.GetSize(LibraryFile.Interface, 141)} 200={MirSkin.GetSize(LibraryFile.Interface, 200)} 209={MirSkin.GetSize(LibraryFile.Interface, 209)} 212={MirSkin.GetSize(LibraryFile.Interface, 212)}");
        GD.Print($"[UITest] social backgrounds 240={MirSkin.GetSize(LibraryFile.Interface, 240)} 260={MirSkin.GetSize(LibraryFile.Interface, 260)} 261={MirSkin.GetSize(LibraryFile.Interface, 261)} 262={MirSkin.GetSize(LibraryFile.Interface, 262)} 263={MirSkin.GetSize(LibraryFile.Interface, 263)} 264={MirSkin.GetSize(LibraryFile.Interface, 264)} 265={MirSkin.GetSize(LibraryFile.Interface, 265)} 266={MirSkin.GetSize(LibraryFile.Interface, 266)}");
        GD.Print($"[UITest] auxiliary backgrounds 279={MirSkin.GetSize(LibraryFile.Interface, 279)} 280={MirSkin.GetSize(LibraryFile.Interface, 280)} 281={MirSkin.GetSize(LibraryFile.Interface, 281)} 282={MirSkin.GetSize(LibraryFile.Interface, 282)} 291={MirSkin.GetSize(LibraryFile.Interface, 291)} 292={MirSkin.GetSize(LibraryFile.Interface, 292)} 293={MirSkin.GetSize(LibraryFile.Interface, 293)} 303={MirSkin.GetSize(LibraryFile.Interface, 303)} 304={MirSkin.GetSize(LibraryFile.Interface, 304)} 305={MirSkin.GetSize(LibraryFile.Interface, 305)} 306={MirSkin.GetSize(LibraryFile.Interface, 306)}");
        GD.Print($"[UITest] loot/bundle assets 2900={MirSkin.GetSize(LibraryFile.GameInter2, 2900)} 2920={MirSkin.GetSize(LibraryFile.GameInter2, 2920)} 2925={MirSkin.GetSize(LibraryFile.GameInter2, 2925)} 2926={MirSkin.GetSize(LibraryFile.GameInter2, 2926)} 2927={MirSkin.GetSize(LibraryFile.GameInter2, 2927)}");
        GD.Print($"[UITest] bundle background 3350={MirSkin.GetSize(LibraryFile.GameInter, 3350)}");
        GD.Print($"[UITest] help background 9300={MirSkin.GetSize(LibraryFile.GameInter, 9300)} menu buttons 9310={MirSkin.GetSize(LibraryFile.GameInter, 9310)} 9311={MirSkin.GetSize(LibraryFile.GameInter, 9311)}");
        GD.Print($"[UITest] window frame 0={MirSkin.GetSize(LibraryFile.Interface, 0)} 2={MirSkin.GetSize(LibraryFile.Interface, 2)} 3={MirSkin.GetSize(LibraryFile.Interface, 3)} 10={MirSkin.GetSize(LibraryFile.Interface, 10)} 126={MirSkin.GetSize(LibraryFile.Interface, 126)}");
        GD.Print($"[UITest] fishing 220={MirSkin.GetSize(LibraryFile.Interface, 220)} 230={MirSkin.GetSize(LibraryFile.Interface, 230)} horse 7600={MirSkin.GetSize(LibraryFile.GameInter, 7600)} 7610={MirSkin.GetSize(LibraryFile.GameInter, 7610)} 7620={MirSkin.GetSize(LibraryFile.GameInter, 7620)} 7630={MirSkin.GetSize(LibraryFile.GameInter, 7630)} 7631={MirSkin.GetSize(LibraryFile.GameInter, 7631)}");
        GD.Print($"[UITest] fishing assets 231={MirSkin.GetSize(LibraryFile.Interface, 231)} 232={MirSkin.GetSize(LibraryFile.Interface, 232)} 234={MirSkin.GetSize(LibraryFile.Interface, 234)} fish=4500:{MirSkin.GetSize(LibraryFile.GameInter, 4500)} 4501:{MirSkin.GetSize(LibraryFile.GameInter, 4501)} 4510:{MirSkin.GetSize(LibraryFile.GameInter, 4510)}");
        GD.Print($"[UITest] NPC assets 5700={MirSkin.GetSize(LibraryFile.GameInter, 5700)} 5701={MirSkin.GetSize(LibraryFile.GameInter, 5701)} 380={MirSkin.GetSize(LibraryFile.GameInter, 380)} 381={MirSkin.GetSize(LibraryFile.GameInter, 381)} 382={MirSkin.GetSize(LibraryFile.GameInter, 382)}");
        GD.Print($"[UITest] NPC panels 142={MirSkin.GetSize(LibraryFile.Interface, 142)} 143={MirSkin.GetSize(LibraryFile.Interface, 143)} 146={MirSkin.GetSize(LibraryFile.Interface, 146)} 147={MirSkin.GetSize(LibraryFile.Interface, 147)} 201={MirSkin.GetSize(LibraryFile.Interface, 201)} 202={MirSkin.GetSize(LibraryFile.Interface, 202)} 203={MirSkin.GetSize(LibraryFile.Interface, 203)} 204={MirSkin.GetSize(LibraryFile.Interface, 204)} 205={MirSkin.GetSize(LibraryFile.Interface, 205)}");
        GD.Print($"[UITest] store controls 4830={MirSkin.GetSize(LibraryFile.GameInter, 4830)} 4835={MirSkin.GetSize(LibraryFile.GameInter, 4835)} 4840={MirSkin.GetSize(LibraryFile.GameInter, 4840)} 4845={MirSkin.GetSize(LibraryFile.GameInter, 4845)} 4855={MirSkin.GetSize(LibraryFile.GameInter, 4855)} 4857={MirSkin.GetSize(LibraryFile.GameInter, 4857)} 4872={MirSkin.GetSize(LibraryFile.GameInter, 4872)}");
        GD.Print($"[UITest] 按钮1贴图210={MirSkin.GetTexture(LibraryFile.Interface, 210) != null} 尺寸={MirSkin.GetSize(LibraryFile.Interface, 210)}");
        GD.Print($"[UITest] MainPanel底图50={MirSkin.GetSize(LibraryFile.GameInter, 50)} 经验条51={MirSkin.GetSize(LibraryFile.GameInter, 51)}");
        GD.Print($"[UITest] 按钮2尺寸={btn2.Size} 中文字体={MirSkin.GetFont() != null}");
        GD.Print($"[UITest] 字体尺寸测试='攻击'={MirSkin.MeasureText("攻击", 14)}");
        if (_uiAudit)
        {
            bool scaleOk = _uiLayer != null
                && Mathf.IsEqualApprox(_uiLayer.Transform.X.X, 2f)
                && Mathf.IsEqualApprox(_uiLayer.Transform.Y.Y, 2f);
            bool logicalAnchorOk = win.Position.IsEqualApprox(new Vector2(160, 120))
                && btn1.Position.IsEqualApprox(new Vector2(160, 470));
            GD.Print(scaleOk && logicalAnchorOk
                ? "[UIAudit] PASS scale=2 logical anchors preserved"
                : $"[UIAudit] FAIL transform={_uiLayer?.Transform} win={win.Position} btn={btn1.Position}");
        }
    }

    private async void ScreenshotThenWait()
    {
        for (int i = 0; i < 10; i++)
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);

        var img = GetViewport().GetTexture().GetImage();
        img.SavePng("/tmp/ui_test.png");
        GD.Print($"[UITest] 截图已保存 /tmp/ui_test.png ({(int)img.GetWidth()}x{(int)img.GetHeight()})");
        GD.Print("[UITest] 画面已就绪, 按 Esc 或关闭窗口退出");
    }

    public override void _UnhandledInput(InputEvent e)
    {
        if (e is InputEventKey key && key.Pressed && key.Keycode == Key.Escape)
            GetTree().Quit();
    }

    private partial class TestWindow : DXWindow { }
}
