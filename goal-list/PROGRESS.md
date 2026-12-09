# 全局进度看板（PROGRESS）

> **验收入口**：每完成一个模块，执行智能体必须更新本表对应行。
> 状态流转：`TODO` → `IN_PROGRESS` → `DONE`（全过/仅含 `KNOWN_LIMIT`）或 `DONE_WITH_BUGS`（含真缺陷）或 `BLOCKED`。

## 总体汇总

- **当前阶段**：M00 已在专用临时数据库副本上完成隔离启动证明、普通登录和地图首帧；三端同一隔离服广播链路也有直接计数证据，但角色名不可从截图/日志绑定，完整移动同步仍未验收。M01 单客户端一步移动/反向恢复在同一隔离副本上复核通过；建筑过图、跑步/自动跑、卷轴等仍未验收。
- **测试服配置**：最近一轮使用 `/tmp/zircon-m00-isolated.VguFtc` 专用运行目录，数据库来自掌机部署备份，ServerCore 仅监听 `127.0.0.1:17000/17001`；结束后服务、客户端和端口均释放。以后写状态用例必须继续使用同类专用副本，不复用 `Debug/ServerCore`。
- **测试角色别名**：本轮只操作 `QaDecA/B/C` 普通 QA 角色；没有使用 GM `TestHero`、其他账号或凭据。
- **hx90 当前状态**：最新隔离 QA 轮次已停止；17000/17001 无监听，无 QA Godot/ServerCore 残留。7000/3000 也无监听。M00 基础隔离/启动子项已通过，M04/M01–M16 仍有报告中明确的未验收项。
- **运行门核对**：M00 最近一轮已记录 ServerCore 实际 CWD、命令行、FD、loopback 监听、隔离数据库副本和终态端口/进程清理；后续每轮继续按同一清单核对。

---

## 独立经典 UI 汉文标签目标的边界

经典客户端韩文标签中文覆盖另由 `../.artifacts/npc-dialog-layout-20261202/docs/GOAL_PC_CLASSIC_CHINESE_UI_LABELS.md` 跟踪，不属于 M00–M16 模块状态。M13 可交叉引用该目标已经验证的截图/实例编号，但不能以中文覆盖进度替代 M13 的控件可用性、多分辨率、设置持久化及音画验收；两个目标的统计分别维护。

---

## 模块进度矩阵

