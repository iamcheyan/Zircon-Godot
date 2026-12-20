# M12 hx90 生活系统、坐骑、副本与并发验收记录

## 当前结果（2026-12-10）

M12 保持 `IN_PROGRESS`。本地进度矩阵为 PASS 5、EXPECTED_REJECT 1、KNOWN_LIMIT 4、BUG 1、BLOCKED 3。

- **T-04 Dungeon Finder**：客户端 `DungeonEnabled = false`；组队窗口、HUD 和 legacy 默认键位均没有可用的 Dungeon Finder 入口。现代 `DungeonFinderDialog` 类存在，但入口条件被关闭，不能作为当前 legacy 普通 UI 可达证据。未打开隐藏窗口、未发送 `JoinInstance`，副本列表、实例计时和退出回主世界未验收。
- **T-05 Crafting**：客户端源码没有 `CraftingDialog`、`CraftingStart` UI 发送入口或 Crafting 控件；服务端仍保留 Crafting 状态、协议处理和 `PlayerObject.Crafting`。按目标卡记录为前端尚未移植的 `KNOWN_LIMIT`，不登记现有 UI BUG。
- **坐骑反向边界**：无坐骑时裸 `M` 收到 `MountFailed`，记 `EXPECTED_REJECT`；Horse 窗口“上马”按钮实际命中，但发送不存在的 `@上马` 聊天命令并收到可见错误，记 `KNOWN_LIMIT`。坐骑获取、上马/下马结果、速度/外观同步、禁骑区域和重登持久化仍未完成。

挖矿/钓鱼、伴侣、坐骑正向流程、Dungeon Finder 正向流程、Crafting、BotRunner 8 机器人与双真人 15 分钟压力测试均未完成。既有 BUG-001（DayChanged 高频广播）继续保留。未使用 GM，未修改数据库。

## 证据与范围

- `GodotClient/Scripts/GameScene.cs`：`DungeonEnabled = false`，仅在该条件为真时切换 `_dungeonFinderDialog`。
- `GodotClient/Controls/DungeonFinderDialog.cs`：现代窗口实现存在，但不代表 legacy 入口可达。
## hx90 伴侣入口复核（2026-12-08）

QaDecA 普通账号正常进入比奇县后按 legacy `U`。直接截图确认世界与 HUD 保持可见，但没有伴侣窗口、标题或空状态内容；客户端日志也没有伴侣窗口切换事件。源码中的 `CompanionDialog` 与 `U` 键绑定不能替代当前 legacy 实机入口。未使用 GM、未点击隐藏入口、未改变数据库状态；伴侣领养、召唤、包裹、过滤和重登持久化保持 `BLOCKED`。

证据：`/tmp/qa-r36-a-before-u.png`、`/tmp/qa-r36-a-after-u.png`；ServerCore `1704976`、QaDecA `1706081`，7000/3000 已释放。监督进程停止时无退出码，仅记录端口释放。
## hx90 无坐骑按 M 拒绝边界（2026-12-08）

QaDecA 普通账号在比奇县、无坐骑状态下按 `M`。截图确认角色仍步行、没有坐骑窗口或骑乘状态，世界/HUD 无明显变化；客户端日志收到 `MountFailed`。记录为无坐骑时的 `EXPECTED_REJECT`，只验证拒绝路径；未使用 GM/搭台或改变数据库。坐骑获取、上马/下马、速度/外观同步、禁骑区域与重登持久化仍未验收。

证据：`/tmp/qa-r43-a-before-m.png`、`/tmp/qa-r43-a-after-m.png`、客户端 `client-A.log`；ServerCore `1807456`、QaDecA `1808070`，7000/3000 已释放。监督进程停止时无退出码。
## hx90 钓鱼普通 UI 入口边界（2026-12-08）

只读交叉核对客户端入口：默认 `KeyBindManager` 没有 Fishing/Mining/Tame 键位；`GameScene.StartFishing()` 仅在 `GameScene.cs` 定义，无生产态调用方；`FishingDialog` 只提供收竿/取消发送路径，`FishingCast` 服务端协议存在，但当前 legacy 普通 UI 未找到可达的抛竿入口。该项记为 `KNOWN_LIMIT`（运行态未执行），未打开隐藏窗口、未发送协议或操作数据库。矿锄、钓点、资源条件和双端产物持久化仍未验收。

