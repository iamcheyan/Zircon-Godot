# Goal：GodotClient EI 遗留 UI 待办分批收敛与实修（WorkBuddy 过夜任务）

> 这是一个独立、自包含的 OMP Goal。新会话没有聊天上下文，必须按本文执行。目标不是重写整个客户端，而是以仓库中的遗留 UI 总账为入口，核实现状、分批挑选有证据且可独立完成的缺口，实际修复并验收；不能安全完成的则留下可接手证据。用户特别要求：**每完成一个独立小改动，立即单独 commit 并 push，绝不能攒一批后再提交。**

## 0. 仓库、授权与硬边界

- 仓库：`/home/tetsuya/development/zircon`；分支 `master`；远端 `origin`（iamcheyan/Zircon）。
- 任务入口总账：`docs/LEGACY_UI_PROGRESS_2026-09-25.md`。
- 主要事实/证据：`docs/LEGACY_EI_UI_AUDIT_2026-09-23.md` 及其引用的 `Mir3-Research/docs/research/ei-ui-layout/` 研究记录。先查证据和源代码，不要按本任务书里过时的状态标签盲目开工。
- 可参考但不得覆盖的现有完成记录：`docs/GEMINI_UI_VERIFICATION_2026-09-24.md`、[docs/LEGACY_HUD_ACCEPTANCE_2026-09-24.md](https://github.com/iamcheyan/Zircon-Godot/blob/a4433fc626b148b7db0b080d2d67a8d035b26b91/docs/LEGACY_HUD_ACCEPTANCE_2026-09-24.md)、`docs/LEGACY_UI_PROGRESS_2026-09-25.md` 后续追加章节、审计文档 2026-10-03/04 章节，以及仓库当前提交历史。
- 用户要求用 WorkBuddy 完成本 goal。沿用 OMP 已配置的 WorkBuddy 路由 `magpie/group/workbuddy`；不要切换付费模型或自行升级 OMP。
- 本轮启动时工作树有多处用户资产。已知必须原样保留的 dirty 项包括：`GodotClient/Controls/NPCDialog.cs`、`GodotClient/Scripts/GameScene.cs`，以及 `Backup/`、core dump、数据库备份、`Tools/CharPosSetter/`、`Tools/NpcFaceWriter/`、`Tools/npc_faces.py`、`docs/MAP_NAMING_ALIGNMENT_REPORT_2026-10-04.md`、`docs/screenshots/gear/`、`docs/screenshots/guards/positions/` 等。**不要编辑、暂存、删除、重置、覆盖或提交这些文件/目录。**开工第一步以 `git status --short` 重新发现并保护所有 dirty/untracked 内容，不以此清单替代实时检查。
- 当前有正在运行的 Godot 客户端，禁止杀进程、重启客户端/服务端、抢占测试账号或覆盖其运行产物。先用 `pgrep -af 'godot|ServerCore'` 只读确认；测试若必须重启/登录/操作角色、服务端或数据库，跳过该验证，保留为阻塞，继续其它任务。
- 禁止写入或同步 `System.db`、`Users.db`、生产数据；禁止提交凭据、账号数据、core dump、备份、构建产物、截图中含个人/敏感信息的材料。
- 禁止 `git reset/checkout/clean/stash`，禁止 force push。每次只 stage 自己本轮修改的精确路径。
- 未经可验证证据，不能宣称与 EI 目标版本一致。研究 EXE/WIL/WIX 身份不确定时，区分“静态证据”“本地资源/运行验证”“目标版本未证实”。不得把候选帧、代码存在、编译通过写成运行验收通过。

## 1. 任务目标与执行节奏

彻底核对待办总账中的未完成项，剔除已由后续审计/提交解决的旧项；按下方批次顺序推进。每一项均遵循：

1. 读项目 `AGENTS.md`、对应窗口源码、总账、最新审计章节及引用的研究资料；`docs/codebase/_index.md` 有相关实现文档时先读。
2. 重新确认源代码/远端状态；在动手前记下本批要修改的精确文件，避免碰撞任何脏文件。
3. 先把“期望行为—原版证据—当前行为—差异—验证方法”写清楚。证据不足的项目转为阻塞记录，不猜帧号/坐标/语义。
4. 仅做一个小而独立、可回滚的修复或资料闭合；一个独立改动一个 commit。**完成修复和所需验证后立即 `git add <精确文件>`、中文 commit、`git push origin master`，随后用 `git ls-remote origin refs/heads/master` 核验远端 SHA 已包含该 commit，再开始下一项。**不能因为任务看起来很小而攒提交。
5. 每个提交前运行 `git diff --check`；代码改动按需运行 `dotnet build GodotClient/ZirconClient.csproj --no-incremental`。不得让一个有明确失败测试的提交以“以后再说”方式推送；若构建失败，定位并修复或撤回自己尚未提交的更改（只回滚自己文件），已有用户修改绝不动。
6. 若需要写进度总账，应在该小改动同一提交中只更新相应行，标出证据、验证、commit/hash、未决项；不得重写大段历史、篡改过往日志或将 `[!]` 误改为 `[x]`。
7. 遇到需用户产品/安全决策、目标 EI 版本实物、第二在线玩家、运行中数据库写入、不可逆动作、客户端登录互斥或与用户 dirty 文件重叠的项，登记清楚阻塞和需要的证据，跳过该项继续下一个独立批次。
8. 每轮执行要保持增量。不要长时间无提交；目标是用一个夜间 Goal 尽量多完成有证据、低风险的小项。不得为了耗用额度而做无效改动、重复审计或虚构成果。

## 2. 第零批：过期状态清理与基线

- 先确认当前 `master` 与 `origin/master` 的关系、完整 `git status --short --branch`、最近提交、当前游戏进程和当前可用构建环境。
- 通过后续日志检索总账中所有 `[ ]/[~]/[!]` 条目，重点核对 2026-09-25 总账之后审计文档新增的 2026-10-03/04 完成项，避免重复修复已完成的腰带、聊天滚动条/内容消失、建角光球辉光、选角瞬闪、HUD 已完成项等。
- 产生一个简短、机器/人都可读的“本轮基线和差异清单”，记录在总账的本次进度附录；若本轮确实没有新证据且不需代码修改，可单独提交此清单，但不能只靠重复整理文档消耗整晚。
- 确认工作树被他人同时修改时，不等待时盲改：对同一文件停止，换下一个批次。

## 3. 第一批：技能书遗留（优先）

从总账“技能书”部分筛选仍有效项目，逐项静态核查 `GodotClient/Controls/MagicDialog.cs` 及相关控件/映射资源。潜在缺口包括：根窗口 RECT/画布尺寸证据；左侧分类控件的真实点击区域和动作；技能详情与 `Magic.exp`/技能 ID 的绑定；技能 ID 到 MIcon 帧的映射；技能书与常驻 MagicBar 的行为联系。

实施规则：

- 首先依据 EI 静态证据/资源身份逐条复核，不把“源码里有六个按钮”当作点击语义证明。
- 对有可靠证据且与现有 UI 状态一致的独立小差异，可修复并测试；涉及目标版本素材身份、用户偏好或未证实业务动作时只补证据/标阻塞，不臆造。
- 每个小修复单独 build、`git diff --check`、commit、push、远端核 SHA。不要触碰 `NPCDialog.cs`、`GameScene.cs`。

## 4. 第二批：背包差异

核查 `InventoryDialog`、物品 cell/tooltip 与资源调用链，结合 EI `inventory.wil/.wix` 与当前 Godot 实际读取的 `StoreItem.Zl`。总账中的“Inventory 映射错库”属于待重新核实假设；以审计文档最新版为准，不得重复采用已被纠正的旧结论。

可分成独立小项：

- 仅在具体 item/frame 有可重复证据时，修复单个明确映射/渲染差异；不要建立未经验证的全量错误表。
- tooltip 的锚点、越界裁切、层级如可在源码和当前画面证据中确定，可分项修复。
- F161/F162、F264/F265、Interface1c F267/F268 的业务语义必须先找证据；没有就列 pending。
- 普通背包、NPC 买卖/修理、仓库与交易模式需要真实服务器回归的，本轮现有游戏/测试账号正在使用时禁止接管；写明复测命令/步骤，保持未验收。
- 任何图标索引修复均须避免以旧的 Inventory.Zl 错库假设推断；复核 Godot 实际 DXItemCell 资源路由及对应证据。

## 5. 第三批：非冲突窗口小缺口

依总账逐个核查设置、公告通知、退出/登出、坐骑、任务窗、组队/行会等尚未完成窗口。先核最新代码和后续审计日志，避免重做既有修复。一次只选一个窗口中的一个有证据差异，做到最小修复和回归；窗口本身需要真实交互却无法在不打断现有客户端时完成时，不宣称通过。

优先级建议：

1. 可从已有可靠证据安全修复的纯布局/状态/数据绑定问题；
2. 设置窗口的单个独立持久化/开关行为（不得将 visual-only 与真实配置状态混淆）；
3. 公告/任务/组队等纯客户端可测试且不会造成服务端副作用的行为；
4. 依赖第二玩家、服务端活动、登录状态或版本证据的项目留阻塞。

NPC 对话/商店窗口代码所在 `NPCDialog.cs` 当前是用户未提交修改文件，本轮禁止改它。`GameScene.cs` 同样禁止改。若某窗口唯一实现入口恰在这两个文件，先做只读调查、留下精确证据并跳过代码编辑。

## 6. 第四批：主 HUD 聊天视觉与快捷区

总账的主 HUD 聊天颜色/字体/描边/底色/行距/裁切、按钮悬停/按下资源及命中区域须对照 2026-10-03 最新审计和当前实现。HUD 最近已有一轮 13 项验收，不要重新做已闭合项目。

- `GameScene.cs` 当前用户有未提交修改，严格禁止修改；如需要调整只能先记录建议，不能通过另建脚本绕过用户文件边界。
- 可在不改脏文件的其它控件/样式文件做独立差异修复，但必须证明调用路径和实效。
- 不为取得截图接管正在运行客户端或杀掉其他用户进程；无法安全截图时采用现有证据并标注限制。

## 7. 第五批：更新台账与收尾核对

持续同步 `docs/LEGACY_UI_PROGRESS_2026-09-25.md` 中本轮真正改动的对应状态，不把全部工作标为完成。需要新增证据时，引用已有研究文件的精确路径/章节；勿猜文件行号。末尾新增“2026-10-06 WorkBuddy 夜间批次”简短条目，包含：实际完成/推送 commit、每批验证、明确阻塞、未触碰的脏文件和剩余建议顺序。

在最后一个小项后：

- 确认当前分支仍为 master；`git status --short` 里只允许本轮未完成且明确报告的自有文件，用户原有 dirty/untracked 文件保持字节/状态未动。
- 确认 `git log` 中每项独立改动有单独提交；每个 commit SHA 都被实时 `git ls-remote origin refs/heads/master` 覆盖。
- 对最近所有本轮 C# 改动至少跑一次 `dotnet build GodotClient/ZirconClient.csproj --no-incremental`；报告真实 exit code/错误数。若编译不通过，不能说通过。
- `git diff --check`；检查没有误暂存用户资产、数据库、core dump、敏感文件或大体积运行产物。
- 不用 `git status` 的整体 dirty 误报为“goal 未完成”——本轮开始就有用户改动，必须与起始基线区分。

## 8. 严格的提交/推送协议（本任务最重要）

用户要求：**任何一个小功能/小差异做完，就立即提交一次并推送一次，然后才开始下一项。**

每项流程固定为：

```bash
git diff --check
dotnet build GodotClient/ZirconClient.csproj --no-incremental   # 本项改 C# 时
# 只暂存本项自有路径
git add <本项精确路径>
git diff --cached --check
git diff --cached --stat
git commit -m "修复/对齐：<具体小项>"
git push origin master
git rev-parse HEAD
git ls-remote origin refs/heads/master
```

若 push 失败或远端非预期变化：停止该项及后续写操作，保留本地 commit，不 force push；把错误与两端 SHA 如实报告。不要使用 `git add -A`。如果本项只改变文档，也必须单独提交并推送。不得把代码、报告、别人的 WIP 捆成一个大提交。

## 9. 完成标准与诚实汇报

Goal 持续工作，直至所有仍可安全完成的批次已逐项处理；不得以“时间到了”虚报全完成。遇到技术阻塞则尽可能继续其它无关批次。最终汇报：

- 实际完成的小项数量和简要名称；
- 每项 commit short SHA，以及远端核验结果；
- 实测构建/测试命令和结果；
- 哪些条目因版本身份、第二玩家、运行中客户端/服务端、证据不足或脏文件保护仍未完成；
- 本轮起始已存在且原样保留的用户修改；
- 建议下一批的精确待办，不要要求用户阅读过程日志才能判断结果。

不得把“读过待办”“写了报告”“编译成功”当作实际 UI 修复；不得声称完成了没有实际验证的屏幕/网络/游戏行为。