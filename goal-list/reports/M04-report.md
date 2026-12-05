# M04 hx90 三客户端聊天与社交验收记录

## 当前续测状态（2026-12-05）

| 项目 | 当前结果 | 公开证据 |
|---|---|---|
| M00 运行态 | PASS（维持） | [续测 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-04-hx90-r01/README.md) |
| M04 双向私聊、旁观、好友、原黑名单拦截 | PASS（既有记录） | [基线私聊报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-chat/2026-12-04-hx90-pc-whisper/README.md) |
| M04 邮件发送 | IN_FIX：页切换后的失效控件闭包已修复并构建通过；实机回归待安全重登 | [运行时缺陷 r06](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-05-hx90-r06/README.md) / [修复构建状态 r07](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-05-hx90-r07/README.md) |
| M04 黑名单移除/解除后私聊 | 移除 PASS；恢复 BLOCKED | [黑名单复测 r04](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-04-hx90-r04/README.md) |
| M04 跨地图频道/私聊 | BLOCKED；普通路线尚未完成，异图聊天未开始 | [路线续测 r03](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-05-hx90-r03/README.md) |

## 邮件缺陷修复状态

`GodotClient/Controls/CommunicationDialog.cs` 现将金币输入框保存在 `_gold` 字段；`ShowPage()` 清除旧引用，发送回调和按钮校验读取当前页面控件。这样重建写邮件页后，常驻发送按钮不再捕获已释放的旧输入框。

`dotnet build GodotClient/ZirconClient.csproj`：成功，0 errors、6 warnings。代码提交 `bc34a7e6e8f14f537070b4249d1be5124e50b825`。QaDecB 仍运行旧进程；当前工具环境没有可安全重登的受保护启动输入，未读取凭据，故未重启 B，也未声称 `MailSend` 修复通过。

没有公开原始客户端日志或截图。服务端与 A/C 没有重启。

## 历史记录

2026-12-03 的运行门、交接及早期 M04 结果保留于[上一版完整记录](https://github.com/iamcheyan/Zircon-Godot/blob/c4bfcff985988b7567324b5fabe22397edf0ac75/goal-list/reports/M04-report.md)；各轮执行摘要见[本地运行日志](run-log-2026-12-03.md)。
