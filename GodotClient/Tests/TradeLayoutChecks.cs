using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Godot;
using Library;
using Library.Network;
using Library.SystemModels;
using ZirconClient.Controls;
using ZirconClient.Network;
using ZirconClient.Scripts;
using C = Library.Network.ClientPackets;
using S = Library.Network.ServerPackets;

// godot-mono --headless --path GodotClient --script res://Tests/TradeLayoutChecks.cs
public partial class TradeLayoutChecks : SceneTree
{
    public override async void _Initialize()
    {
        await ToSignal(this, SignalName.ProcessFrame);
        var trade = new TradeDialog();
        var game = new GameScene();
        var net = new NetworkManager();
        var player = new PlayerRenderer();
        var layer = new CanvasLayer();
        var source = new DXItemCell { GridType = GridType.Inventory, Slot = 0, ItemGrid = new[] { new ClientUserItem(new ItemInfo(), 1) } };
        try
        {
            var connection = (ServerConnection)RuntimeHelpers.GetUninitializedObject(typeof(ServerConnection));
            connection.Connected = true;
            connection.SendList = new ConcurrentQueue<Packet>();
            SetField(net, "<Connection>k__BackingField", connection);
            SetField(game, "_net", net);
            SetField(game, "_player", player);
            SetField(game, "_uiLayer", layer);
            SetField(game, "_tradeDialog", trade);
            game.InventoryCells = new[] { source };
            game.Currencies.Add(new ClientUserCurrency { Info = new CurrencyInfo { Type = CurrencyType.Gold }, Amount = 1000 });
            GameScene.Game = game;
            Root.AddChild(layer);
            layer.AddChild(trade);
            var grids = trade.Controls.OfType<DXItemGrid>().ToArray();
            Check(grids.Length == 2 && grids.All(g => g.Cells.Length == 15), "both skins expose all fifteen server slots per side");
            trade.ApplyLegacyEiLayout();
            trade.OpenTrade("Trade partner");
            var confirm = trade.JournalConfirm;
            Check(new Rect2(Vector2.Zero, trade.Size).Encloses(confirm.GetRect())
                && confirm.GetRect().HasPoint(new Vector2(437, 33))
                && confirm.Visible && confirm.Modulate.A == 1, "F1050 confirmation covers the baked checkmark");
            var frame = MirSkin.GetTexture(LibraryFile.GameInter, 1050);
            if (frame != null)
            {
                using var pixels = frame.GetImage();
                Check(pixels.GetSize() == new Vector2I(512, 512) && pixels.GetUsedRect() == new Rect2I(14, 91, 483, 330),
                    "runtime F1050 texture matches the research artifact's canvas and alpha bounds");
            }
            var potion = new ItemInfo();
            SetField(potion, "_Image", 20);
            for (int i = 1; i <= 16; i++) trade.SetOtherItem(new ClientUserItem(potion, i));
            var shot = OS.GetEnvironment("ZIRCON_TRADE_LAYOUT_SHOT");
            if (!string.IsNullOrEmpty(shot))
            {
                var sample = grids[0].Cells[14];
                sample.SetHovered(true);
                await ToSignal(this, SignalName.ProcessFrame);
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using var screen = Root.GetTexture().GetImage();
                using var panel = screen.GetRegion(new Rect2I((Vector2I)trade.GlobalPosition, (Vector2I)trade.Size));
                Check(panel.SavePng(shot) == Error.Ok, "captured the classic trade dialog with slot 14 highlighted");
                sample.SetHovered(false);
            }

            // Measured from GameInter.wil F1050: source interiors start at x=36/268, y=139.
            // Each is 34x34 and the dark baked seams occupy the other 2px of the 36px pitch.
            Check(trade.Size == new Vector2(484, 330), "F1050 keeps its alpha-normalized window size");
            for (int pane = 0; pane < grids.Length; pane++)
            {
                var grid = grids[pane];
                for (int slot = 0; slot < 15; slot++)
                {
                    var cell = grid.Cells[slot];
                    var expected = new Rect2((pane == 0 ? 22 : 254) + 36 * (slot % 5), 48 + 36 * (slot / 5), 34, 34);
                    var actual = new Rect2(grid.Position + cell.Position, cell.Size);
                    if (actual != expected || cell.Slot != slot || !cell.Visible)
                        throw new InvalidOperationException($"F1050 {grid.GridType} slot {slot}: expected visible slot at {expected}, got slot {cell.Slot} at {actual}");
                }
            }
            Check(true, "all 30 live slot rects and indices match the baked F1050 cell interiors");
            Check(trade.JournalGoldControl.GetRect().HasPoint(new Vector2(104, 296))
                && !trade.JournalGoldControl.GetRect().Intersects(grids[0].GetRect()),
                "own gold input covers the visible gold field, not a grid row");
            Check(grids[1].Cells[14].Item?.Count == 15 && trade.JournalOtherItems.Count == 15,
                "all fifteen allowed peer offers are visible and a sixteenth is ignored");
            Check(trade.TryRouteItem(source) && connection.SendList.OfType<C.TradeAddItem>().Single().Cell.Slot == 0
                && !confirm.CanBePressed, "adding an item sends its source link and blocks confirm until acknowledged");
            var offered = grids[0].Cells[0];
            Click(offered);
            Check(offered.Item != null && source.Locked, "pending item cannot be withdrawn locally");
            var link = new CellLinkInfo { GridType = GridType.Inventory, Slot = 0, Count = 1 };
            trade.ApplyTradeAddItem(new S.TradeAddItem { Cell = link, Success = false });
            Check(offered.Item == null && !source.Locked && confirm.CanBePressed, "rejected item clears its slot and releases the source");
            DXItemCell.SelectedCell = source;
            ClickAt(new Vector2(183, 173)); // Fourth row, last column: painted but inactive.
            Check(connection.SendList.OfType<C.TradeAddItem>().Count() == 1 && DXItemCell.SelectedCell == source,
                "a click on a painted inactive cell does not route the selected inventory item");
            ClickAt(new Vector2(183, 137)); // Third row, last column: live slot 14.
            offered = grids[0].Cells[14];
            Check(offered.Item != null && connection.SendList.OfType<C.TradeAddItem>().Last().Cell.Slot == 0,
                "a click on the last baked active cell routes the same inventory source slot");
            trade.ApplyTradeAddItem(new S.TradeAddItem { Cell = link, Success = true });
            trade.ApplyLegacyEiLayout();
            Click(offered);
            Check(grids[0].Cells[14] == offered && offered.Item != null && offered.ReadOnly,
                "reapplying the layout preserves the accepted slot and it cannot be withdrawn locally");

            trade.SetPlayerGold(100);
            trade.SetOtherGold(200);
            ClickAt(new Vector2(104, 296));
            var prompt = WindowManager.OpenWindows.OfType<ItemAmountDialog>().Single();
            Check(prompt.Amount == 101 && trade.JournalOtherGold == "200", "gold editor starts above our acknowledged total, not the peer's offer");
            SubmitAmount(prompt);
            Check(connection.SendList.OfType<C.TradeAddGold>().Single().Gold == 101 && !confirm.CanBePressed,
                "gold sends the new total and waits for the server acknowledgement");
            trade.SetPlayerGold(101);
            ClickAt(new Vector2(104, 296));
            var lower = WindowManager.OpenWindows.OfType<ItemAmountDialog>().Single();
            lower.ApplyText("100");
            SubmitAmount(lower);
            Check(connection.SendList.OfType<C.TradeAddGold>().Count() == 1, "a decrease does not send a gold packet");
            confirm.Sound = SoundIndex.None;
            ClickAt(new Vector2(437, 33));
            ClickAt(new Vector2(437, 33));
            Check(connection.SendList.OfType<C.TradeConfirm>().Count() == 1 && !trade.JournalConfirmEnabled,
                "confirmation sends once and disables further edits");
            trade.Unlock();
            Check(trade.JournalConfirmEnabled && confirm.CanBePressed, "TradeUnlock re-enables the same confirm control used by Journal");

            trade.ClearTrade();
            Check(!trade.Visible && !trade.JournalTrading && !source.Locked && trade.JournalOtherItems.All(i => i == null)
                && !connection.SendList.OfType<C.TradeClose>().Any(), "server close clears both offers and unlocks the source without echoing a packet");
            trade.ShowRequest("Trade partner");
            trade.ShowRequest("Trade partner");
            Check(trade.JournalRequestVisible && !trade.JournalTrading && trade.Controls.Count(c => c.Controls.OfType<DXButton>().Count() == 2) == 1,
                "incoming requests open one invitation panel, not an active trade");
            var request = trade.Controls.Single(c => c.Controls.OfType<DXButton>().Count() == 2);
            Click(request.Controls.OfType<DXButton>().First());
            Check(!trade.Visible && connection.SendList.OfType<C.TradeRequestResponse>().Single().Accept,
                "accept sends an invitation response and waits for TradeOpen");
            trade.OpenTrade("Trade partner");
            Check(!trade.JournalRequestVisible && trade.JournalTrading, "TradeOpen replaces the invitation");
            var close = trade.Controls.OfType<DXButton>().Single(b => b != confirm);
            Check(close.GetRect().HasPoint(new Vector2(458, 305)), "baked X has an in-panel hit target");
            close.Sound = SoundIndex.None;
            ClickAt(new Vector2(458, 305));
            Check(!trade.Visible && connection.SendList.OfType<C.TradeClose>().Count() == 1, "baked X sends TradeClose");
            trade.OpenTrade("Trade partner");
            Check(WindowManager.CloseTop() && connection.SendList.OfType<C.TradeClose>().Count() == 2, "Escape's CloseTop path also sends TradeClose");
            Quit(0);
        }
        catch (Exception ex) { GD.PrintErr(ex); Quit(1); }
        finally
        {
            DXItemCell.SelectedCell = null;
            GameScene.Game = null;
            foreach (var window in WindowManager.OpenWindows.OfType<ItemAmountDialog>().ToArray())
            {
                WindowManager.Close(window);
                window.Free();
            }
            WindowManager.OpenWindows.Remove(trade);
            trade.Free();
            layer.Free();
            source.Free();
            player.Free();
            net.Free();
            game.Free();
        }
    }

