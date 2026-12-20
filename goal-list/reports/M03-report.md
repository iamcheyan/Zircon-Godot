# M03 hx90 战斗与经验验收记录

## 当前结果（2026-12-10）

| 用例 | 结果 | 证据 |
|---|---|---|
| T-01 新手野外普攻、击杀与经验增长 | **PASS（多轮）** | 既有 QaDecA/Pig 及本轮 QaDecB/Chicken 普通 PvE 闭环均有隔离直接证据。 |
| T-02 技能学习与等级门槛 | 未测 / 前置待满足 | 缺少适配技能书或达到职业学习等级的条件。 |
| T-03 技能施放、熟练度与蓝耗拒绝 | 未测 / 前置待满足 | 尚无可验证的已学技能与对应施放条件。 |
| T-04 道士召唤闭环 | 未测 / 前置待满足 | 需要道士技能、护身符与毒药等前置。 |
| T-05 怪物 AI 与 Buff | 未测 / 前置待满足 | 当前 QA 角色尚未进入可安全验证野外怪物 AI 的路线。 |
| T-06 死亡与复活 | 未测 / 前置待满足 | 尚未进入可按目标卡执行死亡/复活的野外流程。 |

## 本轮边界

- 仅操作普通 QA 角色 QaDecB；未使用 GM、其他账号或管理命令。
- 本轮 PASS 是击杀与经验增长；角色此前升至 Lv.2 属历史记录，不计为本轮升级证据。
- 未读取或写入数据库；原始客户端日志未公开。
- M03 整体仍为 `IN_PROGRESS`，不得把 T-02 至 T-06 记为通过。
## hx90 QaDecA 普攻复测（2026-12-06）

QaDecA 普通 UI 选中鸡 `ObjectID=189` 后连续普通攻击。日志记录目标选择、`C.Attack` / `ObjectAttack`、受击与攻击音效、`GainedExperience` 及 `ChickenDie`；经验从攻击前 `29.35%` 增至 `35.68%`，HP 在攻击期间为 `65/66`，随后恢复 `66/66`。这是 T-01 的独立当前角色复测佐证；未覆盖三职业技能学习/施放、道士闭环或死亡复活。

仅操作 QaDecA；未使用 GM 命令、未读取或修改数据库。
## hx90 QaDecA 技能书与施放前置复测（2026-12-07）

QaDecA 普通 legacy UI 按 `E` 打开技能书。客户端日志记录 `S.StartGame: Magics=0, 前3个Set1=[]`、`加载已有技能 0 个; 已绑定: 0`，火系页 `entries=0`；直接截图确认技能书可见但没有已学技能条目，地图/HUD 仍可见。技能书保持打开时按 `F1`，直接截图和日志均未出现技能施放、技能特效或 `ObjectSpell`。该轮为 T-02/T-03 的前置阻塞证据：普通 UI 入口可达，但当前角色没有可学习/可绑定技能，不能进行施放、熟练度或蓝耗拒绝验收。

证据：`/tmp/qa-r22-a-magic.png`、`/tmp/qa-r22-a-f1.png`、客户端 `client-A.log`（`Magics=0`、`Set1=[]`、`已有技能 0 个/已绑定 0 个`）；ServerCore `1382400`、QaDecA `1383137`，7000/3000 已释放。仅使用普通账号，未使用 GM，未读写数据库。
## hx90 QaDecA 比奇安全区 AI 观察边界（2026-12-08）

QaDecA 登录比奇县后静止观察约 20 秒。客户端日志只有附近猪、牛、卫士的生成/首帧事件，没有 `ObjectAttack`、受击、伤害、死亡或 `GainedExperience`；直接截图显示世界与 HUD 正常，无可见战斗/伤害状态。该结果仅记录安全区静止观察未发生主动攻击，不能外推野外怪物 AI、Buff 或仇恨逻辑，T-05 仍未验收。

证据：`/tmp/qa-r29-a-safezone-wait.png`、客户端 `client-A.log`；ServerCore `1540344`、QaDecA `1542175`，7000/3000 已释放。仅使用普通账号，未使用 GM，未读写数据库。
## hx90 专用隔离副本普攻点击未形成攻击闭环（2026-12-08）

