# M14 hx90 NPC 与商店验收记录

## 当前结果（2026-12-05）

M14 保持 `IN_PROGRESS`。本轮只操作 QaDecB 普通 UI；全图 NPC 扫描和多数服务类闭环尚未执行。

| 项目 | 结果 | 证据 |
|---|---|---|
| 比奇 NPC 对话可达、中文渲染 | PASS；未见韩文残留 | [NPC/商店 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m14-npc/2026-12-05-hx90-r01/README.md) |
| 购买子页与商品列表 | PASS；木剑、匕首、青铜剑、乌木剑、短剑的中文名称及标价可见 | [NPC/商店 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m14-npc/2026-12-05-hx90-r01/README.md) |
| 金币不足时购买 | EXPECTED_REJECT；金币 0 时未产生 NPCBuy、未扣款或入包 | [NPC/商店 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m14-npc/2026-12-05-hx90-r01/README.md) |
| 关闭商店/NPC 对话不穿透 | PASS；关闭前后坐标 `[405,370]` 不变 | [取消不移动 r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m14-npc/2026-12-05-hx90-r02/README.md) |
| QaDec 当前角色出售闭环 | BLOCKED；当前背包没有可售物、金币为 0 | [M02 资源阻塞](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m02-items/2026-12-04-hx90-r01/README.md) |
| PC 中文客户端独立木剑出售 | PASS（独立 HX90 专项证据，不计入 QaDec 当前角色用例）；普通 Admin=False，木剑 1→0，金币 5,000→5,025 | [出售复测 r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/npc-shops/2026-12-03-ordinary-weapon-sale-r02/README.md)（公开归档 `c0d465e890f6`） |

## 未测项

全量约 230 个 NPC 扫描、各城镇服务类别、购买/出售/修理/仓库/传送等完整交易闭环、远距离交互拦截与多商品价格对账均未完成。独立 PC 中文出售证据不替代 QaDec 当前角色的出售验收。

## 范围

没有使用 GM 命令、没有修改物品/金币或数据库、没有公开原始日志。M14 当前没有确认新 BUG。
## hx90 普通 NPC 对话续测（2026-12-06）

QaDecA 在比奇城通过普通点击打开 NPC 对话。客户端日志记录 `NPCLegacy call object=51 throttled=False`、`NPCResponse`；截图确认对话窗口有非空文本、多个选项和结束控件。点击一个选项后日志记录 `button id=1` 与新的 `NPCResponse`，画面进入鞋类子页，列出草鞋、皮靴、五彩鞋及“前一步”。本轮未购买或修改物品/金币，未使用 GM。
## hx90 六面神石/传送服务入口预检（2026-12-06）

QaDecA 在比奇地图通过普通鼠标点击向资料坐标 `(498,465)` 的六面神石方向步行，客户端产生多次 `DataObjectLocation`/`ObjectMove`。本轮未收到六面神石 `ObjectNPC` 对象，也未产生 `NPCLegacy`、`NPCCall` 或 `NPCResponse`，因此没有打开传送服务页面、没有扣金币、没有切图。六面神石传送、取消不移动、金币不足拒绝和其他城镇服务仍未验收；未使用 GM、未修改数据库或资产，未登记 BUG。

证据：`/tmp/qa-r16-a-before-npc.png`、`/tmp/qa-r16-a-near-service.png`、客户端 `client-A.log`、ServerCore `/tmp/zircon-hx90-qa-server-20261206-r16.log`。
## hx90 怡美普通对话续测（2026-12-08）

QaDecA 在同一比奇县场景通过普通鼠标点击命中怡美 `ObjectID=40`（日志同时列出店员 `39`、图书管理员 `47`、慧媛 `51`）。日志记录 `NPCLegacy call object=40 throttled=False` 与 `NPCResponse`；直接截图确认 NPC 窗口打开，含非空内容和多个选项，地图仍可见。点击第一项后窗口仍保持原选项列表，未出现新的 `NPCResponse` 或可见页面变化，因此仅将怡美对话入口记为 PASS，选项脚本链保持未验收。未购买、未修改物品/金币，未使用 GM。

证据：`/tmp/qa-r23-a-npc-base.png`、`/tmp/qa-r23-a-librarian.png`、`/tmp/qa-r23-a-ima-option.png`、客户端 `client-A.log`；ServerCore `1405941`、QaDecA `1406568`，7000/3000 已释放。实际命中对象以日志为准，`/tmp/qa-r23-a-librarian.png` 文件名不代表图书管理员已命中。
## hx90 店员普通点击未触发预检（2026-12-08）

同一比奇县场景中，客户端日志确认店员 `ObjectID=39 Cell=(470,424)`。QaDecA 对截图中的店员位置及相邻位置各执行一次普通点击；两次直接截图均显示地图/HUD 保持可见，没有 NPC 对话或商店窗口，客户端日志没有 `NPCLegacy`、`NPCResponse` 或 `NPCBuy`。由于精灵命中区域与点击坐标可能存在误差，本轮只记为当前普通 UI 路径未触发 `BLOCKED`，不判定店员脚本缺陷，也未进行购买或金币操作。

证据：`/tmp/qa-r24-a-base.png`、`/tmp/qa-r24-a-shopkeeper.png`、`/tmp/qa-r24-a-shopkeeper-near.png`、客户端 `client-A.log`；ServerCore `1428973`、QaDecA `1430145`，7000/3000 已释放。
## hx90 图书管理员点击映射阻塞（2026-12-08）

本轮日志再次确认图书管理员为 `ObjectID=47 Cell=(473,428)`，怡美为 `ObjectID=40 Cell=(480,407)`。按截图中图书管理员的视觉位置点击后，实际日志再次产生 `NPCLegacy call object=40` 与 `NPCResponse`，未产生 `ObjectID=47` 请求；截图因此仍是怡美对话。该结果只证明当前截图坐标到 NPC 精灵的映射无法可靠命中图书管理员，未新增 NPC 对话 PASS，也不判定服务脚本缺陷。

证据：`/tmp/qa-r25-a-base.png`、`/tmp/qa-r25-a-librarian.png`、客户端 `client-A.log`；ServerCore `1453158`、QaDecA `1453892`，7000/3000 已释放。
## hx90 图书管理员精确几何复核（2026-12-08）