    private static void SubmitAmount(ItemAmountDialog prompt)
    {
        if (!prompt.HandleHandheldKey(Key.Enter))
            Click(prompt.Controls.OfType<DXButton>().Single(b => b.Text == Lang.LegacyLoginsOkLabel));
        prompt.Free();
    }

    private void ClickAt(Vector2 position)
    {
        using var move = new InputEventMouseMotion { Position = position, GlobalPosition = position };
        using var down = new InputEventMouseButton { Position = position, GlobalPosition = position, ButtonIndex = MouseButton.Left, Pressed = true };
        using var up = new InputEventMouseButton { Position = position, GlobalPosition = position, ButtonIndex = MouseButton.Left };
        Root.PushInput(move, true);
        Root.PushInput(down, true);
        Root.PushInput(up, true);
    }

    private static void Click(DXControl control)
    {
        control.Sound = SoundIndex.None;
        using var down = new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = true };
        using var up = new InputEventMouseButton { ButtonIndex = MouseButton.Left };
        control._GuiInput(down);
        control._GuiInput(up);
    }

    private static void SetField(object target, string field, object value) =>
        target.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);

    private static void Check(bool condition, string description)
    {
        if (!condition) throw new InvalidOperationException(description);
        GD.Print("PASS: " + description);
    }
}