依据：`GodotClient/Controls/KeyBindManager.cs` 默认键位表；`GodotClient/Scripts/GameScene.cs` 的 `StartFishing()` 定义与客户端内唯一调用方搜索结果；`GodotClient/Controls/FishingDialog.cs` 收竿/取消入口；`ServerLibrary/Envir/SConnection.cs` 的 `C.FishingCast` 处理。
## hx90 legacy 裸 A 自动药水窗口入口（2026-12-08）

QaDecA 普通 legacy UI 裸按 `A` 后打开「自动药水」配置窗口，截图可见 HP/MP 配置行、调节控件和关闭按钮；再次按 `A` 后窗口关闭、世界/HUD 恢复。入口打开/关闭子项 PASS；未点击药品选择或启用控件，未改变 HP/MP、物品或数据库状态。自动使用、阈值生效和资源消耗仍未验收。

证据：`/tmp/qa-r74-a-auto-potion-before.png`、`/tmp/qa-r74-a-auto-potion-open.png`、`/tmp/qa-r74-a-auto-potion-closed.png`；`GodotClient/Scripts/GameScene.cs:2303-2305`；ServerCore `2657825`、QaDecA `2658891`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy S/Ctrl+S Horse 窗口入口与关闭（2026-12-08）
- **M12** | `IN_PROGRESS` | 空槽自动药水第一行 HP `0→100` 跨重启回读 HP100 的窄 PASS 保留；空槽启用框跨重启未回读仍 BLOCKED，不证明物品链接、自动使用、阈值触发或消耗。曾阻断客户端启动的 MirDB 并行关系索引普通 Dictionary 竞态已修复为 ConcurrentDictionary/GetOrAdd；Godot 客户端构建0 errors，普通 QaDecA 同隔离副本重新 `StartGame=Success`。自动药水 UI 同进程复核：基线空槽 HP100/MP0/启用，普通调节后 HP200/禁用，关闭重开仍 HP200/MP0/空槽/禁用；不作跨重启持久化结论，M12 统计不变。Horse 窗口入口 PASS；无坐骑 M 为 EXPECTED_REJECT；上马按钮为 KNOWN_LIMIT；现代 U 入口 `CompanionEnabled=false`、Dungeon Finder=false、Crafting/Fishing 前端缺失仍为 KNOWN_LIMIT；挖矿前置缺少可确认矿锄且不在有效矿区，保持 BLOCKED；伴侣/坐骑正向、自动喝药功能、挖矿钓鱼、副本、制作和并发仍未验收 | 5 | 1 | 4 | 1 | 3 | [本地 M12-report.md](reports/M12-report.md) / [BUG-001](BUGS.md)
QaDecA 普通 legacy UI 裸按 `S` 后打开标题为 Horse（马）的窗口；截图可见空物品格、上马/下马/隐藏/召回按钮及负重/耐力栏。再次按 `S` 后窗口关闭、世界/HUD 恢复。随后 `Ctrl+S` 也打开同类 Horse 窗口，再按 `Ctrl+S` 关闭。入口打开/关闭子项 PASS；没有点击任何坐骑动作按钮，未发送上马/下马请求或改变角色状态。

M12 坐骑正向流程仍未验收：获取坐骑、上马/下马结果、速度/外观同步、禁骑区域与重登持久化均保持未测；此前无坐骑 `M` 的 `MountFailed` 仍仅代表 EXPECTED_REJECT。

证据：`/tmp/qa-r76-a-horse-before.png`、`/tmp/qa-r76-a-horse-s-open.png`、`/tmp/qa-r76-a-horse-s-closed.png`、`/tmp/qa-r76-a-horse-ctrls-open.png`、`/tmp/qa-r76-a-horse-ctrls-closed.png`；`GodotClient/Scripts/GameScene.cs:2435-2440,11969-11979`；ServerCore `2796091`、QaDecA `2798911`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy Horse 上马按钮接线边界（2026-12-08）

QaDecA 普通账号在专用隔离副本中按 `S` 打开 Horse 窗口，按源码相对坐标 `(28,244)` 点击“上马”。截图确认角色仍步行、窗口仍打开且物品格为空；客户端收到系统聊天回执，截图可读 `Command @上马 does not exist.`，服务端没有 `MountFailed` 或坐骑状态更新。按钮实际命中并发送了聊天命令，但当前服务端命令表没有该命令；该 UI 子项记 `KNOWN_LIMIT`，不把它计为无坐骑 `EXPECTED_REJECT`。此前裸 `M` 的 `MountFailed` 反向证据保持有效。

