# M06 hx90 面对面交易与防骗验收记录

## 当前结果（2026-12-06）

M06 保持 `BLOCKED`。本轮只做不改变物品/金币的交易入口预检。

源码确认 legacy 交易请求入口为裸 `C`/`Ctrl+C`；服务端 `TradeRequest` 要求相邻目标并且双方朝向相对。第一次在 QaDecA 聊天焦点仍存在时按裸 `C`，客户端日志明确记录为 `Chat`，没有交易包。点击地图释放焦点后再次按 `C`，客户端没有 `TradeRequest` 出站日志，服务端也没有交易请求或系统拒绝结果。故不能证明交易系统成功或失败，也未改变交易开关、交易关系、物品、金币或数据库。

交易开关、距离拒绝、拒绝/取消、锁定改物自动解锁、完整交换、满包/金币不足/绑定物/移动中断等用例仍未验收；未登记 BUG。

## 运行边界

- ServerCore `3863598`，QaDecA/B `3864376/3864379`，仅 loopback 7000/3000。
- 使用普通 UI；未使用 GM 命令，未修改数据库。
- 客户端日志：`/home/tetsuya/.local/state/zircon-hx90-qa/client-A.log`、`client-B.log`。
- 服务端日志：`/tmp/zircon-hx90-qa-server-20261206-r13.log`。
## hx90 专用隔离副本普通远距离交易请求复测未形成可归因事件（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore 上同时登录普通 QaDecA 与 QaDecB，客户端日志确认初始位置分别为 `(311,297)` 与 `(456,397)`，两者相距很远。未移动角色，向 QaDecA 窗口发送普通交易键 `T`，两端截图仍为世界/HUD，没有交易窗口或系统拒绝提示；客户端与服务端日志均没有 `TradeRequest`、`TradeRequestResponse`、距离拒绝或交易回执。

由于 X server 在物理输入时报告焦点异常，本轮不能证明 `T` 键事件实际进入游戏输入分发；因此不把它记为距离拒绝 PASS、EXPECTED_REJECT 或 BUG。System.db hash 保持 `511595c3…dda865`；Users.db 结束为 `3e173ff8…16ac7db`，属于一次性隔离副本登录写入，资产/交易状态未改变。ServerCore、两客户端和 17000/17001 已停止。

结论：该轮补充了普通远距离站位、无交易 UI/回执和输入焦点失效边界；M06 交易距离拒绝仍 `BLOCKED`。证据：`/tmp/qa-m06-trade-distance-a-after.png`、`/tmp/qa-m06-trade-distance-b-after.png`、`client-m06-trade-live-A.log`、`client-m06-trade-live-B.log`、`server-m06-trade-distance-live.log`。

## hx90 专用隔离副本 legacy 正确交易键复测仍无服务端响应（2026-12-09）

前一轮使用现代 UI 绑定的 `T`，不适用于默认 legacy EI。源码确认默认 legacy EI 的裸 `C`/`Ctrl+C` 在聊天全局键处理之后发送 `C.TradeRequest`；服务端查找玩家朝向格，相邻格无玩家时返回 `TradeNeedFace`。本轮在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore（`127.0.0.1:17000/17001`）上，以普通 QaDecA、默认 legacy UI、独立 `Xvfb :126` 登录；首帧 `(317,298)`、方向 Right。点击世界区域后按裸 `C`，保存前后截图。

前后截图均显示世界与 HUD，无交易窗口或可辨认的 `TradeNeedFace` 消息；客户端日志没有 `TradeRequest`、服务端日志只有普通登录和 `StartGame`，没有交易请求/拒绝记录。由于不能确认键事件是否实际进入 `GameScene` 的 legacy C 分支，本轮仍不能判定距离拒绝、PASS、EXPECTED_REJECT 或 BUG；未改变交易关系、金币、物品或数据库内容。M06 继续 `BLOCKED`。结束后 ServerCore、客户端、Xvfb 与 17000/17001 均停止。证据：`/tmp/qa-m06-trade-trade-r2-before.png`、`after-c.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m06-trade-trade-r2-A.log`、`server-m06-trade-trade-r2.log`、`run-m06-trade-trade-r2.txt`。
## hx90 专用隔离副本现代远距离交易请求边界复核 r2（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，以普通 `QaDecA`/`QaDecB`（均 `Admin=False`）、现代 `--zircon-ui`、独立 `Xvfb :164/:165` 和独立 `XDG_DATA_HOME` 登录。两端 `StartGame=Success`，初始位置分别 `(316,299)`、`(448,408)`，相距很远；ServerCore CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，`strace` 直接记录隔离 `Database/System.db`/`Database/Users.db`。

源码确认现代裸 `T` 映射 `C.TradeRequest`，服务端在目标不相邻且不相向时发送 `TradeNeedFace`。QaDecA 普通按 `T` 一次；A/B 截图均保持世界/HUD，无交易窗、邀请或系统拒绝提示；两客户端无 `TradeRequest`、`TradeNeedFace`、`TradeRequestResponse`，服务端无交易处理记录。输入是否进入现代键位分支无法从运行态归因，因此不把本轮记为距离 `EXPECTED_REJECT`、PASS 或 BUG。

