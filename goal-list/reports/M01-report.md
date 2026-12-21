# M01 hx90 账号、选角与世界移动验收记录

## 当前结果（2026-12-08）

M01 `IN_PROGRESS`。专用隔离副本已验证普通角色 QaDecA 的一次小退选角与重登协议闭环；方向键一步移动及反向恢复等既有证据保留。自动跑、正常跑步、地图门、卷轴、六面神石、地图焦点隔离和完整位置持久化仍未完成。

| 用例 | 结果 | 证据 |
|---|---|---|
| T-01 登录/选角正向 | **PASS（含反向 EXPECTED_REJECT）** | 当前隔离副本普通 QaAlpha 以默认 EI UI 创建临时角色 `aQaTempDel`，真实进入世界后 Alt+X 小退；选角页等待 EI 删除确认并删除，服务端记录创建/删除；停止客户端后同一账号新进程重登，日志显示角色数从 2 回到 1，截图仅剩 QaAlpha，临时角色不再出现。错误密码 `BadPassword` 与重复名 `AlreadyExists` 仍为 `EXPECTED_REJECT`。 |
| T-02 走路/跑步/自动跑/负重 | **FIXED_VERIFIED** | 2026-12-20 新隔离副本完成普通 QaAlpha 正常走步、远距右键跑、legacy D 自动跑、超重拒跑、卸载恢复反向矩阵；`@make` 在线目标查找修复后，真实 `91/51` 连续右键仅记录 `RunDebug BLOCKED`/脚步，轻载 `50/51` 真实 D 记录 `MoveTiming distance=2 running=True animation=Running`。修复前 EI 裸 D 被任务窗分支吞掉，修复 `GameScene.cs` 后同 UI 路径通过；服务端 `GetPlayerByCharacter` 修复重复历史角色名命中离线记录的问题。 |
| T-03 地图门过图 | 部分通过；整体仍 BLOCKED | 一组普通传送源↔D0002_001 往返窄 PASS 见 r1；目标卡仍要求至少两处不同地图连接。r7 只读导出选择了此前未实走的 `0→02` 源点 `(779,698)`，从真实 HUD `(406,416)`/绕行后的 `(419,406)` 生成独立 BFS；真实 EI 逐键路线多次产生 `DataObjectLocation/ObjectMove`，但在市场酒楼、肉摊和动态猪附近停在约 `(440–444,406)`，反向探针也只在建筑外沿移动，没有第二次 `MapChanged`。该项继续 BLOCKED，不判传送功能 BUG。 |
| T-04 小地图/大地图/焦点 | EI 路径窄 PASS；完整现代大地图矩阵不适用于默认 EI | 源码和真实 EI 证据裁定：EI 裸 `B` 是技能条，`Tab` 打开带地图名/标记/回中心的地图覆盖层；覆盖层内 `Up` 不改变世界状态，关闭后移动恢复。EI `V` 隐藏/恢复小地图，`T` 已修复为 `128→256→128` 并保持右对齐。2026-12-21 r24 修复并验证真实 HUD 聊天输入条点击、输入焦点、`Up` 互斥、Escape 清空和移动恢复。地图覆盖层内容区与“回到中心”点击没有误触发移动或传送。保留窄 PASS，不把现代 `B` 大地图路径外推到默认 EI。证据：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t05-stone-20261220-164007/t04-before-tab.png`、`t04-tab-open.png`、`/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-r24-20261221-124930/screens/chat-focus-text.png`、`chat-focus-up.png`、`chat-escape.png`、`chat-after-escape-up.png`。 |
| T-05 六面神石/卷轴 | 部分通过；回城卷为 KNOWN_LIMIT | 普通 QaAlpha 已在默认 EI UI 真实打开背包，悬停确认随机传送卷 `1/750`；双击后服务端 `ItemUse grid=Inventory slot=3 count=1`，客户端收到 `ItemChanged`、`SafeZoneChanged`、`WeightUpdate` 并播放 `TeleportOut/TeleportIn`，重开背包后该格为空，坐标 `(449,407)→(93,144)`。第一枚六面神石既有取消/500 金币收费传送证据保持；r8 用不同的 110 步健康 EI 路线从 `(441,400)` 到达 `(379,445)`，源码规定的左键按下/释放路径真实收到 `NPCCall`/`NPCResponse`，对话显示 500/1000/1000/1500/2000 选项，Escape 取消回世界且无扣款/切图。r7 的牛/建筑市场阻挡与 T-03 候选证据保持；第二神石仍未触达，未把前置结果记为第二石 PASS。回城卷 ItemInfo 存在但无 NPCGood，按数据口径记 `KNOWN_LIMIT`，不改库；BUG-026 已 FIXED_VERIFIED。证据：既有 T-05 证据、`/workspace/zircon-qa-artifacts/goal-longrun/m01-t05-second-stone-r8-20261221-0115/screens/route110.png`、`stone-left-dialog.png`、`stone-cancel.png`、`stone-r2-dialog2.png`、`stone-left-events.txt`、`cleanup-proof.txt`。 |
| T-06 小退选角与重登 | **PASS（精确位置持久化）** | 2026-12-20 新隔离服以 QaAlpha 记录初始坐标 `(474,402)`；真实 Alt+X 确认后同连接 `GameLogout`/`StartGame=Success` 回到 `(474,402)`；完整退出后换新 Xvfb 与新 GodotClient 进程重登，仍为 `(474,402)`。两次重登地图均为比奇县，未掉档或回出生点。 |

## 2026-12-21 r8 健康 EI 快照：另一侧到达第一枚神石并复测取消

使用原始 paced 健康 disposable 快照复制到 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t05-second-stone-r8-20261221-0115/`，ServerCore 实际 CWD 为该目录，仅监听 `127.0.0.1:17990/17991`；普通 QaAlpha、PC 默认 EI UI、独立 Xvfb `:278`/openbox，System.db hash `511595c3…dda865`，清理 proof 确认本轮进程和端口释放。

从真实重登 `(441,400)` 独立 `.map` BFS 得到 110 步路线，和 r7 的 `(441,392)` 起点路线不同。真实每键慢速行走到达比奇第一枚六面神石邻格，HUD 显示 `(379,445)`，截图显示神石和 NPC 轮廓；事件持续 `DataObjectLocation/ObjectMove`。按源码核对 EI NPC 交互为左键按下记录对象、左键释放发送 `C.NPCCall`，在神石图像中心真实左键后客户端收到 `NPCResponse`，服务端记录 `NPCCall/NPCCallDone`，对话显示五项传送费用。

按 Escape 取消后截图回到世界 `(379,445)`，取消事件没有 `CurrencyChanged`、`MapChanged` 或 Teleport。第一项收费传送已有之前独立真实证据，本轮没有把因脚本超时而中断的尝试当作新收费结论。r8 仍未进入边境城，第二神石未执行；M01 继续 `IN_PROGRESS`。

证据目录：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t05-second-stone-r8-20261221-0115/`；关键文件 `route-stone-r8.txt`、`route110-events.txt`、`screens/route60.png`、`screens/route80.png`、`screens/route110.png`、`screens/stone-left-dialog.png`、`screens/stone-cancel.png`、`stone-left-events.txt`、`stone-left-server-events.txt`、`cleanup-proof.txt`。

## 2026-12-21 r7 健康 EI 快照：第二神石与新 T-03 门候选

使用从 paced 快照复制出的 disposable `Users.db`，新运行目录 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t05-second-stone-r7-20261221-0048/`，ServerCore 实际 CWD 为该目录，仅监听 `127.0.0.1:17980/17981`；System.db SHA-256 保持 `511595c3…dda865`，客户端为普通 QaAlpha、PC 默认 EI 复古 UI、独立 Xvfb `:277`/openbox。启动日志确认真实进入世界位置 `(441,400)`，清理证明确认本轮进程和端口均已释放。

先做四方向单键对照：Up/Left/Right/Down 均能产生真实位置更新，坐标在 `(440–441,399–400)` 间变化，排除焦点和输入链路故障。第二神石旧路径没有复用；从 `(441,392)` 独立 `.map` BFS 到比奇石邻格 `(379,444)` 118 步，前 60 步绕行到 `(406,417)`。第 61–80 步遇到移动牛，事件从 `DataObjectLocation/ObjectMove` 转为 `UserLocation`，等待 12 秒后出现一次 `ObjectAttack/HealthChanged`；北向与西向反向探针只能在摊位外沿推进，未产生 NPC 呼叫或石头对话。T-05 第二石仍为前置 BLOCKED。

随后只读 MirDB 导出确认地图 0 未实走候选 `0→02` 源点 `(779,698)`，与此前已尝试的 `(643,15)` 不同。独立 BFS 从真实 `(406,416)` 和绕行后的 `(419,406)` 分批按每键约 1.1 秒执行；角色累计到达约 `(444,406)` 后被酒楼/肉摊建筑和动态对象反复截断。North/Left 脱离探针可短暂回到 `(419,406)` 或 `(440,406)`，但到门点的路线始终没有第二次 `MapChanged`，也没有新地图首帧；因此 T-03 继续 BLOCKED，不登记传送 BUG。

证据目录：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t05-second-stone-r7-20261221-0048/`；关键文件 `single-direction-probe.txt`、`north-probe-events.txt`、`route-from-441-392.txt`、`route-map0-02-from419-406.txt`、`map0-movements-readonly.txt`、`route20.png`、`route40.png`、`route60.png`、`meat-left25.png`、`map0-02-from419-route60.png`、`process-proof-before-cleanup.txt`、`cleanup-proof.txt`。

## hx90 专用隔离副本 T-06（2026-12-08）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore `127.0.0.1:17000/17001` 上，仅使用普通账号 QaDecA。进入世界后按 `Alt+X` 打开注销确认框；按键确认未触发，随后依据 `LogoutConfirmDialog` 的已读布局，在实际 800×600 窗口点击计算出的 YES 中心 `(293,286)`。客户端日志记录 `GameLogout`，回到人物选择后自动再次发送 `StartGame`；第一次返回 `Delayed`（冷却中），3 秒后重试返回 `Success`，再次进入 `QaDecA`、地图 1。

登出前确认框截图显示比奇县约 `[458,393]`；同连接小退重登稳定截图显示 `[458,339]`。随后按 `Alt+Q` 打开 F800 退出确认框，依据 `ExitGameDialog` 已读的窗口布局，在实际 800×600 窗口点击计算得到的 YES 中心 `(408,286)`；监督器报告客户端退出码 `0`。使用同一普通账号和受保护启动方式重新启动 GodotClient，日志再次记录登录角色数 `1`、`StartGame=Success` 和 `进入游戏! 玩家: QaDecA, 位置: (458,399)`，稳定截图再次显示比奇县与可见角色，坐标约 `[458,389]`。

完整协议验证：小退回选角、同连接重登、完整进程退出、重新启动并重登均成功，未掉档或卡登录；两次重登坐标分别约 `[458,339]` 与 `[458,389]`，不同于退出前 `[458,393]`，因此不宣称精确位置持久化。M01 T-06 计为协议/世界恢复 PASS；其余 M01 用例状态不变。

证据：`/tmp/qa-isolated-m01-logout-before.png`、`/tmp/qa-isolated-m01-logout-confirm.png`、`/tmp/qa-isolated-m01-logout-after-settle.png`、`/tmp/qa-isolated-m01-altq-before.png`、`/tmp/qa-isolated-m01-altq-confirm.png`、`/tmp/qa-isolated-m01-altq-restart-after.png`；日志 `client-m01-logout.log`、`client-m01-altq.log`、`client-m01-altq-restart.log`。本轮末 ServerCore、客户端和 17000/17001 均停止/释放。
## hx90 专用隔离副本 T-03 地图门普通步行（2026-12-08）

本轮修正了静态候选与实际客户端地图的索引差异：登录包日志显示 `MapIndex=1 -> 0 (Bichon Town)`，客户端实际加载 `/tmp/zircon-m00-isolated.VguFtc/Map/0.map`，不是此前静态筛选的 `1.map`。客户端数据库明确从临时根 `/tmp/zircon-m00-isolated.VguFtc/client-root/Data/` 加载，服务端 CWD 为 `/tmp/zircon-m00-isolated.VguFtc`，仅监听 `127.0.0.1:17000/17001`；两边 `System.db` SHA-256 均为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`。

普通方向键输入先经过真实窗口焦点校准；单步输入产生脚步音效和玩家位置变化。随后从约 `(440,383)` 按独立 `.map` 解析生成四方向普通步行路径，走向 `0 / Sabuk Wall Entrance` 区域中心约 `(98,324)`，路径 453 步，目标格可站且 BFS 可达。终点截图约显示 `[330,326]`、仍在比奇县城墙附近。客户端日志全程只有初始 `加载地图: MapIndex=1 -> 0 (Bichon Town)` 与一次 `[MapView] 加载 0: 800x800`，没有 `0→3` 的第二次地图加载、切图或新地图首帧。

结论：普通移动链路通过，但本轮没有取得普通玩家踩门过图闭环；T-03 继续 `BLOCKED`，不判客户端或服务端 BUG。证据：`/tmp/qa-isolated-m01-map-before.png`、`/tmp/qa-isolated-m01-map-sabuk-after.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m01-map.log`。本轮结束时客户端、ServerCore、17000/17001 均停止/释放。
## hx90 专用隔离副本 T-03 道馆门普通输入复测（2026-12-08）

依据当前隔离副本 `MovementInfo`/`MapRegion`，选择实际客户端地图 `0.map` 的道馆门源区域：四个可站源格 `(206,52)`、`(207,51)`、`(208,50)`、`(209,49)`，对应 `0 / 0 / To Taoist Temple Gate -> 1 / 1 / From Bichon Landing`。本轮客户端从临时 `client-root/Data/System.db` 加载副本，服务端 CWD 为 `/tmp/zircon-m00-isolated.VguFtc`，仅监听 `127.0.0.1:17000/17001`，两份 `System.db` SHA-256 一致。

QaDecA 重新进入地图 0 的约 `(330,326)` 后，通过真实 X11 窗口使用原生左键鼠标行走，鼠标保持道馆门方向并持续 300 秒；角色实际移动到截图可见约 `[322,319]` 后停止，客户端记录脚步音效及 `DataObjectLocation/ObjectMove`，但没有继续抵达四格门区域。随后显式焦点校准后发送单个 `Up`，截图仍为 `[322,319]`，未产生新的脚步或玩家位置变化。全程客户端只有初始一次 `[MapView] 加载 0: 800x800`，没有 `0→1` 的第二次地图加载或新地图首帧。

结论：已证明本轮普通鼠标输入实际移动过角色，但动态阻挡/寻路未能把角色可靠带到道馆门源区域；没有普通玩家过图闭环，不判 BUG，T-03 继续 `BLOCKED`。证据：`/tmp/qa-isolated-m01-taoist-current.png`、`/tmp/qa-isolated-m01-taoist-west15.png`、`/tmp/qa-isolated-m01-taoist-single-up.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m01-taoist.log`。本轮结束时客户端、ServerCore、17000/17001 均停止/释放。
## hx90 专用隔离副本 T-04 地图视觉与聊天焦点复测（2026-12-08）