在 `/tmp/zircon-m00-isolated.VguFtc` 同一可丢弃副本与唯一 loopback ServerCore 上，QaDecA 普通角色登录后首帧显示三只鸡（对象日志 `ObjectID=154/187/156`，其中一只 cell=`(463,397)`）。按独立截图定位的鸡精灵屏幕点 `(642,349)` 点击一次；5 秒观察没有 `Combat`、`C.Attack`、`ObjectAttack`、`GainedExperience` 或 `ChickenDie`，也没有可证明的目标选择日志。该轮只证明当前隔离角色/点击位置未形成攻击请求，不新增 T-01 PASS，不判客户端或服务器 BUG；未使用 GM、未刷怪、未修改数据库。

证据：`/tmp/qa-isolated-m03-combat-before.png`、`/tmp/qa-isolated-m03-combat-after.png`；`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-combat.log`；ServerCore 临时端口 17000/17001 已释放。
## hx90 专用隔离副本正确坐标普攻击杀闭环（2026-12-08）

重新按 `MapView.CellToScreen` 独立核对对象基线后，使用目标猪 `ObjectID=179` 的正确可见屏幕坐标执行一次普通左键。QaDecA 日志记录 `[Combat] 选中目标: 猪 ObjectID=179`、连续 `C.Attack` 和 `ObjectAttack/CombatTime`；随后收到 `ObjectStruck`、`HealthChanged`、`ObjectDied`、`GainedExperience`，播放 `PigStruck`/`PigDie`，经验显示由 `0.00%` 增长到 `17.25%`。该轮在真正隔离临时副本上形成 T-01 普攻、受击、击杀、经验闭环，计入一个独立 PASS；不扩展到技能学习/施放、道士召唤、野外 AI 或死亡复活。

证据：`/tmp/qa-isolated-m03-corrected-before.png`、`/tmp/qa-isolated-m03-corrected-after.png`；`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m03-corrected.log`；ServerCore 127.0.0.1:17000/17001 已释放。仅使用 QaDecA 普通账号，未使用 GM、未刷怪、未修改数据库。
## hx90 专用隔离副本怪物反击边界（2026-12-08）

同一校准坐标普攻击杀轮的客户端日志还记录猪 `ObjectID=179` 发起 `PigAttack`/`ObjectAttack`；QaDecA 随后收到 `ObjectStruck`、`HealthChanged` 与 `DataObjectHealthMana`，生命值从 `52/52` 降至 `50/52`。这证明普通 PvE 交战中怪物反击和玩家受伤回包可达，但没有覆盖野外待机仇恨、不同地图 AI、Buff 或死亡复活；T-05 仍未验收，不新增 PASS 或 BUG。

证据：`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m03-corrected.log`（`PigAttack`、`HealthChanged`、HP `50/52`）。
## hx90 专用隔离副本死亡前置复测未达成（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 使用普通 QaDecA 启动唯一 loopback ServerCore。客户端日志列出猪 `ObjectID=151 Cell=(303,310)`，玩家进入位置为 `(311,297)`；按 `MapView.CellToScreen` 规则核对目标后，尝试仅用普通方向键走近猪。截图仍显示 HUD 坐标 `[311,297]`，客户端没有玩家移动回包，日志仅出现周期性 `DataObjectLocation`/`ObjectMove` 与 `ObjectTurn`，没有 `C.Attack`、`ObjectAttack`、`HealthChanged`、`ObjectDied`、`Dead` 或 `ObjectRevive`。

本轮没有发动攻击、没有让角色死亡，也没有调用回城复活；因此不新增死亡/复活 PASS、EXPECTED_REJECT 或 BUG。既有猪反击与玩家 HP `52→50` 仍只证明交战反击边界，M03 T-05/T-06 继续未验收。未使用 GM、未刷怪、未修改资产或数据库。

证据：`/tmp/qa-isolated-m03-death-live-before.png`、`/tmp/qa-isolated-m03-death-live-near-pig.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m03-death-live-A.log`、`server-m03-death-live.log`；停止后 7000/3000/17000/17001 均无监听，无 QA Godot/ServerCore 残留。
## hx90 专用隔离副本普通攻击死亡前置复测仍未形成战斗事件（2026-12-09）

在独立 `Xvfb :106` 上启动唯一 loopback ServerCore 与普通 QaDecA。客户端显示玩家 `(311,297)`、猪 `ObjectID=294 Cell=(294,285)`、HP `52/52`。独立截图确认猪在视口下方可见；第一次误将根屏幕坐标传给窗口相对点击，第二次修正为窗口相对 `(195,391)` 后再次普通左键。两次观察各 8 秒，客户端/服务端均无 `C.Attack`、`ObjectAttack`、`ObjectStruck`、`HealthChanged`、`ObjectDied`、`ObjectRevive` 或经验事件。

