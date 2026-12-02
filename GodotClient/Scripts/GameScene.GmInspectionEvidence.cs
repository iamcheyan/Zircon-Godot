using System;
using System.Linq;
using Godot;
using Library;
using Time = Godot.Time;
using S = Library.Network.ServerPackets;

namespace ZirconClient.Scripts;

public partial class GameScene
{
    private (int Map, int Npc, System.Drawing.Point Location)? _gmNpcWatch;
    private uint _gmStorageObject;
    private (int Item, int Currency, long Price, long Amount, long Stock, long Balance, ulong End)? _gmPurchase;
    private (GridType From, GridType To, int FromSlot, int ToSlot, string Before, ulong End)? _gmStorageMove;

    private void ClearGmNpcWatch()
    {
        _gmNpcWatch = null;
        _gmStorageObject = 0;
        _gmPurchase = null;
        _gmStorageMove = null;
    }

    private bool GmWatchingNpc(uint id) => GmInspectionAllowed && _gmNpcWatch is { } watch &&
        _playerMapIndex == watch.Map && _npcInfos.TryGetValue(id, out var info) && info.Index == watch.Npc;

    private void WatchGmNpcVisibility()
    {
        if (_gmNpcWatch is not { } watch || watch.Map != _playerMapIndex) return;
        if (!_npcInfos.Any(entry => entry.Value.Index == watch.Npc && _objects.ContainsKey(entry.Key))) return;
        if (GmLastStatus("NPC", watch.Map, watch.Npc) != "已到现场") return;
        AddGmInspectionRecord("NPC", watch.Map, watch.Npc, watch.Location, "看见 NPC", "收到服务器 NPC 实体", "能看见");
    }

    private void ObserveGmNpcResponse(S.NPCResponse response)
    {
        if (response.Page == null || !GmWatchingNpc(response.ObjectID) || _gmNpcWatch is not { } watch) return;
        if (GmLastStatus("NPC", watch.Map, watch.Npc) is "能对话" or "功能生效") return;
        AddGmInspectionRecord("NPC", watch.Map, watch.Npc, watch.Location, "正常打开 NPC 对话", $"服务器返回对话页 #{response.Page.Index}", "能对话");
    }

    private void ObserveGmStorageOpen(S.NPCStorage packet)
    {
        if (packet == null || !GmWatchingNpc(packet.ObjectID) || _gmNpcWatch is not { } watch) return;
        _gmStorageObject = packet.ObjectID;
        if (GmLastStatus("NPC", watch.Map, watch.Npc) is "能对话" or "功能生效") return;
        AddGmInspectionRecord("NPC", watch.Map, watch.Npc, watch.Location, "打开 NPC 服务", "收到服务器仓库窗口回包；尚未存取物品", "能对话");
    }

    private void BeginGmPurchase(int index, long amount, bool guildFunds)
    {
        if (guildFunds || !GmWatchingNpc(_npcObjectId)) return;
        _gmPurchase = null;
        var page = Globals.NPCPageList?.Binding.FirstOrDefault(p => p.Index == _npcDialog?.CurrentPageIndex);
        var good = page?.Goods?.FirstOrDefault(g => g.Index == index);
        if (good?.Item == null) return;
        int currency = page.Currency?.Index ?? Currencies.FirstOrDefault(c => c?.Info?.Type == CurrencyType.Gold)?.Info.Index ?? -1;
        if (currency < 0) return;
        long price = good.CostFor(page.Currency, amount);
        _gmPurchase = (good.Item.Index, currency, price, amount, GmBagCount(good.Item.Index), GmCurrency(currency), Time.GetTicksMsec() + 5000);
    }

    private long GmBagCount(int item) => Inventory.Where(i => i?.Info?.Index == item).Sum(i => i.Count);
    private long GmCurrency(int currency) => Currencies.FirstOrDefault(c => c?.Info?.Index == currency)?.Amount ?? 0;

    private void ProcessGmPurchase(ulong now)
    {
        if (_gmPurchase is not { } buy || _gmNpcWatch is not { } watch) return;
        if (now > buy.End || !GmWatchingNpc(_npcObjectId)) { _gmPurchase = null; return; }
        long stock = GmBagCount(buy.Item), balance = GmCurrency(buy.Currency);
        if (stock - buy.Stock != buy.Amount || buy.Balance - balance != buy.Price) return;
        _gmPurchase = null;
        AddGmInspectionRecord("NPC", watch.Map, watch.Npc, watch.Location,
            $"商品 #{buy.Item} +{buy.Amount}；货币 #{buy.Currency} -{buy.Price}",
            $"背包数量 {buy.Stock} → {stock}；余额 {buy.Balance} → {balance}", "功能生效");
    }

    private static bool IsGmStoragePair(GridType from, GridType to) =>
        (from, to) is (GridType.Inventory, GridType.Storage) or (GridType.Storage, GridType.Inventory);

    private string GmStorageSlots(GridType from, GridType to, int fromSlot, int toSlot)
    {
        string Slot(GridType grid, int slot)
        {
            var items = GetGrid(grid);
            var item = items?.ElementAtOrDefault(slot);
            return $"{(grid == GridType.Storage ? "仓库" : "背包")}[{slot}]={(item == null ? "空" : $"#{item.Info?.Index} ×{item.Count}")}";
        }
        return $"{Slot(from, fromSlot)}；{Slot(to, toSlot)}";
    }

    private void BeginGmStorageMove(GridType from, GridType to, int fromSlot, int toSlot)
    {
        if (IsGmStoragePair(from, to) && _storageDialog?.Visible == true && GmWatchingNpc(_gmStorageObject))
            _gmStorageMove = (from, to, fromSlot, toSlot, GmStorageSlots(from, to, fromSlot, toSlot), Time.GetTicksMsec() + 5000);
    }

    private void ObserveGmStorageMove(S.ItemMove move)
    {
        if (_gmStorageMove is not { } before || _gmNpcWatch is not { } watch || !GmWatchingNpc(_gmStorageObject) ||
            (before.From, before.To, before.FromSlot, before.ToSlot) != (move.FromGrid, move.ToGrid, move.FromSlot, move.ToSlot)) return;
        _gmStorageMove = null;
        if (Time.GetTicksMsec() > before.End) return;
        string after = GmStorageSlots(move.FromGrid, move.ToGrid, move.FromSlot, move.ToSlot);
        if (before.Before == after) return;
        AddGmInspectionRecord("NPC", watch.Map, watch.Npc, watch.Location, "物品在背包与仓库间移动",
            $"移动前：{before.Before}\n移动后：{after}；服务器移动回包成功", "功能生效");
    }
}
