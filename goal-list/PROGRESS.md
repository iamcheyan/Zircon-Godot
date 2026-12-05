# 全局进度看板（PROGRESS）

> **验收入口**：每完成一个模块，执行智能体必须更新本表对应行。
> 状态流转：`TODO` → `IN_PROGRESS` → `DONE`（全过/仅含 `KNOWN_LIMIT`）或 `DONE_WITH_BUGS`（含真缺陷）或 `BLOCKED`。

## 总体汇总

- **当前阶段**：阶段 B 实机验收进行中。M00 现有服务与三客户端运行态 PASS；M01 部分通过；M02 资源受阻；M03 T-01 普攻、击杀与经验增长本轮 PASS；M04 BUG-002 代码已构建，B 已从 QA worktree 重启并能打开现代邮件页，但收件人字段未成功录入、未发邮件，仍待可用的 UI 输入路径；M12 BUG-001；M13 设置/主 HUD 窗口/腰带/技能页签通过；M14 NPC 中文对话及商店列表通过；M16 本地 JSON 精确 join 部分完成，BUG-003–BUG-007 待数据决策，实机与 live 等价未验。
- **测试服配置**：本轮按用户指示复用 hx90 现有 loopback QA 服务与现有角色数据；未重启、未另建服务、未读取/写入数据库。此运行态不是空白一次性 Users.db。
- **测试角色别名**：本轮只操作 `QaDecA/B/C` 普通 QA 角色；没有使用 GM `TestHero`、其他账号或凭据。

- **hx90 当前状态**：ServerCore 与 A/C 保持运行；B 运行修复后的 QA worktree 客户端并连接 loopback。M04 邮件页切换路径已到 Send→Blocked→Send，但鼠标输入未填入收件人字段，没有 MailSend 请求，BUG-002 仍 `IN_FIX`；黑名单恢复、跨图用例未通过。M12 BUG-001。M16 只读副本与本地 JSON 对账得到 5 类 `NEEDS_DB_DECISION`；未读 live DB，15 件获取样本及 T-03/T-04 未做。

---

## 独立经典 UI 汉文标签目标的边界

经典客户端韩文标签中文覆盖另由 `../.artifacts/npc-dialog-layout-20261202/docs/GOAL_PC_CLASSIC_CHINESE_UI_LABELS.md` 跟踪，不属于 M00–M16 模块状态。M13 可交叉引用该目标已经验证的截图/实例编号，但不能以中文覆盖进度替代 M13 的控件可用性、多分辨率、设置持久化及音画验收；两个目标的统计分别维护。

---

## 模块进度矩阵