独立读取 `MapView.CellToScreen` 与对象基线公式后复算：初始视口 `1400×900`、中心 `(477,410)`、范围 `(16,16)` 时，图书管理员 cell `(473,428)` 的对象基线约为 `(484,1008)`，位于画面下方；怡美 cell `(480,407)` 的对象基线约为 `(820,336)`，对应此前反复误点的位置。普通地图点击尝试将角色向南移动后未取得独立的新玩家坐标/中心变化，无法证明目标已进入视口；本轮不再盲点，不新增 PASS。该结果将图书管理员项维持为目标不可达/点击映射 `BLOCKED`，不判脚本缺陷。

证据：`/tmp/qa-r34-a-base.png`、`/tmp/qa-r34-a-moved-south.png`、`GodotClient/Scripts/MapView.cs`、`MapObjectNode.cs`；ServerCore `1657291`、QaDecA `1658717`，7000/3000 已释放。
## hx90 比奇啊康修理入口未命中（2026-12-08）

静态 NPC 索引显示比奇 `啊康` `ObjectID=13`、Cell `(402,356)` 提供武器买卖、普通修理和特殊修理；本轮复用普通 QaDecA 正常进入比奇后，当前对象列表只有店员 `39`、图书管理员 `47`、慧媛 `51`、怡美 `40`，未出现 `ObjectID=13`。截图中可见的铁匠外观点击一次未产生 `NPCLegacy`、`NPCResponse` 或修理窗口，未重复盲点。啊康修理页与修理动作保持 `BLOCKED`，不判定脚本缺陷。

证据：`/tmp/qa-r59-a-world.png`、`/tmp/qa-r59-a-blacksmith-click.png`、客户端 `client-A.log`；ServerCore `2277821`、QaDecA `2278563`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 专用隔离副本 NPC 点击坐标未对齐（2026-12-08）

在专用隔离副本中启动 QaDecA 时请求窗口分辨率 `1400×900`，但实际 X 窗口几何仍为 `800×600`。截图读取器将左侧可见 NPC 估为 `(35,137)`；点击该屏幕点后后图确认命中的是一头牛，客户端出现普通 `C.Attack/ObjectAttack/ObjectStruck/HealthChanged`，没有 `NPCLegacy/NPCCall/NPCResponse/NPCBuy`。本轮不构成 NPC 入口证据，也不判 NPC 功能 BUG；记为截图与实际窗口坐标映射未证实，M14 保持未验收。点击只在可丢弃隔离副本中触发普通战斗，未使用 GM、未操作 NPC/商店或改数据库；端口已释放。

证据：`/tmp/qa-isolated-m14-npc-before.png`、`/tmp/qa-isolated-m14-npc-after.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m14-npc.log`；实际窗口几何 `800×600`。
## hx90 专用隔离副本 NPC 对象下发未形成实机链路（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，使用普通 QaDecA 登录比奇县。服务端启动日志静态列出比奇 19 个 NPC（含店员、怡美、图书管理员和六面神石），但客户端从进入世界到停止期间没有收到或记录任何 `ObjectNPC`，只有玩家数据、`BuffChanged`、Ping/PingResponse；因此没有可供普通点击的 NPC 对象，也没有 `NPCLegacy`、`NPCResponse`、`NPCBuy` 或服务端 NPC 操作结果。

客户端日志同时记录 `MapView` 首帧绘制 480 格、缺失贴图计数为 0，但实机截图 `/tmp/qa-isolated-m14-npc-live-before.png` 捕获为黑屏，无法从视觉上独立确认玩家、NPC 或对话窗。未盲点、未发动攻击、未购买、未修改资产或数据库；本轮不把服务端静态 NPC 列表当作实机 PASS，不判定服务端脚本 BUG。M14 普通 NPC 脚本链、全图扫描和服务闭环继续 `IN_PROGRESS`。

证据：`/tmp/qa-isolated-m14-npc-live-before.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m14-npc-live-A.log`、`/tmp/zircon-m00-isolated.VguFtc/server-m14-npc-live.log`；停止后 7000/3000/17000/17001 均无监听，无 QA Godot/ServerCore 残留。
## hx90 专用隔离副本 NPC 视野复测仍无 ObjectNPC（2026-12-09）

在独立 `Xvfb :107` 上启动唯一 loopback ServerCore 与普通 QaDecA。客户端进入地图 1 后收到猪/牛等 `ObjectMonster`，玩家位置为 `(311,297)`；服务端当前地图 1 的 NPC 静态坐标约为 `(363,176)` 至 `(403,214)`，超出初始视野。随后仅用普通方向键向 NPC 区域移动，客户端产生 `DataObjectLocation`/`ObjectMove`，但整个运行期间仍没有 `ObjectNPC`/`OnObjectNPC`、`NPCLegacy`、`NPCResponse` 或 `NPCBuy`。截图保持世界/HUD，没有对话窗口；未购买、未修理、未修改资产或数据库。

本轮只证明当前隔离地图的 NPC 对象未进入客户端可点击链路，不能把服务端静态 NPC 列表当作实机入口 PASS；M14 统计不变，NPC 脚本链、全图扫描和服务闭环继续 `IN_PROGRESS`。System.db 保持 `511595c3…dda865`；Users.db 结束为隔离登录写入 `770fb901…592c3bd`。ServerCore、客户端、Xvfb 和 17000/17001 已停止。证据：`/tmp/qa-m14-npc-retry-moved.png`、`client-m14-npc-retry.log`、`server-m14-npc-retry.log`。

## hx90 普通鼠标路径接近地图 1 NPC 的复测边界（2026-12-09）

只读源码确认 NPC 成功 Spawn 后，`AddAllObjects` 会按同地图且 `MaxViewRange=18` 调用 `AddObject`，继而由 `NPCObject.GetInfoPacket` 下发 `S.ObjectNPC`；NPC 自身等级/任务/职业要求也可使 `CanBeSeenBy` 返回 false。客户端 `ServerConnection.Process(S.ObjectNPC)` 会触发 `OnObjectNPC` 并创建场景对象。既有日志中地图 1 NPC 坐标约为 `(363,176)`–`(403,214)`，QaDecA 初始 `(311,297)`，因此此前方向键复测没有进入 NPC 视野的直接坐标证据。

