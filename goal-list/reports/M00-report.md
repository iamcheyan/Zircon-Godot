# 模块验收报告：M00 - 环境与账号基建

- **执行日期**：2026-12-03
- **执行环境**：hx90，源码 `2a69faeb27129fc129a6c9724818c88db7227103`；.NET 10.0.403。ServerCore 和 GodotClient 隔离构建通过；未选择/启动游戏服，未启动客户端。
- **参与角色**：无。未创建普通账号，也未读取或使用任何账号凭据。
- **本报告结论**：2026-12-10 r7 在专用临时副本上取得 M00 T-05 互见角色名与指定角色三步位移的直接证据（六个有序对姓名牌 + A 三步移动在 B/C 新格位重新读出姓名、旧格位无标签），记窄范围 `PASS`；服务端无逐次坐标日志、T-05 GM 通道子步骤未执行、T-04 PlayerA/B/C 注册凭据仍缺，M00 整体 `IN_PROGRESS`。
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

- **BLOCKED**：HX90 handoff 已停止主 QA OMP；本机当前无 QA ServerCore/Godot/目标端口，但 2026-12-14 07:28–07:38 的 11 个每分钟样本中 CPU PSI some avg10 第 5、6 样本为 59.47%/38.79%，连续资源门失败；受保护 PlayerA/B/C 与 GM 环境变量均缺失。T-04 注册身份和 T-05 GM 通道仍未执行。
- **未做**：隔离服务启动、端口/cwd/实际数据库句柄核验、普通账号注册、三职业创建、三端同图互见与移动同步。两项独立目录构建已做。
- 下游 M01–M16 因 M00 未通过，均不得开始实机写状态用例。

## 五、收尾检查

- [x] 本目标未启动任何客户端或 ServerCore，无需清理本目标运行进程。
- [x] 未修改数据库、未读取账号凭据、未访问 PC UI 专项账号/客户端。
- [x] 运行门状态已写入 `PROGRESS.md` 与 `reports/run-log-2026-12-03.md`。

## 2026-12-14 Debian 续跑：M00 T-02 私有 ServerCore 启动

- 资源门在 08:02–08:14 的 11 个每分钟样本连续达标（PSI ≤0.39%、load ≤1.18、MemAvailable ≥9.3 GiB）；启动前复核也达标。
- 以本地已有的确切源码提交 `d19f5914` 在 `/tmp/zircon-debian-m00.IuwkIP/source` detached worktree 顺序构建 ServerCore，3 个项目 0 warning/0 error；canonical 源工作区未改动。构建输出与运行目录都在专属临时目录。
- 服务端以真实网游模式启动于私有 `/tmp/.../server`，PID 4051118，CWD 为该目录，仅监听 `127.0.0.1:17000`。strace 直接记录其打开本轮私有 `Database/System.db` 和有效 `Database/Users.db`；System.db SHA `511595c3…dda865` 与源副本一致，启动后仍一致；服务日志确认地图加载。
- Users.db 从既有空库模板复制，随后为 9634 字节有效 MirDB 容器；没有注册用户或客户端连接。服务以监督器正常停止，相关端口与进程已清理。
- 结论：M00 T-02 隔离运行、loopback 与数据库路径核验取得窄 PASS；不代表 T-04 注册、三职业建角或 T-05 完成。M00 整体仍 `IN_PROGRESS/BLOCKED`：受保护 PlayerA/B/C 和 Admin GM 身份变量缺失；用户本轮限制最多一个 Godot，无法做三端互见/同步实测。生成的临时随机凭据仅存于 mode 0600 的私有 `credentials.env`，本轮未用，不能代替目标卡的 GM Admin 身份。
- 本轮未启动 Godot，未注册/登录，未执行资产写操作。首轮无效 0 字节 Users.db 启动失败为测试夹具错误（`EndOfStreamException`），不判产品 BUG；换有效空库模板后成功。

## 2026-12-14 Debian 迁移后复核

- HX90 handoff 已确认主 QA OMP 停止，恢复于 `zircon-debian-qa` 会话；该 OMP PID 为本目标，不是待避让的其他任务。Hoshi 与 main tmux 是独立项目，会话中无 ServerCore/Godot build。
- 当前报告 worktree `qa/full-playthrough-prep-20261203` clean 且与远端同步；QA 端口 17000/17001/13000 空闲；无 ServerCore/Godot 进程。
- 11 个每分钟门控样本有两个 CPU PSI avg10 超过 20%（59.47%、38.79%），故门失败；虽 load、available memory、进程/端口条件符合，也不启动任何游戏或 build。
- T-04 受保护 PlayerA/B/C、GM 相关环境变量均不存在。只检查变量存在性和候选文件名，未读取配置值。按目标卡不能复用 QaDecA/B/C 凭据代替新账号注册，也不能擅自生成身份配置；故新身份与 GM 步骤继续 BLOCKED。
- 本轮没有新增游戏用例证据或计数；2026-12-12 以后的各模块运行记录仍有效，参见对应模块报告及 run-log。本次不把旧版“所有下游未执行”表述套用到后续执行记录。