结论：M06 交易距离拒绝、开关、拒绝/取消、防骗解锁、完整交易和资产守恒继续 `BLOCKED`。未使用 GM、协议注入或人工改库，未改变交易关系、物品、金币或数据库。结束 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` SHA-256 为 `3332c2d2847d9731dc19c6564602b1695d4be26123ae57c18aabc017108a973f`；服务、双客户端、Xvfb 与目标端口已清理。

证据：`/tmp/qa-m06-trade-distance-r2-screens/a-world.png`、`b-world.png`、`a-after-t.png`、`b-after-t.png`、`/tmp/qa-m06-trade-distance-r2-a-events.txt`、`b-events.txt`、`/tmp/qa-m06-trade-distance-r2-run.txt`、`server.strace`、`server.log`、两客户端日志。
## hx90 相邻交易请求、接受、取消与两处客户端修复 r10–r13（2026-12-10）

用 `/tmp/zircon-m06-trade-r10`（`System.db` canonical、`Users.db` 取自 M00 冻结快照）启动唯一 loopback ServerCore（本目录 DLL，`strace` 记录本目录 `Database/System.db`/`Users.db`，仅监听 `127.0.0.1:17000/17001`）。普通 QaDecA/B 以默认 legacy EI UI、独立 `Xvfb :208/:209` 登录；B 用普通方向键走到 A 正下方 `(402,345)` 并按 `Up` 面向 A，A 在 `(402,344)` 面向 `Down`。

A 按 legacy `C` 发送交易请求。首次结果：服务端进入 `TradeRequest()`，因 B 账号 `AllowTrade=false` 返回分支，A 收到 `QaDecB拒绝交易请求`，B 收到“QaDecA希望与你交易，但你拒绝交易申请…@允许交易”。按模块卡记 `EXPECTED_REJECT`：目标关闭交易开关时请求被拒绝。B 随后以普通聊天提交玩家命令 `@allowtrade`，收到系统消息 `允许交易`。

A 再次按 `C`，B 客户端收到 `[Net] 入队: TradeRequest`，但（修复前）画面没有确认面板。源码定位为 `TradeDialog.ShowRequest()` 只在默认隐藏的窗口内添加面板，登记 BUG-009 并修复（`WindowManager.Open`）。修复后 B 显示“QaDecA 请求交易/接受/拒绝”，点击接受使双方收到 `TradeOpen` 并打开交易窗（标题“交易”，左右空物品格，金币 0）；点击拒绝则面板与空交易窗一起关闭，A 无新增错误提示。

随后测试取消：接受后 A 按 `Escape`，修复前仅 A 窗口关闭、B 无 `TradeClose`、B 窗口残留（BUG-010）；修复后 A/B 均收到 `TradeClose`，B 窗口自动关闭。全程两端无 `TradeAddItem`/`TradeGoldAdded`，金币保持 0，未发生物品或金币转移。

结论：M06 的“相邻对向 + 目标允许交易”请求链路、接受、拒绝、交易窗打开与 Escape 取消取得直接证据，记窄范围 `PASS`；目标 `AllowTrade=false` 的拒绝记 `EXPECTED_REJECT`。两个客户端缺陷已修复并复测（BUG-009/BUG-010 `FIXED_VERIFIED`）。仍 `BLOCKED`：物品/金币实际交换与资产守恒、双方确认/锁定、距离与朝向拒绝的完整矩阵、防骗二次确认、异常断线清理。未使用 GM 或协议注入；`@allowtrade` 为普通玩家命令。

`dotnet build GodotClient/ZirconClient.csproj`：0 errors、6 warnings。各轮结束 `System.db` 均为 `511595c3…dda865`；最终一次性 `Users.db` 为 `e0d812b5…fe431c0`；服务、双客户端、Xvfb 与 17000/17001 均清理，双端退出码 0。

证据：`/tmp/qa-m06-trade-r10-b-request.png`（修复前无面板）、`/tmp/qa-m06-trade-r11-b-request.png`（面板可见）、`/tmp/qa-m06-trade-r13-b-request.png`、`/tmp/qa-m06-trade-r13-b-after-decline.png`、`/tmp/qa-m06-trade-r13-a-open.png`、`/tmp/qa-m06-trade-r13-b-open.png`、`/tmp/qa-m06-trade-r12-b-after-esc.png`、`/tmp/qa-m06-trade-r13-a-closed.png`、`/tmp/qa-m06-trade-r13-b-closed.png`、`/tmp/qa-m06-trade-r13-run.txt`、`/tmp/qa-m06-trade-r13-server.strace`、`/tmp/qa-m06-trade-r13-server.log`、`/tmp/qa-m06-trade-r13-client-A.log`、`/tmp/qa-m06-trade-r13-client-B.log`、`/tmp/qa-m06-trade-r13-hashes.txt`.
## hx90 相邻交易物品转移与双方确认 r20（2026-12-10）

用 `/tmp/zircon-m06-item-r20`（`System.db` canonical、`Users.db` 取自 r13 快照，含 B 已允许交易与相邻站位）启动唯一 loopback ServerCore；运行 DLL 位于该目录，`strace` 记录本目录数据库、仅监听 `127.0.0.1:17000/17001`。普通 QaDecA/B 默认 legacy EI UI、独立 `Xvfb :227/:228` 登录，位置 A `(402,344)`、B `(402,345)`。

A 按 `C` 请求、B 接受后双方收到 `TradeOpen` 并打开交易窗；A 按 `Q` 打开背包（负重 11/51，一格内有物品）。按源码 `DXItemCell` 右键路由规则，右键点击该物品使 `GameScene.TryRouteItemToTradeOrConsign` 把它移入交易“用户”格：A 收到 `S.TradeAddItem`，交易窗用户格出现该物品，背包总重变为 0/51。

随后 A、B 各点击 legacy 交易窗底部确认热区（原版 F1050 的 accept 区域，窗口 local `(185,332)` 48×20）。两端均收到 `TradeClose`、`ItemsChanged`（Success）与 `WeightUpdate`；A 背包为空，B 背包出现该物品，B 端无交易窗残留。金币两侧始终为 0，未发生金币转移或额外物品事件，物品总数由 1 保持为 1。

结论：M06 “相邻对向 + 目标允许交易 + 放入物品 + 双方确认”的物品转移链路取得直接证据，记窄范围 `PASS`；物品名称未在两端 tooltip 中逐字对照（仅按图标与数量核对），金币交换、防骗二次确认/解锁时序、距离与朝向拒绝矩阵、断线清理仍未验收。未使用 GM、协议注入或人工改库。运行后 `System.db` 仍为 `511595c3…dda865`，一次性 `Users.db` 为 `e0d812b5…fe431c0`；服务、双客户端、Xvfb 与目标端口清理，双端退出码 0。

证据：`/tmp/qa-m06-item-r20-a-inventory-trade.png`、`/tmp/qa-m06-item-r20-a-item-routed2.png`、`/tmp/qa-m06-item-r20-a-after-confirm.png`、`/tmp/qa-m06-item-r20-b-after-confirm.png`、`/tmp/qa-m06-item-r20-a-inventory-after.png`、`/tmp/qa-m06-item-r20-b-inventory.png`、`/tmp/qa-m06-item-r20-client-A.log`、`/tmp/qa-m06-item-r20-client-B.log`、`/tmp/qa-m06-item-r20-server.strace`、`/tmp/qa-m06-item-r20-hashes.txt`.

## hx90 交易金币来源试探：普通击杀牛与掉落观察 r31（2026-12-10）

金币交易需要双方金币 > 0，而 `QaDecA/B` 均为 0；本轮尝试用普通游玩获取金币。`/tmp/zircon-m06-gold-r31`（`System.db` canonical、`Users.db` 取自 r27 快照）唯一 loopback ServerCore，普通 `QaDecA` legacy EI UI、`Xvfb :249`。

客户端日志显示附近 `牛` 于 `(401,349)`；A 由 `(402,344)` 方向键移动到 `(401,348)` 相邻后，悬停牛格按住 Shift+左键攻击：9 条 `ObjectAttack` 后收到 `ObjectDied`，牛死亡。随后对尸体与周围地面做 `Space`×4、`Tab`×4 与点击尝试，客户端始终没有 `ObjectItem`/`ItemsGained`/`ItemMove`/金币变化事件，击杀前后背包内容无新增（日志 `添加物体` 只有怪物/NPC，无地面物品）。

结论：本轮证明“普通玩家可用木剑击杀城镇牛”，但该次击杀未产生地面掉落或金币，金币交易仍因双方 0 金币 `BLOCKED`。不判掉落缺陷（掉落为概率/配置，单次击杀不足以判定）。未使用 GM、协议注入或人工改库；`System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 未变（`0695e7bf…cfccc1`）；服务、客户端、Xvfb 与端口清理，`Alt+Q`/YES `(406,286)` 退出码 0。

