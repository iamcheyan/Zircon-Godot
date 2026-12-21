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
| BUG-023 | P1 | M01 | 客户端 UI / 服务端在线角色查找 | 默认 EI 的 D 自动跑键被任务窗分支吞掉；GM 定向物品命令命中离线同名历史角色 | FIXED_VERIFIED | 2026-12-20 |
| BUG-024 | P2 | M01 | 客户端日志保密 | 自动登录参数和账号值被 LoginScene 写入客户端日志 | FIXED_VERIFIED | 2026-12-20 |
| BUG-025 | P2 | M01 | 客户端 UI / EI 小地图布局 | EI `T` 键触发后小地图尺寸被布局刷新重置，无法在 128/256 间切换 | FIXED_VERIFIED | 2026-12-20 |
| BUG-026 | P1 | M01 | 客户端复活状态 / 移动门控 | 收到本地玩家 `ObjectRevive` 后 `_player.Dead` 未清零，HP 已恢复但普通移动仍被 `CanPlayerMove()` 拦截 | FIXED_VERIFIED | 2026-12-20 |
| BUG-027 | P2 | M01 | 客户端 UI / DXTextInput 尺寸同步 | EI 主 HUD 聊天条父控件为 `(354,16)`，内部 `LineEdit` 保留构造默认 `(68.5,31)`，真实点击输入条无法聚焦 | FIXED_VERIFIED | 2026-12-21 |
| BUG-028 | P2 | M01 | 客户端 UI / 聊天焦点清理 | HUD 聊天 Escape 后残留 LineEdit 焦点吞掉后续 EI `V` 小地图快捷键 | FIXED_VERIFIED | 2026-12-21 |

---

## 缺陷详情记录（按模板逐条追加）

### BUG-023 [P1] [M01] EI 自动跑键冲突与在线同名角色搭台失败
- **状态**：`FIXED_VERIFIED`
- **所属模块与用例**：`M01 / T-02`
- **根因层（初判）**：客户端 UI 输入；服务端角色查找
- **环境与角色**：隔离服务 `127.0.0.1:17210`，普通角色 `QaAlpha`，GM 仅用于前置搭台
- **复现步骤**：
  1. 使用默认 PC EI UI 登录 QaAlpha，按裸 `D`。
  2. 修复前观察到任务窗分支，未产生自动跑切换。
  3. 同服存在两个同名历史 `CharacterInfo` 记录时，GM 在线发送 `@make Healing Potion 40 QaAlpha`。
- **预期结果**：D 切换自动跑；在线角色定向搭台应找到当前在线 PlayerObject。
- **实际结果**：D 被 legacy 任务窗分支提前返回；`GetCharacter` 首条记录是离线同名角色，`GetPlayerByCharacter` 返回 null。
- **修复与复测记录**：
  - `GodotClient/Scripts/GameScene.cs`：legacy 裸 D 改为调用 `AutoRunToggle`，任务窗口继续由 L/J 入口承担。
  - `ServerLibrary/Envir/SEnvir.cs`：`GetPlayerByCharacter` 扫描同名记录并返回当前连接、同一 PlayerObject 的在线记录。
  - ServerCore 与 GodotClient `--no-incremental` 构建通过；同一隔离服、同一 EI UI 路径复测：日志出现 `MoveTiming ... distance=2 running=True animation=Running`；QaAlpha 真实负重 `91/51` 时出现 `RunDebug BLOCKED`，降到 `50/51` 后恢复跑步；在线 `@make` 资产进入 QaAlpha 背包并完成丢弃回读。
- **证据路径**：
  - 修复前：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t02-live-141547/screens/player-D-opens-legacy-dialog.png`、`client-A-fixed2.log`、`server-diag2.log`
  - 修复后：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t02-live-141547/screens/fix-focused-D-run.png`、`player-overweight-after-run-attempt.png`、`player-after-drop-41.png`、`client-A-t02-fix.log`

### BUG-024 [P2] [M01] 自动登录日志泄露账号参数
- **状态**：`FIXED_VERIFIED`
- **所属模块与用例**：`M01 / T-01 登录生命周期复测`
- **根因层（初判）**：客户端日志
- **环境与角色**：一次性 loopback ServerCore、普通临时账号、PC 默认 EI UI；凭据值不写入台账
- **复现步骤**：
  1. 以 `--user`、`--pass` 启动默认 EI UI 自动登录。
  2. 读取客户端日志。
- **预期结果**：日志不包含账号或密码值。
- **实际结果**：修复前 `LoginScene` 遍历并打印全部命令行参数，同时在自动登录和自动建号提示中打印 `AutoLoginArgs.User`。
- **修复与复测记录**：
  - `GodotClient/Scripts/LoginScene.cs` 增加安全参数记录器，屏蔽 `--user/--username/--pass/--password` 的分离参数和等号形式；自动登录提示不再打印账号。
  - `dotnet build GodotClient/ZirconClient.csproj --no-restore` 通过，0 error；保留 6 条既有 warning。
  - 同一 EI 资源根、legacy flags、一次性 loopback 服务和普通玩家 UI 完整重跑登录→选角→建角→进游戏；`credential_values_absent=true`、`redaction_markers_present=true`，地图首帧资源缺失仍为 0。
