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

`啊康` 首层菜单为「特殊修理武器 / 请求把剑从手分离 / 对今日任务进行了解 / 结束 / 购买物品」，**没有出售项**；点击「购买物品」后客户端收到新 `S.NPCResponse`，打开“商店”列表（木剑 50、匕首 100、青铜剑 500、乌木剑 1,000、短剑 1,000），属于买方向。`怡美` 首层菜单含「购买防御工具 / **出售防御工具** / 修理防御工具 / …」；r23 中按整行文字中心点击未触发，r24 用客户端命中区诊断确认根因：内嵌链接的可点击字形只覆盖选项前两个汉字（`出售` 位于文本控件局部 `x≈166–190`、`y≈84`，加窗口/文本区偏移后屏幕 `(172,104)`），其余“防御工具”是普通文字，点它不会触发。按该坐标点击后 `S.NPCResponse` 打开 `page=34067`、`DialogType=BuySell` 的变卖页。

结论（r23+r24）：出售入口本身可用（r24 已打开变卖页），但 PC 中文专项 `NPC-SALE-02`（武器成交）与 `NPC-SALE-UI-01`（面板初始余额）仍未通过：`QaDecA/B/C` 的 `木剑`、`平民布衣（男）`、`暗黑` 全部带 Bound/不可出售标记，客户端在变卖页右键选择时提示“无法出售 平民布衣（男），该物品不可出售。”且 tooltip 标注 `Cannot be sold.`，没有可售物品与 5,000 金币数据可用。M02 保持 `BLOCKED`；不把命中区只覆盖链接文字记作缺陷（原版 `[出售:2]防御工具` 的链接语义如此）。

退出：两端 `Alt+Q` 确认框分别以 `(415,288)`、`(410,285)` 关闭，退出码 0。运行后 `System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 为 `5fae7f65…e919f1c`；服务、双客户端、Xvfb 与目标端口均清理。

证据：`/tmp/qa-m02-sale-r23-a-inventory.png`（A 空背包/负重 0）、`/tmp/qa-m02-sale-r23-b-inventory.png`（B 背包）、`/tmp/qa-m02-sale-r23-b-hover-item.png`（平民布衣 tooltip）、`/tmp/qa-m02-sale-r23-b-hover-sword.png`（暗黑 Torch tooltip）、`/tmp/qa-m02-sale-r23-a-shop-current.png`（啊康商店列表）、`/tmp/qa-m02-sale-r23-b-menu.png`（怡美含出售项）、`/tmp/qa-m02-sale-r23-client-A.log`、`/tmp/qa-m02-sale-r23-client-B.log`、`/tmp/qa-m02-sale-r23-server.strace`、`/tmp/qa-m02-sale-r23-hashes.txt`。

## hx90 变卖页可达性与绑定物品拒绝 r24（2026-12-10）

以 `/tmp/zircon-m02-sale-r24`（`System.db` canonical，`Users.db` 取自 r23 退出快照，`QaDecB` 位置 `(480,408)` 直接相邻 `怡美 (480,407)`，免去重复走位）启动唯一 loopback ServerCore；普通 `QaDecB`、legacy EI UI、`Xvfb :239`。为定位点击命中区，临时在 `NPCDialog` 打印 `NPCTextControl.ButtonAreas`（仅在 `ZIRCON_NPC_HIT_TRACE=1` 时输出），完成定位后已还原该诊断代码并重新构建（0 errors / 6 warnings），工作树未保留临时代码。

点击内嵌链接前两个汉字（屏幕 `(172,104)`）后收到 `S.NPCResponse`（`page=34067`、`DialogType=BuySell`），客户端打开「变卖」窗口：标题 `[变卖]`、负重 `11 / 总量 51`、金币 `0`、`出售` 按钮，另有「商品」放置格与 NPC 提示“请把要出售的衣服拿出来，我来估估价。”。说明 `ShowInventoryForNpcSale` 与 legacy 变卖布局在实机可用。

背包实读：`木剑`（Weapon，重量 5，DC 2-5，`Cannot be sold.` / `Cannot be traded.` / `Bound Item.`）、`平民布衣（男）`（Armour，重量 5，`Can not be sold.`）、`暗黑`（Torch，重量 1，不可出售）。右键选择布衣时系统提示“无法出售 平民布衣（男），该物品不可出售。”，商品格与金额保持 0，未产生 `NPCSell`。因此服务器拒绝绑定/不可售物品的路径得到实机确认（`EXPECTED_REJECT`），但出售成交与余额显示仍无可用数据。

结论：M02 新增 `EXPECTED_REJECT 1`（绑定物品不可出售）；`NPC-SALE-02`/`NPC-SALE-UI-01` 仍 `BLOCKED`，原因是普通 QA 角色所有物品均为绑定且金币为 0，复测计划要求的“木剑×1、金币 5,000”需专门的数据准备副本，当前隔离规则下不进行人工改库。未使用 GM、协议注入或写库。运行后 `System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 为 `63bce7ba…6ac31b`；服务、客户端、Xvfb 与 17000/17001 清理，客户端退出码 0。

证据：`/tmp/qa-m02-sale-r24-b-sellpage.png`、`/tmp/qa-m02-sale-r24-b-right.png`（负重 11/51 与背包）、`/tmp/qa-m02-sale-r24-b-hover-thin.png`（木剑绑定 tooltip）、`/tmp/qa-m02-sale-r24-b-selected.png`（“无法出售 平民布衣”提示）、`/tmp/qa-m02-sale-r24-b-hover-armor.png`、`/tmp/qa-m02-sale-r24-client-B.log`（`NpcHit` 命中区与 `page=34067`）、`/tmp/qa-m02-sale-r24-server.strace`、`/tmp/qa-m02-sale-r24-hashes.txt`。

