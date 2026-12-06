# 模块验收报告：M00 - 环境与账号基建

- **执行日期**：2026-12-03
- **执行环境**：hx90，源码 `2a69faeb27129fc129a6c9724818c88db7227103`；.NET 10.0.403。ServerCore 和 GodotClient 隔离构建通过；未选择/启动游戏服，未启动客户端。
- **参与角色**：无。未创建普通账号，也未读取或使用任何账号凭据。
**本报告结论**：2026-12-03 隔离搭建 `BLOCKED`；2026-12-04 起既有三端连通子项 `PASS（维持）`。2026-12-06 复核未能证明活动服务的实际 DB 路径，数据库隔离门仍 `BLOCKED`；M00 整体未完成。
**历史预检五态统计（2026-12-03）**：`PASS: 0` | `EXPECTED_REJECT: 0` | `KNOWN_LIMIT: 0` | `BUG: 0` | `BLOCKED: 2`

## 一、前置搭建记录

未搭建本目标游戏服务副本。23:42 JST PC UI 专项验收台账仍进行中，工作树有一处未提交登录界面修改；当前没有该专项 ServerCore/Godot 或测试端口监听。M00 本轮只完成隔离构建子步骤，未操作对方工作树或数据。

## 二、用例执行明细

| 用例 ID | 用例名称 | 参与方 | 状态 | 核心观测 | 证据 |
|---|---|---|---|---|---|
| `T-00-GATE` | 隔离与资源运行门 | 无 | `BLOCKED` | 23:42 JST：CPU PSI some avg10 0.38%、load 3.63/2.93/2.53、可用内存 49,233,112 KiB；即时阈值符合但仅单点样本。PC UI 专项仍进行中且工作树未 clean，无可复用服务。未启动本轮游戏进程。 | 本轮只读快照；详见运行日志 |
| `T-01` | 系统库基线与隔离构建 | 无 | `BLOCKED` | 三份可读 System.db 副本哈希相同，历史 ServerCore 位置副本缺失；四路径基线无法完成。ServerCore 隔离构建 0 warnings/0 errors，GodotClient 隔离构建 6 warnings/0 errors；构建产物定向到临时目录，未启动游戏。构建子项通过不使整个 T-01 通过。 | 构建摘要；三源文件属性/哈希摘要 |