- **证据路径**：
  - 修复前：`/workspace/zircon-qa-artifacts/goal-longrun/m01-ei-ui-20261220-916036/live-ei-ui-before-r2/screens/t4s.png`、`t14s.png`、`client-safe-summary.txt`
  - 修复后：`/workspace/zircon-qa-artifacts/goal-longrun/m01-ei-ui-20261220-916036/live-ei-ui-after/screens/t4s.png`、`t14s.png`、`client-safe-summary.txt`、`redaction-proof.txt`
  - 构建：`/workspace/zircon-qa-artifacts/goal-longrun/m01-ei-ui-20261220-916036/client-build-login-redaction.log`

### BUG-025 [P2] [M01] EI 小地图 T 键尺寸切换被布局刷新重置
- **状态**：`FIXED_VERIFIED`
- **所属模块与用例**：`M01 / T-04`
- **根因层（初判）**：客户端 UI 输入与布局刷新
- **环境与角色**：隔离服务 `127.0.0.1:17290`，普通角色 `QaAlpha`，PC 默认 EI 复古 UI
- **复现步骤**：
  1. 登录比奇县，确认右上角 EI 小地图显示为 `128×128`。
  2. 按 `T` 切换小地图尺寸，再按一次 `T` 还原。
- **预期结果**：EI 小地图在 `128×128` 和 `256×256` 两个 surface 间切换，始终贴右上角。
- **实际结果**：修复前 `T` 分支虽可进入，但 `LayoutHud()` 调用 `ApplyLegacyEiLayout()` 每次强制写回 `128×128`，截图两次尺寸不变。
- **修复与复测记录**：
  - `GameScene.cs` 将 EI `T` 处理移到通用 `TradeRequest` 键位分发前，避免提前返回；`LayoutHud()` 按当前 surface 宽度右对齐。
  - `MiniMapDialog.ApplyLegacyEiLayout()` 保留已选择的 `IsLarge` 状态，并同步 `Size/Area/Panel`。
  - GodotClient 构建通过，0 error；同一默认 EI UI 路径复测 `V` 隐藏/恢复、`T` `128→256→128`，截图显示地形、玩家点和标记，最后单按 `Up` 收到 `UserLocation`，世界移动恢复。
- **证据路径**：
  - 修复前：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-vmap-20261220-201224/pre-fix-t-evidence.txt`、`pre-fix-t-screens.sha256`
  - 修复后：`screens/final-v-hidden.png`、`final-v-shown.png`、`final-t-large.png`、`final-t-small.png`、`final-after-close-up.png`、`client-final.log`、`final-events-summary.txt`
  - 隔离证明：`server-process-proof.txt`、`listen-before-cleanup.txt`、`cleanup-proof.txt`、`prestart-db-sha256.txt`、`postrun-db-sha256.txt`

### BUG-027 [P2] [M01] EI HUD 聊天输入条内部 LineEdit 尺寸未同步
- **状态**：`FIXED_VERIFIED`
- **所属模块与用例**：`M01 / T-04`
- **根因层（初判）**：客户端 UI 控件尺寸初始化
- **环境与角色**：一次性 loopback `127.0.0.1:18100/18101`，普通 `QaAlpha`，PC 默认 EI UI，r22
- **复现步骤**：
  1. 以真实 Godot 4.6.3、`--legacy-ui --legacy-hud` 登录普通 `QaAlpha`。
  2. 源码布局确认 HUD ChatTextBox 为 `(223,572)`、尺寸 `(354,16)`；点击输入条实际范围内的窗口坐标。
  3. 查看客户端诊断：父 `DXTextInput` 为 `(354,16)`，内部 `LineEdit` 为 `(68.5,31)`；没有 `[ChatInput] focus`，输入字符会继续走全局热键。
- **预期结果**：内部 LineEdit 应覆盖 HUD 输入条，真实点击应获得聊天焦点。
- **实际结果**：`DXTextInput` 构造时按默认尺寸创建内部 LineEdit；对象初始化后的父尺寸没有在进入场景树时同步，输入条大部分区域无法聚焦。
- **证据路径**：
  - 修复前隔离证明：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-r22-20261221-124210/process-proof-before.txt`
  - 修复前诊断：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-r22-20261221-124210/process-proof-before.txt`、`runtime-hit-x250-y578-events.txt`、`screens/runtime-hit-x250-y578.png`
- **修复与复测记录**：
  - `GodotClient/Controls/FilterDropDialog.cs` 的 `DXTextInput._Ready()` 在进入场景树后按最终 `Size` 同步内部 `LineEdit.Position/Size`，修复前 `(68.5,31)`，修复后 `(350,16)`。
  - GodotClient `--no-restore --no-incremental` 构建通过；r23 同一真实 EI 路径点击 HUD `(400,578)` 后输入 `hudprobe`，截图显示文本在 HUD 输入条；输入焦点时 `Up` 无玩家移动，Escape 清空并释放焦点，随后 `Up` 产生真实移动，BUG-027 已验证修复。
- **证据路径**：
  - 修复前：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-r22-20261221-124210/runtime-hit-x250-y578-events.txt`、`screens/runtime-hit-x250-y578.png`
  - 修复后：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-r23-20261221-124455/screens/fix-click-text.png`、`fix-focus-up.png`、`fix-after-escape.png`、`fix-after-escape-up.png`、`fix-focus-up-events.txt`、`fix-after-escape-up-events.txt`
  - 构建：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-r23-client-fix-build.log`