在临时客户端数据库根 `/tmp/zircon-m00-isolated.VguFtc/client-root/Data/` 与 loopback ServerCore 上使用 QaDecA 普通账号。客户端日志确认 `System.db` 从临时根加载，服务端仅监听 `127.0.0.1:17000/17001`。

实机顺序为基线、`V`、`V`、`T`、`T`、`Tab`、`Tab`。截图显示：`V` 隐藏/显示右上角 legacy 小地图；显示时小地图约 128×128。`T` 在 legacy 小地图可见时切换其 surface 尺寸，源码对应 128↔256；随后再次按 `T` 恢复。`Tab` 打开明显区别于世界画面的完整地图覆盖层，再按 `Tab` 关闭，日志分别记录 `[BigMap] Tab -> 打开大地图` 与 `关闭大地图`。

随后打开聊天输入并输入未提交的非空文本，按 `Tab` 后截图仍显示聊天输入内容，完整地图没有打开；证明非空聊天输入焦点优先于地图快捷键。未发送聊天内容、未移动角色、未写数据库。

本轮补强了按键和焦点边界证据，但小地图内容/尺寸视觉仍受截图缩放限制，T-04 继续按矩阵的 `部分通过` 处理，不新增 PASS。证据：`/tmp/qa-isolated-m01-focus-before.png`、`/tmp/qa-isolated-m01-focus-v-hidden.png`、`/tmp/qa-isolated-m01-focus-v-visible.png`、`/tmp/qa-isolated-m01-focus-t-large.png`、`/tmp/qa-isolated-m01-focus-t-normal.png`、`/tmp/qa-isolated-m01-focus-tab-final-open.png`、`/tmp/qa-isolated-m01-focus-tab-final-closed.png`、`/tmp/qa-isolated-m01-focus-chat-tab.png`；日志 `/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m01-map-focus.log`。本轮结束时客户端、ServerCore、17000/17001 均停止/释放。
## hx90 专用隔离副本 T-01 错误密码拒绝（2026-12-08）

使用同一临时客户端数据库根与 loopback ServerCore，仅提交 QaDecA 的故意错误密码。客户端真实窗口标题为 `ZirconClient (DEBUG)`，截图 `/tmp/qa-isolated-m01-badpass-login.png` 显示仍在登录界面，顶部明确显示 `登录失败: BadPassword`；没有进入选角或世界。服务端返回 Login 拒绝包，临时 `Users.db` SHA-256 复测保持 `53b1e1bf517088002778159998ecdc0eb4806e1e3eff3ae2c795f87ef225fe0e`。结论：T-01 错误密码为 `EXPECTED_REJECT`，不判 BUG；本轮客户端、ServerCore 与 17000/17001 已停止/释放。

证据：`/tmp/qa-isolated-m01-badpass-login.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m01-badpass.log`、`/tmp/zircon-m00-isolated.VguFtc/server-m01-badpass.log`。
## hx90 专用隔离副本 T-01 重名拒绝（2026-12-08）

普通账号 QaDecB 登录隔离副本后以 `--stay-select --legacy-create` 停在角色创建页，通过原生输入框填入已由 QaDecA 占用的名字 `QaDecA`，在创建页确认。客户端日志记录 `NewCharacter` 与 `建角色失败: AlreadyExists`；错误对话框截图 `/tmp/qa-isolated-m01-duplicate-direct-result.png` 显示“此角色名已经存在”，角色创建页仍打开，没有进入世界。临时 `Users.db` 轮次结束 SHA-256 为 `061bcd24cd3d889d424c116a7fa847fef6c62536d38924ffda1d64e9ba8aa02f`；该轮包含普通登录，不以哈希差异作为创建请求写入结论。T-01 重名记 `EXPECTED_REJECT`，不判 BUG；本轮客户端、ServerCore 与 17000/17001 已停止/释放。

证据：`/tmp/qa-isolated-m01-duplicate-direct-before.png`、`/tmp/qa-isolated-m01-duplicate-direct-typed.png`、`/tmp/qa-isolated-m01-duplicate-direct-result.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m01-duplicate-direct.log`、`/tmp/zircon-m00-isolated.VguFtc/server-m01-duplicate-direct.log`。
## hx90 专用隔离副本 T-01 临时角色删除（2026-12-08）

普通账号 QaDecB 登录同一一次性副本，在选角页通过普通“删除角色”按钮打开确认框；确认框明确提示角色不可恢复及同名限制，等待后 YES 启用。点击 YES 后客户端日志记录 `DeleteCharacter`，服务端日志记录 `[Character Deleted] Character: QaDecB`；客户端角色数从 1 变为 0，选角页截图显示“删除成功”，QaDecB 不再显示，没有进入世界。结论：T-01 临时角色删除 `PASS`，不判 BUG；本轮只写隔离副本，客户端、ServerCore 与 17000/17001 已停止/释放。

证据：`/tmp/qa-isolated-m01-delete-before.png`、`/tmp/qa-isolated-m01-delete-confirm.png`、`/tmp/qa-isolated-m01-delete-confirm-enabled.png`、`/tmp/qa-isolated-m01-delete-after.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m01-delete.log`、`/tmp/zircon-m00-isolated.VguFtc/server-m01-delete.log`。
## hx90 专用隔离副本 T-03 宫殿入口普通步行复测（2026-12-08）

使用普通 QaDecA 与临时客户端数据库根连接唯一 loopback ServerCore。非 live `MapRegion/MovementInfo` 确认地图 0 的 `Palace Entrance` 中心为 `(186,198)`，独立按 `.map` 可行走判据从实际进入位置 `(322,319)` 计算 261 步四方向路线；随后仅使用原生方向键逐步行走，每步间隔约 650ms。客户端日志产生大量 `UserLocation` 回包，证明普通移动有效，但全程只有初始 `MapView` 加载 `0`，没有 `NPCLegacy`、门事件或第二次地图加载；结束截图仍是同一室外场景。T-03 继续 `BLOCKED`，不判 BUG；本轮客户端、ServerCore 与 17000/17001 已停止/释放。

证据：`/tmp/qa-isolated-m01-portal-before.png`、`/tmp/qa-isolated-m01-portal-after-walk.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m01-portal.log`；路线依据 `/tmp/portal-path.txt`，地图连接数据来自 `/tmp/m16-isolated-probe.4sutSZ/MapRegion.json` 与 `MovementInfo.json`。
## hx90 专用隔离副本 T-04 大地图快捷键冲突复测（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore 上以普通 QaDecA 进行 Tab 与大地图覆盖层复测。当前源码 `Client/Envir/CEnvir.cs` 明确将 `MapBigWindow` 绑定为 `B`，将 `ItemPickUp` 绑定为 `Tab`；因此本轮按 Tab 后出现的 `[BigMap] Tab -> 打开大地图` 日志和地图截图与源码快捷键真值冲突，不能确认这是目标大地图快捷键路径。覆盖层中心点击后截图恢复世界/HUD，但窗口打开路径、焦点和点击归因无法独立确认；日志中的 `DataObjectLocation/ObjectMove` 也只有周期性对象更新。

结论：本轮证据无效，不新增 PASS/KNOWN_LIMIT/BUG；M01 T-04 继续 `部分通过`，大地图点击焦点隔离保持 `BLOCKED/未证实`。后续若复测，必须按源码真值使用 `B` 打开，并同时记录窗口焦点、点击前后角色坐标和可归因移动请求。隔离 System.db/Users.db 前后 hash 不变，ServerCore/客户端与 17000/17001 均清理。

证据：`/tmp/qa-isolated-m01-focus-live-before.png`、`/tmp/qa-isolated-m01-focus-live-map-open.png`、`/tmp/qa-isolated-m01-focus-live-map-click.png`、`client-m01-focus-live-A.log`、`server-m01-focus-live.log`；源码 `Client/Envir/CEnvir.cs:680-687,749-752`。
## hx90 专用隔离副本 T-04 按源码 B 键复测未打开大地图（2026-12-09）

为消除前轮 Tab/源码冲突，在同一一次性副本中以普通 QaDecA 按当前源码默认大地图键 `B`。基线截图黑屏；按 B 后截图仍黑，客户端日志没有 `[BigMap]` 打开事件。随后按预定覆盖层中心坐标单击，因大地图实际未打开，该输入落入游戏世界，客户端开始重复发送 `C.Attack`，服务端返回 `ObjectAttack`/`ObjectStruck`/`HealthChanged`；客户端派生日志显示 HP 从 52 降至 29。发现后立即停止，没有继续攻击或采取任何恢复/补偿操作。隔离 Users.db 磁盘 hash 前后相同，未见持久化变化。

结论：M01 T-04 的大地图焦点测试本轮无效；B 未形成可见打开/日志证据，后续世界攻击证明点击未命中可确认的大地图覆盖层。该轮不新增 PASS、EXPECTED_REJECT 或 BUG，不把截图/日志缺失归因为按键实现缺陷；地图输入目标/焦点确认仍 BLOCKED。ServerCore 和客户端已停止，17000/17001 及其它目标端口均释放。

证据：`/tmp/qa-isolated-m01-map-b-before.png`、`/tmp/qa-isolated-m01-map-b-open.png`、`/tmp/qa-isolated-m01-map-b-click.png`、`/tmp/qa-isolated-m01-map-b-click-later.png`、`/tmp/qa-isolated-m01-map-b-closed.png`、`client-m01-map-b-live-A.log`、`server-m01-map-b-live.log`。
## hx90 GodotClient BigMapAudit 焦点边界巡检（2026-12-09）

为区分 legacy 运行时分支与静态默认键位，使用同一隔离副本、普通 QaDecA 和 GodotClient 内置 `--bigmap-audit --bigmap-audit-out /tmp/qa-m01-bigmap-audit-r1`。该审计走 `GameScene._Input(InputEventKey)` 入口，自动记录并截图五个场景：无输入焦点按 Tab 开关、聊天输入框空焦点按 Tab、非空输入时 Tab 被输入框保留、Escape 取消输入后 Tab 恢复。客户端日志输出 `[BigMapAudit] PASS failures=0`；六张截图均为 800×600 PNG，日志同时记录地图首帧资源缺失为 0。

结论：新增一个窄范围 `PASS`：Godot legacy 运行时的 Tab 大地图开关与聊天焦点边界巡检通过。该审计使用内置输入注入和自动截图，不等同于普通鼠标点击地图导航、地图标记点击、B 键路径或完整 T-04 通过；M01 仍 `IN_PROGRESS`，其它跑步、过图、卷轴、位置持久化和多端同步状态不变。该轮 System.db hash 前后保持 `511595c3…dda865`；Users.db 从启动前 `ef03f67d…767422` 变为结束后 `de0fcd4d…8850bd`，属于一次性副本运行时写入，未触碰 live 数据。ServerCore/客户端和目标端口已停止释放。

证据：`/tmp/qa-m01-bigmap-audit-r1/s1_tab_open.png`、`s2_tab_close.png`、`s3a_chat_focused.png`、`s3b_tab_open_with_chat_focus.png`、`s4_tab_blocked_while_typing.png`、`s5_tab_after_escape.png`、`client-m01-bigmap-audit-live-A.log`、`server-m01-bigmap-audit-live.log`；源码 `GodotClient/Scripts/GameScene.BigMapAudit.cs`、`GodotClient/Scripts/GameScene.cs:2267-2278`。
## hx90 一次普通移动后完整退出/重启位置持久化复测无效（2026-12-09）

同一 `/tmp/zircon-m00-isolated.VguFtc` 一次性副本上，以普通 QaDecA、唯一 loopback ServerCore 和 `Xvfb :111` 完成首次登录、Alt+Q 退出、同一普通账号/客户端用户目录重启及 `StartGame=Success`。首次进入日志位置为 `(313,297)`；第一次 Up 后客户端出现 `UserLocation`，但 HUD/截图没有独立证明坐标变化，因此该动作不能作为持久化前置。重启日志仍记录 `(313,297)`；重启后一次 Left 出现周期性 `ObjectMove`，截图读取器对 HUD 坐标给出 `[313,297]` 与 `[312,237]` 的冲突描述，且没有可按玩家身份绑定的新坐标回执。未能证明退出前位置已改变，也未能证明重启位置等于退出前位置。

结论：该轮仅补充普通重启/StartGame 可恢复的流程证据，不记精确位置持久化 PASS/BUG，M01 位置持久化继续未验收，矩阵计数不变。System.db 保持 `511595c3…dda865`；Users.db 是一次性副本的登录/正常退出写入。本轮服务、客户端、Xvfb 与 17000/17001 已清理。证据：`/tmp/qa-m01-persist-r1-before.png`、`/tmp/qa-m01-persist-r1-after-up.png`、`/tmp/qa-m01-persist-r1-exit-dialog.png`、`/tmp/qa-m01-persist-r1-after-restart.png`、`/tmp/qa-m01-persist-r1-restart-after-left.png`、`client-m01-persist-r1-first.log`、`client-m01-persist-r1-restart.log`、`server-m01-persist-r1.log`。

## hx90 普通 QaDecA 自动跑键复测仍被 legacy 分支截获（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 的唯一 loopback ServerCore（`127.0.0.1:17000/17001`）上，以普通 QaDecA、独立 `Xvfb :115` 和临时客户端用户目录进行复测。进入世界后先用普通左键点击世界区域，再按裸 `D`，等待 4 秒后再次按 `D`，保存基线、目标点击、D 开启、D 关闭四张截图。截图中可读坐标保持约 `[312,297]`；第一次 D 截图显示任务窗，第二次恢复世界/HUD。

客户端日志有 `StartGame=Success` 和初始位置 `(312,297)`，没有 `自动跑步`、`AutoRun`、`C.Move`、`RunDebug` 或可归因玩家移动回包；只有启动阶段窗口布局日志和常规登录。服务端没有对应移动/自动跑结果。复测结束后发现并停止本轮 ServerCore 子进程，`17000/17001` 及目标端口均无监听；System.db 与客户端副本 hash 均为 `511595c3…dda865`。

源码对应当前行为：`KeyBindManager` 将 `D` 定义为 `AutoRunToggle`，但 legacy `GameScene` 在键位表前置分支把裸 `D` 切换为任务窗并返回；只有现代模式会到达 `AutoRunToggle`。因此本轮只补充 legacy 自动跑阻塞边界，不记 PASS、EXPECTED_REJECT 或 BUG，M01 T-02 继续部分通过。证据：`/tmp/qa-m01-autorun-r2-before.png`、`after-target.png`、`after-d-on.png`、`after-d-off.png`、`client-m01-autorun-r2.log`、`server-m01-autorun-r2.log`、`run-m01-autorun-r2.log`。

