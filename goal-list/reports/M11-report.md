# M11 hx90 任务、成就与 NPC 进阶服务验收记录

## 当前结果（2026-12-06）

M11 保持 `BLOCKED`。本轮仅验证不修改任务/奖励状态的运势查询入口。

QaDecA 在 legacy 普通客户端按目标卡记录的 `Ctrl+W`。截图显示的是左侧角色/装备面板，没有可辨认的运势查询窗口或物品结果列表；客户端日志没有 `FortuneCheck` 请求。不能把现代 `FortuneCheckerDialog` 源码存在或快捷键定义当作 legacy 实机可达证据。

任务接取/推进/提交/放弃重接、追踪器、里程碑领奖、精炼/铸造/镶嵌、宝箱/礼包和真实运势查询均未验收；未使用 GM，未修改数据库，未登记 BUG。

## 运行边界

- ServerCore `3884825`，QaDecA `3885603`，仅 loopback 7000/3000。
- 截图：`/tmp/qa-r14-a-fortune.png`。
- 客户端日志：`/home/tetsuya/.local/state/zircon-hx90-qa/client-A.log`；未出现 `FortuneCheck`。
- 服务端日志：`/tmp/zircon-hx90-qa-server-20261206-r14.log`。
## hx90 legacy 裸 J 任务日志入口（2026-12-08）

QaDecA 普通 legacy UI 裸按 `J` 后打开左侧任务日志，截图可见 `QUESTS`/`DONE QUESTS` 页签，任务列表为空；再次按 `J` 后窗口关闭、世界与 HUD 恢复。任务日志入口打开/关闭子项 PASS；未选择任务、接取、推进、提交、放弃、领奖或修改任务状态。

M11 模块继续 `BLOCKED`：任务接取/推进/提交/放弃重接、追踪器、里程碑领奖、NPC 进阶、宝箱/礼包和真实运势仍未验收。

证据：`/tmp/qa-r67-a-quest-before.png`、`/tmp/qa-r67-a-quest-open.png`、`/tmp/qa-r67-a-quest-closed.png`；`GodotClient/Scripts/GameScene.cs:2335-2337`、`KeyBindManager.cs:133`；ServerCore `2501038`、QaDecA `2501737`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy 裸 L 任务追踪器入口（2026-12-08）

QaDecA 普通 legacy UI 裸按 `L` 后打开底部中央任务追踪器面板，面板为空、未显示任务目标；再次按 `L` 后追踪器关闭，世界/HUD 保持可见。追踪器入口打开/关闭子项 PASS；未选择、接取、推进、提交、领奖或修改任务状态。

M11 模块继续 `BLOCKED`：追踪内容更新、任务流程、里程碑领奖、NPC 进阶、宝箱/礼包和真实运势仍未验收。

证据：`/tmp/qa-r68-a-tracker-before.png`、`/tmp/qa-r68-a-tracker-open.png`、`/tmp/qa-r68-a-tracker-closed.png`；`GodotClient/Controls/KeyBindManager.cs:124`、`GameScene.cs:2280-2282`；ServerCore `2518406`、QaDecA `2519134`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy 任务窗翻页热区未取得页面变化（2026-12-08）

普通 QaDecA legacy UI 裸按 `J` 打开空任务窗；按源码 legacy 下方翻页热区 `(290,89)` 对应屏幕 `(304,103)` 点击一次。前后截图仍只有 `QUESTS`/`DONE QUESTS` 空页，没有可辨认页面、标签或内容变化；客户端日志没有 `SendQuest`、`Milestone` 或奖励请求。未点击上方跟踪/接受热区，未改变任务状态。任务窗翻页/里程碑入口记 `BLOCKED`，不判 BUG。