证据：`/tmp/qa-isolated-m12-mount-reject-r1-open.png`、`/tmp/qa-isolated-m12-mount-reject-r1-after-mount.png`、`client-m12-mount-reject-r1.log`；HorseDialog 源码 `GodotClient/Controls/HorseDialog.cs:44-87`；ServerCore/client 已停止，17000/17001 已释放。
## hx90 legacy 空自动药水槽启用状态往返（2026-12-08）

QaDecA 普通账号在专用隔离副本按 `A` 打开自动药水窗口。第一行物品槽为空、HP/MP 均为 0；按源码布局点击第一行“启用”后截图确认 checkbox 从空框变为勾选，再次点击恢复为空框。客户端没有物品使用、库存变化或错误状态，角色/世界保持正常；该子项只记空槽启用控件的普通 UI toggle `PASS`，不把空槽配置扩展为自动喝药、阈值生效或资源消耗通过。

证据：`/tmp/qa-isolated-m12-autopotion-empty-r1-open.png`、`/tmp/qa-isolated-m12-autopotion-empty-r1-enabled.png`、`/tmp/qa-isolated-m12-autopotion-empty-r1-disabled.png`、`client-m12-autopotion-empty-r1.log`；`AutoPotionDialog.cs:118-126,178-190`；ServerCore/client 已停止，17000/17001 已释放。
## hx90 legacy 空自动药水槽 HP 阈值 UI 调节与复位（2026-12-08）

QaDecA 普通账号在专用隔离副本按 `A` 打开自动药水窗口，第一行物品槽为空、启用状态为关闭、HP 阈值为 0。按源码位置点击 HP `+` 一次，截图显示 `HP:100`；点击 `-` 一次后截图显示 `HP:0`，空槽仍未启用。期间没有药品使用、库存变化或错误日志。阈值控件普通 UI 调节/复位子项记 `PASS`；不据此声称服务端持久化、自动喝药、阈值触发或资源消耗通过。

证据：`/tmp/qa-isolated-m12-autopotion-threshold-r1-before.png`、`/tmp/qa-isolated-m12-autopotion-threshold-r1-plus.png`、`/tmp/qa-isolated-m12-autopotion-threshold-r1-restored.png`、`client-m12-autopotion-threshold-r1.log`；`AutoPotionDialog.cs:173-175,214-249`；ServerCore/client 已停止，17000/17001 已释放。
## hx90 专用隔离副本现代 UI 伴侣入口复测（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore 上，以普通 QaDecA 启动现代客户端 `--zircon-ui`。服务端确认 `Admin=False`、`StartGame` 成功，客户端进入地图 1、位置 `(311,297)`。按普通快捷键 `U` 后截图仍为世界/HUD，没有伙伴窗口、标题或空状态内容；客户端日志没有伴侣窗口切换或伴侣协议事件。

源码确认 `GameScene.CompanionEnabled = false`；`OpenCompanionDialog()` 和 `KeyBindAction.CompanionWindow` 分支均在该开关关闭时直接返回。因此本轮新增 `KNOWN_LIMIT`：当前构建的现代普通 UI 伴侣入口被功能开关关闭。未打开隐藏窗口，未发送领养、召唤、存取、过滤或释放请求，未改变数据库；伴侣正向流程、包裹、过滤和重登持久化继续 `BLOCKED`，不判 BUG。System.db hash 保持 `511595c3…dda865`；Users.db 结束为 `402ddd9a…08bcc`，属于一次性隔离副本登录写入。ServerCore/客户端和 17000/17001 已停止。

证据：`/tmp/qa-m12-companion-u-modern.png`、`client-m12-companion-live-A.log`、`server-m12-companion-live.log`；源码 `GodotClient/Scripts/GameScene.cs:26-27,690-696,2382-2383`、`GodotClient/Controls/KeyBindManager.cs:35`。

## hx90 隔离副本自动药水配置重启持久化未回填（2026-12-09）

源码确认自动药水行变更通过 `C.AutoPotionLinkChanged` 发送，服务端写入 `Character.AutoPotionLinks`，下次 `StartGame` 从 `StartInformation.AutoPotionLinks` 回填。使用普通 QaDecA、一次性 `/tmp/zircon-m00-isolated.VguFtc` Users.db、唯一 loopback ServerCore 和独立客户端目录复测：第一阶段按 `A` 打开窗口，第一行空槽 HP 从 `0` 调到 `100`，配置截图可见 `HP:100`；没有物品使用、库存变化或错误提示。第一次客户端异常/未完全断开导致随后的同服登录得到 `AlreadyLoggedIn`，该次不作回填结论。

