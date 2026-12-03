# 模块验收报告：M00 - 环境与账号基建

- **执行日期**：2026-12-03
- **执行环境**：未启动本目标测试服；未选定运行副本；无本轮 System.db MD5；无客户端构建/运行
- **参与角色**：无。未创建普通账号，也未读取或使用任何账号凭据。
- **本关结论**：`BLOCKED`
- **五态统计**：`PASS: 0` | `EXPECTED_REJECT: 0` | `KNOWN_LIMIT: 0` | `BUG: 0` | `BLOCKED: 1`

## 一、前置搭建记录

未搭建。并行 PC 经典 UI 覆盖任务仍有两个 Godot 客户端、单机 ServerCore 和 Xvfb 会话存活，工作树有未提交文档及未跟踪截图。不得操作该任务的客户端、账号、进程、端口或文件。

## 二、用例执行明细

| 用例 ID | 用例名称 | 参与方 | 状态 | 核心观测 | 证据 |
|---|---|---|---|---|---|
| `T-00-GATE` | 隔离与资源运行门 | 无 | `BLOCKED` | 最新快照 19:38 JST：load 7.68/8.90/9.73、CPU PSI some avg10 42.53%、可用内存 7.1 GiB；此前快照详见运行日志。UI 专项 ServerCore 仍监听 127.0.0.1:17000/13000，1 个 Godot 与 4 个 Xvfb 仍在；NPC/UI 工作树 HEAD `2918bc12` clean 且同步，但其目标仍“进行中，未完成”（42/49 实屏验证，全量候选未知）。CPU/load、进程/端口及终态门槛不满足，未启动本目标服务、客户端或账号操作。 | `run-log-2026-12-03.md`；19:38 快照与目标状态已记录 |

已只读核对四份 System.db：`Debug/ServerCore/Database/System.db`、`mir2ei/Data/System.db`、`mir2ei/Database/System.db`、仓库根目录 `System.db` 的 SHA-256 均为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，文件大小均为 3,404,603 bytes。只读取哈希/文件属性，没有打开数据库、复制或写入。隔离 Server.ini/Users.db/日志目录、实际工作目录/数据库句柄/loopback 监听确认、PC EI 注册三职业普通账号、同图互见与移动同步仍未执行；正式数据库与账号未被本目标写入。

## 三、发现的缺陷

无。本次运行门阻塞不构成游戏 BUG。

## 四、已知口径 / 阻塞项 / 明确未测项

- **BLOCKED**：并行 UI 专项仍运行，且 CPU PSI/load 显著超过门槛；缺少连续 10 分钟达标观察。
- **本关明确未做**：System.db 四处校验、测试服启动、端口/进程隔离证明、账号注册、三职业创建、客户端三开、同图互见与移动同步。
- 下游 M01–M16 因 M00 未通过，均不得开始实机写状态用例。

## 五、收尾检查

- [x] 本目标未启动任何客户端或 ServerCore，无需清理本目标运行进程。
- [x] 未修改数据库、未读取账号凭据、未访问 PC UI 专项账号/客户端。
- [x] 运行门状态已写入 `PROGRESS.md` 与 `reports/run-log-2026-12-03.md`。

## 六、hx90 迁移预检

`BLOCKED`。hx90 .NET 10.0.403、Godot Mono 4.6.3 和 EI 资源已确认。三个现存 System.db 源哈希相同；历史路径 `Debug/ServerCore/Database/System.db` 缺失，四路径 M00 基线仍未完整通过。该路径不是 ServerCore 固定运行时依赖：MirDB 从应用程序基目录的 `Database/System.db` 与 `Database/Users.db` 读取；开服门放行后可从已校验源创建隔离副本，不写回历史位置。21:59 JST，PC UI 工作树 clean 且与远端同步（HEAD `771d3c55`），但验收台账仍进行中；无游戏服务/客户端进程或监听。CPU PSI avg10 0.00%，load 1.37/1.70/2.62，可用内存 44,318,984 KiB，为单点样本，未形成连续十分钟证据。受保护 PlayerA/B/C、GM 测试凭据本会话不可用；未建立隔离副本、构建或注册账号。M04 计划与用例状态见 [M04 报告](M04-report.md)。
