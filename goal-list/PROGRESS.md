# 全局进度看板（PROGRESS）

> **验收入口**：每完成一个模块，执行智能体必须更新本表对应行。
> 状态流转：`TODO` → `IN_PROGRESS` → `DONE`（全过/仅含 `KNOWN_LIMIT`）或 `DONE_WITH_BUGS`（含真缺陷）或 `BLOCKED`。

## 总体汇总

- **当前阶段**：阶段 B 实机验收进行中。M00 既有三端 loopback 连通历史记录保留，但当前仅 A/C 在线；实际数据库路径/可丢弃副本未证实，隔离门 BLOCKED。M01 部分通过；M02 资源受阻；M03 T-01 普攻/击杀/经验 PASS；M04 BUG-002 已修复并构建，但 UI 输入和邮件发送未验证；M12 BUG-001；M13、M14 保留各自部分实测结果；M16 使用非 live 副本完成部分精确对账，BUG-003–BUG-007 待数据决策。
- **测试服配置**：本轮按用户指示复用 hx90 现有 loopback QA 服务与现有角色数据；未重启、未另建服务、未读取/写入数据库。此运行态不是空白一次性 Users.db。
- **测试角色别名**：本轮只操作 `QaDecA/B/C` 普通 QA 角色；没有使用 GM `TestHero`、其他账号或凭据。

- **hx90 当前状态**：既有 ServerCore 与 A/C 仍运行，B 已退出；04:18 JST 资源复核 load `6.58/7.32/8.41` 高于上限 `4`，隔离数据库路径也未证实，故 M00 隔离门继续 BLOCKED。M04 邮件未完成发送，BUG-002 仍 `IN_FIX`；M16 离线精确 join 已完成部分，5 类 `NEEDS_DB_DECISION`；其它待验收项未将历史结果计作本轮通过。

---

## 独立经典 UI 汉文标签目标的边界

经典客户端韩文标签中文覆盖另由 `../.artifacts/npc-dialog-layout-20261202/docs/GOAL_PC_CLASSIC_CHINESE_UI_LABELS.md` 跟踪，不属于 M00–M16 模块状态。M13 可交叉引用该目标已经验证的截图/实例编号，但不能以中文覆盖进度替代 M13 的控件可用性、多分辨率、设置持久化及音画验收；两个目标的统计分别维护。

---

## 模块进度矩阵