## 六、hx90 迁移预检
> **当前结论优先**：hx90 增量证据更新至 r7。隔离副本、普通三端登录、资源加载与 DB 路径均已直接核验；r7 通过 `MapView` 常量推导的悬停点逐对读取六个有序对的姓名牌，并仅让 QaDecA 普通 Down 三步 `(402,341)→(402,344)`，B/C 在 A 新格位重新读出 `QaDecA`、旧格位不再出现标签，因此 T-05 的“互见角色名 + 三步位移”记窄范围 `PASS`。未覆盖：服务端不输出逐次坐标（坐标一致仅有间接证据）、GM 通道子步骤按约束未执行、T-04 注册凭据仍缺，M00 整体 `IN_PROGRESS`。

**2026-12-03 23:42 JST 迁移预检历史状态**：hx90 .NET 10.0.403、Godot Mono 4.6.3。三个静态 System.db 副本哈希相同；历史 ServerCore 副本缺失，不是固定运行时路径但四路径基线未完成。源码 SHA `2a69faeb27129fc129a6c9724818c88db7227103` 的 ServerCore/GodotClient 隔离构建成功（0/6 warnings，均 0 errors）。当时 PC UI 覆盖台账仍进行中，工作树有一个未提交登录界面修改；没有服务/客户端可交接。资源门只有一个数值达标样本（PSI 0.38%、load 3.63/2.93/2.53、可用内存 49,233,112 KiB）。凭据不可用；未建库或注册。公开 handoff r05 见 [M04 报告](M04-report.md)。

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

授权停机后确认旧 A/C 与 ServerCore 退出，B 原已退出，7000/3000 释放。13:10 首样本超限；13:11–13:29 约每分钟采样均达标，load `1.27–2.67`、CPU PSI some avg10 `0.00%`、可用内存约 `39 GiB`，未观察到 QA 进程或 7000/3000 监听。

随后只启动同一套 QA ServerCore（CWD `Debug/ServerCore`，loopback 7000/3000）和普通 QaDecB，再启动 QaDecA/C；三条客户端 TCP 连接均建立。首次抓取时 A/C 窗口未成为前台而显示黑/空白；逐一 raise/focus 后 A/C 均显示游戏世界且可见另一角色，B 也显示游戏世界。此前黑/空白是窗口呈现状态，不是客户端崩溃。当前已确认三端可见性子项恢复；移动同步尚未执行，不能把 T-05 全部标为通过。

M00 当前结论：同一套 QA 服务恢复，三端连通且各自显示游戏世界。复核 ServerCore PID `3099043` 的 CWD 为 `Debug/ServerCore`，7000/3000 均绑定 `127.0.0.1`，未发现数据库文件句柄。普通点击移动尝试只有三端累计 ObjectMove 计数，未能归因到本次操作或指定角色，不计同步 PASS。后续写状态验收暂停；未人工替换任何数据库。
## 同一实例复用复核（2026-12-06 15:11–15:20 JST）

按用户授权正常停止同一套 QA 客户端 A/B/C 与 ServerCore；A/B/C 均通过游戏内退出确认退出，ServerCore PID `3099043` 退出，7000/3000 随后释放。连续 10 个每分钟样本均无 QA 进程或目标端口监听：CPU PSI some avg10 `0.00%`，load `1.29–3.50`，可用内存 `40293–40398 MiB`。

随后恢复同一目录、同一现有 QA 数据和单一 loopback ServerCore，未复制或覆盖数据库。ServerCore PID `3225463`，CWD `Debug/ServerCore`，仅监听 `127.0.0.1:7000/3000`；现有 `System.db`/`Users.db` 元数据分别为 `3404603/600` 与 `413518/644`。QaDecA/B/C PID `3226834/3226836/3226838` 均建立到 7000 的 TCP 连接，并完成普通账号登录与 `StartGame`。

恢复后的三个窗口均进入世界，但窗口分离、置前和等待渲染后，截图仍显示大面积黑色场景，不能确认完整地图渲染或互见角色。服务端日志确认地图加载和三角色 `StartGame` 完成；该日志不能替代客户端视觉证据。因此 M00 T-05 同屏互见/移动仍未通过，M01–M16 写状态用例继续未验收。

本轮未使用 GM 命令，未人工替换、复制、删除或覆盖数据库；当前 QA 数据为既有数据。
## 客户端资源路径修复与移动复测（2026-12-06 15:47–16:05 JST）

恢复后黑场根因由客户端日志确认：QA worktree 的 `Debug/Client` 目录不存在，导致 `MapView` 无法打开 `Map/0.map`。canonical `Debug/Client` 是 `/home/tetsuya/mir2ei` 的符号链接；补齐 QA worktree 的同目标资源链接后，未改源码、数据库或服务端数据，三端均出现完整地图场景。日志确认地图加载 `800x800`、首帧绘制 `480` 格，`missingLibraries=0`、`missingTextures=0`、`emptyImageEntries=0`。

在资源修复后仅用 QaDecA 普通 UI 左键执行两次单步移动。一次动作前后 A 的界面坐标约从 `[459,398]` 变为 `[455,395]`，A 的 `ObjectMove` 入队计数由 `48` 增至 `69`，C 由 `52` 增至 `73`；第二次动作 A 由 `142` 增至 `143`，C 由 `146` 增至 `147`，B 未记录该事件且画面坐标保持 `[405,370]`。A/C 具备服务端事件与画面证据，但三端完整互见仍不成立，M00 T-05 保持部分通过。

