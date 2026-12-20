# M09 hx90 行会、行会仓库、行会战与攻城验收记录

## 当前结果（2026-12-06）

M09 保持 `BLOCKED`。客户端存在 GuildDialog 的创建、成员、仓库、行会战和城堡管理页面，但所有正向流程依赖未完成的 M00/M04/M07 前置、资金/成员/物品状态和多角色行会搭建。本轮没有使用 GM 搭台、没有创建行会、邀请成员、写公告、存取行会仓库、宣战或触发攻城。

源码可确认 UI 发送入口存在，例如创建页发送 `SendGuildCreate`，仓库页使用 `GridType.GuildStorage`，行会战页发送 `SendGuildWar`，城堡页发送攻城/城门/修理请求；这些静态入口不替代普通角色实机成员关系与权限证据。

故行会创建/拒绝、邀请与权限、仓库持久化、同行会免伤、行会战和攻城均未验收；未登记 BUG。

## 证据与边界

- `GodotClient/Controls/GuildDialog.cs`：创建、仓库、行会战与城堡操作控件。
- 目标卡前置：M00、M04、M07；当前均未形成完整通过门。
- 本轮只做源码与目标卡边界核对，没有启动服务或客户端，没有修改数据库。
## hx90 legacy 裸 F 行会窗口入口（2026-12-08）

QaDecA 普通 legacy UI 裸按 `F` 后，截图显示「行会」窗口及「帮派/行会」页签、创建/管理/成员/仓库控件；再次按 `F` 后窗口关闭，世界/HUD 恢复。入口打开/关闭子项 PASS；未点击任何创建、管理、成员、仓库、行会战或城堡操作，未发送这些功能请求，不能据此判定成员关系或权限流程通过。

M09 模块继续 `BLOCKED`：M00/M04/M07、资金与成员前置尚未满足；创建/拒绝、邀请与权限、仓库持久化、同行会免伤、行会战和攻城仍未验收。

证据：`/tmp/qa-r65-a-guild-before.png`、`/tmp/qa-r65-a-guild-open.png`、`/tmp/qa-r65-a-guild-closed.png`；`GodotClient/Scripts/GameScene.cs:11993-11996`；ServerCore `2457631`、QaDecA `2458755`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 普通 QaDecA 行会创建资金边界复核 r1（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，以普通 `QaDecA`（`Admin=False`）、现代 `--zircon-ui`、`Xvfb :162` 和独立 `XDG_DATA_HOME=/tmp/qa-m09-guild-reject-r1-data` 登录。服务端 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，`strace` 直接记录打开隔离 `Database/System.db` 与 `Database/Users.db`。普通按 `G` 打开行会创建页，截图显示创建名输入框、金币选项、成员/仓库附加数均为 0、总成本 `7,500,000`。

普通键盘输入临时名 `QaGuildRejectR1`，截图确认名称尾部可见且成本未变；普通点击“创建行会”后客户端日志记录 `GuildCreate`，随后收到 `Chat`。创建窗仍留在创建页，没有行会名称/成员页；关闭窗口后截图没有可读的资金拒绝消息，背包也未显示可读的 QaDecA 当前金币数值。服务端源码 `PlayerObject.GuildCreate` 在金额不足时发送 `GuildNeedGold` 后返回，但本轮无法独立确认当前金币数或读出返回文案。

结论：记录普通创建页与一次创建请求/聊天回包边界；由于金币数值和拒绝文案不可辨，不把本轮记为 `EXPECTED_REJECT`，也不判建会成功或 BUG。M09 计数不变，创建/拒绝、成员、仓库、行会战与攻城继续 `BLOCKED`。未使用 GM、协议注入或人工改库，未观察到行会成员关系变化。结束 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` SHA-256 为 `612cea0d7ec5f6d05ff9db1582dcc66fabe6fd25d291b2d2c9d631701c2807f5`；服务、客户端、Xvfb 与目标端口已清理。

证据：`/tmp/qa-m09-guild-reject-r1-screens/guild-open-stable.png`、`guild-name-filled.png`、`guild-after-create.png`、`guild-closed-after-result.png`、`inventory-after-guild.png`、`/tmp/qa-m09-guild-reject-r1-events.txt`、`/tmp/qa-m09-guild-reject-r1-run.txt`、`/tmp/qa-m09-guild-reject-r1-server.strace`、`server.log`、`client-m09-guild-reject-r1.log`。

## hx90 legacy 行会窗口无创建入口复核 r29（2026-12-10）

用 `/tmp/zircon-m09-guild-r29`（`System.db` canonical、`Users.db` 取自 r27 快照）启动唯一 loopback ServerCore；普通 `QaDecA`（`402,344`）、legacy EI UI、`Xvfb :247`，`strace` 记录本目录数据库、仅监听 `127.0.0.1:17000/17001`。

裸按 `F` 打开「行会」窗口：标题“行会”、页签 `문파`，内容区为空列表，底部两行共 8 个韩文按钮（公告事项/修改公告/删除门派/解散门派；门员列表/门派聊天/职位修改/同盟解除）。逐字复核按钮行（3 倍放大）确认第二行第二个是 `문파 챗팅`（门派聊天），窗口内**没有名称输入框与创建按钮**。这解释了 r1 在 legacy 下无法形成创建请求：创建入口只存在于现代 `--zircon-ui` 行会页（r17 已见费用 7,500,000 与“创建行会”按钮）。

结论：M09 legacy 创建入口 `BLOCKED`（UI 缺失，不判缺陷——现代 UI 有该入口，原版入口可能依赖 NPC/脚本），r17 的现代 UI 创建拒绝文案仍不可读；计数不变。未使用 GM、协议注入或人工改库；`System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 未变（`0695e7bf…cfccc1`）；服务、客户端、Xvfb 与端口清理，客户端 `Alt+Q`/YES `(406,286)` 退出码 0。

证据：`/tmp/qa-m09-guild-r29-a-open.png`、`/tmp/qa-m09-guild-r29-a-tab.png`、`/tmp/qa-m09-guild-r29-buttons.png`、`/tmp/qa-m09-guild-r29-client-A.log`、`/tmp/qa-m09-guild-r29-server.strace`、`/tmp/qa-m09-guild-r29-hashes.txt`。

## 2026-12-20 continuous route handoff

- No guild or conquest state path was run after M08. Existing evidence remains authoritative: legacy guild window entry and the modern creation attempt with the documented 7,500,000 cost, while funding, member permissions, guild storage, guild war and conquest remain blocked.
- No new M09 result is claimed. Continuing to M10.