## hx90 尸体采集、无绑定物品与商店类型拒绝 r41（2026-12-11）

在 `/tmp/zircon-harvest-r41.alhrF3` 启动唯一 loopback ServerCore；运行前保存隔离证明：服务进程 CWD 为本轮目录、仅监听 `127.0.0.1:17000/17001`、strace 打开本轮 `Database/System.db`/`Users.db`（见 `/tmp/qa-harvest-r41-isolation.txt`）。普通 `QaDecA`（`(402,344)`）legacy UI、`Xvfb :262`。

客户端记录一次猪死亡，随后对附近方向执行 Alt+左键采集，收到 `ObjectHarvest`、`ItemsGained` 和 `ObjectHarvested`；背包提示为 `牛肉`，停服后副本读回 Beef×1、Flags=None。猪死亡与牛肉来源未建立对象级关联，不能确定采集的是哪具尸体。

在防具店右键牛肉后截图识别到类型拒绝提示。杂货商截图中的识别结果不一致，不能确认第二次拒绝。先前查询输出只保留部分 `BuySell` 页面，不能证明所有页面都不接受 Meat；售价与截图文字亦需独立核对。

本轮证明取得非绑定 Beef；出售成交仍未验证。账户副本结束余额读回为 0；`CurrencyChanged` 不足以证明金币入账。`System.db` 保持 `511595c3…dda865`，`Users.db` 为 `1b89f052…c2a264`；服务、客户端、Xvfb 与端口已清理。此前将类型拒绝计入 M02 的结论待复核。

证据：`/tmp/qa-harvest-r41-isolation.txt`、`/tmp/qa-harvest-r41-before.png`、`/tmp/qa-harvest-r41-afterattack.png`、`/tmp/qa-harvest-r41-afterharvest.png`、`/tmp/qa-harvest-r41-bag.png`、`/tmp/qa-harvest-r41-meat-tooltip.png`、`/tmp/qa-harvest-r41-sellpage2.png`、`/tmp/qa-harvest-r41-groceropen.png`、`/tmp/qa-harvest-r41-grocer-selected.png`、`/tmp/qa-harvest-r41-client-A.log`（`ObjectHarvest`、`ItemsGained`、`ObjectHarvested`）、`/tmp/qa-harvest-r41-server.strace`、`/tmp/qa-harvest-r41-hashes.txt`。

## hx90 鸡类地面掉落与武器出售尝试 r42/r43（2026-12-11）

r42（`/tmp/zircon-weaponsale-r42.OQezKO`，有 strace）未取得武器或完成出售。r43 没有保存进程打开数据库文件的实际路径，隔离不可证明，按规则 `BLOCKED`；截图中的物品身份和拾取结果均不确定，不能用于验收。后续轮次须在操作前记录 CWD、监听和实际数据库打开路径。

## hx90 杂货商牛肉选择复核 r44（2026-12-11）

独立 `/tmp/zircon-sale-r44.o9CSfD` 副本启动；操作前记录实际 CWD、loopback 监听和 strace 中 System.db/Users.db 打开路径。普通 QaDecA 打开杂货商出售页，右键牛肉后日志记录 14 字符 System 消息；截图文字识别结果无法可靠区分提示内容，不能断定拒绝原因，也没有出售成交证据，计数不变。

客户端退出码 0，服务及显示器停止、端口无监听；结束 System.db `511595c3…dda865`，Users.db `1b89f052…c2a264`。证据：`/tmp/qa-sale-r44-isolation.txt`、`/tmp/qa-sale-r44-client-A.log`、`/tmp/qa-sale-r44-rejection.png`、`/tmp/qa-sale-r44-server.strace`、`/tmp/qa-sale-r44-hashes.txt`。

## hx90 猪尸体采集获得金币及武器 r45（2026-12-11）

普通 QaDecA 在 `/tmp/zircon-pig-r45.FD1Grk` 使用独立客户端，操作前保存 CWD、loopback 监听及 strace 实际打开的数据库路径。靠近猪后攻击，客户端记录 `PigDie`；面向尸体反复 Alt+左键，记录多条 `ItemsGained` 和 `CurrencyChanged`。停服后对副本读回：账户金币 715；新增 `Dagger`、`Wood Sword`、`Mana Potion`、`Healing Potion` 等物品，Flags=None。

带药水到杂货商出售页右键选择并点击出售；未观察到新的 `ItemsChanged` 或 `CurrencyChanged` 回执，不能认定成交。客户端 legacy 出售按钮的事件绑定仍需独立复核；不计出售 PASS。System.db `511595c3…dda865`，结束 Users.db `c5bc5b4d…bd31f889`；服务、客户端和 Xvfb 停止、端口无监听。证据：`/tmp/qa-pig-r45-isolation.txt`、`/tmp/qa-pig-r45-client-A.log`、`/tmp/qa-pig-r45-readback.txt`、`/tmp/qa-pig-r45-weapon.png`、`/tmp/qa-pig-r45-sale-attempt.png`、`/tmp/qa-pig-r45-server.strace`、`/tmp/qa-pig-r45-hashes.txt`。

## hx90 现代出售界面药水选择 r49（2026-12-11）