本轮只补充只读客户端资源符号链接；未使用 GM 命令，未复制、删除、覆盖或人工修改数据库。
## 本轮停机状态（2026-12-06 16:10 JST）

本轮 QA ServerCore 与 QaDecA/B/C 均退出，7000/3000 已释放。M01 小地图截图显示地形标记和坐标 `[455,395]`；大地图快捷键在通讯窗口焦点冲突期间未取得完整大地图截图，故不计大地图通过。
M01 大地图复测补充：本轮未重复三端联机或 M04 操作；仅恢复同一 ServerCore 和 QaDecA。legacy 下 B/T 保持 128x128 小地图，裸 `Tab` 按源码定义打开独立完整地图；截图与 `[BigMap]` 日志确认详细地形、`Byron Town` 地图名及标记可见。
M01 T-02 复测补充：QaDecA 左键短走从 `[462,402]` 到 `[469,408]`，有 `ObjectMove`；右键动作虽改变坐标，但日志记录 `RunDebug canRun=False`（背包 `11/51`），不计跑步通过。legacy D 打开任务窗，自动跑未验收。
M01 T-03 复测补充：QaDecA 四次普通点击走向建筑入口，最终仍在 `比奇县` 室外约 `[469,411]`；仅有 `ObjectMove`，没有新的 `MapView` 或地图加载日志。地图画面本身正常，但门过图未取得。
M01 T-04 复测补充：聊天输入框含未提交文本时按 Tab，文本保留、完整地图未打开、坐标保持 `[469,411]`；清空并释放焦点后按 Tab，日志和截图确认完整地图打开。
M01 T-06 复测补充：QaDecA 基线为 `比奇县 [477,410]`；正常 Alt+X 确认后客户端日志出现 `GameLogout`，自动重新 `StartGame`，再次进入仍为地图 1、坐标 `(477,410)`，截图显示 `比奇县 [477,410]`。
## hx90 活动 ServerCore 数据路径只读复核（2026-12-08）

启动既有 ServerCore `1753974`，未启动客户端、未登录、未操作数据库。进程命令行为指定 .NET 10 `dotnet ServerCore.dll`，CWD 为 `/home/tetsuya/development/zircon/Debug/ServerCore`，仅监听 `127.0.0.1:7000` 与 `127.0.0.1:3000`。`/proc/1753974/fd` 未显示 `System.db`/`Users.db` 文件句柄，ServerCore 启动日志也没有数据库路径提示；因此本次不能证实实际数据库路径或隔离性。按规则 M00 隔离门继续 `BLOCKED`，未将“句柄列表未显示”解释为未加载数据库。服务随后停止，端口释放；监督器未回报退出码。
## hx90 M00 隔离门终态复核（2026-12-08 13:03 JST）

本轮只读审计确认：现有 QA 启动器把客户端工作树设为 `/home/tetsuya/development/zircon/.artifacts/qa-goal-run-20261203`，既有 ServerCore 的运行 CWD 是 `/home/tetsuya/development/zircon/Debug/ServerCore`；该服务使用既有运行目录，不能证明服务端可写数据库、客户端可写目录和日志均位于本轮专用临时副本。此前活动 ServerCore 的 `/proc/<pid>/fd` 与启动日志也未暴露 `System.db`/`Users.db` 路径。依据总则第 3.1 条，本轮不再启动该既有服务做写状态实机验收，不读取、复制、替换或修改 live 数据库；M00 隔离门保持 `BLOCKED`，M01–M16 剩余写状态用例保持未验收。

本轮未启动 ServerCore/客户端；7000/3000 无监听，无 QA 进程残留。
## hx90 专用临时副本隔离运行与三端复核（2026-12-08 13:17–13:29 JST）

找到并只读核对 `tg5040-deploy-20261123/device-backup/Database/` 的成对副本：`System.db` SHA-256 `511595c3…dda865`、`Users.db` SHA-256 `56ba2fa9…b5fd5d`；`host-db.sha256` 明确记录它们是主机数据库备份，`device-db.sha256` 对应掌机部署路径。以该备份为唯一数据库输入，在 `/tmp/zircon-m00-isolated.VguFtc` 建立专用运行目录；服务运行文件来自当前 ServerCore 输出，未使用 canonical `Debug/ServerCore/Database` 文件。ServerCore 配置为 `127.0.0.1:17000/17001`，实际 dotnet 子进程 CWD、命令行、监听和加载 DLL 均指向该临时目录；三端客户端使用独立临时 `XDG_DATA_HOME` 和日志目录。未读取、复制、修改或覆盖 live 数据库。

QaDecA 在该副本上登录并完成 `StartGame`，地图首帧绘制 510 格，`missingLibraries=0`、`missingTextures=0`、`emptyImageEntries=0`；一次 `Up` 后一次 `Down` 的画面证据显示一步移动及回到原位附近。随后在同一唯一 ServerCore 上连接 QaDecA/B/C；三端均完成登录和地图首帧，分离截图均可见三个角色精灵。A 执行一次 `Up` 时，A/B/C 客户端 `ObjectMove` 计数分别增加 1（A 5→6、B 7→8、C 7→8），证明隔离服广播链路工作；截图没有姓名标签，不能把每个精灵与角色名逐一绑定，因此完整身份级移动同步仍未闭环。