| Wave | 模块 | 状态 | 负责人 / 会话 | PASS | EXPECTED_REJECT | KNOWN_LIMIT | BUG | BLOCKED | 报告链接 | 更新日期 |
|---|---|---|---|---:|---:|---:|---:|---:|---|---|
| 0 | [M00 环境与账号基建](modules/M00-环境与账号基建.md) | `IN_PROGRESS` | hx90 迁移基线已复核：QA 分支工作树 clean，本轮文档已推送；.NET 10.0.403、Godot 4.6.3；`Debug/Client -> /home/tetsuya/mir2ei`，两份客户端 System.db hash 一致；QA worktree 根 System.db 缺失，四路径基线仍不完整。专用临时副本 `/tmp/zircon-m00-isolated.VguFtc` 的 ServerCore CWD/命令行/监听与三端普通登录/首帧已证明；`strace` 直接证明实际打开隔离 `System.db`/`Users.db`。r4 普通三端再次登录成功，但方向键/地图点击未形成独立玩家坐标回执，截图无可读姓名标签，指定角色移动后的三端身份级绑定仍 BLOCKED；普通账号 `@level 10` 被拒绝，记 EXPECTED_REJECT；T-03 三套独立 Xvfb 截图和输入隔离 PASS；目标卡所需 PlayerA/B/C 独立注册凭据当前不存在，三职业新建 BLOCKED。PC 中文专项出售门已关闭，但不替代当前 M00/M02 角色验收 | 5 | 1 | 0 | 0 | 2 | [本地 M00 报告](reports/M00-report.md) | 2026-12-09
- **M01** | `IN_PROGRESS` | 专用隔离副本 QaDecA 方向键一步移动/反向恢复及 T-06 小退/进程重登均有直接证据；T-01 错误密码/重复名 EXPECTED_REJECT，QaDecB 临时角色删除 PASS。T-03 既有宫殿/道馆长路线未过图；本轮只读选定比奇近距 `Teleport Source` `(446,434)`，普通 QaDecB 从 `(450,407)` 分段方向键实际到约 `(448,408)`，只有 UserLocation/ObjectMove、无第二次 MapView/地图变化，继续 BLOCKED；T-04 新增 GodotClient 内置 `--bigmap-audit` 窄范围 PASS：`GameScene._Input` 通过无焦点 Tab、聊天空焦点 Tab、非空输入阻断 Tab、Escape 后恢复，日志 `PASS failures=0`、六张 800×600 截图；不等同于鼠标地图导航/B 键路径/完整 T-04。M01 T-02 现代 UI 自动跑按 D 已取得一次 `distance=2/running=True` 请求、服务端移动回包和 Running 动画窄范围 PASS；legacy `D` 仍打开任务窗，右键跑步受 `canRun=False` 阻挡，负重反向规则、连续跑、卷轴、精确位置持久化、多端同步仍未验收 | 15 | 2 | 0 | 0 | 5 | [本地 M01-report.md](reports/M01-report.md) / [M01/M16 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) / [M00 隔离报告](reports/M00-report.md) | 2026-12-10
- **M02** | `BLOCKED` | QaDecB/C 当前普通角色资源不足：QaDecB 仅有绑定平民布衣、金币 0，无法进入买卖/装备/掉落/仓库链；独立 PC 中文 SaleAudit 出售结果不替代当前角色。自动化 GroundLootChecks 有逻辑 PASS，但不替代实机 | 0 | 0 | 0 | 0 | 3 | [本地 M02 报告](reports/M02-report.md) / [公开资源阻塞 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m02-items/2026-12-05-hx90-r01/README.md) | 2026-12-09
- **M03** | `IN_PROGRESS` | 既有 QaDecA 普攻/击杀/经验证据保留；专用隔离副本校准坐标后普通点击猪 `ObjectID=179` 完成 T-01 PASS：C.Attack、ObjectStruck、HealthChanged、ObjectDied、GainedExperience，经验 `0.00%→17.25%`；同轮猪反击产生 PigAttack/ObjectAttack，玩家 HP `52→50`，只记交战反击边界。r1 普通死亡前置中唯一鸡 `ObjectID=132 Cell=(300,300)` 距 QaDecA `(316,299)` 约 16 格，普通点击未形成目标选择或战斗事件，未到达死亡状态；M03 T-05/T-06 继续 BLOCKED。E 技能书可达但 `Magics=0`、`Set1=[]`，技能施放、道士召唤、野外 AI、死亡复活仍未验收 | 3 | 0 | 0 | 0 | 6 | [M03 T-01 r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m03-combat/2026-12-05-hx90-r02) / [本地 M03-report.md](reports/M03-report.md) | 2026-12-09
- **M04** | `IN_PROGRESS` | A/B 双向私聊直接证据保留；附近频道 A/C 可见、B 未见；legacy `,` 通信窗口和 `.` 写邮件页可开关，未填写/发送；`Ctrl+F` 后出现覆盖层但两次截图均辨认为「行会」，日志无 FilterDrop/BlockList 窗口事件，屏蔽入口仍 BLOCKED；邮件历史仅触发 `MailSend` 无投递回执；现代写邮件表单可正确填写但提交未形成 `MailSend`，BUG-002 继续 BLOCKED；本轮现代 `--zircon-ui` 普通 QaDecA 等待稳定帧后仍未出现可归因聊天输入条或 R 聊天窗，未发送 marker，聊天历史召回继续 BLOCKED；现代好友窗口与添加输入框曾可达但未形成 `FriendAdd`，好友/黑名单/跨图仍 BLOCKED | 10 | 1 | 0 | 1 | 4 | [M04 回归阻塞 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-06-hx90-r01) / [本地报告](reports/M04-report.md)
- **M05** | `BLOCKED` | T-01 权限热区 `GroupSwitch` 往返证据保留；现代 `--zircon-ui` 普通 QaDecA/B 均可打开组队窗，QaDecA 可见输入并输入 QaDecB，点击邀请及 Enter 后输入框清空，但 A/B 无 `GroupInvite`/`GroupRequest`、B 无弹窗/成员变化、服务端无邀请处理记录；现代 UI 提交链仍 BLOCKED，不判 BUG。legacy 输入焦点/叠窗问题保持历史边界；邀请接受/拒绝、成员变化、频道、LFG、踢人/退队仍未验收 | 0 | 0 | 0 | 0 | 2 | [M05 组队续测](reports/M05-report.md) / [预检 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m05-party/2026-12-05-hx90-r01/README.md)
- **M06** | `BLOCKED` | 前轮 legacy 裸 C/Ctrl+C 和现代 T 均未形成可归因 TradeRequest；本轮普通 QaDecA/B 现代同服远距离 `(316,299)/(448,408)`，A 按 T 后两端仍为世界/HUD，无 TradeRequest/TradeNeedFace/交易窗或服务端记录，不能判距离 EXPECTED_REJECT/PASS/BUG。交易开关、距离拒绝、取消、防骗、资产守恒与边界拦截仍未验收 | 0 | 0 | 0 | 0 | 1 | [M06 本地报告](reports/M06-report.md)
- **M07** | `BLOCKED` | 五种攻击模式普通 UI/服务端回显轮换 PASS：`Group → Guild → WarRedBrown → All → Peaceful`，五次 `Ctrl+H` 后恢复和平模式；实际玩家行为矩阵尚未执行。T-01 连续同服普通移动复测：QaDecA 保持 `(311,297)`，QaDecC 从 `(456,400)` 普通左/上移动到 `(400,345)` 后再 80 组同方向按键仍受阻，Chebyshev 距离 89；日志有大量 `ObjectMove`，但未形成近身攻击目标，未发动攻击。安全区禁 PK、五种模式实际伤害/拒绝、灰红名、守卫与死亡惩罚仍未验收 | 1 | 0 | 0 | 0 | 1 | [M07 本地报告](reports/M07-report.md) | 2026-12-09
- **M08** | `BLOCKED` | 客户端 `GameStoreEnabled=false`、`ConsignmentEnabled=false`；寄售/商城窗口与购买、赠礼、收藏发送入口被关闭，未改变资产。寄售税费、撤单、商城商品与赠礼均未验收 | 0 | 0 | 0 | 0 | 1 | [M08 本地报告](reports/M08-report.md) | 2026-12-06 |
- **M09** | `BLOCKED` | legacy 裸 F 打开/关闭行会窗口窄 PASS 1 保留。本轮普通 QaDecA 现代行会创建页显示 7,500,000 成本，输入临时名后点击创建触发 `GuildCreate` 与后续 `Chat`，界面仍留创建页，无行会成员变化；但当前金币数和资金拒绝文案不可读，不计 EXPECTED_REJECT，也不判成功/BUG，计数不变。前置 M00/M04/M07 与成员/资金/物品状态未满足；行会创建/拒绝、邀请权限、仓库持久化、同行会免伤、宣战和攻城仍未验收 | 1 | 0 | 0 | 0 | 1 | [M09 本地报告](reports/M09-report.md) | 2026-12-10 |
- **M10** | `BLOCKED` | legacy 裸 N/HUD 菜单仍进入设置窗口；现代 `--zircon-ui` 普通 QaDecA 按 `R` 可打开独立排行榜窗口，窄入口 PASS；本轮普通 QaDecA/B 同服，QaDecA 搜索 `QaDecB` 后客户端发 `RankSearch` 并收到 `Rankings` 包，新增网络往返窄 PASS 1；列表仍无 QaDecB 行/数值，Inspect 未触发；职业筛选循环可见但无排行数据，在线筛选状态不清晰。搜索结果显示、排行数据、Inspect、婚姻、外观、观战、师徒仍未验收 | 2 | 0 | 0 | 0 | 2 | [M10 本地报告](reports/M10-report.md) / [排行入口 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m10-social/2026-12-05-hx90-r01) | 2026-12-10
| **M11** | `BLOCKED` | legacy 裸 J 任务日志和裸 L 任务追踪器入口 PASS；翻页/里程碑及任务链继续 BLOCKED。现代 `--zircon-ui` 普通 QaDecA 按实际绑定 `Ctrl+W` 可打开运势查询窗口和本地结果列表；第一行“查询”可打开确认框，正常点击“确定”后确认框关闭，但网络记录没有新的客户端 FortuneCheck 出站帧，结果仍“未查询”。隔离 System.db 的 500 个物品中 `ItemEffect=FortuneChecker` 为 0，服务端对应配置为 null；真实运势、物品消耗、任务/NPC 进阶、宝箱礼包仍未验收 | 3 | 0 | 0 | 0 | 2 | [M11 本地报告](reports/M11-report.md) | 2026-12-09
| **M12** | `IN_PROGRESS` | BUG-001 已记录；自动药水/HP 阈值 UI 往返 PASS，但同一一次性 Users.db 重启后第一行仍回填 `HP:0`、未勾选，自动药水持久化继续未证实；Horse 窗口入口 PASS；无坐骑 M 为 EXPECTED_REJECT；Horse 上马按钮为 KNOWN_LIMIT；现代 `--zircon-ui` 普通 U 入口确认 `CompanionEnabled=false`，记 KNOWN_LIMIT。Dungeon Finder=false、Crafting 前端缺失、Fishing 无生产入口继续 KNOWN_LIMIT；本轮普通 QaDecA 背包/地图挖矿前置复核未确认矿锄且仍在比奇县，不执行挖矿，T-01 挖矿保持 BLOCKED；自动喝药、阈值触发、坐骑正向、伴侣正向、挖矿钓鱼、副本、制作和并发仍未验收 | 4 | 1 | 4 | 1 | 3 | [M12 本地报告](reports/M12-report.md) / [BUG-001](BUGS.md) | 2026-12-09
- **M13** | `IN_PROGRESS` | 既有设置/音效 UI、BGM/效果音/阴影混合与两条 legacy 音量滑块落盘证据保留；本轮普通 QaDecA `--zircon-ui` 修复并复测键位绑定：修复前选中 `MenuWindow` 后 F24/F12 被全局输入路由吞掉，修复后普通 UI 可改为 `Alt+F12`、Apply 写入隔离 `ZirconKeyBinds.ini`、Alt+F12 打开菜单，Defaults/Apply 恢复 N，重启回读默认 N，新增 PASS 1；修复前输入路由缺陷登记 BUG-008，已 `FIXED_VERIFIED`。本轮默认 legacy 普通 QaDecA 真实拖动背包标题栏形成与角色窗重叠，点击重叠区域使角色窗/背包交替前置，Escape 逐层关闭，新增窗口交互窄范围 PASS 1；角色窗标题拖动未移动，不外推所有窗口。legacy N 设置窗效果音 ON→OFF、INI 写入、完整重启后 OFF 回读及其它既有设置证据保留；环绕音 KNOWN_LIMIT。Q/W/E/P/F/J、Z 腰带、帮助、角色窗、Tooltip、窗口拖动、Ctrl+H/Ctrl+O 等既有边界保留；Q/W 并开后背包网格与锁链滚轮仍未见可辨认位移，M13 T-03 滚轮继续 BLOCKED；HUD 审计窄范围 PASS 不等于全入口可用，F10、实际音频、分辨率/UI scale、过滤、货币、聊天翻页/K、技能条、穿点等继续未验收 | 40 | 0 | 4 | 1 | 18 | [本地 M13-report.md](reports/M13-report.md) | 2026-12-10
- **M14** | `IN_PROGRESS` | QaDecA 普通 NPC/子页证据保留；怡美 `ObjectID=40` 对话入口 PASS，第一项未推进脚本链；店员 `ObjectID=39` 两次普通点击未触发请求；比奇啊康 `ObjectID=13` 修理入口本轮未出现在当前对象列表，点击可见铁匠外观无 `NPCLegacy`/`NPCResponse`，修理页保持 BLOCKED；独立 CellToScreen 几何复核证明图书管理员 `(473,428)` 初始对象基线约 `(484,1008)` 在画面外，普通移动未取得新中心/坐标，图书管理员保持目标不可达/点击映射 BLOCKED。PC 中文专项普通玩家出售复测已直接确认木剑 `1→0`、金币 `5,000→5,025`，Admin=False、隔离库读回 PASS，但不计 QaDec 当前角色；QaDecB r1 两次点击命中金氏肉店，未命中杂货商；普通 QaDecB 几何校准点击命中杂货商 `ObjectID=37`，进入“购买物品”后截图见商品页及名称/标价，新增货架入口/商品列表窄范围 PASS 1；本轮继续点击“自由通行证 50”及购买勾号，客户端明确提示金币不足，无 NPCBuy/扣款/入包，复核既有 EXPECTED_REJECT 1，不新增计数。M14 全图扫描、买卖/修理/仓库/传送闭环仍未完成 | 8 | 1 | 0 | 0 | 5 | [本地 M14-report.md](reports/M14-report.md) | 2026-12-10
- **M15** | `IN_PROGRESS` | 静态审计覆盖 RefreshStats/公式路径；非 live 隔离 BaseStat 完整性复核 360 行（Warrior/Wizard/Taoist/Assassin 各 Lv1–90），新增三职业 Lv1/11/22/44/90 共 15 个参考点；AddBaseStats 规则与当前表静态推算 Lv90、91、100、255 均选 Lv90。普通 QaDecA 唯一可见 Lv1 属性元组匹配 Warrior/Lv1（职业未由客户端日志直接输出）。这不是三职业/多等级面板或 >90 实机 PASS；装备套装/Buff、七元素伤害、经验组队、四档掉率仍未验收；事件集合空按 KNOWN_LIMIT；M15 总体验收继续未完成 | 0 | 0 | 1 | 0 | 5 | [本地静态审计报告](reports/M15-report.md) / [离线采样方案](reports/M15-formula-sampling-plan-2026-12-03.md) | 2026-12-09 |
- **M16** | `IN_PROGRESS` | 静态 JSON 基线/地图拓扑与隔离副本关系复核完成：items 371/366、skills 61（13/26/22）、monsters 191（188/43/3）、missions 24、NPC 230；非 live System.db 版本 2026.10.18.8，只读计数 ItemInfo 500、MagicInfo 61、MonsterInfo 126、NPCInfo 294、MapInfo 627、MovementInfo 1757、RespawnInfo 2156、DropInfo 5617。独立关系审计：指定关键非空外键悬空 0、DropInfo 反向差异 0；61 本书 49 有 DropInfo、19 有 NPCGood、12 无任何已检查配置来源；47 项 source-confirmed 物品映射中 11 个索引缺于副本。仅证明非 live 静态关系，live 等价和真实可获取仍未核实；BUG-003–BUG-007 保持 `NEEDS_DB_DECISION`，15 件实取样本、T-03/T-04 实机仍未完成 | 0 | 0 | 0 | 5 | 0 | [M16 精确对账 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-06-hx90-r01) / [离线关系](reports/M16-static-acquisition-map-2026-12-03.md) / [本地报告](reports/M16-report.md) | 2026-12-09 |

---

## 人工验收签核记录

| 日期 | 验收范围 | 结论 | 备注 / 后续指令 |
|---|---|---|---|
| — | — | — | 尚无记录 |
