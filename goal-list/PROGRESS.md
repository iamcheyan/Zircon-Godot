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
- **M00** | `IN_PROGRESS` | hx90 隔离基线与 PC 中文专项门已复核；专用临时副本 ServerCore 实际 CWD/loopback/strace DB 路径、普通 QaDecA/B/C 登录、资源加载与三套 Xvfb 已直接证明。r6/r7 普通会合后，用 `MapView` 常量推导的悬停点逐对读取姓名牌：A 读 B/C、B 读 A/C、C 读 A/B 六个有序对均成功（A→C、B→C 需先把 C 移出树影）；仅 A 普通 Down 三步 `(402,341)→(402,344)`，B/C 在 A 新格位读到 `QaDecA`、旧格位无姓名牌，T-05 互见角色名+三步位移记窄 PASS。服务端不输出逐次坐标，坐标一致仅有间接证据；T-05 GM 通道子步骤未执行继续 BLOCKED；T-04 PlayerA/B/C 注册凭据仍缺；`@level 10` 拒绝保持 EXPECTED_REJECT | 6 | 1 | 0 | 0 | 2 | [本地 M00 报告](reports/M00-report.md)
- **M01** | `IN_PROGRESS` | QaDecA 方向键一步/反向恢复、QaDecB 临时角色删除、小退/进程重登等既有 PASS 保留；T-03 一组普通传送源↔D0002_001 往返窄 PASS；第二候选 `0→01@(335,774)` BFS 495步，普通移动至约 `(378,446)` 遇卫士/钉耙猫受击停步，未达源门，T-03整体仍BLOCKED。T-04 V/Tab边界既有部分通过；最新普通 QaDecB `windowfocus+B` 未开大地图、无 `[BigMap]` 事件，未点击世界地图，入口与焦点互斥仍BLOCKED。自动跑legacy/右键跑步、负重反向、卷轴/六面神石、完整位置持久化、多端同步仍未验收 | 16 | 2 | 0 | 0 | 5 | [本地 M01-report.md](reports/M01-report.md) / [M01/M16 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) / [M00 隔离报告](reports/M00-report.md) | 2026-12-10
- **M02** | `BLOCKED` | PC 中文专项 `npc-shops-ordinary-weapon-sale-r02` 仍 BLOCKED。r23：A/B 普通走到 `啊康`（武器店 `402,356`）与 `怡美`（防具店 `480,407`）并打开对话，`啊康` 无出售项、点“购买物品”可开商店列表。r24：用临时命中区诊断确认内嵌链接只覆盖选项前两字（屏幕 `(172,104)`），按此点击成功打开 `page=34067`、`DialogType=BuySell` 的「变卖」页（负重 11/51、金币 0、出售按钮）；右键选择 `平民布衣（男）` 得“无法出售 …该物品不可出售。”，`木剑`/`暗黑` tooltip 均 Bound/不可售，未产生 `NPCSell`（EXPECTED_REJECT 1）。QA 角色无任何可售物品与 5,000 金币，计划前置不成立；出售成交、面板初始余额、仓库、掉落与装备仍未验收 | 0 | 1 | 0 | 0 | 3 | [本地 M02-report.md](reports/M02-report.md) / [公开资源阻塞 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m02-items/2026-12-05-hx90-r01/README.md) | 2026-12-10
- **M03** | `IN_PROGRESS` | T-01 普攻/击杀/经验与怪物反击已有隔离证据；r27 攻击致死尝试未成功（A 37 `ObjectAttack` 对 B 1 `ObjectStruck`，与 r25 不一致，未归因）。r32 普通游玩升级窄 PASS：击杀猪/鸡共 5 只得 5 条 `GainedExperience`，第 5 次后 `LevelChanged`+`ObjectLeveled`+`StatsUpdate`+`DataObjectMaxHealthMana`，HP 上限 `52→66`、包袱上限 `51→52`，DC 仍 `3-6`（木剑 2-5+基础1-1）。技能入口仍 `Magics=0`/`Set1=[]`，技能学习/施放、道士召唤、野外 AI/Buff、死亡复活仍未验收 | 5 | 0 | 0 | 0 | 7 | [M03-report.md](reports/M03-report.md)
- **M04** | `IN_PROGRESS` | A/B 双向私聊、Local（`M04NEAR6A`）、视野外未投递（`M04FAR7A`）、Shout 等级门（EXPECTED_REJECT 2）与跨图私聊（`D0002_001`↔比奇县）既有证据保留。r21 好友添加/删除与重登持久化两项窄 PASS。r26/r36 黑名单：屏蔽页“添加屏蔽”建输入框 + Enter 提交收 `S.BlockAdd`（原始键码注入下再次成立）。r36 新边界：legacy 聊天条键入 `/QaDecA M04BLOCK26` 时前缀 `/QaDecA ` 被聊天条吞掉，B 收 13 字符 System（CannotFindPlayer），A `WhisperIn`=0；现代 UI Enter 未聚焦输入。解除后私聊恢复仍 BLOCKED，待查聊天前缀处理。好友在线状态、私聊开关、邮件投递与聊天历史仍未完成 | 15 | 3 | 0 | 1 | 4 | [M04 回归阻塞 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-06-hx90-r01) / [本地报告](reports/M04-report.md)
- **M05** | `IN_PROGRESS` | r14–r22 legacy：修复 BUG-012（Ctrl+G 被 G 分支吞掉）后悬停邀请生效；B `AllowGroup=false` 时 A 收“拒绝加入组队”（EXPECTED_REJECT），开启权限后邀请面板（BUG-011 修复）可接受并组成两人队伍。B 点“离队”后双方收 `GroupRemove`、队伍解散；修复 BUG-013（离队者本地列表残留队长）后不再残留。r22 组队频道：A 发 `!!M05GROUP22`，A/B 均收 `type=Group`，同屏非成员 C 收 0 条，记窄 PASS。legacy 组队窗邀请输入框焦点仍不可用（输入边界）；踢人/队长转移、离队提示、邀请超时、组队经验、LFG、实例限制仍未验收 | 3 | 1 | 0 | 3 | 1 | [M05 组队续测](reports/M05-report.md) / [BUGS](BUGS.md) / [预检 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m05-party/2026-12-05-hx90-r01/README.md)
- **M06** | `IN_PROGRESS` | r10–r20：`AllowTrade=false` 拒绝为 EXPECTED_REJECT；`@allowtrade` 后请求/接受/交易窗/拒绝/Escape 取消与双向 `TradeClose` 成立（BUG-009/BUG-010 复测）。r20 物品转移窄 PASS：右键放入交易格（`TradeAddItem`，负重 11→0），双方点 legacy 确认后两端 `TradeClose`+`ItemsChanged`+`WeightUpdate`，物品 A→B、金币 0 不变。r31 金币来源试探：普通 Shift+左键击杀牛（9 `ObjectAttack`→`ObjectDied`），`Space`/`Tab`/点击均无 `ObjectItem`/`ItemsGained`，无金币掉落，金币交换仍因双方 0 金币 BLOCKED。防骗二次确认/解锁时序、距离/朝向拒绝矩阵、断线清理仍未验收 | 2 | 1 | 0 | 2 | 1 | [M06 本地报告](reports/M06-report.md) / [BUGS](BUGS.md)
- **M07** | `BLOCKED` | 五种攻击模式 UI 轮换保留；r25 窄 PASS：`Ctrl+H`×4 到 `Attack: All`、右键装备木剑 `DC 1-1→3-6`、Shift+左键攻击相邻玩家产生 `ObjectAttack`/`ObjectStruck`/`HealthChanged`（B 52→约17，未死亡）。r33 观察：B 攻击卫士 `(406,343)` 一次交战被反击 `52/52→23/52`（约 29 点），后续仅回血未再被命中。该出生格未阻止玩家伤害，安全区禁 PK 仍无证据；五模式伤害/拒绝矩阵、灰红名与 PK 值、守卫持续仇恨、死亡惩罚仍未验收 | 2 | 0 | 0 | 0 | 1 | [M07 本地报告](reports/M07-report.md) | 2026-12-10
- **M08** | `BLOCKED` | 客户端 `GameStoreEnabled=false`、`ConsignmentEnabled=false`；寄售/商城窗口与购买、赠礼、收藏发送入口被关闭，未改变资产。寄售税费、撤单、商城商品与赠礼均未验收 | 0 | 0 | 0 | 0 | 1 | [M08 本地报告](reports/M08-report.md) | 2026-12-06 |
- **M09** | `BLOCKED` | legacy 裸 F 打开/关闭行会窗口窄 PASS 1 保留。本轮普通 QaDecA 现代行会创建页显示 7,500,000 成本，输入临时名后点击创建触发 `GuildCreate` 与后续 `Chat`，界面仍留创建页，无行会成员变化；但当前金币数和资金拒绝文案不可读，不计 EXPECTED_REJECT，也不判成功/BUG，计数不变。前置 M00/M04/M07 与成员/资金/物品状态未满足；行会创建/拒绝、邀请权限、仓库持久化、同行会免伤、宣战和攻城仍未验收 | 1 | 0 | 0 | 0 | 1 | [M09 本地报告](reports/M09-report.md) | 2026-12-10 |
- **M10** | `BLOCKED` | legacy 裸 N/HUD 菜单仍进入设置窗口；现代 `--zircon-ui` 普通 `R` 打开排行榜 PASS。BUG-014 修复后 r35 实机复测：改用 `libXtst` 原始键码注入（q24/a38/d40/e26/c54/b56、Shift 50）使输入框正确显示名字；搜索 `QaDecA` 收 73 字节 `RankSearch` 并显示 `4 | Lv.1 | QaDecA`，`QaDecC` 显示 `3 | Lv.1 | QaDecC`，BUG-014 `FIXED_VERIFIED`，新增搜索结果显示窄 PASS。`QaDecB` 搜索仍回空 RankInfo（可正常登录，疑存档名差异，待数据核对）。职业/在线筛选、Inspect、婚姻、外观、观战、师徒仍未验收 | 3 | 0 | 0 | 0 | 2 | [M10 本地报告](reports/M10-report.md) / [排行入口 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m10-social/2026-12-05-hx90-r01) | 2026-12-10
| **M11** | `BLOCKED` | legacy 裸 J 任务日志和裸 L 任务追踪器入口 PASS；翻页/里程碑及任务链继续 BLOCKED。现代 `--zircon-ui` 普通 QaDecA 按实际绑定 `Ctrl+W` 可打开运势查询窗口和本地结果列表；第一行“查询”可打开确认框，正常点击“确定”后确认框关闭，但网络记录没有新的客户端 FortuneCheck 出站帧，结果仍“未查询”。隔离 System.db 的 500 个物品中 `ItemEffect=FortuneChecker` 为 0，服务端对应配置为 null；真实运势、物品消耗、任务/NPC 进阶、宝箱礼包仍未验收 | 3 | 0 | 0 | 0 | 2 | [M11 本地报告](reports/M11-report.md) | 2026-12-09
- **M12** | `IN_PROGRESS` | 空槽自动药水 HP `0→100` 跨重启读回 HP100 的窄 PASS 保留；空槽启用框跨重启未回读仍 BLOCKED，不证明物品链接、自动使用、阈值触发或消耗。已定位并修复 r3 客户端加载阻塞：MirDB 并行读 System.db 时三层共享关系索引普通 Dictionary 存在竞态，改为 ConcurrentDictionary/GetOrAdd；Godot 客户端构建0 errors，普通 QaDecA 同隔离副本重新 `StartGame=Success`。自动药水 UI 同进程复核：基线空槽 HP100/MP0/启用，普通调节后 HP200/禁用，关闭重开仍 HP200/MP0/空槽/禁用；不作跨重启持久化结论，M12 计数不变。Horse 窗口入口 PASS；无坐骑 M 为 EXPECTED_REJECT；上马按钮为 KNOWN_LIMIT；现代 U 入口 `CompanionEnabled=false`、Dungeon Finder=false、Crafting/Fishing 前端缺失仍为 KNOWN_LIMIT；挖矿前置缺少可确认矿锄且不在有效矿区，保持 BLOCKED；伴侣/坐骑正向、自动喝药功能、挖矿钓鱼、副本、制作和并发仍未验收 | 5 | 1 | 4 | 1 | 3 | [本地 M12-report.md](reports/M12-report.md) / [BUG-001](BUGS.md)
- **M13** | `IN_PROGRESS` | 既有设置/音效/BGM/阴影持久化、键位重绑定修复、窗口拖动置顶和逐层 Escape 证据保留；r2 滚轮证据保留（可见位移不可证）。r30 复核：收到公告后裸按 `K` 无聊天记录窗口（各 window loc 不变、`f350Visible=False`）；`F10` 两次前后逐像素差异仅 222 px（场景动画），HUD 无显隐变化，两入口记 BLOCKED，不判缺陷。实际音频、分辨率/UI scale、过滤、货币、聊天翻页/K、技能条、穿点等继续未验收 | 40 | 0 | 4 | 1 | 19 | [本地 M13-report.md](reports/M13-report.md)
- **M14** | `IN_PROGRESS` | QaDecA 普通 NPC/子页证据保留；怡美对话入口 PASS（r24 补强：出售链接 `(172,104)` → `page=34067 BuySell` 变卖页与绑定物品拒绝），店员/图书管理员映射仍 BLOCKED。r23 新增 啊康（比奇武器店 `402,356`）对话与「购买物品」商品页窄 PASS（木剑 50…短剑 1,000）。PC 中文专项出售闭环不替代 QaDec 当前角色；杂货商商品页/金币不足 EXPECTED_REJECT、金氏卖肉入口 BLOCKED、T-03 关闭不穿透窄 PASS 保留。未触发购买或修改资产；全图扫描、其它城镇服务与完整交易闭环仍未完成 | 10 | 1 | 0 | 0 | 6 | [本地 M14-report.md](reports/M14-report.md)
- **M15** | `IN_PROGRESS` | 静态审计覆盖 RefreshStats/公式路径；非 live 隔离 BaseStat 360 行（四职业 Lv1–90）与 15 参考点复核保留，Lv90/91/100/255 推算均选 Lv90。r32 新增窄 PASS：普通游玩升到 Lv2 后实机 HP `66/66`、包袱上限 `52` 与 Warrior/Lv2 BaseStat 一致（MP/命中/敏捷未取到；DC `3-6` = 基础 1-1 + 木剑 2-5）。仍不覆盖三职业、Lv11/22/44/90、套装/Buff、七元素伤害、经验组队与掉率；事件集合空按 KNOWN_LIMIT，总体验收未完成 | 1 | 0 | 1 | 0 | 5 | [本地静态审计报告](reports/M15-report.md) / [离线采样方案](reports/M15-formula-sampling-plan-2026-12-03.md) | 2026-12-10
- **M16** | `IN_PROGRESS` | 静态 JSON 基线/地图拓扑与隔离副本关系复核完成：items 371/366、skills 61（13/26/22）、monsters 191（188/43/3）、missions 24、NPC 230；非 live System.db 版本 2026.10.18.8，只读计数 ItemInfo 500、MagicInfo 61、MonsterInfo 126、MapInfo 627、MovementInfo 1757、RespawnInfo 2156、DropInfo 5617。独立关系审计：指定关键非空外键悬空 0、DropInfo 反向差异 0；61 本书 49 有 DropInfo、19 有 NPCGood、12 无任何已检查配置来源；47 项 source-confirmed 物品映射中 11 个索引缺于副本。只读复核确认当前资料站独立列表与仓库三支 audit 脚本要求的旧 `wiki_data_v2` wrapper 不兼容，三支脚本均未生成结论；本轮无新增 PASS/BUG/NEEDS_DB_DECISION。仅证明非 live 静态关系，live 等价和真实可获取仍未核实；BUG-003–BUG-007 保持 `NEEDS_DB_DECISION`，15 件实取样本、T-03/T-04 实机仍未完成 | 0 | 0 | 0 | 5 | 0 | [M16 精确对账 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-06-hx90-r01) / [离线关系](reports/M16-static-acquisition-map-2026-12-03.md) / [本地报告](reports/M16-report.md) | 2026-12-10

---

## 人工验收签核记录

| 日期 | 验收范围 | 结论 | 备注 / 后续指令 |
|---|---|---|---|
| — | — | — | 尚无记录 |