本轮结束后唯一隔离 ServerCore、三客户端及 17000/17001 均停止/释放；保留脱敏截图和临时日志作为本轮证据。M00 隔离门基础条件记 `PASS`，三端完整移动同步保持未验收。
## hx90 迁移基线与 PC 中文专项出售门复核（2026-12-09）

当前 QA 分支为 `qa/full-playthrough-prep-20261203`，本轮归档已推送，工作树 clean。运行工具只读核对：.NET SDK `10.0.403`、Godot `4.6.3.stable.mono.nixpkgs.35e80b3a8`；`Debug/Client` 解析到 `/home/tetsuya/mir2ei`。`/home/tetsuya/mir2ei/Data/System.db` 与 `/home/tetsuya/mir2ei/Database/System.db` SHA-256 均为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`；QA worktree 根目录 `System.db` 缺失，历史四路径基线仍不完整。当前隔离副本 `/tmp/zircon-m00-isolated.VguFtc/Database/System.db` 同 hash，`Users.db` 为一次性副本；当前无 7000/3000/13000/17000/17001/17262/13262 监听，无 QA 或 PC 专项残留进程。

PC 中文专项工作树 `/home/tetsuya/development/zircon/.artifacts/npc-dialog-layout-20261202` 分支 `fix/npc-dialog-layout-20261202` clean 且与 origin 同步；该工作树本身没有数据库文件，未被本轮写入。公开报告提交 `c0d465e890f6dc52fd2090b503e242f3563b1dc1` 的 HX90 复测记录确认：Godot PC 经典 UI、普通 `Admin=False` SaleAudit 角色、唯一 loopback 临时服、隔离 `System.db`/新建 `Users.db`；普通 UI 出售木剑成功，客户端提示与停服读回一致，木剑 `1→0`、金币 `5,000→5,025`。PC 中文专项出售门已关闭；该独立 SaleAudit 角色结果不替代 QaDecA/B/C 当前角色的 M02 资源验收。
## hx90 三端身份级移动同步复核（2026-12-09）

在同一 `/tmp/zircon-m00-isolated.VguFtc` 专用副本上重新启动唯一 ServerCore，实际 dotnet CWD 为临时目录，命令行为指定 .NET 10 `dotnet ServerCore.dll`，仅监听 `127.0.0.1:17000/17001`；三端使用普通 QaDecA/B/C 和独立临时 `XDG_DATA_HOME` 登录。服务端日志明确记录三账号 `Admin: False`、三次 `StartGame`；客户端身份/地图首帧日志分别为 QaDecA `(311,297)`、QaDecB `(456,397)`、QaDecC `(400,345)`，A/B/C 首帧绘制 480/510/510 格，贴图缺失均为 0。

本轮先按真实窗口向 QaDecA 发送一次普通 `Up`，再对 A 视野中相邻地面位置执行一次普通左键。A 日志出现 `UserLocation`、`DataObjectLocation`/`ObjectMove`，但截图 HUD 坐标始终为 `[311,297]`；B 的本轮日志未出现同一动作对应的新增移动事件，只有 `ObjectTurn` 等环境/对象更新；C 截图捕获为黑屏，无法视觉确认远端角色。服务端日志没有输出可将移动包与角色名绑定的坐标回执。

结论：普通账号登录、三端首帧和隔离服广播包链路可复现；身份级“QaDecA 移动后 QaDecB/C 显示同一角色新位置”仍没有直接证据，M00 完整移动同步继续 `BLOCKED`，不把本轮计数当作 PASS。未使用 GM、协议注入或数据库改造。

证据：`/tmp/qa-isolated-m00-sync-live-A-before.png`、`/tmp/qa-isolated-m00-sync-live-A-up.png`、`/tmp/qa-isolated-m00-sync-live-A-ground-click.png`、`/tmp/qa-isolated-m00-sync-live-B-before.png`、`/tmp/qa-isolated-m00-sync-live-B-after-A-up.png`、`/tmp/qa-isolated-m00-sync-live-C-before.png`、`/tmp/qa-isolated-m00-sync-live-C-after-A-up.png`；`client-m00-sync-live-A/B/C.log`、`server-m00-sync-live.log`。结束后 7000/3000/13000/17000/17001/17262/13262 均无监听，无 QA/PC 专项残留进程；隔离 System.db hash 仍为 `511595c3…dda865`。
## 普通账号管理员命令拒绝复核（2026-12-09）

在同一专用副本启动唯一 ServerCore，实际 CWD 为 `/tmp/zircon-m00-isolated.VguFtc`，命令为 .NET 10 `dotnet ServerCore.dll`，仅监听 `127.0.0.1:17000/17001`。QaDecA 以普通 `Admin=False` 账号通过正常聊天 UI 提交 `@level 10`；客户端显示 `Command @LEVEL does not exist.`，没有等级提升或成功回执，服务端仅记录普通登录和 StartGame，没有管理员命令执行记录。

该用例按模块卡预期记为 `EXPECTED_REJECT`：普通账号无法通过该命令提升等级。表现是命令对普通客户端不可用，不能据此推断服务端权限错误。未使用 GM、协议注入或数据库改造；隔离 `System.db`/`Users.db` 前后 hash 分别保持 `511595c3…dda865`/`ef03f67d…767422`，结束后 7000/3000/13000/17000/17001/17262/13262 均无监听且无 QA/PC 专项残留进程。

证据：`/tmp/qa-isolated-m00-level-before.png`、`/tmp/qa-isolated-m00-level-after.png`、`client-m00-level-live-A.log`、`server-m00-level-live.log`。
## 三套独立 Xvfb 输入与截图隔离复核（2026-12-09）

按 M00 T-03 通过独立 `:101`、`:102`、`:103` DISPLAY 启动三个 Xvfb，均配置 `1280x720x24`。每个 DISPLAY 分别生成根窗口 PNG，`file` 读取均为 `PNG image data, 1280 x 720`；每个 DISPLAY 再启动独立 xterm，通过该 DISPLAY 的 `xdotool` 写入唯一文本 `M00_DISPLAY_101_INPUT`、`M00_DISPLAY_102_INPUT`、`M00_DISPLAY_103_INPUT`，三个文本分别写入对应文件，没有串台。使用 `import` 验证截图；宿主缺少 `xdpyinfo`，不影响已由 X11 根窗口截图尺寸和独立输入文件直接证明的结果。

结论：M00 T-03 三开虚拟桌面、截图和键盘输入隔离 `PASS`。测试结束后 Xvfb/xterm 已清理；7000/3000/13000/17000/17001/17262/13262 均无监听，无 ServerCore/GodotClient 残留。证据：`/tmp/qa-m00-display-101.png`、`/tmp/qa-m00-display-102.png`、`/tmp/qa-m00-display-103.png`、`/tmp/qa-m00-input-101.txt`、`/tmp/qa-m00-input-102.txt`、`/tmp/qa-m00-input-103.txt`。
## 普通三职业注册资源门复核（2026-12-09）

M00 T-04 目标卡要求使用独立 `${ZIRCON_QA_PLAYER_A_USER}`、`${ZIRCON_QA_PLAYER_B_USER}`、`${ZIRCON_QA_PLAYER_C_USER}` 及对应受保护密码，通过真实登录/注册流程新建 `QaAlpha` 战士男、`QaBeta` 道士女、`QaGamma` 法师男。当前 hx90 受保护配置只有既定 QaDecA/B/C 登录 passfile；没有可用于目标卡 PlayerA/B/C 新建账号的三组注册身份配置。按约束不读取、猜测或复用其它账号，不使用 GM/管理员命令或协议注入搭台。

结论：三职业新账号注册与创建用例当前 `BLOCKED`，原因是目标卡所需独立注册凭据未提供；现有 QaDecA/B/C 普通登录证据不能替代新账号创建证据。

## hx90 三端同步复测与数据库路径直接核验（2026-12-09）

在同一 `/tmp/zircon-m00-isolated.VguFtc` 一次性副本上，以普通 QaDecA/B/C、独立 `Xvfb :119/:120/:121` 和唯一 loopback ServerCore 复测。ServerCore 实际由 .NET 10 启动，`strace -f -e trace=file,network` 直接记录打开 `/tmp/zircon-m00-isolated.VguFtc/Database/System.db` 与 `/tmp/zircon-m00-isolated.VguFtc/Database/Users.db`；服务端日志记录三账号均 `Admin: False`、三次 `StartGame`。客户端首帧分别记录 QaDecA `(317,298)`、QaDecB `(456,397)`、QaDecC `(400,345)`。

本轮先让普通 QaDecB、QaDecC 以窗口内点击取得焦点后向地图中心持续左键移动；B 的 HUD 坐标最终约为 `[409,350]`，C 收到远端玩家实体 `ObjectPlayer/DataObjectPlayer`，日志创建远端渲染对象位置 `(418,359)`，随后持续收到 `ObjectMove`。A 端保持在约 `[317,298]`。最终三张 800×600 截图均显示正常地图/HUD；截图没有可读的 `QaDecA/B/C` 姓名标签，无法将远端实体和移动包唯一绑定到角色名，也没有服务端移动回执包含角色名。

结论：本轮新增直接证据证明隔离 ServerCore 实际读取临时副本的 `System.db`/`Users.db`，普通三端登录和远端玩家实体/移动包可达；身份级“指定角色移动后另一端明确显示该角色的新位置”仍未闭环。M00 完整移动同步继续 `BLOCKED`，计数不变；未使用 GM、协议注入或人工改库。结束后 ServerCore、strace、三客户端、Xvfb 和 17000/17001 均清理。证据：`/tmp/qa-m00-sync-sync-r3-119/120/121-before.png`、`after-30.png`、`final.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m00-sync-sync-r3-A/B/C.log`、`server-m00-sync-sync-r3.log`、`server-m00-sync-sync-r3.strace`、`run-m00-sync-sync-r3.txt`。
## hx90 三端普通移动归因复测 r4（2026-12-09）

在同一一次性副本 `/tmp/zircon-m00-isolated.VguFtc` 上启动唯一 loopback ServerCore，普通 `QaDecA/B/C` 分别使用独立 `XDG_DATA_HOME` 和 `Xvfb :143/:144/:145`。三端日志均确认从 `/tmp/zircon-m00-isolated.VguFtc/client-root/Data/` 加载 `System.db`、`StartGame=Success`；服务端记录三账号 `Admin=False`。进入世界时日志绑定角色与初始位置：QaDecA `(316,299)`、QaDecB `(456,397)`、QaDecC `(400,345)`。

按正常 UI 执行 B/C 的方向键和地图左键移动尝试，A 保持观察。B/C 没有形成可独立归因的玩家坐标回执；各端仅出现周期性的 `UserLocation` 或环境/对象 `DataObjectLocation`、`ObjectMove`。前后截图中没有可读玩家姓名标签，无法把远端精灵或移动包唯一绑定到 `QaDecA/B/C`。未使用 GM、管理员命令、隐藏窗口、协议注入或人工改库，未把本轮结果判作移动失败。

结论保持不变：M00 T-05 的“指定角色移动后三端明确看到同一角色的新位置”仍为 `BLOCKED`，不新增 PASS、EXPECTED_REJECT 或 BUG。证据：`/tmp/qa-m00-sync-r4-A-before.png`、`B-before.png`、`C-before.png`、`A/B/C-after-move.png`、`A/B/C-clicks.png`、`/tmp/qa-m00-sync-r4-run.txt`、`/tmp/qa-m00-sync-r4-server.log`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m00-sync-r4-A/B/C.log`。本轮结束后 `System.db` hash 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` hash 为 `cd3d8d63770ef44f3dca2628ec515247c28727ba93b4cbf4d54c8577a2033374`，17000/17001 和三端/Xvfb 均已释放。
## hx90 三端身份级移动同步复测 r5（2026-12-10）

本轮先重新核对迁移基线：QA 分支 `qa/full-playthrough-prep-20261203` 在提交 `9da45e7805c3ce940041ad9d8f41fe7f6d8ca3e7` clean 且与 origin 同步；.NET `10.0.403`、Godot `4.6.3.stable.mono.nixpkgs.35e80b3a`；`Debug/Client` 解析到 `/home/tetsuya/mir2ei`；canonical `Data/System.db`、`Database/System.db` 与隔离副本 `System.db` 均为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`。QA worktree 根目录 `System.db` 仍缺失，四路径完整基线仍不成立。PC 中文专项 SaleAudit 出售门已在上一提交报告关闭，本轮未启动第二套游戏服、未写对方工作树。

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，实际 dotnet CWD 为该临时目录，仅监听 `127.0.0.1:17000/17001`；`Server.ini` 非敏感配置为 `IPAddress=127.0.0.1`、`Port=17000`、`AllowNewAccount=True`、`AllowNewCharacter=True`、`MaxLevel=255`；`strace -f -e trace=file,network` 直接记录隔离 `Database/System.db`/`Database/Users.db`。普通 legacy EI QaDecA/B/C 使用独立 `Xvfb :146/:147/:148`、独立 `XDG_DATA_HOME`，未使用 `--zircon-ui`、GM、管理员命令或协议注入。服务端记录三账号 `Admin=False` 和 `StartGame` 找到 QaDecA/QaDecB/QaDecC；客户端进入位置分别为 QaDecA `(316,299)`、QaDecB `(448,408)`、QaDecC `(400,345)`，地图首帧资源缺失诊断为 0（B 另有 1 个非玩家空图条目）。

