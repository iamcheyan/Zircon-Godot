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
