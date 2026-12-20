# M08 hx90 寄售、拍卖与商城验收记录

## 当前结果（2026-12-06）

M08 保持 `BLOCKED`。源码边界确认当前客户端关闭全部经济入口：`GameScene.GameStoreEnabled = false`、`ConsignmentEnabled = false`；寄售打开路径仅在 `GameScene.IsConsignmentEnabled` 为真时由 NPC 对话调用，商城发送购买/赠礼/收藏请求也在 `GameStoreEnabled` 关闭时直接返回。

因此本轮没有启动寄售或商城窗口，没有发送购买、赠礼、收藏、上架或撤单请求，也没有修改物品、金币、邮件或数据库。寄售上架/撤单、跨玩家购买与 7% 税费、商城商品/赠礼及所有资产守恒用例仍未验收；未登记 BUG。

## 证据与边界

- `GodotClient/Scripts/GameScene.cs`：`GameStoreEnabled=false`、`ConsignmentEnabled=false`。
- `SendGameStoreBuy`、`SendGameStoreGift`、`SendGameStoreFavourite` 在商城关闭时直接返回。
- `NPCDialog` 仅在 `GameScene.IsConsignmentEnabled` 时打开寄售窗口。
## hx90 专用隔离副本现代 UI 商城入口复测（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore 上，以普通 QaDecA 启动现代客户端 `--zircon-ui`。服务端确认 `Admin=False`、`StartGame` 成功，客户端进入地图 1、位置 `(311,297)`。客户端登录初始化阶段确实构造 `GameStoreDialog` 并列出本地商品 `Scroll Of Town Portal`，但按普通商城快捷键 `Y` 后截图仍为世界/HUD，没有商城窗口、商品购买控件或覆盖层；客户端/服务端日志没有购买、赠礼、收藏、寄售或 MarketPlace 请求。

源码确认 `GameStoreEnabled=false`、`ConsignmentEnabled=false`；商城快捷键分支和 `OpenGameStoreDialog` 在商城开关关闭时直接返回，寄售 `OpenConsignmentDialog` 同样被开关阻断。因此新增 `KNOWN_LIMIT`：当前构建仅完成商城数据对象初始化，普通玩家商城/寄售入口被功能开关关闭。未点击购买、赠礼、收藏、上架、下架或撤单控件，未改变资产或数据库，不判 BUG。System.db hash 保持 `511595c3…dda865`；Users.db 结束为 `402ddd9a…08bcc`，属于一次性隔离副本登录写入。ServerCore/客户端和 17000/17001 已停止。

证据：`/tmp/qa-m08-shop-y-modern.png`、`client-m08-shop-live-A.log`、`server-m08-shop-live.log`；源码 `GodotClient/Scripts/GameScene.cs:23-24,868-874,2378-2379`。

## 2026-12-20 continuous route handoff

- No auction or store asset path was run after M07. Existing configuration evidence remains authoritative: GameStoreEnabled and ConsignmentEnabled are false, and the current pure System.db StoreInfo/consignment paths are closed by configuration.
- This is a `KNOWN_LIMIT`/blocked data boundary, not a fabricated purchase result. Continuing to M09.
