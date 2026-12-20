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

## hx90 Shift 点击玩家形成攻击、装备木剑与伤害事件 r25（2026-12-10）

用 `/tmp/zircon-m07-pk-r25`（`System.db` canonical、`Users.db` 取自 r21 快照）启动唯一 loopback ServerCore；普通 `QaDecA`（`402,344`）与 `QaDecB`（`402,345`）legacy EI UI、`Xvfb :240/:241`，`strace` 记录本目录数据库、仅监听 `127.0.0.1:17000/17001`。

前置：A 普通 `Ctrl+H` 四次把攻击模式切到 `Attack: All`（系统聊天显示该文案，四次 `ChangeAttackMode` 回包）。A 打开背包右键 `木剑` 后右下角 `DC 1-1 → 3-6`，确认武器即时装备（未出现 use 失败提示）。

攻击形成：悬停相邻的 `QaDecB` 后**按住 Shift + 左键**（此前的右键只寻路、无 Shift 左键只选中）。A 客户端连续收到 `S.ObjectAttack`，B 客户端收到对应 `ObjectStruck` 与 `HealthChanged`；B 血量由 `52/52` 依次降到 `48/52`（未装备武器时几乎不破防）、装备后 `34/52`、`25/52`、约 `17/52`。B 未死亡（`ObjectDied/Dead` 为 0），伤害被城镇回复抵消，故死亡/复活（M03）仍 `BLOCKED`。

边界：该出生格并未阻止玩家伤害（伤害事件真实发生），因此“安全区拒绝 PK”仍未取得证据——需要先找到一个真正带 safe-zone 标记的格子再复测；红名/灰名与 PK 值变化未在 UI 上取得可读证据（名字颜色目视不稳定），守卫反应未测。

结论：M07 新增窄范围 `PASS 1`——“相邻玩家攻击请求可形成并产生伤害事件”，同时记录“武器右键装备即时生效（DC 1-1→3-6）”作为装备链证据。安全区禁 PK、五模式伤害/拒绝矩阵、红灰名与 PK 值、守卫与死亡惩罚仍未验收。未使用 GM、协议注入或人工改库；运行后 `System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 为 `0a5f90e0…9a53276a`；服务、双客户端、Xvfb 与端口清理，双端退出码 0（A 的 YES 位于 `(422,283)`、B 为 `(402,283)`）。

证据：`/tmp/qa-m07-pk-r25-a-equipped.png`（DC 3-6）、`/tmp/qa-m07-pk-r25-b-hp.png`（48/52）、`/tmp/qa-m07-pk-r25-b-hp3.png`（34/52）、`/tmp/qa-m07-pk-r25-b-hp4.png`（约 17/52）、`/tmp/qa-m07-pk-r25-a-hover-crop.png`（悬停 `QaDecB` 名字）、`/tmp/qa-m07-pk-r25-client-A.log`、`/tmp/qa-m07-pk-r25-client-B.log`、`/tmp/qa-m07-pk-r25-server.strace`、`/tmp/qa-m07-pk-r25-hashes.txt`。

## hx90 攻击卫士的反击伤害观察 r33（2026-12-10）

用 `/tmp/zircon-m03-death-r33`（`System.db` canonical、`Users.db` 取自 r32 快照）启动唯一 loopback ServerCore；普通 `QaDecB`（`402,345`）、legacy EI UI、`Xvfb :251`、`strace` 记录本目录数据库、仅监听 `127.0.0.1:17000/17001`。

B 走近常驻 `卫士`（`406,343` 一带）后 Shift+左键攻击。一次交战后客户端血量从 `52/52` 掉到 `23/52`（约 29 点伤害，`HealthChanged` 连续回包），此后继续攻击与八方向扫射只看到 B 自身的回血（`24→25→27`），未再被卫士命中，最终未死亡。

结论：M07 新增“卫士可对普通玩家造成大额反击伤害（约 29 点）”的直接观察；但攻击卫士的后续命中不稳定、死亡未发生，安全区/红名/守卫持续仇恨与死亡惩罚仍未验收，计数不变。未使用 GM、协议注入或人工改库；`System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 未变（`1a5cb874…2082029`）；服务、客户端、Xvfb 与端口清理，`Alt+Q`/YES `(406,286)` 退出码 0。

证据：`/tmp/qa-m03-death-r33-b-hp.png`（23/52）、`/tmp/qa-m03-death-r33-b-hp3.png`（25/52）、`/tmp/qa-m03-death-r33-b-view.png`、`/tmp/qa-m03-death-r33-client-B.log`（`HealthChanged` 序列）、`/tmp/qa-m03-death-r33-server.strace`、`/tmp/qa-m03-death-r33-hashes.txt`。

## hx90 卫士反击的再次触发尝试 r34（2026-12-10）

`/tmp/zircon-m03-death-r34`（`System.db` canonical、`Users.db` 取自 r33，登录后 B 仍为满血 52）唯一 loopback ServerCore、普通 `QaDecB`、legacy EI UI、`Xvfb :252`。B 由 `(402,345)` 走到 `(404,344)` 再 `Right` 到 `(405,344)`，对 `卫士(406,343)` 方向做 6 次间隔 2.5 秒的 Shift+左键攻击：客户端仅 2–3 条 `HealthChanged`，无 29 点级掉血，也无 `Dead/ObjectDied`。

结论：卫士反击未按同一节奏再次触发，无法据此确认反击冷却/仇恨规则；M07 计数不变。两轮合计只能记录“曾观察到一次约 29 点反击”，不把“持续仇恨”写入验收。未使用 GM、协议注入或人工改库；`System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 未变（`1a5cb874…2082029`）；服务、客户端、Xvfb 与端口清理，`Alt+Q`/YES `(406,286)` 退出码 0。

证据：`/tmp/qa-m03-death-r34-b-pos.png`、`/tmp/qa-m03-death-r34-b-state.png`、`/tmp/qa-m03-death-r34-client-B.log`、`/tmp/qa-m03-death-r34-server.strace`、`/tmp/qa-m03-death-r34-hashes.txt`。

## 2026-12-20 continuous route handoff

- No new PK or red-name interaction was run after M06. Existing evidence remains authoritative: five-mode UI rotation and narrow player/guard combat observations, while safety-zone rejection, full matrix, gray/red name, guard pursuit, and death penalty remain unclosed.
- No new M07 result is claimed. Continuing to M08.