本轮尝试用正常方向键让 B/C 向 A 靠近并在三端观察姓名牌和移动。第一条规划路线含 `xdotool` 不支持的 `UpLeft/DownLeft` 键名，立即视为无效；重启客户端后 B 的实际位置已变为 `(444,401)`，但随后使用旧估算 `(428,389)` 生成的仅四向路线，产生大量正常 `UserLocation`/`DataObjectLocation`/`ObjectMove`，终点截图 HUD 约 `[444,39]`，不能证明规划路线或目标角色移动。C 从旧估算点生成的四向路线不可达，未发送该路线。A 基线截图为黑屏，B/C 截图无可读玩家姓名牌；日志与截图没有把一次远端 `ObjectMove` 唯一绑定到 QaDecA/B/C 三端身份和新格位。

结论：本轮直接维持 M00 隔离服务、普通三端登录、资源加载和输入隔离证据；M00 T-05 “三端画面互见角色名与指定角色三步位移”仍 `BLOCKED`，不新增 PASS/EXPECTED_REJECT/BUG。M00 T-04 所需 PlayerA/B/C 注册凭据仍未配置，三职业新建继续 `BLOCKED`。结束后 `System.db` SHA-256 仍为 `511595c3…dda865`，`Users.db` SHA-256 为 `621b300d…ed214`；ServerCore、三客户端、本轮 Xvfb 与 17000/17001 均清理。

