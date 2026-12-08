# M07 hx90 野外 PK、攻击模式与红名验收记录

## 当前结果（2026-12-06）

M07 本轮只做安全区 T-01 前置预检，整体保持 `BLOCKED`。

QaDecA/B 使用同一 loopback ServerCore、普通角色进入比奇县。A 的攻击模式切换快捷键 `Ctrl+H` 成功产生 `ChangeAttackMode` 入队；本轮随后把模式循环回初始状态，避免留下设置副作用。

A 初始位置为比奇县 `(477,410)`，B 初始位置为 `(405,370)`，两者不相邻。B 通过普通方向键移动产生多次 `ObjectMove`，但客户端日志没有可独立确认的最终坐标，无法证明已进入相邻且互相朝向的有效玩家攻击位置。没有发送有效玩家攻击，没有伤害、灰名、红名或 PK 值结论。

因此安全区禁 PK、五种攻击模式矩阵、灰名/红名、守卫追杀、死亡掉落与 PK 值衰减均未验收；未使用 GM，未修改数据库，未登记 BUG。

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
