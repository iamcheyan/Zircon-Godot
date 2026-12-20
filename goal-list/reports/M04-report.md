# M04 hx90 三客户端聊天与社交验收记录

## 当前续测状态（更新至 2026-12-10）

| 项目 | 当前结果 | 公开证据 |
|---|---|---|
| M00 运行态 | PASS（维持） | [续测 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-04-hx90-r01/README.md) |
| M04 双向私聊、旁观、好友、原黑名单拦截 | PASS（既有记录） | [基线私聊报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-chat/2026-12-04-hx90-pc-whisper/README.md) |
| M04 同屏附近频道单条消息 | r6 窄范围 PASS：QaDecA 提交 `M04NEAR6A`，A 本地回显且 QaDecB/C 均收到；视野外及区域/世界频道仍未验收 | `/tmp/qa-m04-nearby-r6-a-after-marker.png`、`/tmp/qa-m04-nearby-r6-b-after-marker.png`、`/tmp/qa-m04-nearby-r6-c-after-marker.png`；三端客户端日志 |
| M04 同地图视野外 Local 未投递对照 | r7 窄范围 PASS：A/B `(402,341)`/`(406,348)` 收到 `M04FAR7A`；C 同图同日志地图标识但位 `(401,378)`、距 A 37 格，未收到 Normal 消息 | `/tmp/qa-m04-nearby-r7-a-after-far-marker.png`、`/tmp/qa-m04-nearby-r7-b-after-far-marker.png`、`/tmp/qa-m04-nearby-r7-c-after-far-marker.png`；三端客户端日志 |
| M04 Shout / 全服喊话等级门 | r8 EXPECTED_REJECT：Lv1 `Admin=False` 提交 `!M04SHOUT8`、`!@M04GLOBAL8`，分别收到 `你需要达到2级才能喊话`、`你需要达到33级才能全服喊话`，无喊话广播 | `/tmp/qa-m04-channels-r8-a-after-shout.png`、`/tmp/qa-m04-channels-r8-a-after-global.png`；客户端日志 |
| M04 跨地图私聊 | r9 PASS：QaDecB 普通步行过门到 `D0002_001`（飞天武术馆），QaDecA（比奇县）与其双向私聊 `M04CROSS9` / `M04CROSS9R` 均按 WhisperIn/Out 到达并在聊天记录窗口显示 | `/tmp/qa-m04-crossmap-r9-b-chatlog.png`、`/tmp/qa-m04-crossmap-r9-a-chatlog.png`；双端客户端日志 |
| M04 邮件发送 | `IN_FIX`：补丁已构建；B 从 QA worktree 重启并到达现代通信窗口，Send→Blocked→Send 页路径可达；收件人未录入、没有 MailSend 或投递，运行时修复未验 | [B 重启与邮件页回归阻塞 r08](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-06-hx90-r01/README.md) / [运行时缺陷 r06](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-05-hx90-r06/README.md) / [修复构建状态 r07](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-05-hx90-r07/README.md) |
| M04 黑名单移除/解除后私聊 | 移除 PASS；恢复 BLOCKED | [黑名单复测 r04](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-04-hx90-r04/README.md) |
| M04 跨地图频道/私聊 | BLOCKED；普通路线尚未完成，异图聊天未开始 | [路线续测 r03](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-05-hx90-r03/README.md) |

## 邮件缺陷修复状态

`GodotClient/Controls/CommunicationDialog.cs` 现将金币输入框保存在 `_gold` 字段；`ShowPage()` 清除旧引用，发送回调和按钮校验读取当前页面控件。这样重建写邮件页后，常驻发送按钮不再捕获已释放的旧输入框。

`dotnet build GodotClient/ZirconClient.csproj`：成功，0 errors、6 warnings。代码提交 `bc34a7e6e8f14f537070b4249d1be5124e50b825`。QaDecB 已由受保护 B 槽从 QA worktree 重启，并以现代 UI 打开通信窗口；仅重启 B，ServerCore 与 A/C 保持运行。普通 UI 页路径可达，但收件人输入框未接收到文本，没有执行发送，故 `MailSend` 修复仍未运行时验证。未读取 pass-B 内容；报告未记录账号标识或密码。

没有公开原始客户端日志或截图。服务端与 A/C 没有重启。
## 本轮阻塞补充（2026-12-06 03:39 JST）

ServerCore 与三个客户端的 CWD、loopback 监听和 7000 连接已复核。`/proc/<pid>/fd` 未显示 `System.db` 或 `Users.db` 文件句柄，实际数据库路径仍无法证明。根据 QA 运行隔离要求，不能在当前运行态继续执行会写入角色状态的邮件、黑名单或跨图用例。M04 继续保持 `IN_PROGRESS`，没有新增 PASS 或 BUG。

## 历史记录