本轮在唯一隔离 ServerCore（`/tmp/zircon-m00-isolated.VguFtc`，仅 `127.0.0.1:17000/17001`）上使用普通 QaDecA 和正常鼠标输入，在独立 `Xvfb :114`、实际窗口 `800×600` 中反复点击世界区域。客户端成功 `StartGame`，初始位置 `(312,297)`；脚本运行 24 次普通点击后仅记录 5 组 `DataObjectLocation/ObjectMove`，没有位置坐标回执，无法证明已进入 18 格 NPC 视野。客户端/服务端均无 `ObjectNPC`、`OnObjectNPC`、`NPCLegacy`、`NPCResponse` 或 `NPCBuy`。前后截图显示角色仍在地图世界，未见 NPC 对话窗。System.db 与客户端副本 hash 均为 `511595c3…dda865`；未购买、修理或改变资产。

结论：本次鼠标移动没有给出精确终点，NPC 未下发现象仍不能归因为服务端故障；M14 统计不变、NPC 实机链路继续 `IN_PROGRESS`。后续应先以正常操作取得可核对的位置变化，再在进入 18 格范围后检查 `ObjectNPC`，不得使用 `--npc-audit`（其实现依赖 GM `@move`）。证据：`/tmp/qa-m14-npc-mouse-before.png`、`/tmp/qa-m14-npc-mouse-after.png`、`client-m14-npc-mouse.log`、`server-m14-npc-mouse.log`、`run-m14-npc-mouse.log`；结束后 ServerCore、客户端、Xvfb 与目标端口均已清理。

## hx90 普通方向键接近地图 1 NPC 的分段复测边界（2026-12-09）

在唯一隔离 ServerCore 和普通 QaDecA 上，以独立 `Xvfb :114`、实际窗口 `800×600` 进行正常方向键输入：40 次 `Up`，随后 20 次 `Right`，分段保存进入世界、40 次上移、上移加右移三张截图。客户端日志初始位置为 `(312,297)`；期间出现大量 `UserLocation`，但本客户端日志没有打印每个 `UserLocation` 的坐标，只记录 4 组 `DataObjectLocation/ObjectMove`。三张截图中只有中后段能读到约 `[312,297]`/`[313,297]`，首张为黑屏，未形成可证明已抵达地图 1 NPC `(363,176)`–`(403,214)` 18 格范围的独立位置证据。

整个运行期间客户端没有 `ObjectNPC`/`OnObjectNPC`/`NPCLegacy`/`NPCResponse`/`NPCBuy`，服务端也没有 NPC 操作结果；末张截图没有可见 NPC 或对话窗口。未购买、修理、传送或改变资产/数据库。System.db 两份 hash 均为 `511595c3…dda865`，结束时 ServerCore、客户端、Xvfb 与 `17000/17001` 已清理。

结论：本轮仍无法区分“未进入 NPC 可见范围”和“对象下发链路未触发”，不新增 PASS、BUG 或计数；M14 保持 `IN_PROGRESS`。证据：`/tmp/qa-m14-npc-keys-before.png`、`/tmp/qa-m14-npc-keys-up40.png`、`/tmp/qa-m14-npc-keys-up40-right20.png`、`client-m14-npc-keys.log`、`server-m14-npc-keys.log`。

## hx90 普通大地图 NPC 标记自动寻路边界（2026-12-09）

只读隔离导出确认当前 `Bichon Town`（地图索引 1）与 `Lost Paradise`（地图索引 5）的 `CanAutoPath=false`。服务端 `AutoPathService.Process` 在该条件下会失败并清空路线；服务端 NPC 门槛仍为空，不能用自动寻路绕过地图能力开关。

本轮唯一隔离 ServerCore 仅监听 `127.0.0.1:17000/17001`，普通 QaDecA 进入地图 1 后按 `Tab` 打开正常大地图。地图截图可见 NPC 标记群；在约 `(650,435)` 处执行一次普通双击。客户端收到 `AutoPathChanged`，但 30 秒等待期间 HUD 坐标仍约 `[312,297]`，无可见路线进度或 NPC/对话窗口；客户端全程无 `ObjectNPC`、`OnObjectNPC`、`NPCLegacy`、`NPCResponse`、`NPCBuy`。源码还显示大地图单击释放会发送 `TeleportRing`，双击发送 `AutoPathStart`，本轮视觉点击不能单独把两个动作归并为有效自动寻路。

结论：普通 NPC 标记入口与 `AutoPathChanged` 包的窄范围证据成立，但目标地图关闭自动寻路且没有移动/NPC 对象结果，M14 计数不变、完整 NPC/商店服务链继续 `IN_PROGRESS`，不判 BUG。证据：`/tmp/qa-m14-route-bigmap-before.png`、`/tmp/qa-m14-route-after-doubleclick.png`、`/tmp/qa-m14-route-wait30.png`、`client-m14-route.log`、`server-m14-route.log`、隔离 `MapInfo.json`；结束后服务、客户端、Xvfb 与目标端口已清理。
## hx90 普通 QaDecB 杂货商点击与商店前置复核 r1（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 的唯一 loopback ServerCore 上，以普通 `QaDecB`、独立 `XDG_DATA_HOME=/tmp/qa-m14-shop-r1-data` 和 `Xvfb :148` 进入默认 legacy UI。客户端从隔离 `client-root/Data/` 加载 System.db，`StartGame=Success`，初始位置 `(449,390)`。普通方向键向下接近主城商店区域后，客户端真实收到并创建 `杂货商 ObjectID=37 Cell=(450,413)`；此前同屏也有 `金氏 ObjectID=43`。

按正常鼠标点击尝试命中杂货商时，截图坐标映射连续命中 `金氏 ObjectID=43`，日志出现两次 `NPCLegacy call object=43` 和 `NPCResponse`，窗口显示“买肉/卖肉”肉店对话，不是杂货商货架。使用正常 Escape/窗口关闭路径结束对话，再次点击校准点仍命中金氏。全程没有 `NPCBuy`、`NPCSell`、购买/出售、物品变化或金币变化；未点击交易控件，未使用 GM、协议注入或人工改库。