## hx90 普通 QaDecA 现代 UI 自动跑移动回包闭环（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore（仅 `127.0.0.1:17000/17001`）上，以普通 `Admin=False` QaDecA、现代 `--zircon-ui`、`--test-running` 现有诊断日志、独立 `Xvfb :116` 和临时用户目录运行。`--test-running` 只开启 `RunningTest` 状态日志。角色首帧为地图 1 `(312,297)`；普通左键指定世界目标后出现两次服务端确认的单格步行：`(313,297)`、`(314,298)`。按 D 后日志记录 `RunningTest INPUT phase=run canRun=True steps=2 bag=11/51 wear=0/16`，接着 `SEND distance=2 running=True direction=Right predicted=(316,298)`；客户端收到 `DataObjectLocation/ObjectMove`，并记录 `APPLY(confirmed) distance=2 animation=Running location=(316,298)` 与 `RESULT animation=Running`。

结论：现代 UI 自动跑快捷键、两格跑步请求及服务端确认回包形成直接窄范围 PASS。初始角色确有 `RunDebug BLOCKED canRun=False`，但普通步行回包后 `canRun=True`，现代自动跑随后成功；不外推 legacy `D` 任务窗覆盖、连续远距离跑、速度/耐久、负重反向规则或完整 M01。进程异常退出导致 `after-d-on/off` 截图未生成，并出现 Godot RID 泄漏告警；关键闭环由客户端 `RunningTest` 请求/确认日志和服务端对象更新直接证明。System.db 与客户端副本 hash 均为 `511595c3…dda865`；ServerCore、客户端、Xvfb 与 17000/17001 已停止。证据：`/tmp/qa-m01-modern-autorun-r1-before.png`、`target.png`、`client-m01-modern-autorun-r1.log`、`server-m01-modern-autorun-r1.log`、`run-m01-modern-autorun-r1.log`。

## hx90 普通 QaDecA 默认 EI UI 右键跑步复测仍未形成玩家请求（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 的唯一 loopback ServerCore（`127.0.0.1:17000/17001`）上，以普通 `Admin=False` QaDecA、默认 legacy EI UI、独立 `Xvfb :118` 和临时客户端目录复测。服务端 CWD 为隔离副本，启动前保存 `ss` 监听证据；客户端窗口为 `800×600`，先点击世界区域取得焦点，再发一次 `Up`，随后将鼠标移到世界右侧按住右键约 2 秒并释放。客户端从首帧 `(312,297)` 进入世界点击后的 `(317,298)`，说明本轮焦点和普通输入已到达游戏。

右键阶段客户端连续记录 `RunDebug BLOCKED canRun=False cooldownOk=True bag=11/51 wear=0/16`，没有 `C.Move`、`RightRunTest` 或玩家 `UserLocation` 回包；服务端没有对应玩家移动记录。角色负重为 `11/51`、穿戴为 `0/16`，未超重，因此本轮只证明默认 EI UI 右键跑步未形成请求的阻塞边界，不能据此判定负重规则或服务端 BUG。四张截图和完整日志已保留；结束后 ServerCore、GodotClient、Xvfb 与 17000/17001 均清理。证据：`/tmp/qa-m01-right-afterwalk-r2-before.png`、`after-up.png`、`right-held.png`、`after-release.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m01-right-afterwalk-r2.log`、`server-m01-right-afterwalk-r2.log`、`ss-m01-right-afterwalk-r2.txt`。
## hx90 普通 QaDecA 背包资源与卷轴前置复核（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore 上，以普通 QaDecA、独立 `Xvfb :134` 和临时 `XDG_DATA_HOME` 登录，记录 ServerCore 实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`。按当前默认 EI UI 的 `W` 背包快捷键打开普通背包并保存基线/背包截图。客户端和服务端均没有 `ItemsGained`、`ItemMove`、`NPCBuy`、`ItemUse` 或卷轴使用事件；Users.db 前后均为 `ca98ce48…96830c`，System.db 保持 `511595c3…dda865`。

截图中的图标没有可可靠辨认的物品名称、金币或负重文字，不能把图标猜作回城卷或随机传送卷。隔离 `ItemInfo` 定义了回城卷 index 156、随机传送卷 index 155，但当前普通角色没有直接的持有证据；商城入口已由 `GameStoreEnabled=false` 关闭，不能通过商城购买，也不使用 GM、协议注入或人工改库补足。M01 T-05 六面神石/卷轴继续 `BLOCKED`，不改变计数。

证据：`/tmp/qa-m01-m01-inventory-r1-before.png`、`/tmp/qa-m01-m01-inventory-r1-inventory.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m01-m01-inventory-r1.log`、`/tmp/zircon-m00-isolated.VguFtc/server-m01-m01-inventory-r1.log`、`/tmp/zircon-m00-isolated.VguFtc/run-m01-m01-inventory-r1.txt`；源码 `GodotClient/Controls/KeyBindManager.cs:114`、`GameScene.cs:2293-2295`、`DXItemCell.cs:1341-1359`。结束后 ServerCore、客户端、Xvfb 与目标端口均清理。
## hx90 普通 QaDecA 小退/跨进程重启位置持久化边界复测（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore 上，以普通 QaDecA、`Xvfb :135`、临时 `XDG_DATA_HOME` 和默认 EI UI 复测。服务端 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`。客户端首个 `StartGame` 日志位置为 `(317,298)`；打开普通设置中的调试标签后，方向键产生两次 `UserLocation` 回包。随后通过普通 `Alt+X` 确认小退，日志记录 `GameLogout`，同连接重登先收到 `Delayed`，冷却后 `StartGame=Success`；再次通过普通 `Alt+Q` 确认完整退出，进程退出码为 143，使用同一普通账号和临时用户目录重启后 `StartGame=Success`，日志位置仍为 `(317,298)`，截图调试标签也显示 `[317,298]`。

本轮相邻移动截图的 OCR/视觉读取对 `[317,298]` 与 `[317,288]` 产生不一致，服务端日志没有输出带坐标的角色移动回执；因此不能证明退出前精确坐标已改变，也不能把小退前后截图读数当作稳定的持久化对账。可以确认小退选角、冷却重登、完整进程退出和重启登录流程恢复；精确位置持久化继续未验收，M01 T-06 不新增 PASS/BUG，矩阵计数不变。

System.db hash 保持 `511595c3…dda865`；Users.db 本轮结束为 `a3c0444a…f22140`，属于一次性副本的正常登录/退出写入。未使用 GM、管理员命令、协议注入或人工改库。

证据：`/tmp/qa-m01-persist-r2-position-before.png`、`position-up1.png`、`position-up2.png`、`logout-confirm.png`、`after-logout-relogin.png`、`exit-confirm.png`、`after-process-restart.png`、`after-restart-up.png`、`after-restart-down.png`、`after-restart-left.png`、`/tmp/qa-m01-persist-r2-run.txt`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m01-persist-r2.log`、`client-m01-persist-r2-restart.log`、`server-m01-persist-r2.log`；源码 `GodotClient/Controls/LogoutConfirmDialog.cs:44-111`、`ExitGameDialog.cs:31-64`、`GameScene.cs:2198-2221,2442-2502`。结束后 ServerCore、客户端、Xvfb 与 `17000/17001` 均清理。
## hx90 普通 QaDecB 比奇近距传送源普通步行复测 r3（2026-12-10）

为减少前轮长路线误差，先只读核对隔离 `MapRegion/MovementInfo`，选择比奇地图 0 距离当前普通角色最近的真实连接源：`Teleport Source` 区域索引 `6296`、点 `(446,434)`，Movement `4160` 指向 `D0002_001`。在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，以普通 `QaDecB`、默认 legacy UI、`Xvfb :153` 和独立 `XDG_DATA_HOME=/tmp/qa-m01-portal-r3-data` 登录；ServerCore 实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，`strace` 直接记录打开隔离 `Database/System.db` 与 `Database/Users.db`。

客户端 `StartGame=Success`，进入位置 `(450,407)`，仅有初始 `MapView` 加载 `0 (Bichon Town)`。按普通方向键分段执行 `Down×8、Left×4、Down×8、Down×8、Down×10`，截图 HUD 坐标约为 `(450,407)`、`(448,407)`、`(448,408)`；角色在地形阻挡前未到达 `(446,434)`。客户端只有普通 `UserLocation/ObjectMove` 更新，没有第二次 `MapView` 加载、地图索引变化、传送事件、门对话或新地图首帧。

结论：本轮仅证明普通玩家向近距连接源的短路线仍被当前场景阻挡，未形成过图闭环；M01 T-03 继续 `BLOCKED`，不新增 PASS、EXPECTED_REJECT 或 BUG。未使用 GM、`@move`、自动寻路、协议注入或人工改库。运行后 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` SHA-256 为 `599726c928b09aedbc4cffb0d250fc4c04ca8a85bfc518bc08b024b079cc073e`；服务、客户端、Xvfb 与目标端口均清理。

证据：`/tmp/qa-m01-portal-r3-screens/before.png`、`down8.png`、`left4.png`、`left2-down8.png`、`down16-total.png`、`final.png`、`/tmp/qa-m01-portal-r3-run.txt`、`/tmp/qa-m01-portal-r3-server.strace`、`/tmp/qa-m01-portal-r3-server.log`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m01-portal-r3.log`。
## hx90 专用隔离副本 T-04 按源码 B 键大地图边界复测 r3（2026-12-10）

本轮先核对 QA 分支 `a0289f1e21aa67f4f4c783aaa9f7d1560cb0326c` clean，PC 中文专项工作树 `fix/npc-dialog-layout-20261202` clean/synced；.NET `10.0.403`、Godot `4.6.3.stable.mono.nixpkgs.35e80b3a`；`Debug/Client -> /home/tetsuya/mir2ei`；canonical 与隔离 `System.db` hash 均为 `511595c3…dda865`，目标端口空闲。

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，`strace` 直接记录隔离 `Database/System.db`/`Users.db`。普通 QaDecA 使用默认 EI UI、独立 `Xvfb :149`、独立 `XDG_DATA_HOME` 和临时资源根登录；客户端日志确认 `StartGame=Success`、地图 `1 -> 0`、位置 `(316,299)`、`MapView 800x800`、`missingLibraries=0`、`missingTextures=0`、`emptyImageEntries=0`。

源码真值同时确认 legacy `Client/Envir/CEnvir.cs` 与 GodotClient `KeyBindManager` 均把 `MapBigWindow` 绑定为 `B`，`Tab` 绑定拾取。稳定帧截图确认世界/HUD 与 `[316,299]`，没有大地图覆盖层。通过真实窗口焦点按 `B` 一次并截图，再按 `B` 一次并截图；两张截图均保持同一世界/HUD、坐标 `[316,299]`，没有可见大地图窗口、地图名/标记面板或灰块。客户端没有 `BigMap` 打开/关闭事件，服务端只有普通登录和 `StartGame`，没有移动、攻击或地图点击事件。

结论：本轮未能证明 `B` 键事件进入目标 `_Input` 分支，T-04 大地图开关仍 `BLOCKED`；不新增 PASS、EXPECTED_REJECT 或 BUG，不把输入路由不确定性判为实现缺陷。未点击覆盖层、未移动角色、未操作资产、未使用 GM/协议注入；结束 `System.db` SHA-256 为 `511595c3…dda865`，`Users.db` SHA-256 为 `18d4a1cb…ad21d`，ServerCore、客户端、Xvfb 与 17000/17001 均停止/释放。

证据：`/tmp/qa-m01-bigmap-b-r3-run.txt`、`/tmp/qa-m01-bigmap-b-r3-server.strace`、`/tmp/qa-m01-bigmap-b-r3-server.log`、`/tmp/qa-m01-bigmap-b-r3-server-cwd.txt`、`/tmp/qa-m01-bigmap-b-r3-db-paths.txt`、`/tmp/qa-m01-bigmap-b-r3-screens/before.png`、`stable.png`、`b-open.png`、`b-closed.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m01-bigmap-b-r3.log`。
## hx90 普通 QaDecB 近距传送源最短普通路线复测 r4（2026-12-10）

先对只读隔离 `.map` 和 `MapRegion/MovementInfo` 重新计算：QaDecB 本轮实际出生位置为 `(444,402)`；比奇地图 0 的 `Teleport Source` 区域 `6296` 单点为 `(446,434)`，Movement `4160` 指向 `D0002_001`。独立 14-byte `.map` BFS 确认起点、目标格均可站，生成 70 格普通四方向路线；未使用 `@move`、自动寻路、GM、协议注入或人工改库。

在唯一隔离 ServerCore（CWD `/tmp/zircon-m00-isolated.VguFtc`，仅监听 `127.0.0.1:17000/17001`）上，以普通 `QaDecB`、默认 legacy EI UI、`Xvfb :167`、独立 `XDG_DATA_HOME=/tmp/qa-m01-portal-r4-data` 执行该路线。`strace` 记录实际打开隔离 `Database/System.db`/`Users.db`；客户端 `StartGame=Success`，从隔离 `client-root/Data/` 加载 System.db，首帧地图 `MapIndex=1 -> 0`，资源缺失为 0（一个非玩家空图条目除外）。每 10 格保存截图，路线产生多组 `ObjectMove`，但最终所有可读 HUD 仍为 `比奇县 [444,402]`。

路线执行期间窗口焦点实际落入附近金氏 NPC，客户端记录 `NPCLegacy call object=43` 与 `NPCResponse`，截图显示“买肉/卖肉/对今日的任务进行了解/结束”对话；未出现第二次 `MapView`、地图索引变化、`Teleport`、新地图首帧或传送结果。按 Escape 关闭对话后仍在地图 0；未购买、未出售、未修改资产。

结论：本轮只证明普通 NPC 对象与金氏对话链可达，路线输入因 NPC 对话焦点被截获，未取得传送闭环。M01 T-03 继续 `BLOCKED`，不判传送功能失败、`EXPECTED_REJECT` 或 BUG。System.db hash 保持 `511595c3…dda865`，Users.db 由一次性普通登录/运行写入从 `b076ec14…6a7d94` 变为 `89f268b3…17bed542`；停止后 ServerCore、客户端、Xvfb、17000/17001 均清理。

证据：`/tmp/qa-m01-portal-r4-route.txt`、`/tmp/qa-m01-portal-r4-before.png`、`/tmp/qa-m01-portal-r4-step-10.png`、`step-20.png`、`step-30.png`、`step-40.png`、`step-50.png`、`step-60.png`、`step-70.png`、`/tmp/qa-m01-portal-r4-final.png`、`/tmp/qa-m01-portal-r4-after-escape.png`、`/tmp/qa-m01-portal-r4-server.strace`、`/tmp/qa-m01-portal-r4-data/godot/app_userdata/ZirconClient/logs/godot.log`。
## hx90 QaDecB 普通方向键步行穿比奇传送源并往返 D0002_001 r1（2026-12-10）

只读隔离拓扑确认比奇地图0 `Teleport Source` 为单点 `(446,434)`，MovementInfo `4160` 指向 `D0002_001 / Teleport Destination`。独立读取 `/tmp/zircon-m00-isolated.VguFtc/Map/0.map`（14-byte cell stride），以 QaDecB 本轮真实 `StartGame` `(441,403)` 生成普通四方向 BFS；之后按每段 HUD 实读坐标重算，并只通过普通 `windowfocus` + 方向键步行，未使用 `@move`、自动寻路、GM、协议注入或人工改库。

普通 QaDecB（`Admin=False`）通过唯一隔离 ServerCore（CWD `/tmp/zircon-m00-isolated.VguFtc`，仅监听 `127.0.0.1:17000/17001`）登录；strace 记录实际打开隔离 `Database/System.db`/`Users.db`。步行前地图为0 / Bichon Town；客户端收到安全区提示变化。走到 Teleport Source 后，客户端记录 `MapChanged`、`地图切换: MapIndex=1126`、`加载地图: MapIndex=1126 -> D0002_001 (飞天武术馆)`；新图 `18×22`，地图首帧 `missingLibraries=0, missingTextures=0, emptyImageEntries=0`，截图显示角色、地面和建筑正常绘制。随后在目的地图一次普通 Right 触发返回门，客户端再次记录 `MapChanged`，`MapIndex=1 -> 0 (Bichon Town)`，返回截图可见比奇县 HUD `[447,435]`。

结论：新增窄 PASS 1：一个真实地图连接的普通玩家去程/回程；仍未满足 T-03 要求的至少两处不同连接门，M01 整体继续 `IN_PROGRESS`，T-03 保留 BLOCKED，不判 BUG。QaDecB 普通 `Alt+Q` 打开确认框后，以普通悬停确认 YES 高亮并点击；客户端监督进程退出码0。运行后隔离/ canonical System.db hash 均为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`；ServerCore、客户端、Xvfb 与 `17000/17001` 已清理。