证据：`/tmp/qa-m06-gold-r31-a-cow-hover.png`、`/tmp/qa-m06-gold-r31-a-after.png`、`/tmp/qa-m06-gold-r31-a-drops.png`、`/tmp/qa-m06-gold-r31-client-A.log`（`ObjectDied`、无 `ObjectItem`）、`/tmp/qa-m06-gold-r31-server.strace`、`/tmp/qa-m06-gold-r31-hashes.txt`。

## hx90 金币来源调查与野外尝试 r40（2026-12-11）

对 canonical `System.db` 的副本做 MirDB 静态读取：牛只有 Beef 掉落行，没有金币行；猪、钉耙猫和稻草人存在金币及药水掉落定义。定义不等于实际掉落，本轮普通角色击杀鸡、牛并到达野外，未取得 `ObjectItem` 或 `ItemsGained` 证据，也未完成金币交易。角色随后在野外死亡，注销重进结果见 [M03 报告](M03-report.md)。Tab 在此轮日志中打开和关闭大地图，不能据此证明拾取尝试已发送。金币、可售物品及药水来源仍待实测。

证据：`/tmp/qa-m06-loot-r40-client-A.log`、`/tmp/qa-m06-loot-r40-server.strace`、`/tmp/qa-m06-loot-r40-hashes.txt`；本轮数据库及进程清理和隔离证据限制见 M03 报告。

## hx90 尸体采集与金币余额核对 r41（2026-12-11）

`/tmp/zircon-harvest-r41.alhrF3` 的隔离证据包含 CWD、监听和数据库打开路径。普通 `QaDecA` 附近发生猪死亡，之后采集得到非绑定 Beef；日志不足以将该牛肉归属于猪尸体。

客户端曾收到 `CurrencyChanged`，停服副本账户余额为 0，不能据包类型断定金币入账。金币交易仍未验收。

