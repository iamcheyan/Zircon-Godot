# 缺陷总台账（BUGS）

> **只登记真实缺陷（`BUG`）**。正常规则拒绝（`EXPECTED_REJECT`）和已知数据清洗口径（`KNOWN_LIMIT`）写在各自模块报告里，不要混进本台账。

## 严重度定义

- **P0（致命）**：服务端崩溃/死循环、客户端闪退、刷钱/复制物品/吞装备、数据损坏或重登回滚、账号/权限越权。
- **P1（阻断）**：核心多人或单人主流程无法走通（如无法交易、无法组队、收不到邮件、按钮点不到、技能发不出、过图卡死）。
- **P2（一般）**：UI 显示错乱/文字截断/图标错位、状态刷新延迟需重开面板、非致命同步瑕疵。

## 状态定义

`OPEN`（待处理） → `IN_FIX`（修复中） → `FIXED_VERIFIED`（已当场修完并按原玩家路径复测通过） / `NEEDS_DB_DECISION`（疑似数据缺陷，待人工确认是否动库） / `WONT_FIX`（产品决定不修）。

---

## 缺陷索引表

| 编号 | 严重度 | 模块 | 根因层 | 一句话症状 | 状态 | 发现日期 |
|---|---|---|---|---|---|---|
| BUG-001 | P2 | M12 稳定性 | 服务端规则（广播节流） | 主循环每轮无条件 `CalculateLights()` → 浮点 `DayTime` 几乎每轮变化 → 每次 `Broadcast(S.DayChanged)`，全服持续收到昼夜更新 | `OPEN` | 2026-12-05 |
| BUG-002 | P2 | M04 邮件 | 客户端 UI（闭包生命周期） | 切换通信页后发送回调读取已释放的 `LineEdit`，邮件请求未发出 | `IN_FIX` | 2026-12-05 |
| BUG-003 | P2 | M16 技能对账 | 数据层（待决） | 非 live System.db 副本中的技能/技能书职业字段与官网道士分类出现候选冲突 | `NEEDS_DB_DECISION` | 2026-12-05 |

---

## 缺陷详情记录（按模板逐条追加）

<!-- 复制以下模板追加新缺陷：

### BUG-001 [P1] [M06] 简短标题
- **状态**：`OPEN`
- **所属模块与用例**：`M06 / T-04`
- **根因层（初判）**：输入 / 客户端 UI / 协议收发 / 服务端规则 / 持久化（选填）
- **环境与角色**：端口 `xxxx`，角色 `QaAlpha`（地图 X,Y）+ `QaBeta`（地图 X,Y）
- **复现步骤**：
  1. ...
  2. ...
- **预期结果**：...
- **实际结果**：...
- **证据路径**：
  - 截图前：`goal-list/reports/shots/M06/T04-A-before.png`
  - 截图后：`goal-list/reports/shots/M06/T04-A-after.png`、`goal-list/reports/shots/M06/T04-B-after.png`
  - 日志摘要：贴 2–5 行最关键的客户端/服务端日志
- **修复与复测记录**（修复时填写）：改动文件、构建结果、复测截图路径

-->

### BUG-001 [P2] [M12] 昼夜光照每轮广播，三端累计约 1.6 万条 DayChanged
- **状态**：`OPEN`
- **所属模块与用例**：`M12 / T-06`（并发长稳的资源与日志观察项）
- **根因层（初判）**：服务端规则 / 广播节流
- **环境与角色**：loopback `127.0.0.1:7000`，普通 QA 角色 `QaDecB`（比奇县，`[405,349]` 附近）；三端 A/B/C 同时在线
- **复现步骤**：
  1. 保持服务端与任一普通客户端在线，不进行任何操作。
  2. 统计客户端日志中的 `DayChanged` 入队条数，间隔 5 秒再统计一次。