证据：`/tmp/qa-m01-focus-r1-route.txt`、`/tmp/qa-m01-focus-r1-route-final.txt`、`/tmp/qa-m01-focus-r1-screens/b-before.png`、`b-step-10.png`、`b-step-20.png`、`b-step-30.png`、`b-step-40.png`、`b-step-50.png`、`b-step-60.png`、`b-step-70.png`、`b-source-near.png`、`destination-step-right.png`、`after-return-bichon.png`、`exit-hover-406.png`、`/tmp/qa-m01-focus-r1-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m01-focus-r1-server.strace`、`/tmp/qa-m01-focus-r1-db-hashes.txt`。
## hx90 QaDecB 比奇第二候选 Connection 源门普通步行预检 r1（2026-12-10）

只读隔离导出确认比奇地图0除已验证 Teleport Source 外，最近另一处 source movement 为 `0 / 0 -> 01 @(335,774)`，MovementInfo `3102` 目标 Region 在 MapInfo `Index=610 Name=01`。独立解析真实 `0.map`（14-byte stride）从 QaDecB 本轮 StartGame `(447,435)` 到源点计算 BFS 495 步；不使用 `@move`、自动寻路、GM、协议注入或人工改库。

在唯一隔离 ServerCore（CWD `/tmp/zircon-m00-isolated.VguFtc`，仅监听 `127.0.0.1:17000/17001`）上以普通 QaDecB（`Admin=False`）、默认 legacy UI、`Xvfb :191` 与独立 XDG 执行分段普通方向键。客户端出现安全区提示变化；到约 `(378,446)` 的地图下部区域后，附近下发多只卫士、钉耙猫、牛、猪，客户端收到 `ObjectAttack`、`HealthChanged`、`DataObjectHealthMana`，HP 数值不可读但血球约半满。为避免在长路线中继续进入怪物战斗区，停止继续步行；未到达 `(335,774)`，未触发候选源门或新的 `MapChanged`。没有使用药品或死亡复活操作。

结论：第二候选连接本轮仍 `BLOCKED`；M01 T-03 只保留 r1 已证明的一组连接往返窄 PASS，整体仍需第二处连接实证，不新增 PASS/BUG，不把未达源门判为传送失败。普通 `Alt+Q`/YES 正常退出，客户端监督进程退出码0；服务、客户端、Xvfb 与 `17000/17001` 均清理。隔离/ canonical System.db hash 均为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，Users.db 为一次性登录/移动写入，hash `bb070ab17233b8343165dc504f08114707de22cfd2ed5acc9dce440fad61bb47`。

证据：`/tmp/qa-m01-second-r1-route.txt`、`/tmp/qa-m01-second-r1-route-remaining.txt`、`/tmp/qa-m01-second-r1-screens/b-before.png`、`b-step-10.png`、`b-step-20.png`、`b-step-30.png`、`b-step-50.png`、`b-step-70.png`、`/tmp/qa-m01-second-r1-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m01-second-r1-server.strace`、`/tmp/qa-m01-second-r1-db-hashes.txt`。
## hx90 QaDecB 普通 B 键大地图入口复测仍未打开 r1（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，普通 QaDecB（`Admin=False`）使用默认 legacy UI、`Xvfb :192` 与独立 `XDG_DATA_HOME=/tmp/qa-m01-bigmap-focus-r1-data` 登录；ServerCore 实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，客户端加载隔离 System.db、`StartGame=Success`，进入地图0，初始位置 `(394,444)`，资源缺失计数为0。

源码真值为 `B=MapBigWindow`、`Tab=ItemPickUp`。在真实窗口焦点下按普通 `B` 一次，截图仍为比奇世界/HUD，没有大地图覆盖层、地图标题、玩家标记或灰块；客户端没有 `[BigMap]` 打开/关闭事件。未点击世界地图或覆盖层内容、未引发移动/自动寻路/传送戒指请求，也未操作资产。当前结果无法证明 B 输入进入大地图分支，故 M01 T-04 大地图入口与焦点互斥继续 BLOCKED，不登记 BUG、不新增统计。

正常 `Alt+Q`/YES 退出，客户端监督进程退出码0；ServerCore、客户端、Xvfb 与 `17000/17001` 均清理。隔离 System.db hash 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`。证据：`/tmp/qa-m01-bigmap-focus-r1-screens/b-before.png`、`b-open.png`、`exit-confirm.png`、`exit-hover-406.png`、`/tmp/qa-m01-bigmap-focus-r1-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m01-bigmap-focus-r1-server.strace`、`/tmp/qa-m01-bigmap-focus-r1-db-hashes.txt`。

## hx90 地图点选移动入口复核 r28（2026-12-10）

用 `/tmp/zircon-m01-click-r28`（`System.db` canonical、`Users.db` 取自 r27 退出快照）启动唯一 loopback ServerCore；普通 `QaDecA`（`402,344`）legacy EI UI、`Xvfb :246`，`strace` 记录本目录数据库、仅监听 `127.0.0.1:17000/17001`。

在地图区域（窗口坐标 `(600,250)`，避开底部 HUD）分别做一次普通左键与一次右键点击，各等待 2 秒后把鼠标移回玩家格读取光标坐标：两次仍为 `[402,344]`，客户端无 `ObjectMove`/`AutoPathChanged`，玩家未移动。方向键移动此前已多次 PASS，因此本轮只记录“地图点选移动未触发”的边界，不判缺陷（可能受 HUD 命中、输入焦点或点选移动未实现影响，需单独定位）。

结论：M01 不动、计数不变；右键跑步/点选移动仍 `BLOCKED`。未使用 GM、协议注入或人工改库；运行后 `System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 未变（`0695e7bf…cfccc1`）；服务、客户端、Xvfb 与端口清理，`Alt+Q`/YES `(406,286)` 退出码 0。

证据：`/tmp/qa-m01-click-r28-pos1.png`、`/tmp/qa-m01-click-r28-pos2.png`、`/tmp/qa-m01-click-r28-client-A.log`、`/tmp/qa-m01-click-r28-server.strace`、`/tmp/qa-m01-click-r28-hashes.txt`。

## hx90 legacy Tab 键位冲突与环境节流观察 r42/r43（2026-12-11）

源码显示裸 `Tab` 分支开关大地图并消费事件，实机日志也出现大地图开关；该默认按键覆盖拾取绑定。其他键位与拾取方式未穷尽，不应推断只能使用鼠标。

r42 中攻击后观察到多条 `UserLocation`，但日志未提供每次事件的对象及拒绝原因；不能据此归因于 `strace`。r43 未捕获进程实际打开数据库的路径，CWD、监听和哈希不能单独证明完整隔离；按规则将该轮标为 `BLOCKED`，不能证明移动恢复正常。

证据：`/tmp/qa-weaponsale-r42-client-A.log`、`/tmp/qa-weaponsale-r42-isolation.txt`、`/tmp/qa-weaponsale-r42-hashes.txt`、`/tmp/qa-pigfarm-r43-isolation.txt`、`/tmp/qa-pigfarm-r43-client-A.log`、`/tmp/qa-pigfarm-r43-hashes.txt`；源码 `GodotClient/Scripts/GameScene.cs:11811-11835`。

## hx90 普通方向键移动位置周期保存与新进程重入 r79–r80（2026-12-11）

基线为 r45 同源隔离副本普通 QaDecA `(447,411)`。r79 使用普通方向键 `Down` 后客户端位置日志为 `(447,412)`，并记录 `ObjectMove`/`DataObjectLocation`；周期保存副本只读得到 `(447,412)`。将该保存副本复制到全新隔离服务目录 r80，普通 QaDecA 独立进程再次 `StartGame=Success`；新服务周期保存后只读仍为 `(447,412)`。一格方向键移动位置经周期保存并跨进程重入保持，记窄范围 PASS；不外推连续长距离、多端同步或地图切换后坐标。

r79/r80 均记录实际 CWD、loopback 监听和数据库打开路径，使用一次性 Users.db 副本；r79 客户端退出码 0，r80 Alt+Q 未可靠退出，由监督器停止。服务、显示器和端口均清理。证据：`/tmp/qa-gold-r54-before.txt`（起点）、`/tmp/qa-move-persist-r79-isolation.txt`、`/tmp/qa-move-persist-r79-client.log`、`/tmp/qa-move-persist-r79-readback.txt`、`/tmp/qa-move-persist-r79-server.strace`、`/tmp/qa-move-reload-r80-isolation.txt`、`/tmp/qa-move-reload-r80-client.log`、`/tmp/qa-move-reload-r80-readback.txt`、`/tmp/qa-move-reload-r80-server.strace`、`/tmp/qa-move-reload-r80-hashes.txt`。

## hx90 随机传送卷购买与使用 r114（2026-12-11）

普通 QaDecA 现代界面在隔离副本向杂货商购买 `100` 金币的随机传送卷（金币 `715→615`，收到 `CurrencyChanged`、`ItemsGained`）。背包新格悬停确认 `随机传送卷 1/750`；右键点击未产生使用事件，随后左键双击该格，客户端收到 `ItemChanged` 并播放 `TeleportOut`/`TeleportIn`。

周期保存后停止服务，一次性副本只读显示 QaDecA 金币 615、位置 `(447,411)→(706,64)`，背包已无随机传送卷。证明普通购买、双击消耗与随机传送（位置变化）链路成立，记窄 `PASS`；未覆盖目标地图名称、落点合法性/卡点、传送失败保护及回城卷差异。M01 计数 +1。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-scroll-r114-isolation.txt`、`/tmp/qa-scroll-r114-shop.png`、`/tmp/qa-scroll-r114-inv.png`、`/tmp/qa-scroll-r114-hover.png`、`/tmp/qa-scroll-r114-used2.png`、`/tmp/qa-scroll-r114-client.log`、`/tmp/qa-scroll-r114-readback.txt`、`/tmp/qa-scroll-r114-server.strace`、`/tmp/qa-scroll-r114-hashes.txt`。

## hx90 随机传送后位置跨新进程持久化 r118（2026-12-11）

以 r114 已保存副本（QaDecA 金币 615、位置 `(706,64)`、地图 1）复制到新隔离目录，启动新的 loopback ServerCore 与新客户端进程。登录完成后客户端记录 `进入游戏! 玩家: QaDecA, 位置: (706,64)`，未被放回出生点或旧位置。

周期保存后停止服务，一次性副本只读仍为 `loc={X=706,Y=64}`，金币 615。证明随机传送后的位置在进程重启与登录后保持，记窄 `PASS`；未覆盖跨地图索引、绑定复活点与传送失败时的回退路径。M01 计数 +1。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-tppos-r118-isolation.txt`、`/tmp/qa-tppos-r118-client.log`、`/tmp/qa-tppos-r118-readback.txt`、`/tmp/qa-tppos-r118-server.strace`、`/tmp/qa-tppos-r118-hashes.txt`。

## hx90 随机传送跨地图与落点持久化 r138（2026-12-11）

普通 QaDecA 在隔离副本的杂货商购买界面点击第二行（原计划回城卷），实际按 100 金币购得随机传送卷并确认数量 1；客户端收到 `CurrencyChanged`/`ItemsGained`。随后打开背包双击该卷，收到 `ItemChanged` 并播放 `TeleportOut`/`TeleportIn`，场景出现新地图怪物。

周期保存后停止服务，一次性副本显示金币 `715→615`、地图 `0`、坐标 `{X=622,Y=305}`，背包无剩余传送卷。该轮补充了随机传送卷跨地图落点与存档持久化的窄 `PASS`；回城卷仍未命中（商品行号与预期不符），卷轴消耗后目标绑定复活点与失败回退仍未覆盖。M01 计数 +1。

操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务与端口清理。证据：`/tmp/qa-townscroll-r138-isolation.txt`、`/tmp/qa-townscroll-r138-inv.png`、`/tmp/qa-townscroll-r138-after.png`、`/tmp/qa-townscroll-r138-client.log`、`/tmp/qa-townscroll-r138-readback.txt`、`/tmp/qa-townscroll-r138-server.strace`、`/tmp/qa-townscroll-r138-hashes.txt`。

## hx90 大地图打开期间移动输入观察 r145（2026-12-11）

普通 QaDecA 在隔离副本现代界面按 `B` 打开「Bichon Town」大地图（覆盖大部分屏幕，含关闭与「回到中心」按钮）。在地图打开时按一次方向键上，再按 `B` 关闭并再按一次方向键上；周期保存后一次性副本坐标为 `{X=447,Y=409}`，相对初始 `(447,411)` 共上移两格。

这说明至少有一次按键在地图打开时仍驱动角色移动，或地图并未拦截方向键；由于无法区分两次按键各自的效果，本轮只记观察，不判缺陷也不增加 PASS。需要逐次单键并读回位置的独立测试来裁定焦点互斥，T-04 仍待验。操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务与端口清理。证据：`/tmp/qa-bigmap-r145-isolation.txt`、`/tmp/qa-bigmap-r145-open.png`、`/tmp/qa-bigmap-r145-client.log`、`/tmp/qa-bigmap-r145-readback.txt`、`/tmp/qa-bigmap-r145-server.strace`、`/tmp/qa-bigmap-r145-hashes.txt`。

## hx90 大地图焦点互斥与旁观同步 r146（2026-12-11）

为消除 r145 的歧义，普通 QaDecA/B 在隔离副本相邻进入，B 固定观察 A 的姓名牌位置。A 按 `B` 打开「Bichon Town」大地图后按一次方向键上：B 端 `ObjectMove` 计数保持 0，A 的姓名牌仍在约 `(510,375)`，与开图前 `(511,374)` 基本一致，证明地图打开期间移动输入被拦截。

