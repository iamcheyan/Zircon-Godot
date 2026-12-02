using System;
using System.Linq;
using System.Reflection;
using Godot;
using Library;
using Library.SystemModels;
using ZirconClient.Controls;
using S = Library.Network.ServerPackets;

public partial class NpcDialogueLayoutChecks : SceneTree
{
    public override async void _Initialize()
    {
        await ToSignal(this, SignalName.ProcessFrame);
        var view = new SubViewport { Size = new Vector2I(800, 600), RenderTargetUpdateMode = SubViewport.UpdateMode.Always };
        Root.AddChild(view);
        var dialog = new NPCDialog { DrawChrome = false, ShowCloseButton = false };
        dialog.ApplyLegacyEiLayout();
        view.AddChild(dialog);
        try
        {
            var page = new NPCPage();
            void Set(string name, object value) => typeof(NPCPage).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(page, value);
            var response = new S.NPCResponse { Page = page };
            Set("_Say", "欢迎光临！\n{NPCIMG/17}你可以购买药品。\nFCOLOR 10\n[传送费用 : 500 钱:7]\n{FCOLOR/12}继续交谈。\n[离开:0]");
            dialog.ShowPage(response);
            await ToSignal(this, SignalName.ProcessFrame);
            Check(dialog.LegacyText.ButtonAreas.Select(x => x.Id).Distinct().SequenceEqual(new[] { 7, 0 }), "color directives do not swallow colon-containing links or the close action");
            var height = dialog.LegacyText.ContentHeight;
            Set("_Say", "欢迎光临！\n你可以购买药品。\n[传送费用 : 500 钱:7]\n继续交谈。\n[离开:0]");
            dialog.ShowPage(response);
            Check(dialog.LegacyText.ContentHeight <= height, "no command names in the document flow");
            Set("_Say", string.Join('\n', Enumerable.Repeat("这是一段可滚动的说明。", 50)) + "\n[离开:0]");
            Set("_DialogType", NPCDialogType.Repair);
            dialog.ShowPage(response);
            await ToSignal(this, SignalName.ProcessFrame);
            var repair = dialog.Controls.OfType<NPCRepairPanel>().Single();
            var bounds = new Rect2(Vector2.Zero, view.Size);
            Check(bounds.Encloses(new Rect2(dialog.Position + repair.Position, repair.Size)), "long repair dialogue and its service panel fit an 800x600 screen");
            Check(dialog.LegacyEiSelfState().MaxLine > 0, "long NPC dialogue remains scrollable");
            using (var wheel = new InputEventMouseButton { ButtonIndex = MouseButton.WheelDown, Pressed = true })
                dialog.LegacyText._GuiInput(wheel);
            Check(dialog.LegacyEiSelfState().Line == 1, "scroll wheel over the dialogue advances the text without moving the repair panel");
            var options = repair.Controls.OfType<DXCheckBox>().ToArray();
            Check(options.Length == 2 && options.All(option => option.Label.Text.Length > 0 &&
                option.Controls.OfType<DXImageControl>().Single().Position.X >= option.Label.Size.X),
                "repair options have readable labels beside their checkmarks");
            if (OS.GetEnvironment("ZIRCON_NPC_LAYOUT_SHOT") is { Length: > 0 } shot)
            {
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                using var image = view.GetTexture().GetImage();
                Check(image.SavePng(shot) == Error.Ok, "captured the long dialogue alongside its repair panel");
            }
            Set("_DialogType", NPCDialogType.None);
            dialog.ShowPage(response);
            Check(!repair.Visible, "switching back to conversation hides the service panel");
            dialog.ShowPage(new S.NPCResponse());
            Check(dialog.LegacyText.ButtonAreas.Count == 0 && !dialog.Visible,
                $"an unresolved desktop response cannot leave the previous page clickable (links={dialog.LegacyText.ButtonAreas.Count}, visible={dialog.Visible})");
            if (OS.GetCmdlineUserArgs().Contains("--npc-layout-catalog"))
            {
                var pages = Globals.NPCPageList.Binding.Where(p => !string.IsNullOrWhiteSpace(p.Say)).ToArray();
                Check(pages.Length > 0, "real NPC dialogue catalog is available");
                int services = 0;
                foreach (var actualPage in pages)
                {
                    dialog.ShowPage(new S.NPCResponse { Page = actualPage });
                    if (!bounds.Encloses(new Rect2(dialog.Position, dialog.Size)))
                        throw new InvalidOperationException($"Dialogue {actualPage.Index} extends outside {bounds.Size}");
                    foreach (var child in dialog.Controls.Where(control => control.Visible &&
                        control is NPCGoodsPanel or NPCRepairPanel or NPCAdvancedPanel))
                    {
                        if (!bounds.Encloses(new Rect2(dialog.Position + child.Position, child.Size)))
                            throw new InvalidOperationException($"Service {actualPage.Index}/{actualPage.DialogType} extends outside {bounds.Size}");
                        services++;
                    }
                    await ToSignal(this, SignalName.ProcessFrame);
                }
                GD.Print($"PASS: {pages.Length} real NPC text pages and {services} visible embedded service panels fit at 800x600");
            }
            Quit(0);
        }
        catch (Exception ex) { GD.PrintErr(ex); Quit(1); }
        finally { WindowManager.OpenWindows.Clear(); view.QueueFree(); }
    }

    private static void Check(bool condition, string assertion)
    {
        if (!condition) throw new InvalidOperationException(assertion);
        GD.Print("PASS: " + assertion);
    }
}