证据：`/tmp/qa-r77-a-quest-open.png`、`/tmp/qa-r77-a-quest-page-correct.png`；`GodotClient/Controls/QuestDialog.cs:191-261`；ServerCore `2817377`、QaDecA `2817791`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 专用隔离副本现代 UI 运势窗口入口复测（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore 上，以普通 QaDecA 启动现代客户端 `--zircon-ui`。服务端确认 `Admin=False`、`StartGame` 成功，客户端进入地图 1、位置 `(311,297)`。当前 `KeyBindManager` 实际绑定 `FortuneWindow` 为 `Ctrl+W`；按 `Ctrl+R` 未打开窗口，只有登录阶段已有 `FortuneUpdate`，不把目标卡旧快捷键文字当作实现证据。随后按实际绑定 `Ctrl+W`，截图出现与 `FortuneCheckerDialog` 布局一致的运势查询窗口：物品筛选、搜索控件、可见物品结果行及每行“查询”按钮。

本轮未点击任何行内“查询”按钮，也未确认消耗运势检测器；客户端/服务端日志没有 `FortuneCheck`。因此新增窄范围 `PASS`：普通现代 UI 运势窗口入口和本地物品搜索列表可达；真实运势查询、物品消耗、`FortuneUpdate` 业务回执和任务/NPC 进阶链继续 `BLOCKED`，不判 BUG。System.db hash 保持 `511595c3…dda865`；Users.db 结束为 `402ddd9a…08bcc`，属于一次性隔离副本登录写入，未触碰 live 数据。ServerCore/客户端和 17000/17001 已停止。

证据：`/tmp/qa-m11-fortune-ctrl-r.png`、`/tmp/qa-m11-fortune-ctrl-w-modern.png`、`client-m11-fortune-live-A.log`、`server-m11-fortune-live.log`；源码 `GodotClient/Controls/KeyBindManager.cs:122`、`GodotClient/Controls/FortuneCheckerDialog.cs:31-95,185-190`。
## hx90 专用隔离副本现代 UI 运势结果行查询未形成可归因请求（2026-12-09）

在独立 `Xvfb :108` 上启动唯一 loopback ServerCore 与普通 QaDecA 现代客户端。`Ctrl+W` 打开运势窗口，截图显示物品结果行与行内“查询”按钮；点击第一行后确认框 `Fortune Check` 可见，证明结果行到确认框的 UI 路径可达。

随后尝试使用源码确认按钮布局、屏幕缩放换算和确认框 Enter 完成确认，但确认框始终保持可见；客户端/服务端日志只有登录阶段 `FortuneUpdate`，没有 `FortuneCheck` 或业务 `FortuneUpdate` 回包。未改变物品、金币或数据库状态。System.db 保持 `511595c3…dda865`；Users.db 结束为隔离登录写入 `058467b3…c24c8f`。ServerCore、客户端、Xvfb 和 17000/17001 已停止。

结论：M11 新增现代运势结果行与确认框窄范围入口证据；真实查询提交、检测器消耗、业务回执和任务/NPC 进阶仍 BLOCKED，不判点击坐标或客户端功能 BUG。证据：`/tmp/qa-m11-fortune-query-open.png`、`/tmp/qa-m11-fortune-confirm3.png`、`/tmp/qa-m11-fortune-after-enter.png`、`client-m11-fortune-query.log`、`server-m11-fortune-query.log`。
## hx90 运势确认框普通 UI 提交未形成可归因请求（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore 上，以普通 QaDecA 启动现代 `--zircon-ui`。`Ctrl+W` 打开运势查询窗口；点击第一行“查询”后出现 `Fortune Check` 确认框。依据当轮截图物理像素坐标点击“确定”，确认框关闭；之后结果行仍显示“未查询”，无可见缺少检测器提示。客户端日志只有登录阶段 `FortuneUpdate`，没有可归因 `FortuneCheck`；服务端日志也没有 FortuneCheck/运势处理记录。System.db hash 保持 `511595c3…dda865`，Users.db 前后均为 `ca98ce48…96830c`。

