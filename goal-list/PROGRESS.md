# 全局进度看板（PROGRESS）

> **验收入口**：每完成一个模块，执行智能体必须更新本表对应行。
> 状态流转：`TODO` → `IN_PROGRESS` → `DONE`（全过/仅含 `KNOWN_LIMIT`）或 `DONE_WITH_BUGS`（含真缺陷）或 `BLOCKED`。

## 总体汇总

- **当前阶段**：阶段 A 低资源准备已部分完成：M13 静态审计清单、M14 全量分页索引、M15 公式采样计划及 M16 地图/名称翻译键静态关联已整理；M16 物品/技能书至 Drop/商店/任务的当前库 join 尚缺当前 System.db 导出，不能算完成。所有 M00–M16 实机用例仍未开始。M00 因并行 PC UI 验收及资源门未通过而 BLOCKED。
- **测试服配置**：M00 尚未登记可验证的 loopback 服务与可丢弃数据库副本；不得把现有 `Users.db` 作为测试运行库。
- **测试角色别名**：`QaAlpha`（战男）、`QaBeta`（道女）、`QaGamma`（法男）、`TestHero`（仅 GM 搭台；登录名和凭据从受保护本机变量读取，不记录于看板）

- **hx90 迁移**：本机 M00–M16 实测计数仍为零。已核对 PC 中文专项 `8319f8fa` 的 hx90 普通玩家出售报告。专项覆盖台账仍进行中，M00 另缺第四处 `System.db` 与连续十分钟资源达标证据。见 [运行日志](reports/run-log-2026-12-03.md)。

---

## 独立经典 UI 汉文标签目标的边界

经典客户端韩文标签中文覆盖另由 `../.artifacts/npc-dialog-layout-20261202/docs/GOAL_PC_CLASSIC_CHINESE_UI_LABELS.md` 跟踪，不属于 M00–M16 模块状态。M13 可交叉引用该目标已经验证的截图/实例编号，但不能以中文覆盖进度替代 M13 的控件可用性、多分辨率、设置持久化及音画验收；两个目标的统计分别维护。

---

## 模块进度矩阵

| Wave | 模块 | 状态 | 负责人 / 会话 | PASS | EXPECTED_REJECT | KNOWN_LIMIT | BUG | BLOCKED | 报告链接 | 更新日期 |
|---|---|---|---|---:|---:|---:|---:|---:|---|---|
| 0 | [M00 环境与账号基建](modules/M00-环境与账号基建.md) | `BLOCKED` | 当前 UI 专项/资源门未释放 | 0 | 0 | 0 | 0 | 1 | [M00 阻塞报告](reports/M00-report.md) | 2026-12-03 |
| 1 | [M01 账号选角与世界移动](modules/M01-账号选角与世界移动.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞状态](reports/full-playthrough-status-2026-12-03.md) | 2026-12-03 |
| 1 | [M02 物品装备仓库与掉落](modules/M02-物品装备仓库与掉落.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-03 |
| 1 | [M03 战斗三职业技能与死亡](modules/M03-战斗三职业技能与死亡.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-03 |
| 2 | [M04 聊天好友黑名单与邮件](modules/M04-聊天好友黑名单与邮件.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-03 |
| 2 | [M05 组队LFG与协作打怪](modules/M05-组队LFG与协作打怪.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-03 |
| 2 | [M06 面对面交易与防骗机制](modules/M06-面对面交易与防骗机制.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-03 |
| 2 | [M07 野外PK攻击模式与红名](modules/M07-野外PK攻击模式与红名.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-03 |
| 3 | [M08 寄售拍卖与游戏商城](modules/M08-寄售拍卖与游戏商城.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-03 |
| 3 | [M09 行会仓库行会战与攻城](modules/M09-行会仓库行会战与攻城.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-03 |
| 3 | [M10 结婚、外观、排行与观战](modules/M10-结婚外观排行与观战.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-03 |
| 3 | [M11 任务成就与NPC进阶服务](modules/M11-任务成就与NPC进阶服务.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-03 |
| 3 | [M12 生活宠物坐骑副本与并发压测](modules/M12-生活宠物坐骑副本与并发压测.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) | 2026-12-03 |
| 4 | [M13 UI界面与交互控件全量体检](modules/M13-UI界面与交互控件全量体检.md) | `BLOCKED` | M00 未通过；UI 覆盖专项隔离中 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) / [静态清单](reports/M13-static-audit-checklist-2026-12-03.md) | 2026-12-03 |
| 4 | [M14 全图NPC对话与脚本功能全扫](modules/M14-全图NPC对话与脚本功能全扫.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) / [离线索引](reports/M14-npc-index-2026-12-03.md) | 2026-12-03 |
| 4 | [M15 角色属性战斗公式与爆率数值校验](modules/M15-角色属性战斗公式与爆率数值校验.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) / [离线方案](reports/M15-formula-sampling-plan-2026-12-03.md) | 2026-12-03 |
| 4 | [M16 资料站对账物品可获取性与地图刷怪](modules/M16-资料站对账物品可获取性与地图刷怪.md) | `BLOCKED` | M00 未通过 | 0 | 0 | 0 | 0 | 1 | [Wave 阻塞登记](reports/M01-M16-blocked-2026-12-03.md) / [离线关系](reports/M16-static-acquisition-map-2026-12-03.md) / [翻译候选](reports/M16-translation-audit-2026-12-03.json) | 2026-12-03 |

---

## 人工验收签核记录

| 日期 | 验收范围 | 结论 | 备注 / 后续指令 |
|---|---|---|---|
| — | — | — | 尚无记录 |