以 r45 副本在 `/tmp/zircon-sale-r49.NmCire` 启动唯一 loopback 服务，保存进程 CWD、监听和实际数据库打开路径。普通 QaDecA 使用现代界面进入杂货商出售页，右键魔法药后截图识别估价 42、金币 715；点击背包操作按钮后客户端收到 `ItemsChanged`，但该日志未记录 Success 或物品内容。

现代客户端由监督器停止；停服后副本读回账户金币仍为 715、`Mana Potion` 仍有 1 个。由于非正常退出与服务端保存时机未经独立验证，读回不能单独证明交易被拒绝；也没有可证明成交的完整回执及余额变化，因此不计 PASS。System.db `511595c3…dda865`，Users.db `c3eb1a0f…7093763b`；服务及端口已清理。证据：`/tmp/qa-sale-r49-isolation.txt`、`/tmp/qa-sale-r49-selected.png`、`/tmp/qa-sale-r49-after2.png`、`/tmp/qa-sale-r49-client-A.log`、`/tmp/qa-sale-r49-readback.txt`、`/tmp/qa-sale-r49-server.strace`、`/tmp/qa-sale-r49-hashes.txt`。

## hx90 现代界面出售药水会话内响应 r50（2026-12-11）

普通 QaDecA 使用 r45 数据副本进入杂货商出售页；右键魔法药并点击出售操作区后收到 `ItemsChanged` 和 `CurrencyChanged`。截图识别金额从 715 变为 757，差额 42，与 r49 的估价一致；日志未打印 `ItemsChanged.Success` 或具体物品，截图识别需进一步交叉核对。

独立 `/tmp/zircon-sale-r50.K6471V` 的 CWD、loopback 监听及数据库打开路径已记录。现代客户端注销确认未出现，由监督器停止；结束 Users.db 哈希与起点相同，故未验证持久化或物品数变化，不将本轮计为完整出售 PASS。System.db `511595c3…dda865`，服务和端口已清理。证据：`/tmp/qa-sale-r50-isolation.txt`、`/tmp/qa-sale-r50-selected.png`、`/tmp/qa-sale-r50-after.png`、`/tmp/qa-sale-r50-client-A.log`、`/tmp/qa-sale-r50-server.strace`、`/tmp/qa-sale-r50-hashes.txt`。

## hx90 普通药水出售及周期保存读回 r51（2026-12-11）

普通 QaDecA 使用 r45 的一次性 Users.db 副本（售前金币 715、非绑定 Mana Potion×1），在现代界面打开杂货商出售页，选择魔法药并点击出售；客户端收到 `ItemsChanged`、`CurrencyChanged`，截图识别金币为 757。等待服务端周期保存完成后复制本轮数据库进行只读读回：金币 757，Mana Potion 不再存在；与售前相比为药水 1→0、金币 715→757，差额 42。记药水出售窄范围 PASS；不外推武器出售、其他商店或客户端/服务端完整重启持久化。

`/tmp/zircon-sale-r51.Y8KCmB` 操作前记录进程 CWD、loopback 监听和实际数据库打开路径；保存已完成后客户端和服务由监督器停止，端口清理。System.db `511595c3…dda865`，Users.db `01b1c117…c729a8a`。证据：`/tmp/qa-pig-r45-readback.txt`（售前）、`/tmp/qa-sale-r51-before.png`、`/tmp/qa-sale-r51-after.png`、`/tmp/qa-sale-r51-client-A.log`、`/tmp/qa-sale-r51-readback.txt`、`/tmp/qa-sale-r51-isolation.txt`、`/tmp/qa-sale-r51-server.strace`、`/tmp/qa-sale-r51-hashes.txt`。

## hx90 普通武器出售入口尝试 r66（2026-12-11）

复用含非绑定匕首的 r45 同源一次性副本，普通角色现代界面与杂货商对话。多次点击进入购买/商品说明页，但没有可靠确认出售页、没有选择匕首或提交出售；未进行成交后物品和金币读回，武器出售仍未验证，不新增 PASS。

操作前记录 CWD、loopback 监听及实际数据库打开路径；客户端、服务和端口清理。证据：`/tmp/qa-weapon-sale-r66-isolation.txt`、`/tmp/qa-weapon-sale-r66-npc.png`、`/tmp/qa-weapon-sale-r66-sellpage.png`、`/tmp/qa-weapon-sale-r66-client.log`、`/tmp/qa-weapon-sale-r66-server.strace`、`/tmp/qa-weapon-sale-r66-hashes.txt`。

## hx90 武器选择与实际药水出售 r67（2026-12-11）

使用 r45 同源一次性副本，普通角色打开杂货商商品页，尝试选择木剑并点击背包操作区；客户端收到 `ItemsChanged` 与 `CurrencyChanged`。第一次保存副本仍为售前状态，不作为交易结果；等待之后一次周期保存完成再复制只读：金币 715→1127，Rejuvenation Potion 1→0、Mana Potion 1→0、Healing Potion 3→0，而非绑定 Wood Sword 和 Dagger 均仍为 1。实际消耗的是药水而非目标武器；无法据此确认各项选择状态或操作区语义，武器出售不计 PASS，需复核批量出售交互。

运行前记录 CWD、loopback 监听及数据库打开路径；两次副本只读前后哈希不变，服务、客户端及端口清理。证据：`/tmp/qa-weapon-sale-r67-isolation.txt`、`/tmp/qa-weapon-sale-r67-selected2.png`、`/tmp/qa-weapon-sale-r67-after.png`、`/tmp/qa-weapon-sale-r67-readback.txt`、`/tmp/qa-weapon-sale-r67-post-readback.txt`、`/tmp/qa-weapon-sale-r67-server.strace`、`/tmp/qa-weapon-sale-r67-hashes.txt`。