结论：本轮证明普通 NPC 对象下发和金氏对话链可达，但杂货商货架与商品列表未形成可归因实机证据，M14 商店货架子项保持未验收/`IN_PROGRESS`，不新增 PASS、EXPECTED_REJECT 或 BUG。证据：`/tmp/qa-m14-shop-r1-window-before.png`、`/tmp/qa-m14-shop-r1-window-after-down20.png`、`/tmp/qa-m14-shop-r1-window-shop-open.png`、`/tmp/qa-m14-shop-r1-window-near-grocery.png`、`/tmp/qa-m14-shop-r1-window-grocery-click-corrected.png`、`/tmp/qa-m14-shop-r1-window-after-escape.png`、`/tmp/qa-m14-shop-r1-run.txt`、`/tmp/qa-m14-shop-r1-server.log`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m14-shop-r1.log`。运行后 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` SHA-256 为 `311485d709599094906498084dc25f8cbaf56e5daa1df622d71565308d22cd89`；17000/17001、ServerCore、GodotClient 和 Xvfb 均已释放。
## hx90 普通 QaDecB 杂货商商品页真实点击复核 r3（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 重启唯一 loopback ServerCore 后，以普通 `QaDecB`、默认 legacy UI、`Xvfb :152` 和独立 `XDG_DATA_HOME=/tmp/qa-m14-shop-r3-data` 登录。ServerCore 实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`；`strace` 直接记录打开隔离 `Database/System.db` 与 `Database/Users.db`。客户端 `StartGame=Success`，初始位置 `(449,406)`；服务端/客户端下发 `杂货商 ObjectID=37 Cell=(450,413)` 与 `金氏 ObjectID=43 Cell=(446,405)`。

普通方向键/鼠标移动后 HUD 坐标为 `(450,407)`。按 `MapView.CellToScreen` 的 48×32 格距计算目标格点击点，在避开底部 HUD 的 `(400,430)` 执行一次普通左键，客户端日志出现 `NPCLegacy call object=37`、`NPCResponse`。再正常点击“购买物品”选项，日志出现 `NPCLegacy button id=1` 与 `NPCResponse`；截图显示“商品”页、商品名称及标价（自由通行证 50、随机传送卷 100）。没有点击商品格或购买控件；无 `NPCBuy`、`NPCSell`、`GoldUpdate`、`ItemsGained`、`ItemMove`，没有购买确认框。按 Escape 关闭对话并返回世界。

另有一次带 `--interaction-audit` 的诊断启动尝试被发现会由源码自动合成点击，该尝试立即停止且不纳入结果；唯一 ServerCore 停止并重启后，接受的 r3 使用无审计参数及普通键盘/鼠标。之前计算点 `(448,450)` 实际落在底部 HUD，无 NPC 事件，也不计入 NPC 结果。

结论：新增窄范围 PASS 1：普通玩家正确命中杂货商、打开并可见商品页；这不证明购买扣款、商品入包、多页价格、出售或 M14 全模块通过。M14 保持 `IN_PROGRESS`。运行后 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` SHA-256 为 `aad2c326938508b319f5bbed90a1e29f42ba5f2bfba0006dcd6144295db9ff56`；17000/17001、ServerCore、GodotClient 与 Xvfb 均已清理。

证据：`/tmp/qa-m14-shop-r3-screens/before.png`、`after-right-down3.png`、`shop-click-r2.png`、`shop-shelf.png`、`shop-closed.png`、`/tmp/qa-m14-shop-r3-run.txt`、`/tmp/qa-m14-shop-r3-server.strace`、`/tmp/qa-m14-shop-r3-server.log`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m14-shop-r3.log`。
## hx90 普通 QaDecB 杂货商金币不足购买拒绝复核 r1（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，普通 `QaDecB`（`Admin=False`）、默认 legacy UI、`Xvfb :154`、独立 `XDG_DATA_HOME=/tmp/qa-m14-shop-reject-r1-data` 登录比奇。ServerCore 实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`；`strace` 直接记录打开隔离 `Database/System.db` 与 `Database/Users.db`。客户端收到 `杂货商 ObjectID=37 Cell=(450,413)`，进入位置约 `(448,408)`。

普通左键点击 `(400,430)` 命中杂货商并收到 `NPCResponse`；普通点击“购买物品”进入商品页，显示“自由通行证 50”和“随机传送卷 100”。普通点击第一件商品后，再点击货架勾号购买控件 `(148,481)`，客户端明确显示：`你没有足够的Gold来购买‘自由通行证’。` 没有 `NPCBuy`、`NPCSell`、金币更新或 `ItemsGained/ItemMove` 事件，服务端仅记录对象 37 的 NPC 调用，无购买完成记录；未发生扣款、入包或数据库资产变化。

结论：这是对 M14 既有“金币不足购买” `EXPECTED_REJECT` 的普通玩家直达复核，不新增计数；M14 仍为 `PASS 8 / EXPECTED_REJECT 1 / KNOWN_LIMIT 0 / BUG 0 / BLOCKED 5`，不把拒绝误记为交易 PASS。未使用 GM、自动诊断参数、协议注入或人工改库。结束时 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` SHA-256 为 `db9c13fd050c4ce2c25cce30e415a2758b42d42ebf5908f9ee5365ee077662d0`；服务、客户端、Xvfb 和目标端口已清理。

证据：`/tmp/qa-m14-shop-reject-r1-screens/before.png`、`grocery-click.png`、`shop-shelf.png`、`/tmp/qa-m14-shop-reject-r1-before-buy.png`、`/tmp/qa-m14-shop-reject-r1-after-buy.png`、`/tmp/qa-m14-shop-reject-r1-run.txt`、`/tmp/qa-m14-shop-reject-r1-server.strace`、`/tmp/qa-m14-shop-reject-r1-server.log`、`/tmp/qa-m14-shop-reject-r1-events.txt`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m14-shop-reject-r1.log`。
## hx90 普通 NPC 对话子页与返回边界复核 r1（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，`strace` 直接记录隔离 `Database/System.db`/`Users.db`。普通 QaDecB（`Admin=False`）使用默认 EI UI、独立 `Xvfb :151`、独立 `XDG_DATA_HOME` 和临时资源根登录；`StartGame=Success`，进入约 `(444,399)`，地图 `1→0`，`MapView 800x800`，附近下发金氏 `ObjectID=43 Cell=(446,405)` 与杂货商 `ObjectID=37 Cell=(450,413)`。

第一次普通点击未形成可归因事件；随后正常 `Down×10` 调整视野，在可见 NPC 身体位置再次普通点击，客户端记录 `NPCLegacy call object=43`、`NPCResponse`。初始页显示“买肉/卖肉/对今日的任务进行了解/结束”。普通点击非资产选项后记录 `NPCLegacy button id=3` 和第二次 `NPCResponse`；子页截图显示非空中文对话文本及“结束”返回选项。普通点击该选项后对话关闭，世界/HUD 恢复；全程没有 `NPCBuy`、`NPCSell` 或物品/金币事件。

