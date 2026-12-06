# M08 hx90 寄售、拍卖与商城验收记录

## 当前结果（2026-12-06）

M08 保持 `BLOCKED`。源码边界确认当前客户端关闭全部经济入口：`GameScene.GameStoreEnabled = false`、`ConsignmentEnabled = false`；寄售打开路径仅在 `GameScene.IsConsignmentEnabled` 为真时由 NPC 对话调用，商城发送购买/赠礼/收藏请求也在 `GameStoreEnabled` 关闭时直接返回。

因此本轮没有启动寄售或商城窗口，没有发送购买、赠礼、收藏、上架或撤单请求，也没有修改物品、金币、邮件或数据库。寄售上架/撤单、跨玩家购买与 7% 税费、商城商品/赠礼及所有资产守恒用例仍未验收；未登记 BUG。

## 证据与边界

- `GodotClient/Scripts/GameScene.cs`：`GameStoreEnabled=false`、`ConsignmentEnabled=false`。
- `SendGameStoreBuy`、`SendGameStoreGift`、`SendGameStoreFavourite` 在商城关闭时直接返回。
- `NPCDialog` 仅在 `GameScene.IsConsignmentEnabled` 时打开寄售窗口。