本轮没有发动攻击、没有死亡/复活，也没有写资产或数据库；System.db 保持 `511595c3…dda865`，Users.db 为一次性隔离登录写入（结束 `8f866d3f…c34ee67`）。ServerCore、客户端、Xvfb 和 17000/17001 已清理。第一次坐标误用不作为产品结论；第二次修正后仍未形成可归因战斗，M03 死亡/复活继续 BLOCKED，不新增 PASS/EXPECTED_REJECT/BUG。证据：`/tmp/qa-m03-death-retry-before2.png`、`/tmp/qa-m03-death-retry-corrected.png`、`client-m03-death-retry.log`、`server-m03-death-retry.log`。
## hx90 专用隔离副本死亡/复活前置复核 r1（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，以普通 `QaDecA`、独立 `XDG_DATA_HOME=/tmp/qa-m03-death-r1-data` 和 `Xvfb :146` 进入默认 legacy UI。客户端日志确认从隔离 `client-root/Data/System.db` 加载，`StartGame=Success`，角色进入地图 1 `(316,299)`，HP `52/52`。

本轮附近唯一怪物为鸡 `ObjectID=132 Cell=(300,300)`，距角色约 16 格，处于当前普通可归因点击范围之外。按正常地图点击尝试选择/攻击，没有产生目标选择、`C.Attack`、`ObjectAttack`、`ObjectStruck`、`HealthChanged`、`DataObjectHealthMana`、`ObjectDied`、`Dead`、`ObjectRevive` 或 `GainedExperience`。截图中无法可靠辨认鸡精灵，也没有执行隐藏移动、协议注入、GM 命令或数据库修改。

本轮未进入死亡态，因此不执行回城复活或重生丹原地复活，不新增死亡/复活 PASS、EXPECTED_REJECT 或 BUG。M03 T-06 继续 `BLOCKED`；此前校准普攻击杀轮中的猪反击和 HP `52→50` 仅证明交战受击边界，不能替代 HP 归零和复活证据。证据：`/tmp/qa-m03-death-r1-before.png`、`/tmp/qa-m03-death-r1-target.png`、`/tmp/qa-m03-death-r1-combat.png`、`/tmp/qa-m03-death-r1-run.txt`、`/tmp/qa-m03-death-r1-server.log`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m03-death-r1.log`。运行后 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` SHA-256 为 `464bc1af0a407f8312d613de581f0dcbf778decde674b78ad44dcf6fc38eabc7`；17000/17001、ServerCore、GodotClient 和 Xvfb 均已释放。
## hx90 专用隔离副本安全区静止怪物 AI 观察边界 r2（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，`strace` 记录隔离 `Database/System.db`/`Users.db`。普通 QaDecA 使用默认 EI UI、独立 `Xvfb :150`、独立 `XDG_DATA_HOME` 和临时资源根登录；`Admin=False`、`StartGame=Success`，地图 `1→0`，位置 `(316,299)`，`MapView 800x800`，资源缺失为 0。附近下发四个怪物：鸡 `ObjectID=129/130 Cell=(300,300)`，猪 `ObjectID=145 Cell=(300,300)`、`ObjectID=151 Cell=(303,310)`。

保存基线后保持客户端完全静止 20 秒，不按键、不移动、不攻击、不使用物品。事件差分没有 `ObjectAttack`、`ObjectStruck`、`HealthChanged`、`DataObjectHealthMana`、`ObjectDied`、`GainedExperience`、Buff/毒、死亡或复活事件；日志尾部只有环境 `ObjectTurn`、Ping/PingResponse/DayChanged。20 秒截图仍为正常世界/HUD，无攻击、伤害、死亡画面或复活提示；坐标可读约 `[316,293]`，精确 HP 不可读。