停止残留 ServerCore 后再以同一 Users.db 重启唯一 ServerCore，普通 QaDecA 重新 `StartGame=Success`；第二次和第三次回填截图第一行均为 `HP:0`、未勾选，未恢复 `HP:100`。客户端和服务端日志没有可归因 `AutoPotion` 更新/回执行；System.db hash 保持 `511595c3…dda865`，Users.db 最终 hash 为 `ca98ce48…96830c`。结论：普通 UI 阈值调节已证实，跨服务/客户端重启持久化未证实且当前读回为空；M12 统计不变，继续 BLOCKED，不判 BUG。证据：`/tmp/qa-m12-potion-potion-persist-r1-first-open.png`、`first-configured.png`、`restart-open.png`、`restart2-open.png`、`readback.png`、`client-m12-potion-potion-persist-r1-first.log`、`restart2.log`、`readback.log`、`server-m12-potion-potion-persist-r1.log`、`server-m12-potion-potion-persist-r1-readback.log`、`run-m12-potion-potion-persist-r1.txt`。
## hx90 普通玩家挖矿前置复核（2026-12-09）

使用普通 `QaDecA`、一次性 `/tmp/zircon-m00-isolated.VguFtc`、唯一 loopback ServerCore 和独立 `XDG_DATA_HOME=/tmp/qa-m12-mining-data` 启动默认 legacy 客户端。正常进入世界后，截图显示角色在比奇县约 `[316,298]`，当前地图不是可挖矿的 `D202`；未使用 GM、管理员命令、隐藏窗口、协议注入或人工改库。

按普通 `W` 打开背包并保存截图。背包/装备格可见，但当前截图没有可读的物品名称，也不能可靠辨认 `Pick Axe` 或 `Pick Axe Of Wind`；因此不把静态物品定义或不可辨认图标当作持有矿锄证据。没有执行挖矿动作，也没有发送 Mining/Fishing 协议，未声称动画、耐久、矿石入包或重登持久化通过。

只读静态交叉核对：探针副本 `ItemInfo` 中矿锄索引为 `816/817`；`D202` 地图索引 `137`、`CanMine=true`，`D203` 的 `CanMine=false`；`MineInfo` 仅有 4 行且全部指向 `D202`，`FishingInfo` 为 0 行。该数据说明目标前置，但不替代普通玩家实际到达矿区和挖矿证据。

本轮将 M12 T-01 挖矿子项保持 `BLOCKED`：普通角色当前未取得可确认的矿锄，且未处于有效矿区。证据：`/tmp/qa-m12-mining-login.png`、`/tmp/qa-m12-mining-inventory-w4.png`、`/tmp/qa-m12-mining-run.txt`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m12-mining-r1.log`。运行后 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` SHA-256 为 `12adca54e3d603c7e97d109c2ffdd18b649664a801e5985586824b174eff26c5`；17000/17001、7000/3000 和本轮客户端/ServerCore/Xvfb 均已释放。
## hx90 隔离副本自动药水 HP 阈值跨服务与客户端重启回读复核 r2（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`；两次启动的 `strace` 均直接记录隔离 `Database/System.db` 与 `Database/Users.db`。普通 `QaDecA`（`Admin=False`）使用默认 legacy EI UI、`Xvfb :171`、独立且两阶段共用的 `XDG_DATA_HOME=/tmp/qa-m12-potion-persist-r2-data` 登录，首轮 `StartGame=Success`，进入位置 `(318,302)`。

第一阶段正常按 `A` 打开自动药水窗口，截图确认第一行 HP/MP 为 `0/0`、物品槽为空。通过普通窗口点击将 HP 调到 `100`，配置截图显示 `HP:100`、`MP:0`；物品槽仍为空，启用状态不作为本轮持久化断言。按正常 `Alt+Q` 打开退出确认并点击 YES，客户端监督进程退出码 0；随后停止第一实例 ServerCore，再以相同隔离数据库重启 ServerCore，并用同一 XDG 用户目录重启普通 QaDecA。第二阶段 `StartGame=Success`，正常按 `A` 打开窗口，截图再次显示第一行 `HP:100`、`MP:0`，物品槽为空、启用框未勾选。隔离 `Users.db` 在首轮配置完成后 hash 为 `838e4482…bfc6`，正常退出后及重启回读后均为 `dd369b77…8098`，System.db 未变化。