随后 A 关闭地图再按一次方向键上：B 端新增 4 条 `ObjectMove`，A 的姓名牌移到约 `(512,383)`，说明关闭地图后移动恢复正常并实时同步给相邻客户端。该对照记大地图焦点互斥窄 `PASS`；未覆盖地图内点击寻路、鼠标滚轮缩放与「回到中心」按钮，M01 计数 +1。

操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-mapfocus-r146-isolation.txt`、`/tmp/qa-mapfocus-r146-open-up.png`、`/tmp/qa-mapfocus-r146-b0.png`、`/tmp/qa-mapfocus-r146-b1.png`、`/tmp/qa-mapfocus-r146-b2.png`、`/tmp/qa-mapfocus-r146-a.log`、`/tmp/qa-mapfocus-r146-b.log`、`/tmp/qa-mapfocus-r146-server.strace`、`/tmp/qa-mapfocus-r146-hashes.txt`。

## hx90 点击地面自动移动 r155（2026-12-11）

普通 QaDecA 在隔离副本现代界面从 `(447,411)` 出发，点击右下方远处地面（屏幕约 `700,500`），角色自动寻路移动；数秒后停止。周期保存后停止服务，一次性副本坐标为 `{X=450,Y=415}`，即向右 3 格、向下 4 格，方向与点击点一致。

该轮证明点击地面可驱动自动移动并落盘，记窄 `PASS`；未走完全程（可能被怪物/NPC 或路径阻挡），未覆盖右键跑步、自动跑开关与不可达点反馈，M01 计数 +1。

操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务与端口清理。证据：`/tmp/qa-clickmove-r155-isolation.txt`、`/tmp/qa-clickmove-r155-after.png`、`/tmp/qa-clickmove-r155-client.log`、`/tmp/qa-clickmove-r155-readback.txt`、`/tmp/qa-clickmove-r155-server.strace`、`/tmp/qa-clickmove-r155-hashes.txt`。
## hx90 现代自动跑开关输入未形成可归因移动 r191（2026-12-12）

资源门连续 11 个有效每分钟样本达标并留存，load15 `3.20→2.03`，CPU PSI some avg10 `<0.2%`。普通 QaDecA 在新的 loopback 一次性副本进入世界；核验 ServerCore CWD、`127.0.0.1:17000/17001` 及隔离 `System.db`/`Users.db` 打开路径。基线截图角色约位于画面 `(639,350)`；尝试按现代自动跑键 `D` 并持续按 Right 约 2 秒后，截图位置无可辨识变化。日志没有“自动跑步”切换提示、`RunningTest` 或可归因玩家位置；出现的 `ObjectMove` 属于场景内对象，无法绑定角色或本次输入。

本轮记 **BLOCKED（普通按键未形成可归因自动跑移动）**，不判功能 PASS/BUG，不增加 M01 计数。服务、客户端与 Xvfb 已停止，17000/17001 无监听。证据目录：`/tmp/zircon-m01-run-r191.2JoI10/`；包括 `resource-gate.log`、`qa-m01-run-r191-isolation.txt`、`qa-m01-run-r191-server.strace`、`a-godot.log`、`qa-m01-run-r191-before.png`、`qa-m01-run-r191-auto-on.png`、`evidence.sha256`。

## 2026-12-20 continuous local route supplement

- Environment: same isolated loopback route `127.0.0.1:17100/17101`, disposable Users.db, System.db SHA `511595c3…dda865`, default EI UI, three openbox displays. No remote or canonical data was used.
- **T-02 narrow PASS**: QaAlpha real EI client baseline and post action screenshots are `continuous-route-20261220/m01-t02-before.png` and `m01-t02-after-move-run.png`. A real Right input, a right mouse hold, and D toggles produced additional client movement/object markers; sanitized client evidence is `client-QaAlpha-logs/client-safe.log` and `m01-t02-log-summary.txt`. This does not close the legacy run/weight reverse branches because the input stream is not independently attributable to a two cell running request in this route.
- **T-04 supplement**: `m01-t04-small-map.png`, `m01-t04-big-map.png`, and `m01-t04-after-close-move.png` preserve the V/B boundary and movement after closing. The legacy overlay is visually incomplete in this asset set, so the prior report's partial/blocked conclusion remains.
- **T-06 narrow PASS**: a clean QaAlpha client process reached `StartGame=Success`, Alt+X displayed the EI logout confirmation (`m01-t06-relogin-confirm.png`), the actual Yes click produced `GameLogout`, and a fresh process re-entered `QaAlpha` at `(459,401)`. Evidence: `m01-t06-relogin-after-confirm.png`, `m01-t06-full-relogin.png`, `client-QaAlpha-relogin-logs/client-safe.log`, and `client-QaAlpha-relogin2-logs/client-safe.log`.
- **T-01 supplement**: an isolated wrong-password client remained on the login scene; the sanitized log is `m01-wrongpass-logs/client-safe.log`. The existing M01 report's `BadPassword` and duplicate-name `EXPECTED_REJECT` evidence remains authoritative.
- **Current M01 conclusion**: remains `IN_PROGRESS`; no new BUG. The portal second connection, full legacy run/weight reverse matrix, six faced stone plus return scroll, and exact location persistence remain unclosed. Proceeding to M02 while retaining these explicit limits.

## 2026-12-20 M01 T-06 精确位置两次重登 PASS

在同一一次性隔离副本 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t02-live-141547/`、loopback `127.0.0.1:17210`、普通 QaAlpha、PC 默认 EI UI 下，客户端首次真实进入世界记录 `StartGame=Success` 与 HUD 坐标 `(474,402)`。使用无 openbox 的独立 Xvfb :203，保留默认 EI UI，通过真实 `Alt+X` 打开注销确认；点击确认后服务端/客户端记录 `GameLogout`，同连接冷却后重新 `StartGame=Success`，日志再次记录位置 `(474,402)`，截图 `screens/t06-first-relogin-after.png`。

随后停止第一客户端并释放显示器，启动新 Xvfb :204 和全新 GodotClient 进程，使用同一普通账号和同一隔离 Users.db 重登；日志记录 `Login 成功`、`StartGame=Success`、`进入游戏! 玩家: QaAlpha, 位置: (474,402)`，截图 `screens/t06-second-relogin-after.png`。结论：T-06 两次重登精确坐标、地图和世界恢复 `PASS`。

证据：`client-A-t06.log`、`client-A-t06-restart.log`、`screens/t06-no-wm-altx.png`、`screens/t06-confirm-click.png`、`screens/t06-first-relogin-after.png`、`screens/t06-second-relogin-after.png`、`cleanup-proof-t06.txt`。

## 2026-12-20 M01 T-05 普通 EI 路径补测仍 BLOCKED

同一隔离服普通 QaAlpha 从比奇当前位置通过真实 EI NPC 点击进入 `慧媛` 对话，服务端记录 `NPCCall/NPCCallDone`，普通点击打开任务页和仓库页；截图为 `screens/t05-npc-dialog2.png`、`t05-shop-open.png`、`t05-option-150.png`。本轮没有使用 `@move`、没有用 GM 代跑购买或传送，也没有把任务页/仓库页视为杂货商购买闭环。当前普通输入路径未可靠到达比奇杂货商与六面神石坐标，故 T-05 继续 `BLOCKED`，后续仍需普通步行到达真实杂货商、购买/使用回城卷和随机卷，并点选六面神石确认费用/地图切换。

## 2026-12-20 M01 恢复轮 T-05/T-03/T-04

使用源码提交 `5972ac81752acb8b05466d4e3b6a52603efdee9e` 构建的 ServerCore/GodotClient，ServerCore 实际 CWD 为 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t05-stone-20261220-164007/`，仅监听 loopback `127.0.0.1:17231`；客户端为 PC 默认 EI UI，普通 `QaAlpha`，所有写入均在一次性 Users.db 副本。构建日志：`/workspace/zircon-qa-artifacts/goal-longrun/m01-build-resume-server.log`、`m01-build-resume-client.log`；两端构建成功，GodotClient 保留 6 个既有 warning、0 error。

### T-05 随机传送卷与六面神石

1. 从购买后副本恢复的普通 QaAlpha 在 EI UI 按 `Q` 打开背包；`Q` 是当前源码 legacy EI 背包入口，悬停格提示“随机传送卷”、数量 `1/750`。双击同一格后服务端记录 `ItemUse grid=Inventory slot=3 count=1`，客户端收到 `ItemChanged`/`SafeZoneChanged`/`WeightUpdate` 并播放 `TeleportOut`/`TeleportIn`；关闭再重开背包后该格没有物品，HUD 坐标从 `(449,407)` 变为 `(93,144)`。前后截图与 `t05-scroll-use-events.txt` 保留。
2. 用购买后但仍在城内的干净普通副本，按独立 BFS 路线真实方向键 111 步到六面神石对象 `ObjectID=54`、坐标 `(379,444)`；客户端/服务端分别记录 `NPCLegacy call object=54` 与 `NPCCall id=54`。按 `Escape` 取消后没有 `CurrencyChanged`/`MapChanged`，截图仍在比奇、坐标约 `(379,445)`。
3. 重新打开神石，真实点击首项 500 金币目标；收到 `CurrencyChanged`、`MapChanged`，客户端加载 `MapIndex=610 -> 01 (边境城市)`，首帧资源缺失为 0，进入坐标 `(456,217)`。EI 背包截图显示金币 `400`，购买前截图为 `900`，收费守恒可核对。
4. 只读 MirDB 商品清单显示比奇杂货商可达商品只有 `Freedom Pass` 与 `Scroll Of Random Teleport`；`Scroll Of Town Portal` 的 ItemInfo index `156` 存在，但没有 NPCGood，且 GameStore 关闭。按已知数据口径记 `KNOWN_LIMIT`，没有写 System.db、协议注入或 GM 造物。

### T-04 EI 焦点独立用例

在同一普通客户端、边境城市神石位置，关闭背包后按 `Tab` 打开大地图覆盖层，截图显示完整地图；覆盖层打开时只按一次 `Up`，覆盖层仍保持，关闭后世界截图坐标仍 `(456,217)`。客户端记录 `[BigMap] Tab -> 打开大地图` 与 `关闭大地图`。这闭环了 EI Tab 焦点互斥窄 PASS；B 键入口、地图标记点击和完整大地图矩阵仍未验收。

### T-03 第二门新实验

只读 MovementInfo 在地图 `01` 选中最近的 `01→01_001` 源点 `(447,246)`，独立 `.map` 路线 42 步从神石附近走到 `(447,233)`，继续 Down 15 仍受建筑/动态场景阻挡，没有第二次 MapChanged。改换 `01→0` 源点 `(563,68)`，从当前坐标独立重算路线并普通方向键分段行走；截图与 UserLocation 回包证明真实移动，进入野外后普通角色 HP 从 `52/52` 下降到 `0/52`，没有 `MapChanged`。这是与第一门不同的“建筑阻挡/野外怪物死亡”两种前置失败，保留 BLOCKED，不判传送功能 BUG；已停止该轮进程并保存清理证明。

### T-03 Palace Entrance 点集复测

修正静态工具后确认服务端 `Palace Entrance` 源区域真实点集为 `(185..188,196..201)`。在全新普通 EI 副本从 `(449,407)` 生成独立 `.map` 路线，分段方向键真实移动经过市场、城墙和守卫区域，HP 始终 `52/52` 并持续收到 `UserLocation`；280 步后角色在动态建筑/树木区域约 `(367,391)`，没有第二次 `MapChanged`。这补强了服务端 MovementInfo 源点与当前实际场景可达性不一致的阻塞结论，不判传送功能 BUG。证据：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t03-palace-20261220-171751/mid70.png`、`mid140.png`、`mid210.png`、`mid280.png`、`bfs.txt`、`events-summary.txt`、`cleanup-proof.txt`。

### T-04 地图覆盖层点击复测

在新 EI 副本中按 `Tab` 打开完整地图，点击地图内容区和“回到中心”区域，客户端均无 `AutoPathChanged`、`UserLocation`、`MapChanged` 或 `Teleport` 事件；地图覆盖层保持安全，世界坐标未被误改。该结果补强地图焦点边界，但不把地图标记点击/传送功能判为 PASS。证据：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-marker-20261220-171415/map-open.png`、`map-click.png`、`map-recenter-click_000.png`、`events.txt`、`events-recenter.txt`。

### T-03 `0→02` 城内动态避让复测

为区别纯地形 BFS 与动态场景阻挡，读取地图 0 的 MovementInfo 选取 `0→02` 源点 `(643,15)`，在全新一次性副本从 `(449,407)` 生成加入 19 个实际 NPC 周围一格缓冲的独立路线。普通 EI 方向键分段走到 `(474,400)`、`(467,394)`，客户端持续收到 `UserLocation`，HP 保持 `52/52`；继续输入在大屋/树木/市场动态对象边缘停止，没有第二次 `MapChanged`。该实验未使用 GM、`@move` 或改库，补强了“城内动态/建筑可达性阻挡”的归因。证据：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t03-map0-02-r1-20261220-170830/mid70.png`、`mid140.png`、`mid210.png`、`dynamic-route-r1.txt`、`cleanup-proof.txt`。