证据：`/tmp/qa-harvest-r41-isolation.txt`、`/tmp/qa-harvest-r41-client-A.log`、`/tmp/qa-harvest-r41-hashes.txt`。

## hx90 金币交易会合尝试 r46（2026-12-11）

以 r45 保存副本复制到 `/tmp/zircon-goldtrade-r46.6vJvs2`，隔离证明包含进程 CWD、loopback 监听和 strace 中的数据库打开路径。普通 QaDecA/B 最终画面分别显示 `(447,411)` 和 `(447,410)`；A 端悬停显示 QaDecB。多次普通交易请求未形成 `TradeRequest` 或 `TradeOpen` 回执，朝向及提示未可靠读清，未打开金币交易窗口。

停服后复制品读回 A 账户仍为 715 金币；未读取 B 的最终余额，不能据此宣称双方资产守恒。双端退出码 0，服务与显示器停止、端口无监听；System.db `511595c3…dda865`，Users.db `5b99c2fb…eff33c0`。证据：`/tmp/qa-goldtrade-r46-isolation.txt`、`/tmp/qa-goldtrade-r46-client-A.log`、`/tmp/qa-goldtrade-r46-client-B.log`、`/tmp/qa-goldtrade-r46-readback.txt`、`/tmp/qa-goldtrade-r46-server.strace`、`/tmp/qa-goldtrade-r46-hashes.txt`。

## hx90 普通金币交易及余额读回 r54（2026-12-11）

在 `/tmp/zircon-gold-r54.8YyJph` 的隔离副本中，普通 QaDecA/B 面对面请求并接受交易，双方收到 `TradeOpen`。A 在数量对话框尝试输入 100，但截图识别实际提交为 715；A 收到 `TradeAddGold`，B 收到 `TradeGoldAdded`，双方确认后均收到 `CurrencyChanged` 和 `TradeClose`。

服务端周期保存后的数据库副本读回：A 金币 715→0，B 金币 0→715，总额均为 715。该结果验证实际提交的全部金币单向转移，记窄范围 PASS；不证明 100 金币输入、其他金额或防骗时序。操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务与端口清理。System.db `511595c3…dda865`、Users.db `0eacbc80…d34b6f02`。证据：`/tmp/qa-gold-r54-isolation.txt`、`/tmp/qa-gold-r54-amount-typed.png`、`/tmp/qa-gold-r54-gold-offer.png`、`/tmp/qa-gold-r54-client-A.log`、`/tmp/qa-gold-r54-client-B.log`、`/tmp/qa-gold-r54-before.txt`、`/tmp/qa-gold-r54-readback.txt`、`/tmp/qa-gold-r54-hashes.txt`。

## hx90 部分金币报价尝试 r61（2026-12-11）

复制 r46 一次性数据库，普通 QaDecA/B 在 legacy 界面打开交易；A 用数量输入框全选并输入 100，截图显示输入及报价均为 100，双方分别收到 `TradeAddGold`、`TradeGoldAdded`。点击交易窗右上图案后未见成交回执，不能据此判定转账或资产守恒。随后双方以现代界面重登，同轮尝试请求交易未收到对方 `TradeRequest`，未完成第二次交易；未新增 PASS。

源码中 legacy 确认控件位于窗口相对 `(185,332)`、窗口尺寸 `484×330`，与观察到的右上图案不对应；是否能通过其他普通操作完成确认仍未证实。操作前核验本轮服务 CWD、loopback 监听和实际数据库打开路径；四次客户端退出码 0、服务及端口清理。证据：`/tmp/qa-partialtrade-r61-isolation.txt`、`/tmp/qa-partialtrade-r61-amount-typed.png`、`/tmp/qa-partialtrade-r61-offer.png`、`/tmp/qa-partialtrade-r61-a.log`、`/tmp/qa-partialtrade-r61-b.log`、`/tmp/qa-partialtrade-r61-a2.log`、`/tmp/qa-partialtrade-r61-b2.log`、`/tmp/qa-partialtrade-r61-hashes.txt`。

## hx90 部分金币交易与余额读回 r62（2026-12-11）

复制 r46 一次性数据库，普通 QaDecA/B 在 legacy 界面交易；数量框及报价显示 100，双方在窗口相对 `(209,340)` 的确认热区点击后均收到 `CurrencyChanged` 和 `TradeClose`。服务端周期保存完成后复制数据库并只读：A 金币 715→615、B 金币 0→100，总额仍为 715。该次部分金额单向交易记窄 PASS；防骗时序、断线清理及其他金额仍待验。r61 右上图案未完成交易的观察保留；本轮确认热区可用。

运行前保存实际 CWD、loopback 监听与数据库打开路径；周期保存的 `Users.db.TMP` 创建与重命名见 strace。数据库副本读回前后哈希一致，客户端退出码 0、服务及端口清理。证据：`/tmp/qa-gold-r54-before.txt`（同源副本基线）、`/tmp/qa-partialtrade-r62-isolation.txt`、`/tmp/qa-partialtrade-r62-amount.png`、`/tmp/qa-partialtrade-r62-offer.png`、`/tmp/qa-partialtrade-r62-a.log`、`/tmp/qa-partialtrade-r62-b.log`、`/tmp/qa-partialtrade-r62-server.strace`、`/tmp/qa-partialtrade-r62-readback.txt`、`/tmp/qa-partialtrade-r62-hashes.txt`。

