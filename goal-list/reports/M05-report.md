# M05 hx90 组队与协作验收记录

M05 T-01 组队邀请/权限路径本轮得到部分实机证据，整体仍为 `BLOCKED`。QaDecB 已打开 legacy 组队窗；点击权限热区两次均使客户端收到 `GroupSwitch`，状态切换后恢复，未改变成员关系。QaDecA 通过组队窗添加热区看到输入框并输入 QaDecB，按 Enter 后输入框关闭，但 A 没有 `GroupInvite` 出站日志，B 没有邀请弹窗，ServerCore 没有对应邀请结果。因此邀请发送、拒绝/接受和成员变化仍未验收，不能登记 BUG。公开预检报告 r01 的“权限状态未确认”边界已由本轮补充为“权限包路径可达”。

本轮使用同一 loopback ServerCore、QaDecA/B 普通账号；未使用 GM、未修改数据库。B 端在邀请前保持组队窗口打开，排除了邀请窗未自动打开的已知 UI 行为。

证据截图：`/tmp/qa-r10-a-group.png`、`/tmp/qa-r10-a-group-input-exact.png`、`/tmp/qa-r10-a-group-typed.png`、`/tmp/qa-r10-b-group.png`；客户端日志为 `client-A.log`/`client-B.log`，服务端日志为 `/tmp/zircon-hx90-qa-server-20261206-r10.log`。

## 后续用例

T-01 的邀请接受/拒绝、T-02 组队频道与指令、T-03 血条同步/辅助技能/经验共享、T-04 LFG、T-05 踢人/队长转移/退队均未完成。

## 范围

仅使用 QaDecA/B/C 普通客户端和当前 loopback 服务；未新增服务或重启客户端，未使用 GM，未读取或修改数据库。聊天内容未被读取或公开。
## hx90 专用隔离副本现代 UI 组队邀请入口复测未形成可归因事件（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore 上同时登录普通 QaDecA 与 QaDecB；客户端日志确认初始位置分别为 `(311,297)` 与 `(456,397)`，均 `StartGame=Success`。向 QaDecA 发送普通组队键 `P`，随后尝试一次现代 HUD 组队按钮点击；两次截图仍为世界/HUD，没有组队窗口、输入框或邀请弹窗，客户端/服务端日志没有 `GroupInvite`、`GroupRequest` 或组队回执。启动阶段已有 `GroupLFG` 查询入队，不是本轮邀请证据。

X server 在物理输入期间报告焦点异常，因此不能证明 `P` 或 HUD 点击进入游戏输入分发；不把本轮记为邀请失败、PASS、EXPECTED_REJECT 或 BUG。System.db hash 保持 `511595c3…dda865`；Users.db 结束为 `c3209ed4…4ecfc0`，属于一次性隔离副本登录写入，资产/成员关系未改变。ServerCore、两客户端和 17000/17001 已停止。

结论：M05 增补了现代普通输入不可归因边界；邀请发送/接受/拒绝、成员变化、频道、LFG、踢人/退队继续 `BLOCKED`。证据：`/tmp/qa-m05-party-open-a.png`、`/tmp/qa-m05-party-click-a.png`、`client-m05-party-live-A.log`、`client-m05-party-live-B.log`、`server-m05-party-live.log`。

## hx90 普通 QaDecA/B legacy 组队邀请输入复测仍未形成请求（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore（`127.0.0.1:17000/17001`）上，以普通 QaDecA/B、独立 `Xvfb :124/:125`、默认 legacy UI 和独立客户端目录运行。两端均 `StartGame=Success`，普通账号 `Admin=False`。A、B 的窗口日志记录组队窗位置 `(272,123)`；A 截图确认已打开组队窗及邀请输入框，按源码几何点击 legacy 邀请热区并尝试输入 `QaDecB` 后提交。输入后截图未能清晰确认文本进入输入框，且叠加显示魔法界面；B 截图没有邀请弹窗或邀请人标签。