| Wave | 模块 | 状态 | 负责人 / 会话 | PASS | EXPECTED_REJECT | KNOWN_LIMIT | BUG | BLOCKED | 报告链接 | 更新日期 |
|---|---|---|---|---:|---:|---:|---:|---:|---|---|
| 0 | [M00 环境与账号基建](modules/M00-环境与账号基建.md) | `DONE` | 用户授权复用现有 loopback 与 QaDecA/B/C；维持运行态 | 1 | 0 | 0 | 0 | 0 | [M00 运行态续测](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-04-hx90-r01/README.md) | 2026-12-04 |
| 1 | [M01 账号选角与世界移动](modules/M01-账号选角与世界移动.md) | `IN_PROGRESS` | QaDecB；步行单步通过，跑步/地图入口未通过或未确认 | 1 | 0 | 0 | 0 | 3 | [M01 地图控件 r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m01-movement/2026-12-04-hx90-r02/README.md) | 2026-12-04 |
| 1 | [M02 物品装备仓库与掉落](modules/M02-物品装备仓库与掉落.md) | `BLOCKED` | QaDecB/C 可见物品与金币资源不足 | 0 | 0 | 0 | 0 | 3 | [M02 资源阻塞 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m02-items/2026-12-04-hx90-r01/README.md) | 2026-12-04 |
| 1 | [M03 战斗三职业技能与死亡](modules/M03-战斗三职业技能与死亡.md) | `IN_PROGRESS` | QaDecB：T-01 普攻/击杀/经验 PASS；T-02–T-06 技能、道士、AI、死亡前置未满足 | 1 | 0 | 0 | 0 | 5 | [M03 T-01 r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m03-combat/2026-12-05-hx90-r02/README.md) / [本地报告](reports/M03-report.md) | 2026-12-05 |
| 2 | [M04 聊天好友黑名单与邮件](modules/M04-聊天好友黑名单与邮件.md) | `IN_PROGRESS` | QaDecA/B/C；BUG-002 修复构建通过，B 已由 QA worktree 重启；Send→Blocked→Send 页路径可达，但收件人字段未录入、没有 MailSend；黑名单恢复/跨图仍未通过 | 6 | 1 | 0 | 1 | 2 | [B 重启与邮件页回归阻塞 r08](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-06-hx90-r01/README.md) / [修复构建状态 r07](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-05-hx90-r07/README.md) / [M04 报告](reports/M04-report.md) | 2026-12-06 |
| 2 | [M05 组队LFG与协作打怪](modules/M05-组队LFG与协作打怪.md) | `BLOCKED` | T-01 预检未辨认出可用队伍邀请控件；Alt+P 状态未确认；无邀请或成员变化 | 0 | 0 | 0 | 0 | 1 | [M05 预检 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m05-party/2026-12-05-hx90-r01/README.md) / [本地报告](reports/M05-report.md) | 2026-12-05 |
| 2 | [M06 面对面交易与防骗机制](modules/M06-面对面交易与防骗机制.md) | `TODO` | M00 当前前置已满足；尚未开始 | 0 | 0 | 0 | 0 | 0 | [历史阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-04 |
| 2 | [M07 野外PK攻击模式与红名](modules/M07-野外PK攻击模式与红名.md) | `TODO` | M00 当前前置已满足；尚未开始 | 0 | 0 | 0 | 0 | 0 | [历史阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-04 |
| 3 | [M08 寄售拍卖与游戏商城](modules/M08-寄售拍卖与游戏商城.md) | `TODO` | M00 当前前置已满足；尚未开始 | 0 | 0 | 0 | 0 | 0 | [历史阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-04 |
| 3 | [M09 行会仓库行会战与攻城](modules/M09-行会仓库行会战与攻城.md) | `TODO` | M00 当前前置已满足；尚未开始 | 0 | 0 | 0 | 0 | 0 | [历史阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-04 |
| 3 | [M10 结婚、外观、排行与观战](modules/M10-结婚外观排行与观战.md) | `BLOCKED` | R 打开观察者面板而非排行榜；M06 前置未完成 | 0 | 0 | 0 | 0 | 1 | [M10 排行入口 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m10-social/2026-12-05-hx90-r01/README.md) | 2026-12-05 |
| 3 | [M11 任务成就与NPC进阶服务](modules/M11-任务成就与NPC进阶服务.md) | `TODO` | M00 当前前置已满足；尚未开始 | 0 | 0 | 0 | 0 | 0 | [历史阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-04 |
| 3 | [M12 生活宠物坐骑副本与并发压测](modules/M12-生活宠物坐骑副本与并发压测.md) | `TODO` | M00 当前前置已满足；尚未开始 | 0 | 0 | 0 | 0 | 0 | [历史阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-04 |
| 4 | [M13 UI界面与交互控件全量体检](modules/M13-UI界面与交互控件全量体检.md) | `IN_PROGRESS` | 设置/音效 UI 与 BGM 滑块、Q/W/E/P/F/J 窗口、背包空格不穿点、Z 腰带和技能页签通过；N/S 映射与腰带固定行属 KNOWN_LIMIT；层级/滚动/分辨率/音频输出/持久化未测 | 13 | 0 | 2 | 0 | 4 | [M13 r11](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m13-ui/2026-12-05-hx90-r11/README.md) / [本地报告](reports/M13-report.md) | 2026-12-05 |
| 4 | [M14 全图NPC对话与脚本功能全扫](modules/M14-全图NPC对话与脚本功能全扫.md) | `IN_PROGRESS` | QaDecB：比奇 NPC 中文对话/商品列表、关闭不穿透通过；金币不足购买 EXPECTED_REJECT；当前出售受背包资源阻塞，全图扫描未开始 | 4 | 1 | 0 | 0 | 1 | [M14 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m14-npc/2026-12-05-hx90-r01/README.md) / [r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m14-npc/2026-12-05-hx90-r02/README.md) / [独立 PC 出售](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/npc-shops/2026-12-03-ordinary-weapon-sale/README.md) / [本地报告](reports/M14-report.md) | 2026-12-05 |
| 4 | [M15 角色属性战斗公式与爆率数值校验](modules/M15-角色属性战斗公式与爆率数值校验.md) | `TODO` | M00 当前前置已满足；尚未开始 | 0 | 0 | 0 | 0 | 0 | [历史阻塞登记](reports/M01-M16-blocked-2026-12-03.md) / [离线方案](reports/M15-formula-sampling-plan-2026-12-03.md) | 2026-12-04 |
| 4 | [M16 资料站对账物品可获取性与地图刷怪](modules/M16-资料站对账物品可获取性与地图刷怪.md) | `IN_PROGRESS` | 本地 JSON 与非 live 副本精确 join 部分完成；BUG-003–BUG-007 `NEEDS_DB_DECISION`；15 件获取样本及 T-03/T-04 实机未做，live 等价未核实 | 0 | 0 | 0 | 5 | 0 | [M16 精确对账 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-06-hx90-r01/README.md) / [离线关系](reports/M16-static-acquisition-map-2026-12-03.md) / [本地报告](reports/M16-report.md) | 2026-12-06 |

---

## 人工验收签核记录

| 日期 | 验收范围 | 结论 | 备注 / 后续指令 |
|---|---|---|---|
| — | — | — | 尚无记录 |
