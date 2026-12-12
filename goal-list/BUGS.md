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
| BUG-008 | P1 | M13 键位绑定 | 客户端输入路由 | 现代键位设置窗口选中条目后重绑定键被全局 GameScene 输入门控吞掉 | `FIXED_VERIFIED` | 2026-12-10 |
| BUG-001 | P2 | M12 稳定性 | 服务端规则（广播节流） | 主循环每轮无条件 `CalculateLights()` → 浮点 `DayTime` 几乎每轮变化 → 每次 `Broadcast(S.DayChanged)`，全服持续收到昼夜更新 | `OPEN` | 2026-12-05 |
| BUG-002 | P2 | M04 邮件 | 客户端 UI（闭包生命周期） | 切换通信页后发送回调读取已释放的 `LineEdit`，邮件请求未发出 | `FIXED_VERIFIED` | 2026-12-11 |
| BUG-003 | P2 | M16 技能对账 | 数据层（待决） | 非 live System.db 副本中的技能/技能书职业字段与官网道士分类出现候选冲突 | `NEEDS_DB_DECISION` | 2026-12-05 |
| BUG-004 | P2 | M16 物品对账 | 数据层（待决） | 10 个 source-confirmed 白名单物品索引未出现在非 live ItemInfo 副本；live 等价未核实 | `NEEDS_DB_DECISION` | 2026-12-06 |
| BUG-005 | P2 | M16 地图刷怪对账 | 数据层（待决） | 两个逐图刷新总量与非 live RespawnInfo 合计相差 21 | `NEEDS_DB_DECISION` | 2026-12-06 |
| BUG-006 | P2 | M16 怪物对账 | 数据层（待决） | 三个官网怪物条目没有直接 zircon_index；候选映射不完整 | `NEEDS_DB_DECISION` | 2026-12-06 |
| BUG-007 | P2 | M16 NPC 对账 | 数据层（待决） | 230 个 NPC 索引与地图代码命中；3 个官网坐标与副本 PointRegion 中心不一致 | `NEEDS_DB_DECISION` | 2026-12-06 |
| BUG-014 | P2 | M10 排行榜 | 客户端网络事件未接线 | 按名搜索返回的 `S.RankSearch` 无订阅者，搜索结果行永不显示 | `FIXED_VERIFIED` | 2026-12-10 |
| BUG-019 | P2 | M04 屏蔽名单 | 客户端网络事件生命周期 | 登录包携带的屏蔽名单在 GameScene 订阅前发出，重登后屏蔽页为空，无法查看或移除已有屏蔽 | `OPEN` | 2026-12-11 |
| BUG-020 | P2 | M02 物品锁定 | 服务端校验缺口（静态） | 交易加入物品只校验绑定/可交易，不校验 `Locked`，而丢弃、出售、分解与删除均拒绝锁定物品 | `OPEN` | 2026-12-11 |
| BUG-021 | P2 | M05 组队/LFG | 测试坐标错误 | r183 在完整窗口中点击 Cancel 成功关闭，Enable 后收到 GroupSwitch 和 Chat；此前截图裁切导致坐标归因不可靠 | `INVALID` | 2026-12-11 |
| BUG-022 | P2 | M05 组队/LFG | 客户端快捷键路由 | 现代组队快捷键直接切换窗口而不请求 LFG 列表，HUD 入口可刷新并订阅 | `OPEN` | 2026-12-12 |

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
- **状态**：`FIXED_VERIFIED`
- **所属模块与用例**：`M04 / 邮件发送`（离开写邮件页再返回后发送）
- **根因层（确认）**：客户端 UI / 发送按钮闭包捕获页内输入控件的生命周期
- **环境与角色**：hx90 loopback `127.0.0.1:7000`，普通角色 `QaDecB`；A/B/C 三端保持在线
- **复现步骤**：打开通信窗口的“写邮件”页 → 切到收件箱或黑名单页 → 返回“写邮件” → 填入合成测试内容并点击发送。
- **预期结果**：发送校验正常完成并发送邮件请求。
- **实际结果**：`CommunicationDialog.IsMailSendValid` 读取已释放的 `Godot.LineEdit` 时抛 `ObjectDisposedException`；客户端 B 的 `MailSend` 入队数仍为 0。
- **证据路径**：运行时异常摘要见 [M04 r06](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-05-hx90-r06/README.md)；修复构建状态见 [M04 r07](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m04-followup/2026-12-05-hx90-r07/README.md)。源码：`ShowPage()` 释放页控件；发送回调改为读取当前 `_gold` 字段，不再捕获已释放的局部控件。
- **修复与复测记录**：提交 `bc34a7e6e8f14f537070b4249d1be5124e50b825`；`dotnet build GodotClient/ZirconClient.csproj` 成功（0 errors，6 warnings）。QaDecB 尚未重启，运行时复测待受保护的重登来源；保持 `IN_FIX`。
- **复测（2026-12-11，r131）**：普通 QaDecA 隔离副本打开通信窗口写邮件页，切到收件箱再切回写邮件，填写收件人 `QaDecB`、主题 `TabBug`、正文后点击发送；客户端 `MailSend` 正常入队，周期保存副本中 B 账户出现 `subject=TabBug opened=False` 邮件，未再出现释放控件异常。按 legacy 通信窗口路径标记 `FIXED_VERIFIED`；现代皮肤同页未单独复测。

