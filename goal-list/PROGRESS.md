# 全局进度看板（PROGRESS）

> **验收入口**：每完成一个模块，执行智能体必须更新本表对应行。
> 状态流转：`TODO` → `IN_PROGRESS` → `DONE`（全过/仅含 `KNOWN_LIMIT`）或 `DONE_WITH_BUGS`（含真缺陷）或 `BLOCKED`。

## 总体汇总

- **当前阶段**：M00 资源门和客户端资源路径修复已完成；三端普通登录、地图首帧渲染及 QaDecA 单步移动已确认，A/C 收到移动事件，但 B 未观察到对应移动，M00 同屏互见与完整移动同步仍未验收。M04 邮件发送未验证，BUG-002 保持 `IN_FIX`；M16 非 live 对账与数据决策项保持原状。
- **测试服配置**：按授权停机后恢复同一套专用 loopback QA 服务和现有角色数据，未另建服务或替换数据库。QA worktree `Debug/Client` 已补为指向 `/home/tetsuya/mir2ei` 的资源符号链接；该实例不等于一次性隔离副本。
- **测试角色别名**：本轮只操作 `QaDecA/B/C` 普通 QA 角色；没有使用 GM `TestHero`、其他账号或凭据。

- **hx90 当前状态**：ServerCore PID `3225463` 监听 loopback 7000/3000；A/B/C PID `3261137/3261139/3261141` 均连接 7000，地图 `0` 首帧绘制和贴图缺失诊断通过。QaDecA 两次单步移动在 A/C 有事件证据，B 未同步可见；M04/M01–M16 写状态验收仍未完成。

---

## 独立经典 UI 汉文标签目标的边界

经典客户端韩文标签中文覆盖另由 `../.artifacts/npc-dialog-layout-20261202/docs/GOAL_PC_CLASSIC_CHINESE_UI_LABELS.md` 跟踪，不属于 M00–M16 模块状态。M13 可交叉引用该目标已经验证的截图/实例编号，但不能以中文覆盖进度替代 M13 的控件可用性、多分辨率、设置持久化及音画验收；两个目标的统计分别维护。

---

## 模块进度矩阵