结论：新增窄范围 `PASS 1`：普通 NPC 对话 → 非资产子页 → 正常结束返回世界/HUD。该证据不替代购买、出售、修理、仓库、传送、价格对账或全量 NPC 扫描，M14 保持 `IN_PROGRESS`。未使用 GM、协议注入、诊断审计参数或人工改库；结束 `System.db` SHA-256 为 `511595c3…dda865`，`Users.db` SHA-256 为 `4b37f876…7eb35`，服务、客户端、Xvfb 与目标端口已清理。

证据：`/tmp/qa-m14-npc-backtrack-r1-run.txt`、`/tmp/qa-m14-npc-backtrack-r1-server.strace`、`/tmp/qa-m14-npc-backtrack-r1-server.log`、`/tmp/qa-m14-npc-backtrack-r1-server-cwd.txt`、`/tmp/qa-m14-npc-backtrack-r1-db-paths.txt`、`/tmp/qa-m14-npc-backtrack-r1-screens/before.png`、`npc-open-2.png`、`subpage.png`、`back.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m14-npc-backtrack-r1.log`。
## hx90 普通 QaDecB 出售前置与杂货商路径复核 r1（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore；实际 CWD 为临时副本，仅监听 `127.0.0.1:17000/17001`，`strace` 直接记录隔离 `Database/System.db` 与 `Database/Users.db`。普通 `QaDecB`（`Admin=False`）使用默认 legacy EI UI、独立 `Xvfb :169`、独立 `XDG_DATA_HOME=/tmp/qa-m14-sale-r1-data` 和临时资源根登录；`StartGame=Success`，位置 `(444,402)`，客户端收到杂货商 `ObjectID=37 Cell=(450,413)` 与金氏 `ObjectID=43 Cell=(446,405)`。

普通按 `W` 打开背包；对截图中多个可见格执行窗口内悬停与一次普通点击，未出现 Tooltip、物品名称、绑定状态或可归因选中标签。图标无法唯一识别为木剑或其它可售物，因此没有点击未知物品、没有切换出售模式、没有提交 `NPCSell`。随后按正常方向键接近 NPC；在重新核对截图后对可见精灵执行一次普通点击，客户端与服务端均记录命中金氏 `object=43`/`NPCResponse`，对话为“买肉/卖肉”，不是杂货商出售页面；全程没有 `NPCSell`、`GoldUpdate`、`ItemsGained` 或 `ItemMove`。

结论：普通登录、隔离 CWD/监听/数据库路径、背包入口和 NPC 对话链成立，但当前轮仍没有可读且可归因的可售物，也没有杂货商出售入口。M14 当前角色出售继续 `BLOCKED`，不判出售功能失败、`EXPECTED_REJECT` 或 BUG；PC 中文专项 `SaleAudit` 证据不并入 QaDec 结果。运行后隔离 `System.db` SHA-256 仍为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` 结束 hash 为 `6c657d8d…25dbdfb`；ServerCore、客户端、Xvfb 和 `17000/17001` 均已清理。

证据：`/tmp/qa-m14-sale-r1-before.png`、`/tmp/qa-m14-sale-r1-inventory-w.png`、`/tmp/qa-m14-sale-r1-hover-check.png`、`/tmp/qa-m14-sale-r1-selected-slot5.png`、`/tmp/qa-m14-sale-r1-grocery-click-corrected.png`、`/tmp/qa-m14-sale-r1-exit-confirm.png`、`/tmp/qa-m14-sale-r1-server.strace`、`/tmp/qa-m14-sale-r1-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m14-sale-r1-users-after.txt`。
## hx90 普通 QaDecB 金氏“卖肉”出售模式入口复核 r1（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，`strace` 记录隔离 `Database/System.db` 与 `Database/Users.db`。普通 `QaDecB`（`Admin=False`）使用默认 legacy EI UI、独立 `Xvfb :172`、独立 `XDG_DATA_HOME=/tmp/qa-m14-sale-mode-r1-data` 登录；`StartGame=Success`，位置 `(447,403)`，客户端收到金氏 `ObjectID=43 Cell=(446,405)` 与杂货商 `ObjectID=37 Cell=(450,413)`。

按截图估点 `(400,263)` 未触发 NPC 事件，不计命中。随后使用既有普通 UI 校准点 `(98,188)` 命中金氏，客户端记录 `NPCLegacy call object=43` 并收到 `NPCResponse`；对话显示“买肉/卖肉”。之后两次在可见“卖肉”文字附近执行普通左键，客户端和服务端均无新的 `NPCLegacy button`、`NPCResponse`、`NPCSell`、背包出售模式或资产事件；对话仍保持打开。未选择任何物品，未点击出售提交，不把未确认的点击结果解释为产品拒绝或出售功能失败。

结论：本轮只证明普通 NPC 对话页可达；“卖肉”选项到出售模式的输入归因仍 `BLOCKED`，M14 统计不变，不新增 PASS、EXPECTED_REJECT 或 BUG。正常 `Alt+Q` 确认退出并点击 YES，客户端监督进程退出码 0；结束后 `System.db` SHA-256 仍为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` 为 `a03588eb…4a7526`。ServerCore、Godot、Xvfb 与 `17000/17001` 均清理；未用 GM、协议注入、自动审计参数或人工改库。

证据：`/tmp/qa-m14-sale-mode-r1-world.png`、`/tmp/qa-m14-sale-mode-r1-jin-dialog-corrected.png`、`/tmp/qa-m14-sale-mode-r1-sell-mode.png`、`/tmp/qa-m14-sale-mode-r1-sell-option-retry.png`、`/tmp/qa-m14-sale-mode-r1-exit-confirm.png`、`/tmp/qa-m14-sale-mode-r1-server.strace`、`/tmp/qa-m14-sale-mode-r1-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m14-sale-mode-r1-db-hashes.txt`。
## hx90 QaDecB 金氏关闭不穿透用例前置未满足复测 r1（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`；普通 QaDecB 使用默认 legacy UI、独立 `Xvfb :183`、`XDG_DATA_HOME=/tmp/qa-m14-close-r1-data` 登录，`StartGame=Success`，实际玩家位置 `(428,399)`。服务端/客户端记录金氏 `ObjectID=43 Cell=(446,405)`，strace 记录隔离 `Database/System.db` 与 `Database/Users.db`。