| Wave | 模块 | 状态 | 负责人 / 会话 | PASS | EXPECTED_REJECT | KNOWN_LIMIT | BUG | BLOCKED | 报告链接 | 更新日期 |
|---|---|---|---|---:|---:|---:|---:|---:|---|---|
| 0 | [M00 环境与账号基建](modules/M00-环境与账号基建.md) | `IN_PROGRESS` | 保留此前三端连通证据；当前 A/C 在线、B 退出；资源门与 DB 隔离门 BLOCKED | 1 | 0 | 0 | 0 | 1 | [M00 启动门复核 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m00-environment/2026-12-06-hx90-r01/README.md) / [本地 M00 报告](reports/M00-report.md) | 2026-12-06 |
| 1 | [M01 账号选角与世界移动](modules/M01-账号选角与世界移动.md) | `IN_PROGRESS` | 保留 QaDecB 历史步行证据；当前 B 已退出，跑步/地图入口未验收 | 1 | 0 | 0 | 0 | 3 | [M01 地图控件 r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m01-movement/2026-12-04-hx90-r02/README.md) | 2026-12-06 |
| 1 | [M02 物品装备仓库与掉落](modules/M02-物品装备仓库与掉落.md) | `BLOCKED` | QaDecB/C 可见物品与金币资源不足 | 0 | 0 | 0 | 0 | 3 | [M02 资源阻塞 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m02-items/2026-12-04-hx90-r01/README.md) | 2026-12-04 |
| 1 | [M03 战斗三职业技能与死亡](modules/M03-战斗三职业技能与死亡.md) | `IN_PROGRESS` | 保留 QaDecB T-01 普攻/击杀/经验历史 PASS；当前 B 已退出，T-02–T-06 未验收 | 1 | 0 | 0 | 0 | 5 | [M03 T-01 r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m03-combat/2026-12-05-hx90-r02/README.md) / [本地报告](reports/M03-report.md) | 2026-12-06 |
| 2 | [M04 聊天好友黑名单与邮件](modules/M04-聊天好友黑名单与邮件.md) | `IN_PROGRESS` | 保留 QaDecA/B/C 历史结果；当前仅 A/C 在线，B 已退出；BUG-002 修复构建通过，但发送/投递未验证，数据库隔离门 BLOCKED | 6 | 1 | 0 | 1 | 3 | [M04 回归阻塞 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-06-hx90-r01/README.md) / [本地报告](reports/M04-report.md) | 2026-12-06 |
| 2 | [M05 组队LFG与协作打怪](modules/M05-组队LFG与协作打怪.md) | `BLOCKED` | T-01 预检未辨认出可用队伍邀请控件；Alt+P 状态未确认；无邀请或成员变化 | 0 | 0 | 0 | 0 | 1 | [M05 预检 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m05-party/2026-12-05-hx90-r01/README.md) / [本地报告](reports/M05-report.md) | 2026-12-05 |
| 2 | [M06 面对面交易与防骗机制](modules/M06-面对面交易与防骗机制.md) | `TODO` | 尚未开始；交易写状态受 M00 隔离门阻塞 | 0 | 0 | 0 | 0 | 0 | [历史阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-06 |
| 2 | [M07 野外PK攻击模式与红名](modules/M07-野外PK攻击模式与红名.md) | `TODO` | 尚未开始；M00 数据库隔离门未通过，PK/角色状态写入用例暂停 | 0 | 0 | 0 | 0 | 0 | [历史阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-06 |
| 3 | [M08 寄售拍卖与游戏商城](modules/M08-寄售拍卖与游戏商城.md) | `TODO` | 尚未开始；寄售和购买受 M00 隔离门阻塞 | 0 | 0 | 0 | 0 | 0 | [历史阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-06 |
| 3 | [M09 行会仓库行会战与攻城](modules/M09-行会仓库行会战与攻城.md) | `TODO` | 尚未开始；行会写状态受 M00 隔离门阻塞 | 0 | 0 | 0 | 0 | 0 | [历史阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-06 |
| 3 | [M10 结婚、外观、排行与观战](modules/M10-结婚外观排行与观战.md) | `BLOCKED` | R 打开观察者面板而非排行榜；M06 前置未完成，写状态受 M00 隔离门阻塞 | 0 | 0 | 0 | 0 | 1 | [M10 排行入口 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m10-social/2026-12-05-hx90-r01/README.md) | 2026-12-06 |
| 3 | [M11 任务成就与NPC进阶服务](modules/M11-任务成就与NPC进阶服务.md) | `TODO` | 尚未开始；任务状态变更受 M00 隔离门阻塞 | 0 | 0 | 0 | 0 | 0 | [历史阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-06 |
| 3 | [M12 生活宠物坐骑副本与并发压测](modules/M12-生活宠物坐骑副本与并发压测.md) | `IN_PROGRESS` | BUG-001 已记录；其余持久化/并发实机验收受 M00 隔离门阻塞 | 0 | 0 | 0 | 1 | 1 | [BUG-001](BUGS.md) | 2026-12-06 |
| 4 | [M13 UI界面与交互控件全量体检](modules/M13-UI界面与交互控件全量体检.md) | `IN_PROGRESS` | 设置/音效 UI 与 BGM 滑块、Q/W/E/P/F/J 窗口、背包空格不穿点、Z 腰带和技能页签通过；N/S 映射与腰带固定行属 KNOWN_LIMIT；层级/滚动/分辨率/音频输出/持久化未测 | 13 | 0 | 2 | 0 | 4 | [M13 r11](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m13-ui/2026-12-05-hx90-r11/README.md) / [本地报告](reports/M13-report.md) | 2026-12-05 |
| 4 | [M14 全图NPC对话与脚本功能全扫](modules/M14-全图NPC对话与脚本功能全扫.md) | `IN_PROGRESS` | 保留 QaDecB 比奇 NPC/商店历史实测；当前 B 已退出，全图扫描未开始且 DB 隔离门 BLOCKED | 4 | 1 | 0 | 0 | 1 | [M14 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m14-npc/2026-12-05-hx90-r01/README.md) / [r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m14-npc/2026-12-05-hx90-r02/README.md) / [独立 PC 出售](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/npc-shops/2026-12-03-ordinary-weapon-sale/README.md) / [本地报告](reports/M14-report.md) | 2026-12-06 |
| 4 | [M15 角色属性战斗公式与爆率数值校验](modules/M15-角色属性战斗公式与爆率数值校验.md) | `TODO` | 离线采样方案已记录；M00 数据库隔离门未通过，实机战斗采样暂停 | 0 | 0 | 0 | 0 | 0 | [离线方案](reports/M15-formula-sampling-plan-2026-12-03.md) | 2026-12-06 |
| 4 | [M16 资料站对账物品可获取性与地图刷怪](modules/M16-资料站对账物品可获取性与地图刷怪.md) | `IN_PROGRESS` | 本地 JSON 与非 live 副本精确 join 部分完成；BUG-003–BUG-007 `NEEDS_DB_DECISION`；15 件获取样本及 T-03/T-04 实机未做，live 等价未核实 | 0 | 0 | 0 | 5 | 0 | [M16 精确对账 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-06-hx90-r01/README.md) / [离线关系](reports/M16-static-acquisition-map-2026-12-03.md) / [本地报告](reports/M16-report.md) | 2026-12-06 |

---

## 人工验收签核记录

| 日期 | 验收范围 | 结论 | 备注 / 后续指令 |
|---|---|---|---|
| — | — | — | 尚无记录 |