A/B 客户端均未出现 `C.GroupInvite`/`GroupInvite`/`GroupRequest` 或组队业务回执，服务端只有普通登录与两次 `StartGame`，没有邀请处理结果。由于文本焦点/覆盖窗口未能确认，本轮不判邀请功能失败、PASS、EXPECTED_REJECT 或 BUG；不改变成员关系或资产。仅记录普通 legacy UI 邀请输入仍未形成可归因请求，M05 计数不变。服务监听为 loopback 17000/17001，结束后 ServerCore、两客户端、Xvfb 与端口均清理。证据：`/tmp/qa-m05-party-party-r3-A-before.png`、`A-group.png`、`A-input.png`、`A-typed.png`、`A-after-send.png`、`B-before.png`、`B-group.png`、`B-after-invite.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m05-party-party-r3-A/B.log`、`server-m05-party-party-r3.log`、`run-m05-party-party-r3.txt`。
## hx90 专用隔离副本现代组队窗普通邀请复核 r4（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，以普通 `QaDecA`/`QaDecB`（均 `Admin=False`）、现代 `--zircon-ui`、独立 `Xvfb :158/:159` 和独立 `XDG_DATA_HOME` 登录。两端均 `StartGame=Success`，位置 `(316,299)` 与 `(448,408)`；ServerCore CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，`strace` 直接记录隔离 `Database/System.db` 与 `Database/Users.db`。

两端普通按 `P` 打开组队窗。QaDecA 点击添加控件后，在截图中确认邀请输入框可见并有焦点，普通键盘输入 `QaDecB`，截图确认文本；随后普通点击“邀请”按钮，输入框清空。为排除按钮坐标误命中，在同一输入框再次输入 `QaDecB` 并按 Enter，输入框再次清空。两次提交后 A/B 客户端均没有 `GroupInvite`/`GroupRequest`；B 没有邀请弹窗，A/B 成员列表未变化，服务端仅记录登录与 `StartGame`，没有邀请处理结果。启动阶段的 `GroupLFG` 包不归因为邀请。