本轮基于 `MapView.CellToScreen` 的实际 800×600 视口判断，金氏对象位于当前可视区之外；基线截图也未能确认金氏精灵。为避免点击黑区或猜测屏幕坐标，未执行 NPC 点击、对话关闭或资产操作。未产生本轮 `NPCLegacy`/`NPCResponse`/关闭事件，不能对“不穿透移动”作 PASS/BUG 结论。

结论：M14 T-03 金氏关闭不穿透用例前置未满足，统计不变；未使用 GM、自动审计、协议注入或人工改库。服务、客户端、Xvfb 与 `17000/17001` 均清理。证据：`/tmp/qa-m14-close-r1-screens/b-before.png`、`/tmp/qa-m14-close-r1-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m14-close-r1-server.strace`、`/tmp/qa-m14-close-r1-db-hashes.txt`。
## hx90 QaDecB 金氏对话关闭不穿透复测 r2（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 的唯一 loopback ServerCore 上使用普通 QaDecB（`Admin=False`）、默认 legacy UI、`Xvfb :189` 与 `XDG_DATA_HOME=/tmp/qa-m14-focus-r2-data` 登录。服务端实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`；客户端隔离 System.db 加载成功，`StartGame=Success`，出生 `(418,396)`。普通 `windowfocus` + 方向键从当前区域接近比奇县金氏 `ObjectID=43 Cell=(446,405)`；路线中先确认杂货商 `ObjectID=37 Cell=(450,413)` 与金氏对象下发，随后 QaDecB HUD 约 `(441,403)`、金氏精灵可见。

依据当前 MapView 中心与 `CellToScreen(cellX, cellY, true)` 独立复算金氏基线点 `(616,346)`，普通左键命中后客户端记录 `NPCLegacy call object=43 throttled=False` 并收到 `NPCResponse`。未选择“买肉/卖肉”，未点击交易页或物品槽，未修改资产。普通点击对话窗口关闭 X 后截图确认对话关闭，HUD 仍为 `(441,403)`，画面角色仍在摊位旁；日志在该关闭动作后没有 `UserLocation`、`C.Move` 或新 NPCResponse。该结果复核 M14 T-03 的关闭不穿透边界；此用例已有窄 PASS 计数，本轮不重复加计数，也不外推出售功能。

退出阶段 QaDecB 普通 `Alt+Q` 打开确认框；普通点击/键盘确认未使进程正常结束，最终通过监督器停止该客户端。ServerCore、客户端、Xvfb 与 `17000/17001` 均清理。结束 System.db SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，Users.db 为一次性隔离登录/移动写入。证据：`/tmp/qa-m14-focus-r2-screens/step-13.png`、`near-jin-down5.png`、`step-23.png`、`jin-click-corrected.png`、`jin-dialog-closed.png`、`/tmp/qa-m14-focus-r2-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m14-focus-r2-server.strace`、`/tmp/qa-m14-focus-r2-db-hashes.txt`。

## hx90 啊康武器店与怡美防具店对话/商店页复核（复用 r23–r24 证据，2026-12-10）

本轮不新起服务，直接复核本会话早前隔离轮次的直接证据，关闭 M14 中“啊康/怡美映射仍 BLOCKED”的推断：

- 啊康（比奇武器店，`(402,356)`）：r23 中普通 `QaDecA` 由 `(402,344)` 方向键下移到 `(402,355)`，按单元格点击打开对话；菜单逐字为「特殊修理武器 / 请求把剑从手分离 / 对今日任务进行了解 / 结束 / 购买物品」，点击「购买物品」后客户端收到新 `S.NPCResponse` 并打开“商店”列表（木剑 50、匕首 100、青铜剑 500、乌木剑 1,000、短剑 1,000）。
- 怡美（比奇防具店，`(480,407)`）：r23 中普通 `QaDecB` 由 `(402,345)` 步行到 `(480,408)` 后打开对话，菜单含「购买防御工具 / 出售防御工具 / 修理防御工具 / 对今日任务进行了解 / 结束」；r24 按内嵌链接前两字 `(172,104)` 点击后收到 `S.NPCResponse`（`page=34067`、`DialogType=BuySell`），打开 `[变卖]` 页（负重 11/51、金币 0、出售按钮），并实测“无法出售 平民布衣（男），该物品不可出售。”。

结论：M14 新增一项窄 `PASS`——“啊康武器店对话/商品页”；怡美“对话入口”此前已计 PASS，本轮的变卖页与绑定物品拒绝视为该项的证据补强（不重复计数）。NPC 出售成交仍受绑定物品限制（见 M02 r24），店员/图书管理员映射、关闭不穿透等仍未验收。未使用 GM、协议注入或人工改库；两轮 `System.db` 均为 `511595c3…dda865`。

证据：`/tmp/qa-m02-sale-r23-a-shop-current.png`（啊康商店列表）、`/tmp/qa-m02-sale-r23-b-menu.png`（怡美菜单）、`/tmp/qa-m02-sale-r24-b-sellpage.png` 与 `b-selected.png`（变卖页与拒绝提示）、`/tmp/qa-m02-sale-r23-client-A/B.log`、`/tmp/qa-m02-sale-r24-client-B.log`、`/tmp/qa-m02-sale-r23-hashes.txt`、`/tmp/qa-m02-sale-r24-hashes.txt`。

## hx90 杂货商购买自由通行证 r92（2026-12-11）

以 r46 同源一次性副本启动隔离服务，普通 QaDecA 进入比奇后对已知杂货商位置执行普通点击，客户端记录 `NPCLegacy call object=37` 与 `NPCResponse`；点击「购买物品」后收到 `button id=1` 与新 `NPCResponse`，商店页列出「自由通行证 50」「随机传送卷 100」。选中自由通行证并点击购买按钮，数量框默认确认 1，客户端随后收到 `CurrencyChanged` 与 `ItemsGained`。

