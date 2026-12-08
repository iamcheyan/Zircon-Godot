# M11 hx90 任务、成就与 NPC 进阶服务验收记录

## 当前结果（2026-12-06）

M11 保持 `BLOCKED`。本轮仅验证不修改任务/奖励状态的运势查询入口。

QaDecA 在 legacy 普通客户端按目标卡记录的 `Ctrl+W`。截图显示的是左侧角色/装备面板，没有可辨认的运势查询窗口或物品结果列表；客户端日志没有 `FortuneCheck` 请求。不能把现代 `FortuneCheckerDialog` 源码存在或快捷键定义当作 legacy 实机可达证据。

任务接取/推进/提交/放弃重接、追踪器、里程碑领奖、精炼/铸造/镶嵌、宝箱/礼包和真实运势查询均未验收；未使用 GM，未修改数据库，未登记 BUG。

## 运行边界

- ServerCore `3884825`，QaDecA `3885603`，仅 loopback 7000/3000。
- 截图：`/tmp/qa-r14-a-fortune.png`。
- 客户端日志：`/home/tetsuya/.local/state/zircon-hx90-qa/client-A.log`；未出现 `FortuneCheck`。
- 服务端日志：`/tmp/zircon-hx90-qa-server-20261206-r14.log`。
## hx90 legacy 裸 J 任务日志入口（2026-12-08）

QaDecA 普通 legacy UI 裸按 `J` 后打开左侧任务日志，截图可见 `QUESTS`/`DONE QUESTS` 页签，任务列表为空；再次按 `J` 后窗口关闭、世界与 HUD 恢复。任务日志入口打开/关闭子项 PASS；未选择任务、接取、推进、提交、放弃、领奖或修改任务状态。

M11 模块继续 `BLOCKED`：任务接取/推进/提交/放弃重接、追踪器、里程碑领奖、NPC 进阶、宝箱/礼包和真实运势仍未验收。

证据：`/tmp/qa-r67-a-quest-before.png`、`/tmp/qa-r67-a-quest-open.png`、`/tmp/qa-r67-a-quest-closed.png`；`GodotClient/Scripts/GameScene.cs:2335-2337`、`KeyBindManager.cs:133`；ServerCore `2501038`、QaDecA `2501737`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy 裸 L 任务追踪器入口（2026-12-08）

QaDecA 普通 legacy UI 裸按 `L` 后打开底部中央任务追踪器面板，面板为空、未显示任务目标；再次按 `L` 后追踪器关闭，世界/HUD 保持可见。追踪器入口打开/关闭子项 PASS；未选择、接取、推进、提交、领奖或修改任务状态。

M11 模块继续 `BLOCKED`：追踪内容更新、任务流程、里程碑领奖、NPC 进阶、宝箱/礼包和真实运势仍未验收。

证据：`/tmp/qa-r68-a-tracker-before.png`、`/tmp/qa-r68-a-tracker-open.png`、`/tmp/qa-r68-a-tracker-closed.png`；`GodotClient/Controls/KeyBindManager.cs:124`、`GameScene.cs:2280-2282`；ServerCore `2518406`、QaDecA `2519134`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy 任务窗翻页热区未取得页面变化（2026-12-08）

普通 QaDecA legacy UI 裸按 `J` 打开空任务窗；按源码 legacy 下方翻页热区 `(290,89)` 对应屏幕 `(304,103)` 点击一次。前后截图仍只有 `QUESTS`/`DONE QUESTS` 空页，没有可辨认页面、标签或内容变化；客户端日志没有 `SendQuest`、`Milestone` 或奖励请求。未点击上方跟踪/接受热区，未改变任务状态。任务窗翻页/里程碑入口记 `BLOCKED`，不判 BUG。

证据：`/tmp/qa-r77-a-quest-open.png`、`/tmp/qa-r77-a-quest-page-correct.png`；`GodotClient/Controls/QuestDialog.cs:191-261`；ServerCore `2817377`、QaDecA `2817791`，7000/3000 已释放；监督器报告两进程退出码 143。