结论：现代组队窗和输入/提交 UI 可见，但未形成可归因邀请请求或接收端状态变化；M05 T-01 邀请/拒绝/接受继续 `BLOCKED`，不判 PASS、EXPECTED_REJECT 或 BUG，M05 计数不变。未使用 GM、协议注入、人工改库，也未接受/拒绝或更改成员关系。运行后 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` SHA-256 为 `cab9021c09a5ccb25f47872c799fbca61627ea92ece0815b610a06d2bd1e4275`；ServerCore、两客户端、Xvfb 与目标端口已清理。

证据：`/tmp/qa-m05-party-r4-screens/a-group-open-stable.png`、`a-after-add.png`、`a-invite-typed.png`、`a-after-invite.png`、`a-invite-retyped.png`、`a-after-enter.png`、`b-group-open-stable.png`、`b-after-invite.png`、`b-after-enter.png`、`/tmp/qa-m05-party-r4-a-events.txt`、`b-events.txt`、`/tmp/qa-m05-party-r4-run.txt`、`server.strace`、`server.log`、两客户端日志。
## hx90 legacy 组队邀请链路与两处客户端修复 r14–r15（2026-12-10）

用 `/tmp/zircon-m05-party-r14`（`System.db` canonical、`Users.db` 取自 M06 冻结快照）启动唯一 loopback ServerCore（本目录 DLL，`strace` 记录本目录数据库，仅监听 `127.0.0.1:17000/17001`）。普通 QaDecA/B 以默认 legacy EI UI、独立 `Xvfb :216/:217` 登录，位置 A `(402,344)`、B `(402,345)`。

r14 尝试走 legacy 组队窗内的邀请输入：裸 `G` 打开“队伍”窗后，按窗口坐标点击透明“邀请”热区并在输入框键入 `QaDecB`、回车，未产生 `GroupInvite`；截图显示背景美术的“邀请/增加/删除”热区与 `ApplyLegacyEiLayout` 中的输入框/按钮 local 坐标不在同一位置，输入框未能取得焦点。该路径记为 UI 输入边界（未确认是产品缺陷），本轮改用键位表路径。

源码确认 legacy 分支 `Key.G && !Alt && !Shift` 会把 Ctrl+G 也当作“打开组队窗”并提前返回，导致键位表中的 `GroupTarget`（Ctrl+G）永远不可达（BUG-012）。修复后悬停 B 按 Ctrl+G：A 收到“玩家:QaDecB，拒绝加入组队”，服务端进入 `GroupInvite()` 的 `GroupInviteNotAllowed` 分支——B 初始 `AllowGroup=false`，按模块卡记 `EXPECTED_REJECT`。B 在组队窗内普通点击权限热区开启组队后再次邀请，B 客户端收到 `S.GroupInvite`。

修复前 B 收到邀请也没有可见面板（BUG-011：`ShowInvite()` 未打开默认隐藏的 `GroupDialog`）。修复后 B 显示“QaDecA 邀请你组队”与“接受/拒绝”；点击接受，A/B 均收到两条 `GroupMember`，两端组队窗列出 `QaDecA`、`QaDecB`（A 端显示两行绿色 HP 条与 `QaDecB 52/52`）。结论：legacy 模式下“邀请当前目标 → 目标接受 → 两人组队成立”取得直接证据，记窄范围 `PASS`；两个客户端缺陷已修复并复测 `FIXED_VERIFIED`。

仍 `BLOCKED`：拒绝邀请的对端提示、邀请超时/撤销、成员离开/踢人/队长转移、组队频道与经验分配、LFG 编辑器、实例限制。未使用 GM、协议注入或人工改库。`dotnet build GodotClient/ZirconClient.csproj` 0 errors/6 warnings；结束 `System.db` `511595c3…dda865`、一次性 `Users.db` `5d5728fb…5167bd4e`；服务、双客户端、Xvfb 与目标端口清理，双端退出码 0（B 退出前需先关闭组队窗再 Alt+Q，已记录）。

证据：`/tmp/qa-m05-party-r15-a-after-ctrlg.png`、`/tmp/qa-m05-party-r15-b-group-open.png`、`/tmp/qa-m05-party-r15-b-allow-click.png`、`/tmp/qa-m05-party-r15-b-invite2.png`、`/tmp/qa-m05-party-r15-b-after-accept.png`、`/tmp/qa-m05-party-r15-a-after-accept.png`、`/tmp/qa-m05-party-r15-run.txt`、`/tmp/qa-m05-party-r15-server.strace`、`/tmp/qa-m05-party-r15-server.log`、`/tmp/qa-m05-party-r15-client-A.log`、`/tmp/qa-m05-party-r15-client-B.log`、`/tmp/qa-m05-party-r15-hashes.txt`.
## hx90 组队成员离队与解散复核 r18–r19（2026-12-10）

`/tmp/zircon-m05-leave-r18`（`System.db` canonical、`Users.db` 取自 M09 快照）与 `/tmp/zircon-m05-leave-r19`（修复后）各启动唯一 loopback ServerCore，运行 DLL 位于各自目录，`strace` 记录本目录数据库、仅监听 `127.0.0.1:17000/17001`。普通 QaDecA/B 默认 legacy EI UI、独立 Xvfb 登录。

两轮均以 A 悬停 B 按 Ctrl+G 邀请（B 先点组队窗权限热区开启 `AllowGroup`），B 接受后双方各收两条 `GroupMember`。r18 中 B 点击组队窗“离队”热区：A/B 分别收到 2/1 条 `GroupRemove`，但 B 的组队窗仍显示 `QaDecA`（服务端已解散队伍）——登记 BUG-013。修复 `OnGroupRemove` 对本地 `_playerObjectID` 的移除后，r19 同样操作 B 窗口不再出现 `QaDecA`，A 窗口收起。

结论：组队“成员离队 → 双方 GroupRemove → 队伍解散”链路与本地列表清理取得直接证据，记窄范围 `PASS`；BUG-013 `FIXED_VERIFIED`。仍 `BLOCKED`：队长踢人、队长转移、离队提示文本、邀请超时/撤销、组队频道与经验分配、LFG、实例限制。未使用 GM、协议注入或人工改库；两轮结束 `System.db` 均为 `511595c3…dda865`，r19 一次性 `Users.db` 为 `f7e2a7a4…2cf1601b`；服务、双客户端、Xvfb 与目标端口清理，双端退出码 0。

证据：`/tmp/qa-m05-leave-r18-client-A.log`、`/tmp/qa-m05-leave-r18-client-B.log`、`/tmp/qa-m05-leave-r18-b-after-leaveclick.png`、`/tmp/qa-m05-leave-r19-b-invite2.png`、`/tmp/qa-m05-leave-r19-b-after-leave.png`、`/tmp/qa-m05-leave-r19-client-A.log`、`/tmp/qa-m05-leave-r19-client-B.log`、`/tmp/qa-m05-leave-r19-server.strace`、`/tmp/qa-m05-leave-r19-hashes.txt`.

## hx90 组队频道消息与旁观者隔离 r22（2026-12-10）

用 `/tmp/zircon-m05-gchat-r22`（`System.db` canonical、`Users.db` 取自 r21 快照）启动唯一 loopback ServerCore；运行 DLL 位于该目录，`strace` 记录本目录数据库、仅监听 `127.0.0.1:17000/17001`。普通 QaDecA/B/C 以默认 legacy EI UI、`Xvfb :230/:231/:232`、独立 `XDG_DATA_HOME` 登录；三人同图同屏，A `(402,344)`、B `(402,345)`、C `(404,346)`。

B 的 `AllowGroup` 在本轮快照里仍为关闭：A 悬停 B 按 `Ctrl+G` 时 B 未收到 `S.GroupInvite`，A 仅收到一条 System 聊天（与既有 EXPECTED_REJECT 语义一致）。B 按 `G` 打开组队窗并点击权限热区（窗口 local 约 `(23,65)`，屏幕 `(295,188)`）后，A 再次 `Ctrl+G`，B 收到 `GroupInvite` 并显示邀请面板；B 点击“接受”后双方各收到两条 `GroupMember`，队伍成立。

A 按 `Enter` 打开聊天输入，输入原版组队前缀 `!!M05GROUP22` 并提交：A、B 均收到 `type=Group` 的聊天（B 聊天区显示 `QaDecA: M05GROUP22`，组队频道颜色），C 收到 0 条 Group 消息且聊天区为空。

结论：组队频道消息向队伍成员投递、且不泄漏给同屏非成员，取得直接证据，记窄范围 `PASS`。仍 `BLOCKED`：组队经验分配、踢人、队长转移、LFG、实例限制、组队频道开关/拒绝命令。未使用 GM、协议注入或人工改库；`System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 为 `3aa1552e…e58f04150`；服务、三客户端、Xvfb 与目标端口清理，三端退出码 0。

