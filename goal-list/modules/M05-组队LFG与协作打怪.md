# M05 - 组队、LFG 招募与协作打怪

- **所属批次**：Wave 2（前置：M00、M03）
- **参与账号**：`PlayerA`（`QaAlpha` 战士，队长）+ `PlayerB`（`QaBeta` 道士，队员）+ 可选 `PlayerC`（`QaGamma` 法师）
- **客户端形态**：PC 桌面默认 EI 复古 UI
- **先读**：[`../00-总则.md`](../00-总则.md)

---

## 模块目标

验证网游核心协作链路：允许组队开关、邀请/拒绝/接受/踢人/退队、LFG（寻找队伍）发布与申请、队伍血条与状态同步、组队聊天频道、玩家组队指令（`@grouproll` / `@grouprecall`）、组队刷怪经验共享与道士辅助治疗/Buff。

---

## 测试用例清单

### T-01 组队开关、邀请拒绝与成功组队
- **步骤**：
  1. **反向（关闭允许组队）**：`QaBeta` 按 `Alt+P` 关闭「允许组队」开关 → `QaAlpha` 按 `P` 打开组队面板（或对准目标按 `Ctrl+G`）邀请 `QaBeta` → 应提示对方不允许组队（`EXPECTED_REJECT`）。
  2. `QaBeta` 再次按 `Alt+P` 开启「允许组队」。`QaAlpha` 发送组队邀请，`QaBeta` 弹出邀请框后先点**拒绝** → 双方均未入队且 A 收到拒绝反馈。
  3. `QaAlpha` 再次邀请，`QaBeta` 点**接受** → 双方组队面板（`P`）和队伍血条面板（`GroupHealthPanel`）均显示 `QaAlpha`（队长）与 `QaBeta`（队员）。
- **验收**：双端组队名单与队长标识一致；`GroupHealthPanel` 正常显示无遮挡。

### T-02 组队频道聊天与玩家指令（`@grouproll` / `@grouprecall`）
- **步骤**：
  1. `QaAlpha` 与 `QaBeta` 在组队频道（`!!` 或组队频道按钮）互发消息，验证 `QaGamma`（未入队）完全看不到。
  2. `QaAlpha` 在聊天框输入 `@grouproll`（掷骰子）→ 验证队内 A/B 均看到 1–100 随机点数播报。
  3. `QaBeta` 输入 `@togglegrouprecall` 开关天地合一/组队召唤允许态；验证队长执行 `@grouprecall` 时的正常行为或缺少对应装备/条件的清晰系统反馈（如无天地合一装备按规则提示则记 `EXPECTED_REJECT`）。
- **验收**：组队消息严格隔离；指令有明确服务端反馈且无异常。

### T-03 组队同图打怪：血条同步、道士辅助与经验共享
- **步骤**：
  1. `QaAlpha` 与 `QaBeta` 一起走出比奇城到野外刷怪区，记录双方当前等级与经验值。
  2. `QaAlpha` 抗怪受击掉血 → 核对 `QaBeta` 画面中 `GroupHealthPanel` 实时同步 `QaAlpha` 掉血。
  3. `QaBeta` 对 `QaAlpha` 施放**治愈术**（以及已学的防/魔辅助技，如幽灵盾/神圣战甲术）→ 核对 `QaAlpha` 血量回复且头顶/Buff 栏收到增益图标。
  4. `QaAlpha` 主攻、`QaBeta` 协助（或站在经验共享范围内）击杀至少 2 只野怪 → 核对服务端与双端日志：**双方均获得组队经验**，且组队掉落可由队友拾取/按队内规则生效。
- **验收**：双端血条同步延迟正常；经验共享真实生效；辅助技能跨玩家生效。

### T-04 LFG（寻找队伍）发布、浏览与入队
- **步骤**：
  1. `QaAlpha` 打开组队窗（`P`），打开 LFG 设置（`GroupLfgInputDialog`）填写招募说明并开启招募。
  2. 未入队的 `QaGamma` 打开组队窗查看 LFG 列表 → 应看到 `QaAlpha` 的招募条目，发起加入申请。
  3. `QaAlpha` 收到入队请求并批准 → `QaGamma` 加入队伍，三端队伍列表均显示 3 名成员。
- **验收**：LFG 广播、列表刷新、申请与批准闭环通畅。

### T-05 踢出队员、队长转移与主动退队
- **步骤**：
  1. `QaAlpha` 在组队面板将 `QaGamma` **踢出队伍** → 验证 `QaGamma` 队伍面板清空、A/B 列表同步移除 `QaGamma`。
  2. `QaBeta` 主动点击**离开队伍**（或先测试把队长移交给 `QaBeta` 后再解散/退队）→ 验证双方离开队伍后，再次单杀野怪时不再给原队友分经验。
- **验收**：退队/踢人后无残留幽灵血条，经验共享立即解除。

---

## 本关验收交付物

- `goal-list/reports/M05-report.md`
- 核心截图：`T01-group-formed-A/B.png`、`T03-group-hunt-heal-A/B.png`、`T04-lfg-join.png`、`T05-group-disband.png`
- 同步更新 `PROGRESS.md` 与 `BUGS.md`
