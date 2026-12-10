# M02 hx90 物品、装备、仓库与掉落验收记录

## 当前结果（2026-12-09）

M02 保持 `BLOCKED`。当前普通 QaDec 角色没有进入完整物品生命周期所需的可交易物品和金币；本报告只归档资源边界，不把独立 PC 中文专项 `SaleAudit` 角色出售结果并入 QaDec 当前角色验收。

## 资源前置证据

公开 HX90 普通复测记录显示：QaDecB 背包只有一件绑定男性平民布衣，要求男性/等级 1，金币为 0，负重 11/52；绑定物品不可出售、交易或丢弃。由此无法通过普通 UI 进入商店购买/出售、装备限制、堆叠拆分、地面掉落、仓库存取或交易资产守恒链。此前“空背包”记录以本次有物品但绑定的复测为准。

独立 PC 中文专项出售复测使用另一个普通 `Admin=False` 合成角色 `SaleAudit`，木剑 `1→0`、金币 `5,000→5,025`，客户端回执和停服隔离库读回一致；该证据证明独立专项出售流程通过，不改变 QaDecA/B/C 当前角色资源门，也不替代 M02 的当前角色用例。

## 用例状态

| 用例 | 状态 | 边界 |
|---|---|---|
| T-01 装备穿脱、属性刷新与双端外观同步 | `BLOCKED` | 未取得可用于当前角色验收的普通装备与双端同屏绑定证据 |
| T-02 跨职业/等级/性别穿戴拒绝 | `BLOCKED` | 未取得三类可操作装备；未以 GM 或协议注入搭台 |
| T-03 整理、堆叠拆分、加锁、丢弃 | `BLOCKED` | 没有可堆叠药水或可丢弃普通物品 |
| T-04 地面掉落、归属保护与多人拾取 | `BLOCKED` | 没有可普通丢弃物品；未使用 GM 刷物或人工改库 |
| T-05 NPC 商店买卖与修理 | `BLOCKED` | 当前角色金币为 0，唯一物品绑定；未执行购买、出售或修理 |
| T-06 仓库存取与小退持久化 | `BLOCKED` | 没有可存入仓库的普通物品/金币 |
| T-07 腰带、自动喝药与掉落过滤 | `BLOCKED` | 没有药水或回城卷；M13/M12 的独立 UI 入口证据不替代 M02 资源实测 |

仓库中另有一次独立自动化 `GroundLootChecks` 通过记录，覆盖排序等价、堆叠、代表物品移除、标签缓存循环和大批量选择；它只证明测试项目覆盖的逻辑，不证明普通客户端实机地面掉落和多人拾取。

## 运行边界与证据

只使用普通账号和普通 UI；未使用 GM、管理员命令、协议注入、漏洞或 live 数据库。当前 QaDec 资源阻塞证据来自公开 HX90 复测报告 `reports/zircon/m02-items/2026-12-05-hx90-r01/README.md`；PC 专项出售证据来自公开 r02 报告 commit `c0d465e890f6`。M02 继续等待普通玩法获得可交易物品和启动金币后再执行写状态用例。
## hx90 QaDecA 木剑装备/卸下窄范围复测未形成可归因输入（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 以普通 QaDecA、唯一 loopback ServerCore（`127.0.0.1:17000/17001`）和独立 `Xvfb :110` 进入地图；服务端 CWD 为临时副本，客户端明确从临时 `client-root/Data/System.db` 加载。打开 legacy 背包后按截图校准的窗口相对坐标执行木剑双击，再截图观察角色窗。结果没有客户端 `ItemMove`/装备请求/`StatsUpdate` 或服务端装备回执；角色窗武器槽仍为空，攻击显示仍为 `1–1`，没有形成装备成功或卸下事件。结果截图对木剑格命中不够确定，不能把“木剑消失”解释为装备成功；操作前后隔离 Users.db hash 均为 `ae9cda4e…ca23e`，System.db 保持 `511595c3…dda865`。
## hx90 QaDecA 普通出售尝试 r1（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore；实际 CWD 为临时副本，仅监听 `127.0.0.1:17000/17001`，`strace` 直接记录隔离 `Database/System.db` 与 `Database/Users.db`。普通 `QaDecA`（`Admin=False`）使用默认 legacy EI UI、独立 `Xvfb :166`、独立 `XDG_DATA_HOME=/tmp/qa-m02-sale-r1-data` 登录，`StartGame=Success`；客户端从隔离 `client-root/Data/` 加载 System.db，首帧资源缺失为 0，登录位置 `(316,299)`。

本轮先用正常 `W` 打开背包并保存 800×600 窗口截图；背包可见，底部第 5 格存在疑似木剑图标，但实际窗口悬停未产生可读物品提示，不能单凭该截图把出售对象唯一绑定为木剑。随后只用普通窗口点击、方向键和世界点击尝试接近杂货商；HUD 坐标保持约 `(318,302)`，客户端没有新的可归因 `UserLocation`/`C.Move`，只有周期性 `DataObjectLocation`/`ObjectMove`。未收到 `ObjectNPC`/`NPCLegacy`/`NPCResponse`，未形成 `NPCSell`、`GoldUpdate`、`ItemsGained` 或 `ItemMove`。