证据：`/tmp/qa-m05-gchat-r22-b-group-allow.png`、`/tmp/qa-m05-gchat-r22-b-invite2.png`、`/tmp/qa-m05-gchat-r22-a-groupmsg.png`、`/tmp/qa-m05-gchat-r22-b-groupmsg.png`、`/tmp/qa-m05-gchat-r22-c-groupmsg.png`、`/tmp/qa-m05-gchat-r22-client-A.log`、`/tmp/qa-m05-gchat-r22-client-B.log`、`/tmp/qa-m05-gchat-r22-client-C.log`、`/tmp/qa-m05-gchat-r22-server.strace`、`/tmp/qa-m05-gchat-r22-hashes.txt`.

## hx90 队伍成员右键与踢人/队长转移能力边界 r37（2026-12-10）

`/tmp/zircon-m05-kick-r37`（`System.db` canonical、`Users.db` 取自 r21 快照）唯一 loopback ServerCore；普通 `QaDecA`/`QaDecB`、legacy EI UI、`Xvfb :256/:257`。B 在组队窗勾选权限后 A `Ctrl+G` 邀请、B 接受，双方各 2 条 `GroupMember`，队伍成立；A 打开“队伍”窗口可见 `QaDecA`、`QaDecB` 两行与队伍名/队长标记。

在 A 的队伍窗口对 `QaDecB` 成员行做普通右键点击：无任何上下文菜单或新控件出现，仅原窗口。源码复核确认 `GodotClient/Controls/GroupDialog.cs` 没有踢人/转让按钮，`LibraryCore` 也没有 GroupKick/GroupTransfer 类客户端包（仅有 `GuildKickMember`）；服务端 `PlayerObject` 只有 `GroupInvite/GroupLeave` 等组队方法。即当前实现**不包含**“队长踢人”和“队长转移”功能。