静态复核：`GodotClient/Controls/InventoryDialog.cs` 的 `SellSelected()` 在未选中任何格子时提交该商人接受的全部可售物品；选中时只提交已选格子。出售模式下右键才切换出售选中，类型不匹配会拒绝。r67 杂货商页面配置接受消耗品和火把，不能据该次尝试外推武器出售；这一规则与药水消失的结果相符，但未记录的实际选中状态仍不能确定。下一次必须先确认武器商出售页面、单件选中高亮和非零估价，再提交；数据准备或普通路线不满足时保持未验。

## hx90 防具商路线尝试 r68（2026-12-11）

以含非绑定装备的 r45 同源一次性副本进入比奇普通角色，尝试从杂货商附近前往已有出售页证据的防具商；期间打开杂货商对话并关闭，截图显示普通移动至约 `(448,412)`，未可靠到达防具商，未提交出售。武器商出售页和实际出售仍未验证，不新增 PASS。

运行前记录实际 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务及端口清理。证据：`/tmp/qa-armor-sale-r68-isolation.txt`、`/tmp/qa-armor-sale-r68-afterclose.png`、`/tmp/qa-armor-sale-r68-client.log`、`/tmp/qa-armor-sale-r68-server.strace`、`/tmp/qa-armor-sale-r68-hashes.txt`。

## hx90 普通治疗药堆叠拆分 r69（2026-12-11）

使用 r45 同源一次性副本，普通角色现代界面背包悬停确认治疗药 `3/750`，Shift+左键打开数量框并确认 1；客户端收到 `ItemSplit`。操作后的服务端周期保存副本只读显示同一治疗药分为 `2` 与 `1` 两堆，总量仍为 3；记单次拆分及保存窄 PASS，不外推合堆、其他数量、满背包或重启后界面。

操作前记录 CWD、loopback 监听及实际数据库打开路径；保存副本读回前后哈希不变，客户端退出码 0，服务及端口清理。证据：`/tmp/qa-split-r69-isolation.txt`、`/tmp/qa-split-r69-hover.png`、`/tmp/qa-split-r69-dialog.png`、`/tmp/qa-split-r69-after.png`、`/tmp/qa-split-r69-client.log`、`/tmp/qa-split-r69-readback.txt`、`/tmp/qa-split-r69-server.strace`、`/tmp/qa-split-r69-hashes.txt`。

## hx90 普通治疗药堆叠合并 r70（2026-12-11）

复制 r69 周期保存副本，普通角色现代界面背包分别悬停确认治疗药 `1/750` 和 `2`；依次左键点击两堆，客户端收到 `ItemMove`。之后保存副本只读为治疗药单堆 `3`，总量保持 3；记单次合堆与保存窄 PASS，不外推堆叠上限、不同物品或满背包情况。

操作前记录 CWD、loopback 监听和数据库打开路径；`Users.db` 保存时间晚于操作后截图，strace 记录临时文件重命名，副本读回前后哈希不变。客户端退出码 0，服务及端口清理。保存监视器因启动时该次保存已完成而等待下一次并超时，不作为保存证据。证据：`/tmp/qa-merge-r70-isolation.txt`、`/tmp/qa-merge-r70-hover1.png`、`/tmp/qa-merge-r70-hover2.png`、`/tmp/qa-merge-r70-after.png`、`/tmp/qa-merge-r70-client.log`、`/tmp/qa-merge-r70-readback.txt`、`/tmp/qa-merge-r70-server.strace`、`/tmp/qa-merge-r70-hashes.txt`。

## hx90 拆分数量零边界 r71（2026-12-11）

从 r70 保存副本启动普通角色，现代界面悬停确认治疗药 `3/750`，Shift+左键打开拆分框，全选输入 0 并按 Enter。截图识别为 0、对话框仍可见；客户端日志未记录 `ItemSplit`。操作后的周期保存副本只读仍为治疗药单堆 3。截图数字曾出现一次识别冲突，日志仅记录入队事件、不能单独证明出站包，因此记为零输入未形成拆分的窄范围观察，不将完整边界矩阵判通过。

操作前记录 CWD、loopback 监听和数据库打开路径；保存副本读回前后哈希不变，客户端退出码 0，服务及端口清理。证据：`/tmp/qa-split-zero-r71-isolation.txt`、`/tmp/qa-split-zero-r71-hover.png`、`/tmp/qa-split-zero-r71-zero.png`、`/tmp/qa-split-zero-r71-after.png`、`/tmp/qa-split-zero-r71-client.log`、`/tmp/qa-split-zero-r71-readback.txt`、`/tmp/qa-split-zero-r71-server.strace`、`/tmp/qa-split-zero-r71-hashes.txt`。

## hx90 拆分对话框取消 r72（2026-12-11）

复制 r71 周期保存副本，普通角色现代界面悬停确认治疗药 3 个，Shift+左键打开拆分数量框，按 Escape 后对话框关闭、背包仍可见。操作后周期保存副本只读仍为治疗药单堆 3；客户端未记录 `ItemSplit`。该次取消并保持堆叠记窄 PASS，不外推其他窗口关闭方式或并发状态。