### BUG-003 [P2] [M16] 技能职业与技能书候选映射待数据决策
- **状态**：`NEEDS_DB_DECISION`
- **所属模块与用例**：`M16 / T-01、T-02`（61 项技能与技能书）
- **根因层（初判）**：System.db 数据层 / 官网候选映射待确认
- **环境与角色**：仅分析非 live 的一次性 `System.db` 副本，版本 `2026.10.18.8`；未访问 live DB、未操作角色。
- **复现/对账步骤**：把官网技能分类与副本 `MagicInfo.RequiredClass` 对照，再按英文名连接 `ItemInfo` 中的 `Book` 条目。
- **预期结果**：白名单技能职业、MagicInfo 与对应技能书职业/学习等级关系一致。
- **实际结果**：alignment 有 59 条 source-confirmed、2 条 candidate-only；官网技能职业分布为战/法/道 `13/26/22`，副本 RequiredClass 为 `14/27/20`。按英文名精确连接 55 个 Book/MagicInfo 项，其中 1 个职业字段不一致、3 个首级学习等级不同；另有技能记录的候选归属冲突。上述均来自非 live 副本，不能据此判定 live 数据错误。
- **证据路径**：本地 JSON 对账汇总见 [M16 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-06-hx90-r01/README.md)。原始导出和精确行级决策清单留在受限本机目录，未提交或公开。
- **修复与决策记录**：未改数据库或代码；需由数据所有者确认职业与索引归属后再决定是否修库。
### BUG-004 [P2] [M16] source-confirmed 物品映射缺于非 live 副本
- **状态**：`NEEDS_DB_DECISION`
- **所属模块与用例**：`M16 / T-01、T-02`（ItemInfo 白名单与获取关系）
- **根因层（初判）**：System.db 数据层 / 版本等价待确认
- **环境与角色**：只读非 live `System.db` 副本，版本 `2026.10.18.8`；未读取 live DB、未操作角色。
- **实际结果**：366 条官网物品有索引、311 个唯一索引，241 个出现在副本 ItemInfo；70 个未命中。47 条 source-confirmed 映射中有 10 条未命中；其余 60 个缺失索引仍是候选/未确认。
- **证据路径**：[M16 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-06-hx90-r01/README.md)。精确名称与索引仅留在本机受限摘要。
- **修复与决策记录**：未修改数据库；先确认副本与目标数据源的版本等价，再决定是否修库。

### BUG-005 [P2] [M16] 官网逐图刷新计数与副本不一致
- **状态**：`NEEDS_DB_DECISION`
- **所属模块与用例**：`M16 / T-01、T-02`（地图与刷怪数据）
- **根因层（初判）**：官网逐图汇总或 System.db 数据层，待决
- **环境**：只读非 live `System.db` 副本与用户提供的本地官网 JSON；未读取 live DB。
- **实际结果**：官网 `totalSpawns` 与副本 RespawnInfo Count 合计均为 70,664；官网逐图 `totalMobCount` 合计 70,685，差额 21，集中在两个地图行。
- **证据路径**：[M16 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-06-hx90-r01/README.md)。逐图明细留在本机受限摘要。
- **修复与决策记录**：未改数据库；由数据所有者确认逐图来源与汇总口径。

### BUG-006 [P2] [M16] 三个官网怪物条目缺少直接索引
- **状态**：`NEEDS_DB_DECISION`
- **所属模块与用例**：`M16 / T-01、T-02`（怪物、刷怪与掉落映射）
- **根因层（初判）**：官网白名单与 MonsterInfo 身份映射待确认
- **环境**：只读非 live `System.db` 副本与本地官网 JSON；未读取 live DB。
- **实际结果**：三个官网怪物条目没有直接 `zircon_index`；一个只有指向现有 MonsterInfo 项的候选映射，另两个没有 alignment 候选，且其英文名未与副本 MonsterName 精确匹配。没有自行指定索引。
- **证据路径**：[M16 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-06-hx90-r01/README.md)。具体别名留在本机受限摘要。
- **修复与决策记录**：未改数据库；需确认别名及实际 MonsterInfo 身份。

### BUG-007 [P2] [M16] 官网 NPC 坐标与副本区域中心有差异
- **状态**：`NEEDS_DB_DECISION`
- **所属模块与用例**：`M16 / T-01`（NPC 索引、地图与位置对账）
- **根因层（初判）**：官网位置数据与 MapRegion 数据来源/版本待确认
- **环境**：只读非 live `System.db` 副本与本地官网 JSON；未读取 live DB。
- **实际结果**：230/230 NPC 索引命中，230/230 地图代码匹配，且没有缺失 Region 引用；227/230 官网坐标与 PointRegion 中心一致，另外 3 条坐标不同。
- **证据路径**：[M16 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m16-static-review/2026-12-06-hx90-r01/README.md)。精确 NPC ID 与坐标差留在本机受限摘要。
- **修复与决策记录**：未改数据库；先确认 PointRegion 中心与官网 NPC 位置字段是否表示同一坐标。

