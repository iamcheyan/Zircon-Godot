# M04 hx90 三客户端聊天与社交验收记录

- 计划依据：`goal-list/reports/M04-three-client-plan-hx90.md`，提交 `8342313b17d17406d3a03627dd8dea1ac8f86c30`
- 运行环境：hx90；当前 QA 分支 `qa/full-playthrough-prep-20261203`
- 状态：`IN_PROGRESS`（2026-12-04 用户授权复用当前 QA 环境；原 2026-12-03 阻塞记录保留为历史，当前结果见文末）。
- 角色：本轮只操作普通 QA 角色 `QaDecA/B/C`；未使用 GM `TestHero`、其他账号或凭据。

## 执行顺序

按 hx90 计划，先完成 M00 三个普通账号/角色，再优先做三客户端私聊双向、旁观端不可见、跨图行为及黑名单；之后验证附近/区域/世界频道、频道按钮/过滤/历史、好友在线状态/持久化和邮件。邮件覆盖纯文本、附件资产守恒、安全区限制、满包拒绝、离线收件及删除保护。只通过经典 EI 客户端正常界面操作。各轮只使用 loopback 隔离服、空白一次性 `Users.db` 和各自独立客户端配置，逐台增加客户端；开始前核验服务 PID、cwd、loopback 监听和实际打开的两份数据库路径。优先交接并复用 UI 专项释放的运行资源；不得复用有数据的用户库或在 UI 工作树运行时另起游戏服。

## hx90 迁移预检（21:41 JST）