结论：新增窄范围 `PASS 1`：空槽第一行 HP 阈值数值 `100` 经正常 UI 更新后，跨客户端与服务端完整重启回读仍为 `100`。这不证明物品链接、启用状态、实际自动用药、阈值触发或消耗持久化；既有“回读 HP:0”轮次与本轮配置对象/字段不完全相同，本结果只覆盖本轮直接操作的 HP 数值。M12 其它 BLOCKED/KNOWN_LIMIT 保持未验收；未使用 GM、协议注入、自动审计参数或人工改库。结束后 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，ServerCore、两阶段客户端、Xvfb 和 `17000/17001` 均清理。

证据：`/tmp/qa-m12-potion-persist-r2-world.png`、`/tmp/qa-m12-potion-persist-r2-open.png`、`/tmp/qa-m12-potion-persist-r2-hp100-corrected.png`、`/tmp/qa-m12-potion-persist-r2-configured.png`、`/tmp/qa-m12-potion-persist-r2-readback-world.png`、`/tmp/qa-m12-potion-persist-r2-readback-open.png`、`/tmp/qa-m12-potion-persist-r2-readback-exit.png`、`/tmp/qa-m12-potion-persist-r2-server.strace`、`/tmp/qa-m12-potion-persist-r2-readback-server.strace`、`/tmp/qa-m12-potion-persist-r2-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m12-potion-persist-r2-users-after-config.txt`、`/tmp/qa-m12-potion-persist-r2-users-after-config-exit.txt`、`/tmp/qa-m12-potion-persist-r2-users-after-readback.txt`。
## hx90 自动药水空槽启用状态跨重启未回读 r1（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 的唯一 loopback ServerCore 上，以普通 QaDecA、默认 legacy EI UI、`Xvfb :173` 和独立 `XDG_DATA_HOME=/tmp/qa-m12-potion-enable-r1-data` 复核。打开自动药水窗口时第一行显示 HP100、MP0、物品槽空、启用框未勾选；普通窗口点击后截图确认 checkbox 变为勾选，裁剪区域像素也明显变化。未选择药品，未调用物品使用。

随后通过普通 `Alt+Q` 确认退出，客户端监督进程退出码 0；停止 ServerCore 后重启同一隔离 Users.db，再用同一普通账号、同一 XDG 目录登录并 `StartGame=Success`。再次按 `A` 打开窗口，第一行仍 HP100/MP0、物品槽空，但启用框恢复未勾选。首阶段正常退出后的 `Users.db` hash 与第二阶段读回后均为 `a03588eb…4a7526`；两阶段 `strace` 均直接记录隔离 `Database/System.db`/`Users.db`。没有自动用药、HP/MP 变化、物品使用、`ItemsGained` 或消耗事件。

结论：普通 UI checkbox 可见切换，但空槽启用状态未跨客户端/ServerCore 重启回读；这只补充既有 M12 自动药水持久化 `BLOCKED` 边界，不新增 PASS、KNOWN_LIMIT 或 BUG。空槽没有药品，不能据此推断带有效药品链接的自动使用路径；未用 GM、协议注入、自动审计参数或人工改库。结束后 System.db hash 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，ServerCore、两阶段客户端、Xvfb 与 `17000/17001` 均清理。

证据：`/tmp/qa-m12-potion-enable-r1-world.png`、`/tmp/qa-m12-potion-enable-r1-baseline.png`、`/tmp/qa-m12-potion-enable-r1-enabled.png`、`/tmp/qa-m12-potion-enable-r1-readback-world.png`、`/tmp/qa-m12-potion-enable-r1-readback-open.png`、`/tmp/qa-m12-potion-enable-r1-readback-exit.png`、`/tmp/qa-m12-potion-enable-r1-server.strace`、`/tmp/qa-m12-potion-enable-r1-readback-server.strace`、`/tmp/qa-m12-potion-enable-r1-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m12-potion-enable-r1-users-after-config-exit.txt`、`/tmp/qa-m12-potion-enable-r1-users-after-readback.txt`。
## hx90 QaDecA 自动药水普通 UI 复测前客户端数据加载阻塞 r3（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`；普通 QaDecA 使用默认 legacy UI、独立 `Xvfb :185`、`XDG_DATA_HOME=/tmp/qa-m12-potion-r3-data` 和隔离资源根启动。ServerCore strace 直接记录实际打开 `/tmp/zircon-m00-isolated.VguFtc/Database/System.db` 与 `Users.db`；隔离 ServerCore DB、隔离客户端 `client-root/Data/System.db`、canonical 客户端 `Data/System.db` 三者 SHA-256 均为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`。

