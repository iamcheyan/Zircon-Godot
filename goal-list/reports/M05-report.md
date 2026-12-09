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