等待服务端周期保存后停止，一次性副本只读显示 QaDecA 金币 `715→665`（精确扣除 50），背包新增 `Freedom Pass ×1`（`slot=15`，`Locked`），其余物品与金币外资产未见变化。该次单件普通购买记窄 PASS；未覆盖金币不足、购买数量大于 1、随机传送卷或其它 NPC 商店。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-buy-r92-isolation.txt`、`/tmp/qa-buy-r92-dialog.png`、`/tmp/qa-buy-r92-shop.png`、`/tmp/qa-buy-r92-bought.png`、`/tmp/qa-buy-r92-client.log`、`/tmp/qa-buy-r92-readback.txt`、`/tmp/qa-buy-r92-server.strace`、`/tmp/qa-buy-r92-hashes.txt`。

## hx90 杂货商金币不足拒绝 r96（2026-12-11）

以 r46 同源一次性副本启动隔离服务，普通 QaDecB（金币 0）点击杂货商对象 37，打开「购买物品」商品页，选择 100 金币的随机传送卷并点击购买。客户端未弹数量框，底部系统消息显示「你没有足够的 Gold 来购买随机传送卷。」；日志没有 `ItemsGained` 或 `CurrencyChanged`。

停服后一次性副本只读确认 QaDecB 金币仍 0，背包没有随机传送卷，既有绑定物品不变。该次超余额购买记窄 `EXPECTED_REJECT`；与 NPC r01 的零金币拒绝同类，不重复计数。未覆盖边界金额、数量大于 1 或金币刚好等于价格的情况。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-nogold-r96-isolation.txt`、`/tmp/qa-nogold-r96-dialog.png`、`/tmp/qa-nogold-r96-shop.png`、`/tmp/qa-nogold-r96-confirm.png`、`/tmp/qa-nogold-r96-client.log`、`/tmp/qa-nogold-r96-readback.txt`、`/tmp/qa-nogold-r96-server.strace`、`/tmp/qa-nogold-r96-hashes.txt`。

## hx90 购买数量输入边界 r97（2026-12-11）

普通 QaDecA 在杂货商购买自由通行证，数量框意图输入 2 并确认；客户端收到 `CurrencyChanged` 与 `ItemsGained`。周期保存后一次性副本只读显示金币 `715→15`、背包 `Freedom Pass×14`（`slot=15`，`Locked`），即实际按 14 个成交，与意图数量不一致。

该次只能记为数量输入未按意图生效的边界；未捕获数量框内的实际文本，不能区分合成输入、控件默认值或服务端数量处理，不能据此判缺陷。购买数量>1 的验收仍未完成，M14 计数不变。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-buy2-r97-isolation.txt`、`/tmp/qa-buy2-r97-qty.png`、`/tmp/qa-buy2-r97-bought.png`、`/tmp/qa-buy2-r97-client.log`、`/tmp/qa-buy2-r97-readback.txt`、`/tmp/qa-buy2-r97-server.strace`、`/tmp/qa-buy2-r97-hashes.txt`。

## hx90 数量按钮购买 3 个自由通行证 r102（2026-12-11）

以 r46 同源一次性副本启动隔离服务，普通 QaDecA 点击杂货商对象 37 →「购买物品」→ 选中自由通行证 →「购买」，数量框初始显示 1。普通点击一次 ▲ 后数量框显示 3（该控件按总量五分之一步进），点击确认，客户端收到 `CurrencyChanged` 与 `ItemsGained`。

周期保存后停止服务，一次性副本只读显示 QaDecA 金币 `715→565`（精确扣除 3×50）、背包新增 `Freedom Pass ×3`（`slot=15`，`Locked`），其余物品与金币未变。该次数量大于 1 的普通购买记窄 `PASS`；本轮使用数量框按钮而非文本输入，r97 的文本输入边界仍单独保留。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-buy3-r102-isolation.txt`、`/tmp/qa-buy3-r102-npc.png`、`/tmp/qa-buy3-r102-shop.png`、`/tmp/qa-buy3-r102-qty.png`、`/tmp/qa-buy3-r102-qty3.png`、`/tmp/qa-buy3-r102-bought.png`、`/tmp/qa-buy3-r102-client.log`、`/tmp/qa-buy3-r102-readback.txt`、`/tmp/qa-buy3-r102-server.strace`、`/tmp/qa-buy3-r102-hashes.txt`。

## hx90 杂货商出售入口边界 r103（2026-12-11）

普通 QaDecA 在隔离副本点击杂货商对象 37，`NPCLegacy call` 正常；依次点击对话中的「购买物品」与「出售物品」热区。购买入口回 `button id=1` 并打开商品页；出售热区回 `button id=2`，服务端返回 19 字节 `NPCResponse` 与同一段商品介绍（“这里有蜡烛，随机传送卷…”），客户端没有出现可放入物品的变卖页或出售按钮。

这与既有 r24「啊康有变卖页」不矛盾：本轮只能说明杂货商对话的第二个入口不是变卖页，未覆盖收取武器/杂货的收购 NPC。武器出售仍受可到达收购 NPC 限制，M02/M14 计数不变，不判缺陷。运行前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-sellweapon-r103-isolation.txt`、`/tmp/qa-sellweapon-r103-npc.png`、`/tmp/qa-sellweapon-r103-sellpage.png`、`/tmp/qa-sellweapon-r103-after-sell.png`、`/tmp/qa-sellweapon-r103-client.log`、`/tmp/qa-sellweapon-r103-server.strace`、`/tmp/qa-sellweapon-r103-hashes.txt`。

## hx90 现代商店出售页点击复测未打开 r129（2026-12-11）

普通 QaDecA 在隔离副本以现代界面登录，点击杂货商对象后出现对话框，包含买/卖等选项。尝试单击、双击、悬停后单击及回车，均为 `(34,88)` 附近选项，客户端始终未出现商店物品列表面板，`GameStore` 日志没有新增列表记录；背包与金币未变化。

该结果说明当前窗口坐标下菜单选项没有触发商店界面，与 r103 的热键路径不同但仍属交互阻塞，不判出售功能缺陷，M14 计数不变。操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-sellui2-r129-isolation.txt`、`/tmp/qa-sellui2-r129-buy3.png`、`/tmp/qa-sellui2-r129-client.log`、`/tmp/qa-sellui2-r129-server.strace`、`/tmp/qa-sellui2-r129-hashes.txt`。

## hx90 数量框直接键入 3 购买 r132（2026-12-11）

普通 QaDecA 现代界面点击杂货商，选择购买物品后点击「自由通行证」行与「购买」，弹出「选择数量」对话框；在数量输入框 `Ctrl+A` 后直接键入 `3`，截图确认输入框显示 `3`，按回车确认。客户端收到 `CurrencyChanged` 与 `ItemsGained`。