## hx90 金币报价变更后确认解锁复测 r81（2026-12-11）

以 r62 保存副本（QaDecA=615 金币、QaDecB=100 金币）复制到新隔离目录；普通双人面对面请求并接受交易。A 普通 UI 报价 100、B 报价 50；A 点击确认，截图收到“等待对方交易确认”。随后 B 普通金额框尝试降低到 1（服务器仍显示原报价 50），再把报价提高到 60；A 收到 `TradeGoldAdded` 更新，A/B 两端均未收到 `TradeUnlock`。A 的确认状态没有可见解锁回执，符合 M06 T-02 预期未满足，登记 BUG-016 OPEN。

为避免在确认状态未解除时继续交易，本轮未让 B 点击确认、未完成交易、未出现 `CurrencyChanged`。随后 B 按普通 Escape 关闭交易，双端均收到 `TradeClose`。停服后从本轮副本只读读回 QaDecA=615、QaDecB=100，资产未变化。源码复核发现服务端 `TradeAddGold()` 更新 `TradeGold` 并发送 `TradeGoldAdded`，未见清除对方 `TradeConfirmed` 或发送 `TradeUnlock`；由于本轮未完成交易，不推断旧确认可直接成交，最终影响仍需经修复后安全复测。

操作前核验 CWD、loopback 监听及数据库打开路径；双客户端退出码 0，服务及端口清理。交易窗口以普通 Escape 关闭并收到双端 `TradeClose`；一次性副本余额只读为 A=615、B=100。证据：`/tmp/qa-trade-unlock-r81-isolation.txt`、`/tmp/qa-trade-unlock-r81-a-confirmed.png`、`/tmp/qa-trade-unlock-r81-b-amount50.png`、`/tmp/qa-trade-unlock-r81-b-modified.png`、`/tmp/qa-trade-unlock-r81-a-after-increase.png`、`/tmp/qa-trade-unlock-r81-a.log`、`/tmp/qa-trade-unlock-r81-b.log`、`/tmp/qa-trade-unlock-r81-readback.txt`、`/tmp/qa-trade-unlock-r81-server.strace`、`/tmp/qa-trade-unlock-r81-hashes.txt`。

## hx90 交易中移动前输入未形成交易 r93（2026-12-11）

使用 r46 同源一次性副本启动隔离服务，普通 QaDecA/B 同屏；先以默认 legacy UI 尝试 `C`/`Ctrl+C`，客户端只记录 `Chat`，未出 `TradeRequest`；随后同一服务上以现代界面重启两端，A 转向相邻 B 后按 `T`，仍未出现 `TradeRequest`/`TradeNeedFace`，两端均未打开交易窗。

由于交易未建立，本轮没有执行“交易中移动”步骤，也未发生金币或物品变化；不判交易距离/朝向或移动中断缺陷，M06 计数不变。操作前核验 CWD、loopback 监听和数据库打开路径；客户端与服务、显示器、端口清理。证据：`/tmp/qa-trademove-r93-isolation.txt`、`/tmp/qa-trademove-r93-a.log`、`/tmp/qa-trademove-r93-b2.log`、`/tmp/qa-trademove-r93-server.strace`、`/tmp/qa-trademove-r93-hashes.txt`。

## hx90 交易已建立但窗口内未移动 r95（2026-12-11）

改用 r81 同源一次性副本（A=615、B=100），普通 QaDecA/B 默认 legacy 界面进入后保持相邻朝向（A `(447,411)` 朝上、B `(447,410)` 朝下）。A 按 `C` 后 B 收到 `TradeRequest`，B 点击接受，双方收到 `TradeOpen` 并显示交易窗。

随后在交易窗开启状态下分别尝试 A 的 `Down`、地图点击与 B 的 `Down`；双方日志出现 `AutoPathChanged`/`ObjectMove`，但周期保存副本坐标仍为 A `(447,411)`、B `(447,410)`，可确认两名角色均未实际移动。因此没有触发 `OnLocationChanged`，双方均未收到 `TradeClose`，本轮不能判断移动中断行为，也不判缺陷；金币与物品未变化。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-trademove-r95-isolation.txt`、`/tmp/qa-trademove-r95-b-request.png`、`/tmp/qa-trademove-r95-a-final.png`、`/tmp/qa-trademove-r95-b-final.png`、`/tmp/qa-trademove-r95-a.log`、`/tmp/qa-trademove-r95-b.log`、`/tmp/qa-trademove-r95-server.strace`、`/tmp/qa-trademove-r95-hashes.txt`。

## hx90 断线清理前置未成立 r113（2026-12-11）

普通 QaDecA/B 以 legacy 界面在隔离副本相邻进入（A `(447,411)`、B `(447,410)`）。A 先用方向键转向 B，再按绑定表中的交易请求键 `T` 与旧报告中使用的 `C`；B 端均未收到 `TradeRequest`，双端也没有 `TradeOpen`。反向由 B 按 `T` 同样无请求。点击地面尝试取消可能存在的输入焦点后重试仍无结果。

由于交易未建立，本轮没有执行强制断开或余额核对，不能判断断线清理；不判交易请求或朝向缺陷，M06 计数不变。操作前核验 CWD、loopback 监听和数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-tradedc-r113-isolation.txt`、`/tmp/qa-tradedc-r113-a-try.png`、`/tmp/qa-tradedc-r113-b-state.png`、`/tmp/qa-tradedc-r113-a.log`、`/tmp/qa-tradedc-r113-b.log`、`/tmp/qa-tradedc-r113-server.strace`、`/tmp/qa-tradedc-r113-hashes.txt`。

