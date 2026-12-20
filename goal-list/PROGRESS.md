# 全局进度看板（PROGRESS）

> **验收入口**：每完成一个模块，执行智能体必须更新本表对应行。
> 状态流转：`TODO` → `IN_PROGRESS` → `DONE`（全过/仅含 `KNOWN_LIMIT`）或 `DONE_WITH_BUGS`（含真缺陷）或 `BLOCKED`。

## 总体汇总

- **当前阶段**：M00 T-02 已在 Debian 私有副本取得窄 PASS：精确提交 `d19f5914` 顺序构建 0 warning/error，ServerCore 以私有 CWD/loopback 启动，strace 证明实际打开私有 System.db/Users.db，随后清理。T-04 新注册三职业账号仍因目标卡身份未配置而 BLOCKED；T-05 GM 通道也未执行，且本轮最多一个 Godot 不能完成三端同步。M01–M16 继续沿用各报告的增量证据和未覆盖项。
- **测试服配置**：最近实际运行是 `/tmp/zircon-debian-m00.IuwkIP` 私有副本、ServerCore loopback `127.0.0.1:17000`；strace 已证明实际读取私有 System.db/Users.db，服务已正常停止，端口已释放。后续写状态用例仍必须使用一次性数据库副本；本轮未启动 Godot、未注册/登录账号。
- **测试角色别名**：现有普通角色 QaDecA/B/C；未读取或使用 GM 凭据，未完成目标卡的新注册账号测试。
- **Debian 迁移状态（2026-12-14）**：报告 worktree `qa/full-playthrough-prep-20261203` clean 且与 origin 一致；`zircon-debian-qa` 是本目标 OMP 会话；当前无 QA ServerCore/Godot 或 17000/17001/13000 监听。受保护配置中未发现本目标所需 PlayerA/B/C、GM 环境变量；只保留已有断点，不读取凭据内容。
- **运行门核对**：2026-12-14 07:28–07:38 进行了 11 个每分钟只读样本；无 QA 进程/目标端口、load 和内存达标，但第 5、6 个 CPU PSI some avg10 为 59.47%/38.79%，连续门失败。未启动 build、ServerCore 或 Godot；真实注册前需重新满足完整门控。
- **目标继续顺序**：HX90 handoff 停在 M00 T-04 受保护 PlayerA/B/C 注册身份缺失；T-05 GM 通道也未测。M00 通过前不得开始 M01–M16。历史各模块增量证据和断点以对应 reports/Mxx-report.md 及其后 run-log 条目为准，不用 2026-12-03 的旧 BLOCKED 摘要覆盖后续已执行记录。

---

## 独立经典 UI 汉文标签目标的边界

经典客户端韩文标签中文覆盖另由 `../.artifacts/npc-dialog-layout-20261202/docs/GOAL_PC_CLASSIC_CHINESE_UI_LABELS.md` 跟踪，不属于 M00–M16 模块状态。M13 可交叉引用该目标已经验证的截图/实例编号，但不能以中文覆盖进度替代 M13 的控件可用性、多分辨率、设置持久化及音画验收；两个目标的统计分别维护。

---

## 模块进度矩阵