客户端启动阶段加载隔离 `System.db` 时记录 `MirDB.DBObject.Load` 的 `NullReferenceException`；之后账号登录成功，但处理 `S.StartGame` 数据期间在 `Library.ClientUserItem.Complete()` 再次出现 `NullReferenceException` 并断开连接，未收到 `StartGame=Success`、未进入世界、未打开自动药水窗口。没有执行阈值/启用 UI 操作，也没有链接或使用药品；因此 M12 自动药水行为与持久化统计均不变。当前证据未确定空引用根因，不据此登记产品 BUG。

结束后 ServerCore、Godot、Xvfb 与 `17000/17001` 均清理；Users.db 为一次性隔离运行状态，hash `faf1c6ac6647b4110921355be0e0cd8bd55cb7e6a5ed9b50656094c9acc5670c`。证据：`/tmp/qa-m12-potion-r3-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m12-potion-r3-server.strace`、`/tmp/qa-m12-potion-r3-db-hashes.txt`。
## hx90 MirDB 并行系统表关系索引竞态修复与自动药水同进程回读 r4（2026-12-10）

对 r3 首次失败追踪源码后确认：`Session.InitializeSystem()` 为每个 `DBMapping` 独立 `Task.Run` 并行调用 `DBCollection.Load()`；各 `DBObject.Load()` 会同时读写 `Session.Relationships`、`DBRelationship.LinkTargets`、`DBRelationshipTargets.PropertyTargets`。这三层在 r3 中均为普通 `Dictionary`，读取没有与写入使用同一锁，竞争可导致 `Dictionary.TryGetValue` 内 `NullReferenceException`。`DatabaseLoader.Load()` 捕获后未设置 `Globals.ItemInfoList`，后续 `ClientUserItem.Complete()` 空引用是次生错误，物品索引缺项不是首因。

修复：将三层共享索引改为 `ConcurrentDictionary`，`DBObject.Load()` 使用 `GetOrAdd` 原子创建关系、目标与队列。`dotnet build GodotClient/ZirconClient.csproj` 成功，0 errors、6 warnings。随后在唯一隔离 ServerCore（CWD `/tmp/zircon-m00-isolated.VguFtc`，仅监听 `127.0.0.1:17000/17001`）使用普通 QaDecA、默认 legacy UI、独立 `Xvfb :186` 与 `XDG_DATA_HOME=/tmp/qa-m12-dbfix-r1-data` 启动。客户端加载隔离 System.db 成功（物品500、地图627、怪物126、魔法61），普通登录及 `StartGame=Success` 成功，进入地图1 `(318,302)`；本轮客户端日志无 MirDB/`ClientUserItem.Complete` 异常。

普通按 `A` 打开自动药水窗口：第一行物品槽空、HP100、MP0、启用框勾选。普通点击 HP `+` 一次后 HP200；普通点击启用框后变为未勾选。点击关闭再按 `A` 重开，同一客户端进程内读回仍为 HP200/MP0、物品槽空、启用未勾选。正常 `Alt+Q`/YES 退出，客户端监督进程退出码0。该结果只验证本轮 UI 修改与同进程重开回读，不是跨服务/客户端重启持久化，不证明有效药品链接、自动使用、阈值触发或消耗；M12 计数不变，未登记 BUG。