### BUG-008 [P1] [M13] 现代键位设置窗口重绑定键未到达对话框
- **状态**：`FIXED_VERIFIED`
- **所属模块与用例**：`M13 / T-02`（`ConfigDialog` → `KeyBindDialog` 键位修改与持久化）
- **根因层（确认）**：客户端输入路由。`GameScene._Input` 在 `KeyBindDialog._GuiInput` 之前处理全局 Escape、窗口快捷键和可见窗口早退；自绘 `DXControl` 不取得 Godot 原生键盘焦点，因此选中条目后 F24/F12 不能修改绑定。
- **环境与角色**：hx90 唯一 loopback `127.0.0.1:17000/17001`；隔离 CWD `/tmp/zircon-m00-isolated.VguFtc`；普通 `QaDecA`、`--zircon-ui`、`Xvfb :150`、独立 `XDG_DATA_HOME=/tmp/qa-m13-keybind-r2-data`。
- **复现步骤（修复前）**：打开“配置→界面→快捷键设置”→鼠标选中 `MenuWindow` 行→发送 F24 或 F12。
- **预期结果**：选中行显示新键位，Apply 写入 `ZirconKeyBinds.ini`，新键位触发对应菜单动作。
- **实际结果（修复前）**：行保持 `[N]`，无键位更新或配置文件写入；事件被 `GameScene._Input` 的全局路由/窗口门控吞掉。
- **修复**：`GodotClient/Scripts/GameScene.cs` 在全局键位分支前将事件交给最上层可见 `KeyBindDialog`；非 Escape 键由对话框消费，Escape 先恢复条目再走统一关闭路径。
- **复测结果**：`dotnet build GodotClient/ZirconClient.csproj --no-restore` 为 0 errors/6 warnings；普通 UI 将 `MenuWindow` 改为 `Alt+F12` 后 Apply 写入隔离 `ZirconKeyBinds.ini`，Alt+F12 打开菜单；Defaults/Apply 恢复 `Key1=78 (N)`，同一目录重启后 Alt+F12 不响应、N 打开菜单。ServerCore 实际 DB 路径由 strace 证实，未操作角色资产。
- **证据路径**：`/tmp/qa-m13-keybind-r2-screens/menu-binding-f12.png`、`menu-alt-f12.png`、`keybind-defaults.png`、`alt-f12-rejected.png`、`n-opens-menu.png`、`readback-alt-f12-final.png`、`readback-n-final.png`、`/tmp/qa-m13-keybind-r2-run.txt`、`/tmp/qa-m13-keybind-r2-server.strace`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m13-keybind-r2.log`、`client-m13-keybind-r2-readback.log`。

### BUG-009 [P1] [M06] 收到交易请求时确认面板不可见
- **状态**：`FIXED_VERIFIED`
- **所属模块与用例**：`M06 / T-01`（交易请求、接受/拒绝）
- **根因层（确认）**：客户端 UI 可见性。`TradeDialog` 构造时继承 `DXWindow` 的 `Visible=false`；`ShowRequest()` 只把确认面板加到该窗口内部，从未打开窗口，因此对方收到 `S.TradeRequest` 后窗口与接受/拒绝按钮都不显示。
- **环境与角色**：hx90 唯一 loopback `127.0.0.1:17000/17001`；隔离 CWD `/tmp/zircon-m06-trade-r10`；普通 `QaDecA`/`QaDecB`、默认 legacy EI UI、`Xvfb :208/:209`、独立 `XDG_DATA_HOME`。
- **复现步骤（修复前）**：A、B 相邻且互相对向（A `(402,344)` 朝下，B `(402,345)` 朝上），B 执行 `@allowtrade` 后 A 按 `C` 发送交易请求。
- **预期结果**：B 出现“QaDecA 请求交易”确认面板，可接受或拒绝。
- **实际结果（修复前）**：B 客户端日志出现 `[Net] 入队: TradeRequest`，但画面无任何确认面板或交易窗口，玩家无法回应；A 收到“你已将交易申请发送给QaDecB...”。
- **修复**：`GodotClient/Controls/TradeDialog.cs` 的 `ShowRequest()` 在挂载面板后调用 `WindowManager.Open(this, ...)` 显示交易窗；拒绝分支同时关闭该空窗口。
- **复测结果**：`dotnet build GodotClient/ZirconClient.csproj` 0 errors/6 warnings；B 端显示“QaDecA 请求交易”及“接受/拒绝”，点击接受后双方收到 `TradeOpen` 并出现交易窗；点击拒绝后面板与交易窗均关闭。
- **证据路径**：`/tmp/qa-m06-trade-r10-b-request.png`（修复前无面板）、`/tmp/qa-m06-trade-r13-b-request.png`（修复后面板）、`/tmp/qa-m06-trade-r13-b-after-decline.png`、`/tmp/qa-m06-trade-r13-b-open.png`、`/tmp/qa-m06-trade-r13-client-B.log`。

### BUG-010 [P1] [M06] 关闭交易窗口未通知服务端，对端窗口残留
- **状态**：`FIXED_VERIFIED`
- **所属模块与用例**：`M06 / T-01`（交易取消与状态清理）
- **根因层（确认）**：客户端关闭路径。`TradeDialog` 没有重写 `Close()`，而 `WindowManager.CloseTop`（Escape）直接调用 `DXWindow.Close()`；只有 ✕ 热区经 `CloseTrade()` 发送 `C.TradeClose`，Escape 关闭不发包，服务端 `TradePartner` 与对端窗口一直保留。
- **环境与角色**：hx90 唯一 loopback；隔离 CWD `/tmp/zircon-m06-trade-r12`；普通 `QaDecA`/`QaDecB`、默认 legacy EI UI、`Xvfb :212/:213`。
- **复现步骤（修复前）**：A 发送请求、B 接受后双方出现交易窗；A 按 `Escape` 关闭自己的交易窗。
- **预期结果**：双方交易窗关闭，客户端互相收到 `S.TradeClose`，服务端清空交易关系。
- **实际结果（修复前）**：A 的窗口关闭，但 B 窗口保持打开且 B 日志无 `TradeClose`；服务端仍保留交易关系。
- **修复**：`TradeDialog` 重写 `Close()`，在 `JournalTrading` 为真且非观察者时发送 `SendTradeClose()`；`ClearTrade()` 已先把 `JournalTrading` 置 false，避免响应远端 `S.TradeClose` 时回发。`CloseTrade()` 改为只走 `WindowManager.Close`。
- **复测结果**：修复后 A `Escape` 关闭，A/B 均收到 `入队: TradeClose`，B 交易窗自动关闭；再次请求并拒绝时面板与交易窗一同关闭。两端全程无 `TradeAddItem`/`TradeGoldAdded`，金币 0 不变。
- **证据路径**：`/tmp/qa-m06-trade-r12-b-after-esc.png`（修复前 B 仍开窗）、`/tmp/qa-m06-trade-r13-a-closed.png`、`/tmp/qa-m06-trade-r13-b-closed.png`、`/tmp/qa-m06-trade-r13-client-A.log`、`/tmp/qa-m06-trade-r13-client-B.log`。

### BUG-011 [P1] [M05] 收到组队邀请时确认面板不可见
- **状态**：`FIXED_VERIFIED`
- **所属模块与用例**：`M05 / T-01`（组队邀请的接受/拒绝）
- **根因层（确认）**：客户端 UI 可见性。`GroupDialog` 继承 `DXWindow` 的 `Visible=false`；`ShowInvite()` 只把邀请面板加入窗口内部，未打开窗口，被邀请方收到 `S.GroupInvite` 后看不到“接受/拒绝”，只能盲操作或无视。
- **环境与角色**：hx90 唯一 loopback `127.0.0.1:17000/17001`；隔离 CWD `/tmp/zircon-m05-party-r15`；普通 `QaDecA`/`QaDecB`、默认 legacy EI UI、`Xvfb :218/:219`。
- **复现步骤（修复前）**：B 组队权限开启，A 悬停 B 并发送邀请；B 客户端收到 `S.GroupInvite`。
- **预期结果**：B 出现“QaDecA 邀请你组队”面板与接受/拒绝。
- **实际结果（修复前）**：B 画面无任何邀请面板（早期 r3/r4 轮同样记录“B 无邀请弹窗”），无法接受。
- **修复**：`GodotClient/Controls/GroupDialog.cs` 的 `ShowInvite()` 挂载面板后调用 `WindowManager.Open(this, ...)`；拒绝且无成员时关闭刚打开的空组队窗。
- **复测结果**：修复后 B 显示“QaDecA 邀请你组队”“接受/拒绝”，点击接受后 A/B 均收到两条 `GroupMember`，两端组队窗列出 `QaDecA`、`QaDecB`。
- **证据路径**：`/tmp/qa-m05-party-r15-b-invite2.png`、`/tmp/qa-m05-party-r15-b-after-accept.png`、`/tmp/qa-m05-party-r15-a-after-accept.png`、`/tmp/qa-m05-party-r15-client-B.log`。

### BUG-012 [P1] [M05] legacy 模式下 Ctrl+G 被组队窗开关吞掉，邀请目标键位不可达
- **状态**：`FIXED_VERIFIED`
- **所属模块与用例**：`M05 / T-01`（邀请当前目标）
- **根因层（确认）**：客户端输入路由。`GameScene._Input` 的 legacy 分支 `Key.G && !Alt && !Shift` 把 Ctrl+G 也当作“打开组队窗”处理并 `return`，早于键位表分派；键位表中 `GroupTarget` 默认就是 Ctrl+G，因此该动作永远无法触发。
- **环境与角色**：同 BUG-011 的隔离服与角色。
- **复现步骤（修复前）**：悬停另一名玩家，按 Ctrl+G。
- **预期结果**：向该玩家发送邀请。
- **实际结果（修复前）**：只切换组队窗，客户端不发 `C.GroupInvite`，服务端无邀请记录。
- **修复**：`GameScene` 的 legacy `G` 分支增加 `!key.CtrlPressed`，让 Ctrl+G 继续进入键位表分派。
- **复测结果**：修复后悬停 B 按 Ctrl+G，A 收到“玩家:QaDecB，拒绝加入组队”（B 初始 `AllowGroup=false`，属 `EXPECTED_REJECT`）；B 开启权限后再次 Ctrl+G，B 收到 `S.GroupInvite` 并可接受组队。
- **证据路径**：`/tmp/qa-m05-party-r15-a-after-ctrlg.png`、`/tmp/qa-m05-party-r15-b-invite2.png`、`/tmp/qa-m05-party-r15-client-A.log`、`/tmp/qa-m05-party-r15-client-B.log`。

### BUG-013 [P1] [M05] 自己离队后组队列表残留其他成员
- **状态**：`FIXED_VERIFIED`
- **所属模块与用例**：`M05 / T-02`（成员离队与队伍解散）
- **根因层（确认）**：客户端状态处理。服务端 `GroupLeave()` 只向离队者发送其自身 `S.GroupRemove`，队伍因此解散时只把队长的移除发给队长本人；客户端 `OnGroupRemove` 仅按对象 ID 删除单项，离队者本地仍保留原队长，队伍窗口继续显示对方。
- **环境与角色**：hx90 唯一 loopback `127.0.0.1:17000/17001`；隔离 CWD `/tmp/zircon-m05-leave-r18`（修复前）与 `/tmp/zircon-m05-leave-r19`（修复后）；普通 `QaDecA`/`QaDecB`、默认 legacy EI UI、`Xvfb :223/:224` 与 `:225/:226`。
- **复现步骤（修复前）**：A 邀请 B 组成两人队伍；B 在组队窗点击“离队”。
- **预期结果**：B 的组队窗不再显示 A（队伍已解散）。
- **实际结果（修复前）**：B 收到自身 `GroupRemove`，但组队窗成员列表仍显示 `QaDecA`；服务端已解散队伍。
- **修复**：`GameScene.OnGroupRemove` 在移除对象 ID 等于本地 `_playerObjectID` 时调用新增的 `GroupDialog.ClearMembers()` 并清空 `GroupHealthPanel`。
- **复测结果**：修复后同一流程中 B 收到 `GroupRemove` 后组队窗不再出现 `QaDecA`（列表仅剩自身行），A 端窗口随解散收起；A/B 各收到 1/2 条 `GroupRemove`，与 `GroupLeave` 逻辑一致。构建 0 errors/6 warnings。
- **证据路径**：`/tmp/qa-m05-leave-r18-b-after-leaveclick.png`（修复前残留 QaDecA）、`/tmp/qa-m05-leave-r19-b-after-leave.png`（修复后无 QaDecA）、`/tmp/qa-m05-leave-r19-client-A.log`、`/tmp/qa-m05-leave-r19-client-B.log`、`/tmp/qa-m05-leave-r19-hashes.txt`。

### BUG-014 [P2] [M10] 排行榜按名搜索的结果从不显示
- **状态**：`FIXED_VERIFIED`
- **所属模块与用例**：`M10 / T-03`（排行榜搜索）
- **根因层（确认）**：客户端网络事件未接线。`ServerConnection` 把 `S.RankSearch` 派发到 `RankSearchEvent`，但 `GameScene` 只订阅了 `RankingsEvent`，全仓无 `RankSearchEvent` 订阅者；`RankingDialog` 也只实现 `ApplyRankings`。服务端 `SConnection.Process(C.RankSearch)` 对命中的角色回一条 `S.RankSearch{Rank=当前名次, StartIndex=...}`，客户端丢弃后列表保持原状。
- **环境与角色**：hx90 唯一 loopback `127.0.0.1:17000/17001`；隔离 CWD `/tmp/zircon-m10-rank-r3`、`/tmp/zircon-m10-rank-r4`；普通 `QaDecA`（搜索目标 `QaDecB` 离线也存在）、现代 `--zircon-ui`、`Xvfb :233/:235`。
- **复现步骤**：普通 `R` 打开排行榜，在搜索框输入角色名并点击“搜索”（或既有 r2：`QaDecA` 搜索 `QaDecB`）。
- **预期结果**：列表显示该角色一行（名次、等级、角色名、升降）。
- **实际结果（修复前）**：客户端日志记录 `入队: RankSearch`（r2 为 276 字节，含 RankInfo），列表仍为空且无任何反馈。
- **修复**：`GameScene` 订阅 `RankSearchEvent` → `RankingDialog.ApplyRankSearch(S.RankSearch)`；命中时用返回的 `RankInfo` 作为单行列表（服务端 `Rank` 即真实名次），未命中时清空列表。构建 `dotnet build GodotClient/ZirconClient.csproj` 0 errors / 6 warnings。
- **复测结果**：r3/r4 客户端 `C.RankSearch` 出站与 `S.RankSearch` 入站均成立；r3 搜索名为输入注入乱码时服务端回空 `RankSearch`，客户端清空列表且无异常。r35 改用 `libXtst` 原始键码注入（`XTestFakeKeyEvent`，US 码：q24/a38/d40/e26/c54/b56，Shift 键码 50）后输入框正确显示 `QaDecB`/`QaDecA`/`QaDecC`；搜索 `QaDecA` 收到 73 字节 `S.RankSearch` 并显示 `4 | Lv. 1 | QaDecA | —`，`QaDecC` 显示 `3 | Lv. 1 | QaDecC`。附带观察：`QaDecB` 搜索仍返回空 RankInfo（B 可正常登录），疑存档名差异，另记数据核对、不判本缺陷。现代 UI 退出确认未出现，客户端由监督器停止。
- **证据路径**：`/tmp/qa-m10-rank-r3-a-open.png`、`/tmp/qa-m10-rank-r3-a-typed6.png`、`/tmp/qa-m10-rank-r3-client-A.log`、`/tmp/qa-m10-rank-r3-hashes.txt`、`/tmp/qa-m10-rank-r4-a-typed.png`、`/tmp/qa-m10-rank-r4-client-A.log`、`/tmp/qa-m10-rank-r4-hashes.txt`、`/tmp/qa-m10-rank-r35-a-typed.png`、`/tmp/qa-m10-rank-r35-a-rowA.png`、`/tmp/qa-m10-rank-r35-a-rowC.png`、`/tmp/qa-m10-rank-r35-client-A.log`、`/tmp/qa-m10-rank-r35-hashes.txt`；源码 `GodotClient/Controls/RankingDialog.cs:57`、`GodotClient/Scripts/GameScene.cs:1499`、`ServerLibrary/Envir/SConnection.cs:823`。

### BUG-015 [P1] [M03] 死亡后注销重进，客户端血量显示 0/0
- **状态**：`OPEN`
- **所属模块与用例**：`M03 / T-06`（死亡与复活）
- **根因层（机制已缩小，触发点待抓包）**：`S.ObjectRevive` 不含生命值，客户端 `OnObjectRevive` 不重置 `Health`/`_currentHP`；复活血量只靠 `S.HealthChanged` 增量叠加（服务端 `TownRevive` → `ProcessHPMP`，客户端 `_player.Health += change`）。当客户端复活前未归零或增量重复时，`+52` 可叠加成 `104/52`（r78 观察）；r57 的 `0/52` 与此一致地说明 HUD 完全依赖增量而非绝对值。尚无包级抓取定位具体重复点，状态保持 `OPEN`。
- **环境与角色**：`/tmp/zircon-m06-loot-r40` 唯一 loopback ServerCore（strace 显示打开本目录数据库，仅监听 127.0.0.1:17000/17001）；普通 `QaDecA`；legacy EI UI；`Xvfb :261`。
- **复现步骤**：
  1. 普通游玩中被野外怪物打死（HP 到 0/52）。
  2. 按 `Alt+X` 注销人物，确认 YES 返回选人界面。
  3. 重新进入同一角色。
- **预期结果**：重进后在绑定点复活，HUD 显示满血（`Stats[Health]`）。
- **实际结果**：r52 完整隔离下死亡后同连接重进显示 `HP=0/0`。r57 从保存的 HP=0 副本以新进程进入，客户端显示 `0/52`，同期服务端周期保存副本读回 `CurrentHP=52`。
- **证据路径**：`/tmp/qa-revive-r52-isolation.txt`、`/tmp/qa-revive-r52-client-A.log`、`/tmp/qa-revive-r57-isolation.txt`、`/tmp/qa-revive-r57-client-A.log`、`/tmp/qa-revive-r57-readback.txt`、`/tmp/qa-revive-r57-hashes.txt`。
- **修复与复测记录**：尚未修改代码。须先复测并核对服务端血量、启动包及客户端重登缓冲顺序，再选择修复方案。

### BUG-016 [P1] [M06] 对方已确认后修改金币或物品未解除确认状态
- **状态**：`OPEN`
- **所属模块与用例**：`M06 / T-02`（一方确认后，另一方修改金币/物品应向已确认方发送 `S.TradeUnlock`）
- **根因层（静态确认）**：`ServerLibrary/Models/PlayerObject.cs` 的 `TradeAddGold()` 只更新 `TradeGold` 并向对方发送 `S.TradeGoldAdded`，既不清除 `TradePartner.TradeConfirmed`，也不发送 `S.TradeUnlock`；`TradeAddItem()` 同样只发 `S.TradeItemAdded`。`TradeConfirm()` 仅检查双方 `TradeConfirmed`，因此已确认方在对方改价/改物品后仍保持确认，若对方随后确认即可按新报价成交而无需重新确认。
- **环境与角色**：隔离 CWD `/tmp/zircon-trade-unlock-r81.nXBemp`，服务仅监听 `127.0.0.1:17000/17001`；普通 QaDecA/B、默认 legacy EI UI、独立 `Xvfb :310/:311`。
- **复现步骤**：A/B 普通相邻交易并打开窗口；A 报价 100，B 报价 50；A 点击确认，截图显示等待对方确认；随后 B 按普通金额对话框把报价提高到 60。
- **预期结果**：B 报价改变时，A 收到 `S.TradeUnlock`，需对新报价重新确认。
- **实际结果**：B 改价后 A 收到 `TradeGoldAdded`，两端日志未见 `TradeUnlock`。为避免在未解锁状态下继续交易，未让 B 再确认；随后 B 按普通 Escape 关闭交易，双端均收到 `TradeClose`。交易未完成，未出现 `CurrencyChanged`，停服后一次性副本余额仍为 A=615、B=100。
- **范围限制**：运行时只直接观察到改价后缺少 `TradeUnlock`；静态路径表明物品改动同样不解除确认，且双方确认后会执行新报价，但未在游戏内完成该成交以确认端到端影响（避免在未修复状态制造资产转移）。
- **证据路径**：`/tmp/qa-trade-unlock-r81-isolation.txt`、`/tmp/qa-trade-unlock-r81-a-confirmed.png`、`/tmp/qa-trade-unlock-r81-b-amount50.png`、`/tmp/qa-trade-unlock-r81-b-modified.png`、`/tmp/qa-trade-unlock-r81-a-after-increase.png`、`/tmp/qa-trade-unlock-r81-a.log`、`/tmp/qa-trade-unlock-r81-b.log`、`/tmp/qa-trade-unlock-r81-readback.txt`、`/tmp/qa-trade-unlock-r81-server.strace`、`/tmp/qa-trade-unlock-r81-hashes.txt`。

### BUG-017 [P2] [M04] 登录后收件箱不显示已落库未读邮件
- **状态**：`OPEN`
- **所属模块与用例**：`M04`（邮件收件/已读）
- **根因层（已定位，未修复）**：临时诊断确认登录响应中的 `S.MailList` 到达时 `MailListEvent` 尚未有订阅者（日志 `[MailDiag] process count=2 subscribers=False`），包被直接丢弃；GameScene 之后才订阅该事件。同会话 `S.MailNew` 在订阅完成后到达，因此能正常插入并显示。诊断打印已全部还原并 `--no-incremental` 重建确认程序集无诊断符号。
- **环境与角色**：一次性副本 `/tmp/zircon-mailread-r109.xJwQDF`、`/tmp/zircon-mailopen-r110.PvqGqA` 的唯一 loopback ServerCore（strace 显示只打开本目录数据库，仅监听 127.0.0.1:17000/17001）；普通 `QaDecB`；现代 UI；`Xvfb :348`、`:350`。
- **复现步骤**：
  1. 用已保存副本启动隔离服务，副本中 QaDecB 账户已有 `QA-R108`、`Live-R109` 两封 `opened=False` 邮件（只读读回确认）。
  2. 普通 QaDecB 登录并进入游戏。
  3. 按 `.` 打开通信窗口，点击「收件箱」。
  4. 对照：另开 QaDecA 在同一服务内发新邮件，B 收到 `MailNew` 后收件箱立即出现可见主题行。
- **预期结果**：登录后收件箱列出副本中已存在的未读邮件。
- **实际结果**：r109 与 r110 两轮登录后收件箱均未见可见邮件行；放大裁剪仍为空。r109 中同会话新邮件 `Live-R109` 可显示，证明并非整体收件箱 UI 失效。
- **范围限制**：根因已由 r111 诊断定位（包到达时无订阅者），但未修复、未回归；未逐字核对邮件行文本；未验证小退/角色切换路径，也未验证修复后已读回执。
- **证据路径**：`/tmp/qa-mailread-r109-isolation.txt`、`/tmp/qa-mailread-r109-inbox.png`、`/tmp/qa-mailread-r109-inbox-crop.png`、`/tmp/qa-mailread-r109-b-live.png`、`/tmp/qa-mailread-r109-b.log`、`/tmp/qa-mailopen-r110-isolation.txt`、`/tmp/qa-mailopen-r110-inbox.png`、`/tmp/qa-mailopen-r110-detail.png`、`/tmp/qa-mailopen-r110-server.strace`、`/tmp/qa-maildiag-r111-isolation.txt`、`/tmp/qa-maildiag-r111-client.log`、`/tmp/qa-maildiag-r111-server.strace`、`/tmp/qa-maildiag-r111-hashes.txt`。

### BUG-018 [P2] [M04] 邮件附件界面显示已附加，但发送后附件与物品均未转移
- **状态**：`INVALID`（2026-12-11 r123 更正：坐标错误，功能正常）
- **所属模块与用例**：`M04`（邮件附件发送）
- **根因层（已澄清）**：r120–r122 点击的 `(463,496)` 落在附件格 0 的全局矩形 `(377,497)+(36,36)` 之外，实际未执行链接；诊断打印 `[LinkDiag] special ... can=True safe=True`、`linked to=SendMail:0`，发送时 `send links=1`，r123 邮件落库 `AttachOK items=Porkx1@0` 且背包猪肉已扣除。原“附件未转移”结论作废。
- **环境与角色**：一次性副本 `/tmp/zircon-mailattach-r120.MhkwXS`、`/tmp/zircon-mailattach2-r121.rVrO8e`、`/tmp/zircon-mailattach3-r122.Dk0wze` 的唯一 loopback ServerCore（只监听 `127.0.0.1:17000/17001`，只打开本目录数据库）；普通 `QaDecA`、现代 UI、`Xvfb :361/:362/:363`。
- **复现步骤**：
  1. 普通 QaDecA 在比奇正常位置打开 `.` 写邮件与背包。
  2. 分别用「拖拽猪肉到附件格」「先选中猪肉再点附件格」「先填完字段再放置附件并立即发送」三种普通操作把 Pork 放入第一附件格。
  3. 填写收件人 `QaDecB`、主题与正文后点击「发送」。
- **预期结果**：附件格物品随邮件一起从背包扣除，收件账户邮件包含该物品。
- **实际结果**：三种方式都显示附件格内有猪肉，发送收到 `MailSend` 与 `ItemsChanged`；停服后一次性副本中 `QaDecA porkSlot=0` 仍在背包，三封邮件 `items` 均为空。r120/r121/r122 主题依次为 `AttachTest`、`Attach2`、`Attach3`。
- **范围限制**：未注入协议或改库；未确认附件格图标是否等同有效链接，也未抓取 `C.MailSend.Links`；金币附件、收件端领取与拒绝分支未覆盖。
- **证据路径**：`/tmp/qa-mailattach-r120-isolation.txt`、`/tmp/qa-mailattach-r120-dragged.png`、`/tmp/qa-mailattach-r120-readback.txt`、`/tmp/qa-mailattach2-r121-isolation.txt`、`/tmp/qa-mailattach2-r121-placed.png`、`/tmp/qa-mailattach2-r121-readback.txt`、`/tmp/qa-mailattach3-r122-isolation.txt`、`/tmp/qa-mailattach3-r122-ready.png`、`/tmp/qa-mailattach3-r122-sent.png`、`/tmp/qa-mailattach3-r122-readback.txt`、`/tmp/qa-mailattach3-r122-server.strace`。

### BUG-019 [P2] [M04] 重登后屏蔽名单不显示
- **状态**：`OPEN`
- **所属模块与用例**：`M04 / 屏蔽名单`（登录后查看/移除已有屏蔽）
- **根因层（已定位）**：客户端网络事件生命周期。`ServerConnection.Process(S.Login)` 在登录成功时同步调用 `BlockListEvent?.Invoke(p.BlockList)`，而 `GameScene` 直到进入游戏世界后才订阅该事件；因此登录包中的屏蔽列表没有接收方，通信窗口重建时 `_blocks` 为空。
- **环境与角色**：一次性副本 `/tmp/zircon-blockdel-r150.QdsDdI`（源自 r148 保存副本，A 已屏蔽 QaDecB）；唯一 loopback ServerCore（只监听 `127.0.0.1:17000/17001`，只打开本目录数据库）；普通 `QaDecA`、legacy UI、`Xvfb :404`。
- **复现步骤**：
  1. 使用 r148 保存副本启动隔离服务，普通 QaDecA 登录进入游戏。
  2. 按 `.` 打开通信窗口，切到「屏蔽」页。
  3. 观察列表；对照一次性副本中 `BlockingList` 指向 `QaDecB`。
- **预期结果**：屏蔽页列出已屏蔽的 `QaDecB`，可选中移除。
- **实际结果**：列表为空，客户端日志没有独立的屏蔽列表处理记录；副本中屏蔽关系仍存在，且 r149 证明服务端仍按该关系拒绝屏蔽邮件。
- **范围限制**：未修复、未回归；仅验证 legacy 通信窗口，未验证现代皮肤、好友列表是否同样受登录时序影响，也未注入协议。
- **证据路径**：`/tmp/qa-blockdel-r150-isolation.txt`、`/tmp/qa-blockdel-r150-tab.png`、`/tmp/qa-blockdel-r150-client.log`、`/tmp/qa-blockdel-r150-server.strace`、`/tmp/qa-blockdel-r150-hashes.txt`、`/tmp/qa-block-r148-readback.txt`。

### BUG-020 [P2] [M02] 锁定物品可能仍可加入交易
- **状态**：`OPEN`（静态路径发现，未做资产转移实测）
- **所属模块与用例**：`M02 / 物品锁定`（锁定物品的出售、交易与仓库存入服务端二次校验）
- **根因层（静态）**：`ServerLibrary/Models/PlayerObject.cs` 中 `TradeAddItem` 路径（约 10029–10036 行）只拒绝 `Bound`、`!CanTrade` 与 `Marriage`，没有检查 `UserItemFlags.Locked`；同一文件的丢弃（约 8646 行）、`NPCSell`（约 10566 行）、分解（约 10672 行）与 `ItemDelete`（约 8332 行）都显式拒绝锁定物品，形成不对称校验。
- **环境与角色**：静态阅读当前 hx90 工作树源码；未启动服务端、未登录、未修改数据库。
- **复现步骤**：
  1. 阅读 `TradeAddItem` 对 `fromItem` 的校验条件。
  2. 对照丢弃、出售、分解与删除路径的 `Locked` 判断。
- **预期结果**：锁定物品与出售/丢弃一致，在交易加入时被拒绝。
- **实际结果**：交易加入路径未检查锁定标志，理论上可把锁定物品放入交易格；客户端是否阻止该操作、以及成交后锁定是否被解除，均未实测。
- **范围限制**：未执行交易或任何资产转移（按本轮约束不做疑似漏洞利用）；未验证客户端 UI、成交确认、锁定标志在成交后的去向，也未覆盖仓库存入。
- **证据路径**：`ServerLibrary/Models/PlayerObject.cs`（`TradeAddItem`、`DropItem`、`NPCSell`、`Fragment`、`ItemDelete` 相关行）；无运行期证据。

### BUG-021 [P2] [M05] LFG 编辑器按钮无响应
- **状态**：`INVALID`（2026-12-12 r183：完整窗口中 Cancel 与 Enable 均产生响应；未修改代码）
- **所属模块与用例**：`M05 / 寻找队伍`（现代界面 LFG 编辑器提交与取消）
- **根因层（未定位）**：`GroupDialog.OpenLfgEditor` 打开 `GroupLfgInputDialog`；诊断显示窗口 `global=(0,0) size=(318,196)`，按钮位于相对 `(16/116/222,153)`、尺寸 80×25。候选坐标操作后未观察到新 `S.GroupLFG` 或窗口关闭，鼠标实际命中对象和出站请求未直接记录。
- **环境与角色**：一次性副本 `/tmp/zircon-lfgcancel-r180.tDpTqR` 与 `/tmp/zircon-lfghold-r179.wj0LQH`；唯一 loopback ServerCore；普通 `QaDecA`、现代界面、`Xvfb :447/:449`。
- **复现步骤**：
  1. 普通登录后按 `P` 打开组队窗，点击 LFG 图标打开「寻找队伍」编辑器。
  2. 按住约 300 ms 点击 Enable（`(56,165)`、`(70,165)`、`(184,165)` 三种画布/窗口映射）。
  3. 同样方式点击 Cancel（`(262,167)` 与按 1.25 缩放的 `(327,167)`）。
- **预期结果**：Enable 发送 `C.GroupLFGUpdate` 并收到启用提示与新 `S.GroupLFG` 列表；Cancel 关闭编辑器。
- **实际结果**：未观察到新 `S.GroupLFG` 或 Cancel 关闭；客户端出站请求未直接记录。交易确认按钮在另一轮可触发，不能由此证明本编辑器的候选坐标命中。
- **范围限制**：r181 从 `(150,8)` 尝试拖动后窗口位置不变；该次操作不能证明标题带命中，也不能证明整个窗口不接收鼠标输入。未修改代码、未定位具体命中层（怀疑窗口层级/透明控件遮挡或 `MouseFilter` 配置）；legacy 皮肤按设计没有该编辑器，未验证 LFG 加入/取消与列表刷新。
- **证据路径**：`/tmp/qa-lfggen-r171-isolation.txt`、`/tmp/qa-lfggen-r171-m-lfgedit.png`、`/tmp/qa-lfggen2-r176-isolation.txt`、`/tmp/qa-lfghold-r179-isolation.txt`、`/tmp/qa-lfghold-r179-a2.png`、`/tmp/qa-lfgcancel-r180-isolation.txt`、`/tmp/qa-lfgcancel-r180-ed.png`、`/tmp/qa-lfgcancel-r180-after1.png`、`/tmp/qa-lfgcancel-r180-after2.png`、`/tmp/qa-lfgcancel-r180-a.log`、`/tmp/qa-lfgcancel-r180-server.strace`、`/tmp/qa-lfgmove-r181-isolation.txt`、`/tmp/qa-lfgmove-r181-dragged.png`、`/tmp/qa-lfgmove-r181-a.log`、`/tmp/qa-lfgmove-r181-server.strace`。
- **r183 更正**：Xvfb 扩至 1600×900，并将 1280×768 客户端窗口移至屏幕 `(0,0)`，获取完整窗口截图。打开编辑器后点击可见 Cancel，窗口关闭；重新打开并点击可见 Enable，窗口关闭，客户端新增 `GroupSwitch` 和系统 `Chat`。先前截图宽 1152、窗口从屏幕 x=128 开始，坐标基准不一致；原先按钮无响应的结论无效。未抓取 Chat 文案或双端 LFG 列表，发布与加入仍待直接验证。证据：`/tmp/qa-lfg-r183-isolation.txt`、`/tmp/qa-lfg-r183-editor2.png`、`/tmp/qa-lfg-r183-after-cancel.png`、`/tmp/qa-lfg-r183-after-enable.png`、`/tmp/qa-lfg-r183-client.log`、`/tmp/qa-lfg-r183-server.strace`。

### BUG-022 [P2] [M05] 现代组队快捷键不刷新 LFG 列表
- **状态**：`OPEN`（r186 运行期对照及源码路径确认）
- **复现**：普通 A 发布 LFG；B 用 `P` 打开组队窗，列表为空且没有新的 `GroupLFG`；关闭后用 HUD 组队按钮打开，同一客户端收到新的 `GroupLFG`，列表显示 A 的队伍 `[01/04] PvE`。A 点击 Disable 后 B 收到 `GroupUpdate`，该行消失。
- **源码依据**：`GameScene` 的 `KeyBindAction.GroupWindow` 直接调用 `WindowManager.Toggle`；`OpenGroupDialog()` 则先发送 `SendGroupNotify(true)`，HUD 入口调用后者。
- **范围**：仅验证现代 UI、发布后打开列表与关闭发布；未验证重新打开快捷键时的缓存、多人列表或加入请求。证据：`/tmp/qa-lfg-r186-isolation.txt`、`/tmp/qa-lfg-r186-b-key.png`、`/tmp/qa-lfg-r186-b-groupbutton.png`、`/tmp/qa-lfg-r186-b-disabled.png`、`/tmp/qa-lfg-r186-a.log`、`/tmp/qa-lfg-r186-b.log`、`/tmp/qa-lfg-r186-server.strace`。