| Wave | 模块 | 状态 | 负责人 / 会话 | PASS | EXPECTED_REJECT | KNOWN_LIMIT | BUG | BLOCKED | 报告链接 | 更新日期 |
|---|---|---|---|---:|---:|---:|---:|---:|---|---|
- **M00** | `DONE` | 2026-12-20 continuous local route closed the prior openbox and GM gaps: openbox plus three isolated Xvfb displays produced 1280x720 evidence; a same-process disposable GM setup survived restart; real EI `TestHero` login and `@gamemaster` produced `GAMEMASTER deactivated`; A/B/C real EI clients entered the world and A three-step movement was read as `QaAlpha` at the new position from B and C. Prior real EI registration evidence for the three ordinary roles remains preserved. No code fix or data decision. | 5 | 1 | 0 | 0 | 0 | [M00 report](reports/M00-report.md) | 2026-12-20
- **M01** | `IN_PROGRESS` | 2026-12-20 普通 QaAlpha、PC 默认 EI UI、loopback 一次性副本补齐 T-01 临时角色创建→入世界→Alt+X 小退→EI 删除→全新客户端重登核对，角色列表从 2 回到 1，记窄 PASS；错误密码与重名仍为 EXPECTED_REJECT。既有恢复轮完成随机传送卷购买/双击消耗与位置跃迁、六面神石取消/收费传送和精确位置重登；回城卷 ItemInfo 存在但无 NPCGood，记 KNOWN_LIMIT。真实 EI 资源与日志脱敏路径已复测，WIL 帧数/资源根正确、地图首帧缺图为 0；BUG-024 已 FIXED_VERIFIED。T-04 以 EI 真值修正：B 是技能条，Tab 独立覆盖层焦点窄 PASS 保留；默认 EI `V` 隐藏/恢复小地图、`T` `128→256→128` 尺寸切换和关闭后移动恢复闭环，BUG-025 已 FIXED_VERIFIED。T-03 新鲜门点实验均因市场/建筑/树木/动态对象或野外死亡停在前置，仍未取得第二处真实地图连接，不判传送 BUG；`01→D1411` 的真实 HUD 纠正落点属于 `.map` 不可行走分量；新增完整地图副本中的随机卷 D001 候选在 `(228,204)` 被野外动态战斗从 `52/52` 打到 `-3/52`，未到门点，仍记前置阻塞。新增 BUG-026：本地玩家复活包仅清理对象列表状态，遗留 `_player.Dead=true` 使普通移动被门控；最小复活状态修复已在真实 EI/普通玩家/同一 dead disposable 快照原路径复测，`ObjectRevive` 后单枚 Up 收到 `DataObjectLocation/ObjectMove`，BUG-026 `FIXED_VERIFIED`。第二神石候选仍未完成：历史 dead 快照首包位置不安全，未将候选结果计作 NPC 功能结论。当前统计保持 `PASS 30 / EXPECTED_REJECT 2 / KNOWN_LIMIT 1 / BUG 0 / BLOCKED 4`（BUG 列按未修复缺陷计）。 | 30 | 2 | 1 | 0 | 4 | [M01 report](reports/M01-report.md) / [BUG-023](BUGS.md) / [BUG-024](BUGS.md) / [BUG-025](BUGS.md) / [BUG-026](BUGS.md) | 2026-12-20
- **M02** | `IN_PROGRESS` | r23/r24 出售入口与绑定拒绝、r51 药水出售、r69/r70 拆分合堆、r72 取消、r87–r88 地面丢弃、r89 木剑穿脱、r90 地面拾取、r94 性别反向拦截、r98 丢 1 金币并拾回、r100 中键加锁/解锁与锁定丢弃拦截、r107 掉落金币归属保护、r119 护甲穿、装备交换与卸下、r134 物品保护期内拒绝拾取、r136 换武器双端外观实时同步（B 端 PlayerView 由 M-Weapon11 变 M-Weapon1，存档槽 1000）等证据保留。r85 武器出售仍受路线与菜单限制；r133/r134 的 10 分钟到期放行因清理竞态未判定。BUG-020 OPEN：交易加入路径未校验 `Locked`（静态，未做资产转移）。保护期外拾取、锁定物品出售/交易实测、仓库仍待验收 | 12 | 2 | 0 | 0 | 4 | [本地报告](reports/M02-report.md)
- **M03** | `IN_PROGRESS` | r32 普通击杀并升至 2 级；r52 完整隔离条件下死亡（HP 0/52）后普通注销重进，收到 `ObjectRevive` 但 HUD 仍 `0/0`，BUG-015 复现。r104 静态追踪把根因缩小为“复活包不含绝对值 + 客户端按增量叠加”：`S.ObjectRevive` 无生命字段、`OnObjectRevive` 不重置血量，`TownRevive` 后仅由 `ProcessHPMP` 发 `CurrentHP-DisplayHP`；可解释 r78 的 `104/52`，但缺包级抓包证明重复点。服务端复活后实际血量、主动复活和最终修复仍待验证 | 5 | 0 | 0 | 1 | 7 | [本地报告](reports/M03-report.md) / [BUGS](BUGS.md)
- **M04** | `IN_PROGRESS` | A/B 双向私聊、Local、视野外未投递、Shout 等级门与跨图私聊、r21 好友持久化、r38 屏蔽恢复、r83–r84 在线/离线实时同步等证据保留。r91 自定义状态实时同步窄 PASS。r108–r126 邮件发送、实时收件/已读、附件发送/领取、金币发送/领取均取得窄 PASS。r127 自寄、r149 屏蔽后寄信、r152 屏蔽后私聊、r168 对不存在角色私聊/寄信（系统提示「无法找到角色」）均记 EXPECTED_REJECT。r131 BUG-002 `FIXED_VERIFIED`。r148 屏蔽添加、r151 同会话移除均落库窄 PASS。r150 重登屏蔽页为空，BUG-019 OPEN。r109–r111 收件箱 BUG-017 OPEN。r166 两封间隔 11 秒的实时邮件在收件箱显示两行且旧行详情正确，窄 PASS；10 秒内连发第二封被服务端静默丢弃（观察）。屏蔽后的组队/交易频道、解除后恢复、余额不足/满仓未覆盖 | 28 | 8 | 0 | 2 | 4 | [M04 回归阻塞 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-06-hx90-r01) / [本地报告](reports/M04-report.md) / [BUGS](BUGS.md)
- **M05** | `IN_PROGRESS` | r14–r22 legacy：邀请/接受/离队/解散与组队频道窄 PASS（BUG-011/012/013 保留）；r37 成员双端可见，踢人/转让入口为 KNOWN_LIMIT。r171 legacy 无 LFG 编辑器；BUG-021 `INVALID`。r186 A 发布后 B 经 HUD 入口收到列表并看到 A，A 禁用后 B 收 `GroupUpdate` 且行消失，发布/取消窄 PASS；B 用 `P` 打开时列表空且无新列表包，快捷键绕过订阅，登记 BUG-022 OPEN。r187 B 从 HUD 列表请求加入、A 经“添加/邀请”输入角色名提交后，双端收到 `GroupMember`，B 收 `GroupUpdate`，显示 `[02/04] PvE`，加入与成员同步窄 PASS，PASS +1。邀请弹窗接受/拒绝、超时、组队经验及实例限制仍未验收 | 5 | 1 | 1 | 4 | 1 | [M05 报告](reports/M05-report.md) / [BUGS](BUGS.md)
- **M06** | `IN_PROGRESS` | r20 物品转移窄 PASS；r54 全额 715 与 r62 部分 100 金币交易守恒。r81/r117 BUG-016 静态路径确认，仍 OPEN。r147 相向站位 TradeOpen 窄 PASS；r156 非相邻被拒（EXPECTED_REJECT）。r162/r163 关闭与正常断线清理、r167 移动拦截、r172/r173/r174 报价取消守恒均窄 PASS。r178 按住约 250 ms 点击后成交：A 715→704、Pork 转给 B（slot3），B 0→11，窄 PASS；键入 1 后实际转移 11 的原因及此前确认点击失败原因均未确定。r190 留存 11 个连续资源门样本，但现代交易键/HUD 入口均未形成 TradeRequest，未执行强制断线，记 BLOCKED，不改变计数。强制断网、断线前带报价回滚、点击地面移动与 BUG-016 改价复测仍未验收 | 12 | 2 | 0 | 3 | 2 | [本地报告](reports/M06-report.md) / [BUGS](BUGS.md)
- **M07** | `BLOCKED` | 五种攻击模式 UI 轮换保留；r25 窄 PASS：`Ctrl+H`×4 到 `Attack: All`、右键装备木剑 `DC 1-1→3-6`、Shift+左键攻击相邻玩家产生 `ObjectAttack`/`ObjectStruck`/`HealthChanged`（B 52→约17，未死亡）。r33 观察：B 攻击卫士 `(406,343)` 一次交战被反击 `52/52→23/52`（约 29 点），后续仅回血未再被命中。该出生格未阻止玩家伤害，安全区禁 PK 仍无证据；五模式伤害/拒绝矩阵、灰红名与 PK 值、守卫持续仇恨、死亡惩罚仍未验收 | 2 | 0 | 0 | 0 | 1 | [M07 本地报告](reports/M07-report.md) | 2026-12-10
- **M08** | `BLOCKED` | 客户端 `GameStoreEnabled=false`、`ConsignmentEnabled=false`；寄售/商城窗口与购买、赠礼、收藏发送入口被关闭，未改变资产。寄售税费、撤单、商城商品与赠礼均未验收 | 0 | 0 | 0 | 0 | 1 | [M08 本地报告](reports/M08-report.md) | 2026-12-06 |
- **M09** | `BLOCKED` | legacy 裸 F 打开/关闭行会窗口窄 PASS 1 保留。本轮普通 QaDecA 现代行会创建页显示 7,500,000 成本，输入临时名后点击创建触发 `GuildCreate` 与后续 `Chat`，界面仍留创建页，无行会成员变化；但当前金币数和资金拒绝文案不可读，不计 EXPECTED_REJECT，也不判成功/BUG，计数不变。前置 M00/M04/M07 与成员/资金/物品状态未满足；行会创建/拒绝、邀请权限、仓库持久化、同行会免伤、宣战和攻城仍未验收 | 1 | 0 | 0 | 0 | 1 | [M09 本地报告](reports/M09-report.md) | 2026-12-10 |
- **M10** | `BLOCKED` | legacy 裸 N/HUD 菜单仍进入设置窗口；现代 `--zircon-ui` 普通 `R` 打开排行榜 PASS。BUG-014 修复后 r35 实机复测：`RankSearch` 按名显示 `Lv.1` 结果，BUG-014 `FIXED_VERIFIED`。r76/r77 职业与在线筛选为窄观察。r130 打开排行后职业/在线筛选标签往返、列表显示 `Lv.1 QaDecA`，选中并观察后展开面板显示 `AC 0-0`、`DC 3-6` 等，记窄 PASS。观战、婚姻、师徒与外观联动仍未验收 | 4 | 0 | 0 | 0 | 2 | [M10 本地报告](reports/M10-report.md) / [排行入口 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m10-ranking/2026-12-05-hx90-r01)
| **M11** | `BLOCKED` | legacy 裸 J 任务日志和裸 L 任务追踪器入口 PASS；翻页/里程碑及任务链继续 BLOCKED。现代 `--zircon-ui` 普通 QaDecA 按实际绑定 `Ctrl+W` 可打开运势查询窗口和本地结果列表；第一行“查询”可打开确认框，正常点击“确定”后确认框关闭，但网络记录没有新的客户端 FortuneCheck 出站帧，结果仍“未查询”。隔离 System.db 的 500 个物品中 `ItemEffect=FortuneChecker` 为 0，服务端对应配置为 null；真实运势、物品消耗、任务/NPC 进阶、宝箱礼包仍未验收 | 3 | 0 | 0 | 0 | 2 | [M11 本地报告](reports/M11-report.md) | 2026-12-09
- **M12** | `IN_PROGRESS` | 既有空槽 HP 阈值读回及坐骑窗口等证据保留。r59 自动治疗药低血量触发/消耗窄 PASS；r78 新隔离进程重入后保留链接并在两次普通受击后各消耗 1 个药、HP 恢复；同时观察到死亡后 `ObjectRevive`，保存副本 HP 52 而客户端 HUD 104/52，BUG-015 相关 M03 记录仍保留。r101 双槽链接因堆叠药水数量框打断，第二行 HP 仍 0，优先级未裁断。阈值相等边界、多槽优先级、坐骑/伴侣、挖矿钓鱼、副本、制作和并发仍未验收 | 7 | 1 | 4 | 1 | 3 | [本地 M12-report.md](reports/M12-report.md) / [BUG-001](BUGS.md)
- **M13** | `IN_PROGRESS` | 既有设置/音效/BGM/阴影持久化、键位重绑定修复、窗口拖动置顶和逐层 Escape 证据保留。r30 裸 `K`/`F10` 入口记 BLOCKED。r106 `ZIRCON_UI_SCALE=2` 背包首格中键锁定窄 PASS。r142 声音页后台播放/音乐音量写入并跨重启保留，窄 PASS。r143 `Ctrl+C` 货币窗显示与存档一致，窄 PASS；过滤窗口仅观察。r157 配置页分辨率 1280x768→1024x768，窗口即时变化并跨重启生效，窄 PASS。r194 普通聊天输入生成消息后，PageUp 显示较早一行、PageDown 回到底部消息，HUD 聊天翻页窄 PASS；独立 F350 聊天弹窗未覆盖。实际音频、全屏/无边框组合、布局完整性、过滤效果、独立聊天弹窗、聊天模式、技能条、穿点等继续未验收 | 45 | 0 | 4 | 1 | 19 | [本地 M13-report.md](reports/M13-report.md)
- **M14** | `IN_PROGRESS` | QaDecA 普通 NPC/子页证据保留；怡美对话入口、r23 啊康商品页、r24 变卖页与绑定拒绝、r92 单件购买、r96 金币不足明确拒绝、r102 用数量框 ▲ 购买 3 个自由通行证（金币 715→565、背包 ×3）。r132 数量框直接键入 3 后回车确认，同样扣 150、得 ×3，记窄 PASS。r103/r129 出售入口仍受阻；其它城镇商店与完整交易闭环待验 | 13 | 1 | 0 | 0 | 6 | [本地 M14-report.md](reports/M14-report.md)
- **M15** | `IN_PROGRESS` | 静态审计覆盖 RefreshStats/公式路径；非 live 隔离 BaseStat 360 行（四职业 Lv1–90）与 15 参考点复核保留，Lv90/91/100/255 推算均选 Lv90。r32 新增窄 PASS：普通游玩升到 Lv2 后实机 HP `66/66`、包袱上限 `52` 与 Warrior/Lv2 BaseStat 一致（MP/命中/敏捷未取到；DC `3-6` = 基础 1-1 + 木剑 2-5）。仍不覆盖三职业、Lv11/22/44/90、套装/Buff、七元素伤害、经验组队与掉率；事件集合空按 KNOWN_LIMIT，总体验收未完成 | 1 | 0 | 1 | 0 | 5 | [本地静态审计报告](reports/M15-report.md) / [离线采样方案](reports/M15-formula-sampling-plan-2026-12-03.md) | 2026-12-10
- **M16** | `IN_PROGRESS` | 静态 JSON 基线/地图拓扑与隔离副本关系复核完成：items 371/366、skills 61（13/26/22）、monsters 191（188/43/3）、missions 24、NPC 230；非 live System.db 版本 2026.10.18.8，只读计数 ItemInfo 500、MagicInfo 61、MonsterInfo 126、MapInfo 627、MovementInfo 1757、RespawnInfo 2156、DropInfo 5617。独立关系审计：指定关键非空外键悬空 0、DropInfo 反向差异 0；61 本书 49 有 DropInfo、19 有 NPCGood、12 无任何已检查配置来源；47 项 source-confirmed 物品映射中 11 个索引缺于副本。只读复核确认当前资料站独立列表与仓库三支 audit 脚本要求的旧 `wiki_data_v2` wrapper 不兼容，三支脚本均未生成结论；本轮无新增 PASS/BUG/NEEDS_DB_DECISION。仅证明非 live 静态关系，live 等价和真实可获取仍未核实；BUG-003–BUG-007 保持 `NEEDS_DB_DECISION`，15 件实取样本、T-03/T-04 实机仍未完成 | 0 | 0 | 0 | 5 | 0 | [M16 精确对账 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-06-hx90-r01) / [离线关系](reports/M16-static-acquisition-map-2026-12-03.md) / [本地报告](reports/M16-report.md) | 2026-12-10

---

## 人工验收签核记录

| 日期 | 验收范围 | 结论 | 备注 / 后续指令 |
|---|---|---|---|
| — | — | — | 尚无记录 |

## Continuous route 2026-12-20 final handoff

The route advanced sequentially through M00–M16 in the isolated local environment. Reports were handed off in the same repository worktree with these commits: M00 `081a2f01`, M01 `19dbeb1d`, M02 `c8b85232`, M03 `18b52dda`, M04 `6fa3f864`, M05 `1c01b17e`, M06 `0e641ed4`, M07 `c6bd3512`, M08 `04659379`, M09 `87c7d53d`, M10 `9cff7708`, M11 `621e0858`, M12 `c97f74fa`, M13 `53353ce0`, M14 `ed9d8663`, M15 `2bc0d727`, M16 `8a9ade10`. M00 was closed DONE after resolving openbox and GM; M01–M16 retain their documented partial, BLOCKED, KNOWN_LIMIT, OPEN, and NEEDS_DB_DECISION items. No unresolved result was promoted to PASS.