canonical、隔离 ServerCore 和隔离客户端三份 System.db SHA-256 均保持 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`；Users.db 结束 hash `faf1c6ac6647b4110921355be0e0cd8bd55cb7e6a5ed9b50656094c9acc5670c`。ServerCore、Godot、Xvfb 与 `17000/17001` 已清理。证据：`/tmp/qa-m12-dbfix-r1-screens/baseline-auto-potion.png`、`hp-plus.png`、`enable-toggle.png`、`closed-before-reopen.png`、`reopened-same-process.png`、`exit-confirm.png`、`/tmp/qa-m12-dbfix-r1-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m12-dbfix-r1-server.strace`、`/tmp/qa-m12-dbfix-r1-db-hashes.txt`。
[goal-list/PROGRESS.md#E7D3]

## hx90 药水链接界面操作 r47（2026-12-11）

使用 r45 保存数据的独立副本 `/tmp/zircon-potion-r47.ECHk0Z`，操作前保存 CWD、loopback 监听和数据库打开路径。普通 QaDecA 打开背包与自动药水窗口，尝试将药水拖入第一行并勾选启用。停服后读取副本：第一行 `item=-1, HP=100, MP=0, enabled=True`，因此启用状态已保存，但没有有效药水链接；截图识别的图标不能证明链接成功。实际触发与消耗未验证，不计 PASS。

结束后客户端退出码 0，服务、Xvfb 和端口清理；System.db `511595c3…dda865`，Users.db `f2a74a14…5232d8ef`。证据：`/tmp/qa-potion-r47-isolation.txt`、`/tmp/qa-potion-r47-open.png`、`/tmp/qa-potion-r47-linked.png`、`/tmp/qa-potion-r47-enabled.png`、`/tmp/qa-potion-r47-readback.txt`、`/tmp/qa-potion-r47-client-A.log`、`/tmp/qa-potion-r47-server.strace`、`/tmp/qa-potion-r47-hashes.txt`。

## hx90 药水双击格链接尝试 r48（2026-12-11）

普通 QaDecA 在 `/tmp/zircon-potion-r48.NpWr5b` 隔离副本中依次点击背包药水和自动药水第一行；图像识别称槽中出现图标，但停服副本读回仍为 `item=-1, HP=100, MP=0, enabled=True`。本次链接未形成持久化证据；无法区分点击命中、药水资格及客户端/服务端路径，不能据此判缺陷或通过。

运行前保存 CWD、监听与数据库打开路径；客户端退出码 0、服务与端口清理。System.db `511595c3…dda865`，Users.db `f2a74a14…5232d8ef`。证据：`/tmp/qa-potion-r48-isolation.txt`、`/tmp/qa-potion-r48-linked.png`、`/tmp/qa-potion-r48-client-A.log`、`/tmp/qa-potion-r48-readback.txt`、`/tmp/qa-potion-r48-hashes.txt`。

## hx90 合格药水链接尝试 r53（2026-12-11）

canonical 数据导出中 `Mana Potion`（1333）、`Healing Potion`（1323）、`Rejuvenation Potion`（153）的 `CanAutoPot` 均为 true。普通 QaDecA 在隔离副本 `/tmp/zircon-potion-r53.0tYdM4` 中尝试依次点击魔法药及按 Godot 布局计算的第一行槽位；停服副本读回仍为 `item=-1, HP=100, MP=0, enabled=True`。本轮未证明点击命中或服务端收到链接更新，触发和消耗仍未验证，不判缺陷。

运行前记录 CWD、loopback 监听和实际数据库打开路径，客户端退出码 0，服务和端口已清理。证据：`/tmp/qa-potion-r53-isolation.txt`、`/tmp/qa-potion-r53-linked.png`、`/tmp/qa-potion-r53-client-A.log`、`/tmp/qa-potion-r53-readback.txt`、`/tmp/qa-potion-r53-server.strace`、`/tmp/qa-potion-r53-hashes.txt`。

## hx90 自动药水链接周期保存与受伤观察 r58（2026-12-11）

普通 QaDecA 在 `/tmp/zircon-potion-r58.LfGOuC` 用普通 UI 依次选择背包魔法药及自动药水第一行。等待服务端周期保存后，副本读回 `slot=0, item=1333, HP=100, MP=0, enabled=True`，证明魔法药链接已保存；这也说明 r53 短轮次未等待周期保存，原先的 `item=-1` 读数不能证明链接请求未生效。

野外受伤时观察到 HP 从 5/52 恢复至 52/52 和 `ItemChanged`，但稍后周期保存副本仍显示链接为 1333（Mana Potion），且 Mana Potion×1、Rejuvenation Potion×1、Healing Potion×3 均仍存在。不能把回血归因于自动药水，也未证明自动消耗；该完整用例仍未通过。

操作前核验 CWD、loopback 监听与数据库打开路径；客户端退出码 0，服务及端口清理。System.db `511595c3…dda865`，Users.db `b7d9e55d…b7bbf23d`。证据：`/tmp/qa-potion-r58-isolation.txt`、`/tmp/qa-potion-r58-linked.png`、`/tmp/qa-potion-r58-client-A.log`、`/tmp/qa-potion-r58-after.txt`、`/tmp/qa-potion-r58-server.strace`、`/tmp/qa-potion-r58-hashes.txt`。

## hx90 自动治疗药链接与消耗 r59（2026-12-11）

以 r58 保存副本复制到 `/tmp/zircon-potion-r59.LcL85B`。普通 QaDecA 进入时副本有 Healing Potion×3、HP 24；通过背包与自动药水界面将治疗药链接到已启用的第一行。客户端随后记录 `ItemChanged`、负重 39→38、HP 33/52→52/52。等待周期保存后副本读回 `slot=0, item=1323, HP=100, MP=0, enabled=True`、Healing Potion×2、角色 HP=52；与起始药水×3 比较消耗 1 个，记自动治疗药在低于阈值时链接并消耗的窄范围 PASS。未验证阈值边界、多槽优先级及重启后自动使用。

操作前核验 CWD、loopback 监听和实际数据库打开路径；客户端退出码 0，服务与端口清理。System.db `511595c3…dda865`，Users.db `dbf5e9cb…c98a8bc2`。证据：`/tmp/qa-potion-r58-after.txt`（起始状态）、`/tmp/qa-potion-r59-isolation.txt`、`/tmp/qa-potion-r59-701-58.png`、`/tmp/qa-potion-r59-linked.png`、`/tmp/qa-potion-r59-client-A.log`、`/tmp/qa-potion-r59-after.txt`、`/tmp/qa-potion-r59-hashes.txt`。

## hx90 自动药水配置重启后触发 r78（2026-12-11）

将 r59 已保存副本复制为新隔离轮次，普通角色独立进程重入。打开自动药水窗口后截图可见第一行红色药水图标、HP=100、MP=0、启用标记（小控件视觉状态有轻微识别限制）；随后普通野外交战日志记录 HP 52→49，紧接 `ItemChanged`、`WeightUpdate`，负重 38→37，之后 HP 恢复 52。第二次受击亦出现 HP 48、`ItemChanged`、`WeightUpdate`、负重 37→36，再恢复 52。周期保存副本只读显示第一行仍 `item=1323, HP=100, MP=0, Enabled=True`，Healing Potion 从起始 2 个降为 0，角色 CurrentHP=52；Mana Potion 与 Rejuvenation Potion 数量保持 1。证明自动药水链接跨进程重入后仍触发并消耗，记窄 PASS；未验证临界等于阈值、各职业阈值语义或多槽优先级。

同轮稍后遭普通怪物攻击死亡，客户端记录 `ObjectDied`、HP=0/52，等待后收到 `ObjectRevive`，随后 HUD 诊断 HP=104/52。周期保存副本角色 CurrentHP=52，说明该轮服务端保存状态为满血；客户端显示与保存值再次不一致，BUG-015 保持 OPEN，且不把复活结果和自动药水行为混为因果。操作前记录隔离 CWD、loopback 监听和数据库打开路径；周期保存文件时间晚于相关游玩事件，副本只读哈希不变；客户端退出码 0、服务及端口清理。

证据：`/tmp/qa-potion-restart-r78-isolation.txt`、`/tmp/qa-potion-restart-r78-auto.png`、`/tmp/qa-potion-restart-r78-world.png`、`/tmp/qa-potion-restart-r78-revived.png`、`/tmp/qa-potion-restart-r78-client.log`、`/tmp/qa-potion-restart-r78-readback.txt`、`/tmp/qa-potion-restart-r78-server.strace`、`/tmp/qa-potion-restart-r78-hashes.txt`。

## hx90 多槽优先级前置未成立 r101（2026-12-11）

普通 QaDecA 现代界面打开背包与 `A` 键自动药水窗，按坐标依次尝试把金创药（小）×3 与太阳水×1 链接到第一、二行。选择堆叠药水时客户端弹出数量框，后续换行点击落在数量框上；截图复核第一行 HP=100、第二行 HP=0，第二行未形成可用触发条件，也未产生任何 `ItemChanged` 或药水消耗。

由于第二行 HP 阈值为 0，本轮未形成“双槽同时满足”的前置条件，不能裁断优先级或缺陷；M12 计数不变。操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-priority-r101-isolation.txt`、`/tmp/qa-priority-r101-windows.png`、`/tmp/qa-priority-r101-state.png`、`/tmp/qa-priority-r101-client.log`、`/tmp/qa-priority-r101-server.strace`、`/tmp/qa-priority-r101-hashes.txt`。

## 2026-12-20 continuous route handoff

- No mining, fishing, companion, mount, dungeon or BotRunner long-stability run was started after M11. Existing narrow auto-potion/mount evidence and the known crafting/feature limits remain authoritative; BUG-001 remains open for day-light broadcast frequency.
- No new M12 result is claimed. Continuing to M13.