结论：本轮只证明比奇安全区静止观察未触发主动战斗，不能证明野外地图 AI、多怪仇恨、Buff 到期或死亡/复活。M03 T-05/T-06 继续 `BLOCKED`，不新增 PASS、EXPECTED_REJECT 或 BUG。未使用 GM、协议注入、资产操作或人工改库；结束 `System.db` SHA-256 为 `511595c3…dda865`，`Users.db` SHA-256 为 `18d4a1cb…ad21d`，服务、客户端、Xvfb 与目标端口已清理。
证据：`/tmp/qa-m03-safezone-observe-r2-run.txt`、`/tmp/qa-m03-safezone-observe-r2-server.strace`、`/tmp/qa-m03-safezone-observe-r2-server.log`、`/tmp/qa-m03-safezone-observe-r2-server-cwd.txt`、`/tmp/qa-m03-safezone-observe-r2-db-paths.txt`、`/tmp/qa-m03-safezone-observe-r2-screens/before.png`、`after-20s.png`、`/tmp/qa-m03-safezone-observe-r2-events-before.txt`、`events-after.txt`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m03-safezone-observe-r2.log`。
## hx90 专用隔离副本普通怪物点击复测仍未形成攻击闭环 r1（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`；strace 直接记录隔离 `Database/System.db`/`Database/Users.db`。普通 QaDecB 使用默认 legacy EI UI、独立 `Xvfb :168`、独立 `XDG_DATA_HOME=/tmp/qa-m03-combat-r1-data` 和临时资源根登录；`StartGame=Success`，玩家 `(444,402)`，附近猪为 `ObjectID=207 Cell=(440,406)`，`MapView` 首帧资源缺失为 0。

第一次把地图 cell `(440,406)` 误作窗口相对坐标点击，4 秒内没有目标或战斗事件。随后按 `MapView.CellToScreen` 公式，用当前 800×600 视口、中心 `(444,402)` 和对象基线点约 `(184,410)` 执行一次普通左键；客户端记录 `[Combat] 选中目标: 猪 ObjectID=207`，但没有 `C.Attack`、`ObjectAttack`、`ObjectStruck`、`HealthChanged`、`ObjectDied` 或 `GainedExperience`。后续 6 次普通左键仍只重复目标选择并产生 `AutoPathChanged`，未形成攻击请求；截图最终显示 NPC 对话覆盖层。该轮不能判战斗失败或产品 BUG，未使用 GM、协议注入、自动审计参数、刷怪或人工改库。

本轮未进入死亡/复活态，未新增 T-01 PASS；既有 QaDecA 校准普攻击杀轮的普通 PvE 闭环仍有效，T-02 至 T-06 的未验收边界不变。运行后隔离 `System.db` SHA-256 仍为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`；`Users.db` 前后 hash 为 `89f268b3…bed542` / `c734850b…3b1e6`，仅记录一次性登录/运行时写入。ServerCore、客户端、Xvfb 和 17000/17001 均已清理。

证据：`/tmp/qa-m03-combat-r1-before.png`、`/tmp/qa-m03-combat-r1-after-click.png`、`/tmp/qa-m03-combat-r1-after-correct-click.png`、`/tmp/qa-m03-combat-r1-after-attacks.png`、`/tmp/qa-m03-combat-r1-final.png`、`/tmp/qa-m03-combat-r1-server.strace`、`/tmp/qa-m03-combat-r1-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m03-combat-r1-hash-before.txt`、`/tmp/qa-m03-combat-r1-hash-after.txt`。
## hx90 QaDecB 专用隔离副本普通鸡目标与攻击闭环复测 r2（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`；strace 直接记录隔离 `Database/System.db`、`Database/Users.db`，普通 QaDecB（`Admin=False`）使用默认 legacy EI UI、独立 `Xvfb :178` 和 `XDG_DATA_HOME=/tmp/qa-m03-combat-r2-data` 登录。客户端 `StartGame=Success`，地图 `0` 首帧中心/玩家约 `(433,386)`，资源诊断 missing libraries/textures 为 0。

服务端/客户端下发两只鸡：`ObjectID=156 Cell=(431,398)`、`ObjectID=155 Cell=(442,396)`。第一次屏幕估点未形成事件；按独立 `MapView.CellToScreen(cellX, cellY, true)` 几何重新计算对象基线，使用窗口内 `(280,410)` 普通左键命中鸡 `ObjectID=156`，客户端记录 `[Combat] 选中目标: 鸡 ObjectID=156`。未使用 GM、自动审计参数、协议注入、刷怪或人工改库。

点击后由普通目标追击/近战流程产生多次 `C.Attack`（`magic=None`、方向 Down）与 `ObjectAttack`；客户端收到 `ObjectStruck`、`HealthChanged`、`DataObjectHealthMana`，玩家 HP 从 `52/52` 降至 `50/52` 后恢复。最终收到 `ObjectDied`、`GainedExperience`，播放 `ChickenDie`，经验从 `0.00%` 增至 `12.65%`。这证明本轮普通目标选择、攻击、受击、怪物死亡和经验增长闭环；不外推技能学习/施放、道士召唤、野外待机 AI、Buff 或死亡复活。

