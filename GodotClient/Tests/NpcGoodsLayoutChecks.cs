using System;
using System.Linq;
using System.Reflection;
using Godot;
using Library;
using Library.SystemModels;
using ZirconClient.Controls;
using ZirconClient.Network;
using ZirconClient.Scripts;

// godot-mono --headless --path GodotClient --script res://Tests/NpcGoodsLayoutChecks.cs
// On a rendered run, set NPC_GOODS_SCREENSHOT to a writable PNG path for a real-item capture.
public partial class NpcGoodsLayoutChecks : SceneTree
{
    private int _failures;

    public override async void _Initialize()
    {
        await ToSignal(this, SignalName.ProcessFrame);
        try
        {
            if (System.Environment.GetEnvironmentVariable("NPC_GOODS_SCREENSHOT") is string screenshot)
                await CaptureLayout(screenshot);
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

    private async System.Threading.Tasks.Task CaptureLayout(string path)
    {
        var types = new[] { ItemType.Weapon, ItemType.Armour, ItemType.Consumable, ItemType.Helmet, ItemType.Ring };
        var items = types.Select(type => Globals.ItemInfoList.Binding.First(item =>
            item.ItemType == type && item.Price > 0 && MirSkin.GetTexture(LibraryFile.StoreItem, item.Image) != null));
        var goods = items.Select(item =>
        {
            using var image = MirSkin.GetTexture(LibraryFile.StoreItem, item.Image).GetImage();
            GD.Print($"Screenshot: {item.Local()} #{item.Image} {image.GetSize()} {image.GetUsedRect()}");
            var good = MakeGood();
            good.Item = item;
            return good;
        }).ToArray();
        var panel = new NPCGoodsPanel { Location = new Vector2I(32, 32) };
        Root.AddChild(panel);
        panel.ApplyLegacyEiLayout();
        panel.SetGoods(goods.Concat(goods), MakeGold());
        panel.VisibleRows[4].Sound = SoundIndex.None;
        ClickAt(panel.Position + new Vector2(45, 242)); // real viewport hit through the icon
        Check(panel.SelectedIndex == 4, "the fifth icon's visible center hits the fifth good");
        ClickAt(panel.Position + new Vector2(45, 217)); // separator above the fifth row
        Check(panel.SelectedIndex == 4, "the separator between baked rows does not select a good");
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        using var frame = Root.GetTexture().GetImage();
        using var crop = frame.GetRegion(new Rect2I(32, 32, 300, 307));
        Color stroke = crop.GetPixel(100, 263);
        Check(stroke.R > .98f && stroke.G > .82f && stroke.B < .33f
            && crop.GetPixel(100, 219) == stroke && crop.GetPixel(22, 245) == stroke
            && crop.GetPixel(254, 245) == stroke,
            "highlight draws all four sides inside the fifth baked row");
        Check(crop.SavePng(path) == Error.Ok, "record F1000 screenshot");
        panel.QueueFree();
    }

    private void ClickAt(Vector2 position)
    {
        using var click = new InputEventMouseButton
        {
            ButtonIndex = MouseButton.Left, Position = position, GlobalPosition = position, Pressed = true,
        };
        Root.PushInput(click, true);
        click.Pressed = false;
        Root.PushInput(click, true);
    }

    private void CheckLayout()
    {
        // Real StoreItem frames: different proportions and asymmetric transparency (notably #370).
        int[] frames = { 1042, 941, 20, 370, 470 };
        var goods = Enumerable.Range(0, 9).Select(i => MakeGood($"Good {i + 1}", (i + 1) * 1000)).ToArray();
        for (int i = 0; i < goods.Length; i++) goods[i].Item.Image = frames[i % frames.Length];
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
        Check(panel.FirstVisibleRowIndex == 2, "switching to classic preserves the first visible good");
        panel.SetGoods(goods, MakeGold());
        Check(!panel.Controls.OfType<DXCheckButton>().Single().Visible, "setting gold goods does not reintroduce the modern guild toggle");
        var confirm = panel.Controls.OfType<DXButton>().SingleOrDefault(b => b.GetRect() == new Rect2(127, 267, 48, 20));
        Check(confirm is { PressedIndex: 1013 } && confirm.Text.Length == 0 && confirm.Opacity == 1,
            "legacy confirm leaves baked art visible and can draw its pressed frame");
        var close = panel.Controls.OfType<DXButton>().SingleOrDefault(b => b.GetRect() == new Rect2(266, 270, 28, 26));
        Check(close is { Visible: true, IsEnabled: true, MouseFilter: Control.MouseFilterEnum.Stop,
            LibraryFile: LibraryFile.GameInter, PressedIndex: 1011 }, "F1000 close art has a live, correctly placed hotzone");
        Check(!title.Visible, "modern title is not overlaid on legacy F1000");
        CheckClassicRows(panel, goods, 0);
        var row = panel.VisibleRows[4];
        row.Sound = SoundIndex.None;
        row.TriggerClick();
        Check(panel.SelectedIndex == 4 && row.BackColour.A > 0, "clicking classic slot 5 highlights that row");
        panel.VisibleRows[0]._GuiInput(wheel);
        Check(panel.FirstVisibleRowIndex == 1 && panel.VisibleRows[3].BackColour.A > 0 && panel.VisibleRows[4].BackColour.A == 0,
            "wheel advances one slot and highlight follows the selected good, not the slot");
        CheckClassicRows(panel, goods, 1);
        scroll.Value = int.MaxValue;
        Check(panel.FirstVisibleRowIndex == 4 && panel.VisibleRows[0].BackColour.A > 0 && !scroll.DownButton.Enabled,
            "legacy bottom shows the last good and retains selection");
        CheckClassicRows(panel, goods, 4);
        scroll.UpButton.Sound = SoundIndex.None;
        scroll.UpButton.TriggerClick();
        Check(panel.FirstVisibleRowIndex == 3, "legacy up arrow returns exactly one slot");
        panel.SetGoods(goods.Take(5), MakeGold());
        Check(!scroll.Visible && panel.FirstVisibleRowIndex == 0 && panel.SelectedIndex == -1,
            "a new five-good page resets selection and hides unnecessary scrolling");
        CheckClassicRows(panel, goods, 0);
        panel.SetGoods(goods.Take(1), MakeGold());
        panel.VisibleRows[0]._GuiInput(wheel);
        Check(!scroll.Visible && panel.FirstVisibleRowIndex == 0 && panel.VisibleRows.Count == 1,
            "wheel on a partial page cannot scroll into empty slots");
        close?.TriggerClick();
        Check(!panel.IsVisibleInTree(), "clicking the F1000 close hotzone dismisses the goods panel");
        panel.QueueFree();
    }

    private void CheckClassicRows(NPCGoodsPanel panel, NPCGood[] goods, int first)
    {
        // Root-relative art coordinates measured independently from the decoded F1000 WIL.
        int[] tops = { 23, 72, 121, 170, 219 };
        Check(panel.VisibleRows.Count == tops.Length, "classic shows exactly five complete rows");
        for (int slot = 0; slot < panel.VisibleRows.Count; slot++)
        {
            var row = panel.VisibleRows[slot];
            int y = tops[slot];
            Vector2 origin = row.GlobalPosition - panel.GlobalPosition;
            Check(new Rect2(origin, row.Size) == new Rect2(22, y, 233, 45),
                $"slot {slot + 1}: row hit/selection rectangle matches baked slot (actual {origin}/{row.Size})");
            var itemIcon = row.Controls.OfType<DXImageControl>().Single(icon => icon.LibraryFile == LibraryFile.StoreItem);
            var good = goods[first + slot];
            Check(itemIcon.Index == good.Item.Image, $"slot {slot + 1}: item icon belongs to the visible good");
            var ink = GetIconInk(itemIcon);
            Vector2 center = origin + ink.GetCenter();
            Check(center.DistanceTo(new Vector2(45, y + 23)) <= 0.75f
                && ink.Size.X <= 36.5f && ink.Size.Y <= 36.5f,
                $"slot {slot + 1}: item pixels are centered in the 36x36 well (actual center {center})");
            var coin = row.Controls.OfType<DXImageControl>().Single(icon => icon.LibraryFile == LibraryFile.Inventory);
            Check(coin.Index == 121, "missing currency DropItem uses the coin icon");
            var labels = row.Controls.OfType<DXLabel>().Where(label => !string.IsNullOrEmpty(label.Text)).ToArray();
            Check(labels.Length == 2 && labels[0].Text == good.Item.Local() && labels[1].Text == $"{good.Item.Price:#,##0}",
                $"slot {slot + 1}: title and price belong to the visible good");
            Check(origin + labels[0].Position == new Vector2(72, y + 5)
                && origin + labels[1].Position == new Vector2(92, y + 23)
                && labels[0].FontSize == labels[1].FontSize
                && labels[0].Size.Y == labels[1].Size.Y
                && labels[0].Clip && labels[1].Clip && labels[0].DrawOutline && labels[1].DrawOutline
                && labels.All(label => row.GetRect().Size.X - label.GetRect().End.X >= 4),
                $"slot {slot + 1}: title and price stay in fixed, clipped text columns");
            Check(Mathf.Abs(GetIconInk(coin).GetCenter().Y - labels[1].GetRect().GetCenter().Y) <= 0.75f,
                $"slot {slot + 1}: currency icon and price share a vertical center");
        }
    }

    private static Rect2 GetIconInk(DXImageControl icon)
    {
        // Headless drivers without texture readback can still verify the destination rectangle.
        using var image = MirSkin.GetTexture(icon.LibraryFile, icon.Index)?.GetImage();
        if (image == null || image.IsEmpty()) return icon.GetRect();
        Rect2 ink = image.GetUsedRect();
        Vector2 scale = icon.Size / (Vector2)image.GetSize();
        return new Rect2(icon.Position + ink.Position * scale, ink.Size * scale);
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
    private static NPCGood MakeGood(string name = "Test good", int price = 1)
    {
        var item = DatabaseLoader.Session.GetCollection<ItemInfo>().CreateNewObject();
        item.ItemName = name;
        item.StackSize = 10;
        item.Price = price;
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