结论：本轮普通登录、隔离运行路径和资源首帧成立；出售动作因窗口输入/移动路径未形成可归因 NPC 交互而 `BLOCKED`。不判出售功能失败、`EXPECTED_REJECT` 或 BUG，也不把 Users.db 的正常登录写入解释为资产变化。System.db hash 仍为 `511595c3…dda865`，Users.db 轮后 hash 为 `b076ec14…6a7d94`；停止后 ServerCore、客户端、Xvfb、17000/17001 均清理。

证据：`/tmp/qa-m02-sale-r1-before.png`、`/tmp/qa-m02-sale-r1-world.png`、`/tmp/qa-m02-sale-r1-inventory-window.png`、`/tmp/qa-m02-sale-r1-final.png`、`/tmp/qa-m02-sale-r1-server.strace`、`/tmp/qa-m02-sale-r1-data/godot/app_userdata/ZirconClient/logs/godot.log`；本轮无数据库人工修改、GM、协议注入或诊断审计参数。

结论：只记录普通 UI 装备输入未形成可归因事件，M02 T-01 继续 `BLOCKED`，计数保持不变；不判 BUG、不重复写状态、不使用 GM、协议注入或人工改库。结束后 ServerCore、客户端、Xvfb 和 17000/17001 已释放。证据：`/tmp/qa-m02-equip-r1-before.png`、`/tmp/qa-m02-equip-r1-after-equip.png`、`/tmp/qa-m02-equip-r1-exit.png`、`client-m02-equip-r1.log`、`server-m02-equip-r1.log`。
## hx90 武器/防具店出售前置实测 r23（2026-12-10）

按 PC 中文专项复测计划 `npc-shops-ordinary-weapon-sale-r02`，在唯一 loopback ServerCore（CWD `/tmp/zircon-m02-sale-r23`，`strace` 记录本目录 `System.db`/`Users.db`，仅监听 `127.0.0.1:17000/17001`）上以普通 `QaDecA`/`QaDecB`、默认 legacy EI UI、`Xvfb :237/:238` 实机操作，未使用 GM、协议注入或人工改库。

角色资源核对（背包 tooltip 实读）：`QaDecA` 背包为空（负重 0/51）、金币 0；`QaDecB` 背包只有 `平民布衣（男）`（类型 Armour、重量 5）与 `暗黑`（类型 Torch、重量 1，tooltip 标注不可出售/交易/已绑定）。因此本组没有可出售武器，也没有购买木剑所需金币，计划里的“木剑×1、金币 5,000”前置在本轮普通角色上不成立。

普通移动与 NPC 交互本身可用：`QaDecA` 由 `(402,344)` 方向键下移到 `(402,355)`，点击身旁 `啊康`（比奇武器店，`402,356`）打开对话；`QaDecB` 由 `(402,345)` 走到 `(480,408)`，点击身旁 `怡美`（防具店，`480,407`）打开对话，二者均由光标格坐标读回核对。

`啊康` 首层菜单为「特殊修理武器 / 请求把剑从手分离 / 对今日任务进行了解 / 结束 / 购买物品」，**没有出售项**；点击「购买物品」后客户端收到新 `S.NPCResponse`，打开“商店”列表（木剑 50、匕首 100、青铜剑 500、乌木剑 1,000、短剑 1,000），属于买方向。`怡美` 首层菜单含「购买防御工具 / **出售防御工具** / 修理防御工具 / …」，但本轮多次点击该选项均未产生新的 `S.NPCResponse` 或 `NPCSell`：悬停高亮与点击命中区在对话框内出现一行左右的行偏移（悬停 y=104 时高亮行对应视觉上的下一行），因此无法可靠激活“出售防御工具”，出售面板与成交未产生。

结论：本轮把出售前置推进到“普通玩家可走到防具店并看到出售选项”，但 PC 中文专项 `NPC-SALE-02`（武器成交）与 `NPC-SALE-UI-01`（面板初始余额）仍未通过：前者缺少可售武器/金币数据，后者未能打开出售面板。M02 保持 `BLOCKED`，计数不变；不把选项命中偏移记作已确认缺陷（`啊康` 的“购买物品”在同轮可正常打开，说明点击链路本身可用，偏移属待复现的 UI 定位问题，下一步需在出售面板打开后配合客户端命中区诊断）。

退出：两端 `Alt+Q` 确认框分别以 `(415,288)`、`(410,285)` 关闭，退出码 0。运行后 `System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 为 `5fae7f65…e919f1c`；服务、双客户端、Xvfb 与目标端口均清理。

证据：`/tmp/qa-m02-sale-r23-a-inventory.png`（A 空背包/负重 0）、`/tmp/qa-m02-sale-r23-b-inventory.png`（B 背包）、`/tmp/qa-m02-sale-r23-b-hover-item.png`（平民布衣 tooltip）、`/tmp/qa-m02-sale-r23-b-hover-sword.png`（暗黑 Torch tooltip）、`/tmp/qa-m02-sale-r23-a-shop-current.png`（啊康商店列表）、`/tmp/qa-m02-sale-r23-b-menu.png`（怡美含出售项）、`/tmp/qa-m02-sale-r23-client-A.log`、`/tmp/qa-m02-sale-r23-client-B.log`、`/tmp/qa-m02-sale-r23-server.strace`、`/tmp/qa-m02-sale-r23-hashes.txt`。