2026-12-03 的运行门、交接及早期 M04 结果保留于[上一版完整记录](https://github.com/iamcheyan/Zircon-Godot/blob/c4bfcff985988b7567324b5fabe22397edf0ac75/goal-list/reports/M04-report.md)；各轮执行摘要见[本地运行日志](run-log-2026-12-03.md)。
## hx90 同实例续测（2026-12-06 16:06 JST）

补齐 QA worktree 的客户端资源链接后，三端地图场景正常渲染。QaDecA 通过普通聊天输入框发送附近频道消息 `QA_CHAT_1606`；QaDecA 自己和 QaDecC 截图均显示带发送者的消息，QaDecB 截图未显示该消息。该结果证明至少 A/C 的正常聊天发送/接收路径可见；B 的未显示尚需结合站位、频道过滤和私聊专门用例判断，不能作为私聊失败结论。未使用 GM 命令，未人工修改数据库。
## hx90 私聊续测（2026-12-06 16:07 JST）

QaDecA 通过普通聊天输入框向 `QaDecB` 发送 `QA_PM_1606`。QaDecA 与 QaDecB 截图均显示该消息及发送方标识；QaDecC 截图未显示该消息，作为未收件对照。A/B 双端私聊发送与接收取得直接画面证据，C 未收到符合私聊可见范围。
QaDecB 随后向 `QaDecA` 回发 `QA_PM_REPLY_1606`。QaDecA 与 QaDecB 均显示回发文本及发送方标识，QaDecC 未显示。A↔B 双向私聊取得直接画面证据，C 的未接收对照保持成立。
## hx90 邮件发送续测（2026-12-06 16:09 JST）

QaDecA 通过普通通信窗口填写 QaDecB 收件人、主题和纯文本正文；截图确认三个字段均有内容，点击发送后 A 客户端日志出现 `MailSend` 入队。发送页未关闭，也没有可见成功/失败提示；B 未出现新未读邮件指示或收件条目，服务端日志未出现对应邮件结果。故本轮仅证明表单与发送包触发，MailSend/投递仍未验收，BUG-002 保持 `IN_FIX`。
## hx90 好友添加路径复测（2026-12-06）

QaDecA/B 通过同一普通 QA ServerCore 打开通信窗口。源码确认好友页“添加好友”按钮第一次点击应创建输入控件、第二次点击应发送 FriendAdd；本轮通过屏幕点击和本机 OCR 未能可靠证明输入控件取得焦点，输入 `QaDecB` 后客户端未出现 `FriendAdd` 包，服务端也没有好友响应。好友添加、好友状态持久化及黑名单路径本轮保持 BLOCKED，不能据此登记功能 BUG。
## hx90 legacy 邮箱/写邮件窗口入口（2026-12-08）

QaDecA 普通 legacy UI 按 `,` 打开「通信」窗口，再按 `,` 关闭并恢复世界/HUD。裸按 `.` 打开同一窗口的「写邮件」页，可见收件人、主题、正文、附件和发送控件；再次按 `.` 关闭并恢复世界/HUD。两个入口开关子项 PASS。未进入收件箱页签、未填写字段、未点击发送；邮件收取、发送与投递状态不在本轮结论内。

证据：`/tmp/qa-r78-a-mail-before.png`、`/tmp/qa-r78-a-mailbox-open.png`、`/tmp/qa-r78-a-mailbox-closed.png`、`/tmp/qa-r78-a-mailsend-open.png`、`/tmp/qa-r78-a-mailsend-closed.png`；`GodotClient/Controls/KeyBindManager.cs:130-131`、`GameScene.cs:2391-2397`。ServerCore `2848537`、QaDecA `2853322`；仅 loopback `127.0.0.1:7000/3000`，结束后端口已释放，无 QA 客户端残留。
## hx90 legacy 收件箱页签点击未证实（2026-12-08）

QaDecA 通信窗打开后，首个尝试点位未改变页签；按截图估算的「收件箱」中心再次点击后，截图显示地图 NPC 商店菜单而非收件箱，随后以 Escape 关闭。客户端日志仅有登录时 `MailList` 入队，没有 `MailOpened`、`MailDelete` 或 `MailGetItem`。收件箱页签未验收；未打开邮件、领取附件或删除，不判功能 BUG。此次事件说明点击坐标未可靠命中窗口控件，后续需先解决 legacy UI 屏幕坐标映射证据再测。

证据：`/tmp/qa-r80-a-mail-friends.png`、`/tmp/qa-r80-a-mail-inbox-correct.png`、`/tmp/qa-r80-a-after-escape.png`；`GodotClient/Controls/CommunicationDialog.cs:65-75,234-245`。ServerCore `2891909`、QaDecA `2892023`；结束后端口已释放，无 QA 客户端残留。
## hx90 legacy Ctrl+F 屏蔽页入口未证实（2026-12-08）

QaDecA 普通 legacy UI 按 `Ctrl+F` 后出现覆盖层，但截图文字识别两次均将标题辨认为「行会」，无法确认是屏蔽页或掉落过滤窗口；客户端日志没有 `FilterDrop`、`BlockList` 或对应窗口切换记录。再次按 `Ctrl+F` 后覆盖层消失，世界/HUD 恢复。未点击覆盖层控件、未添加/删除屏蔽对象；屏蔽入口仍 BLOCKED，不判键位或功能 BUG。

证据：`/tmp/qa-r81-a-block-before.png`、`/tmp/qa-r81-a-block-open.png`、`/tmp/qa-r81-a-block-closed.png`；`GodotClient/Controls/KeyBindManager.cs:121,132`、`GodotClient/Scripts/GameScene.cs:2310-2313,2331-2334`。ServerCore `2966339`、QaDecA `2966474`；结束后端口释放，无 QA 客户端残留。
## hx90 现代 UI 好友入口复测未形成可归因事件（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore 上同时登录普通 QaDecA 与 QaDecB；客户端日志确认两端 `StartGame=Success`，位置分别为 `(311,297)` 与 `(456,397)`。向 QaDecA 发送通信窗口绑定的普通逗号键，截图仍为世界/HUD，没有通信窗口、好友页或添加按钮；A/B 客户端日志只有登录阶段 `MailList`，没有 `FriendAdd`，服务端也没有好友响应。

本轮按键期间 X server 报 `XGetInputFocus returned the focused window of 1`，且窗口管理器拒绝激活窗口，因此不能证明逗号进入客户端输入分发；不把本轮记为好友功能失败、PASS、EXPECTED_REJECT 或 BUG。未执行第二次添加点击，未改变好友/黑名单状态。System.db hash 保持 `511595c3…dda865`；Users.db 结束为 `c3209ed4…4ecfc0`，属于一次性隔离副本登录写入。ServerCore、两客户端和 17000/17001 已停止。

结论：现代 UI 好友添加入口仍未验收，M04 好友、黑名单、跨图及状态持久化继续阻塞。证据：`/tmp/qa-m04-friend-modern-open.png`、`client-m04-friend-live-A.log`、`client-m04-friend-live-B.log`、`server-m04-friend-live.log`。
## hx90 独立 Xvfb 现代好友窗口复测（2026-12-09）

在独立 `Xvfb :104` 会话中重新运行同一 loopback ServerCore 与 QaDecA/B 普通客户端，排除了物理 X server 的焦点异常。A 按通信绑定的逗号键后，截图直接显示现代“通信”窗口和“好友”页；正确点击“添加好友”按钮后，截图显示好友名输入框，证明窗口入口和第一步控件创建可达。

随后尝试在输入框填写 `QaDecB` 并提交，但截图显示文本未进入目标输入框，操作落入自动药水/其它覆盖窗口；A/B/ServerCore 日志没有 `FriendAdd`、`FriendUpdate` 或好友系统提示。未改变好友或黑名单状态，未登记好友添加 PASS、EXPECTED_REJECT 或 BUG。System.db hash 保持 `511595c3…dda865`；Users.db 为隔离副本登录写入，结束为 `e78bebd2…9e14deb8`。ServerCore、A/B、Xvfb 和 17000/17001 均已停止。

结论：现代通信/好友窗口入口与添加控件创建记为窄范围直接证据；好友名输入、提交、好友状态持久化仍 BLOCKED，M04 总计不变。证据：`/tmp/qa-m04-friend-x-open.png`、`/tmp/qa-m04-friend-x-add-correct.png`、`/tmp/qa-m04-friend-x-typed2.png`、`client-m04-friend-x-A.log`、`client-m04-friend-x-B.log`、`server-m04-friend-xvfb.log`。
## hx90 独立 Xvfb 源码几何坐标复测仍无稳定输入证据（2026-12-09）

使用新的 `Xvfb :105`、同一隔离 ServerCore 与 QaDecA/B 普通客户端。两端 `StartGame=Success`，A/B 位置仍为 `(311,297)` / `(456,397)`；按下 A 的逗号后本轮截图仍为世界/HUD，客户端日志只有登录阶段 `MailList`，没有通信窗事件、`FriendAdd` 或好友回执。该轮没有第二次写状态操作，Users.db 仅为隔离登录写入（结束 `1b57ec93…1b013a1`），System.db 仍 `511595c3…dda865`。

本轮 Xvfb 无物理焦点报错，但同一按键路径与上一轮结果不稳定；不能把没有窗口归因到产品或输入工具。ServerCore、A/B、Xvfb 和 17000/17001 已清理。M04 计数不变；好友名输入、提交和持久化继续 BLOCKED。证据：`/tmp/qa-m04-friend-exact-open.png`、`client-m04-friend-exact-A.log`、`client-m04-friend-exact-B.log`、`server-m04-friend-exact.log`。
## hx90 QaDecA→QaDecB 普通 UI 邮件投递复测未形成邮件窗口输入（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore `127.0.0.1:17000/17001`，用独立 `Xvfb :112/:113` 登录普通 QaDecA/B；两端均 `StartGame=Success`，位置分别约 `(312,297)`、`(456,397)`，登录阶段收到 `MailList`。A 按当前绑定句号尝试打开写邮件页，截图和日志实际落入魔法/自动药水等其它 legacy 覆盖窗口；关闭后再次按句号仍未出现通信/写邮件页。因没有可靠表单控件，未填写收件人、主题、正文，未点击发送；客户端/服务端没有 `MailSend` 或 `MailNew`，未改变邮件、金币、物品或数据库状态。

结论：本轮只证明两普通账号登录和邮件列表初始化，邮件窗口键位/输入分发仍不可归因；M04 纯文本投递、收件箱阅读、附件/金币和离线邮件继续 `BLOCKED`，不判 BUG。System.db 保持 `511595c3…dda865`；Users.db 为一次性副本登录写入 `2771d2eb…b59a18`；ServerCore、客户端、Xvfb 和 17000/17001 已清理。证据：`/tmp/qa-m04-mail-r1-A-send-open.png`、`/tmp/qa-m04-mail-r1-period-retry.png`、`client-m04-mail-r1-A.log`、`client-m04-mail-r1-B.log`、`server-m04-mail-r1.log`。
## hx90 专用隔离副本现代写邮件表单提交边界复核 r2（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，以普通 `QaDecA`/`QaDecB`（均 `Admin=False`）、现代 `--zircon-ui`、独立 `Xvfb :160/:161` 和独立 `XDG_DATA_HOME` 登录。两端 `StartGame=Success`，位置约 `(316,299)`、`(448,408)`；ServerCore CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，`strace` 直接记录隔离 `Database/System.db`/`Database/Users.db`。

QaDecA 普通按逗号打开通信窗，点击“写邮件”页。经过窗口几何校准，截图确认收件人 `QaDecB`、主题 `QA_SUBJECT_R2`、正文 `QA_PLAIN_MAIL_R2`，金币为 0、无附件；写信页、字段输入和普通表单路径可达。多次普通提交尝试（按钮坐标、键盘 Tab/Enter 和屏幕绝对发送点）均未在客户端形成 `MailSend`，表单保持打开/字段未清空；QaDecB 没有通知或新收件条目，服务端没有邮件处理结果。日志只有登录阶段 `MailList`，无 `MailSend`、`MailNew`、`MailOpened` 或资产事件。

结论：本轮仅增加现代写邮件表单及正确收件人/正文字段的窄范围直接证据；纯文本发送、收件箱阅读、附件/金币、离线邮件和 BUG-002 运行时验证继续 `BLOCKED`。未把提交未形成请求判为服务端拒绝或客户端 BUG；未使用 GM、协议注入或人工改库。结束 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` SHA-256 为 `d7221be84990b5882c0e7e81d8e960a8472a646ededcf4f8d98958537e40b809`；服务、客户端、Xvfb 和目标端口已清理。

证据：`/tmp/qa-m04-mail-r2-screens/a-communication-open.png`、`a-mail-compose.png`、`a-mail-filled-corrected.png`、`a-mail-before-key-send.png`、`a-after-key-send.png`、`a-after-absolute-send.png`、`b-after-key-send.png`、`/tmp/qa-m04-mail-r2-a-events.txt`、`b-events.txt`、`/tmp/qa-m04-mail-r2-run.txt`、`/tmp/qa-m04-mail-r2-server.strace`、`server.log`、两客户端日志。
## hx90 专用隔离副本现代聊天历史入口边界复核 r1（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，以普通 `QaDecA`（`Admin=False`）、现代 `--zircon-ui`、`Xvfb :163` 和独立 `XDG_DATA_HOME=/tmp/qa-m04-chat-recall-r1-data` 登录。ServerCore CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，`strace` 直接记录隔离 `Database/System.db` 与 `Database/Users.db`；`StartGame=Success`，角色 `(316,299)`。

源码确认 `ChatTextBox` 在发送后记录本地历史，上键回填最新文本、下键恢复草稿、Escape 清空并释放焦点。运行态初始黑帧等待后恢复世界，但普通按 Enter 未显示输入条，普通按现代绑定裸 `R` 也没有显示可归因聊天窗口或输入框；客户端日志没有 `ChatInput submit`、`SendChat` 或测试标记。故本轮没有发送 marker，也没有执行上键回填或 Escape 取消，避免把不可见控件操作误记为聊天 PASS。

结论：M04 聊天历史召回仍 `BLOCKED`，不新增 PASS、EXPECTED_REJECT 或 BUG；私聊既有证据保持有效，邮件/好友等边界不外推。未修改社交状态、资产或数据库。结束 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` SHA-256 为 `a2259c5a832865cbd97bb6706dfa67a12d2aacfcce889936d507bec3310181a8`；服务、客户端、Xvfb 与目标端口已清理。

证据：`/tmp/qa-m04-chat-recall-r1-screens/world.png`、`world-stable.png`、`chat-focused.png`、`chat-open.png`、`/tmp/qa-m04-chat-recall-r1-events.txt`、`/tmp/qa-m04-chat-recall-r1-run.txt`、`/tmp/qa-m04-chat-recall-r1-server.strace`、`server.log`、`client-m04-chat-recall-r1.log`。
## hx90 QaDecA/QaDecB 附近频道复核前置未满足 r1（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，`strace` 直接记录隔离 `Database/System.db` 和 `Database/Users.db`。普通 QaDecA 与 QaDecB 使用默认 legacy EI UI、独立 `Xvfb :174/:175`、各自独立 `XDG_DATA_HOME` 登录；两端 `StartGame=Success`，分别在地图 1 到达 `(318,302)`、`(447,403)`。隔离与 canonical `System.db` hash 均为 `511595c3…dda865`。

两张基线截图显示两端分别处于不同世界画面；HUD 坐标差为 `(129,101)`，Chebyshev 距离 129 格。该距离不满足附近消息接收验证的近距前置，因此没有发送唯一标记、没有操作聊天输入控件，不根据收件端无消息作频道失败结论。两客户端日志仅记录普通登录、`StartGame` 与登录公告，没有本轮 `SendChat` 或测试标记；结束时一次性 `Users.db` hash 为 `a03588eb…4a7526`，无消息发送或社交状态修改。

结论：本轮只补充 M04 附近频道用例的双端登录/位置前置；附近消息收发继续 `BLOCKED`，不新增 PASS、EXPECTED_REJECT 或 BUG。服务、双客户端、Xvfb 和 `17000/17001` 均已清理。

证据：`/tmp/qa-m04-nearby-r1-a-world.png`、`/tmp/qa-m04-nearby-r1-b-world.png`、`/tmp/qa-m04-nearby-r1-server.strace`、`/tmp/qa-m04-nearby-r1-a-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m04-nearby-r1-b-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m04-nearby-r1-db-hashes.txt`。
## hx90 QaDecB 普通步行缩短附近频道距离仍未到同屏范围 r2（2026-12-10）

在同一隔离副本启动唯一 loopback ServerCore，以普通 QaDecA/QaDecB、独立 `Xvfb :176/:177` 和独立 `XDG_DATA_HOME` 登录；两端 `StartGame=Success`。初始 HUD 坐标为 QaDecA `(318,302)`、QaDecB `(447,403)`，相距 129 格。ServerCore CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，`strace` 直接记录隔离 `Database/System.db`/`Database/Users.db`。

只对 QaDecB 使用普通窗口方向键做分段左/上移动。点击节拍较快的一段后截图 HUD 为 `(446,398)`；后续慢节拍左移/上移段分别记录约 `(445,398)`、`(445,386)`、`(433,368)`、`(430,368)`、`(430,366)`。客户端日志出现多组 `UserLocation`、`DataObjectLocation`、`ObjectMove`，截图显示 QaDecB 有位移；但终点与 QaDecA `(318,302)` 仍相距 112 格，双方未进入同屏/可视范围。没有打开聊天输入或发送标记。

结论：本轮证明普通方向键可以产生部分移动回包，但尚未满足附近频道收件验证的距离前置；附近频道收发继续 `BLOCKED`，不新增 PASS、EXPECTED_REJECT 或 BUG，也不将未发送消息判为频道失败。System.db hash 保持 `511595c3…dda865`，Users.db 结束为 `a6894812…baf44b`；服务、双客户端、Xvfb 与目标端口已清理。

证据：`/tmp/qa-m04-range-r1-a-before.png`、`/tmp/qa-m04-range-r1-b-before.png`、`/tmp/qa-m04-range-r1-b-left10-up10.png`、`/tmp/qa-m04-range-r1-b-left16-slow.png`、`/tmp/qa-m04-range-r1-b-up12-slow.png`、`/tmp/qa-m04-range-r1-b-up12-left12.png`、`/tmp/qa-m04-range-r1-b-west20.png`、`/tmp/qa-m04-range-r1-b-north20.png`、`/tmp/qa-m04-range-r1-server.strace`、`/tmp/qa-m04-range-r1-a-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m04-range-r1-b-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m04-range-r1-db-hashes.txt`。
## hx90 QaDecA/QaDecB 独立地图路线复测：无窗口管理器导致普通键盘输入未归因 r3（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`；普通 QaDecA/QaDecB 使用默认 legacy EI UI、独立 `Xvfb :180/:181` 与独立 `XDG_DATA_HOME=/tmp/qa-m04-route-r3-{a,b}-data` 登录，双端 `StartGame=Success`。strace 直接记录隔离 `Database/System.db` 与 `Database/Users.db`；canonical/隔离 `System.db` hash 保持 `511595c3…dda865`。

独立读取实际 `/tmp/zircon-m00-isolated.VguFtc/Map/0.map`（`800×800`、14-byte cell stride）并按普通四方向可站判据 BFS。双端本轮实际位置为 QaDecA `(318,302)`、QaDecB `(428,400)`；从 B 到 A 附近 `(322,306)` 的路线为 202 步，起点/终点均可站，路线文件为 `/tmp/qa-m04-route-r3.txt` 与 `/tmp/qa-m04-route-r3-keys.txt`。未使用 GM、自动寻路、协议注入或人工改库。

路线执行仅向 QaDecB 窗口投递普通 `Left/Up/Right` 方向键，并每 20 步保存截图。Xvfb 根窗口没有窗口管理器（无 `_NET_SUPPORTING_WM_CHECK`，Godot 窗口无 `WM_STATE`）；`xdotool windowactivate` 明确报告 `_NET_ACTIVE_WINDOW` 不受支持，直接 `key --window` 也未产生可归因的玩家位置事件。基线截图 HUD 为 `比奇县 [428,400]`，第 200 步截图仍为 `比奇县 [428,400]`，没有 NPC 对话窗口；周期性的 `DataObjectLocation/ObjectMove` 不能证明玩家移动。正常 `Alt+Q` 同样无法在该无窗口管理器环境中形成可归因退出，随后停止并清理服务。

结论：本轮只证明路线拓扑可计算、双端普通登录与资源加载正常；普通键盘输入焦点门未满足，未进入同屏范围，也未发送聊天 marker。M04 附近频道继续 `BLOCKED`，不新增 PASS、EXPECTED_REJECT 或 BUG；不把 Xvfb 窗口管理器限制归因于产品移动/聊天功能。证据：`/tmp/qa-m04-route-r3.txt`、`/tmp/qa-m04-route-r3-keys.txt`、`/tmp/qa-m04-route-r3-screens/a-before.png`、`b-before.png`、`b-step-200.png`、`/tmp/qa-m04-route-r3-server.strace`、`/tmp/qa-m04-route-r3-a-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m04-route-r3-b-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m04-route-r3-db-hashes.txt`。
## hx90 QaDecB 普通鼠标移动输入边界复测 r1（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`；普通 QaDecB 使用默认 legacy UI、独立 `Xvfb :182` 和 `XDG_DATA_HOME=/tmp/qa-m04-mouse-r1-data` 登录。strace 直接记录隔离 `Database/System.db` 与 `Database/Users.db`，客户端 `StartGame=Success`，实际进入位置 `(428,399)`，收到金氏 `ObjectNPC ObjectID=43 Cell=(446,405)`，地图首帧资源缺失为 0。

使用普通鼠标在游戏窗口世界空地 `(350,220)` 单击一次，保存基线与点击后截图。点击后 HUD 仍显示 `比奇岛 [428,399]`，没有 NPC 对话窗口；客户端没有 `NPCLegacy`、`NPCResponse` 或可归因玩家位置事件，日志中的 `DataObjectLocation/ObjectMove` 只作周期网络事件，不作为移动结论。未打开聊天、未发送附近 marker、未使用自动寻路/GM/协议注入/人工改库。

结论：本轮普通鼠标点击未形成可归因移动，因此没有进入 QaDecA 附近范围，也没有执行附近频道收发；M04 附近频道继续 `BLOCKED`，不新增 PASS、EXPECTED_REJECT 或 BUG。结束后 ServerCore、Godot、Xvfb 与 `17000/17001` 均清理。证据：`/tmp/qa-m04-mouse-r1-screens/b-before.png`、`/tmp/qa-m04-mouse-r1-screens/b-click-350-220.png`、`/tmp/qa-m04-mouse-r1-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m04-mouse-r1-server.strace`、`/tmp/qa-m04-mouse-r1-db-hashes.txt`。
## hx90 QaDecA/B 普通方向键焦点复核：视口位移可见但附近距离前置未达 r4（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`；普通 QaDecA/QaDecB `Admin=False`，默认 legacy UI，独立 `Xvfb :187/:188`、独立 `XDG_DATA_HOME` 登录，两端 `StartGame=Success`。客户端资源来自隔离 `client-root/Data/System.db`，缺失贴图计数为 0；strace 记录隔离 System.db/Users.db。

本轮确认在无窗口管理器的 Xvfb 中，普通 `xdotool windowfocus` 后快捷键 `A` 可打开 QaDecB 自动药水窗口；关闭后普通方向键可作用于游戏。以服务器首帧 QaDecA `(318,302)`、QaDecB `(428,399)` 为基线，普通方向键分段输入期间保存 `b-step-50.png`；与 `b-before.png` 并排比较，地图静态地形标记相对视口明显移动，证明世界视口发生位移。沿途曾看到普通 NPC 古井 `ObjectID=46 Cell=(408,377)`，可确认角色已离开最初视野位置。HUD 坐标文本贴近 800×600 窗口下缘，截图识读对 3/8、3/9 数字产生歧义；事件日志不输出每次 `UserLocation` 坐标，因此本轮不能据此证明 QaDecB 已进入 QaDecA `(318,302)` 附近范围。

本轮没有满足近距频道收件前置，未打开聊天输入、未发送 marker；M04 附近频道继续 `BLOCKED`，不新增 PASS/EXPECTED_REJECT/BUG。QaDecA 通过普通 `Alt+Q`/YES 退出，监督进程退出码 0；QaDecB 打开退出确认后，普通鼠标点击未能关闭，最后由监督器停止。ServerCore、双客户端、Xvfb 与 `17000/17001` 均清理；System.db hash 保持 `511595c3…dda865`。证据：`/tmp/qa-m04-focus-r1-screens/a-before.png`、`b-before.png`、`b-step-50.png`、`b-before-vs-step-50.png`、`b-exit-final.png`、双端 `godot.log`、`/tmp/qa-m04-focus-r1-server.strace`、`/tmp/qa-m04-focus-r1-db-hashes.txt`。
## hx90 专用隔离副本同屏附近频道复核 r6（2026-12-10）

本轮新建 `/tmp/zircon-m04-nearby-r6`，独立复制一次性 `System.db`/`Users.db`，静态地图和配置只读链接。首次以旧目录中的绝对路径启动 ServerCore 后，`strace` 发现其实际从旧 base directory 打开数据库；在启动任何客户端前立即停止，旧目录和新目录数据库 hash 均未变化。随后将运行 DLL/deps/runtimeconfig 复制到新目录并由该目录执行 `dotnet ServerCore.dll`；进程 CWD 为 `/tmp/zircon-m04-nearby-r6`，strace 确认实际打开本轮新目录的 `Database/System.db` 与 `Database/Users.db`。唯一服务只监听 `127.0.0.1:17000/17001`。

普通 QaDecA/B/C 分别使用独立 `Xvfb :196/:197/:198`、独立 `XDG_DATA_HOME` 和默认 legacy EI UI 登录。服务端三账号均 `Admin=False`，三端 `StartGame=Success`，均在地图 1；首帧位置 A `(402,341)`、B `(406,348)`、C `(400,346)`，`missingLibraries=0`、`missingTextures=0`、`emptyImageEntries=0`。三端同处近距区域，基线截图保留。

QaDecA 普通按 Enter 打开聊天输入框；底部放大截图确认黑色输入条和输入焦点。输入 `M04NEAR6A` 后再次核对完整文本，再普通按 Enter 提交。A 日志记录 `[ChatInput] submit ... textLength=9` 并本地收到 `LegacyChat receive type=Normal textLength=17`；B、C 均收到相同类型/长度的 Normal 消息。B/C 提交后的 HUD 截图均显示发送者标签及 `M04NEAR6A`。这是默认 Local/附近频道在三端同屏条件下的一条单向消息窄范围 `PASS`；未测试视野外/跨图接收、区域/世界频道、私聊、邮件或其它社交状态，不外推为 M04 全项通过。

QaDecA/B/C 均通过普通 Alt+Q 与确认框 YES 退出，监督进程退出码均为 0。随后唯一 ServerCore 与三套 Xvfb 停止；7000/3000/13000/17000/17001/17262/13262 均无监听。运行后 `System.db` SHA-256 仍为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`；本轮一次性 `Users.db` SHA-256 为 `1e584ac4d8a4b6d15c69331e490f937764c5b1c896f81417219b53dbddaf2e2e`。M04 总体仍 `IN_PROGRESS`，其它邮件/好友/黑名单/跨图/频道边界未验收；不登记 BUG。

证据：`/tmp/qa-m04-nearby-r6-run.txt`、`/tmp/qa-m04-nearby-r6-server-r2.strace`、`/tmp/qa-m04-nearby-r6-server.log`、`/tmp/qa-m04-nearby-r6-client-A.log`、`/tmp/qa-m04-nearby-r6-client-B.log`、`/tmp/qa-m04-nearby-r6-client-C.log`、`/tmp/qa-m04-nearby-r6-hashes.txt`；截图 `/tmp/qa-m04-nearby-r6-a-before.png`、`/tmp/qa-m04-nearby-r6-b-before.png`、`/tmp/qa-m04-nearby-r6-c-before.png`、`/tmp/qa-m04-nearby-r6-a-chat-typed-final.png`、`/tmp/qa-m04-nearby-r6-a-after-marker.png`、`/tmp/qa-m04-nearby-r6-b-after-marker.png`、`/tmp/qa-m04-nearby-r6-c-after-marker.png`.
## hx90 同地图视野外 Local 频道未投递对照 r7（2026-12-10）

新建 `/tmp/zircon-m04-nearby-r7`，独立复制一次性 `System.db`/`Users.db` 并把运行 DLL/deps/runtimeconfig 放在该目录，由该目录执行 `dotnet ServerCore.dll`。进程 CWD 为 `/tmp/zircon-m04-nearby-r7`，`strace` 确认实际打开本目录 `Database/System.db` 与 `Database/Users.db`，唯一服务只监听 `127.0.0.1:17000/17001`；启动前 `System.db` 为 `511595c3…dda865`。

普通 QaDecA/B/C 使用独立 `Xvfb :199/:200/:201`、独立 `XDG_DATA_HOME` 和默认 legacy EI UI 登录；服务端三账号 `Admin=False`，三端 `StartGame=Success`。三端客户端日志进入地图标识均为 `地图: 1`、HUD 均为 `比奇县`；首帧位置 A `(402,341)`、B `(406,348)`、C `(400,346)`，贴图缺失均 0。C 全程无 `MapChanged`。

只用普通方向键按独立 `0.map` 四向 BFS 分段移动 QaDecC，绕过卫士/商人/怪物格；每段截图放大读取 HUD，最终 C 位于 `(401,378)`，地图名仍为 `比奇县`（同一地图），与 A 的 Chebyshev 距离 37 格，远超该视口 `range=(12,15)`；全程未见 `MapChanged`、受击或对话。

QaDecA 用普通 Enter 打开聊天输入框，输入并核对 `M04FAR7A` 后提交。A 日志 `[ChatInput] submit textLength=8`，A 与 B 各收到一条 `LegacyChat receive type=Normal textLength=16`；A/B 聊天 HUD 均显示 `QaDecA M04FAR7A`。C 在同地图期间没有新增 `LegacyChat receive`，C 聊天 HUD 该帧无新消息；C 日志只有此前两条 `Hint`。这构成“同地图但视野外不投递 Local 消息”的负向对照窄 PASS，与 r6 同屏投递共同支持默认 Local 频道按附近范围分发。

三端均用普通 Alt+Q 与确认框 YES 退出，监督进程退出码均为 0；随后唯一 ServerCore 和三套 Xvfb 停止，7000/3000/13000/17000/17001/17262/13262 无监听。运行后 `System.db` 仍为 `511595c3…dda865`，一次性 `Users.db` 为 `b9981920…9bb5b3d`。M04 总体仍 `IN_PROGRESS`；区域/世界频道、跨图投递、聊天历史与邮件/好友/黑名单持久化未验收，不登记 BUG。

证据：`/tmp/qa-m04-nearby-r7-run.txt`、`/tmp/qa-m04-nearby-r7-server.strace`、`/tmp/qa-m04-nearby-r7-server.log`、`/tmp/qa-m04-nearby-r7-client-A.log`、`/tmp/qa-m04-nearby-r7-client-B.log`、`/tmp/qa-m04-nearby-r7-client-C.log`、`/tmp/qa-m04-nearby-r7-hashes.txt`；截图 `/tmp/qa-m04-nearby-r7-a-before.png`、`/tmp/qa-m04-nearby-r7-b-before.png`、`/tmp/qa-m04-nearby-r7-c-before.png`、`/tmp/qa-m04-nearby-r7-c-step-10.png`、`/tmp/qa-m04-nearby-r7-c-step-20.png`、`/tmp/qa-m04-nearby-r7-c-step-30.png`、`/tmp/qa-m04-nearby-r7-c-step-40.png`、`/tmp/qa-m04-nearby-r7-c-out-of-view.png`、`/tmp/qa-m04-nearby-r7-a-chat-typed.png`、`/tmp/qa-m04-nearby-r7-a-after-far-marker.png`、`/tmp/qa-m04-nearby-r7-b-after-far-marker.png`、`/tmp/qa-m04-nearby-r7-c-after-far-marker.png`.
## hx90 Shout / 全服喊话等级门复核 r8（2026-12-10）

新建 `/tmp/zircon-m04-channels-r8`，独立复制一次性 `System.db`/`Users.db` 并把运行 DLL 放在该目录；服务由该目录执行 `dotnet ServerCore.dll`，`strace` 确认实际打开本目录 `Database/System.db`/`Database/Users.db`，仅监听 `127.0.0.1:17000/17001`。普通 QaDecA（`Admin=False`，客户端日志 `LEVEL=1`）以独立 `Xvfb :202`、独立 `XDG_DATA_HOME`、默认 legacy EI UI 登录，`StartGame=Success`，位置 `(402,341)`。

通过普通 Enter 打开聊天输入框，分别输入并提交 `!M04SHOUT8` 与 `!@M04GLOBAL8`。两次均出现 `[ChatInput] submit`（textLength 10 与 12），随后各收到一条 `LegacyChat receive type=System`（textLength 11 与 14）；聊天 HUD 截图分别为 `你需要达到2级才能喊话` 与 `你需要达到33级才能全服喊话`，没有出现任何喊话/全服消息文本。服务端 `Chat()` 在广播前按等级返回，因此本轮不产生 Shout/Global 投递，属于按规则 `EXPECTED_REJECT`。

结论：M04 区域喊话（Shout ≥2 级）与全服喊话（≥33 级）的等级门按配置生效，新增 `EXPECTED_REJECT` 2；等级满足时的实际区域/全服投递范围、喊话冷却提示仍 `BLOCKED`，需更高等级普通角色或合法成长路径。未使用 GM、协议注入或人工改库。客户端经普通 Alt+Q/YES 退出（退出码 0）；服务与 Xvfb 停止，目标端口无监听；`System.db` 仍为 `511595c3…dda865`，一次性 `Users.db` 为 `b9981920…9bb5b3d`。

证据：`/tmp/qa-m04-channels-r8-run.txt`、`/tmp/qa-m04-channels-r8-server.strace`、`/tmp/qa-m04-channels-r8-server.log`、`/tmp/qa-m04-channels-r8-client-A.log`、`/tmp/qa-m04-channels-r8-hashes.txt`；截图 `/tmp/qa-m04-channels-r8-a-world.png`、`/tmp/qa-m04-channels-r8-a-shout-typed.png`、`/tmp/qa-m04-channels-r8-a-after-shout.png`、`/tmp/qa-m04-channels-r8-a-global-typed.png`、`/tmp/qa-m04-channels-r8-a-after-global.png`.
## hx90 跨地图私聊复核 r9（2026-12-10）

新建 `/tmp/zircon-m04-crossmap-r9`（独立一次性 `System.db`/`Users.db`，运行 DLL 放在该目录）；服务由该目录执行，`strace` 确认打开本目录数据库，仅监听 `127.0.0.1:17000/17001`。QaDecA 与 QaDecB 以独立 `Xvfb :203/:204`、独立 `XDG_DATA_HOME`、默认 legacy EI UI 登录，均 `Admin=False`、`StartGame=Success`。

只用普通方向键按独立 `0.map` 四向 BFS 分段把 QaDecB 从 `(406,348)` 走到地图 0 的 `Teleport Source` `(446,434)`；客户端记录 `MapChanged`、`MapIndex=1126`、加载 `D0002_001 (飞天武术馆)`，HUD 变为 `飞天武馆 [11,15]`。QaDecA 留在比奇县。

QaDecA 用普通聊天输入提交 `/QaDecB M04CROSS9`：A 收到 `WhisperOut`（textLength 17），B 收到 `WhisperIn`（textLength 19）。B 在聊天记录窗口可见 `QaDecA> M04CROSS9`，并以 `/QaDecA M04CROSS9R` 回复：B 收到 `WhisperOut`（18），A 收到 `WhisperIn`（20）。A 的聊天记录窗口显示 `/QaDecB M04CROSS9` 与 `QaDecB> M04CROSS9R`。结论：分处比奇县与 `D0002_001` 的两名普通角色跨地图私聊双向可达，记窄范围 `PASS`；离线私聊、屏蔽规则与其它地图组合未验收。

双端均通过普通 Alt+Q/YES 退出（退出码 0）；A 首次退出时聊天记录窗仍打开，`Alt+Q` 未弹出确认，先 Escape 关闭窗口后再次 `Alt+Q` 才出现确认框，按截图坐标点击 YES 关闭。该交互顺序记入运行边界。服务与两套 Xvfb 停止，目标端口无监听；`System.db` 仍为 `511595c3…dda865`，一次性 `Users.db` 为 `e9484e28…14638c`。

证据：`/tmp/qa-m04-crossmap-r9-run.txt`、`/tmp/qa-m04-crossmap-r9-server.strace`、`/tmp/qa-m04-crossmap-r9-server.log`、`/tmp/qa-m04-crossmap-r9-client-A.log`、`/tmp/qa-m04-crossmap-r9-client-B.log`、`/tmp/qa-m04-crossmap-r9-hashes.txt`；截图 `/tmp/qa-m04-crossmap-r9-b-before.png`、`b-step-40.png`、`b-step-80.png`、`b-on-new-map.png`、`b-pm-received.png`、`b-chatlog.png`、`a-pm-typed.png`、`a-after-pm.png`、`a-chatlog.png`、`a-exit-confirm2.png`.
## hx90 legacy 好友添加/移除与跨重登持久化 r21（2026-12-10）

用 `/tmp/zircon-m04-friend-r21`（`System.db` canonical、`Users.db` 取自 r20 快照）启动唯一 loopback ServerCore；运行 DLL 位于该目录，`strace` 记录本目录数据库、仅监听 `127.0.0.1:17000/17001`。普通 QaDecA 以默认 legacy EI UI、`Xvfb :229`、独立 `XDG_DATA_HOME` 登录，位置 `(402,344)`。

普通 `,` 打开“通信”窗口，默认好友页显示“当前暂无好友”。按源码，`添加好友` 第一次点击创建输入框并取得焦点，第二次点击才提交；首次点击后键入 `QaDecB`（文本出现在好友页顶部输入区），再点击“添加好友”提交：客户端收到 `S.FriendAdd`，好友列表出现 `QaDecB [离线]`。`Enter` 不会提交（源码未绑定 TextSubmitted），作为 UI 边界记录，不判缺陷。

正常 Alt+Q 退出后以同一 `XDG_DATA_HOME` 重新登录，好友列表仍显示 `QaDecB [离线]`，说明好友关系由服务端持久化并随登录下发。随后选中该行并点击“删除好友”：客户端收到 `S.FriendRemove`，列表变为“当前暂无好友”；再次正常退出并重登后列表仍为空，移除同样持久化。

结论：M04 legacy 好友添加、列表显示、好友移除以及两者跨客户端重登的持久化取得直接证据，记两项窄范围 `PASS`。仍 `BLOCKED`：好友在线/下线状态实时变化、好友私聊开关、黑名单拦截与解除、跨图好友状态、邮件投递（BUG-002）与聊天历史。未使用 GM、协议注入或人工改库；`System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 为 `3aa1552e…e58f04150`；服务、客户端、Xvfb 与目标端口清理，三次登录均退出码 0。

证据：`/tmp/qa-m04-friend-r21-a-comm.png`、`/tmp/qa-m04-friend-r21-a-typed.png`、`/tmp/qa-m04-friend-r21-a-after-submit.png`、`/tmp/qa-m04-friend-r21-a-relog-friends.png`、`/tmp/qa-m04-friend-r21-a-after-remove.png`、`/tmp/qa-m04-friend-r21-a-remove-persist.png`、`/tmp/qa-m04-friend-r21-client-A3.log`、`/tmp/qa-m04-friend-r21-server.strace`、`/tmp/qa-m04-friend-r21-hashes.txt`.

## hx90 黑名单添加路径与解除后私聊复测尝试 r26（2026-12-10）

用 `/tmp/zircon-m04-block-r26`（`System.db` canonical、`Users.db` 取自 r21 快照）启动唯一 loopback ServerCore；普通 `QaDecA`/`QaDecB`、legacy EI UI、`Xvfb :242/:243`，`strace` 记录本目录数据库、仅监听 `127.0.0.1:17000/17001`。两端 `StartGame=Success`，位置 `(402,344)`/`(402,345)`。

`QaDecA` 普通 `,` 打开“通信”，页签行为 `好友 | 收件箱 | 写邮件 | 屏蔽`（屏幕 y≈130，屏蔽 x≈456）。进入屏蔽页（`pageBackground=204` 形态：标题“屏蔽列表”、按钮“添加屏蔽/删除屏蔽”）后点击“添加屏蔽”（约 `(345,194)`）创建输入框，键入 `QaDecB` 后**按 Enter 提交**（源码 `_blockAdd` 只绑定 `TextSubmitted`，与好友页的二次点击不同），客户端收到 `S.BlockAdd`，说明普通 UI 黑名单添加路径可达。

解除屏蔽后的私聊恢复未能验证：`QaDecB` 用聊天框输入 `/QaDecA M04BLOCK26` 时，`xdotool` 文本注入再次出现字符错位（`Wqnf1,ock28`、`[Help] DOCK26` 等），无法形成有效接收者/正文，A 端 `WhisperIn` 与服务端私聊事件均为 0；因此本轮不记 PASS，也不判屏蔽缺陷。退出阶段 `QaDecB` 的 `Alt+Q` 确认框在不同坐标下点击均未关闭（疑似确认框实际位置与截图估计不符），最终由监督器停止客户端，记退出路径边界。

结论：M04 黑名单添加 UI 路径 `PASS`（不新增计数，属于既有黑名单项的证据补强）；“解除后私聊恢复”仍 `BLOCKED`，需要可可靠输入文本的环境（或改为点击好友列表发私聊的入口）。未使用 GM、协议注入或人工改库；`System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 为 `26afa2f0…78ec4c7`；服务、Xvfb 与端口清理，A 客户端正常退出、B 由监督器停止。

证据：`/tmp/qa-m04-block-r26-a-comm.png`、`/tmp/qa-m04-block-r26-a-block3.png`（屏蔽页）、`/tmp/qa-m04-block-r26-a-blockdone2.png`（输入 `QaDecB` 后 Enter）、`/tmp/qa-m04-block-r26-client-A.log`（`入队: BlockAdd`）、`/tmp/qa-m04-block-r26-client-B.log`（注入错位）、`/tmp/qa-m04-block-r26-server.strace`、`/tmp/qa-m04-block-r26-hashes.txt`。

## hx90 原始键码注入下的黑名单添加与私聊前缀边界 r36（2026-12-10）

`/tmp/zircon-m04-block-r36`（`System.db` canonical、`Users.db` 取自 r21 快照）唯一 loopback ServerCore；普通 `QaDecA`/`QaDecB`、legacy EI UI、`Xvfb :254/:255`。A 首次启动客户端在加载 DB 时自身段错误退出（exit 139），改用新 `XDG_DATA_HOME` 重启成功，B 正常登录。

文本注入改用 `libXtst/XTestFakeKeyEvent` 原始键码后，A 在通信窗“屏蔽”页输入 `QaDecB` 并回车，客户端收到 `S.BlockAdd`（黑名单添加路径在真实输入下再次成立）。

B 尝试私聊：在 legacy 聊天条键入 `/QaDecA M04BLOCK26`，输入行只显示剩余正文（如 `M04BLOCK26`），前缀 `/QaDecA ` 在**显示层**被聊天条自身处理隐藏；提交后 B 收到 13 字符 System 消息，A 的 `WhisperIn` 为 0。改用现代 `--zircon-ui` 重登 B 后，`Enter` 未聚焦聊天输入，键入落在空输入行之外。**后续 r38 修正**：自聊测试证明客户端实际发送的是完整 `/名字 正文`（服务端 WhisperOut 长度与输入一致），且被屏蔽目标返回的 `CannotFindPlayer` 正是服务端 `IsBlocking` 分支的设计行为，前缀并未在传输中丢失。

结论（r36，经 r38 修正）：M04 黑名单“添加”在原始键码输入下 `PASS`（不新增计数，属既有项补强）；r36 的“前缀被吞”是显示层现象，不构成发送缺陷。解除后私聊恢复在 r38 已通过。未使用 GM、协议注入或人工改库；`System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 为 `0cfe79e1…f08fe62`；服务、双客户端、Xvfb 与端口清理，双端 `Alt+Q`/YES `(406,286)` 退出码 0。

证据：`/tmp/qa-m04-block-r36-a-typed.png`（输入 `QaDecB`）、`/tmp/qa-m04-block-r36-b-typed2.png`（前缀被吞后的输入行）、`/tmp/qa-m04-block-r36-client-A.log`（`BlockAdd`、无 `WhisperIn`）、`/tmp/qa-m04-block-r36-client-B2.log`（两条 13 字符 System）、`/tmp/qa-m04-block-r36-server.strace`、`/tmp/qa-m04-block-r36-hashes.txt`。

## hx90 屏蔽拦截与解除后私聊恢复 r38（2026-12-10）

`/tmp/zircon-m04-pm-r38`（`System.db` canonical、`Users.db` 取自 r21 快照）唯一 loopback ServerCore；普通 `QaDecA`/`QaDecB`、legacy EI UI、`Xvfb :259/:258`、原始键码注入（`/tmp/xtest_str.py`，0.15–0.16s/键）。

基线自聊：B 输入 `/QaDecB SELFPM38` 提交后收到 `WhisperOut`（16 字符）与 `WhisperIn`（18 字符），证明 `/名字 正文` 结构被完整发送、侧栏只隐藏前缀显示。

屏蔽拦截：A 在通信窗屏蔽页添加 `QaDecB`（`BlockAdd`）。B 输入 `/QaDecA BLOCKTEST38` 后只收到 13 字符 System 消息（服务端 `SEnvir.IsBlocking` 分支复用 `CannotFindPlayer` 文案），A 端 `WhisperIn` 计数保持 0。

解除恢复：A 选中屏蔽行并点击“删除屏蔽”（`BlockRemove`）。B 再输入 `/QaDecA UNBLOCK38`，B 端 `WhisperOut` 增至 2 条，A 端首次收到 `WhisperIn`（19 字符）——屏蔽解除后私聊恢复。

结论：M04 新增窄 `PASS`——“屏蔽期间私聊被拦截且发送方收到系统提示，解除屏蔽后同一发送方私聊恢复送达”。视觉聊天文本未截到（聊天记录窗为空），以客户端 `WhisperOut/WhisperIn` 包类型与长度、服务端 System 回执为证据。未使用 GM、协议注入或人工改库；`System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 未变（`3aa1552e…58f04150`）；服务、双客户端、Xvfb 与端口清理，双端 `Alt+Q`/YES `(406,286)` 退出码 0。

证据：`/tmp/qa-m04-pm-r38-b-typed.png`（自聊输入）、`/tmp/qa-m04-pm-r38-b-blocked.png`、`/tmp/qa-m04-pm-r38-a-blockpage.png`、`/tmp/qa-m04-pm-r38-a-unblocked.png`、`/tmp/qa-m04-pm-r38-a-whisper2.png`、`/tmp/qa-m04-pm-r38-client-A.log`（`BlockAdd`/`BlockRemove`/`WhisperIn`）、`/tmp/qa-m04-pm-r38-client-B.log`（`WhisperOut`×2、System 13）、`/tmp/qa-m04-pm-r38-server.strace`、`/tmp/qa-m04-pm-r38-hashes.txt`。

## hx90 普通纯文本邮件输入尝试 r74（2026-12-11）

同一隔离服务中普通 QaDecA/B 分别进入现代界面；A 打开写邮件页，主题和正文可见。收件人多次普通键盘输入后截图识别与目标角色名不一致或不清晰，因而未点击发送；B 投递、已读及持久化均未验证，不新增 PASS，也不判服务端拒绝。

操作前记录实际 CWD、loopback 监听及数据库打开路径；双客户端、服务及端口清理。证据：`/tmp/qa-mail-r74-isolation.txt`、`/tmp/qa-mail-r74-compose.png`、`/tmp/qa-mail-r74-filled.png`、`/tmp/qa-mail-r74-recipient4.png`、`/tmp/qa-mail-r74-a.log`、`/tmp/qa-mail-r74-b.log`、`/tmp/qa-mail-r74-server.strace`、`/tmp/qa-mail-r74-hashes.txt`。

## hx90 邮件收件人输入复核 r75（2026-12-11）

两普通角色同一隔离服务进入现代界面；A 打开写邮件页，用按键事件输入目标角色名。原图与放大图识别结果互相矛盾，无法可靠确认收件人，因此未提交发送；不判邮件投递或缺陷，计数不变。

操作前记录 CWD、loopback 监听和数据库打开路径；双客户端、服务及端口清理。证据：`/tmp/qa-mail-r75-isolation.txt`、`/tmp/qa-mail-r75-recipient.png`、`/tmp/qa-mail-r75-recipient-zoom.png`、`/tmp/qa-mail-r75-recipient2-zoom.png`、`/tmp/qa-mail-r75-a.log`、`/tmp/qa-mail-r75-b.log`、`/tmp/qa-mail-r75-server.strace`、`/tmp/qa-mail-r75-hashes.txt`。

## hx90 好友在线/离线实时状态 r83–r84（2026-12-11）

r83 使用一次性副本建立双向好友：普通 QaDecA/B 同时在线，A 在好友页添加 QaDecB 后收到 `S.FriendAdd`，B 在同一页面添加 QaDecA 后收到 `S.FriendAdd`。A 列表把 QaDecB 显示为离线，而 B 在线；只读副本确认该副本存在两条同名 QaDecB 角色记录（旧记录无活动 Player），好友关系指向旧记录，属一次性数据重名限制，不计产品缺陷。

r84 从 r83 保存副本重新起隔离服务，B 打开好友页时 QaDecA 显示在线。直接停止 A 客户端后，B 未重开窗口即收到 `S.FriendUpdate`，同一行变为 `[离线]`；重新启动普通 QaDecA 客户端并进入世界后，B 再次收到 `S.FriendUpdate`，行恢复 `[在线]`。该往返证明好友在线状态变化可在已打开窗口实时同步，记窄 PASS；未覆盖 Busy/Away 自定义状态、跨图显示或每条更新都逐包解码。

两轮均核验 CWD、loopback 监听和数据库打开路径；服务、客户端、显示器和端口清理。r84 保存副本中 A→B、B→A 两条好友关系仍存在。证据：`/tmp/qa-friend-r83-isolation.txt`、`/tmp/qa-friend-r83-a-comm.png`、`/tmp/qa-friend-r83-a-typed.png`、`/tmp/qa-friend-r83-a-added.png`、`/tmp/qa-friend-r83-b-added.png`、`/tmp/qa-friend-r84-isolation.txt`、`/tmp/qa-friend-r84-b-baseline.png`、`/tmp/qa-friend-r84-b-aoffline.png`、`/tmp/qa-friend-r84-b-aonline.png`、`/tmp/qa-friend-r84-b.log`、`/tmp/qa-friend-r84-readback.txt`、`/tmp/qa-friend-r84-server.strace`、`/tmp/qa-friend-r84-hashes.txt`。

## hx90 普通纯文本邮件再试与输入焦点 r86（2026-12-11）

复制 r46 同源一次性副本，普通 QaDecA/B 以现代界面同时进入同一隔离服务。A 按普通 `,` 打开通信窗并切到写邮件页；点击收件人、主题、正文后以按键事件输入，截图与放大图仍显示收件人字符错位或不可读，发送按钮点击后客户端没有 `MailSend`，B 没有 `MailNew`/新收件条目，服务端周期保存副本中也没有新邮件。

本轮只增加“写邮件页与字段布局可达、但合成点击未使输入框取得可靠焦点”的边界证据；BUG-002 的运行时复测、投递、已读和持久化仍未完成，不判缺陷。未使用 GM、协议注入或人工改库；停服后一次性副本 A 金币仍 715、B 金币 0，无邮件记录；服务、双客户端、显示器和端口清理。

证据：`/tmp/qa-mail-r86-isolation.txt`、`/tmp/qa-mail-r86-a-comm.png`、`/tmp/qa-mail-r86-a-compose2.png`、`/tmp/qa-mail-r86-a-sent.png`、`/tmp/qa-mail-r86-a.log`、`/tmp/qa-mail-r86-b.log`、`/tmp/qa-mail-r86-readback.txt`、`/tmp/qa-mail-r86-server.strace`、`/tmp/qa-mail-r86-hashes.txt`。

## hx90 好友自定义在线状态同步 r91（2026-12-11）

从 r84 已建立双向好友的保存副本启动隔离服务，普通 QaDecA/B 同时进入。B 打开好友页后，A 在好友页依次点击自己的“在线”状态控件：客户端状态按 `在线→忙碌→离开→在线` 循环，B 未重开窗口即依次收到 `S.FriendUpdate`，同一好友行显示 `[忙碌]`、`[离开]`，最后恢复 `[在线]`。

该往返证明自定义在线状态可实时同步到已打开的好友页，记窄 PASS；首次打开时 B 行曾短暂显示离线，随后状态变更正常推送，未单独归因。未覆盖跨图好友页、重登后状态值或离线状态持久化。操作前核验 CWD、loopback 监听和数据库打开路径；双客户端退出码 0，服务、显示器和端口清理。

证据：`/tmp/qa-status-r91-isolation.txt`、`/tmp/qa-status-r91-b-baseline.png`、`/tmp/qa-status-r91-b-afterbusy.png`、`/tmp/qa-status-r91-b-afteraway.png`、`/tmp/qa-status-r91-b-afteronline.png`、`/tmp/qa-status-r91-b.log`、`/tmp/qa-status-r91-server.strace`、`/tmp/qa-status-r91-hashes.txt`。

## hx90 普通邮件撰写、发送与落库 r108（2026-12-11）

普通 QaDecA 现代界面在隔离副本按 `.` 打开通信窗口的写邮件页；点击收件人行（窗口内 y≈249）后输入文本，再填写主题与正文。字段的像素字在截图上难以稳定 OCR，因此以服务端结果为准：点击「发送」后客户端收到 `MailSend`，字段清空且无可见错误。

等待周期保存并停止服务后，一次性副本只读显示 QaDecB 账户下新邮件：`sender=QaDecA`、`subject=QA-R108`、`message=hello from r108`、`items=0`、`opened=False`。证明普通撰写、收件人解析、发送与投递落库链路成立，记窄 `PASS`；收件端打开/已读回执、附件与金币、自寄/黑名单/满仓拒绝仍未覆盖。r86 的“输入焦点不可靠、未形成 MailSend”由本轮更精确的字段坐标解释为操作命中问题，未登记输入缺陷。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-mail-r108-isolation.txt`、`/tmp/qa-mail-r108-open.png`、`/tmp/qa-mail-r108-final.png`、`/tmp/qa-mail-r108-sent.png`、`/tmp/qa-mail-r108-client.log`、`/tmp/qa-mail-r108-readback.txt`、`/tmp/qa-mail-r108-server.strace`、`/tmp/qa-mail-r108-hashes.txt`。

## hx90 收件端打开/已读未证实 r109（2026-12-11）

以 r108 保存副本启动隔离服务，普通 QaDecB 进入后按 `.` 打开通信窗口并切到收件箱：首屏未见可见邮件行。为区分登录列表与实时投递，另启普通 QaDecA 在同一服务内向 QaDecB 发送新邮件，B 收到 `MailNew`，收件箱出现一行主题 `Live-R109`，说明实时新增邮件可显示。

重登 B 后收件箱出现多行，但行内主题/日期在截图与放大裁剪中均无法稳定读取（OCR 给出空白或不可靠字符），无法确认 r108 那封邮件的收件端展示、打开与已读回执。未修改客户端源码（临时诊断打印已还原并重建），本轮不判缺陷；收件端展示/已读、附件与金币仍未验收，M04 计数不变。

操作前核验 CWD、loopback 监听和数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-mailread-r109-isolation.txt`、`/tmp/qa-mailread-r109-open.png`、`/tmp/qa-mailread-r109-inbox.png`、`/tmp/qa-mailread-r109-b-live.png`、`/tmp/qa-mailread-r109-b2-inbox.png`、`/tmp/qa-mailread-r109-a.log`、`/tmp/qa-mailread-r109-b.log`、`/tmp/qa-mailread-r109-b2.log`、`/tmp/qa-mailread-r109-server.strace`、`/tmp/qa-mailread-r109-hashes.txt`。

## hx90 登录后收件箱缺失已落库邮件 r110（2026-12-11）

以 r109 保存副本再取一次性副本启动隔离服务。只读读回确认 QaDecB 账户下已有两封 `opened=False` 邮件：`QA-R108`（18:05）与 `Live-R109`（18:17）。普通 QaDecB 登录并进入游戏，按 `.` 打开通信窗口切换到收件箱：列表区域为空，未显示任何可见邮件行；按列表首行位置点击也未进入详情。

这与 r109 的首次登录表现一致，而 r109 同轮在线收到的新邮件 `Live-R109` 能立即显示，故不是收件箱整体不可用，而是登录时的 `MailList` 未反映到列表。登记 [BUG-017](BUGS.md) `OPEN`（P2，M04），根因与包内容待抓取；本轮不新增 PASS，M04 计数不变、BUG 计数 +1。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-mailopen-r110-isolation.txt`、`/tmp/qa-mailopen-r110-inbox.png`、`/tmp/qa-mailopen-r110-detail.png`、`/tmp/qa-mailopen-r110-server.strace`、`/tmp/qa-mailopen-r110-hashes.txt`。

## hx90 BUG-017 根因定位 r111（2026-12-11）

在同一保存副本上临时给 `ServerConnection.Process(S.MailList)`、`GameScene.OnMailList` 与 `CommunicationDialog.RebuildReceived` 加诊断打印，用 `--no-incremental` 重建后重登 QaDecB。登录期日志记录 `[MailDiag] process count=2 subscribers=False`：服务端确实发来两封邮件，但 `MailListEvent` 在包处理时没有订阅者，事件被跳过；随后没有 `OnMailList`/`RebuildReceived` 诊断行。

据此确认 BUG-017 根因是登录响应中的 `MailList` 早于 GameScene 的事件订阅而被丢弃，而非服务端缺数据或列表渲染失败；同会话 `MailNew` 正常。诊断改动已全部还原，`git diff` 为空，`--no-incremental` 重建后程序集不含诊断符号。未修复代码，BUG-017 保持 `OPEN`。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-maildiag-r111-isolation.txt`、`/tmp/qa-maildiag-r111-client.log`、`/tmp/qa-maildiag-r111-server.strace`、`/tmp/qa-maildiag-r111-hashes.txt`。

## hx90 实时邮件打开与已读落库 r112（2026-12-11）

普通 QaDecA/B 在同一隔离副本进入，B 先按 `.` 打开收件箱。A 随后发送 `ReadTest` 邮件，B 收到 `MailNew`，收件箱顶行显示 `ReadTest 12/11`。B 点击该行后详情显示发件人 `QaDecA`、主题 `ReadTest`、日期与正文 `open me now`、金币 0。

周期保存后停止服务，一次性副本只读显示三封邮件，其中 `ReadTest opened=True`，另两封仍为 `False`。证明实时投递、打开详情与已读落库链路成立，记窄 `PASS`；该结果不改变 BUG-017（登录 `MailList` 早于订阅被丢弃），登录后既有邮件仍不显示；附件与金币转账、自寄/黑名单/满仓拒绝仍未覆盖。M04 计数 +1。

操作前核验 CWD、loopback 监听和数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-mailreadlive-r112-isolation.txt`、`/tmp/qa-mailreadlive-r112-b-inbox.png`、`/tmp/qa-mailreadlive-r112-b-detail.png`、`/tmp/qa-mailreadlive-r112-a.log`、`/tmp/qa-mailreadlive-r112-b.log`、`/tmp/qa-mailreadlive-r112-readback.txt`、`/tmp/qa-mailreadlive-r112-server.strace`、`/tmp/qa-mailreadlive-r112-hashes.txt`。

## hx90 邮件附件三次尝试均未转移 r120–r122（2026-12-11）

普通 QaDecA 在三个一次性副本中分别尝试：拖拽猪肉到第一附件格（r120）、先选中猪肉再点附件格（r121）、先填完收件人/主题/正文再放置附件并立即发送（r122）。三种方式截图都能看到附件格内有猪肉，发送后客户端均收到 `MailSend` 与 `ItemsChanged`，表单清空。

每轮周期保存后停止服务，一次性副本均显示 `QaDecA porkSlot=0`（猪肉仍在背包），收件账户三封邮件 `items` 为空。客户端 `GetSendLinks()` 只收集 `LinkedSourceSlot >= 0` 的格，问题可能在链接未写入/发送前被清除，或服务端 `ParseLinks` 拒绝；本轮未抓取 `C.MailSend.Links`，登记 [BUG-018](BUGS.md) `OPEN`（P2），不新增 PASS，M04 BUG 计数 +1。
**r123 更正**：上述三次点击坐标 `(463,496)` 实际落在附件格 0 的全局矩形 `(377,497)+(36,36)` 之外，未触发链接；BUG-018 已改为 `INVALID`，正确坐标下的附件发送见下节 `PASS`。

三轮均核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-mailattach-r120-isolation.txt`、`/tmp/qa-mailattach-r120-dragged.png`、`/tmp/qa-mailattach-r120-readback.txt`、`/tmp/qa-mailattach2-r121-isolation.txt`、`/tmp/qa-mailattach2-r121-placed.png`、`/tmp/qa-mailattach2-r121-readback.txt`、`/tmp/qa-mailattach3-r122-isolation.txt`、`/tmp/qa-mailattach3-r122-ready.png`、`/tmp/qa-mailattach3-r122-sent.png`、`/tmp/qa-mailattach3-r122-readback.txt`、`/tmp/qa-mailattach3-r122-server.strace`。

## hx90 邮件附件发送 r123（2026-12-11）

普通 QaDecA 现代界面打开写邮件与背包。临时打印附件格全局矩形：`cell0=(377,497)` 尺寸 36×36（中心约 `(395,515)`）；此前使用的 `(463,496)` 未命中任何附件格。按正确坐标选中 `slot=0` 猪肉后点击附件格，客户端记录 `[LinkDiag] special ... can=True safe=True`、`linked to=SendMail:0`；填写收件人与正文后发送，记录 `send links=1` 与 `MailSend`/`ItemsChanged`。

周期保存后停止服务，一次性副本显示 `QaDecA porkSlot=-1`（猪肉已从背包扣除），收件账户邮件 `AttachOK items=Porkx1@0`。证明附件链接、发送与落库成立，记窄 `PASS`；附件数量上限、不可交易/绑定拒绝、收件端领取仍未覆盖。诊断打印已全部还原，`--no-incremental` 重建后程序集不含 `CellDiag/LinkDiag/MailDiag`。M04 计数 +1，BUG-018 不计入缺陷。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-maildiag2-r123-isolation.txt`、`/tmp/qa-maildiag2-r123-attached.png`、`/tmp/qa-maildiag2-r123-client.log`、`/tmp/qa-maildiag2-r123-readback.txt`、`/tmp/qa-maildiag2-r123-server.strace`、`/tmp/qa-maildiag2-r123-hashes.txt`。

## hx90 邮件附件收件端领取 r124（2026-12-11）

普通 QaDecA/B 在同一隔离副本进入，B 先切到收件箱。A 按正确附件格坐标把 Pork 放入 `SendMail:0`，填写收件人与正文后发送；B 收到 `MailNew`，顶行显示 `ClaimTest`。B 点击该行打开详情，再点击附件格，客户端收到 `ItemsGained` 与 `MailItemDelete`。

周期保存后停止服务，一次性副本显示 `QaDecB pork=slot=3`、邮件 `ClaimTest opened=True items=`（附件已移除），A 背包已无 Pork。证明附件发送→收件端展示→领取入库链路成立，记窄 `PASS`；附件数量上限、不可交易/绑定拒绝、满仓与并发领取仍未覆盖。M04 计数 +1。

操作前核验 CWD、loopback 监听和数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-mailclaim-r124-isolation.txt`、`/tmp/qa-mailclaim-r124-b-inbox.png`、`/tmp/qa-mailclaim-r124-b-detail.png`、`/tmp/qa-mailclaim-r124-a.log`、`/tmp/qa-mailclaim-r124-b.log`、`/tmp/qa-mailclaim-r124-readback.txt`、`/tmp/qa-mailclaim-r124-server.strace`、`/tmp/qa-mailclaim-r124-hashes.txt`。

## hx90 邮件金币附件发送 r125（2026-12-11）

普通 QaDecA/B 在同一隔离副本进入，B 先打开收件箱。A 在写邮件页填写收件人与正文，把金币框从 `0` 改为 `50` 后发送；客户端收到 `MailSend`、`ItemsChanged` 与 `CurrencyChanged`，B 收到 `MailNew`。

周期保存后停止服务，一次性副本显示 `QaDecA gold=665`（715→665，精确扣除 50）、`QaDecB gold=0`，B 账户邮件 `GoldMail items=Goldx50@0`。证明金币随邮件从发送方扣除并落库到收件邮件，记窄 `PASS`；未执行收件端领取金币、余额不足/自寄/黑名单/满仓拒绝与并发领取。M04 计数 +1。

操作前核验 CWD、loopback 监听和数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-mailgold-r125-isolation.txt`、`/tmp/qa-mailgold-r125-filled.png`、`/tmp/qa-mailgold-r125-a.log`、`/tmp/qa-mailgold-r125-b.log`、`/tmp/qa-mailgold-r125-readback.txt`、`/tmp/qa-mailgold-r125-server.strace`、`/tmp/qa-mailgold-r125-hashes.txt`。

## hx90 邮件金币收件端领取 r126（2026-12-11）

以 r125 保存副本进入普通 QaDecA/B，B 先打开收件箱。A 发送 `GoldClaim` 邮件并在金币框填写 `30`，客户端收到 `MailSend`/`CurrencyChanged`；B 收到 `MailNew`，打开顶行详情后点击附件格，客户端收到 `CurrencyChanged` 与 `MailItemDelete`。

周期保存后停止服务，一次性副本显示 `QaDecA gold=635`（665→635）、`QaDecB gold=30`，邮件 `GoldClaim opened=True items=`，而 r125 的 `GoldMail` 仍为 `opened=False items=Goldx50@0`。证明金币邮件发送扣款→收件端领取→余额增加链路成立，记窄 `PASS`；未覆盖余额不足、自寄/黑名单/满仓、并发领取与重复领取。M04 计数 +1。

操作前核验 CWD、loopback 监听和数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-mailgoldclaim-r126-isolation.txt`、`/tmp/qa-mailgoldclaim-r126-b-detail.png`、`/tmp/qa-mailgoldclaim-r126-a.log`、`/tmp/qa-mailgoldclaim-r126-b.log`、`/tmp/qa-mailgoldclaim-r126-readback.txt`、`/tmp/qa-mailgoldclaim-r126-server.strace`、`/tmp/qa-mailgoldclaim-r126-hashes.txt`。

## hx90 邮件自寄拒绝 r127（2026-12-11）

普通 QaDecA 在隔离副本打开写邮件页，收件人填写自己 `QaDecA`，主题 `SelfMail`、正文 `self reject`，金币 0，点击发送。客户端收到 `MailSend`、`ItemsChanged` 与一条服务端 `Chat`，表单保持打开、未清空。

周期保存后停止服务，一次性副本显示发件账户 `gold=715`、`mailCount=0`；未产生自寄邮件，也未扣金币。该结果记窄 `EXPECTED_REJECT`；客户端聊天 HUD 未显示可读的拒绝文案，因此未确认提示内容，也未覆盖自寄带金币/附件、临时管理员例外与黑名单分支。M04 EXPECTED_REJECT 计数 +1。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-mailself-r127-isolation.txt`、`/tmp/qa-mailself-r127-sent.png`、`/tmp/qa-mailself-r127-client.log`、`/tmp/qa-mailself-r127-readback.txt`、`/tmp/qa-mailself-r127-server.strace`、`/tmp/qa-mailself-r127-hashes.txt`。

## hx90 聊天历史跨会话与写邮件页切换复测 r131（2026-12-11）

普通 QaDecA 在 legacy 默认界面发送 `persistcheck`，屏幕显示 `QaDecA: persistcheck`；按正常流程退出并重启同一客户端数据目录后重登，聊天区只剩登录公告，上一行不再显示，说明聊天记录为会话内数据、跨会话不保留；该行为按观察记录，不判定缺陷。

同一会话随后打开通信窗口写邮件页，切到收件箱再切回写邮件，填写收件人 `QaDecB`、主题 `TabBug`、正文并发送：客户端 `MailSend` 入队，周期保存副本中 B 账户出现 `subject=TabBug opened=False items=0`，未出现已释放控件异常。该路径覆盖 BUG-002 的复现步骤，记录为 `FIXED_VERIFIED`（legacy 通信窗口；现代皮肤同页未单独复测），M04 计数 +1。

操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务与端口清理。证据：`/tmp/qa-chathist-r131-isolation.txt`、`/tmp/qa-chathist-r131-before.png`、`/tmp/qa-chathist-r131-after-open.png`、`/tmp/qa-chathist-r131-client.log`、`/tmp/qa-chathist-r131-readback.txt`、`/tmp/qa-chathist-r131-server.strace`、`/tmp/qa-chathist-r131-hashes.txt`。

## hx90 屏蔽名单添加与落库 r148（2026-12-11）

普通 QaDecA 在 legacy 通信窗口切到「屏蔽」页，点击「添加屏蔽」后出现内联输入框，键入 `QaDecB` 并回车；客户端收到 `BlockAdd`，列表立即显示 `QaDecB`。

周期保存后停止服务，一次性副本显示 A 账号的屏蔽关系为 `accountIndex=2 name=QaDecB`。该轮证明屏蔽添加与持久化有效，记窄 `PASS`；未覆盖屏蔽后的私聊/邮件/交易拒绝、删除屏蔽与会话内即时生效，M04 计数 +1。

操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务与端口清理。证据：`/tmp/qa-block-r148-isolation.txt`、`/tmp/qa-block-r148-tab.png`、`/tmp/qa-block-r148-added3.png`、`/tmp/qa-block-r148-client.log`、`/tmp/qa-block-r148-readback.txt`、`/tmp/qa-block-r148-server.strace`、`/tmp/qa-block-r148-hashes.txt`。

## hx90 屏蔽后寄信拒绝 r149（2026-12-11）

以 r148 已落库屏蔽关系的副本启动，普通 QaDecB 在 legacy 通信窗口写邮件给 `QaDecA`（主题 `BlockMail`、正文 `should be blocked`、金币 0）并点击发送；客户端收到 `MailSend` 与一条长度 9 的系统 `Chat`，未收到 `ItemsChanged`。

周期保存后停止服务，一次性副本中 QaDecA 与 QaDecB 账户邮件数均为 0，屏蔽邮件未投递。该轮记窄 `EXPECTED_REJECT`；聊天 HUD 未显示可读文案，未覆盖屏蔽后的私聊/交易拒绝、删除屏蔽后重试与金币/附件邮件，M04 EXPECTED_REJECT 计数 +1。

操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务与端口清理。证据：`/tmp/qa-blockmail-r149-isolation.txt`、`/tmp/qa-blockmail-r149-client.log`、`/tmp/qa-blockmail-r149-readback.txt`、`/tmp/qa-blockmail-r149-server.strace`、`/tmp/qa-blockmail-r149-hashes.txt`。

## hx90 重登后屏蔽名单不显示 r150（2026-12-11）

以 r148 保存副本（A 已屏蔽 QaDecB）启动新服务，普通 QaDecA 登录进入游戏后打开通信窗口「屏蔽」页：列表为空，未显示已有屏蔽。客户端日志没有任何屏蔽列表处理记录；一次性副本中 `BlockingList` 仍指向 `QaDecB`，且 r149 已证明服务端继续按该关系拒绝屏蔽邮件。

只读复核 `ServerConnection.Process(S.Login)`：登录包到达时同步触发 `BlockListEvent`，而 `GameScene` 在进入游戏世界后才订阅该事件，因此屏蔽列表在订阅前被丢弃；通信窗口重建时 `_blocks` 为空，用户也无法通过点击行移除。登记 **BUG-019 OPEN**（P2，客户端事件生命周期），本轮不修复、不回归，M04 BUG 计数 +1。

操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务与端口清理。证据：`/tmp/qa-blockdel-r150-isolation.txt`、`/tmp/qa-blockdel-r150-tab.png`、`/tmp/qa-blockdel-r150-client.log`、`/tmp/qa-blockdel-r150-server.strace`、`/tmp/qa-blockdel-r150-hashes.txt`、`/tmp/qa-block-r148-readback.txt`。

## hx90 同会话屏蔽移除 r151（2026-12-11）

普通 QaDecA 在隔离副本 legacy 通信窗口「屏蔽」页添加 `QaDecB`，收到 `BlockAdd` 且列表出现该行；随后点击该行，客户端收到 `BlockRemove`，列表清空。

周期保存后停止服务，一次性副本显示 A 账号 `BlockingList` 数量为 0，移除已落库。结合 BUG-019，本轮证明同会话添加/移除链路可用，但重登后无法看到既有名单；记窄 `PASS`，M04 计数 +1。移除后私聊/邮件恢复未复测。

操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务与端口清理。证据：`/tmp/qa-blockrm-r151-isolation.txt`、`/tmp/qa-blockrm-r151-added.png`、`/tmp/qa-blockrm-r151-removed.png`、`/tmp/qa-blockrm-r151-client.log`、`/tmp/qa-blockrm-r151-readback.txt`、`/tmp/qa-blockrm-r151-server.strace`、`/tmp/qa-blockrm-r151-hashes.txt`。

## hx90 屏蔽后私聊拒绝 r152（2026-12-11）

以 r148 保存副本（A 已屏蔽 QaDecB）启动，普通 QaDecA/B 同时在线。B 在聊天框输入 `/QaDecA blockedpm` 发送私聊，B 端收到一条长度 13 的系统 `Chat`；A 端日志无 `WhisperIn` 记录，消息未送达。

该轮记窄 `EXPECTED_REJECT`；聊天 HUD 未显示可读文案，未覆盖组队/交易频道、解除屏蔽后恢复与离线上线边界，M04 EXPECTED_REJECT 计数 +1。操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-blockpm-r152-isolation.txt`、`/tmp/qa-blockpm-r152-a.log`、`/tmp/qa-blockpm-r152-b.log`、`/tmp/qa-blockpm-r152-server.strace`、`/tmp/qa-blockpm-r152-hashes.txt`。

## hx90 收件箱多行与发信间隔 r164–r166（2026-12-11）

r164/r165 在 1–2 秒内连发两封邮件时，服务端只落库第一封，第二封既无 Chat 反馈也不写入；静态阅读 `PlayerObject.MailSend` 发现 `MailTime` 将发信间隔限制为 10 秒，超频时静默 `return`，可解释两次尝试。

r166 间隔 11 秒后再发第二封，B 端收到两次 `MailNew`；legacy 收件箱显示两行，最新 `MailTwo` 在顶部、`MailOne` 在下方；点击第二行后详情 sender=`QaDecA`、subject=`MailOne`、body=`body MailOne`、金币 0 均正确。该轮证明多行收件箱与行选择，记窄 `PASS`，M04 计数 +1；发信 10 秒静默限频作为观察记录，未登记为缺陷。

操作前核验 CWD、loopback 监听及数据库打开路径；r166 未等待周期保存，双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-twomail-r164-isolation.txt`、`/tmp/qa-multimail-r164-readback.txt`、`/tmp/qa-twomail-r166-isolation.txt`、`/tmp/qa-twomail-r166-b-inbox.png`、`/tmp/qa-twomail-r166-b-detail.png`、`/tmp/qa-twomail-r166-a.log`、`/tmp/qa-twomail-r166-b.log`、`/tmp/qa-twomail-r166-server.strace`、`/tmp/qa-twomail-r166-hashes.txt`。

## hx90 不存在角色错误提示 r168（2026-12-11）

仅普通 QaDecA 在线。聊天框输入 `/NoSuchPlayer hi` 发送后，A 收到 `LegacyChat receive type=System`，HUD 第二条为「无法找到角色:NoSuchPlayer」。随后打开通信窗口写邮件，收件人 `NoSuchPlayer`，发送后客户端收到两条系统提示「无法找到角色 NoSuchPlayer」与「NoSuchPlayer 不存在」，邮件未创建。

该轮验证私聊与寄信对不存在角色的错误反馈，均记窄 `EXPECTED_REJECT`（合计 +2）；收件人字段在快速点击后首字符丢失属输入操作问题，未计入缺陷。操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-badsocial-r168-isolation.txt`、`/tmp/qa-badsocial-r168-whisper.png`、`/tmp/qa-badsocial-r168-mail.png`、`/tmp/qa-badsocial-r168-a.log`、`/tmp/qa-badsocial-r168-server.strace`、`/tmp/qa-badsocial-r168-hashes.txt`。

## 2026-12-20 continuous route handoff

- The current isolated A/B/C sessions were available, but no new M04 packet or asset transfer was run after the M03 handoff. Existing real-client evidence remains authoritative: chat, friends, block/unblock, text mail, gold/item attachments, offline/online mail and BUG-002 fixed verification; BUG-017 and BUG-019 remain open for login-time event ordering.
- No new social or mail result is claimed in this handoff. Existing counts and open defects are unchanged. Continuing to M05.
