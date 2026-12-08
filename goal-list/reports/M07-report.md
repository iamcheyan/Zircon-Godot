# M07 hx90 野外 PK、攻击模式与红名验收记录

## 当前结果（2026-12-09）

M07 本轮完成五种攻击模式 UI/服务端回显复核，并完成安全区 T-01 的普通移动前置复测；整体保持 `BLOCKED`。

QaDecA/C 普通账号在同一专用隔离 ServerCore、同一比奇县地图 0 内持续连接。两端进入坐标为 A `(311,297)`、C `(456,400)`。C 只用普通方向键左/上移动：连续连接轮次从 `(456,400)` 到 `(400,345)`，客户端持续收到 `ObjectMove`；随后再发送 80 组同方向按键，坐标仍为 `(400,345)`，表明普通路径在当前地形或动态阻挡处停止。未发送玩家攻击，没有伤害、灰名、红名或 PK 值结果。

因此安全区禁 PK、五种攻击模式下实际伤害/拒绝、灰名/红名、守卫追杀、死亡掉落与 PK 值衰减均未验收。移动证据证明普通输入和同服位置变化有效，但未满足相距约 1 格的攻击前置；未使用 GM，未修改数据库，未登记 BUG。

## 运行边界

- ServerCore 与 QaDecA/C 均运行在 `/tmp/zircon-m00-isolated.VguFtc` 专用隔离副本，ServerCore 仅监听 127.0.0.1:17000/17001。
- 连续连接轮次同时保持两个普通客户端在线；结束后 7000/3000/17000/17001 均无监听，无 QA Godot/ServerCore 残留。
- 运行日志和截图均来自本轮普通 UI/方向键操作；未使用 GM、协议注入或数据库改造。
## hx90 安全区普通移动前置复测（2026-12-09）

本轮先后进行了 r4/r5/r6 的单轮方向键复测，以及一轮不重启 ServerCore 的连续连接复测。r4 中 A `(311,297)→(320,305)`、C `(456,400)→(436,380)`；r5 中 A 保持 `(311,297)`、C `(456,400)→(416,360)`。r6 因每轮重启服务，角色重新回到初始坐标，截图确认 C 仍只能从 `(456,400)` 到 `(416,360)`，不作为跨重启持久化移动证据。

连续连接轮次保持 QaDecA/C 和同一 ServerCore 在线：C 先发送 80 组左/上方向键到 `(400,345)`，再发送 80 组同方向按键后仍为 `(400,345)`；A 始终为 `(311,297)`。该轮日志有大量 `ObjectMove`，说明普通方向键请求被处理，但 C 在地形或动态阻挡处无法继续靠近。两点差值为 `(89,48)`，Chebyshev 距离 89，未达到近身攻击前置；没有切换攻击模式、选中玩家或发动攻击。

证据：`/tmp/qa-isolated-m07-safe-r4-A-before.png`、`/tmp/qa-isolated-m07-safe-r4-A-after20.png`、`/tmp/qa-isolated-m07-safe-r4-C-before.png`、`/tmp/qa-isolated-m07-safe-r4-C-after20.png`、`/tmp/qa-isolated-m07-safe-r5-C-before.png`、`/tmp/qa-isolated-m07-safe-r5-C-after40.png`、`/tmp/qa-isolated-m07-safe-r6-C-before.png`、`/tmp/qa-isolated-m07-safe-r6-C-after40.png`、`/tmp/qa-isolated-m07-safe-live-A-start.png`、`/tmp/qa-isolated-m07-safe-live-C-start.png`、`/tmp/qa-isolated-m07-safe-live-A-after80.png`、`/tmp/qa-isolated-m07-safe-live-C-after80.png`、`/tmp/qa-isolated-m07-safe-live-A-after160.png`、`/tmp/qa-isolated-m07-safe-live-C-after160.png`；日志 `client-m07-safe-live-A.log`、`client-m07-safe-live-C.log`、`server-m07-safe-live.log`。

## 运行边界

- ServerCore `3914679`，QaDecA/B `3915425/3918268`，仅 loopback 7000/3000。
- 客户端 A 日志含 `ChangeAttackMode`；B 普通移动日志含 `ObjectMove`。
- 本轮结束后 A/B/ServerCore 均正常退出，端口释放。
## hx90 五种攻击模式 UI 与回显轮换（2026-12-09）

QaDecA 普通账号在专用隔离副本进入比奇县后，连续五次按 `Ctrl+H`。每次均产生 `ChangeAttackMode` 出站及服务端回显；系统聊天依次显示 `Attack: Group`、`Attack: Guild`、`Attack: War, Red, Brown`、`Attack: All`、`Attack: Peaceful`。首张截图未见此前模式提示，第五次回到和平模式，恢复初始状态。五种模式轮换及 UI/回显子项记 `PASS`；没有攻击玩家或怪物，不能据此声称伤害、队伍/行会过滤、灰红名或 PK 行为矩阵通过，M07 仍 `BLOCKED`。

证据：`/tmp/qa-isolated-m07-mode-cycle-r1-before.png`、`/tmp/qa-isolated-m07-mode-cycle-r1-step1.png` 至 `step5.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m07-mode-cycle-r1.log`；`LibraryCore/Enum.cs:20-30`；ServerCore/client 已停止，17000/17001 已释放。
## hx90 安全区双端攻击距离前置复核（2026-12-09）

专用隔离副本同时登录 QaDecA 与 QaDecC 普通账号，客户端日志确认两者均加载比奇县地图 0，进入坐标分别为 `(311,297)` 与 `(456,400)`，Chebyshev 距离 145 格。两端均在安全区地图，但未进行长距离移动、未建立近身攻击目标，也未发送玩家攻击；角色状态和攻击模式保持初始值。该轮只确认安全区攻击矩阵的双端距离前置仍未满足，不新增行为 PASS/EXPECTED_REJECT，M07 保持 BLOCKED。

证据：`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m07-safe-A-r2.log`、`client-m07-safe-C-r2.log`、`server-m07-safe-pk-r2.log`；两客户端与 ServerCore 已停止，17000/17001 已释放。
