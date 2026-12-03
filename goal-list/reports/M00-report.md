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
| `T-00-GATE` | 隔离与资源运行门 | 无 | `BLOCKED` | 09:21 JST 快照 load 10.86/9.50/8.82、CPU PSI some avg10 65.71%；09:26 JST 复查 load 9.48/9.24/8.92、CPU PSI 56.98%；09:35 JST 复查 load 9.75/9.12/9.04、CPU PSI 56.74%、available 内存 8.3 GiB；09:43 JST 复查 load 10.88/10.71/9.84、CPU PSI 50.53%、available 内存 8.7 GiB；10:45 JST 复查 load 5.92/7.76/9.06、CPU PSI 37.70%、available 内存 8.3 GiB；11:21 JST 复查 load 5.74/5.28/6.27、CPU PSI 29.84%、available 内存 9.5 GiB；13:38 JST 复查 load 15.66/15.98/14.59、CPU PSI 69.69%、available 内存 8.2 GiB；13:44 JST 复查 load 10.72/13.61/14.10、CPU PSI 53.27%、available 内存 8.8 GiB。UI 专项 ServerCore 仍监听 127.0.0.1:17000/13000，主机可见 2 个 Godot 和 4 个 Xvfb；NPC 工作树仍有未提交文件。要求连续至少 10 分钟无其他 QA Godot/ServerCore、CPU PSI <20%、load ≤4、available ≥4 GiB、测试端口空闲、UI 专项已终态且工作树 clean。当前条件不满足，未启动本目标服务或登录账号。 | `run-log-2026-12-03.md`；最新快照详见 13:44 条目 |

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