## hx90 BUG-016 静态路径确认 r117（2026-12-11）

只读复核 `ServerLibrary/Models/PlayerObject.cs`：`TradeAddGold()` 在改价后只更新 `TradeGold` 并向对方发送 `S.TradeGoldAdded`，不重置 `TradePartner.TradeConfirmed`，也没有 `S.TradeUnlock`；`TradeAddItem()` 同样只发 `S.TradeItemAdded`。`TradeConfirm()` 的成交条件仅检查双方 `TradeConfirmed`，所以已确认方在对方改价或加物品后仍保持确认，对方再确认即可按新报价值成交。

这把 BUG-016 从“缺少解锁回执”的运行时观察提升为确认的服务端路径缺陷，并把影响面扩展到物品改动；仍未在游戏内完成该成交（避免在未修复状态制造资产转移），BUG-016 保持 `OPEN`。本轮未启动服务、未改运行数据。

## hx90 交易请求朝向语义与复测边界 r139–r140（2026-12-11）

静态复核 `ServerLibrary/Models/PlayerObject.cs` 的 `TradeRequest()`：服务端不读取鼠标目标，而是取 `Functions.Move(CurrentLocation, Direction)` 的正前方格子，要求其中存在玩家且该玩家 `Direction` 正好是发起者的反方向，否则回 `TradeNeedFace`；对方已有交易或请求时还会分别回相应提示。因此仅把鼠标悬停在对方姓名牌/身体上按 `T` 不会成功，必须双方正交相邻且相向站立。

运行时用普通 QaDecA/B 在 r46 同源一次性副本进行了悬停按 `T`（r139）以及多次移动对齐尝试（r140）：客户端只收到系统 `Chat`，B 端始终没有 `TradeRequest`，未出现交易确认框或交易窗。由于无法稳定判断双方格位与朝向，本轮仅确认了服务端朝向前提，不判交易功能缺陷，M06 计数不变；后续应在已知精确格子坐标的相邻站位下重试。

操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-tradereq-r139-isolation.txt`、`/tmp/qa-tradereq-r139-a-world.png`、`/tmp/qa-tradereq-r139-a.log`、`/tmp/qa-tradereq-r139-b.log`、`/tmp/qa-tradeface-r140-isolation.txt`、`/tmp/qa-tradeface-r140-a-pos2.png`、`/tmp/qa-tradeface-r140-b-pos2.png`、`/tmp/qa-tradeface-r140-a.log`、`/tmp/qa-tradeface-r140-b.log`、`/tmp/qa-tradeface-r140-server.strace`。

## hx90 相向站位交易请求与接受 r147（2026-12-11）

普通 QaDecA/B 在 r46 同源一次性副本相邻进入（A 在 `(447,411)`、B 在 `(447,410)`）。按服务端朝向前提先重排站位：B 连续上移两格到 `(447,408)`，A 上移一格到 `(447,410)`，B 下移一格到 `(447,409)` 正对 A；此时 A 面向 Up、B 面向 Down。A 按 `T` 后，B 端收到 `TradeRequest`，A 端只收到系统 `Chat`。

B 端截图定位交易确认框，点击「接受」；双方客户端均收到 `TradeOpen`，交易窗口打开。该轮首次在普通操作下完成交易请求→接受→交易窗打开，记窄 `PASS`；未进行物品/金币放入与成交，BUG-016 的改价后确认状态仍未复测，M06 计数 +1。

操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-tradefinal-r147-isolation.txt`、`/tmp/qa-tradefinal-r147-a-world.png`、`/tmp/qa-tradefinal-r147-b-request.png`、`/tmp/qa-tradefinal-r147-b-tradeopen.png`、`/tmp/qa-tradefinal-r147-a.log`、`/tmp/qa-tradefinal-r147-b.log`、`/tmp/qa-tradefinal-r147-server.strace`、`/tmp/qa-tradefinal-r147-hashes.txt`。

## hx90 非相邻交易请求拒绝 r156（2026-12-11）

普通 QaDecA/B 相邻进入后，B 先上移两格离开 A 的正前方；A 按 `T` 发起交易。B 端未收到 `TradeRequest`，A 端只收到一条系统 `Chat`，交易窗未出现。

