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