结论：M05 新增 `KNOWN_LIMIT 1`——“组队踢人与队长转移未实现（UI/协议均无入口）”，不作为缺陷登记；离队提示、邀请超时、组队经验、LFG、实例限制仍未验收。未使用 GM、协议注入或人工改库；`System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 未变（`3aa1552e…58f04150`）；服务、双客户端、Xvfb 与端口清理，双端 `Alt+Q`/YES `(406,286)` 退出码 0。

证据：`/tmp/qa-m05-kick-r37-a-group.png`（队伍窗口与两成员）、`/tmp/qa-m05-kick-r37-a-rightclick.png`（成员行右键无菜单）、`/tmp/qa-m05-kick-r37-b-invite.png`、`/tmp/qa-m05-kick-r37-b-grouped.png`、`/tmp/qa-m05-kick-r37-client-A.log`、`/tmp/qa-m05-kick-r37-client-B.log`、`/tmp/qa-m05-kick-r37-server.strace`、`/tmp/qa-m05-kick-r37-hashes.txt`。

## hx90 组队经验前置未成立 r99（2026-12-11）

以 r46 同源一次性副本启动隔离服务，普通 QaDecA/B 默认 legacy 界面进入并保持相邻。B 按 `G` 打开组队窗并点击权限热区，客户端记录 `GroupSwitch`；随后 A 悬停相邻 B 附近并多次按 `Ctrl+G`，B 未收到 `GroupInvite`，双方未收到 `GroupMember`，队伍未成立。

由于队伍未建立，本轮未执行击杀与组队经验观察，也没有金币或物品变化；不判邀请或经验功能缺陷，M05 计数不变。操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-groupexp-r99-isolation.txt`、`/tmp/qa-groupexp-r99-a-world.png`、`/tmp/qa-groupexp-r99-b-groupwin.png`、`/tmp/qa-groupexp-r99-a.log`、`/tmp/qa-groupexp-r99-b.log`、`/tmp/qa-groupexp-r99-server.strace`、`/tmp/qa-groupexp-r99-hashes.txt`。

## hx90 组队经验前置复测未成立 r128（2026-12-11）

重复 r99 配方：普通 QaDecA/B 默认 legacy 界面相邻进入，B 按 `G` 并点击权限热区，客户端记录 `GroupSwitch`；A 用截图定位 B 姓名牌 `QaDecB` 中心约 `(545,337)`，分别在该点及上下相邻点位悬停后按 `Ctrl+G`，B 端始终未收到 `GroupInvite`，双方也没有 `GroupMember`。

因队伍未建立，未执行击杀与经验观察；不判邀请或经验功能缺陷，M05 计数不变。操作前核验 CWD、loopback 监听和数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-groupexp2-r128-isolation.txt`、`/tmp/qa-groupexp2-r128-a-world.png`、`/tmp/qa-groupexp2-r128-a.log`、`/tmp/qa-groupexp2-r128-b.log`、`/tmp/qa-groupexp2-r128-server.strace`、`/tmp/qa-groupexp2-r128-hashes.txt`。

## hx90 组队窗 LFG 发布 r159（2026-12-11）

普通 QaDecA 在 legacy 组队窗点击底部「寻找队伍」按钮，弹出 LFG 编辑器（含队伍名称、说明文本框与确定/取消/开关按钮）；名称字段预填一个随机队伍名。点击「确定」后，客户端收到 `GroupLFG` 列表更新，组队窗 LFG 区域出现一行条目，说明发布请求已被服务端接受并回传。

~~该轮记窄 `PASS`~~ — **r160 复测否定**：相同步骤下服务端没有发送 LFG 启用提示（`UpdateLFGStatus` 成功时会发 `GroupLFGEnabled` 系统消息），A/B 组队窗 LFG 列表均为空，r159 截图中被认作 LFG 的行无法复现。因此 r159 不计 PASS，仅保留“编辑器可打开、可点击确定”的 UI 观察。

## hx90 LFG 发布复测未成立 r160（2026-12-11）

普通 QaDecA/B 同时在线。A 打开组队窗点击「寻找队伍」，在 LFG 编辑器点击「确定」；随后 A 与 B 分别打开组队窗：两边 LFG 列表均为空，客户端没有收到服务端 LFG 启用提示，B 端仅收到登录时的 `GroupLFG` 列表包。说明本次提交流程未真正启用 LFG，或「确定」按钮被误判为取消。

该轮否定了 r159 的窄 PASS，不判 LFG 功能缺陷，M05 计数恢复为 +0；需要按编辑器源码核对「确定/开关」按钮实际语义后重做。操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-lfg2-r160-isolation.txt`、`/tmp/qa-lfg2-r160-a-group.png`、`/tmp/qa-lfg2-r160-b-group.png`、`/tmp/qa-lfg2-r160-a.log`、`/tmp/qa-lfg2-r160-b.log`、`/tmp/qa-lfg2-r160-server.strace`、`/tmp/qa-lfg2-r160-hashes.txt`。

## hx90 legacy 无 LFG 编辑器、现代启用未复现 r171（2026-12-11）

