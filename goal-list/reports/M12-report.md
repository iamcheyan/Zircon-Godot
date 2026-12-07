# M12 hx90 生活系统、坐骑、副本与并发验收记录

## 当前结果（2026-12-06）

M12 保持 `IN_PROGRESS`，本轮补充两个明确的前端边界：

- **T-04 Dungeon Finder**：客户端 `GameScene.cs` 中 `DungeonEnabled = false`；组队窗口、HUD 和 legacy 默认键位均没有可用的 Dungeon Finder 入口。现代 `DungeonFinderDialog` 类存在，但入口条件被关闭，不能作为当前 legacy 普通 UI 可达证据。未打开隐藏窗口、未发送 `JoinInstance`，副本列表、实例计时和退出回主世界未验收。
- **T-05 Crafting**：客户端源码没有 `CraftingDialog`、`CraftingStart` UI 发送入口或 Crafting 控件；服务端仍保留 Crafting 状态、协议处理和 `PlayerObject.Crafting`。按目标卡记录为前端尚未移植的 `KNOWN_LIMIT`，不登记现有 UI BUG。

挖矿/钓鱼、伴侣、坐骑、Dungeon Finder 正向流程、Crafting、BotRunner 8 机器人与双真人 15 分钟压力测试均未完成。既有 BUG-001（DayChanged 高频广播）继续保留。未使用 GM，未修改数据库。

## 证据与范围

- `GodotClient/Scripts/GameScene.cs`：`DungeonEnabled = false`，仅在该条件为真时切换 `_dungeonFinderDialog`。
- `GodotClient/Controls/DungeonFinderDialog.cs`：现代窗口实现存在，但不代表 legacy 入口可达。
- 本轮仅做源码与目标卡边界核对，没有启动服务或客户端，不新增运行态结论。
## hx90 伴侣入口复核（2026-12-08）

QaDecA 普通账号正常进入比奇县后按 legacy `U`。直接截图确认世界与 HUD 保持可见，但没有伴侣窗口、标题或空状态内容；客户端日志也没有伴侣窗口切换事件。源码中的 `CompanionDialog` 与 `U` 键绑定不能替代当前 legacy 实机入口。未使用 GM、未点击隐藏入口、未改变数据库状态；伴侣领养、召唤、包裹、过滤和重登持久化保持 `BLOCKED`。

证据：`/tmp/qa-r36-a-before-u.png`、`/tmp/qa-r36-a-after-u.png`；ServerCore `1704976`、QaDecA `1706081`，7000/3000 已释放。监督进程停止时无退出码，仅记录端口释放。
