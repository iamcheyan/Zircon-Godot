using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Godot;
using Library;
using Library.Network;
using ZirconClient.Controls;
using ZirconClient.Network;
using ZirconClient.Scripts;
using C = Library.Network.ClientPackets;

// Confirms the 64×20 F250 action control performs the mode's real action.
public partial class ClassicInventoryActionChecks : SceneTree
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic;

    public override async void _Initialize()
    {
        await ToSignal(this, SignalName.ProcessFrame);
        var game = new GameScene();
        var player = new PlayerRenderer();
        var network = new NetworkManager();
        var layer = new CanvasLayer();
        var inventory = new InventoryDialog();
        var connection = (ServerConnection)RuntimeHelpers.GetUninitializedObject(typeof(ServerConnection));
        connection.Connected = true;
        connection.SendList = new ConcurrentQueue<Packet>();
        try
        {
            typeof(NetworkManager).GetField("<Connection>k__BackingField", Instance).SetValue(network, connection);
            typeof(GameScene).GetField("_net", Instance).SetValue(game, network);
            typeof(GameScene).GetField("_player", Instance).SetValue(game, player);
            typeof(GameScene).GetField("_uiLayer", Instance).SetValue(game, layer);
            typeof(GameScene).GetField("_inventoryDialog", Instance).SetValue(game, inventory);
            GameScene.Game = game;
            Root.AddChild(layer);
            layer.AddChild(inventory);
            inventory.ApplyLegacyEiLayout();

            var item = Globals.ItemInfoList.Binding.First(info => info.ItemType == ItemType.Weapon && info.CanSell);
            inventory.Grid.ItemGrid = new[] { new ClientUserItem(item, 1) };
            inventory.Grid.RefreshGrid();
            inventory.SellMode(null, new[] { ItemType.Weapon });
            WindowManager.Open(inventory, layer);
            var action = inventory.Controls.OfType<DXButton>().Single(button => button.Text == "出售");
            Check(action.Visible && action.IsVisibleInTree() && action.IsEnabled, "classic sale mode shows an enabled 出售 action in the F250 slot");
            Check(action.Location == new Vector2I(176, 262) && action.Size == new Vector2I(64, 20),
                $"the action occupies the original 176,262 64×20 slot (actual {action.Location} {action.Size})");
            action.Sound = SoundIndex.None;
            action.TriggerClick();
            Check(connection.SendList.OfType<C.NPCSell>().Count() == 1, "clicking the classic 出售 action actually sends NPCSell");
            Quit(0);
        }
        catch (Exception error)
        {
            GD.PrintErr(error);
            Quit(1);
        }
        finally
        {
            GameScene.Game = null;
            WindowManager.OpenWindows.Clear();
            layer.QueueFree();
            inventory.QueueFree();
            player.QueueFree();
            network.QueueFree();
            game.QueueFree();
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
        GD.Print("PASS: " + message);
    }
}