正常 `Alt+Q`/YES 退出，客户端监督进程退出码 0；结束 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` 为 `e715b64b9eb02fbe7ef3a239728879b7fe74faa7dc2fbbb0bda218dee913e03f`。ServerCore、Godot、Xvfb 与 `17000/17001` 均清理。

证据：`/tmp/qa-m03-combat-r2-before.png`、`/tmp/qa-m03-combat-r2-after-down8.png`、`/tmp/qa-m03-combat-r2-target-click.png`、`/tmp/qa-m03-combat-r2-target-click-corrected.png`、`/tmp/qa-m03-combat-r2-after-approach.png`、`/tmp/qa-m03-combat-r2-after-combat.png`、`/tmp/qa-m03-combat-r2-exit-confirm.png`、`/tmp/qa-m03-combat-r2-server.strace`、`/tmp/qa-m03-combat-r2-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m03-combat-r2-db-hashes.txt`。
## hx90 QaDecB 普通死亡/复活前置与自然 AI 观察复测 r2（2026-12-10）

目标卡 T-06 要求普通怪物将角色 HP 降至 0，观察死亡锁定，再验证回城复活和重生丹原地复活。只读隔离 `MonsterInfo` 显示普通鸡 Health=7/MaxDC=1、猪 Health=15/MaxDC=2、牛 Health=25/MinDC=1/MaxDC=4，攻击间隔均为 3000ms；普通 QaDecB Lv1 初始 HP 为 `52/52`。`PlayerObject` 源码的死亡路径在 `CurrentHP <= 0` 时置 `Dead=true`，`TownRevive()` 回城并恢复 HP/MP，故静态数据不否定自然死亡，但必须先由普通操作形成接战。

在唯一隔离 ServerCore（CWD `/tmp/zircon-m00-isolated.VguFtc`，仅监听 `127.0.0.1:17000/17001`）上使用普通 QaDecB、默认 legacy UI、独立 `Xvfb :184` 与 `XDG_DATA_HOME=/tmp/qa-m03-death-r2-data` 登录；`Admin=False`、`StartGame=Success`，玩家位置 `(428,399)`、HP `52/52`。本轮附近下发三头牛：`ObjectID=166 Cell=(416,384)`、`201 Cell=(418,406)`、`197 Cell=(440,406)`。未使用 GM、刷怪、协议注入、自动审计参数或人工改库。

保存基线后完全静止观察 30 秒；客户端没有 `ObjectAttack`、`ObjectStruck`、`HealthChanged`、`DataObjectHealthMana`、`ObjectDied`、`ObjectRevive`、`Dead` 或 `GainedExperience`。当前普通视口/输入条件没有形成可归因接战，HP 未归零，未执行回城复活或重生丹复活。

结论：M03 T-06 继续 `BLOCKED`，不新增 PASS、EXPECTED_REJECT 或 BUG；本轮只补充普通死亡前置与静止 AI 观察边界，不外推野外主动 AI 或复活功能。结束后 ServerCore、客户端、Xvfb、`17000/17001` 均清理。证据：`/tmp/qa-m03-death-r2-screens/before.png`、`/tmp/qa-m03-death-r2-screens/after-30s.png`、`/tmp/qa-m03-death-r2-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m03-death-r2-server.strace`、`/tmp/qa-m03-death-r2-db-hashes.txt`。

## hx90 玩家攻击致死尝试与攻击事件不一致 r27（2026-12-10）

用 `/tmp/zircon-m03-death-r27`（`System.db` canonical、`Users.db` 取自 r25 退出快照，A 已装备木剑、`DC 3-6`）启动唯一 loopback ServerCore；普通 `QaDecA`（`402,344`）与 `QaDecB`（`402,345`）legacy EI UI、`Xvfb :244/:245`。

两端重新登录后位置仍相邻（光标格读回 `402,344`/`402,345`），A 右下角 `DC 3-6`。A `Ctrl+H`×4 后按住 Shift + 左键对 B 方向持续攻击：A 日志累计 `ObjectAttack` 37 条，但 B 端只收到 1 条 `ObjectStruck`，`ObjectDied/Dead` 为 0，B 未死亡；B 血量 tooltip 读数在 `5/52`、`11/52`、`75/52` 等之间跳动，像素级 OCR 不稳定，不能作为权威血量。

该结果与 r25（同样站位与装备，B 收到与攻击数相当的 `ObjectStruck` 并掉血）不一致，说明攻击命中/方向或目标判定存在未定位的状态差异（可能是登录后攻击模式初值、朝向或目标选择）。未形成死亡，复活链（`Revived`/复活计时/经验惩罚）仍 `BLOCKED`。

结论：M03 T-06 继续 `BLOCKED`，不新增计数、不判 BUG（现象尚不可归因）。未使用 GM、协议注入或人工改库；运行后 `System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 为 `0695e7bf…cfccc1`；服务、双客户端、Xvfb 与端口清理，双端以 `Alt+Q` + YES `(406,286)` 正常退出。