操作前记录 CWD、loopback 监听和数据库打开路径；保存副本只读前后哈希不变，客户端退出码 0，服务及端口清理。证据：`/tmp/qa-split-cancel-r72-isolation.txt`、`/tmp/qa-split-cancel-r72-hover.png`、`/tmp/qa-split-cancel-r72-dialog.png`、`/tmp/qa-split-cancel-r72-after.png`、`/tmp/qa-split-cancel-r72-client.log`、`/tmp/qa-split-cancel-r72-readback.txt`、`/tmp/qa-split-cancel-r72-server.strace`、`/tmp/qa-split-cancel-r72-hashes.txt`。

## hx90 武器出售路线与文本菜单点击 r85（2026-12-11）

从含非绑定匕首、木剑且金币 1127 的 r67 保存副本启动隔离服务，普通 QaDecA 由出生点普通移动至市场区。只读 System.db 确认啊康武器店的 BuySell 页包含木剑、匕首、青铜剑等 Weapon 类商品；但本轮未能可靠到达啊康店前，也未打开其出售页。

途中普通点击肉商金氏与杂货商，分别收到 `NPCLegacy` 调用与 `NPCResponse`；金氏页显示「买肉/卖肉/对今日任务进行了解/结束」，杂货商页显示「购买物品/出售物品/询问有关商品的事/对今日任务进行了解/结束」。对“卖肉/出售物品”文本行做多次普通点击，只有任务信息与结束按钮产生 `NPCLegacy button` 日志，出售项未形成按钮回执或新页面。该结果只说明本轮合成点击未命中文本链接，不判客户端缺陷；武器出售仍未验证。

未发生购买、出售或物品转移。停服后一次性副本只读 QaDecA 金币仍 1127，匕首、非绑定木剑、Pork 均存在；服务、客户端、显示器和端口清理。证据：`/tmp/qa-weaponsale-r85-isolation.txt`、`/tmp/qa-weaponsale-r85-holdwalk.png`、`/tmp/qa-weaponsale-r85-meatsell.png`、`/tmp/qa-weaponsale-r85-sellpage.png`、`/tmp/qa-weaponsale-r85-client.log`、`/tmp/qa-weaponsale-r85-assets.txt`、`/tmp/qa-weaponsale-r85-server.strace`、`/tmp/qa-weaponsale-r85-hashes.txt`。

## hx90 普通猪肉地面丢弃 r87–r88（2026-12-11）

r87/r88 均使用 r46 同源一次性副本，普通 QaDecA 现代界面打开背包，点击 Pork 后 Shift+点击地面。客户端收到 `ObjectItem`/`DataObjectItem` 与 `ItemChanged`/`WeightUpdate`，日志记录 `添加物体: Item '猪肉' ... Cell=(446,410)` 及地面首帧诊断 `Pos=(445.04,330.64)`；说明物品由背包落到地面并向本客户端广播。r88 等待服务端周期保存后停止，一次性副本只读显示 Pork 已从背包消失，其余装备、药水与金币均保持，记单件地面丢弃及保存窄 PASS。

随后按地面物品屏幕位置点击、走上该格再点击，均未产生 `ItemsGained` 或 `ObjectRemove`，拾取未形成可归因回执。副本停服后临时地面物品不保留，拾取仍 `BLOCKED`；不外推他人拾取、归属保护、多件丢弃或金币丢弃。

两轮均核验 CWD、loopback 监听和实际数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-drop-r87-isolation.txt`、`/tmp/qa-drop-r87-client.log`、`/tmp/qa-drop-r88-isolation.txt`、`/tmp/qa-drop-r88-client.log`、`/tmp/qa-drop-r88-readback.txt`、`/tmp/qa-drop-r88-server.strace`、`/tmp/qa-drop-r88-hashes.txt`。

## hx90 普通木剑穿戴、卸下与保存 r89（2026-12-11）

以 r46 同源一次性副本启动普通 QaDecA 现代界面。背包中非绑定木剑格子右键后，客户端收到 `ItemMove` 与 `StatsUpdate`，HUD DC 从 `1–1` 变为 `3–6`。等待服务端周期保存后，一次性副本只读显示非绑定木剑位于 `slot=1000`（装备武器槽），背包其余物品与金币不变，记穿戴及属性刷新窄 PASS。

随后在角色窗右键已装备武器，客户端再次收到 `ItemMove` 与 `StatsUpdate`，DC 回到 `1–1`；周期保存后副本只读显示 `slot=1000` 已清空，非绑定木剑回到背包 `slot=15`，金币与其余物品不变，记卸下及保存窄 PASS。

本轮未执行双端外观同步、跨职业/等级/性别拒绝或拖拽等价路径；这些仍待验收。操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-equip-r89-isolation.txt`、`/tmp/qa-equip-r89-inv.png`、`/tmp/qa-equip-r89-hover1.png`、`/tmp/qa-equip-r89-equipped.png`、`/tmp/qa-equip-r89-unequipped4.png`、`/tmp/qa-equip-r89-client.log`、`/tmp/qa-equip-r89-readback1.txt`、`/tmp/qa-equip-r89-readback2.txt`、`/tmp/qa-equip-r89-server.strace`、`/tmp/qa-equip-r89-hashes.txt`。

## hx90 普通地面拾取 r90（2026-12-11）

从 r46 同源一次性副本启动隔离服务，普通 QaDecA 现代界面打开背包，点击 Pork 后对地面执行普通点击，用数量框确认丢弃；该路径不会触发自动行走，客户端日志记录 `添加物体: Item '猪肉' ... Cell=(446,410)` 与地面首帧 `Pos=(440,334)`。随后按该屏幕位置点击地面物品，客户端连续收到 `ItemsGained`、`ItemChanged`、`WeightUpdate`、`ObjectRemove` 与 `DataObjectRemove`。