| Wave | 模块 | 状态 | 负责人 / 会话 | PASS | EXPECTED_REJECT | KNOWN_LIMIT | BUG | BLOCKED | 报告链接 | 更新日期 |
|---|---|---|---|---:|---:|---:|---:|---:|---|---|
| 0 | [M00 环境与账号基建](modules/M00-环境与账号基建.md) | `IN_PROGRESS` | 单实例停启、三端连通与地图首帧已确认；活动 ServerCore CWD/loopback 已核对，但日志与 FD 未证实实际 DB 路径，数据库隔离门 BLOCKED；三端移动同步证据不足 | 3 | 0 | 0 | 0 | 1 | [M00 启动门复核 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m00-environment/2026-12-06-hx90-r01/README.md) / [本地 M00 报告](reports/M00-report.md) | 2026-12-08 |
- **M01** | `IN_PROGRESS` | 地图首帧正常；QaDecA 左键短走与本轮方向键一步移动/反向恢复均有截图及 `ObjectMove` 证据，Tab 大地图打开/关闭及地图内容通过，V 小地图开关通过；大地图保持打开时 Q 成功叠加背包且大地图/HUD 仍可见，快捷键互斥 PASS。大地图覆盖层内鼠标点击后窗口关闭且日志继续出现 `ObjectMove`，鼠标焦点互斥未取得通过证据，记为 BLOCKED。裸 B 未出现大地图覆盖层或 BigMap 日志；当前 legacy 裸 B 实际切换技能条，不能作为小地图放大。裸 T 两次后小地图日志和截图仍为 128×128，未取得 256×256 surface，尺寸切换 BLOCKED。裸 D 直接打开任务窗而非自动跑；右键跑步受 `canRun=False` 阻塞。建筑入口未过图，卷轴、自动跑/跑步、多端同步仍未验收 | 10 | 0 | 0 | 0 | 4 | [M01 地图控件 r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m01-movement/2026-12-04-hx90-r02) / [本地历史登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-08 |
| 1 | [M02 物品装备仓库与掉落](modules/M02-物品装备仓库与掉落.md) | `BLOCKED` | QaDecB/C 可见物品与金币资源不足 | 0 | 0 | 0 | 0 | 3 | [M02 资源阻塞 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m02-items/2026-12-04-hx90-r01/README.md) | 2026-12-04 |
- **M03** | `IN_PROGRESS` | QaDecA 普攻/击杀/经验 T-01 通过；E 技能书可达但 `Magics=0`、`Set1=[]`、已学/已绑定技能均为 0，F1 未施法，T-02/T-03 前置阻塞；本轮比奇安全区静止观察约 20 秒仅有怪物生成/首帧，无攻击/受击/伤害事件，不能外推野外 AI，T-05 仍未验收；道士召唤、死亡复活仍未验收 | 2 | 0 | 0 | 0 | 6 | [M03 T-01 r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m03-combat/2026-12-05-hx90-r02/README.md) / [本地报告](reports/M03-report.md) | 2026-12-08 |
- **M04** | `IN_PROGRESS` | A/B 双向私聊直接证据保留；附近频道 A/C 可见、B 未见；legacy `,` 通信窗口和 `.` 写邮件页可开关、字段控件可见，入口 PASS，未填写或发送；收件箱页签屏幕点击未可靠命中，第二次点击误开地图 NPC 菜单，未产生 MailOpened/MailDelete/MailGetItem，收件箱仍 BLOCKED；历史邮件仅触发 `MailSend` 无投递回执；好友/黑名单/跨图仍 BLOCKED | 10 | 1 | 0 | 1 | 4 | [M04 回归阻塞 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-06-hx90-r01/README.md) / [本地报告](reports/M04-report.md) | 2026-12-08 |
- **M05** | `BLOCKED` | T-01 权限热区实测两次产生 `GroupSwitch` 并恢复；A 组队添加热区显示输入框并接受 QaDecB 文本，但 Enter 后无 `GroupInvite` 出站包、B 无邀请弹窗、服务端无邀请结果；邀请接受/拒绝、成员变化、频道、LFG、踢人/退队仍未验收 | 0 | 0 | 0 | 0 | 2 | [M05 组队续测](reports/M05-report.md) / [预检 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m05-party/2026-12-05-hx90-r01/README.md) | 2026-12-06 |
- **M06** | `BLOCKED` | legacy 交易入口预检：聊天焦点按裸 C 明确进入 Chat；释放焦点后再次按 C 仍无 TradeRequest 出站包或服务端拒绝结果，未改变交易/物品/金币状态。交易开关、距离拒绝、取消、防骗、资产守恒与边界拦截均未验收 | 0 | 0 | 0 | 0 | 1 | [M06 本地报告](reports/M06-report.md) | 2026-12-06 |
- **M07** | `BLOCKED` | T-01 安全区预检：A `Ctrl+H` 成功产生 `ChangeAttackMode`，随后恢复初始模式；A/B 比奇坐标 `(477,410)`/`(405,370)` 不相邻，B 普通移动虽有 `ObjectMove` 但无最终坐标证据，未形成有效玩家攻击目标，安全区禁 PK及其余模式/红名用例未验收 | 0 | 0 | 0 | 0 | 1 | [M07 本地报告](reports/M07-report.md) | 2026-12-06 |
- **M08** | `BLOCKED` | 客户端 `GameStoreEnabled=false`、`ConsignmentEnabled=false`；寄售/商城窗口与购买、赠礼、收藏发送入口被关闭，未改变资产。寄售税费、撤单、商城商品与赠礼均未验收 | 0 | 0 | 0 | 0 | 1 | [M08 本地报告](reports/M08-report.md) | 2026-12-06 |
- **M09** | `BLOCKED` | legacy 裸 F 实机打开「行会」窗口，可见帮派/行会页签及创建/管理/成员/仓库控件，再按 F 关闭，入口子项 PASS；未触碰写状态控件。GuildDialog 创建/成员/仓库/行会战和城堡控件源码存在，但前置 M00/M04/M07 与资金、成员、物品状态未满足；行会创建/拒绝、邀请权限、仓库持久化、同行会免伤、宣战与攻城均未验收 | 1 | 0 | 0 | 0 | 1 | [M09 本地报告](reports/M09-report.md) | 2026-12-08 |
- **M10** | `BLOCKED` | legacy 裸 N/HUD 菜单进入设置窗口，R/当前菜单未产生 RankRequest 或 Rankings/Inspect 包；现代 MenuDialog 源码入口不能替代 legacy 实机证据。婚姻、婚戒、外观、排行榜、Inspect、观战、师徒均未验收 | 0 | 0 | 0 | 0 | 2 | [M10 本地报告](reports/M10-report.md) / [排行入口 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m10-social/2026-12-05-hx90-r01/README.md) | 2026-12-06 |
- **M11** | `BLOCKED` | legacy 裸 J 实机打开左侧任务日志，可见 `QUESTS`/`DONE QUESTS` 页签，列表为空，再按 J 关闭并恢复世界/HUD，入口 PASS；裸 L 打开底部中央空任务追踪器，再按 L 关闭，入口 PASS；任务窗 legacy 下方翻页热区点击后无页面/标签/内容变化，未产生 SendQuest、Milestone 或奖励请求，翻页/里程碑入口 BLOCKED；未点击上方跟踪/接受热区。legacy `Ctrl+W` 实测显示角色/装备面板，未出现可辨认运势窗口或 `FortuneCheck` 请求；任务接取/推进/提交/放弃重接、追踪内容更新、里程碑、NPC 进阶、宝箱/礼包与真实运势均未验收 | 2 | 0 | 0 | 0 | 2 | [M11 本地报告](reports/M11-report.md) | 2026-12-08 |
- **M12** | `IN_PROGRESS` | BUG-001 已记录；legacy 裸 A 自动药水窗口可打开/关闭，显示 HP/MP 配置行，未触碰药品选择或启用控件，自动使用仍未验收；legacy 裸 S 与 Ctrl+S 均可打开 Horse 窗口并再次按键关闭，未触碰上马/下马/隐藏/召回控件，坐骑正向流程仍未验收；`DungeonEnabled=false`，legacy/HUD/默认键位无 Dungeon Finder 可达入口；客户端无 Crafting dialog/发送入口而服务端仍有 Crafting 协议，按 KNOWN_LIMIT 记录。QaDecA 普通 UI 按 `U` 未打开伴侣窗口；无坐骑时按 `M` 收到 `MountFailed`，记 EXPECTED_REJECT，角色保持步行。FishingDialog/协议存在但 StartFishing 无生产调用方、默认键位无入口，记 KNOWN_LIMIT；挖矿/钓鱼资源条件、伴侣完整流程、坐骑状态同步、副本、制作与 15 分钟并发仍未验收 | 2 | 1 | 2 | 1 | 3 | [M12 本地报告](reports/M12-report.md) / [BUG-001](BUGS.md) | 2026-12-08 |
- **M13** | `IN_PROGRESS` | 既有设置/音效 UI、BGM 滑块、Q/W/E/P/F/J、背包空格、Z 腰带通过；legacy H 帮助窗口同键打开/关闭通过，正文明确为空；聊天窗口 PageUp/PageDown 发送后保持可见但仅有一条欢迎公告，未取得可辨认滚动位移，翻页 BLOCKED；聊天输入聚焦时 `K` 只输入字符，释放焦点后两次 K 有 Chat/Hint 事件但无可见频道或模式变化，聊天模式 BLOCKED；聊天输入聚焦时输入 `QW EBP` 未触发全局窗口快捷键，Escape 取消后世界/HUD恢复，PASS；legacy Ctrl+E 源码绑定指向 MagicBarWindow，但实机两次 Ctrl+E 只显示/关闭技能书覆盖层，未出现独立 12 槽技能条，技能条显示/隐藏 BLOCKED；legacy HUD 技能入口正确点击产生 MagicLegacy 刷新，但前后截图未显示独立新增技能条，记 BLOCKED；legacy 裸 B 源码直接切换 `_magicBar.Visible`，实机两次 B 的 1–6 技能行前后无可辨认变化，记 BLOCKED；legacy F10 源码调用 HUD 显隐，但实机两次及窗口目标重试均无 HUD 变化或切换日志，记 BLOCKED；legacy Q 角色窗 F200 属性视图与 F201 扩展装备视图可点击往返通过；现有木剑 Tooltip 显示名称、类型、耐久 4/4、重量 5，提示框保持在 1400×900 画面内；legacy 背包标题带可拖动，原先顶部裁切的窗口可移至画面内且受 viewport 边界约束；Q/W 窗口重叠后点击角色窗标题带可将其置顶，背包仍保持打开；背包滚轮事件已发送但网格/锁链未取得可辨认翻页，滚动子项 BLOCKED；已穿戴装备 Tooltip 本轮未取得，因 F201 切换按钮被包袱窗口遮挡，记 BLOCKED；完整 CharacterDialog 现代主页签、七个 stat 页签及 Discipline/Fame/Hermit 无 legacy 可点击入口，继续 BLOCKED。1280×720 地图/HUD 与 Q 背包不裁切；Q/W 双窗并排不重叠，地图点击后两窗仍可见且位置不变，连续两次 ESC 逐层关闭且地图/HUD 保持可见；Ctrl+F 掉落过滤入口可达但输入/保存闭环 BLOCKED；Ctrl+O 聊天选项窗口及控件可见，保存所有点击后出现“聊天布局已保存”且窗口保持打开，保存与关闭 PASS；重新加载无可见状态变化，未充分验收；重置所有点击后未取得单一主聊天列表结果，BLOCKED。Ctrl+C 货币窗口未打开，入口 BLOCKED。legacy `O` 设置窗实际隐藏现代页签与 `_page`，只显示 F750 音频/阴影选项，快捷键设置与 KeyBindDialog 不可达，记 BLOCKED。1600×900、1920×1080、2K、4K 及 `ZIRCON_UI_SCALE=2` + 2560×1440 均未取得完整原生高分辨率布局：scale=2 日志生效但 viewport/截图仍为 1400×900，Q 背包放大后顶部/右侧裁切，大地图被遮挡。设置持久化复测中阴影开关截图显示 ON，但 INI 点击后及重启后均为 false，UI/配置证据矛盾，记 BLOCKED、不判已确认 BUG。背包空格复测未复现穿点，仍无法归因 `ObjectMove`。音效配置仍为 true；N=设置、S=坐骑映射由源码复核但坐骑功能未验收。实际音频输出、可重复穿点仍未验收 | 28 | 0 | 2 | 0 | 26 | [M13 r11](https://github.com/iamcheyan/Zircon/blob/qa/full-playthrough-prep-20261203/goal-list/reports/M13-report.md) / [本地报告](reports/M13-report.md) | 2026-12-08 |
- **M14** | `IN_PROGRESS` | QaDecA 普通 NPC/子页证据保留；怡美 `ObjectID=40` 对话入口 PASS，第一项未推进脚本链；店员 `ObjectID=39` 两次普通点击未触发请求；比奇啊康 `ObjectID=13` 修理入口本轮未出现在当前对象列表，点击可见铁匠外观无 `NPCLegacy`/`NPCResponse`，修理页保持 BLOCKED；独立 CellToScreen 几何复核证明图书管理员 `(473,428)` 初始对象基线约 `(484,1008)` 在画面外，之前视觉点 `(846,321)` 实际对应怡美，普通移动未取得新中心/坐标，图书管理员保持目标不可达/点击映射 BLOCKED。六面神石资料坐标仍仅产生 `ObjectMove`，未扣费/切图。全图扫描、其他城镇服务、买卖/修理/仓库/传送闭环仍未完成 | 6 | 1 | 0 | 0 | 5 | [M14 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m14-npc/2026-12-05-hx90-r01/README.md) / [r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m14-npc/2026-12-05-hx90-r02) / [本地报告](reports/M14-report.md) | 2026-12-08 |
| 4 | [M15 角色属性战斗公式与爆率数值校验](modules/M15-角色属性战斗公式与爆率数值校验.md) | `TODO` | 离线采样方案已记录；M00 数据库隔离门未通过，实机战斗采样暂停 | 0 | 0 | 0 | 0 | 0 | [离线方案](reports/M15-formula-sampling-plan-2026-12-03.md) | 2026-12-06 |
- **M16** | `IN_PROGRESS` | 静态 JSON 基线与地图拓扑复核完成：items 371/366、skills 61（13/26/22）、monsters 191（188/43/3）、missions 24、NPC 230；离线审计发现 1,039 条 MovementInfo 中 3 个不可站端点、53 条单向边。非 live System.db 本轮未找到，未读 live DB；BUG-003–BUG-007 `NEEDS_DB_DECISION`、15 件获取样本、T-03/T-04 实机仍未完成 | 0 | 0 | 0 | 5 | 0 | [M16 精确对账 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-06-hx90-r01/README.md) / [离线关系](reports/M16-static-acquisition-map-2026-12-03.md) / [本地报告](reports/M16-report.md) | 2026-12-06 |

---

## 人工验收签核记录

| 日期 | 验收范围 | 结论 | 备注 / 后续指令 |
|---|---|---|---|
| — | — | — | 尚无记录 |