周期保存后只读副本显示金币 `715→565`、`Freedom Pass slot=15 count=3 flags=Locked`，与 3×50 定价一致。该轮证明数量文本输入→回车确认路径可用，记窄 `PASS`，M14 计数 +1；未覆盖数值上限、非数字输入、金币不足与确认按钮点击路径（本轮点「确定」坐标未生效，回车可用）。

操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务与端口清理。证据：`/tmp/qa-qtytext-r132-isolation.txt`、`/tmp/qa-qtytext-r132-qty3.png`、`/tmp/qa-qtytext-r132-readback.txt`、`/tmp/qa-qtytext-r132-client.log`、`/tmp/qa-qtytext-r132-server.strace`、`/tmp/qa-qtytext-r132-hashes.txt`。
## hx90 杂货商随机传送卷购买复测未形成 NPC 调用 r193（2026-12-12）

资源门连续 11 个有效每分钟样本达标，load15 `3.42→2.17`，CPU PSI some avg10 峰值 `0.10%`。新一次性 loopback 副本中普通 QaDecA 登录成功；核验 ServerCore CWD、`127.0.0.1:17000/17001` 和隔离 `System.db`/`Users.db` 打开路径。服务端和客户端均下发/显示杂货商 `ObjectID=37`，但在实际 1280×768 窗口内按名称、精灵及相邻点尝试普通点击，未产生 `NPCLegacy`、`NPCResponse` 或 `NPCBuy`；未打开购买页、未扣金币、未入包。既有 r92 的购买随机传送卷尚未覆盖，本轮不重复其结论。

本轮记 **BLOCKED（窗口坐标未形成 NPC 交互）**，不增加 M14 计数。服务、客户端及 Xvfb 已停止，目标端口释放。证据目录：`/tmp/zircon-m14-scroll-r193.zzF6CK/`，包括 `resource-gate.log`、`qa-m14-scroll-r193-isolation.txt`、`qa-m14-scroll-r193-server.strace`、`a-godot.log`、界面截图及 `evidence.sha256`。

## hx90 杂货商随机传送卷购买前置登录未完成 r196–r197（2026-12-12）

r196–r197 在各自满足 11 个连续资源门样本后，以普通 QaDecA 启动一次性 loopback ServerCore；两轮均核对了实际 CWD、`127.0.0.1:17000/17001` 监听和隔离数据库打开路径。两轮等待均不足 2 分钟，客户端只收到版本确认与 Ping，没有 Login 回包，且未执行 NPC 点击；本段不把这两次短等待作为最终登录阻塞结论。

r198 针对该等待时长边界重测：使用 r194 已成功进入世界后的 QaDecA Users.db 一次性快照作为起始副本。客户端日志确认 Login 包进入发送队列，之后等待完整 6 分钟；期间客户端持续收到 PingResponse，服务端没有记录 Login 处理或账号回执。未出现 `StartGame`、`NPCLegacy`、`NPCResponse` 或 `NPCBuy`，未进入世界，也未点击 NPC。客户端日志不证明该 Login 帧已实际送达服务端。

结论：随机传送卷购买前置仍记 `BLOCKED`，不判产品缺陷，不增加 M14 计数。r198 System.db 与 Users.db 的最终哈希均保持起始值；客户端、ServerCore、Xvfb 已停止，17000/17001 无监听。

证据：r196 `/tmp/zircon-m14-scroll-r196.yz7Y1z/`、r197 `/tmp/zircon-m14-scroll-r197.GnCev2/` 的资源门、隔离路径与客户端/服务端日志；r198 `/tmp/zircon-m14-scroll-r198.8WtG5r/` 下的 `resource-gate.log`、`login-wait.log`、`server-cwd-final.txt`、`listen.txt`、`listen-final.txt`、`strace-db-bind.txt`、`client.log`、`server.log`、`database-hashes-final.txt`、`evidence.sha256`。

## hx90 普通 QaDecB 登录回包边界复测 r199（2026-12-12）

为区分该现象是否只影响 QaDecA，本轮以受保护的普通 QaDecB passfile 启动客户端，未输出或记录凭据值。一次性副本使用 System.db canonical 与现有普通角色快照；ServerCore 实际 CWD 为本轮目录，仅监听 `127.0.0.1:17000/17001`，strace 确认打开本轮隔离 `System.db`/`Users.db`。

客户端版本校验成功，日志显示 Login 包进入发送队列；随后完整等待 6 分钟，持续收到 PingResponse，但没有 LoginResult、StartGame 或角色选择结果。服务端日志记录 TCP 连接，却没有对应的 Login 业务处理记录。客户端日志仅证明入队，不证明 Login 帧已送达服务端。

未进入世界，未操作 NPC 或资产；此次只说明普通 QaDecB 登录业务响应也未形成，不能判为账号拒绝、购买功能缺陷或网络包已送达。M14 随机传送卷购买继续 `BLOCKED`，计数不变。结束时两份隔离数据库哈希保持起始值，客户端、ServerCore、Xvfb 停止，目标端口释放。

证据：`/tmp/zircon-login-b-r199.moRokT/resource-gate.log`、`login-wait.log`、`server-cwd.txt`、`server-cwd-final.txt`、`listen.txt`、`listen-final.txt`、`strace-db-bind.txt`、`client.log`、`server.log`、`database-hashes-final.txt`、`evidence.sha256`。

源码边界核对（仅静态）：`ServerConnection.SendLogin` 将 `C.Login` 放入发送队列；共享 `BaseConnection.Process` 序列化队列包并开始 socket send。服务端共享连接层接收原始字节、以 `Packet.ReceivePacket` 解帧并放入 `ReceiveList`，随后主循环通过 `BaseConnection.ProcessPacket` 反射分派到 `SConnection.Process(C.Login)`，再进入 `SEnvir.Login`。r199 没有逐包网络追踪或 Login handler 运行日志，故无法判断该次 Login 是否进入客户端 socket、抵达服务端、完成分帧或进入反射分派；只确认版本/连接阶段可用及周期 Ping 往返。该静态路径不改变 r199 的 BLOCKED 结论。

## 2026-12-20 continuous route handoff

- No new full NPC scan or functional NPC matrix was run after M13. Existing evidence remains authoritative: ordinary NPC dialog, shop buy/sell narrow paths, known script/data limits, and the static NPC index report.
- No new M14 result or NPC defect is claimed. Continuing to M15.