等待周期保存后停止，一次性副本只读显示 Pork 已回到背包 `slot=0`。该往返记单件地面拾取窄 PASS；本轮只核对 Pork 回到背包，未逐项声明其他槽位不变，也未覆盖他人拾取、归属保护、金币拾取或防抢规则。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-pickup-r90-isolation.txt`、`/tmp/qa-pickup-r90-amount.png`、`/tmp/qa-pickup-r90-picked.png`、`/tmp/qa-pickup-r90-client.log`、`/tmp/qa-pickup-r90-readback.txt`、`/tmp/qa-pickup-r90-server.strace`、`/tmp/qa-pickup-r90-hashes.txt`。

## hx90 男性角色女性布衣穿戴拒绝 r94（2026-12-11）

以 r46 同源一次性副本启动普通 QaDecA（男性）现代界面。先对男性平民布衣右键作正向对照，客户端收到 `ItemMove`，AC `0–0→2–2`；周期保存副本显示男性布衣位于装备槽 `slot=1001`。随后对女性平民布衣执行左键选中（顶行最右格出现高亮）并右键，客户端未产生 `ItemMove`，物品仍在背包，装备槽未变化。

该结果记女性布衣在男性角色上的穿戴被拦截为窄 `EXPECTED_REJECT`；未捕获明确拒绝文案，无法区分客户端预检与服务端拒绝，也未覆盖等级不足或跨职业限制。周期保存副本确认女性布衣仍在背包 `slot=5`，男性布衣在 `slot=1001`，金币与其余物品未变。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-gender-r94-isolation.txt`、`/tmp/qa-gender-r94-inv.png`、`/tmp/qa-gender-r94-selected.png`、`/tmp/qa-gender-r94-male.png`、`/tmp/qa-gender-r94-client.log`、`/tmp/qa-gender-r94-readback.txt`、`/tmp/qa-gender-r94-server.strace`、`/tmp/qa-gender-r94-hashes.txt`。

## hx90 地面金币丢弃与拾取 r98（2026-12-11）

普通 QaDecA 现代界面打开背包，点击金币标签选中货币后 Shift+点击地面，客户端收到 `CurrencyChanged` 与 `ObjectItem`，日志记录地面物 `Item 'Gold' ... Cell=(446,410)`、首帧 `Pos=(440,334)`；随后按该屏幕位置点击，客户端再次收到 `CurrencyChanged`，并收到 `ObjectRemove`/`DataObjectRemove`。

周期保存后一次性副本只读显示 QaDecA 金币仍为 715，证明本次丢 1、拾 1 的往返净变化为零；中间 714 状态未单独保存读回。该往返记单次金币丢弃与拾取窄 PASS，未覆盖丢弃多个/全部金币、他人拾取或归属保护。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-golddrop-r98-isolation.txt`、`/tmp/qa-golddrop-r98-inv.png`、`/tmp/qa-golddrop-r98-dropped.png`、`/tmp/qa-golddrop-r98-picked.png`、`/tmp/qa-golddrop-r98-client.log`、`/tmp/qa-golddrop-r98-readback.txt`、`/tmp/qa-golddrop-r98-server.strace`、`/tmp/qa-golddrop-r98-hashes.txt`。

## hx90 物品加锁、锁定丢弃拦截与解锁 r100（2026-12-11）

普通 QaDecA 现代界面打开背包，对 `Pork` 槽位做鼠标中键点击，客户端收到 `ItemLock`；周期保存后一次性副本只读显示该物品 `slot=0`、`flags=Locked`，锁定状态已持久化。随后左键选中该物品并 Shift+点击地面，客户端未产生 `ObjectItem` 或 `ItemChanged` 发送，物品仍在背包，记锁定物品丢弃被拦截的窄 `PASS`。

再次中键点击同一槽位，客户端再收 `ItemLock`；第二次周期保存并停止服务后只读副本显示 `Pork flags=None`，解锁状态同样持久化。该证据只覆盖客户端面对已锁物品的普通丢弃入口，未尝试任何绕过，也未覆盖锁定物品出售/交易/仓库存入等服务端二次校验。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-lock-r100-isolation.txt`、`/tmp/qa-lock-r100-locked.png`、`/tmp/qa-lock-r100-client.log`、`/tmp/qa-lock-r100-readback-locked.txt`、`/tmp/qa-lock-r100-readback-unlocked.txt`、`/tmp/qa-lock-r100-server.strace`、`/tmp/qa-lock-r100-hashes.txt`。

## hx90 双端外观同步前置未成立 r105（2026-12-11）

普通 QaDecA/B 以 legacy 界面在同一隔离副本相邻进入，B 的 `PlayerView` 首帧诊断记录 A `ArmourFrame=40`，可作为外观基线。随后在 A 的背包/角色窗口内按截图坐标对疑似平民布衣执行右键与双击，A 客户端均未出现 `ItemMove` 或属性变化，无法确认命中真实背包格；因此没有产生装备状态变化。

