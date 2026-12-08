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
| 0 | [M00 环境与账号基建](modules/M00-环境与账号基建.md) | `IN_PROGRESS` | hx90 迁移基线已复核：QA 分支工作树 clean，本轮文档已推送；.NET 10.0.403、Godot 4.6.3；`Debug/Client -> /home/tetsuya/mir2ei`，两份客户端 System.db hash 一致；QA worktree 根 System.db 缺失，四路径基线仍不完整。专用临时副本 `/tmp/zircon-m00-isolated.VguFtc` 的 ServerCore CWD/命令行/FD/监听与三端普通登录/首帧已证明；本轮三端身份级移动复核中 A 普通 Up/地面点击未改变 HUD 坐标，B 无对应新增移动事件，C 截图黑屏，完整三端移动同步继续 BLOCKED；普通账号 `@level 10` 通过聊天 UI 被拒绝，记 EXPECTED_REJECT；T-03 三套独立 Xvfb `:101/:102/:103` 均完成 1280×720 截图和输入隔离，记 PASS。PC 中文专项出售门已由独立 HX90 报告关闭，但不替代当前 M00/M02 角色验收 | 5 | 1 | 0 | 0 | 1 | [本地 M00 报告](reports/M00-report.md) | 2026-12-09
- **M01** | `IN_PROGRESS` | 专用隔离副本 QaDecA 方向键一步移动/反向恢复及 T-06 小退/进程重启后重登均有直接证据；T-01 错误密码与重复名均为 EXPECTED_REJECT，QaDecB 临时角色删除 PASS。T-03 进一步按非 live 连接数据从实际 `(322,319)` 向 `0 / Palace Entrance @(186,198)` 普通逐步行走 261 步，取得大量 `UserLocation` 回包但没有门事件或第二次 `MapView` 加载，继续 BLOCKED。T-04 已取得 V 显隐小地图、T 切换 legacy 128↔256 surface、Tab 大地图开关、非空聊天输入焦点阻止 Tab 切图的直接截图/日志；右键短按/长按本轮未取得 `distance=2`/`running` 证据；legacy 裸 D 优先打开任务窗，现代自动跑分支不可达；负重、卷轴、地图焦点隔离、多端完整同步仍未验收 | 13 | 2 | 0 | 0 | 5 | [本地 M01 报告](reports/M01-report.md) / [M01/M16 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) / [M00 隔离报告](reports/M00-report.md) | 2026-12-08
- **M02** | `BLOCKED` | QaDecB/C 当前普通角色资源不足：QaDecB 仅有绑定平民布衣、金币 0，无法进入买卖/装备/掉落/仓库链；独立 PC 中文 SaleAudit 出售结果不替代当前角色。自动化 GroundLootChecks 有逻辑 PASS，但不替代实机 | 0 | 0 | 0 | 0 | 3 | [本地 M02 报告](reports/M02-report.md) / [公开资源阻塞 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m02-items/2026-12-05-hx90-r01/README.md) | 2026-12-09
- **M03** | `IN_PROGRESS` | 既有 QaDecA 普攻/击杀/经验证据保留；专用隔离副本校准坐标后普通点击猪 `ObjectID=179` 完成 T-01 PASS：C.Attack、ObjectStruck、HealthChanged、ObjectDied、GainedExperience，经验 `0.00%→17.25%`；同轮猪反击产生 PigAttack/ObjectAttack，玩家 HP `52→50`，只记交战反击边界。新增死亡前置复测中普通方向键未形成玩家移动或攻击，未到达死亡状态，不新增 PASS/BUG。E 技能书可达但 `Magics=0`、`Set1=[]`，技能施放、道士召唤、野外 AI、死亡复活仍未验收 | 3 | 0 | 0 | 0 | 6 | [M03 T-01 r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m03-combat/2026-12-05-hx90-r02) / [本地 M03-report.md](reports/M03-report.md) | 2026-12-09
- **M04** | `IN_PROGRESS` | A/B 双向私聊直接证据保留；附近频道 A/C 可见、B 未见；legacy `,` 通信窗口和 `.` 写邮件页可开关，未填写/发送；收件箱页签点击未可靠命中，误开 NPC 菜单；`Ctrl+F` 后出现覆盖层但两次截图均辨认为「行会」，日志无 FilterDrop/BlockList 窗口事件，屏蔽入口仍 BLOCKED；邮件历史仅触发 `MailSend` 无投递回执；好友/黑名单/跨图仍 BLOCKED | 10 | 1 | 0 | 1 | 4 | [M04 回归阻塞 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-06-hx90-r01/README.md) / [本地报告](reports/M04-report.md) | 2026-12-08 |
- **M05** | `BLOCKED` | T-01 权限热区实测两次产生 `GroupSwitch` 并恢复；A 组队添加热区显示输入框并接受 QaDecB 文本，但 Enter 后无 `GroupInvite` 出站包、B 无邀请弹窗、服务端无邀请结果；邀请接受/拒绝、成员变化、频道、LFG、踢人/退队仍未验收 | 0 | 0 | 0 | 0 | 2 | [M05 组队续测](reports/M05-report.md) / [预检 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m05-party/2026-12-05-hx90-r01/README.md) | 2026-12-06 |
- **M06** | `BLOCKED` | legacy 交易入口预检：聊天焦点按裸 C 明确进入 Chat；释放焦点后再次按 C 仍无 TradeRequest 出站包或服务端拒绝结果，未改变交易/物品/金币状态。交易开关、距离拒绝、取消、防骗、资产守恒与边界拦截均未验收 | 0 | 0 | 0 | 0 | 1 | [M06 本地报告](reports/M06-report.md) | 2026-12-06 |
- **M07** | `BLOCKED` | 五种攻击模式普通 UI/服务端回显轮换 PASS：`Group → Guild → WarRedBrown → All → Peaceful`，五次 `Ctrl+H` 后恢复和平模式；实际玩家行为矩阵尚未执行。T-01 连续同服普通移动复测：QaDecA 保持 `(311,297)`，QaDecC 从 `(456,400)` 普通左/上移动到 `(400,345)` 后再 80 组同方向按键仍受阻，Chebyshev 距离 89；日志有大量 `ObjectMove`，但未形成近身攻击目标，未发动攻击。安全区禁 PK、五种模式实际伤害/拒绝、灰红名、守卫与死亡惩罚仍未验收 | 1 | 0 | 0 | 0 | 1 | [M07 本地报告](reports/M07-report.md) | 2026-12-09
- **M08** | `BLOCKED` | 客户端 `GameStoreEnabled=false`、`ConsignmentEnabled=false`；寄售/商城窗口与购买、赠礼、收藏发送入口被关闭，未改变资产。寄售税费、撤单、商城商品与赠礼均未验收 | 0 | 0 | 0 | 0 | 1 | [M08 本地报告](reports/M08-report.md) | 2026-12-06 |
- **M09** | `BLOCKED` | legacy 裸 F 实机打开「行会」窗口，可见帮派/行会页签及创建/管理/成员/仓库控件，再按 F 关闭，入口子项 PASS；未触碰写状态控件。GuildDialog 创建/成员/仓库/行会战和城堡控件源码存在，但前置 M00/M04/M07 与资金、成员、物品状态未满足；行会创建/拒绝、邀请权限、仓库持久化、同行会免伤、宣战与攻城均未验收 | 1 | 0 | 0 | 0 | 1 | [M09 本地报告](reports/M09-report.md) | 2026-12-08 |
- **M10** | `BLOCKED` | legacy 裸 N/HUD 菜单进入设置窗口，R/当前菜单未产生 RankRequest 或 Rankings/Inspect 包；现代 MenuDialog 源码入口不能替代 legacy 实机证据。婚姻、婚戒、外观、排行榜、Inspect、观战、师徒均未验收 | 0 | 0 | 0 | 0 | 2 | [M10 本地报告](reports/M10-report.md) / [排行入口 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m10-social/2026-12-05-hx90-r01/README.md) | 2026-12-06 |
- **M11** | `BLOCKED` | legacy 裸 J 实机打开左侧任务日志，可见 `QUESTS`/`DONE QUESTS` 页签，列表为空，再按 J 关闭并恢复世界/HUD，入口 PASS；裸 L 打开底部中央空任务追踪器，再按 L 关闭，入口 PASS；任务窗 legacy 下方翻页热区点击后无页面/标签/内容变化，未产生 SendQuest、Milestone 或奖励请求，翻页/里程碑入口 BLOCKED；未点击上方跟踪/接受热区。legacy `Ctrl+W` 实测显示角色/装备面板，未出现可辨认运势窗口或 `FortuneCheck` 请求；任务接取/推进/提交/放弃重接、追踪内容更新、里程碑、NPC 进阶、宝箱/礼包与真实运势均未验收 | 2 | 0 | 0 | 0 | 2 | [M11 本地报告](reports/M11-report.md) | 2026-12-08 |
- **M12** | `IN_PROGRESS` | BUG-001 已记录；legacy 裸 A 自动药水窗口可打开/关闭，空第一槽“启用”checkbox 可普通 UI 勾选/取消、HP 阈值可从 0 调到 100 并复位，记 PASS，但自动喝药、阈值触发、服务端持久化和资源消耗仍未验收；legacy 裸 S 与 Ctrl+S 均可打开 Horse 窗口并再次按键关闭；无坐骑时裸 M 收到 `MountFailed`，记 EXPECTED_REJECT；Horse“上马”按钮实际命中但发送不存在的 `@上马` 聊天命令并收到可见错误，记 KNOWN_LIMIT；坐骑正向流程、速度/外观同步、禁骑区域与重登持久化仍未验收。`DungeonEnabled=false`，legacy/HUD/默认键位无 Dungeon Finder 可达入口；客户端无 Crafting dialog/发送入口而服务端仍有 Crafting 协议，按 KNOWN_LIMIT 记录。QaDecA 普通 UI 按 `U` 未打开伴侣窗口；FishingDialog/协议存在但 StartFishing 无生产调用方、默认键位无入口，记 KNOWN_LIMIT；挖矿/钓鱼资源条件、伴侣完整流程、副本、制作与 15 分钟并发仍未验收 | 4 | 1 | 3 | 1 | 3 | [M12 本地报告](reports/M12-report.md) / [BUG-001](BUGS.md) | 2026-12-08
- **M13** | `IN_PROGRESS` | 既有设置/音效 UI、BGM 开关与音量滑块、效果音开关与音量滑块、阴影混合开关均落盘并重启恢复；环绕音开关可在 UI 内切换但不写配置，记 KNOWN_LIMIT；另有 Q/W/E/P/F/J、Z 腰带、帮助入口、角色窗属性/装备往返、木剑 Tooltip、背包标题拖动、Q/W 窗口置顶、Ctrl+H 攻击模式轮换、Ctrl+O 聊天选项保存/重载/重置/关闭通过；本轮对一个明确背包空槽单击后窗口保持打开且 HUD 坐标不变，只记录未观察到该点穿透，不扩展为整个窗口 PASS；实际音频输出受宿主 PipeWire 节点阻塞；其它设置持久化未证实；高分辨率与 UI scale 有逻辑视口/布局裁切；Ctrl+F 过滤入口可达但保存未证实，Ctrl+C 货币入口未达；聊天翻页/K 模式、技能条、F10 HUD、滚轮、已穿戴装备 Tooltip 等继续 BLOCKED | 36 | 0 | 4 | 0 | 18 | [M13 本地报告](reports/M13-report.md) | 2026-12-09
- **M14** | `IN_PROGRESS` | QaDecA 普通 NPC/子页证据保留；怡美 `ObjectID=40` 对话入口 PASS，第一项未推进脚本链；店员 `ObjectID=39` 两次普通点击未触发请求；比奇啊康 `ObjectID=13` 修理入口本轮未出现在当前对象列表，点击可见铁匠外观无 `NPCLegacy`/`NPCResponse`，修理页保持 BLOCKED；独立 CellToScreen 几何复核证明图书管理员 `(473,428)` 初始对象基线约 `(484,1008)` 在画面外，之前视觉点 `(846,321)` 实际对应怡美，普通移动未取得新中心/坐标，图书管理员保持目标不可达/点击映射 BLOCKED。PC 中文专项普通玩家出售复测已直接确认木剑 `1→0`、金币 `5,000→5,025`，Admin=False、隔离库读回 PASS，但不计 QaDec 当前角色；新增隔离副本前置复测仍显示服务端列出比奇 19 个 NPC、客户端无 `ObjectNPC` 下发、截图黑屏，未形成普通点击/脚本链证据。六面神石、全图扫描、其他城镇服务、买卖/修理/仓库/传送闭环仍未完成 | 7 | 1 | 0 | 0 | 5 | [本地 M14-report.md](reports/M14-report.md) | 2026-12-09
- **M15** | `IN_PROGRESS` | 已归档源码只读审计：RefreshStats/基础属性聚合、物理/魔法公共公式、经验主链与掉落主链路径闭合；另在隔离副本以普通 QaDecA 打开 Level 1 legacy 角色页，服务端派生日志可见 HP/MP、负重、准确/敏捷，截图仅辨认 AC/DC。因 legacy 其余字段不可见且未从隔离 System.db 独立提取 BaseStat 对账，不计数值 PASS；三职业面板、等级封顶、装备套装/Buff、七元素伤害、经验组队、四档掉率和事件实机仍未验收 | 0 | 0 | 0 | 0 | 6 | [本地静态审计报告](reports/M15-report.md) / [离线采样方案](reports/M15-formula-sampling-plan-2026-12-03.md) | 2026-12-09
- **M16** | `IN_PROGRESS` | 静态 JSON 基线与地图拓扑复核完成：items 371/366、skills 61（13/26/22）、monsters 191（188/43/3）、missions 24、NPC 230；已在专用隔离临时副本上只读导出 `System.db`（版本 2026.10.18.8，ItemInfo 500、MagicInfo 61、MonsterInfo 126、NPCInfo 294、MapInfo 627、MovementInfo 1757、RespawnInfo 2156、DropInfo 5617），但 live 等价仍未核实；BUG-003–BUG-007 保持 `NEEDS_DB_DECISION`，15 件获取样本、T-03/T-04 实机仍未完成 | 0 | 0 | 0 | 5 | 0 | [M16 精确对账 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-06-hx90-r01) / [离线关系](reports/M16-static-acquisition-map-2026-12-03.md) / [本地报告](reports/M16-report.md) | 2026-12-08 |

---

## 人工验收签核记录

| 日期 | 验收范围 | 结论 | 备注 / 后续指令 |
|---|---|---|---|
| — | — | — | 尚无记录 |