hx90 当前只读核对：`mir2ei/Data/System.db`、`mir2ei/Database/System.db` 与仓库根 `System.db` 的 SHA-256 均为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`（各 3,404,603 bytes）；`Debug/ServerCore/Database/System.db` 缺失。历史报告中曾有四处一致的旧快照，不代表 hx90 当前状态。MirDB 运行时使用应用程序目录中的 `Database/System.db`/`Users.db`，所以缺失历史位置不是固定运行时路径；隔离副本可从已校验源生成，但四路径检查仍未通过。未复制或打开任何 System.db/Users.db。

## 三、发现的缺陷

无。本次运行门阻塞不构成游戏 BUG。

## 四、已知口径 / 阻塞项 / 明确未测项

- **BLOCKED**：PC UI 专项仍进行中且工作树有未提交改动；当前无可交接服务；连续资源门未证明；受保护账号配置不可用；四路径 System.db 基线有一处历史副本缺失。
- **未做**：隔离服务启动、端口/cwd/实际数据库句柄核验、普通账号注册、三职业创建、三端同图互见与移动同步。两项独立目录构建已做。
- 下游 M01–M16 因 M00 未通过，均不得开始实机写状态用例。

## 五、收尾检查

- [x] 本目标未启动任何客户端或 ServerCore，无需清理本目标运行进程。
- [x] 未修改数据库、未读取账号凭据、未访问 PC UI 专项账号/客户端。
- [x] 运行门状态已写入 `PROGRESS.md` 与 `reports/run-log-2026-12-03.md`。

## 六、hx90 迁移预检

`BLOCKED`。hx90 .NET 10.0.403、Godot Mono 4.6.3。三个静态 System.db 副本哈希相同；历史 ServerCore 副本缺失，不是固定运行时路径但四路径基线未完成。源码 SHA `2a69faeb27129fc129a6c9724818c88db7227103` 的 ServerCore/GodotClient 隔离构建成功（0/6 warnings，均 0 errors）。23:42 JST PC UI 覆盖台账仍进行中，工作树有一个未提交登录界面修改；当前无服务/客户端可交接。资源门只有一个数值达标样本（PSI 0.38%、load 3.63/2.93/2.53、可用内存 49,233,112 KiB）。凭据不可用；未建库或注册。公开 handoff r05 见 [M04 报告](M04-report.md)。

## 当前运行态复核（2026-12-04 22:54 JST）

按用户最新授权复用 hx90 当前 loopback QA 服务与 QaDecA/B/C；未重启服务/客户端、未另建服务、未操作其他账号。只读核对监听仍为 `127.0.0.1:7000/3000`，ServerCore 工作目录与三客户端工作目录保持既有运行状态，三条客户端连接已建立。详细 PID/CWD 仅留本地运行记录。

**当前 M00 运行态：PASS（维持）**。这表示现有服务、三个 QA 角色及三端入场状态可供后续实测；不表示重做账号注册、空白 Users.db 初始化、隔离构建或 2026-12-03 历史资源门步骤。本轮未打开、读取或写入数据库，也未读取凭据。

公开续测：[M04 当前进度 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-04-hx90-r01/README.md)；实时模块状态见测试报告仓库 `website/roadmap.json`。

## 当前运行态复核（2026-12-05 05:25 JST）

沿用用户授权的 loopback ServerCore 与 QaDecA/B/C，不重启或新增服务，不读取/写入数据库。ServerCore PID `3752359`，CWD `/home/tetsuya/development/zircon/Debug/ServerCore`，仅监听 `127.0.0.1:7000/3000`；三客户端 PID `3753022/3753307/3753308`，CWD 均为 `GodotClient`，三条 7000 连接已建立。`lsof` 此次未列出 `System.db`/`Users.db` 文件句柄，因此本快照不能确认实际打开的数据路径；未读取数据库内容。

资源门未通过：load `16.75/16.59/16.23`，CPU PSI some avg10 `14.54%`。PC 中文专项工作树 `fix/npc-dialog-layout-20261202` clean 且与 origin 同步，出售报告已核对；相关端口 `17000/13000/17262/13262` 均未监听。未启动第二套服务。现有三端运行态保持可用，但本快照的数据文件路径仍未核实。

## 当前运行态复核（2026-12-05 06:18 JST）

ServerCore PID `3752359`，CWD `/home/tetsuya/development/zircon/Debug/ServerCore`，只监听 `127.0.0.1:7000/3000`；相关 PC UI 端口 `17000/13000/17262/13262` 未监听。客户端 PID `3753022/3753307/3753308`，CWD 均为 `GodotClient`，三条 7000 TCP 连接仍建立。没有重启或新增进程。

在 ServerCore `/proc/3752359/fd` 中未发现 `.db` 文件句柄，故本快照仍不能证明实际打开的数据路径；没有读取数据库内容。load `14.46/14.30/15.37`，CPU PSI some avg10 `11.07%`；不启动第二套服务。

## 当前运行态复核（2026-12-06 03:39 JST）

三端连接 `127.0.0.1:7000`。B 从 QA worktree 运行修复版，ServerCore 与 A/C 维持原进程。进程文件句柄未显示 `System.db` 或 `Users.db`。三端连通结果维持通过；数据库隔离及任何写状态验收为 `BLOCKED`。后续需用可验证的独立临时目录和可丢弃数据库重新满足运行门。
## 当前运行态复核（2026-12-06 04:04 JST）

PC 中文专项工作树 `fix/npc-dialog-layout-20261202` clean 且与 origin 同步，专项端口 `17000/13000/17262/13262` 空闲。资源门仍失败：CPU PSI some avg10 `3.24%`，load `6.85/8.18/10.14`，可用内存约 `38 GiB`；门槛要求连续至少 10 分钟、PSI `<20%`、load `≤4`、无其它 QA Godot/ServerCore。当前活动进程为既有 ServerCore 与 A/C，B 已退出；未启动隔离 M00 服务、未读写数据库。
## 当前运行态复核（2026-12-06 04:18 JST）

只读复核：既有 ServerCore 及 A/C 仍在运行并使用 loopback 7000/3000；B 已退出。CPU PSI some avg10 `3.28%`，load `6.58/7.32/8.41`，可用内存约 `38 GiB`。CPU/内存符合，load 高于 `≤4`；隔离数据库路径仍无法由既有进程句柄证明。没有启动隔离服、没有读取/复制/修改数据库。M00 启动门仍 `BLOCKED`。
## 当前运行态复核（2026-12-06 04:23 JST）

只读采样：CPU PSI some avg10 `3.11%`、load `6.77/7.02/7.97`、MemAvailable 约 `38 GiB`。当前既有 QA ServerCore 与 A/C 进程各自仍活跃；两个 Godot 客户端约占 198.6% 与 193.9% CPU，ServerCore 约 99%。load 高于 `≤4`，且存在其它 QA ServerCore/Godot，不满足隔离启动门。未启动或停止任何游戏进程，未读取/复制/写入数据库；M00–M16 实机剩余项继续阻塞。
## 当前运行态复核（2026-12-06 09:12 JST）

所有者控制的既有 ServerCore 与 A/C 仍在运行，7000/3000 继续监听；load `11.68/11.91/11.20`，不满足 `≤4` 资源门。没有停止既有进程、启动隔离服或访问数据库。剩余 M00–M16 实机验收继续等待停机窗口。
## 隔离 QA 复核（2026-12-06 13:20 JST）

用户授权后正常退出 QaDecC、QaDecA，并停止专用 QA ServerCore；7000/3000 释放。连续 10 分钟资源门通过：10 次采样均为 CPU PSI some avg10 `0.00%`、load `1.27–1.68`、可用内存约 `40 GiB`、QA 进程/专属端口为 0。

随后只启动同一套 QA ServerCore（CWD `Debug/ServerCore`，loopback 7000/3000）和普通 QaDecB，再启动 QaDecA/C；三条客户端 TCP 连接均建立。B 端截图确认进入游戏世界。A/C 窗口为黑/空白表面，不能确认同图画面或角色可见；三端日志只有网络包和音频 dummy-driver 警告，没有异常或崩溃。M00 隔离服务启动与 B 入场子项通过；T-05 三端同屏/移动同步 `BLOCKED`，不将历史三端证据计入本轮。

本轮未写入数据库、未执行 GM 命令；继续使用同一套 QA 数据和单一 ServerCore。