证据目录：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t05-stone-20261220-164007/`、`/workspace/zircon-qa-artifacts/goal-longrun/m01-t05-resume-20261220-162943/`。关键截图与事件摘要已审查为不含凭据；原始日志和 Users.db 仅留本机。

## 2026-12-20 M01 EI UI 登录资源与日志保密复测

本轮使用新一次性 Users.db、专用 loopback ServerCore、独立 Xvfb/XDG 目录和普通临时账号，环境变量固定为 `MIR3_EI_ROOT=/workspace/mir2ei`、`ZIRCON_EI_ROOT=/workspace/mir2ei/LegacyEI`、`ZIRCON_UI_DATA_PATH=/workspace/mir2ei/Data`、`ZIRCON_LEGACY_UI_DATA_PATH=/workspace/mir2ei/LegacyEI/Data`，客户端传入 `--legacy-ui --legacy-hud`。服务端实际 CWD、loopback 监听和临时 Database 文件均留有证据，未使用现有服务或正式库。

### EI 资源与乱码定位

- 独立 WIX/WIL 头核对：`GameInter=1103`、`Interface1c=2000`、`NPCface=440`、`ProgUse=560`、`inventory=1440` 帧；`Interface1c` 登录关键帧 F0/F1/F2、F11–F17 与选角 F50/F80 均为合理尺寸。
- 修复前真实登录截图和日志显示 `MirSkin` 从 `/workspace/mir2ei/LegacyEI/Data/Interface1c.wil`、`GameInter.wil` 读取，中文字体正常加载；EI 视频、登录按钮、选角洞窟和人物均正常显示。第一轮 `BadPassword` 是临时密码超过服务端密码长度规则造成的搭台错误，修正为合法短密码后完整流程通过。
- 修复前真实普通玩家链路：账号创建、登录、角色创建、`StartGame=Success`、进入地图均完成；客户端首帧 `missingLibraries=0`、`missingTextures=0`、`emptyImageEntries=0`。没有发现 WIL 帧错位、资源根混用或巨大乱码产品缺陷。
- 稳定选角截图：`/workspace/zircon-qa-artifacts/goal-longrun/m01-ei-ui-20261220-916036/live-ei-ui-before-r3/screens/t8s.png`；登录/游戏前后截图：`live-ei-ui-before-r2/screens/t4s.png`、`t14s.png`。

### BUG-024 日志保密修复

修复前 `LoginScene` 会打印全部命令行参数，并在自动登录/建号日志中打印账号值。已在 `GodotClient/Scripts/LoginScene.cs` 增加安全参数记录器，屏蔽 `--user/--username/--pass/--password` 的分离参数和等号形式，自动登录提示不再打印账号。

`dotnet build GodotClient/ZirconClient.csproj --no-restore` 通过，0 error；同一 EI 资源根、legacy flags、一次性 loopback 和普通玩家 UI 重跑登录→选角→建角→进游戏。修复后日志 `credential_values_absent=true`、`redaction_markers_present=true`；地图首帧资源缺失仍为 0，截图与修复前画面一致。证据：`/workspace/zircon-qa-artifacts/goal-longrun/m01-ei-ui-20261220-916036/live-ei-ui-after/screens/t4s.png`、`t14s.png`、`client-safe-summary.txt`、`redaction-proof.txt`、`client-build-login-redaction.log`。

### T-04 新增真实 EI 对照

同一类普通账号和真实 EI 游戏窗口中，`B` 键没有打开大地图，也没有产生 `BigMap` 事件；随后 `Tab` 打开带地图名、玩家标记和“回到中心”的大地图覆盖层。`Tab` 打开后单按 `Up` 未产生可归因的世界移动，关闭后移动链路恢复。`B` 入口继续 `BLOCKED/未闭合`，不判资源或渲染 BUG。证据目录：`/workspace/zircon-qa-artifacts/goal-longrun/m01-ei-ui-20261220-916036/live-t04-ei-20261220/`。

### T-03 新增 `0→D401` 独立路线实验

在新一次性普通玩家副本中，从真实进入位置约 `(456,400)` 独立解析 `/workspace/mir2ei/Map/0.map`，到 MovementInfo `0→D401` 源点 `(764,206)` 生成 508 步四方向路线。使用默认 EI UI 逐个发送真实方向键，分段截图保留 `before.png`、`step-100.png` 至 `step-500.png`、`final.png`。角色只移动到约 `(468,395)`，随后被城内建筑、树木和动态对象阻挡；全程没有到达源点，没有第二次 `MapChanged`，HP 未归零。该路线与此前 `01→01_001`、`01→0`、Palace Entrance、`0→02` 实验不同，进一步支持当前实际场景可达性阻塞，不判传送功能 BUG。

证据：`/workspace/zircon-qa-artifacts/goal-longrun/m01-ei-ui-20261220-916036/t03-d401-ei-20261220/`。

当前 M01 仍 `IN_PROGRESS`：T-03 第二处不同真实地图连接未闭环，保留建筑/动态阻挡和野外死亡证据；T-04 保留 Tab 窄 PASS、B 入口 BLOCKED。BUG-024 已 `FIXED_VERIFIED`，不得把 UI 资源环境问题升级为乱码 BUG。

## 2026-12-20 M01 T-03/T-04 EI 原路径复核与键位裁定

本轮使用当前源码构建的 ServerCore/GodotClient、独立 loopback `127.0.0.1:17240`、一次性 `Database/Users.db`、独立 Xvfb :220/XDG 目录和普通临时角色。服务端实际 CWD 为 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t03t04-live-20261220-182900/`，监听与数据库副本证据在该目录，结束后端口、客户端和 Xvfb 均已释放。`System.db` SHA-256 为 `511595c3…dda865`，运行后仍相同。

### EI HUD 视觉根因复核

- 真实日志确认 `legacyUi=True legacyHud=True`，`Interface1c/GameInter/ProgUse/Inventory` 从 `/workspace/mir2ei/LegacyEI/Data/*.wil` 加载；游戏 HUD 为 `viewport=(800,600)`、`UiScaler scale=1`、`LegacyHud` 审计 PASS，地图首帧缺图计数为 0。
- 用户认可的最终图 `live-ei-ui-after/screens/t18s.png` 中蓝色欢迎句是 `MessageType.Announcement` 的 `ChatLogPanel` HUD 行，颜色来自 `AnnouncementTextForeColour`。它不是 WIL 字形图层。
- 旧图“巨大怪字”至少有两个可区分原因：错误现代模式把 `GameInter[62]` 拉伸成玩家球/字块；或把字体缩放重复应用。当前 EI 真实路径排除了两者：WIL 资源根正确、scale=1，`DXLabel` 只按项目点阵字号策略绘制一次。详细根因和原始证据保存在 `.../m01-t03t04-live-20261220-182900/ui-root-cause-analysis.txt`。

### T-04 真实 EI 键位与焦点

- `B` 在 legacy 分支是 EI 技能条快捷键；真实截图显示 F1–F12 技能条，不能按现代 `B=大地图` 解释。
- EI 没有独立可拦截移动的大地图窗口；`T` 切换右上角嵌入式小地图的 128/256 surface。真实 `T` 截图：`screens/t04-t-open.png`、`t04-t-open-up.png`、`t04-t-closed.png`。
- 聊天输入聚焦时按 `T` 只写入聊天文本、地图 surface 不变；Escape 后 `T` 恢复可用。截图：`screens/t04-chat-focus-t.png`、`t04-chat-restored-t.png`。该项记为 EI 内嵌小地图与聊天焦点的窄 `PASS`；不把 EI surface 放大宣称成现代独立地图窗口。
- 既有 Tab 独立覆盖层焦点窄 PASS 仍保留；本轮 B 键“未开大地图”不再作为实现缺陷线索，按 EI 键位真值修正测试解释。

### T-03 第二连接新实验

普通角色真实进入地图 0 的 `(457,396)` 后，以独立 `.map` BFS 生成到近门 `(446,434)` 的 99 步路线。真实方向键产生连续 `UserLocation/ObjectMove`，角色移动到 `(451,407)` 后停在金氏 `(446,405)` 与杂货商 `(450,413)` 的动态对象区域，没有第二次 `MapChanged`。用这两个真实对象坐标建立半径 3 的禁行缓冲后，独立 BFS 从 `(451,407)` 到 `(446,434)` 无路；D001 合法源格 `(66,173)` 与起点属于不同静态连通分量。该实验区分了“路线穿过动态对象/地图分量不可达”和“传送事件失败”，T-03 继续 `BLOCKED`，不登记传送 BUG。

证据目录：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t03t04-live-20261220-182900/`，包括 `screens/`、`t04-true-key-events.txt`、`t03-first-gate-events.txt`、`t03-route-detour.txt`、`ui-root-cause-analysis.txt`、`cleanup-proof.txt`。

### T-03 Palace 迂回路线复测

新的一次性副本中，普通角色重登在 `(451,405)`；独立 `.map` 解析确认该落点不可走，使用普通方向键先移到最近合法格 `(449,407)`。随后根据实际动态对象位置生成 480 步、避开对象格的 Palace Entrance 路线。真实 EI 客户端收到了大量 `UserLocation`，但角色只到约 `(444,389)` 的建筑/场景边缘，没有第二次 `MapChanged`。避开 NPC 格仍不能到达源门，新增证据支持周边建筑/服务端场景阻挡是主要前置缺口；T-03 继续 `BLOCKED`，不判传送 BUG。

证据：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t03-palace-r2-20261220-184000/t03-palace-r2-summary.txt`、`t03-palace-avoid-route.txt`、`t03-palace-avoid-events.txt`、`screens-r2/relocate-nearest.png`、`screens-r2/avoid-final.png`、`cleanup-proof.txt`。

### T-03 01→0 实际 HUD 起点与水域阻挡复测（2026-12-20）

在一次性 loopback 副本 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t03-second-gate-alt-20261220-185724/` 中，ServerCore 实际 CWD 为该目录、仅监听 `127.0.0.1:17250`，System.db 保持 `511595c3…dda865`。普通 QaAlpha 的 StartGame 日志首包位置为 `(535,162)`，但地图首帧真实 EI HUD 为 `(459,395)`；这是客户端启动后实际位置纠正，旧脚本把首包位置当作路线起点，已排除为测试步骤错误。用 HUD 实读 `(450,377)` 重新规划 `01→0 @(563,68)`，实际方向键先移动到 `(471,398)`，随后在水域/船体边缘停止；继续 Down×20 仍为 `(471,398)`。全程大量 `UserLocation`，无第二次 `MapChanged`，无死亡或客户端崩溃。`f!=255` 离线路线能穿过水面，但服务端在该场景边缘拒绝后续移动，区分了静态地图规则与真实场景阻挡。

证据：`t03-map01-events-after.txt`、`screens/t03-map01-step-1.png`、`screens/t03-map01-current-r2-step-120.png`、`screens/t03-map01-current-r2-step-240.png`、`screens/t03-map01-edge-down20.png`、`t03-map01-current-r2-events-240.txt`、`cleanup-proof.txt`。

### T-03 0→02 新鲜起点复测（2026-12-20）

在 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t03-map0-02-final-20261220-191726/` 新建一次性副本，以普通 QaAlpha、默认 EI UI 和当前 HEAD GodotClient 登录；实际进入地图 0 的 HUD 起点为 `(93,144)`，地图首帧 `missingLibraries=0, missingTextures=0, emptyImageEntries=0`。按当前起点、服务端首批动态对象和独立 `.map` 门格生成 1099 步路线，前 120 步真实移动到 `(473,395)`，随后继续 120 步停在同一建筑/动态场景边缘；客户端持续收到 `UserLocation`，无第二次 `MapChanged`。该路线与 `0→01`、`01→0`、Palace、D401 候选不同，仍证明第二真实连接的可达前置未闭环，不登记传送 BUG。

证据：`screens/step-120.png`、`screens/step-240.png`、`events-step-120.txt`、`events-step-240.txt`、`route-current.txt`、`cleanup-proof.txt`。

### T-04 当前 HEAD EI 键位复核

在同一真实 EI 资源路径和普通 QaAlpha 隔离服中重新构建当前 HEAD：`dotnet build GodotClient/ZirconClient.csproj --no-restore` 成功，0 error。重登日志确认 `legacyUi=True legacyHud=True`、LegacyEI WIL 和地图缺图 0。源码真值保持：EI 裸 `B` 是技能条，EI 不提供现代独立大地图窗口；`Tab` 独立覆盖层焦点窄 PASS 仍有效。当前 EI 运行中 `B/T` 的 X11 自动输入没有形成新的可归因窗口事件，已保留前后截图和日志，不把输入路由现象登记为产品 BUG；T-04 维持既有窄 PASS/未闭合矩阵解释。

证据：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t03-second-gate-alt-20261220-185724/m01-client-build-head-33bc41be.log`、`screens/t04-head-before.png`、`screens/t04-head-b-after.png`、`screens/t04-head-t-large.png`、`screens/t04-head-t-small.png`、`t04-head-key-events.txt`、`cleanup-proof.txt`。
## 2026-12-20 M01 T-02 修复后完整闭环

在 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t02-live-141547/` 一次性隔离副本使用当前源码构建，ServerCore CWD 为该目录，仅监听 `127.0.0.1:17210`；服务端与客户端均使用副本 `System.db`/`Users.db`，Xvfb :201/:202，客户端为 PC 默认 EI UI。服务端无 `strace` 可用，因此用实际 CWD、命令行、loopback 监听和临时数据库副本 hash 证明隔离；未使用 canonical Users.db 写入。

### T-02 真实玩家矩阵：FIXED_VERIFIED

1. QaAlpha 普通登录到比奇县，操作前截图 `screens/fix-before-D-on.png`，客户端日志记录 `StartGame=Success`、位置 `(471,396)`、负重 `50/51`。
2. 普通方向键/鼠标走步产生 `MoveTiming ... distance=1 running=False`、`ObjectMove`；远距右键操作产生 `MoveTiming ... distance=2 running=True`、`animation=Running`、`ACK ... distance=2`，截图 `screens/fix-focused-D-run.png`。相邻轻载坐标由 `(465,397)` 到 `(471,395)` 的独立 HUD 裁图 `screens/light-walk-coord.png`、`screens/light-run-coord.png` 保留。
3. 修复前默认 EI 裸 `D` 实测进入任务窗分支；该路径证据为 `screens/player-D-opens-legacy-dialog.png` 与既有 `client-m01-autorun-r2` 记录。修复 `GodotClient/Scripts/GameScene.cs` 后，同样默认 EI 的裸 `D` 进入自动跑分支，日志明确记录两段 `MoveTiming ... distance=2 running=True`；D 再次按下后停止，世界画面保持正常。
4. GM 与 QaAlpha 同时在线时，服务端原先命中离线同名历史记录，导致 `@make ... QaAlpha` 失败。`ServerLibrary/Envir/SEnvir.cs` 的 `GetPlayerByCharacter` 改为扫描同名记录并返回当前连接的 PlayerObject；真实 `@giveHorse QaAlpha Brown` 将容量从 `51` 提到 `101`，在线 `@make Healing Potion 40 QaAlpha` 后普通玩家读回 `91/101`。撤销坐骑后读回 `91/51`，右键持续操作连续输出 `RunDebug BLOCKED ... bag=91/51`，没有两格跑请求；截图 `screens/player-overweight-stats-before.png`、`screens/player-overweight-after-run-attempt.png`，日志 `client-A-fixed2.log`。
5. 普通 QaAlpha 在 EI 背包中将 41 个金创药丢弃，真实 `ItemChanged`/`WeightUpdate` 后读回 `50/51`，地面物品截图 `screens/player-after-drop-41.png`，随后轻载 D 跑步恢复的日志和截图见第 2、3 步。未删负重检查，也未把 GM 资产当作玩家资产。

结论：负重检查和自动跑输入均按规则闭环；`D` 任务窗冲突是客户端真实缺陷，已最小修复并按相同 UI 路径复测。服务端在线同名记录问题也已修复并用普通玩家资产闭环复测。构建日志：`/workspace/zircon-qa-artifacts/goal-longrun/m01-server-build-t02-fix.log`、`m01-client-build-t02-fix.log`。修复文件：`GodotClient/Scripts/GameScene.cs`、`ServerLibrary/Envir/SEnvir.cs`。

## 2026-12-20 M01 resumed T-02 isolated attempt