核对 `GroupDialog.ApplyLegacyEiLayout`：legacy 模式下第三个动作热区被重新绑定到 `OnLegacyLeaveClick`，源码注释明确「EI 没有 LFG 编辑器」，三个动作按钮同时被设为透明。因此 r159–r161 在 legacy 组队窗点击的位置实际触发离队动作，之前观察到的窗口不是 LFG 编辑器，LFG 发布在 legacy 皮肤下不可达。

改用 `--zircon-ui` 现代界面：`P` 打开组队窗（`G` 在现代界面是行会），组队窗约 `(392,172)–(632,596)`；点击 LFG 图标后「寻找队伍」编辑器出现（源码尺寸 318×196，诊断日志 `LfgDbg global=(0,0) size=(318,196)`）。按截图上 Enable 文字位置及其窗口偏移多次点击均未触发服务端启用提示，编辑器保持打开，未能确认提交。该轮只确认 legacy 限制与编辑器可达性，不新增 PASS 或 BUG，M05 计数不变；现代界面按钮命中仍待用窗口树坐标重做。

操作前核验 CWD、loopback 监听及数据库打开路径；诊断打印已还原并重新构建，`git diff` 为空；客户端与 10 分钟前的 legacy 客户端均退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-lfggen-r171-isolation.txt`、`/tmp/qa-lfggen-r171-editor.png`、`/tmp/qa-lfggen-r171-m-lfgedit.png`、`/tmp/qa-lfggen-r171-m-tab3.png`、`/tmp/qa-lfggen-r171-am4.log`、`/tmp/qa-lfggen-r171-server.strace`、`/tmp/qa-lfggen-r171-hashes.txt`。

## hx90 LFG 编辑器按钮无响应 BUG-021（2026-12-11）

现代界面可打开「寻找队伍」编辑器（诊断画布位置 `(0,0)`、318×196）；按住点击候选 Enable 与 Cancel 坐标未观察到新 `S.GroupLFG` 包或窗口关闭。客户端出站包未直接记录，命中情况和原因仍待确认；legacy 布局没有该编辑器。

登记 **BUG-021 OPEN**（P2，客户端 UI 命中，根因未定位），不修复、不回归；M05 BUG 计数 +1，PASS 不变。证据：`/tmp/qa-lfgcancel-r180-isolation.txt`、`/tmp/qa-lfgcancel-r180-ed.png`、`/tmp/qa-lfgcancel-r180-after1.png`、`/tmp/qa-lfgcancel-r180-after2.png`、`/tmp/qa-lfgcancel-r180-a.log`、`/tmp/qa-lfgcancel-r180-server.strace`、`/tmp/qa-lfghold-r179-a2.png`。

r181 追加：从 `(150,8)` 尝试拖动到约 `(600,300)`，截图中窗口位置不变。该观察不足以证明标题带已被命中，亦不能证明整个窗口不接收鼠标输入。证据 `/tmp/qa-lfgmove-r181-dragged.png`。

## hx90 完整窗口重测 r183（2026-12-12）

资源门连续十个每分钟样本达标后，以普通账号进入新的 loopback 一次性副本；核对服务进程 CWD、两个监听地址和两个实际数据库打开路径。将客户端窗口移至较大虚拟屏幕原点，截图完整覆盖 1280×768 窗口。打开现代 LFG 编辑器后点击可见 Cancel，编辑器关闭；重新打开后点击可见 Enable，编辑器关闭并收到新的 `GroupSwitch` 和 `Chat`。

该结果否定 BUG-021 按钮无响应的结论，标记 `INVALID`，M05 缺陷计数减一。此前截图发生屏幕裁切，点击坐标未可靠对应按钮；本轮未捕获 Chat 内容或第二客户端列表，因此不计 LFG 发布 PASS，加入/取消发布仍未验收。客户端退出码 0，服务与端口清理。证据：`/tmp/qa-lfg-r183-isolation.txt`、`/tmp/qa-lfg-r183-editor2.png`、`/tmp/qa-lfg-r183-after-cancel.png`、`/tmp/qa-lfg-r183-after-enable.png`、`/tmp/qa-lfg-r183-client.log`、`/tmp/qa-lfg-r183-server.strace`。

## hx90 LFG 双端列表尝试 r184（2026-12-12）

普通 A/B 使用完整可见窗口进入新的隔离副本。A 点击 LFG 编辑器 Enable 后收到 `GroupSwitch` 和 `Chat`；随后 B 打开组队窗，截图中 LFG 列表为空，日志只有登录时的 `GroupLFG`。尝试 Disable 后未取得可归因的取消回执；没有可点的列表行，加入未执行。

服务端 `BroadcastLFG` 仅向 `ReceiveUpdates` 的玩家发送 `GroupUpdate`，但本轮没有直接证明 B 的订阅状态或 A 的发布状态；不能判断空列表的原因，也不判缺陷或新增 PASS。运行前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务与端口清理。证据：`/tmp/qa-lfg-r184-isolation.txt`、`/tmp/qa-lfg-r184-b-list.png`、`/tmp/qa-lfg-r184-a-editor.png`、`/tmp/qa-lfg-r184-a.log`、`/tmp/qa-lfg-r184-b.log`、`/tmp/qa-lfg-r184-server.strace`。

## hx90 LFG 先打开列表后发布 r185（2026-12-12）

普通 A/B 使用完整可见窗口进入隔离副本。B 先按 `P` 打开组队窗并保持打开；随后 A 打开编辑器点击 Enable，A 收到新的 `GroupSwitch` 和 `Chat`。B 的列表截图仍为空，客户端日志没有新的 `GroupLFG` 或 `GroupUpdate`。B 的订阅出站包、A 的 Chat 文案和服务端发布状态均未直接记录，不能仅凭窗口打开断定订阅成功或判定缺陷；加入、关闭再重开列表和取消发布未覆盖。

资源门连续十分钟达标后启动；运行时核对 CWD、loopback 监听及两个数据库打开路径；双端退出码 0，服务与端口清理。本轮不新增 PASS 或 BUG。证据：`/tmp/qa-lfg-r185-isolation.txt`、`/tmp/qa-lfg-r185-b-before.png`、`/tmp/qa-lfg-r185-b-after.png`、`/tmp/qa-lfg-r185-a.log`、`/tmp/qa-lfg-r185-b.log`、`/tmp/qa-lfg-r185-server.strace`。

## hx90 LFG 入口对照与取消发布 r186（2026-12-12）

普通 A/B 进入隔离副本。A 在现代 LFG 编辑器点击 Enable 后，B 按 `P` 打开组队窗：列表为空，未收到新的 `GroupLFG`。B 关闭窗口后点击 HUD 组队按钮，收到新的 `GroupLFG`，列表显示 `QaDecA [01/04] PvE`。随后 A 点击 Disable，B 收到 `GroupUpdate`，列表行消失。该轮记发布可见及取消发布的窄 `PASS`；点击列表行后未取得可归因加入回执，加入未验收。

静态追踪显示现代组队快捷键直接 `WindowManager.Toggle`，绕过 `OpenGroupDialog()` 中的 `SendGroupNotify(true)`；HUD 组队入口调用 `OpenGroupDialog()`。结合入口对照登记 **BUG-022 OPEN**，M05 缺陷计数 +1。资源门连续十分钟达标后启动；核验 CWD、loopback 监听和数据库打开路径，双端退出码 0，服务与端口清理。证据：`/tmp/qa-lfg-r186-isolation.txt`、`/tmp/qa-lfg-r186-b-key.png`、`/tmp/qa-lfg-r186-b-groupbutton.png`、`/tmp/qa-lfg-r186-b-disabled.png`、`/tmp/qa-lfg-r186-a.log`、`/tmp/qa-lfg-r186-b.log`、`/tmp/qa-lfg-r186-server.strace`。
## hx90 LFG 加入请求及组队成员同步 r187（2026-12-12）

普通 QaDecA/B 在一次性副本中登录。A 启用 LFG；B 经 HUD 组队入口打开列表，看到 `QaDecA [01/04] PvE`，先勾选“允许组队”再点击队伍行。A 日志收到 `GroupRequest`。该包对应的系统提示未直接截取；源码显示它只提示队长由组队界面处理请求。A 随后通过普通“添加/邀请”控件输入 `QaDecB` 并提交；服务端识别该角色已有加入请求后完成组队。A、B 双端日志均收到 `GroupMember`，B 收到 `GroupUpdate`，最终截图显示两名成员且队伍状态为 `[02/04] PvE`。记加入请求和双端成员同步窄 `PASS`，M05 PASS +1。该操作路径是收到申请后由队长在邀请控件输入申请者角色名；独立的邀请弹窗接受/拒绝、超时、经验共享和实例限制未验收。

## hx90 普通组队邀请拒绝界面观察 r188（2026-12-12）

QaDecA/B 在新的 loopback 一次性副本正常登录；服务实际 CWD、`127.0.0.1:17000/17001` 和隔离 `System.db`/`Users.db` 打开路径已记录。A 经普通组队窗添加控件向 B 发起邀请，B 日志收到 `GroupInvite`，邀请面板显示 `QaDecA 邀请你组队` 和“接受/拒绝”。点击“拒绝”后面板关闭，未观察到任何 `GroupMember`/`GroupRemove`；A 端日志未出现新的 Chat 或成员包。由于没有出站 `GroupResponse` 可见日志，也无服务端拒绝记录，本轮只记拒绝 UI 关闭的观察，不判拒绝协议成功、PASS、EXPECTED_REJECT 或 BUG。此前 r15 已覆盖正常接受及组队成立。拒绝提示文案、队伍继续可邀请状态仍需直接证据。

本轮启动前的连续十分钟资源门样本没有保存到可审计证据，故记录为 **BLOCKED（运行门证据缺失）**，不计模块结果。服务、双客户端、Xvfb 已停止，17000/17001 无监听。证据：`/tmp/zircon-party-decline-r188.RtEpqf/qa-party-decline-r188-isolation.txt`、`qa-party-decline-r188-server.strace`、`a-godot.log`、`b-godot.log`、`qa-party-decline-r188-b-invite.png`、`qa-party-decline-r188-b-declined.png`、`evidence.sha256`。
## hx90 普通组队邀请拒绝重测未形成请求 r189（2026-12-12）

本轮先保存 11 个连续每分钟资源样本，load15 从 3.90 降至 2.29，CPU PSI some avg10 均为 0.00%；随后在新一次性副本启动 ServerCore。核验实际 CWD、loopback `127.0.0.1:17000/17001` 和隔离数据库打开路径，普通 QaDecA/B 均 `StartGame=Success`。A 的现代组队窗可见并输入 `QaDecB`；B 的 `P` 路径打开组队窗，但“允许组队”点击未改变为选中状态。重复提交后双方没有 `GroupInvite`、`GroupMember` 或 `GroupUpdate`，因此没有进入拒绝按钮分支。

本轮只记录为 **BLOCKED（UI 权限点击未形成邀请）**，不判邀请拒绝功能、不新增 PASS/BUG。服务、双客户端、Xvfb 已停止，17000/17001 无监听。证据：`/tmp/qa-party-decline-gate-r189-path.txt` 指向的 16 行门样本、`/tmp/zircon-party-decline-r189.afNx8e/resource-gate.log`、`qa-party-decline-r189-isolation.txt`、`qa-party-decline-r189-server.strace`、`a-godot.log`、`b-godot.log`、`evidence.sha256`。
## hx90 普通组队成员离队复测未建立队伍 r192（2026-12-12）

本轮保存连续 11 个有效每分钟资源样本，load15 `1.96→1.45`，CPU PSI some avg10 峰值 `1.94%`。新一次性 loopback 副本中普通 QaDecA/B 均登录成功；核验 ServerCore CWD、`127.0.0.1:17000/17001` 与隔离 `System.db`/`Users.db` 打开路径。A 的组队窗允许组队切换包可见，邀请输入框显示 `QaDecB`，但双方没有 `GroupInvite`、`GroupMember` 或 `GroupUpdate`。B 的权限窗口状态与控件操作无法稳定确认，未能建立队伍，因此没有执行离队操作。

本轮记 **BLOCKED（普通 UI 未形成邀请/队伍）**，不判离队清理逻辑，不增加 M05 计数。服务、双客户端及 Xvfb 已停止，目标端口释放。证据目录：`/tmp/zircon-party-leave-r192.XAl2pS/`，包括 `resource-gate.log`、`qa-party-leave-r192-isolation.txt`、`qa-party-leave-r192-server.strace`、`a-godot.log`、`b-godot.log`、界面截图及 `evidence.sha256`。

## 2026-12-20 continuous route handoff

- No new party or LFG interaction was run after M04. Existing real-client evidence remains authoritative: invite/accept/reject, leave cleanup fixes, legacy group channel, modern LFG publish/list/join narrow PASS, and BUG-022 for the modern shortcut not refreshing the list.
- No new M05 result is claimed. Existing counts and open scope remain unchanged. Continuing to M06.