证据：`/tmp/qa-m00-sync-r5-run.txt`、`/tmp/qa-m00-sync-r5-server.strace`、`/tmp/qa-m00-sync-r5-server.log`、`/tmp/qa-m00-sync-r5-server-cwd.txt`、`/tmp/qa-m00-sync-r5-db-paths.txt`、`/tmp/qa-m00-sync-r5-screens/A-before.png`、`/tmp/qa-m00-sync-r5b-B-after-cardinal.png`、`/tmp/qa-m00-sync-r5b-A-before.png`、`/tmp/qa-m00-sync-r5b-data-*/godot/app_userdata/ZirconClient/logs/godot.log` 和 `/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m00-sync-r5b-A/B/C.log`。
## hx90 三端普通步行与视野身份归因复测 r6（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 上启动唯一 loopback ServerCore；实际 dotnet CWD 为该临时目录，仅监听 `127.0.0.1:17000/17001`。`strace` 记录服务端打开隔离 `Database/System.db` 和 `Database/Users.db`。普通 QaDecA/B/C 分别使用独立 Xvfb `:193/:194/:195`、独立 `XDG_DATA_HOME` 和默认 legacy EI UI；服务端三账号均 `Admin=False`，三端 `StartGame=Success`。初始位置为 A `(318,302)`、B `(394,444)`、C `(400,346)`，首帧贴图缺失均为 0；System.db SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`。

