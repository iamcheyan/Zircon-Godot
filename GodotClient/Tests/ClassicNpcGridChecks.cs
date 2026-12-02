using System;
using System.Linq;
using Godot;
using Library;
using ZirconClient.Controls;

public partial class ClassicNpcGridChecks : SceneTree
{
    public override async void _Initialize()
    {
        await ToSignal(this, SignalName.ProcessFrame);
        var view = new SubViewport { Size = new Vector2I(800, 400), RenderTargetUpdateMode = SubViewport.UpdateMode.Always };
        Root.AddChild(view);
        var repair = new NPCRepairPanel { Location = new Vector2I(14, 36) };
        repair.ApplyLegacyEiLayout();
        view.AddChild(repair);
        var storage = new StorageDialog { DrawChrome = false, ShowCloseButton = false, Location = new Vector2I(417, 36) };
        storage.ApplyLegacyEiLayout();
        storage.RefreshStorage();
        view.AddChild(storage);
        storage.Visible = true;
        try
        {
            var repairGrid = repair.Controls.OfType<DXItemGrid>().Single();
            var items = Globals.ItemInfoList.Binding.Where(item => item.ItemType is ItemType.Weapon or ItemType.Armour or ItemType.Helmet or ItemType.Ring)
                .Where(item => MirSkin.GetTexture(LibraryFile.StoreItem, item.Image) != null).DistinctBy(item => item.Image).Take(24).ToArray();
            Check(items.Length >= 12, "real item art is available");
            repairGrid.ItemGrid = MakeItems(55);
            storage.Grid.ItemGrid = MakeItems(100);
            repairGrid.RefreshGrid();
            storage.Grid.RefreshGrid();
            await ToSignal(this, SignalName.ProcessFrame);
            await ToSignal(this, SignalName.ProcessFrame);
            CheckGrid(repairGrid, 11, 5, new(11, 28), 33, 32);
            CheckGrid(storage.Grid, 4, 3, new(23, 43), 38, 36);
            Check(repairGrid.Cells[0].GetChildren().OfType<DXLabel>().Single().GetRect().End == new Vector2(31, 31), "stack count stays inside the same 32×32 repair slot");
            var last = repairGrid.Cells[54];
            Check(repairGrid.GetRect().Encloses(new Rect2(repairGrid.Position + last.Position, last.Size)) && repair.Size.X - (repairGrid.Position.X + last.GetRect().End.X) >= 10,
                "last repair slot is inside the wooden frame with an inset");
            var next = storage.Controls.OfType<DXButton>().Single(button => button.Index == 1016);
            next.Sound = SoundIndex.None;
            next.TriggerClick();
            Check(storage.Grid.ScrollValue == 3 && storage.Grid.Cells[12].Visible && storage.Grid.Cells[12].Position + storage.Grid.Position == new Vector2(23, 43),
                "next warehouse page uses the same baked first-slot position and the next server slot");
            storage.Grid.ScrollValue = 0;
            await Capture("repair-storage-after");
            var close = storage.Controls.OfType<DXButton>().Single(button => button.TooltipText == ZirconClient.Scripts.Lang.CommonControlClose);
            Check(close.Index == -1 && close.SuppressFallbackDraw && close.GetRect().HasPoint(new Vector2(176, 184))
                && !close.GetRect().Intersects(next.GetRect()), "the baked warehouse X is a distinct hit target without duplicate art");
            close.Sound = SoundIndex.None;
            close.TriggerClick();
            Check(!storage.Visible, "the warehouse close target still dismisses the window");
            Quit(0);

            ClientUserItem[] MakeItems(int capacity)
            {
                var values = new ClientUserItem[capacity];
                for (int i = 0; i < items.Length && i < capacity; i++) values[i] = new ClientUserItem(items[i], 1);
                return values;
            }
            async System.Threading.Tasks.Task Capture(string name)
            {
                var dir = OS.GetEnvironment("ZIRCON_CLASSIC_GRID_SHOTS");
                if (dir.Length == 0) return;
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using var image = view.GetTexture().GetImage();
                Check(image.SavePng(System.IO.Path.Combine(dir, name + ".png")) == Error.Ok, $"captured {name}");
            }
        }
        catch (Exception e) { GD.PrintErr(e); Quit(1); }
        finally { view.QueueFree(); }
    }

    private static void CheckGrid(DXItemGrid grid, int columns, int rows, Vector2 start, int step, int size)
    {
        for (int row = 0; row < rows; row++)
            for (int col = 0; col < columns; col++)
            {
                var slot = grid.Cells[row * columns + col];
                var position = grid.Position + slot.Position;
                if (position != start + new Vector2(col * step, row * step) || slot.Size != Vector2.One * size)
                    throw new InvalidOperationException($"{grid.GridType} slot {col},{row}: actual {position}/{slot.Size}, expected {start + new Vector2(col * step, row * step)}/{size}");
            }
        GD.Print($"PASS: {grid.GridType} all {columns * rows} cells align with uniform stride {step}");
    }

    private static void Check(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException(message);
        GD.Print($"PASS: {message}");
    }
}
