# M06 hx90 面对面交易与防骗验收记录

## 当前结果（2026-12-06）

M06 保持 `BLOCKED`。本轮只做不改变物品/金币的交易入口预检。

源码确认 legacy 交易请求入口为裸 `C`/`Ctrl+C`；服务端 `TradeRequest` 要求相邻目标并且双方朝向相对。第一次在 QaDecA 聊天焦点仍存在时按裸 `C`，客户端日志明确记录为 `Chat`，没有交易包。点击地图释放焦点后再次按 `C`，客户端没有 `TradeRequest` 出站日志，服务端也没有交易请求或系统拒绝结果。故不能证明交易系统成功或失败，也未改变交易开关、交易关系、物品、金币或数据库。

交易开关、距离拒绝、拒绝/取消、锁定改物自动解锁、完整交换、满包/金币不足/绑定物/移动中断等用例仍未验收；未登记 BUG。

## 运行边界

- ServerCore `3863598`，QaDecA/B `3864376/3864379`，仅 loopback 7000/3000。
- 使用普通 UI；未使用 GM 命令，未修改数据库。
- 客户端日志：`/home/tetsuya/.local/state/zircon-hx90-qa/client-A.log`、`client-B.log`。
- 服务端日志：`/tmp/zircon-hx90-qa-server-20261206-r13.log`。
## hx90 专用隔离副本普通远距离交易请求复测未形成可归因事件（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore 上同时登录普通 QaDecA 与 QaDecB，客户端日志确认初始位置分别为 `(311,297)` 与 `(456,397)`，两者相距很远。未移动角色，向 QaDecA 窗口发送普通交易键 `T`，两端截图仍为世界/HUD，没有交易窗口或系统拒绝提示；客户端与服务端日志均没有 `TradeRequest`、`TradeRequestResponse`、距离拒绝或交易回执。

由于 X server 在物理输入时报告焦点异常，本轮不能证明 `T` 键事件实际进入游戏输入分发；因此不把它记为距离拒绝 PASS、EXPECTED_REJECT 或 BUG。System.db hash 保持 `511595c3…dda865`；Users.db 结束为 `3e173ff8…16ac7db`，属于一次性隔离副本登录写入，资产/交易状态未改变。ServerCore、两客户端和 17000/17001 已停止。

结论：该轮补充了普通远距离站位、无交易 UI/回执和输入焦点失效边界；M06 交易距离拒绝仍 `BLOCKED`。证据：`/tmp/qa-m06-trade-distance-a-after.png`、`/tmp/qa-m06-trade-distance-b-after.png`、`client-m06-trade-live-A.log`、`client-m06-trade-live-B.log`、`server-m06-trade-distance-live.log`。

## hx90 专用隔离副本 legacy 正确交易键复测仍无服务端响应（2026-12-09）

前一轮使用现代 UI 绑定的 `T`，不适用于默认 legacy EI。源码确认默认 legacy EI 的裸 `C`/`Ctrl+C` 在聊天全局键处理之后发送 `C.TradeRequest`；服务端查找玩家朝向格，相邻格无玩家时返回 `TradeNeedFace`。本轮在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore（`127.0.0.1:17000/17001`）上，以普通 QaDecA、默认 legacy UI、独立 `Xvfb :126` 登录；首帧 `(317,298)`、方向 Right。点击世界区域后按裸 `C`，保存前后截图。

前后截图均显示世界与 HUD，无交易窗口或可辨认的 `TradeNeedFace` 消息；客户端日志没有 `TradeRequest`、服务端日志只有普通登录和 `StartGame`，没有交易请求/拒绝记录。由于不能确认键事件是否实际进入 `GameScene` 的 legacy C 分支，本轮仍不能判定距离拒绝、PASS、EXPECTED_REJECT 或 BUG；未改变交易关系、金币、物品或数据库内容。M06 继续 `BLOCKED`。结束后 ServerCore、客户端、Xvfb 与 17000/17001 均停止。证据：`/tmp/qa-m06-trade-trade-r2-before.png`、`after-c.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m06-trade-trade-r2-A.log`、`server-m06-trade-trade-r2.log`、`run-m06-trade-trade-r2.txt`。