用独立 `0.map` 四向 BFS 规划 A/B 到 C 附近的普通行走路线，并按实际 HUD 分段复核。A 从 `(318,302)` 走至约 `(399,341)`，随后普通 Right 三步到 `(402,341)`；B 从 `(394,444)` 走至约 `(406,354)`，再普通 Up 六步到 `(406,348)`；C 保持 `(400,346)`。B 的会合截图可见三个玩家角色。C 客户端在 A 进入视野时收到 `ObjectPlayer`、`DataObjectPlayer`、`ObjectMove`，并创建远端 `PlayerView`；普通悬停后截图出现小型姓名标签，放大读取为近似 `UaDecA`，首字 Q/U 无法可靠分辨。B 的玩家姓名标签无法读取。

A 普通移动后，B/C 继续收到 `ObjectMove`/`DataObjectLocation`，但日志未带可将这些通用对象事件唯一归因到 A 的对象标识；B/C 前后截图也未能确认同一精灵的位置发生可辨变化。A 本地 HUD 位置变化已由截图确认，但三端姓名与远端新格位未形成闭环；未执行反向移动。结论：本轮补强隔离路径、三端登录、会合及 C 端远端玩家可见证据，不新增 PASS/EXPECTED_REJECT/BUG；M00 T-05 完整身份级移动同步仍 `BLOCKED`，T-04 注册凭据门仍 `BLOCKED`。

三端均通过普通 Alt+Q 和确认框 YES 正常退出，监督进程退出码均为 0；随后唯一 ServerCore 与三个 Xvfb 均停止，目标端口释放。运行后隔离 System.db SHA-256 仍为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，Users.db 为一次性副本，SHA-256 `1268b0a0e064094733febbc3c64356791aee4c89da6ca094e7ee7e9b55073961`。

证据：`/tmp/qa-m00-sync-r6-run.txt`、`/tmp/qa-m00-sync-r6-server.strace`、`/tmp/qa-m00-sync-r6-server.log`、`/tmp/qa-m00-sync-r6-client-A.log`、`/tmp/qa-m00-sync-r6-client-B.log`、`/tmp/qa-m00-sync-r6-client-C.log`、`/tmp/qa-m00-sync-r6-hashes.txt`；截图 `/tmp/qa-m00-sync-r6-screens/a-rendezvous.png`、`b-up6-for-a.png`、`c-hover-a-geometry.png`、`c-hover-a-geometry-3x.png`、`a-after-three-right.png`、`b-after-three-right.png`、`c-after-three-right.png`。目标端口、三客户端、ServerCore 和 Xvfb 均已清理。
## hx90 三端互见角色名与指定角色三步位移 r7（2026-12-10）

新建 `/tmp/zircon-m00-identity-r7`：`System.db` 取 canonical 副本（SHA-256 `511595c3…dda865`），`Users.db` 取冻结快照 `1268b0a0…55073961`（该快照内三端位置为 A `(402,341)`、B `(406,348)`、C `(400,346)`，均为此前普通游玩结果）。运行 DLL/deps/runtimeconfig 放在新目录并由该目录执行 `dotnet ServerCore.dll`；进程 CWD 为 `/tmp/zircon-m00-identity-r7`，`strace` 记录打开本目录 `Database/System.db`/`Database/Users.db`，仅监听 `127.0.0.1:17000/17001`；服务端三账号 `Admin=False`，三端 `StartGame=Success`，客户端进入位置与快照一致，贴图缺失 0。三端使用独立 `Xvfb :205/:206/:207`、独立 `XDG_DATA_HOME`、默认 legacy EI UI。

姓名牌只在悬停时绘制（`PlayerRenderer` 的 `NameHovered || NameHoldActive`）。用源码常量独立推导投影：`MapView` 的 `CellWidth=48`、`CellHeight=32`、`ViewRange=(12,15)`、`ManualHeightOffset=34`，800×600 视口且 `CameraOffset=0` 时 `offsetX=-200`、`offsetY=-230`，因此观察者中心 `(Cx,Cy)`、远端玩家格 `(Px,Py)` 的对象基线屏幕点为 `x=400+48*(Px-Cx)`、`y=282+32*(Py-Cy)`。该公式与上一轮 C 端成功命中 A 的 `(472,122)` 完全吻合，作为独立于 UI 截图的坐标依据。

逐对普通悬停读取结果：A 端读 B 为 `QaDecB`、读 C 为 `QaDecC`；B 端读 A 为 `QaDecA`、读 C 为 `QaDecC`；C 端读 A 为 `QaDecA`、读 B 为 `QaDecB`。六个有序对均取得可读姓名牌，其中 A→C 与 B→C 最初因 C 站在大树贴图后方被遮挡（非功能缺失），C 以普通 Right 四步移到 `(404,346)` 后重测即读出 `QaDecC`。

