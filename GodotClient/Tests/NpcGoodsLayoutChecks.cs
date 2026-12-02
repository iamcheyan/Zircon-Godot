using System;
using System.Linq;
using System.Reflection;
using Godot;
using Library;
using Library.SystemModels;
using ZirconClient.Controls;
using ZirconClient.Network;
using ZirconClient.Scripts;

public partial class NpcGoodsLayoutChecks : SceneTree
{
    private int _failures;

    public override async void _Initialize()
    {
        await ToSignal(this, SignalName.ProcessFrame);
        try
        {
            CheckLayout();
            CheckPurchasePrompt();
        }
        catch (Exception ex)
        {
            Check(false, ex.ToString());
        }
        GD.Print($"NPC goods checks: {_failures} failure(s)");
        Quit(_failures == 0 ? 0 : 1);
    }

    private void CheckLayout()
    {
        var goods = Enumerable.Range(0, 9).Select(_ => MakeGood()).ToArray();
        var panel = new NPCGoodsPanel();
        Root.AddChild(panel);
        panel.SetGoods(goods, null);
        var title = panel.Controls.OfType<DXLabel>().Single();
        Check(title.Visible && title.Align == HorizontalAlignment.Center && title.Size.X == panel.Size.X
            && title.GetRect().End.Y <= DXWindow.TitleHeight, "modern title is centered inside its header");
        var scroll = panel.Controls.OfType<DXVScrollBar>().Single();
        using var wheel = new InputEventMouseButton { ButtonIndex = MouseButton.WheelDown, Pressed = true };
        panel.VisibleRows[0]._GuiInput(wheel);
        Check(panel.FirstVisibleRowIndex == 1, "wheel over a row scrolls the goods list");
        scroll.Value = int.MaxValue;
        Check(panel.FirstVisibleRowIndex == 2 && panel.VisibleRows.Count == 7, "modern bottom shows the last good");

        panel.ApplyLegacyEiLayout();
        panel.SetGoods(goods, MakeGold());
        Check(!panel.Controls.OfType<DXCheckButton>().Single().Visible, "setting gold goods does not reintroduce the modern guild toggle");
        var confirm = panel.Controls.OfType<DXButton>().SingleOrDefault(b => b.GetRect() == new Rect2(127, 267, 48, 20));
        Check(confirm is { PressedIndex: 1013 } && confirm.Text.Length == 0 && confirm.Opacity == 1,
            "legacy confirm leaves baked art visible and can draw its pressed frame");
        var close = panel.Controls.OfType<DXButton>().SingleOrDefault(b => b.GetRect() == new Rect2(266, 270, 28, 26));
        Check(close is { Visible: true, IsEnabled: true, MouseFilter: Control.MouseFilterEnum.Stop,
            LibraryFile: LibraryFile.GameInter, PressedIndex: 1011 }, "F1000 close art has a live, correctly placed hotzone");
        Check(!title.Visible, "modern title is not overlaid on legacy F1000");
        Check(panel.VisibleRows.Count == 5 && panel.VisibleRows[0].GlobalPosition.Y == panel.GlobalPosition.Y + 22,
            "legacy goods align with the five baked slots");
        Check(panel.VisibleRows[0].Controls.OfType<DXImageControl>().Any(icon =>
            icon.LibraryFile == LibraryFile.Inventory && icon.Index == 121), "missing currency DropItem uses the coin icon");
        scroll.Value = int.MaxValue;
        Check(panel.FirstVisibleRowIndex == 4 && panel.VisibleRows.Count == 5, "legacy bottom shows the last good");
        close?.TriggerClick();
        Check(!panel.IsVisibleInTree(), "clicking the F1000 close hotzone dismisses the goods panel");
        panel.QueueFree();
    }

    private void CheckPurchasePrompt()
    {
        var host = new Control();
        var layer = new CanvasLayer();
        var panel = new NPCGoodsPanel();
        var game = new GameScene();
        Root.AddChild(host);
        Root.AddChild(layer);
        host.AddChild(panel);
        GameScene.Game = game;
        typeof(GameScene).GetField("_uiLayer", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(game, layer);
        var gold = MakeGold();
        var good = MakeGood();
        var otherGood = MakeGood();
        game.Currencies.Add(new ClientUserCurrency { Info = gold, Amount = 100 });
        try
        {
            ItemAmountDialog OpenPrompt()
            {
                panel.SetGoods(new[] { good, otherGood }, gold);
                var row = panel.VisibleRows[0];
                row.Sound = SoundIndex.None;
                row.TriggerClick();
                // Real DX double-click path; selection must not replace the row between clicks.
                Check(ReferenceEquals(row, panel.VisibleRows[0]), "row remains mounted after the first click");
                using var doubleClick = new InputEventMouseButton
                    { ButtonIndex = MouseButton.Left, Pressed = true, DoubleClick = true };
                panel.VisibleRows[0]._GuiInput(doubleClick);
                return layer.GetChildren().OfType<ItemAmountDialog>().SingleOrDefault();
            }

            var amount = OpenPrompt();
            Check(amount != null, "stackable goods open a quantity prompt");
            panel.SetGoods(new[] { good, otherGood }, gold);
            Check(amount != null && !WindowManager.OpenWindows.Contains(amount), "replacing even the same goods cancels the old prompt");
            ClearRemainingPrompt(amount);

            amount = OpenPrompt();
            panel.VisibleRows[1].Sound = SoundIndex.None;
            panel.VisibleRows[1].TriggerClick();
            Check(amount != null && !WindowManager.OpenWindows.Contains(amount), "selecting another good cancels the old prompt");
            ClearRemainingPrompt(amount);

            amount = OpenPrompt();
            host.Hide();
            Check(amount != null && !WindowManager.OpenWindows.Contains(amount), "hiding the parent closes the detached prompt");
        }
        finally
        {
            foreach (var amount in layer.GetChildren().OfType<ItemAmountDialog>().ToArray())
            {
                WindowManager.Close(amount);
                amount.QueueFree();
            }
            GameScene.Game = null;
            game.Free();
            layer.QueueFree();
            host.QueueFree();
        }
    }

    private static void ClearRemainingPrompt(ItemAmountDialog amount)
    {
        if (amount == null || !WindowManager.OpenWindows.Contains(amount)) return;
        WindowManager.Close(amount);
        amount.QueueFree();
    }

    // Use the loader's in-memory collections; this test never saves the database.
    private static NPCGood MakeGood()
    {
        var item = DatabaseLoader.Session.GetCollection<ItemInfo>().CreateNewObject();
        item.ItemName = "Test good";
        item.StackSize = 10;
        item.Price = 1;
        var good = DatabaseLoader.Session.GetCollection<NPCGood>().CreateNewObject();
        good.Item = item;
        return good;
    }

    private static CurrencyInfo MakeGold()
    {
        var currency = DatabaseLoader.Session.GetCollection<CurrencyInfo>().CreateNewObject();
        currency.Type = CurrencyType.Gold;
        currency.ExchangeRate = 1;
        return currency;
    }

    private void Check(bool condition, string message)
    {
        if (condition) return;
        _failures++;
        GD.PrintErr($"FAIL: {message}");
    }
}
