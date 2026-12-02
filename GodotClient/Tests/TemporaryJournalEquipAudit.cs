using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Godot;
using Library;
using Library.Network;
using ZirconClient.Controls;
using ZirconClient.Network;
using ZirconClient.Scripts;
using C = Library.Network.ClientPackets;
using S = Library.Network.ServerPackets;

public partial class TemporaryJournalEquipAudit : SceneTree
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    private static void Set(object obj, string name, object value) => obj.GetType().GetField(name, Instance).SetValue(obj, value);
    private static object Call(object obj, string name, params object[] args) => obj.GetType().GetMethod(name, Instance).Invoke(obj, args);

    public override async void _Initialize()
    {
        await ToSignal(this, SignalName.ProcessFrame);
        GameScene game = null;
        InventoryDialog bag = null;
        CharacterDialog character = null;
        NetworkManager net = null;
        PlayerRenderer avatar = null;
        int result = 1;
        try
        {
            string dir = OS.GetEnvironment("ZIRCON_EQUIP_AUDIT_DIR");
            using var snap = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "snapshot.json")));
            using var server = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "server-results.json")));
            var data = snap.RootElement;
            var definitions = Globals.ItemInfoList.Binding.ToDictionary(x => x.Index);
            ClientUserItem Load(JsonElement row)
            {
                T Get<T>(string key) => JsonSerializer.Deserialize<T>(row.GetProperty(key).GetRawText());
                return new ClientUserItem(definitions[Get<int>("InfoIndex")], Get<long>("Count")) {
                    Index = Get<int>("Index"), InfoIndex = Get<int>("InfoIndex"), Slot = Get<int>("Slot"),
                    CurrentDurability = Get<int>("CurrentDurability"), MaxDurability = Get<int>("MaxDurability"), Flags = Get<UserItemFlags>("Flags")
                };
            }
            game = new GameScene(); GameScene.Game = game;
            game.BeltLinks = Enumerable.Range(0, Globals.MaxBeltCount).Select(i => new ClientBeltLink { Slot = i, LinkItemIndex = -1, LinkInfoIndex = -1 }).ToArray();
            avatar = new PlayerRenderer { Dead = data.GetProperty("Dead").GetBoolean() }; Set(game, "_player", avatar);
            int level = data.GetProperty("Level").GetInt32();
            game.StartInfo = new StartInformation { Level = level, Class = (MirClass)data.GetProperty("Class").GetInt32(), Gender = (MirGender)data.GetProperty("Gender").GetInt32() };
            Set(game, "_playerLevel", level);
            foreach (var stat in data.GetProperty("Stats").EnumerateObject()) game.PlayerStats[(Stat)int.Parse(stat.Name)] = stat.Value.GetInt32();
            game.HandWeight = data.GetProperty("HandWeight").GetInt32(); game.WearWeight = data.GetProperty("WearWeight").GetInt32();
            game.Inventory = new ClientUserItem[data.GetProperty("InventorySize").GetInt32()];
            foreach (var row in data.GetProperty("Inventory").EnumerateArray()) { var item = Load(row); game.Inventory[item.Slot] = item; }
            foreach (var row in data.GetProperty("Equipment").EnumerateArray()) { var item = Load(row); game.Equipment[item.Slot - Globals.EquipmentOffSet] = item; }
            net = new NetworkManager();
            var connection = (ServerConnection)RuntimeHelpers.GetUninitializedObject(typeof(ServerConnection));
            connection.Connected = true; connection.SendList = new ConcurrentQueue<Packet>();
            Set(net, "<Connection>k__BackingField", connection); Set(game, "_net", net);
            bag = new InventoryDialog(); Set(game, "_inventoryDialog", bag);
            bag.ApplyLegacyEiLayout(); bag.Grid.ItemGrid = game.Inventory; bag.ConfigureLegacyInventoryGrid(); bag.Grid.CreateGrid(); game.InventoryCells = bag.Grid.Cells;
            character = new CharacterDialog(); Set(game, "_characterDialog", character);
            game.EquipmentCells = character.Grid;
            foreach (var cell in game.EquipmentCells) cell.ItemGrid = game.Equipment;
            bool largeGrid = OS.GetEnvironment("ZIRCON_EQUIP_AUDIT_LARGE_GRID") == "1";
            void ReportGrid(string label) => GD.Print($"AUDIT {label} grid={bag.Grid.GridSize} inventory-mapped={game.Inventory.Where(i => i != null).Count(i => bag.Grid.ResolveSlotCell(i.Slot) >= 0)}");
            ReportGrid("standard");
            void EnlargeGrid()
            {
                if (!largeGrid || bag.Grid.GridSize.Y == 512) return;
                bag.Grid.GridSize = new Vector2I(6, 512);
                game.InventoryCells = bag.Grid.Cells;
            }
            EnlargeGrid();
            if (largeGrid) ReportGrid("expanded");
            var rows = new List<object>();
            foreach (var attempt in server.RootElement.EnumerateArray())
            {
                EnlargeGrid();
                int source = attempt.GetProperty("Source").GetInt32(), destination = attempt.GetProperty("Destination").GetInt32();
                var item = game.Inventory[source];
                var options = game.JournalActions(0, 0, $"{source}:{item.Index}", false);
                var action = options.FirstOrDefault(x => x.Label is "穿戴" or "选择装备槽并比较");
                if (action?.Children != null)
                {
                    int position = game.EquipmentCells.TakeWhile(cell => cell.Slot != destination).Count(cell => Functions.CorrectSlot(item.Info.ItemType, (EquipmentSlot)cell.Slot));
                    action = action.Children().ElementAtOrDefault(position);
                    if (action?.Children != null) action = action.Children().FirstOrDefault(x => x.Execute != null);
                }
                connection.SendList.Clear();
                string message = action?.Execute?.Invoke() ?? options.FirstOrDefault()?.Label ?? "无穿戴入口";
                var request = connection.SendList.OfType<C.ItemMove>().SingleOrDefault();
                bool accepted = attempt.GetProperty("Success").GetBoolean();
                bool ackApplied = false;
                if (request != null)
                {
                    if (request.FromGrid != GridType.Inventory || request.ToGrid != GridType.Equipment || request.FromSlot != source || request.ToSlot != destination)
                        throw new InvalidOperationException($"Wrong packet for bag {source} to equipment {destination}");
                    var old = game.Equipment[destination];
                    Call(game, "OnItemMove", new S.ItemMove { FromGrid = request.FromGrid, ToGrid = request.ToGrid, FromSlot = source, ToSlot = destination, Success = accepted });
                    ackApplied = accepted ? game.Equipment[destination] == item && game.Inventory[source] == old : game.Inventory[source] == item && game.Equipment[destination] == old;
                    if (!ackApplied || game.EquipmentCells[destination].Locked) throw new InvalidOperationException($"Wrong client state after reply for {source}/{destination}");
                    if (accepted)
                    {
                        game.Equipment[destination] = old;
                        game.Inventory[source] = item;
                        item.Slot = source;
                        if (old != null) old.Slot = destination + Globals.EquipmentOffSet;
                        game.RefreshItemGrids();
                    }
                }
                int anchor = bag.Grid.ResolveSlotCell(source);
                rows.Add(new { Source = source, Destination = destination, LocalName = item.Info.Local(), Message = message, Sent = request != null, AckApplied = ackApplied,
                    Anchor = anchor, SourceLocked = anchor >= 0 && bag.Grid.Cells[anchor].Locked });
            }
            File.WriteAllText(Path.Combine(dir, largeGrid ? "client-expanded-results.json" : "client-results.json"), JsonSerializer.Serialize(rows));
            GD.Print($"AUDIT moves={rows.Count}");
            result = 0;
        }
        catch (Exception e) { GD.PrintErr(e); }
        finally
        {
            GameScene.Game = null;
            character?.Free(); bag?.Free(); avatar?.Free(); net?.Free(); game?.Free();
        }
        Quit(result);
    }
}
