# PC 经典客户端 · 行会与邮件实测

使用 800×600 经典界面、隔离的 `127.0.0.1:7000` 服务端，以及两个独立测试账号的角色 `NpcAudit` 和 `MailTest`。建会使用 GM 命令，其余列出的操作通过游戏窗口完成。

## 行会

- `NpcAudit` 退出新手行会后，通过 `@createguild NpcAuditGuild` 创建测试行会。`MailTest` 第一次拒绝邀请，第二次接受。双方收到相应的行会数据，重登后成员名单显示两人。
- 会长提交公告 `QA notice verified` 后，两个客户端都收到 `GuildNoticeChanged`，测试存档也记录了公告。会长随后移除 `MailTest`，名单保留 `NpcAudit`，被移除的角色收到清空行会状态的 `GuildInfo`。
- 复现并修复两处名单显示问题。登录进场前收到的行会快照会被丢弃，入会增量更新又会覆盖整张名单。现在启动时按序补发快照，平时按成员 ID 合并变更。

[邀请确认](01-guild-invite.png) · [重登后的成员名单](02-guild-roster-after-login.png) · [移除成员后的名单](03-guild-roster-after-removal.png)

## 邮件

- 双向在线文本邮件通过。最新客户端从邮件详情点击「回复邮件」，正确带入收件人和主题，对方收到 `MailNew`。
- `MailTest` 离线时，`NpcAudit` 发出附带 125 金币的邮件。修复后重新登录，`MailList` 恢复了离线邮件。非安全区领取被服务器拒绝。进入比奇安全区后点击金币附件，收到 `CurrencyChanged` 和 `MailItemDelete`，存档确认收件人余额从 **0 增至 125**。领取后可删除该邮件。
- 修复进场前丢失的邮件列表、填写收件人后发送按钮不启用、金币输入框被裁切、邮件详情的按钮重叠，以及详情领取后回复和删除按钮重复绑定的问题。金币附件金额现在显示在详情里。

[在线收件](04-online-mail.png) · [撰写金币邮件](05-compose-with-gold.png) · [离线邮件的 125 金币](06-offline-gold-mail.png) · [领取后](07-gold-claimed.png) · [回复界面](08-reply.png)

## 回归与范围

- `dotnet build GodotClient/ZirconClient.csproj` 成功，0 错误、6 个既有编译警告。
- `godot-mono --headless --path GodotClient --script res://Tests/CommunicationMailChecks.cs` 的 14 个断言通过。Godot 无头进程退出时仍有资源清理警告。
- 经典行会窗仍有韩文底图按钮，未提供公告阅读和资金操作入口。退会通过命令验证，经典退会按钮的服务端处理缺失。行会仓库、盟主转让和解散不在本次通过项内。邮件物品附件和批量领取未实测。
