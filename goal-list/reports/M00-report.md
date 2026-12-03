# 模块验收报告：M00 - 环境与账号基建

- **执行日期**：2026-12-03
- **执行环境**：hx90，源码 `2a69faeb27129fc129a6c9724818c88db7227103`；.NET 10.0.403。ServerCore 和 GodotClient 隔离构建通过；未选择/启动游戏服，未启动客户端。
- **参与角色**：无。未创建普通账号，也未读取或使用任何账号凭据。
- **本关结论**：`BLOCKED`
- **五态统计**：`PASS: 0` | `EXPECTED_REJECT: 0` | `KNOWN_LIMIT: 0` | `BUG: 0` | `BLOCKED: 2`

## 一、前置搭建记录

未搭建本目标游戏服务副本。23:24 JST PC UI 专项工作树 clean 且同步（HEAD `c4f0c0bf`），但验收台账仍进行中；没有 UI ServerCore/Godot 或测试端口监听。相关 UI 会话为 interrupted，未有运行权或空白库交接。M00 本轮只做了隔离编译子步骤，没有操作对方数据。

## 二、用例执行明细

| 用例 ID | 用例名称 | 参与方 | 状态 | 核心观测 | 证据 |
|---|---|---|---|---|---|
| `T-00-GATE` | 隔离与资源运行门 | 无 | `BLOCKED` | 23:24 JST：CPU PSI some avg10 0.00%、load 1.94/2.83/2.80、可用内存 44,364,056 KiB；仅单次样本。PC UI 工作树 clean，但专项台账仍进行中；当前无可复用服务，没有运行权/空白库交接。未启动本轮游戏进程。 | 本轮只读快照；详见运行日志 |
| `T-01` | 系统库基线与隔离构建 | 无 | `BLOCKED` | 三份可读 System.db 副本哈希相同，历史 ServerCore 位置副本缺失；四路径基线无法完成。ServerCore 隔离构建 0 warnings/0 errors，GodotClient 隔离构建 6 warnings/0 errors；构建产物定向到临时目录，未启动游戏。构建子项通过不使整个 T-01 通过。 | 构建摘要；三源文件属性/哈希摘要 |

hx90 当前只读核对：`mir2ei/Data/System.db`、`mir2ei/Database/System.db` 与仓库根 `System.db` 的 SHA-256 均为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`（各 3,404,603 bytes）；`Debug/ServerCore/Database/System.db` 缺失。历史报告中曾有四处一致的旧快照，不代表 hx90 当前状态。MirDB 运行时使用应用程序目录中的 `Database/System.db`/`Users.db`，所以缺失历史位置不是固定运行时路径；隔离副本可从已校验源生成，但四路径检查仍未通过。未复制或打开任何 System.db/Users.db。

## 三、发现的缺陷

无。本次运行门阻塞不构成游戏 BUG。

## 四、已知口径 / 阻塞项 / 明确未测项

- **BLOCKED**：PC UI 专项台账仍进行中；虽工作树 clean、进程已退出，但无负责人交接或可复用空白用户库；连续资源门未证；测试账号受保护配置不可用；四路径 System.db 基线缺一历史副本。
- **未做**：隔离服务启动、端口/cwd/实际数据库句柄核验、普通账号注册、三职业创建、三端同图互见与移动同步。两项独立目录构建已做。
- 下游 M01–M16 因 M00 未通过，均不得开始实机写状态用例。

## 五、收尾检查

- [x] 本目标未启动任何客户端或 ServerCore，无需清理本目标运行进程。
- [x] 未修改数据库、未读取账号凭据、未访问 PC UI 专项账号/客户端。
- [x] 运行门状态已写入 `PROGRESS.md` 与 `reports/run-log-2026-12-03.md`。

## 六、hx90 迁移预检

`BLOCKED`。hx90 .NET 10.0.403、Godot Mono 4.6.3。三个静态 System.db 副本哈希相同；历史 `Debug/ServerCore/Database/System.db` 路径缺失，该路径不是固定运行时依赖，但四路径基线未完成。源码基线 `2a69faeb27129fc129a6c9724818c88db7227103` 的 ServerCore/GodotClient 隔离构建成功（0/6 warnings，均 0 errors）。23:24 JST UI 专项工作树 clean 且同步（HEAD `c4f0c0bf`），但其台账仍进行中，关联会话 interrupted；无 ServerCore/Godot 或测试端口监听、无负责人交接。资源样本 PSI avg10 0.00%、load 1.94/2.83/2.80、可用内存 44,364,056 KiB；未形成连续观察。受保护凭据不可用；未建库或注册。M04 计划与状态见 [M04 报告](M04-report.md)。
