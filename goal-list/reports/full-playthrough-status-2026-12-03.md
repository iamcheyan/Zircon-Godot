# M00–M16 总体状态报告（迁移续跑，2026-12-14）

## 当前结论

目标仍未完成。当前唯一允许推进的入口是 M00 未闭环项；M00 的 T-04 仍因受保护 PlayerA/B/C 注册身份未配置而 BLOCKED，T-05 GM 通道未执行。M00 未通过前，不得启动新的 M01–M16 运行批次。

与 2026-12-03 初始阻塞摘要不同，HX90 后续运行日志已包含截至 2026-12-12 的多个 M01–M16 增量实测。不得把下表早期的依赖阻塞描述解释为这些模块从未有运行证据。权威当前断点分别见 `PROGRESS.md`、各 `Mxx-report.md`、`BUGS.md` 和 `run-log-2026-12-03.md` 后续条目；旧记录保留为历史，不因迁移覆盖。

## Wave 与模块状态

| Wave | 模块 | 状态 | 五态计数 | 原因/证据 |
|---|---|---|---|---|
| 0 | M00 环境与账号基建 | `IN_PROGRESS` | 历史计数 PASS 6 / EXPECTED_REJECT 1 / KNOWN_LIMIT 0 / BUG 0 / BLOCKED 2；当前注册/GM 阻塞 | 2026-12-14 Debian 11 样本门失败（CPU PSI avg10 两次 >20%）；PlayerA/B/C 与 GM 目标变量缺失。现有隔离 T-05 窄 PASS 与其他 M00 子项见 [M00-report.md](M00-report.md)；T-04、GM 通道未闭环 |
| 1 | M01–M03 基础玩法 | `IN_PROGRESS` | 按各模块报告当前计数；并非全未执行 | 既有窄用例已测，仍有未覆盖项；新批次须待 M00 闭环后按 Wave 规则执行 |
| 2 | M04–M07 多人交互 | `IN_PROGRESS` | 按各模块报告当前计数 | 已有隔离实测与 OPEN/INVALID/FIXED_VERIFIED 记录；保留 BUGS.md 中未闭环项，新批次须遵守依赖顺序 |
| 3 | M08–M12 社会、经济与生活玩法 | `IN_PROGRESS/BLOCKED` | 按各模块报告当前计数 | M08–M11 部分模块有历史实测或 KNOWN_LIMIT，M12 有窄实测；其余依赖/用例见各报告 |
| 4 | M13–M16 专项验收 | `IN_PROGRESS` | 按各模块报告当前计数 | 静态与部分实机证据均有记录；未覆盖项和数据决策见对应模块报告，M16 live 获取性仍未闭环 |

下游模块并非全都未运行：既有每模块计数和具体阻塞项以 `PROGRESS.md` 与 `reports/M01-report.md` 至 `M16-report.md` 为准。M00 当前仍是继续新批次的门控，不能据此把已有运行证据撤销或整体重标为依赖阻塞。

## 阶段 A 低资源准备（部分完成）

- [并行准备与资源快照](parallel-prep-2026-12-03.md)
- [M13 静态 UI 审计清单](M13-static-audit-checklist-2026-12-03.md)：只由模块卡拆分，未触碰独立 UI 覆盖任务源码/截图。
- [M14 NPC 分类分页索引](M14-npc-index-2026-12-03.md)：230 条、16 类；115 条空 `entry_page` 明确留待实机点击验证。
- [M15 源码公式和抽样方案](M15-formula-sampling-plan-2026-12-03.md)：基于 combat 与 drops 权威文档整理；未进行数值实测。
- [M16 获取关系及地图候选分类](M16-static-acquisition-map-2026-12-03.md)：完成资料站 97 张未达地图与 MovementInfo 快照关联，并记录客户端名称翻译键候选（[逐项清单](M16-translation-audit-2026-12-03.json)）；SystemDbProbe 的私有副本 JSON 导出路径已做源码准备，当前物品/技能书至 Drop/NPC/任务 join 仍待运行门通过后导出；未证明任何物品可获取。
- [97 个地图拓扑候选](map-reachability-candidates-2026-12-03.json)：74 个有入/出边未达、12 个无入边、11 个无出边；仅作为待核验候选，不是 BUG 清单。

## 隔离与数据安全状态

本次 Debian 续跑未启动 Godot、未注册/登录账号；已在 11 个样本门控通过后，从精确提交 `d19f5914` 私有构建并启动唯一隔离 ServerCore。strace 证明它只打开本轮 `/tmp/zircon-debian-m00.IuwkIP/server/Database/System.db` 与 `Users.db`，服务随后正常停止；未读取凭据内容、未操作其他项目会话，canonical 数据库未写入。历史 M00/M01–M16 游戏功能证据仍由各模块报告和运行日志保留。

## Debian 迁移复核（2026-12-14）

- HX90 handoff 确认主 QA OMP 已停止；当前 `zircon-debian-qa` OMP 会话属于本目标，Hoshi/main 是其他项目，无 QA/build 活动。
- 报告工作树 clean 且与 origin 一致；首次 11 样本门控在第 5、6 个 PSI 超限而失败，随后第二次 11 个样本于 08:04–08:14 连续达标。其后已完成 T-02 私有 ServerCore 构建/启动/路径核验并清理；未启动 Godot。
- T-04 受保护 PlayerA/B/C 与 GM 变量缺失；只检查变量是否存在，未读配置内容。不可用普通 QaDecA/B/C 身份替代目标卡新注册身份。
- T-02 已取得窄 PASS；下一步仍受 T-04 目标身份和 T-05 GM 通道阻塞。用户本轮最多一个 Godot，不能把单客户端操作冒充三端同步；模块既有状态和五态计数以 `PROGRESS.md` 与各模块报告为准，避免重跑已通过的窄用例。

## 恢复条件

1. 获得受保护的 PlayerA/B/C 注册身份与 GM 身份配置（不写入仓库/日志）。
2. 重新通过连续 11 个每分钟运行门样本：无其他 QA Godot/ServerCore、CPU PSI some avg10 <20%、load ≤4、available 内存 ≥4 GiB、目标端口空闲。
3. 在一次性隔离副本继续闭环 M00；M00 整体通过后，才按 Wave 顺序续测 M01–M16。

## 待用户决策

当前没有由本目标发现的数据差异，因此没有数据库变更决策项。之后 M16 若发现白名单数据层疑点，只记录 `NEEDS_DB_DECISION`，不写库。