因装备未改变，本轮未观察到 B 的 `ObjectPlayer` 更新或装甲帧变化，不能裁断“双端外观同步”是否存在，也不判缺陷；M02 计数不变。strace 复核确认服务只打开本副本的 `Database/System.db`、`Users.db` 并绑定 `127.0.0.1:17000/17001`；本轮未在停服前保留 `/proc/<pid>/cwd` 快照，CWD 仅有启动命令保证，不作为已核验证据。双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-appearance-r105-a-inv.png`、`/tmp/qa-appearance-r105-a-hover.png`、`/tmp/qa-appearance-r105-a.log`、`/tmp/qa-appearance-r105-b.log`、`/tmp/qa-appearance-r105-server.strace`、`/tmp/qa-appearance-r105-hashes.txt`。

## hx90 他人掉落金币归属保护 r107（2026-12-11）

普通 QaDecA/B 现代界面在同一隔离副本相邻进入。A 选中金币后 Shift+点击地面，客户端收到 `CurrencyChanged`、`ObjectItem`；B 也收到 `ObjectItem` 并记录地面 `Gold Cell=(446,410)`、屏幕 `Pos=(440,366)`。B 按该位置普通点击后，未收到 `CurrencyChanged` 或 `ItemsGained`，截图复核金币仍在地面，未被移除。

周期保存后只读副本显示 A 金币 `715→714`、B 金币仍 0，与金币仍留在地面一致；A 本轮未执行拾回，714 不是丢失。该结果证明掉落未满保护期时其他普通角色不能拾取，记窄 `PASS`；源码中 `Config.DropVisibleOtherPlayers` 的 10 分钟/同公会 5 分钟/同队伍 2 分钟解锁规则未逐项实测。

操作前核验 CWD、loopback 监听和数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-goldother-r107-isolation.txt`、`/tmp/qa-goldother-r107-a-inv.png`、`/tmp/qa-goldother-r107-a-afterdrop.png`、`/tmp/qa-goldother-r107-b-picked.png`、`/tmp/qa-goldother-r107-a.log`、`/tmp/qa-goldother-r107-b.log`、`/tmp/qa-goldother-r107-readback.txt`、`/tmp/qa-goldother-r107-server.strace`、`/tmp/qa-goldother-r107-hashes.txt`。

## hx90 护甲右键穿脱槽位未对齐 r116（2026-12-11）

普通 QaDecA 现代界面在隔离副本打开背包，对截图中的平民布衣格右键，客户端收到 `ItemMove`；随后在角色窗右键疑似的护甲格，客户端再次收到 `ItemMove` 与 `StatsUpdate`。

周期保存后只读副本显示两件男性布衣分布在 `slot=6`（`Bound, Worthless`）与装备槽 `slot=1001`（`flags=None`），女性布衣仍在 `slot=5`。该分布无法与“点击了哪一格、先穿后脱”一一对应，无法确认第二次操作是卸下还是其他移动，故本轮不判穿脱失败或缺陷；M02 计数不变。后续需先逐格悬停确认坐标，再分开穿、脱两轮读回。
只读复核 `PlayerObject.ItemMove`：普通移动仅交换源/目标数组元素并更新 `Slot`，未发现改写 `Bound`/`Worthless` 或将装备复制一份的路径；`GridType.Equipment` 卸下要求目标格为空且从装备区移出时禁止同区移动。结合该代码，r116 的最终分布更可能是第二次右键命中了另一件背包布衣（绑定件无法穿戴后被移到空槽），而不是服务端复制。由于点击坐标未逐格悬停确认，仍不判 PASS 或缺陷，需按格重测。
随后 r119 用临时 `MoveDiag` 日志复测并解释该分布：第一次右键为 `Inventory:2 → Equipment:1`；第二次点击实际落在背包 `Inventory:6 → Equipment:1`，服务端按交换语义把原装备退回 `slot=6`；真正的卸下为 `Equipment:1 → Inventory:2`。最终副本 `slot=2 None`、`slot=6 Bound` 与三步移动序列完全一致，未见复制或标记改写；该边界由 r119 的窄 PASS 取代。
操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-armor-r116-isolation.txt`、`/tmp/qa-armor-r116-char.png`、`/tmp/qa-armor-r116-unequipped.png`、`/tmp/qa-armor-r116-client.log`、`/tmp/qa-armor-r116-readback.txt`、`/tmp/qa-armor-r116-server.strace`、`/tmp/qa-armor-r116-hashes.txt`。


## hx90 护甲穿脱槽位确认 r119（2026-12-11）

普通 QaDecA 现代界面在隔离副本打开背包，对 `slot=2` 的绑定男性布衣右键：临时客户端日志记录 `Inventory:2 -> Equipment:1`，装备成功。随后点击背包 `slot=6` 的另一件男性布衣，日志记录 `Inventory:6 -> Equipment:1`，服务端按交换语义把原装备退回 `slot=6`；再在角色窗护甲位右键，日志记录 `Equipment:1 -> Inventory:2`，当前装备回到背包。

周期保存后停止服务，一次性副本只读为 `slot=2 flags=None`、`slot=6 flags=Bound, Worthless`、女性布衣仍在 `slot=5`，与三步移动序列一致；未出现重复物品，绑定标记随原物品移动。记护甲穿戴、装备交换与卸下窄 `PASS`；未覆盖等级/职业/性别拒绝、拖拽等价路径与双端外观。诊断打印已还原，`--no-incremental` 重建后程序集不含 `MoveDiag`。M02 计数 +1。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-armormove-r119-isolation.txt`、`/tmp/qa-armormove-r119-hover.png`、`/tmp/qa-armormove-r119-armorhover.png`、`/tmp/qa-armormove-r119-client.log`、`/tmp/qa-armormove-r119-readback.txt`、`/tmp/qa-armormove-r119-server.strace`、`/tmp/qa-armormove-r119-hashes.txt`。

