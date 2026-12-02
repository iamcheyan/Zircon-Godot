# 提示词模板库（可直接复制派发给智能体）

根据你的使用方式，下面提供 **3 套现成描述词**：
- **模板 A**：交给总协调智能体 / `/teamwork` / `/goal`，按 Wave 顺序自动推进全部模块。
- **模板 B**：把单个模块派给一个独立智能体（最稳、最不易爆上下文、最易验收）。
- **模板 C**：当你审完 `BUGS.md` 决定修 Bug 时，派给修复智能体做「定点修复 + 原路径复测」。

---

## 模板 A：总控编排（长跑 / 多智能体协同）

```text
请你作为 Zircon 多人网游全系统自动化测试的总控协调者，基于 `/home/tetsuya/development/zircon/goal-list/` 目录推进测试：

1. 先完整阅读 `goal-list/README.md`、`goal-list/00-总则.md` 和 `goal-list/PROGRESS.md`。
2. 严格按 Wave 0 -> Wave 1 -> Wave 2 -> Wave 3 -> Wave 4（共 `M00 ~ M16` 17 个模块）顺序推进：
   - 先完成 M00 环境与三账号基建，验收通过后再推进后续模块；
   - 覆盖完整网游闭环、全量 UI 交互体检、全图 NPC 对话与脚本、角色数值/7 元素战斗公式/爆率统计、以及本地资料站 `/home/tetsuya/development/mir3-website/data/` 唯一权威白名单对账（仅保留并验证白名单内的 61 技能及技能书 / 366 单件物品[含 5 张套装总览卡共 371 条] / 191 怪物 / 230 活动 NPC / 24 任务 / 627 地图，白名单外一律不管）；
   - 每个模块严格遵守 `00-总则.md`：普通玩法使用普通账号双开/三开真实 GodotClient 操作，禁止用 TestHero 或 GM 命令冒充正常游玩；涉及资产与关系的用例必须小退重登核对持久化。
3. 本轮采用「**PC 桌面默认 EI 复古 UI · 独立 loopback 服务与可丢弃数据库副本 · 边测边修、修完重测**」策略：
   - 发现真实缺陷先留复现截图/日志并登记进 `goal-list/BUGS.md`，然后按最小改动层修复、重新构建、用同一套真实玩家 UI 操作路径重测相邻正反向用例，通过后标为 `FIXED_VERIFIED`；
   - 严禁为了凑通过弱化游戏规则或擅自修改 `System.db`。
4. 每完成一个模块，立刻产出 `goal-list/reports/Mxx-report.md` 并更新 `goal-list/PROGRESS.md`，然后向我汇报简洁摘要（统计表 + 新增 Bug + 关键截图路径），等待我确认或继续下一模块。
```

---

## 模板 B：单模块派单（推荐日常逐关分派）

> 把 `<模块编号与文件名>` 替换成 `M00` ~ `M16` 中任意一张卡即可。

```text
你负责执行 Zircon 多人自动化试玩测试的模块：`<模块编号与文件名>`（位于 `/home/tetsuya/development/zircon/goal-list/modules/`）。

请严格按以下要求执行：
1. 先阅读 `goal-list/00-总则.md`、`goal-list/PROGRESS.md` 以及你负责的模块卡全文。
2. 只执行本模块卡内的全部正向与反向用例，不要越界执行其他模块；固定使用 **PC 桌面默认 EI 复古 UI**，只连接 `00-总则.md` 定义的 loopback 隔离服务与可丢弃数据库副本，绝不写当前 `Users.db` 或连接远程/正式服；内容范围严格以 `00-总则.md` §5.1 的资料站白名单为准，白名单外一律不管。
3. **边测边修，修完重测**：遇到真实缺陷时，先保存复现截图与日志并登记到 `goal-list/BUGS.md`，再按最小根因层修复代码、重新构建并重启对应进程，用完全相同的真实玩家 UI 操作路径重测至通过（状态改为 `FIXED_VERIFIED`）；严禁弱化游戏规则或擅自改 `System.db` 来凑通过。
4. 必须启动真实 `GodotClient`（多人用例同时启动对应的 2~3 个普通账号实例），用真实 UI/键鼠操作完成每一步；禁止拿 GM 命令冒充正常玩家流程，前置搭台步骤必须与实测步骤分开记录。
5. 每条用例均需保留操作前/后截图（多人用例须有双端对照图）与对应客户端/服务端日志摘要，涉及资产或关系变更的必须执行小退重登核对持久化。
6. 完成后：
   - 按 `goal-list/reports/TEMPLATE-report.md` 生成 `goal-list/reports/<Mxx>-report.md`；
   - 更新 `goal-list/PROGRESS.md` 中本模块的状态与五态计数；
   - 将所有发现/已修缺陷更新到 `goal-list/BUGS.md`（若修改了代码，按 `AGENTS.md` 仅提交本次修复相关变更并推送）；
   - 最后给我一份不超过 10 行的验收摘要。
```

---

## 模板 C：定点修复与原路径复测（验收完 Bug 后使用）

> 把 `<BUG-XXX>` 替换为 `BUGS.md` 中你批准修复的缺陷编号。

```text
请你修复 `goal-list/BUGS.md` 中记录的缺陷 `<BUG-XXX>`，并完成实机复测：

1. 阅读 `goal-list/00-总则.md`、`goal-list/BUGS.md` 中 `<BUG-XXX>` 条目，以及对应 `reports/Mxx-report.md` 的复现证据。
2. 先在真实运行环境下复现该缺陷，再定位最小根因层（输入 / 客户端 UI / 协议收发 / 服务端规则 / 持久化），不要破坏既有规则或无关模块。
3. 修复后执行 `dotnet build GodotClient/ZirconClient.csproj`（若改服务端同时构建 `ServerCore/ServerCore.csproj`），并用与原缺陷完全一致的真实玩家操作路径重新走一遍对应正向与相邻反向用例。
4. 保存复测前后双端截图与日志，将 `BUGS.md` 中 `<BUG-XXX>` 状态更新为 `FIXED_VERIFIED`（附上改动文件与复测证据），并同步更新 `PROGRESS.md`。
5. 注意检查 `AGENTS.md` 中的提交规范，仅提交本次修复相关改动。
```