该轮验证服务端对“正前方无玩家”的距离/站位拒绝，记窄 `EXPECTED_REJECT`；聊天 HUD 未显示可读文案，未覆盖同格、斜角与目标背向等不同朝向分支，M06 EXPECTED_REJECT 计数 +1。操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-tradefar-r156-isolation.txt`、`/tmp/qa-tradefar-r156-a.log`、`/tmp/qa-tradefar-r156-b.log`、`/tmp/qa-tradefar-r156-server.strace`、`/tmp/qa-tradefar-r156-hashes.txt`。

## hx90 交易窗取消关闭 r162（2026-12-11）

按 r147 精确相向站位使 A 发出 `TradeRequest`，B 点击「接受」后双方收到 `TradeOpen`，交易窗打开但未放入任何物品或金币。随后 B 按 `Escape`，A、B 两端均收到 `TradeClose`，交易状态结束，金币与背包未变化。

该轮补充了交易窗取消/关闭链路，记窄 `PASS`；未覆盖点击关闭按钮、对方掉线时自动关闭与交易中移动，M06 计数 +1。操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-tradeclose-r162-isolation.txt`、`/tmp/qa-tradeclose-r162-request.png`、`/tmp/qa-tradeclose-r162-after.png`、`/tmp/qa-tradeclose-r162-a.log`、`/tmp/qa-tradeclose-r162-b.log`、`/tmp/qa-tradeclose-r162-server.strace`、`/tmp/qa-tradeclose-r162-hashes.txt`。

## hx90 交易对方断线清理 r163（2026-12-11）

按相向站位使 A/B 完成 `TradeRequest`→接受→双方 `TradeOpen`，未放入任何物品或金币。随后 B 按正常流程退出客户端（返回登录并结束进程），A 端在约 2 秒内收到 `TradeClose`，交易状态结束。

该轮证明对方正常断线时交易会被关闭，记窄 `PASS`；未覆盖强制断网、交易中移动、双方同时断线与断线前已放物品的回滚，M06 计数 +1。操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-tradedc-r163-isolation.txt`、`/tmp/qa-tradedc-r163-a-after.png`、`/tmp/qa-tradedc-r163-a.log`、`/tmp/qa-tradedc-r163-b.log`、`/tmp/qa-tradedc-r163-server.strace`、`/tmp/qa-tradedc-r163-hashes.txt`。

## hx90 交易中移动拦截 r167（2026-12-11）

相向站位完成 `TradeRequest`→接受→双方 `TradeOpen` 后，A 在交易窗保持打开时按 `Left` 方向键。A 端此后没有新的 `ObjectMove`，也没有 `TradeClose`，交易窗保持打开；客户端日志在 `TradeOpen` 之后无移动相关入队。

该轮证明交易窗打开期间方向键移动被拦截，记窄 `PASS`，M06 计数 +1；未覆盖鼠标点击地面移动、交易过期中移动、强制断网和 BUG-016 成交复测。操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-trademove-r167-isolation.txt`、`/tmp/qa-trademove-r167-a-after.png`、`/tmp/qa-trademove-r167-a.log`、`/tmp/qa-trademove-r167-b.log`、`/tmp/qa-trademove-r167-server.strace`、`/tmp/qa-trademove-r167-hashes.txt`。

## hx90 交易放入物品后取消 r172（2026-12-11）

现代界面相向站位完成交易打开后，A 按 `W` 打开背包，右键首格 `Pork`，A/B 均收到 `TradeAddItem`；交易窗左侧用户格显示该物品。随后 A 两次 `Escape`（先关背包、再关交易），双方均收到 `TradeClose`。

等待周期保存后停止服务并只读：A 仍为 16 件物品、`gold=715`，`slot=0 count=1 name=Pork type=Meat` 仍在背包；B 仍为 3 件物品、金币 0。该轮证明放入物品后取消不会转移或吞掉物品，记窄 `PASS`，M06 计数 +1；金币输入框本轮点击未生效（保持 0），金币+物品组合、确认成交与 BUG-016 改价复测仍未覆盖。

操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-tradecancel-r172-isolation.txt`、`/tmp/qa-tradecancel-r172-a-added.png`、`/tmp/qa-tradecancel-r172-a-afteresc.png`、`/tmp/qa-tradecancel-r172-a.log`、`/tmp/qa-tradecancel-r172-b.log`、`/tmp/qa-tradecancel-r172-readback.txt`、`/tmp/qa-tradecancel-r172-server.strace`、`/tmp/qa-tradecancel-r172-hashes.txt`。

## hx90 交易金币输入与取消 r173（2026-12-11）

现代界面开交易后，点击交易窗左侧「金币」数值 `(500,439)` 打开数量对话框，输入 `1` 并回车；B 端收到 `TradeGoldAdded`，日志未记录报价数值。随后 A 按 `Escape`，双方收到 `TradeClose`。

周期保存后只读：A 仍 16 件物品、`Pork slot=0`、`gold=715`；B 仍 3 件、金币 0。该轮补齐金币输入框路径并证明取消后金币与物品均不变，记窄 `PASS`，M06 计数 +1；双方确认成交、金币+物品同时转移与 BUG-016 改价复测仍未覆盖。

操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-tradegold2-r173-isolation.txt`、`/tmp/qa-tradegold2-r173-trade.png`、`/tmp/qa-tradegold2-r173-amount.png`、`/tmp/qa-tradegold2-r173-a.log`、`/tmp/qa-tradegold2-r173-b.log`、`/tmp/qa-tradegold2-r173-readback.txt`、`/tmp/qa-tradegold2-r173-server.strace`、`/tmp/qa-tradegold2-r173-hashes.txt`。

## hx90 交易物品+金币同时报价后取消 r174（2026-12-11）

现代界面开交易后 A 右键 `Pork` 入左侧用户格（A 收到 `TradeAddItem`，B 收到 `TradeItemAdded`），再点金币值输入 1（服务端回 `TradeAddGold`，B 收 `TradeGoldAdded`；日志未记录报价数值）。随后两次 `Escape` 关闭背包与交易，双方收到 `TradeClose`。