### BUG-026 [P1] [M01] 本地玩家复活后移动状态未解锁
- **状态**：`FIXED_VERIFIED`
- **所属模块与用例**：`M01 / T-05`（也影响复活后的普通世界移动）
- **根因层（初判）**：客户端状态同步 / 移动门控
- **环境与角色**：一次性 loopback ServerCore `127.0.0.1:17960/17961`，普通 QaAlpha，PC 默认 EI 复古 UI
- **复现步骤**：
  1. 使用包含死亡状态的 disposable `Users.db` 启动普通 QaAlpha。
  2. 客户端收到 `ObjectRevive`，随后收到 `HealthChanged`，HUD/日志显示 HP `52/52`。
  3. 在真实 EI 世界按方向键移动。
- **预期结果**：复活后本地玩家可按普通移动路径走路。
- **实际结果**：修复前 `OnObjectRevive` 只清理 `_objects` 和 `_otherPlayers`，没有清理 `_player.Dead`；`CanPlayerMove()` 因本地死亡状态返回 false，方向键没有 `C.Move` 或 `DataObjectLocation/ObjectMove`。
- **修复与复测记录**：
  - `GodotClient/Scripts/GameScene.cs` 的 `OnObjectRevive` 对本地玩家同步 `Dead=false` 和复活坐标。
  - GodotClient 构建通过，0 error；同一 dead disposable 快照、同一普通 EI 路径复测，日志收到 `ObjectRevive` 后，单枚 `Up` 产生 `DataObjectLocation`/`ObjectMove`，客户端与服务端仍在隔离目录。
- **证据路径**：
  - 修复前：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t05-second-stone-live-20261221-231336/events-focus-up2.txt`、`screens/focus-up2.png`、`client.log`
  - 修复后：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t05-revive-fix-20261221-233255/events-revive-up.txt`、`screens/revive-up.png`、`cleanup-proof.txt`

### BUG-028 [P2] [M01] HUD 聊天 Escape 后残留焦点吞掉 EI V 快捷键
- **状态**：`FIXED_VERIFIED`
- **所属模块与用例**：`M01 / T-04`
- **根因层（初判）**：客户端 UI / 输入焦点
- **环境与角色**：一次性 loopback `127.0.0.1:18250/18251`，普通 `QaAlpha`，PC 默认 EI UI，Xvfb 1280x720
- **复现步骤**：
  1. 在真实 EI HUD 输入条点击并输入 `v`，确认字符进入聊天输入框。
  2. 按 `Escape` 清空聊天输入。
  3. 按 `V` 切换小地图。
- **预期结果**：Escape 释放聊天焦点，`V` 随后隐藏或恢复小地图。
- **实际结果**：修复前 `GuiGetFocusOwner()` 仍返回聊天 `LineEdit`，但 `ChatTextBox.InputHasFocus=false`；GameScene 通用焦点保护提前返回，`V` 的 `GetAction` 虽为 `MapMiniWindow` 仍未执行。
- **修复与复测记录**：
  - `GodotClient/Scripts/GameScene.cs` 在全局焦点保护前识别属于 legacy/主 HUD ChatTextBox 的残留 LineEdit，并释放该焦点。
  - GodotClient `--no-restore --no-incremental` 构建成功，0 error；r32 同一普通 EI 路径复测：聊天中 `v` 保持在输入框，Escape 后 `V` 隐藏小地图，再按 `V` 恢复小地图。
- **证据路径**：
  - 修复前：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-v-focus-r31-20261221-235625/v-focus-events.txt`、`chat-focus-v.png`、`v-after-escape.png`
  - 修复后：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-v-fix-r32-20261221-235856/v-hidden-after-escape.png`、`v-restored.png`、`v-fix-events.txt`、`cleanup-proof.txt`
  - 构建：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-v-fix-build-r32.log`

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