证据：`/tmp/qa-m03-death-r27-a-pos2.png`、`/tmp/qa-m03-death-r27-b-hp2.png`、`/tmp/qa-m03-death-r27-client-A.log`（37 条 `ObjectAttack`）、`/tmp/qa-m03-death-r27-client-B.log`（1 条 `ObjectStruck`）、`/tmp/qa-m03-death-r27-server.strace`、`/tmp/qa-m03-death-r27-hashes.txt`。

## hx90 普通击杀积累经验并升到 2 级 r32（2026-12-10）

用 `/tmp/zircon-m03-exp-r32`（`System.db` canonical、`Users.db` 取自 r27 快照）启动唯一 loopback ServerCore；普通 `QaDecA`（`402,344`、已装备木剑 `DC 3-6`）legacy EI UI、`Xvfb :250`，`strace` 记录本目录数据库、仅监听 `127.0.0.1:17000/17001`。

初始 `[ExpBarDiag] exp=0 max=100`。A 用方向键接近并 Shift+左键击杀城镇 `猪(401,349)`、`鸡(409,362)`、`鸡(413,362)`，随后沿重生点继续击杀两只 `鸡`（约 `419,369`/`420,370`）：客户端共收到 5 条 `GainedExperience`，经验条由 0 → 约 55% → 约 95% → 满。第 5 次击杀的回包序列为 `GainedExperience` → `LevelChanged` → `ObjectLeveled` → `StatsUpdate` → `DataObjectMaxHealthMana`，血量上限由 `52/52` 变为 `66/66`，包袱上限由 `51` 变为 `52`，右下 `DC` 仍 `3-6`（木剑 2-5 + Lv1-2 基础 1-1）。