周期保存后只读：A 仍为 16 件物品、`gold=715`，`Pork` 仍在背包；B 仍为 3 件物品、金币 0。本次取消后资产不变，记窄 `PASS`；点击候选确认位置后未观察到确认反馈，客户端出站包未直接记录。成交与 BUG-016 改价复测在本轮未覆盖。

操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-tradecombo-r174-isolation.txt`、`/tmp/qa-tradecombo-r174-a-items.png`、`/tmp/qa-tradecombo-r174-a-confirmed.png`、`/tmp/qa-tradecombo-r174-a.log`、`/tmp/qa-tradecombo-r174-b.log`、`/tmp/qa-tradecombo-r174-readback.txt`、`/tmp/qa-tradecombo-r174-server.strace`、`/tmp/qa-tradecombo-r174-hashes.txt`。

## hx90 确认按钮几何诊断 r175（2026-12-11）

为定位 r174 的确认点击失败，临时在 `TradeDialog.OpenTrade` 后打印窗口与按钮几何：`win=(1280,768) vp=(0,0),(1024,768) self=(298,262)/(428,244) confirm=(424,465)/(80,25) enabled=True`。按画布到窗口的 1.25 横向映射点击窗口 `(580,477)`（对应画布 `(464,477)`，落在按钮矩形内）仍未出现「等待对方确认」或确认回执，交易保持打开，随后 `Escape` 双方 `TradeClose`。

该轮只确认按钮在画布中的矩形与启用状态，未能解释点击未生效的原因（可能是输入映射、命中层级或按钮交互方式），不登记缺陷、不改变 M06 计数；诊断打印已还原并重新构建，`git diff` 为空。证据：`/tmp/qa-tradeconfirm-r175-isolation.txt`、`/tmp/qa-tradeconfirm-r175-a-conf.png`、`/tmp/qa-tradeconfirm-r175-a.log`、`/tmp/qa-tradeconfirm-r175-b.log`、`/tmp/qa-tradeconfirm-r175-server.strace`、`/tmp/qa-tradeconfirm-r175-hashes.txt`。

## hx90 双方确认成交与物品+金币转移 r178（2026-12-11）

现代界面相向站位开交易后，A 右键 `Pork` 入用户格（A 收到 `TradeAddItem`，B 收到 `TradeItemAdded`），点击金币值打开数量框并键入 `1`（服务端回 `TradeAddGold`，B 收 `TradeGoldAdded`）。随后用 `mousedown → 250ms → mouseup` 点击窗口相对坐标 `(464,477)` 后 A 收到系统 Chat；B 同样操作后交易执行：双方收到 `CurrencyChanged` 与 `TradeClose`，B 另收 `ItemsGained`。

周期保存后只读：A 金币 `715→704`、物品 16→15、`Pork` 已不在背包；B 账户金币 `0→11`，`QaDecB` 背包新增 `slot=3 Pork x1`。实际转移 11 金币；输入前后的字段内容及服务端报价数值未捕获，无法确定为何键入 1 后转移 11。该轮证明这次成交中物品和金币守恒，记窄 `PASS`，M06 计数 +1。r174/r175 与本轮的点击位置和按下时长均不同，不能确定此前失败的单一原因，也不能认定按钮要求长按。

操作前核验 CWD、loopback 监听及数据库打开路径；双端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-confirm3-r178-isolation.txt`、`/tmp/qa-confirm3-r178-amount.png`、`/tmp/qa-confirm3-r178-a.log`、`/tmp/qa-confirm3-r178-b.log`、`/tmp/qa-confirm3-r178-readback.txt`、`/tmp/qa-confirm3-r178-server.strace`、`/tmp/qa-confirm3-r178-hashes.txt`。
## hx90 异常断线清理前置未形成交易 r190（2026-12-12）

资源门连续 11 个有效每分钟样本已留存，load15 `3.81→2.24`，CPU PSI some avg10 `<0.2%`。在新的 loopback 一次性副本以普通 QaDecA/B 登录，核验 ServerCore 实际 CWD、`127.0.0.1:17000/17001` 监听及副本 `System.db`/`Users.db` 打开路径。尝试现代 `TradeRequest` 键及 HUD 交换按钮候选后，双方日志均未出现 `TradeRequest`、`TradeOpen` 或 `TradeClose`，截图仍为世界/HUD；交易未建立，故未断开任一交易方，也未改变物品/金币。

本轮记 **BLOCKED（普通 UI 输入未形成交易）**，不作为断线清理结果、不新增 PASS/BUG。服务、两客户端及 Xvfb 已停止，目标端口无监听。证据：`/tmp/zircon-trade-abort-r190.PjpKwc/resource-gate.log`、`qa-trade-abort-r190-isolation.txt`、`qa-trade-abort-r190-server.strace`、`a-godot.log`、`b-godot.log`、请求前后截图及 `evidence.sha256`。

## 2026-12-20 continuous route handoff

- No new transaction or asset transfer was run after M05. Existing real-client evidence remains authoritative: request/accept/reject/close, gold and item conservation, movement interception, and BUG-009/010 fixed verification; BUG-016 remains open for missing automatic unlock on modified offers.
- No new M06 result is claimed. Existing counts and high-risk open scope remain unchanged. Continuing to M07.