在独立临时副本 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t02.HQ3rEo/` 使用源码分支 `qa/m01-resume-20261220` 构建后的 ServerCore 和 GodotClient。ServerCore CWD 为该临时目录，仅监听 `127.0.0.1:17200`；System.db 与 Users.db 均为副本，运行结束已停止服务、客户端和 Xvfb，端口已释放。客户端使用 PC 默认 EI UI，QaAlpha 为普通账号，GM 只用于前置搭台。

### T-02 定向搭台结果：BLOCKED

QaAlpha 真实登录到比奇县，客户端 `StartGame=Success`，初始可读背包负重为 `11/51`，重启客户端后仍能以 QaAlpha 进入世界。GM 通过真实 EI 聊天命令生成金创药，GM 背包内出现可见的金创药堆；随后以相同真实聊天路径发送 `@make Healing Potion 21 QaAlpha`，服务端在 GM 端显示红字 `Could not find player: QaAlpha`。退出并重登 QaAlpha 后再次发送，结果仍为同一拒绝；尝试旧角色名 `QaDecA` 也返回相同拒绝。

因此本轮没有把 GM 背包、GM 地面掉落或协议输入当作普通 QaAlpha 的背包状态，没有执行超重跑步反向结论。GM 物品拖到地图后的地面标签在 QaAlpha 视角可见，但普通角色拾取/资产转移闭环没有完成，不能计入 PASS。T-02 继续 `BLOCKED`，不登记产品 BUG；待后续先解决隔离服内普通角色定向搭台或改用普通玩家自然获取的重物路径，再按“正常走路→右键跑步拒绝→卸载/卖出→跑步恢复”原路径闭环。

证据：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t02.HQ3rEo/gm6-final-command.png`、`gm6-target-after-relogin.png`、`gm6-target-oldname.png`、`gm-drop-on-player-cell.png`、`player-ground-visible.png`、`player-pickup-label.png`、`a-relogin-client.log`、`gm6-client.log`、`server.log`、`final-isolation-proof.txt`、`cleanup-proof.txt`。本轮构建日志：`m01-server-build-forced.log`、`m01-client-build-forced.log`。

### 本轮断点

T-02 已 `FIXED_VERIFIED`，T-06 已精确位置 `PASS`。本轮恢复完成 T-05 随机卷消耗与六面神石取消/收费传送；回城卷因 NPCGood 缺失记 `KNOWN_LIMIT`。T-03 仍未闭环：已有一处真实连接往返窄 PASS；第二门 `01→01_001` 受城内建筑/动态阻挡，另一条 `01→0` 路线进入野外后 HP 从 52 降至 0，均没有第二次 `MapChanged`，不判传送 BUG。T-04 新增 EI Tab 焦点互斥窄 PASS，大地图完整入口仍 BLOCKED。

## 2026-12-20 M01 西北道馆门新鲜 EI 复测

在 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t03-west-gate-20261220-193619/` 新建一次性副本，ServerCore 实际 CWD 为该目录，仅监听 `127.0.0.1:17270/17271`；System.db 为只读复制件，SHA-256 `511595c3…dda865`，Users.db 为本轮 disposable 副本。客户端使用当前 HEAD、PC 默认 EI UI、普通 QaAlpha、独立 Xvfb :241；结束后客户端、ServerCore、Xvfb 和端口均清理，详见 `cleanup-proof.txt`。

静态独立导出确认地图 0 的另一组真实连接是 `0→1` 西北门，源点 `(206..209,49..52)`，目标为 Lost Paradise `1`；从真实 HUD 起点 `(450,407)` 重新解析 `0.map`，静态 BFS 到 `(206,52)` 为 599 步。该候选与已做的 `01→0` 水域、`0→02` 建筑、`0→D401` 路线不同。

实机先排除两项步骤/环境假设：首次批量方向键被遗留 `xmessage "Failed to load .NET runtime"` 截获；关闭该窗口后单键 `Up` 使 HUD 从 `(450,407)` 到 `(450,406)`，证明 EI 世界输入链路正常。随后低速单键由 `(450,404)` 走到约 `(450,389)`，`Left` 单步到 `(449,389)`，三个 `Left` 到约 `(446,389)`；继续向西只到 `(445,389)`，`Up/Down` 只能在市场建筑边缘短暂往返。按静态路线或加入 NPC 半径 3 禁行缓冲的整段批量路径均没有到达 `(206,52)`，客户端无第二次 `MapChanged`。该结果把首处分歧定位为当前真实建筑/动态场景阻挡和未按实际位置逐步重规划，未判传送功能 BUG。

证据：`route-west-gate-r3.txt`、`route-west-gate-r5.txt`、`screens/r3-single-up-after.png`、`screens/three-left.png`、`screens/left-50.png`、`screens/near445-up.png`、`screens/near445-down.png`、`r4-five-up-events.txt`、`cleanup-proof.txt`。

## 2026-12-20 M01 当前 EI 原生焦点复测

沿同一隔离服和普通角色执行 `before → V → T → T → Tab → Up → Tab → Up`。截图显示 Tab 打开带地图名、标记和“回到中心”的完整地图覆盖层；覆盖层内 `Up` 前后世界画面与坐标保持不变，关闭覆盖层后 `Up` 恢复普通移动，并有客户端 `UserLocation` 入队。客户端日志记录 `[BigMap] Tab -> 打开大地图` 与 `[BigMap] Tab -> 关闭大地图`。本轮 `V/T` 未形成新的可归因尺寸事件，保留既有 EI `T` 128/256 surface 证据，不将自动输入现象判为 BUG。

证据：`screens/t04-before.png`、`screens/t04-v-toggle.png`、`screens/t04-t-large.png`、`screens/t04-t-small.png`、`screens/t04-tab-open.png`、`screens/t04-tab-after-up.png`、`screens/t04-after-close-up.png`、`t04-events.txt`。

## 2026-12-20 M01 `01→D1411` 新候选前置诊断

在 `/workspace/zircon-qa-artifacts/goal-longrun/m01-static-01-d1411-20261220-195607/` 使用六面神石传送后的普通 QaAlpha 一次性 Users.db 副本，选择未测 `01→D1411` 源点 `(355,65)`。独立 `.map` 只读计算显示，若以 StartGame 首包 `(535,162)` 规划，路线为 283 步；真实 EI 首帧缺图为 0。

普通 EI 第一次 `Up` 后，客户端画面和 HUD 从首包位置纠正到约 `(458,395)`，随后 `Right` 到 `(459,395)`；该 HUD 落点经过独立 `.map` 判定不在可行走分量，从该真实位置到 `(355,65)` 无 BFS 路线。该结果确认首包坐标不能作为路线起点，当前保存副本的实际纠正落点又是非法水域/场景位置；未继续重复水域路线、未使用 GM 或改库，也没有第二次 `MapChanged`。该候选记为前置 `BLOCKED`，不判传送 BUG。

证据：`before-r2.png`、`probe-up.png`、`probe-up-right.png`、`client-r2.log`、`route-d1411-r1.txt`、`cleanup-proof.txt`。

## 2026-12-20 M01 T-04 EI 小地图 V/T 修复与原路径复测

本轮使用当前源码分支、普通 QaAlpha、PC 默认 EI 复古 UI、一次性 `Users.db` 副本和 loopback ServerCore `127.0.0.1:17290`。服务端实际 CWD 为 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-vmap-20261220-201224`，`/proc` 文件描述符证明运行时文件来自该副本；`System.db` 前后 SHA-256 均为 `511595c3…dda865`，服务和 Xvfb 已清理，`cleanup-proof.txt` 记录端口释放。

### T-04 行为结果

| 操作 | 结果 |
|---|---|
| `V` | EI 右上角小地图真实隐藏，再次按 `V` 恢复；截图显示地图地形、玩家蓝色点和地图标记，世界仍为比奇县。 |
| `T` 修复前 | `T` 分支实际执行但每次被 `LayoutHud()` 的 `ApplyLegacyEiLayout()` 重置为 `128×128`；修复前两张截图尺寸相同。 |
| `T` 修复后 | `T` 真实把小地图从 `128×128` 放大为 `256×256` 并右对齐，再按一次还原为 `128×128`；客户端日志记录 `size=(256,256) loc=(544,0)` 和还原记录。 |
| 关闭尺寸后的移动 | 单按 `Up` 后客户端收到 `UserLocation`，截图仍为正常 EI 世界画面，证明小地图操作没有破坏普通移动。 |

### BUG-025 修复

修复前的第一处分歧有两个相邻原因：通用 `KeyBindManager` 把 `T` 注册为 `TradeRequest`，使后置 EI 分支不可达；将 EI 分支提前后，布局回调又强制恢复 `128×128`。最小修复将 EI `T` 放在通用分发前，让 `MiniMapDialog.ApplyLegacyEiLayout()` 保留 `IsLarge`，并让 `LayoutHud()` 按当前 surface 宽度右对齐。GodotClient 构建通过，0 error；同一真实 EI `V→T→T→Up` 路径复测通过，BUG-025 标为 `FIXED_VERIFIED`。未产生交易请求、地图切换或资源缺失；地图首帧诊断为 `missingLibraries=0, missingTextures=0, emptyImageEntries=0`。

证据目录：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-vmap-20261220-201224/`。修复前摘要为 `pre-fix-t-evidence.txt`；修复后截图为 `screens/final-v-hidden.png`、`final-v-shown.png`、`final-t-large.png`、`final-t-small.png`、`final-after-close-up.png`，客户端摘要为 `final-events-summary.txt`。原始截图、日志和数据库没有提交到仓库。

当前 M01 仍为 `IN_PROGRESS`：T-04 新增 EI 小地图子项通过并修复 BUG-025；T-03 第二处不同真实地图连接仍因真实场景前置阻挡未闭环，T-05 回城卷仍按已知商品数据口径记 `KNOWN_LIMIT`。当前计数：`PASS 29 / EXPECTED_REJECT 2 / KNOWN_LIMIT 1 / BUG 0 / BLOCKED 4`。

## 2026-12-20 M01 T-03 `0→D001` 新独立路线复测

在一次性副本 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t03-d001-20261220-202700/` 使用普通 QaAlpha、默认 EI UI 和 loopback ServerCore `127.0.0.1:17300`。独立 `.map` BFS 从真实 HUD 近似起点 `(473,393)` 到 D001 源点 `(65,174)` 生成 627 步路线；该候选与既有 `01→0` 水域、`0→02`/D401 建筑、西北 `0→1` 门和 Palace 路线不同。

真实方向键执行前 180 步期间客户端持续收到 `UserLocation`，截图 HUD 从约 `(473,393)` 到 `(471,395)`，画面停在市场建筑和树木边缘；没有第二次 `MapChanged`、D001 门事件或死亡，HP 未归零。该实验排除了“输入链路完全失效”，但在当前真实场景中仍未到达源点，继续记为 `BLOCKED`，不登记传送 BUG。证据：`route.txt`、`screens/before.png`、`screens/step180.png`、`events-summary.txt`、`cleanup-proof.txt`、`prestart-db-sha256.txt`、`postrun-db-sha256.txt`。

本次只增加 T-03 的新阻挡证据，统计保持 `PASS 29 / EXPECTED_REJECT 2 / KNOWN_LIMIT 1 / BUG 0 / BLOCKED 4`。

## 2026-12-20 M01 T-01 临时角色删除后新进程重登复核

在一次性副本 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t01-relogin-delete-20261220-204350/` 使用普通账号和 PC 默认 EI 复古 UI。服务端实际 CWD 为该目录，仅监听 `127.0.0.1:17310`；`System.db` SHA-256 为 `511595c3…dda865`，`Users.db` 是本轮 disposable 副本，服务端、客户端与 Xvfb 已清理。

本轮先以 `--stay-select --legacy-create` 打开真实 EI 创建界面，在名称框输入临时角色并点击 EI 确认，客户端记录 `NewCharacter`/“建角色成功”，服务端记录 `[Character Created]`。随后以同一账号和该临时角色启动新客户端，日志记录 `StartGame=Success`、进入世界；按真实 `Alt+X` 并点击 EI YES 后收到 `GameLogout` 返回选角界面。选中临时角色，点击删除并等待 EI 倒计时确认框启用后确认，客户端收到 `DeleteCharacter`，服务端记录 `[Character Deleted]`，当前列表角色数从 2 变为 1。

停止删除后的客户端，使用同一 disposable `Users.db`、同一普通账号和全新 GodotClient 进程重新登录但停在选角界面。日志记录 `登录成功, 角色数 1`，截图 `screens/relogin-select-after-delete.png` 只显示原有 QaAlpha，没有临时角色。该轮补齐“删除后重新登录账号确认列表不再出现”验收项，T-01 记窄 `PASS`，M01 统计 `PASS 30 / EXPECTED_REJECT 2 / KNOWN_LIMIT 1 / BUG 0 / BLOCKED 4`。

证据：`screens/create-result-click2.png`、`screens/temp-entered.png`、`screens/temp-logout-confirm.png`、`screens/temp-after-logout.png`、`screens/delete-confirm-enabled.png`、`screens/delete-after.png`、`screens/relogin-select-after-delete.png`、`create-client.log`、`relogin-client.log`、`delete-client.log`、`relogin-select-client.log`、`server.log`、`process-proof-before-cleanup.txt`、`cleanup-proof.txt`。日志中的账号参数由客户端脱敏，原始凭据未写入报告。

## 2026-12-20 M01 T-03 地图 01→D1421 独立真实起点复测

只读拓扑确认地图 `01` 的 `01→D1421` 源点为 `(294,153)`，该门此前未执行；从该轮真实 EI 首帧 HUD `(535,162)` 到源点的独立 `.map` BFS 为 264 步，起点和源点均可站。使用全新 disposable Users.db、普通 QaAlpha、PC 默认 EI UI 和 loopback ServerCore `127.0.0.1:17500` 逐步送入 264 个方向键。

客户端进入地图 `01` 后，前后截图显示角色从 `(535,162)` 实际移动到约 `(444,399)` 的海滩/水域和动态对象区域；全程持续收到 `UserLocation`，HP 未归零。没有第二次 `MapChanged`、D1421 门事件或新地图首帧，未到达源点。该轮使用唯一客户端和全新显示器，排除了上一轮错误复用 `(456,217)` 起点与旧客户端占用账号的搭台问题；它是独立于 `01→01_001`、`01→0`、`01→D1411`、地图 0 门点的真实实验。结论是 `T-03 BLOCKED`，不登记传送 BUG。

证据：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t03-map01-d1421-r3-20261220-210834/bfs.txt`、`route.txt`、`screens/fresh-before3.png`、`fresh-step3-200.png`、`fresh-step3-264.png`、`client3.log`、`server5.log`、`events-summary3.txt`、`process-proof-before-cleanup.txt`、`cleanup-proof.txt`。

## 2026-12-20 M01 T-03 地图 01→71 独立真实起点复测

只读 MovementInfo 确认地图 `01→71` 源区域为 `(86..92,405..411)`，与 D1421 不同；从真实 EI 首帧 `(535,162)` 到源区域独立 `.map` BFS 为 692 步。使用全新 disposable Users.db、普通 QaAlpha、PC 默认 EI UI 和 loopback ServerCore `127.0.0.1:17600` 逐步执行路线。

真实截图显示角色移动到约 `(444,402)` 的海滩/水域动态区域后停止；客户端持续收到 `UserLocation`，没有死亡、第二次 `MapChanged` 或 71 地图首帧。该轮与 D1421 使用不同门点，仍未到达源点，记 `T-03 BLOCKED`，不判传送 BUG。