结论：M03 新增窄范围 `PASS`——“普通游玩击杀获得经验并升到 2 级，客户端收到 `LevelChanged/ObjectLeveled` 且 HP/负重上限按 Lv2 增长”。死亡/复活仍 `BLOCKED`（r27 未致死）。未使用 GM、协议注入或人工改库；`System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 为 `1a5cb874…2082029`；服务、客户端、Xvfb 与端口清理，`Alt+Q`/YES `(406,286)` 退出码 0。

证据：`/tmp/qa-m03-exp-r32-a-expbar.png`（~55%）、`/tmp/qa-m03-exp-r32-a-expbar2.png`（~95%）、`/tmp/qa-m03-exp-r32-a-hp.png`（66/66）、`/tmp/qa-m03-exp-r32-a-char.png`（总重 52）、`/tmp/qa-m03-exp-r32-client-A.log`（5×`GainedExperience`、`LevelChanged`、`ObjectLeveled`）、`/tmp/qa-m03-exp-r32-server.strace`、`/tmp/qa-m03-exp-r32-hashes.txt`。

## hx90 卫士反击与死亡前置 r39（2026-12-10）

在 `/tmp/zircon-m03-death-r39` 使用独立数据库副本、普通 QaDecB 和 legacy UI 进行卫士交战。进程 CWD 与数据库打开路径均为本轮目录，服务仅监听 loopback 的 17000/17001。攻击后客户端日志出现 `HealthChanged`；血球截图的图像识别读数为 25/52，稍后为 46/52，读数未经独立人工核对。后续移动和接战尝试没有形成死亡或复活证据，T-06 仍为 `BLOCKED`，不新增计数或缺陷。

退出后客户端状态码 0，服务和显示器已停止，端口无监听；`System.db` SHA-256 为 `511595c3…dda865`，本轮 `Users.db` 为 `e1c7dc1d…64b99c9`。证据：`/tmp/qa-m03-death-r39-b-hover1.png`、`/tmp/qa-m03-death-r39-b-hp2.png`、`/tmp/qa-m03-death-r39-client-B.log`、`/tmp/qa-m03-death-r39-server.strace`、`/tmp/qa-m03-death-r39-hashes.txt`。

## hx90 野外死亡与注销重进 r40（2026-12-11）

普通 QaDecA 在比奇野外交战，日志记录稻草人攻击后角色 HP 从 `4/52` 降到 `0/52`。注销角色并重新进入后，客户端收到 `ObjectRevive`，随后截图显示位于 `(459,396)`，可用方向键移动。重进后客户端日志和血球提示显示 `0/0`，尚不能确认服务端实际血量；游戏内主动回城复活、死亡惩罚及该显示异常仍需验证。本轮不计完整死亡复活用例 PASS。

证据：`/tmp/qa-m06-loot-r40-client-A.log`、`/tmp/qa-m06-loot-r40-a-hp4.png`、`/tmp/qa-m06-loot-r40-a-revivedc.png`、`/tmp/qa-m06-loot-r40-a-revivedmove.png`、`/tmp/qa-m06-loot-r40-server.strace`、`/tmp/qa-m06-loot-r40-hashes.txt`。服务在本轮目录启动，trace 显示数据库副本路径；结束后服务、客户端及 Xvfb 已停止，端口无监听。未单独保存运行时 `/proc` CWD 核验证据，隔离核验记录不完整。

## hx90 死亡重进 HUD 0/0 源码线索（2026-12-11）

源码显示服务端先构造 `StartGame`，后对零血角色执行 `TownRevive`；客户端启动缓冲在首次进入后关闭，重登时尚未看到重新启用的路径。两者均可能影响重登状态，但目前没有包内容和服务端状态证据，不能确认 0/0 的唯一根因或实际复活血量。BUG-015 保持待复测。

证据：`/tmp/qa-m06-loot-r40-client-A.log`（`StartGame` → `ObjectRevive` → `HP=0/0`）、`/tmp/qa-m06-loot-r40-a-revivedc.png`、`/tmp/qa-m06-loot-r40-a-revivedmove.png`；源码 `ServerLibrary/Models/PlayerObject.cs:1113`、`:1124-1127`、`:1512-1533`、`GodotClient/Scripts/GameScene.cs:2594-2613`、`:5762-5790`。

## hx90 死亡注销重进 HUD 复现 r52（2026-12-11）

普通 QaDecA 在 `/tmp/zircon-revive-r52.7immCA` 野外交战，客户端记录 HP `5/52→0/52`；正常 Alt+X/YES 注销，重新进入同一角色后收到 `StartGame=Success`、`ObjectRevive` 和 `DataObjectHealthMana`，但 HUD 诊断为 `HP=0/0`、`MP=17/0`，截图血球提示识别为 `0/0`。BUG-015 在完整隔离核验下复现；服务端复活后实际血量、主动复活及唯一根因仍待验证。

运行前保存 CWD、loopback 监听和实际数据库打开路径；客户端退出码 0，服务、Xvfb 及端口清理。System.db `511595c3…dda865`、Users.db `dac3168e…7d7bbb96`。证据：`/tmp/qa-revive-r52-isolation.txt`、`/tmp/qa-revive-r52-client-A.log`、`/tmp/qa-revive-r52-hp.png`、`/tmp/qa-revive-r52-server.strace`、`/tmp/qa-revive-r52-hashes.txt`。

停服后另取 r52 `Users.db` 副本只读：QaDecA 保存字段为 `CurrentHP=0, CurrentMP=17, Location=(385,471)`（`/tmp/qa-revive-r52-readback.txt`）。服务器由监督器停止，无法证明该文件包含重进后的最终内存状态，因此这个读数不能判定服务端复活后血量。

## hx90 已保存死亡角色新进程重入 r57（2026-12-11）

以 r52 保存的 HP=0 副本复制到 `/tmp/zircon-revive-r57.aMo19n`；独立客户端进程进入后收到 `ObjectRevive`，客户端 HUD 日志为当前 HP 0、最大 HP 52。等待服务端周期保存后读取本轮数据库副本，QaDecA `CurrentHP=52, CurrentMP=17, Location=(457,397)`；证明保存状态已恢复满血，但客户端显示与其不一致。未记录包内容，不能确定唯一根因。

操作前保存 CWD、loopback 监听与数据库打开路径；客户端退出码 0、服务与端口清理。System.db `511595c3…dda865`，Users.db `12b8976e…7487626c`。证据：`/tmp/qa-revive-r57-isolation.txt`、`/tmp/qa-revive-r57-client-A.log`、`/tmp/qa-revive-r57-hp.png`、`/tmp/qa-revive-r57-readback.txt`、`/tmp/qa-revive-r57-server.strace`、`/tmp/qa-revive-r57-hashes.txt`。

## hx90 主动复活前置尝试 r64（2026-12-11）

从 r57 周期保存的存活角色副本启动普通角色，移动至卫士附近并尝试普通交战；日志显示角色 HP 最低 49/52，随后恢复至 52/52，未证明角色死亡。本轮不能验证主动复活或自动复活，不新增 PASS。收到的 `ObjectDied` 未确认属于玩家，不能当作玩家死亡证据。

源码静态检查：Godot 中 `SendTownRevive` 发送方法存在，未找到普通 UI 调用；服务端配置默认自动复活延迟 10 分钟。该静态线索不替代游戏内实测，也不改变 BUG-015 状态。实际 CWD、loopback 监听和数据库打开路径均已记录；客户端退出码 0，服务及端口清理。证据：`/tmp/qa-revive-r64-isolation.txt`、`/tmp/qa-revive-r64-client.log`、`/tmp/qa-revive-r64-attack.png`、`/tmp/qa-revive-r64-server.strace`、`/tmp/qa-revive-r64-hashes.txt`。

## hx90 野外死亡路线尝试 r65（2026-12-11）

从 r52 既有隔离备份另取副本，离线只读显示普通角色 HP 52、位置 `(412,435)`；进入后普通移动至截图所示 `(432,455)`，后续路线受阻，未到此前死亡点附近，也未证明玩家死亡。主动和自动复活未验证，不新增 PASS。

运行前记录实际 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务及端口清理。证据：`/tmp/qa-revive-r65-isolation.txt`、`/tmp/qa-revive-r65-east.png`、`/tmp/qa-revive-r65-client.log`、`/tmp/qa-revive-r65-server.strace`、`/tmp/qa-revive-r65-hashes.txt`。

## hx90 BUG-015 静态根因缩小 r104（2026-12-11）

只读源码追踪确认：`S.ObjectRevive` 只携带 `ObjectID`、`Location` 与 `Effect`，不含生命值；客户端 `GameScene.OnObjectRevive` 只恢复对象可见性/位置，不设置 `Health` 或 `_currentHP`。服务端 `TownRevive` 先 `SetHP(Stats[Stat.Health])`，随后由 `MapObject.ProcessHPMP` 以 `CurrentHP - DisplayHP` 的增量广播 `S.HealthChanged`，客户端 `OnHealthChanged` 以 `_player.Health += change` 累加并刷新 HUD。

因此复活后的客户端血量完全依赖增量包，且以客户端现有值为基准；当复活前的死亡/启动状态没有把客户端生命值置 0（或增量被重复应用）时，`+52` 会叠加到已有的 52 上，得到 r78 观察到的 HUD `104/52`。该静态链路解释了显示翻倍的机制，但没有包级抓取证明 r78 的具体重复点，也没有验证修复；BUG-015 保持 `OPEN`，根因层更新为“复活无绝对值包 + 增量叠加”。

本轮未启动服务、未改动运行数据；仅读取仓库源码。证据：`LibraryCore/Network/ServerPackets.cs`（`ObjectRevive`）、`GodotClient/Scripts/GameScene.cs`（`OnObjectRevive`/`OnHealthChanged`）、`ServerLibrary/Models/PlayerObject.cs`（`TownRevive`）、`ServerLibrary/Models/MapObject.cs`（`ProcessHPMP`）。

## hx90 主动复活路线未遇敌 r115（2026-12-11）

普通 QaDecA 在隔离副本购买并使用随机传送卷进入野外，落点附近仅有岩石与植被，最近敌对怪物 `钉耙猫` 在 `(202,484)` 视野外；短轮次内未发生受击，也未出现 `ObjectDied`。

由于未进入死亡状态，本轮未点击复活按钮、未核对 HUD 与保存血量，主动复活路径仍未验收；M03 计数不变。操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-revive-r115-isolation.txt`、`/tmp/qa-revive-r115-landed.png`、`/tmp/qa-revive-r115-client.log`、`/tmp/qa-revive-r115-server.strace`、`/tmp/qa-revive-r115-hashes.txt`。

## 2026-12-20 continuous route supplement

- The isolated route has real EI A/B/C sessions and an Admin setup channel, but no new attributable M03 combat or skill event was run after M02. Existing report evidence remains authoritative: ordinary kill/level narrow PASS, BUG-015 open for death/relogin HP display, and the stated three profession/skill/death blockers.
- No new BUG, skill pass, or death/revive result is claimed in this supplement. Proceeding to M04 with the prior M03 counts unchanged.