- 计划及 M04 原用例清单已读；优先项与原 `M04` T-01/T-03 一致，三客户端 M00 注册是前置条件。
- System.db：可读的 `mir2ei/Data/System.db`、`mir2ei/Database/System.db` 和仓库根 `System.db` 均为 SHA-256 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`（3,404,603 bytes）。历史路径 `Debug/ServerCore/Database/System.db` 当前不存在。该路径缺失不等于运行时要求该固定位置：`LibraryCore/MirDB/Session.cs` 将数据库放在应用程序基目录的 `Database/System.db` 与 `Database/Users.db`，ServerCore 以 `SessionMode.Users` 使用它们。可在开服门放行后，从三个哈希一致且可读的源中选定一个复制到全新隔离运行目录；但 M00 所要求的四路径基线仍未完整核对，必须报告缺失，不能宣称四处一致或覆盖缺失位置。
- 服务器代码默认地图路径相对工作目录；隔离 `Server.ini` 必须显式指定经只读确认的地图目录。未创建运行目录、未复制数据库，也未构建或启动游戏服。
- 21:41 JST 主机快照：CPU PSI some avg10 `0.00%`；load `1.71/3.65/4.65`；可用内存 `44,446,264 KiB`。尚无连续十分钟达标记录；三份 load 均须在既定运行门满足时持续观察。
- 当前无 ServerCore/Godot 游戏进程，无 M00/UI 测试端口监听；发现两个 Xvfb，不终止也不接管。UI 专项工作树有 14 项修改/未跟踪文件，覆盖台账仍标“进行中，未完成”，不得写该工作树或视作已交接。
- `ZIRCON_QA_PLAYER_A_USER`、`ZIRCON_QA_PLAYER_B_USER`、`ZIRCON_QA_PLAYER_C_USER`、`ZIRCON_QA_PLAYER_PASSWORD`、`ZIRCON_QA_GM_USER`、`ZIRCON_QA_GM_PASSWORD` 当前会话均未配置。不得改用现有账号数据库或猜测凭据；普通账号注册待受保护账号配置可用后进行。

## 最新门槛复核（21:59 JST）

PC UI 工作树 clean 且同步（HEAD `771d3c55`），出售服和 Godot 客户端均已退出；但该专项覆盖台账仍标记“进行中”，没有可交接完成信号。资源门当前单点 PSI/load/memory 达标，但连续十分钟仍由观察器确认；账号配置仍不可用。未启动或接管 Xvfb、服务及客户端。最新阻塞复查已公开：[r02 报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/qa/zircon-m04-hx90-blocked-r01/reports/zircon/m04-three-client-chat/2026-12-03-hx90-blocked-r02/README.md)，commit `cdf973662ee7917288b9925869c1c4cff80f9bfb`。

## M00 构建子项交接（23:03–23:04 JST）

使用 QA 源码 SHA `2a69faeb27129fc129a6c9724818c88db7227103`，ServerCore 与 GodotClient 均在独立临时输出位置构建成功，分别 0 warnings/0 errors、6 warnings/0 errors。产物路径核对确认默认 ServerCore 输出目录未生成本轮二进制。没有启动游戏进程。23:04 复核 PC UI 工作树有两个未提交源码文件，覆盖台账仍进行中；故不启动 M00 服务。

公开报告：[M00 隔离构建 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/qa/zircon-m00-build-hx90-r01/reports/zircon/m00-environment/2026-12-03-hx90-build-r01/README.md)，归档分支 SHA `a2532483370c278a6f565e632bfb230548682711`。

## 资源交接复核（23:11–23:14 JST）

UI 专项运行记录显示其隔离服务与客户端在 23:11 短时活动；23:13–23:14 的直接复查时相应进程和监听已退出。没有收到可复用服务的运行权交接，也没有证据证明其临时 Users.db 为空白；未连接、读取或修改该库。23:14 UI 覆盖台账仍进行中，工作树有源码修改与新截图。没有启动第二服。运行资源阻塞复查已公开：[M00 handoff r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/qa/zircon-m00-build-hx90-r01/reports/zircon/m00-environment/2026-12-03-hx90-handoff-r02/README.md)，归档 SHA `e0d19db33fc21fd7207371fd92b1f73f7c4cee3d`。

## 现有 UI 服务复核（23:18 JST）

只读确认 UI 专项有一套临时 loopback ServerCore 与 Godot 客户端运行；工作目录、监听地址及两个数据库文件存在情况已在本地受限记录核对。UI 专项自己的 Users.db 内容未读，且没有运行权交接，无法证明其适合作为空白库；本轮不连接或写入，也不启动第二服。

该阻塞核查已公开：[M00 handoff r03](https://github.com/iamcheyan/mir2ei-test-reports/blob/qa/zircon-m00-build-hx90-r01/reports/zircon/m00-environment/2026-12-03-hx90-handoff-r03/README.md)，归档 SHA `e1005f9916b1a1a222631e1fbf5b5b96e261f850`。

## 结束/交接复核（23:24 JST）

PC UI 工作树已 clean 且同步（HEAD `c4f0c0bf`），但覆盖台账仍标记“进行中，未完成”。当前没有该专项的游戏服务或客户端进程；关联 OMP 会话 interrupted，本轮没有收到运行权交接或空白 Users.db 确认。运行资源只有单点样本，不足十分钟。最新交接阻塞结果已发布：[M00 handoff r04](https://github.com/iamcheyan/mir2ei-test-reports/blob/qa/zircon-m00-build-hx90-r01/reports/zircon/m00-environment/2026-12-03-hx90-handoff-r04/README.md)，归档 SHA `acc3d17d3562b636a1712320ca7c585256052386`。

## 门槛复查（23:42 JST）

PC UI 专项工作树仍有一处未提交登录界面修改，台账仍进行中；当前无其游戏服务器或客户端，也无可复用服务。CPU PSI/load/memory 仅单点达到数值范围，连续十分钟未证明。测试账号配置不可用。无 M00/M04 游戏操作。公开复查：[M00 handoff r05](https://github.com/iamcheyan/mir2ei-test-reports/blob/qa/zircon-m00-build-hx90-r01/reports/zircon/m00-environment/2026-12-03-hx90-handoff-r05/README.md)，归档 SHA `26cd60cab369e3c2c681670fee21eb266db8595a`。

## 2026-12-03 原预检用例状态（历史）

| 用例 | 状态 | 结果 |
|---|---|---|
| M00 三个普通账号与角色创建、三端互见/移动 | `BLOCKED` | 运行门、干净 UI 专项交接、账号变量均未满足；未启动、未注册 |
| M04 私聊双向与旁观端不可见 | `BLOCKED` | 依赖 M00 三角色；未开始 |
| M04 跨图/离线私聊 | `BLOCKED` | 依赖三端普通角色；未开始 |
| M04 黑名单、`@blockwhisper` 开关 | `BLOCKED` | 依赖正常客户端联机；未开始 |
| M04 频道/历史/过滤、好友、邮件 | `BLOCKED` | 依赖三端角色及已放行运行服；未开始 |

## 2026-12-03 原计划下一步（历史）

历史计划要求等待 UI 专项与一次性库条件；该部分由用户在 2026-12-04 明确覆盖，当前续测按已有 QA 运行态执行。当前开放项列于下方。

## 2026-12-03 历史公开归档交接

- 按用户长期要求和归档仓库 `AGENTS.md`，每个独立阶段（含阻塞、失败、复测）都要单独发布脱敏报告；公开截图逐张目视审核，只放合成测试内容及安全图。
- 本轮无客户端画面，不公开截图。阻塞审计已发布：[公开报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/qa/zircon-m04-hx90-blocked-r01/reports/zircon/m04-three-client-chat/2026-12-03-hx90-blocked-r01/README.md)，归档分支 commit `928f4bcd2caf18b89963693e1ac8784bc0288680`。

## 当前续测状态（2026-12-05）

| 项目 | 当前结果 | 公开证据 |
|---|---|---|
| M00 运行态 | PASS（维持） | [续测 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-04-hx90-r01/README.md) |
| M04 双向私聊、旁观、好友、原黑名单拦截 | PASS（既有记录） | [基线私聊报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-chat/2026-12-04-hx90-pc-whisper/README.md) |
| M04 邮件发送 | BUG（P2）：页切换后发送回调访问已释放 `LineEdit`，客户端未发出 `MailSend` | [邮件缺陷复测 r06](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-05-hx90-r06/README.md) |
| M04 黑名单移除/解除后私聊 | 移除 PASS；恢复 BLOCKED | [黑名单复测 r04](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-04-hx90-r04/README.md) |
| M04 跨地图频道/私聊 | BLOCKED；B 普通步行仍在比奇县 `[405,345]`，异图聊天未开始 | [路线续测 r03](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-05-hx90-r03/README.md) |

当前仅使用 QaDecA/B/C；服务与客户端保持运行，未重启或访问/修改数据库。