证据：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t03-map01-71-20261220-211916/bfs.txt`、`route.txt`、`screens/before2.png`、`step2-400.png`、`step2-692.png`、`client2.log`、`server3.log`、`events-summary2.txt`、`process-proof-before-cleanup.txt`、`cleanup-proof.txt`。

## 2026-12-20 M01 T-03 D1401 离线避障诊断与首个移动纠正

为停止重复水域路线，先按当前源码独立核对阻挡和门触发边界：`Map.Load` 以 `.map` 每格首字节的 `flag=0x03` 判静态可走；`PlayerObject.Move` 再检查目标 `Cell.IsBlocking(this,true)`；`Cell.GetMovement` 只有目标格已经挂 `MovementInfo` 时才进入门触发。独立 Python 解析器读取地图头、14 bytes/cell、middle/front 文件与帧字段，没有复用生产 BFS。

地图 `01.map` 的三份 SHA-256 相同，尺寸 `600x600`、cell offset `270028`、stride `14`；flag 统计为 `0x03=123020`、`0x00=228155`，新门 `(497,86)`、D1421 `(294,153)`、71 `(86,405)` 和名义起点 `(535,162)` 均为 `0x03`。从名义起点到新门的静态 BFS 为 120 步；把 D1421/71 两轮真实初始日志中所有 NPC/怪物分别扩成半径 0、1、2、3 禁行遮罩后仍为 120 步，路径没有经过已知动态对象。该结果只证明名义起点的离线前置可达，不把它当作实机 PASS。

在新一次性副本 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t03-d1401-candidate-20261220-214708/` 做了两次不同实验。R2 以 `127.0.0.1:17750`、Xvfb `:260`、独立 XDG 和 pre-run Users.db hash `200b0227…` 真实进入 `01 (边境城市)` `(535,162)`，发送 120 个独立方向键，没有第二次 `MapChanged`；R2 发送前有一次鼠标移动，不能单独归因。R3 使用同一 fresh 快照且只 focus 窗口、不移动鼠标，第一枚 `Left` 后 HUD 从 `(535,162)` 立即纠正到约 `(458,397)`，第 3/5/14 步仍在船/水域，未出现第二次 `MapChanged`。独立 `.map` 读取显示 `(458,397)`、`(459,395)`、`(456,397)` 都是 `flag=0x00` 不可走格，从这些纠正点到 `(497,86)` 均无 BFS 路径；附近最近的静态可走格是 `(452,394)`，从该合法格到 `(497,86)` 有 351 步，但 R3 没有证明玩家能从当前纠正点合法到达它，不能把这条离线路径当作实测前置。

结论：新门路线的首个实机分歧是启动位置的权威状态纠正，随后纠正点本身不在静态可走分量；动态 NPC 半径和键盘焦点不是该处分歧。该项继续记 `T-03 BLOCKED`，不登记传送功能 BUG，不写库、不改 System.db。证据：`offline-map-diagnosis-m01-20261220-210834-route.txt`、`offline-map-diagnosis-d1421.txt`、`offline-map-diagnosis-71.txt`、`offline-r3-corrected-start.txt`、`screens-r3/before.png`、`screens-r3/step-1.png`、`screens-r3/step-3.png`、`screens-r3/step-5.png`、`screens-r3/step-14.png`、`events-r3-first14.txt`、`r3-cleanup-proof.txt`。统计保持 `PASS 30 / EXPECTED_REJECT 2 / KNOWN_LIMIT 1 / BUG 0 / BLOCKED 4`。

## 2026-12-20 M01 T-03 D001 随机落点野外战斗前置复测

在独立完整地图副本 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t03-d001-fullmaps-20261220-223509/` 中，普通 EI 已购随机传送卷通过悬停确认数量 `1/750`，真实双击后同图落到 `(228,204)`；客户端收到 `ItemChanged`、`SafeZoneChanged`、`TeleportOut/TeleportIn`。独立 `.map` BFS 到 D001 `(65,174)` 为 193 步，起终点均为 `flag=0x03`。

原生方向键复测在到达门点前遭遇真实野外动态战斗，客户端连续收到 `HealthChanged`，普通角色 HP 从 `52/52` 降至 `-3/52`；没有可归因的 `UserLocation`、第二次 `MapChanged` 或 D001 门事件。该项是新的动态战斗死亡前置阻塞证据，继续记 `T-03 BLOCKED`，不判传送 BUG。证据：`t03-result.txt`、`route-random-to-d001.txt`、`screens/after-random.png`、`screens/random-route-step80.png`、`screens/single-left-window-target.png`、`events-single-left-window-target.txt`、`cleanup-proof.txt`。

## 2026-12-21 M01 r16 T-05 首石收费、边境第二石取消与资金受限收费

使用普通 QaAlpha 的匹配 disposable 快照，前置只读回读为地图 0 `(447,398)`、金币 `900`；System.db SHA-256 为 `511595c3…dda865`。新服务实际 CWD 为 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t05-firstcharge-secondstone-r16-20261221-115600/`，仅监听 `127.0.0.1:18080/18081`，普通登录日志为 `Admin: False`，PC 默认 EI 资源从 `/workspace/mir2ei/LegacyEI/Data` 加载。

独立 `.map` BFS 以真实起点到第一石邻格 `(380,445)` 为 116 步；真实逐键行走后 HUD `(381,445)` 显示石阵。第一次短坐标点击未命中，改用历史成功的窗口局部坐标并保持 250ms 按下/释放，客户端收到 `NPCLegacy call object=54`，服务端收到 `NPCCall/NPCCallDone`。首项 500 金币确认后客户端收到 `CurrencyChanged`、`MapChanged`、`TeleportOut/TeleportIn`，加载 `MapIndex=610 -> 01`，首帧 `600x600` 且贴图缺失为 0；持久化只读回读为地图 `01` `(453,214)`、金币 `400`，与 `900-500` 一致。

到达边境后真实点击第二石 `ObjectID=2820 Cell=(456,216)`，对话显示四档费用。Escape 取消后回到边境世界，事件增量没有 `CurrencyChanged`、`MapChanged` 或 Teleport，第二石取消成立。重新选首项进入“返回/离开”确认页；普通角色此时只有 400 金币，首项 500 不足，点击离开后仍停在原图且无扣款/切图。该收费分支是资金前置不足的受限结果，不计 PASS，不使用 GM、不改认证/权限、不改库。

证据：`prestart-player-state.txt`、`screens/route-final.png`、`screens/first-stone-dialog-r2.png`、`screens/first-stone-first-option.png`、`screens/second-stone-dialog-r2.png`、`screens/second-stone-cancel.png`、`screens/second-stone-first-option.png`、`screens/second-stone-charge-result.png`、`first-stone-first-option-events.txt`、`second-stone-cancel-events.txt`、`second-stone-charge-result-events.txt`、`postrun-player-state.txt`、`cleanup-proof.txt`。统计保持 `PASS 30 / EXPECTED_REJECT 2 / KNOWN_LIMIT 1 / BUG 0 / BLOCKED 4`。

## 2026-12-21 M01 r17 T-03 新门 D1405 同格源点动态战斗阻挡

只读 MovementInfo 找到此前未实走的 `01 @(497,86)` 同格连接 `01→D1405`（与 D1401 共用源格）；从 r16 首石收费后的有效位置 `(453,214)` 到源格用独立 `01.map` BFS 170 步。新 disposable `/workspace/zircon-qa-artifacts/goal-longrun/m01-t03-map01-d1405-r17-20261221-120804/` 实际 CWD 为该目录，仅监听 `127.0.0.1:18090/18091`；普通 EI 首帧地图缺图为 0。

真实逐键路线在前 80 步产生连续 `DataObjectLocation/ObjectMove`，约第 100 步起出现 `ObjectAttack/ObjectStruck/HealthChanged`；普通角色 HP 从 `52/52` 降至 `-3/52`，最终 HUD `(495,160)`，没有第二次 `MapChanged`、D1405/D1401 首帧或门事件。该实验排除了“静态 BFS 不可达”和“输入链路完全失效”，首处分歧是野外动态战斗死亡；继续记 `T-03 BLOCKED`，不登记传送 BUG。

证据：`route-d1405.txt`、`screens/baseline.png`、`screens/step-80.png`、`screens/step-100.png`、`screens/final.png`、`events-step-100.txt`、`events-final.txt`、`postrun-player-state.txt`、`cleanup-proof.txt`。统计保持 `PASS 30 / EXPECTED_REJECT 2 / KNOWN_LIMIT 1 / BUG 0 / BLOCKED 4`。

## 2026-12-21 M01 r24 T-04 真实 HUD 聊天输入焦点修复与复测

在新 disposable `/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-r24-20261221-124930/` 中使用普通 `QaAlpha`、PC 默认 EI 复古 UI、真实 Godot 4.6.3 二进制和 loopback ServerCore。服务端实际 CWD 为 r24，仅监听 `127.0.0.1:18100/18101`，实际数据库为 r24 `Database/System.db`/`Users.db`；客户端 CWD 为源码 worktree，EI WIL 从 `/workspace/mir2ei/LegacyEI/Data` 加载，`Admin=False`，地图首帧贴图缺失保持 0。运行前后 `System.db` SHA-256 均为 `511595c3…dda865`，清理 proof 确认客户端、服务、Xvfb、openbox 和端口均已释放。

### 首处分歧与修复

r18 在错误的 legacy 独立聊天面板点击，未产生 `[ChatInput] focus`，不能作为 T-04 结论。r19/r20 先区分窗口标题栏坐标与 HUD 坐标；r22 在真实运行时记录到 HUD `ChatTextBox` 为 `(223,572)`、尺寸 `(354,16)`，但内部 `LineEdit` 仍是构造默认 `(68.5,31)`，因此实际点击没有获得输入焦点，字符继续触发全局快捷键。修复前证据保留于 `m01-t04-chat-focus-r22-20261221-124210/runtime-hit-x250-y578-events.txt` 和截图。

最小修复为 `GodotClient/Controls/FilterDropDialog.cs` 的 `DXTextInput._Ready()` 在进入场景树后按最终父控件尺寸同步内部 `LineEdit.Position/Size`。修复构建 `m01-t04-chat-focus-r24-client-clean-build.log` 成功，0 error；临时诊断日志已移除，最终客户端日志没有 `LegacyHudInputDiag`。

### r24 原 UI 路径结果：PASS

1. 操作前截图 `screens/baseline.png`，实际点击 800×600 逻辑 HUD 输入条 `(400,578)`，输入未提交文本 `hudprobe`；截图 `screens/chat-focus-text.png` 显示文本出现在底部 HUD 输入条，未打开 legacy 面板。
2. 输入框保持焦点时按一次 `Up`；截图 `screens/chat-focus-up.png` 仍显示 `hudprobe`，坐标保持 `(447,398)`，无玩家移动/快捷键窗口或地图切换事件。
3. 按 `Escape` 清空并释放焦点；截图 `screens/chat-escape.png` 输入条恢复空白。
4. 再按一次 `Up`；截图 `screens/chat-after-escape-up.png` 显示玩家移动，地图仍为比奇县，客户端/服务端有新增 `DataObjectLocation/ObjectMove`，坐标变为 `(447,397)`。

相邻反例 r25：同一 HUD 坐标聚焦后只按 `T`，真实截图仍为 128 小地图且字符 `t` 进入输入条；Escape 后按 `T`，地图放大为 256，再按一次还原为 128。无交易/地图切换，闭环证明焦点优先级不会吞输入且释放后 EI `T` 恢复。证据 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-r25-20261221-130239/screens/chat-focus-t.png`、`chat-escape.png`、`t-large.png`、`t-small.png`、`t-focus-events.txt`、`cleanup-proof.txt`。这是同一 T04 焦点子项的相邻反例，不另增计数。

该独立子项记 `PASS`，BUG-027 从 `IN_FIX` 更新为 `FIXED_VERIFIED`；M01 统计更新为 `PASS 31 / EXPECTED_REJECT 2 / KNOWN_LIMIT 1 / BUG 0 / BLOCKED 4`。T-03、T-05 和 M02 均未执行。

## 2026-12-21 M01 r31/r32 T-04 HUD 聊天 Escape 后 V 快捷键复测与修复

### r31 修复前诊断

在独立 disposable `/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-v-focus-r31-20261221-235625/` 中，普通 `QaAlpha` 使用 PC 默认 EI UI、loopback ServerCore 和 1280×720 Xvfb；EI WIL 从 `/workspace/mir2ei/LegacyEI/Data` 加载，`LegacyHud PASS`，地图缺图为 0。点击 HUD 输入条后输入 `v`，截图确认字符进入聊天框；按 Escape 后发送 `V`，小地图仍可见。

临时非敏感诊断定位第一处分歧：Escape 后 `GuiGetFocusOwner()` 仍为 `LineEdit`，`focusVisible=True`，但 HUD `ChatTextBox.InputHasFocus=False`；同一事件的 `GetAction` 已解析为 `MapMiniWindow`。GameScene 的原生文本焦点保护在 `V` 分发前直接返回，因此后续 EI 快捷键被残留焦点吞掉。r26 的大块 HUD 图形另经日志确认是未设置 EI 资源根造成的 ZL 回退环境假象，不纳入产品缺陷。

修复前证据：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-v-focus-r31-20261221-235625/v-focus-events.txt`、`chat-focus-v.png`、`v-after-escape.png`、`cleanup-proof.txt`。

### BUG-028 最小修复与 r32 原 UI 复测

`GodotClient/Scripts/GameScene.cs` 在全局焦点保护前识别属于 legacy 聊天窗或主 HUD `ChatTextBox` 的残留 `LineEdit`；当对应聊天控件已经没有输入焦点时先释放残留焦点，再继续处理 EI 快捷键。修复构建 `/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-v-fix-build-r32.log` 成功，0 error。

同一普通 QaAlpha、同一默认 EI 资源根和同一玩家路径 r32 复测：

1. 点击 HUD 输入条并输入 `v`，字符保留在输入条，未切换小地图。
2. 按 Escape 清空输入；随后按 `V`，小地图隐藏。
3. 再按 `V`，小地图恢复。

r32 客户端记录 `LegacyHud PASS`、`missingLibraries=0, missingTextures=0`（地图 `emptyImageEntries=1` 为既有非玩家空图条目），System.db SHA-256 保持 `511595c3…dda865`，清理证明 `18260/18261` 无监听。BUG-028 标为 `FIXED_VERIFIED`，T-04 新增独立窄 PASS 1；M01 统计更新为 `PASS 32 / EXPECTED_REJECT 2 / KNOWN_LIMIT 1 / BUG 0 / BLOCKED 4`。

修复后证据：`/workspace/zircon-qa-artifacts/goal-longrun/m01-t04-chat-focus-v-fix-r32-20261221-235856/v-hidden-after-escape.png`、`v-restored.png`、`v-fix-events.txt`、`cleanup-proof.txt`。