## hx90 掉落保护 10 分钟到期前置未成立 r133（2026-12-11）

普通 QaDecA/B 在 r46 同源一次性副本以默认 legacy 界面相邻进入，计划由 A 丢 1 金币后等待超过 10 分钟再由 B 拾取。A 打开背包后点击疑似金币区域与背包格，再用 Shift 点击地面，客户端均无 `CurrencyChanged`/`ItemRemove`，B 也未收到 `ObjectItem`；金币未曾落地，未进入等待与到期验证。

本轮为前置操作未成立，不判保护期规则缺陷，M02 计数不变；到期拾取仍需在可稳定选中金币的界面上重做。操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-protect10-r133-isolation.txt`、`/tmp/qa-protect10-r133-a-inv3.png`、`/tmp/qa-protect10-r133-a.log`、`/tmp/qa-protect10-r133-b.log`、`/tmp/qa-protect10-r133-server.strace`、`/tmp/qa-protect10-r133-hashes.txt`。

## hx90 物品掉落保护与地面清理竞态 r134（2026-12-11）

普通 QaDecA/B 在 r46 同源一次性副本以现代界面相邻进入。A 打开背包选中猪肉（`Pork`）后普通点击地面，在数量框回车确认；双方客户端均收到 `ObjectItem`/`DataObjectItem`。B 立即点击地面物品，客户端无 `ItemsGained`/`ObjectRemove`，符合保护期拒绝。

等待约 11 分 20 秒后 B 再次点击同一位置，客户端只收到 `ObjectRemove`/`DataObjectRemove`，没有 `ItemsGained` 或 `ItemsChanged`；停止服务后一次性副本中 A、B 均无该 Pork 条目。说明地面物品在保护期到期前后的清理中已被移除，B 未曾拾取，本轮无法区分“到期放行”与“先被清理”。

因此不判保护规则缺陷，M02 计数不变；需要在清理周期内改用更早到期观察（如通过队友 2 分钟）或读服务端清理参数后再测。操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-itemprotect-r134-isolation.txt`、`/tmp/qa-itemprotect-r134-b-world.png`、`/tmp/qa-itemprotect-r134-b-early.png`、`/tmp/qa-itemprotect-r134-b-late.png`、`/tmp/qa-itemprotect-r134-a.log`、`/tmp/qa-itemprotect-r134-b.log`、`/tmp/qa-itemprotect-r134-readback.txt`、`/tmp/qa-itemprotect-r134-server.strace`、`/tmp/qa-itemprotect-r134-hashes.txt`。

## hx90 武器更换双端外观同步 r136（2026-12-11）

普通 QaDecA/B 在 r46 同源一次性副本以现代界面相邻进入。A 打开背包对 Wood Sword 槽位（背包第 2 格）右键，客户端收到 `ObjectPlayer`/`DataObjectPlayer`；B 端同一时刻也记录 A 的 `ObjectPlayer`/`DataObjectPlayer`，随后 A 的 PlayerView 武器由 `M-Weapon11.Zl` 变为 `M-Weapon1.Zl`，B 端截图可见手持武器变化。

周期保存后停止服务，一次性副本显示 A 的 `Wood Sword` 位于装备槽 `1000`。该轮证明换武器后外观更新能实时广播到相邻客户端并持久化，记窄 `PASS`；未覆盖护甲/发型/变身、视野外加入时同步与不同性别模型，M02 计数 +1。

操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-appear2-r136-isolation.txt`、`/tmp/qa-appear2-r136-a-inv.png`、`/tmp/qa-appear2-r136-b-after.png`、`/tmp/qa-appear2-r136-a.log`、`/tmp/qa-appear2-r136-b.log`、`/tmp/qa-appear2-r136-readback.txt`、`/tmp/qa-appear2-r136-server.strace`、`/tmp/qa-appear2-r136-hashes.txt`。

## hx90 锁定物品交易校验静态发现 BUG-020（2026-12-11）

核对锁定相关服务端路径时发现不对称：丢弃（约 8646 行）、`NPCSell`（约 10566 行）、分解（约 10672 行）与 `ItemDelete`（约 8332 行）均显式拒绝 `UserItemFlags.Locked`，但 `TradeAddItem`（约 10029–10036 行）只拒绝 `Bound`、`!Info.CanTrade` 与 `Marriage`，没有锁定判断。

据此登记 **BUG-020 OPEN**（P2，服务端校验缺口，静态路径）。按本轮不做疑似漏洞利用的约束，未实际把锁定物品放入交易或成交，也未验证客户端是否先行拦截；M02 BUG 计数 +1，PASS 不变。证据：`ServerLibrary/Models/PlayerObject.cs` 上述路径；无运行期证据。

## 2026-12-20 continuous route supplement

- The same isolated ServerCore and real EI clients were retained after M01. A GM client was launched from the disposable Admin account and the intended `@givegold`/`@make` setup commands were submitted through the chat path.
- The server and sanitized GM logs contain no verifiable `GIVE GOLD`, `ItemsGained`, or target item result, and the player screenshot does not prove the intended inventory contents. This setup attempt is therefore **not counted** as M02 evidence and no player asset state was inferred from it.
- Existing M02 evidence remains authoritative: narrow PASS results for equipment, split/merge, ground drop/pickup, lock, armor, gold protection, appearance sync, and potion sale; `EXPECTED_REJECT` for bound sale and BUG-020 OPEN for the static locked trade check. The full ordinary resource matrix remains `BLOCKED`.