本轮 `EnableFortune=True`、`TestServer=False`。服务端实现要求先有运势检测器；缺少时返回系统提示，有时消耗一件检测器并发送 `S.FortuneUpdate`。当前未观察到拒绝提示、请求、消耗或业务回执，因此不判 `EXPECTED_REJECT`、PASS 或 BUG；运势确认提交、物品消耗/结果持久化继续 `BLOCKED`。M11 总体 `BLOCKED`，不改变计数。

证据：`/tmp/qa-m11-fortune-fortune-confirm-r4-confirm-before.png`、`/tmp/qa-m11-fortune-fortune-confirm-r4-after-confirm.png`、`client-m11-fortune-fortune-confirm-r4.log`、`server-m11-fortune-fortune-confirm-r4.log`、`run-m11-fortune-fortune-confirm-r4.txt`；源码 `GodotClient/Controls/FortuneCheckerDialog.cs:185-190`、`ConfirmDialog.cs:82-87,147-153`、`GameScene.cs:7392`、`ServerLibrary/Models/PlayerObject.cs:9438-9486`。ServerCore CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`；结束后端口/进程均已清理。
## hx90 运势确认提交网络级复核与数据前置（2026-12-09）

为区分 UI 回调未触发与服务端静默返回，在同一隔离副本上以普通 QaDecA 重跑现代 `--zircon-ui`，使用独立 `Xvfb :133`、唯一 loopback ServerCore，并对客户端和服务端做只读网络系统调用记录。`Ctrl+W`、第一行“查询”和“确定”均按正常 UI 操作完成；确认框关闭，但结果行仍为“未查询”。客户端 TCP 连接确实建立到 `127.0.0.1:17000`，确认点击后的网络记录没有新的 Zircon 出站包；服务端接收记录也没有登录完成后的 FortuneCheck 帧或运势处理。

进一步只读检查隔离 `System.db` 的 `ItemInfo` 导出：500 个物品中 `ItemEffect=FortuneChecker` 为 0，服务端启动时因此将 `SEnvir.FortuneCheckerInfo` 设为 `null`。`PlayerObject.FortuneCheck` 在该值为空时直接返回，且不会产生 `NeedItem` 或 `S.FortuneUpdate`。这解释了当前副本无法完成真实运势查询，但本轮同时没有观察到客户端请求帧，所以不把结果单独归因于服务端静默分支。

System.db hash 保持 `511595c3…dda865`，Users.db 前后均为 `ca98ce48…96830c`；未使用协议注入、GM、管理员命令或人工改库。M11 继续 `BLOCKED`，不判 PASS、EXPECTED_REJECT 或 BUG。

证据：`/tmp/qa-m11-fortune-fortune-wire-r5-open.png`、`/tmp/qa-m11-fortune-fortune-wire-r5-confirm.png`、`/tmp/qa-m11-fortune-fortune-wire-r5-after.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m11-fortune-fortune-wire-r5.log`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m11-fortune-fortune-wire-r5.strace`、`/tmp/zircon-m00-isolated.VguFtc/server-m11-fortune-fortune-wire-r5.log`、`/tmp/zircon-m00-isolated.VguFtc/server-m11-fortune-fortune-wire-r5.strace`、`/tmp/zircon-m00-isolated.VguFtc/run-m11-fortune-fortune-wire-r5.txt`；源码 `GodotClient/Controls/FortuneCheckerDialog.cs:185-190`、`GameScene.cs:7392`、`ServerLibrary/Envir/SEnvir.cs:525-533`、`ServerLibrary/Models/PlayerObject.cs:9438-9486`。结束后 ServerCore、GodotClient、Xvfb 与 `17000/17001` 均清理。

## 2026-12-20 continuous route handoff

- No new quest, milestone, refine, socket, loot box or fortune state path was run after M10. Existing evidence remains authoritative: task and tracker entrances, the FortuneChecker configuration boundary, and the documented missing-data/blocked paths.
- No new M11 result is claimed. Continuing to M12.