随后只对 QaDecA 发送普通 Down 三键：A 的 HUD 由 `(402,341)` 变为 `(402,344)`，客户端收到三组 `DataObjectLocation`/`ObjectMove`。B、C 在 A 新格位悬停分别读到 `QaDecA`；C 在 A 旧格位 `(496,122)` 悬停则没有任何姓名牌，证明观察端的身份与位移绑定到同一角色的新格位，而不是通用对象计数。

结论：M00 T-05 的“三端画面互见角色名 + 指定角色三步位移”取得直接证据，记窄范围 `PASS`。仍未覆盖：服务端日志不输出逐次坐标，故“客户端坐标与服务端一致”只有服务端接受移动并广播新位置的间接证据；T-05 第 3 步 GM 通道（`TestHero` 登录 + 无害命令）按本轮约束未执行，继续 `BLOCKED`。三端均普通 Alt+Q/YES 退出（退出码 0），服务与三套 Xvfb 停止，目标端口无监听；`System.db` 仍为 `511595c3…dda865`，一次性 `Users.db` 变为 `2f86ae61…85234a36`（包含本轮两个角色的正常移动）。

证据：`/tmp/qa-m00-identity-r7-run.txt`、`/tmp/qa-m00-identity-r7-server.strace`、`/tmp/qa-m00-identity-r7-server.log`、`/tmp/qa-m00-identity-r7-client-A.log`、`/tmp/qa-m00-identity-r7-client-B.log`、`/tmp/qa-m00-identity-r7-client-C.log`、`/tmp/qa-m00-identity-r7-hashes.txt`；截图 `/tmp/qa-m00-identity-r7-a-hover-592-506.png`、`/tmp/qa-m00-identity-r7-a-hover-c-clear.png`、`/tmp/qa-m00-identity-r7-b-hover-a-new.png`、`/tmp/qa-m00-identity-r7-b-hover-c-clear.png`、`/tmp/qa-m00-identity-r7-c-hover-a-new.png`、`/tmp/qa-m00-identity-r7-c-hover-a-old.png`、`/tmp/qa-m00-identity-r7-c-hover-b-crop.png`、`/tmp/qa-m00-identity-r7-a-after-3down.png`、`/tmp/qa-m00-identity-r7-c-after-4right.png`.

## hx90 迁移基线与 M00 T-04 注册前置复核（2026-12-12）

只读核对：QA 分支提交与远端一致，工作区仅有本轮 `PROGRESS.md` 待更新；.NET SDK `10.0.403`、Godot Mono `4.6.3`，`Debug/Client` 解析至 canonical 资源目录。canonical `Data/System.db` 与 `Database/System.db` 及 r7 已知隔离副本 SHA-256 均为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`；QA worktree 根 `System.db` 不存在，四路径基线仍不完整。既有 r7 一次性 Users.db 快照只用于识别可复现来源，本轮未打开或运行该快照。

受保护 QA 目录只有现有 QaDecA/B/C 登录密码文件；没有目标卡 T-04 所需 PlayerA/B/C 用户身份变量或对应文件。未读取任何密码值，也未使用现有角色替代注册账号。按原始用例要求，三账号只能通过真实 EI 注册流程写入一次性副本，当前注册前置缺失，故 T-04 仍 `BLOCKED`；M00 未完成，不能进入 M01。

本轮未启动服务端、客户端、Xvfb 或打开数据库。目标端口复核为空；无 ServerCore/Godot 进程。资源门只保存 6 个连续每分钟样本，全部 load15≤4、CPU PSI some avg10<20%、目标端口空闲、无 QA ServerCore/Godot，但少于既定 11 个样本，不判为运行门通过。未更改 M00/M01 计数。

证据：受限本机 `/tmp/zircon-hx90-resource-gate-20261212.log`；本轮只读迁移核对命令结果。未创建或写入测试数据库。

## hx90 M00 T-01 四库基线与隔离源码构建（2026-12-12）

当前只读复核确认四处 `System.db`（客户端 `Data`、客户端 `Database`、QA worktree 根目录、`Debug/ServerCore/Database`）均存在且 SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`。QA HEAD `d19f59141c75c4bbf2d23894329ce2c936184548` 与远端一致；PC 中文专项工作树 clean 且与 origin 同步。

在该提交的独立 detached 源码 worktree 中顺序构建，产物定向到临时目录：ServerCore `Build succeeded, 0 Warning(s), 0 Error(s)`；GodotClient `Build succeeded, 6 Warning(s), 0 Error(s)`。GodotClient 六项为既有 nullable 注解上下文及两个未使用变量警告。ServerCore 项目级 Debug OutputPath 将 DLL 写入 `/tmp/Debug/ServerCore/`；GodotClient 程序集写入临时 worktree 的 `GodotClient/.godot/mono/temp/bin/Debug/`。没有启动服务或客户端，没有打开/复制/写入数据库。

结论：T-01 四库哈希与隔离构建子项通过。T-04 仍因 PlayerA/B/C 注册身份未配置而 `BLOCKED`；M00 整体未完成，M01 不进入。上一轮 6 个资源样本不满足 11 个门控要求，实际注册前必须重新采样。

构建命令：在临时 worktree 顺序执行 `dotnet build ServerCore/ServerCore.csproj --property:BaseOutputPath=<temporary>` 与 `dotnet build GodotClient/ZirconClient.csproj --property:BaseOutputPath=<temporary>`；两项目在首轮 `--no-restore` 因隔离目录无 NuGet assets 失败，恢复后构建通过。源码工作树未被构建修改。