- **预期结果**：昼夜状态仅在跨时段边界（黎明/白天/黄昏/夜晚）或明显光照变化时广播，频率应为分钟级。
- **实际结果**：5 秒内新增 5 条（约 1 次/秒）；`client-A.log`、`client-B.log`、`client-C.log` 各累计约 15,856 条。
- **证据路径**：
  - 日志摘要：`client-B.log` 连续出现 `[Net] 入队: DayChanged`；`grep -c DayChanged` = 15838（测量时）。
  - 源码：`ServerLibrary/Envir/SEnvir.cs:1579`（主循环无条件调用 `CalculateLights()`）、`:1950-1991`（浮点插值出 `newLightLevel`）、`:370-380`（`DayTime` setter 变化即 `Broadcast(new S.DayChanged)`）。
- **修复与复测记录**：待处理。建议按时间边界或量化阈值节流（例如仅在 `TimeOfDay` 变化或光照变化超过 1/64 时广播）。

### BUG-002 [P2] [M04] 写邮件页切换后发送按钮访问已释放输入框
- **状态**：`IN_FIX`
- **所属模块与用例**：`M04 / 邮件发送`（离开写邮件页再返回后发送）
- **根因层（确认）**：客户端 UI / 发送按钮闭包捕获页内输入控件的生命周期
- **环境与角色**：hx90 loopback `127.0.0.1:7000`，普通角色 `QaDecB`；A/B/C 三端保持在线
- **复现步骤**：打开通信窗口的“写邮件”页 → 切到收件箱或黑名单页 → 返回“写邮件” → 填入合成测试内容并点击发送。
- **预期结果**：发送校验正常完成并发送邮件请求。
- **实际结果**：`CommunicationDialog.IsMailSendValid` 读取已释放的 `Godot.LineEdit` 时抛 `ObjectDisposedException`；客户端 B 的 `MailSend` 入队数仍为 0。
- **证据路径**：运行时异常摘要见 [M04 r06](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-05-hx90-r06/README.md)；修复构建状态见 [M04 r07](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-05-hx90-r07/README.md)。源码：`ShowPage()` 释放页控件；发送回调改为读取当前 `_gold` 字段，不再捕获已释放的局部控件。
- **修复与复测记录**：提交 `bc34a7e6e8f14f537070b4249d1be5124e50b825`；`dotnet build GodotClient/ZirconClient.csproj` 成功（0 errors，6 warnings）。QaDecB 尚未重启，运行时复测待受保护的重登来源；保持 `IN_FIX`。

### BUG-003 [P2] [M16] 技能职业与技能书候选映射待数据决策
- **状态**：`NEEDS_DB_DECISION`
- **所属模块与用例**：`M16 / T-01、T-02`（61 项技能与技能书）
- **根因层（初判）**：System.db 数据层 / 官网候选映射待确认
- **环境与角色**：仅分析非 live 的一次性 `System.db` 副本，版本 `2026.10.18.8`；未访问 live DB、未操作角色。
- **复现/对账步骤**：把官网技能分类与副本 `MagicInfo.RequiredClass` 对照，再按英文名连接 `ItemInfo` 中的 `Book` 条目。
- **预期结果**：白名单技能职业、MagicInfo 与对应技能书职业/学习等级关系一致。
- **实际结果**：官网分类为战/法/道 `13/26/22`，副本 RequiredClass 分布为 `14/27/20`。按英文名精确连接 55 个技能书/MagicInfo 项，其中 1 个职业字段不一致、3 个首级学习等级不同。官网将两个道士条目的 Index 显示为“候选/待复核”，对应副本职业字段不是道士；原始本地 `skills.json` 缺失，无法确认索引归属。
- **证据路径**：公开脱敏汇总 [M16 r03](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-05-hx90-r03/README.md)。原始导出留在受限本机目录，未提交或公开。
- **修复与决策记录**：未改数据库或代码。需根据原始白名单映射决定是否修正数据；不得将候选映射差异直接当成已确认 BUG。
