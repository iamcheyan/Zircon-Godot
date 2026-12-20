# M10 hx90 结婚、排行、观战与外观验收记录

## 当前结果（2026-12-06）

M10 保持 `BLOCKED`。本轮仅验证 legacy 普通客户端的排行榜入口，不修改角色关系、装备、数据库或观战状态。

legacy 模式下，裸 `N` 与 HUD 菜单入口进入设置窗口；既有 `R` 入口也不是排行榜入口。尝试从当前可见设置/菜单 UI 定位排行榜项，没有产生客户端 `RankRequest` 或服务端排行榜响应，也没有 `Inspect` 包。现代模式源码中的 `MenuDialog.RankingButton` 与 `RankingDialog` 不能替代当前 legacy 实机证据。

婚姻、婚戒绑定校验、外观编辑、排行榜搜索/职业筛选、Inspect、观战、师徒均未验收；M06 前置仍未完成。未使用 GM，未修改数据库。

## 证据与边界

- ServerCore：`3822442`，QaDecA：`3823298`，仅 loopback 7000/3000。
- 截图：`/tmp/qa-r11-a-menu.png`、`/tmp/qa-r11-a-menu-n.png`、`/tmp/qa-r11-a-ranking-menu-click.png`。
- 客户端日志：`/home/tetsuya/.local/state/zircon-hx90-qa/client-A.log`；本轮未出现 `RankRequest`、`Rankings` 或 `Inspect`。
- 服务器日志：`/tmp/zircon-hx90-qa-server-20261206-r11.log`；本轮未出现排行榜请求。

## 后续用例

T-01 求婚/拒绝/接受与婚戒、T-02 外观编辑、T-03 排行榜和 Inspect、T-04 观战、T-05 师徒均待可辨认入口与前置条件后再测。
## hx90 专用隔离副本现代 UI 排行榜入口复测（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore 上，以普通 QaDecA 启动客户端并显式使用 `--zircon-ui`。服务端日志确认 `Admin: False`、`StartGame` 成功，客户端进入地图 1、位置 `(311,297)`。按当前源码普通快捷键 `R` 后，截图出现独立「排行榜」窗口，包含「全部职业」、在线筛选、等级排行列表、搜索框、「搜索」和「观察」控件及滚动条；窗口入口记窄范围 `PASS`。排行列表为空，未把空列表解释为服务端排行功能失败。

随后尝试通过正常鼠标路径在搜索框输入 `QaDecA` 并点击搜索。宿主窗口缩放/焦点使屏幕坐标无法可靠命中；截图未能确认输入文本，客户端与服务端日志均没有可归因的 `RankSearch`、`Rankings` 或 `Inspect` 事件，误点后打开了魔法窗口。故搜索、职业/在线筛选、排行数据回执和 Inspect 继续 `BLOCKED`，不判 BUG。未点击观察、婚姻、外观、师徒或其它写状态控件。

结论：M10 新增一个普通玩家「排行榜窗口快捷键入口」窄范围 `PASS`；M10 总体仍 `BLOCKED`。System.db hash 保持 `511595c3…dda865`；Users.db 结束 hash 为 `7d5778c3…5b9fa`，属于一次性隔离副本登录运行时写入，未触碰 live 数据。ServerCore/客户端和 17000/17001 已停止。

证据：`/tmp/qa-m10-ranking-before.png`、`/tmp/qa-m10-ranking-menu-key-n.png`、`/tmp/qa-m10-ranking-key-r.png`、`/tmp/qa-m10-ranking-search.png`、`client-m10-ranking-live-A.log`、`server-m10-ranking-live.log`；源码 `GodotClient/Controls/KeyBindManager.cs:127`、`GodotClient/Controls/RankingDialog.cs:99-143`。
## hx90 专用隔离副本两普通玩家排行搜索往返复核 r2（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 启动唯一 loopback ServerCore，以普通 `QaDecA` 与 `QaDecB`、两个独立 Xvfb (`:156/:157`)、独立 `XDG_DATA_HOME` 和现代 `--zircon-ui` 登录。服务端 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，`strace` 直接记录打开隔离 `Database/System.db`/`Database/Users.db`。两端均 `StartGame=Success`，位置分别约 `(316,299)` 和 `(448,408)`，均为 `Admin=False`。

两端用普通 `R` 打开排行榜。QaDecA 普通键盘输入 `QaDecB`，截图可见搜索框文字；点击“搜索”后客户端日志先记录 `RankSearch`，随后收到 276 字节 `Rankings` 包。搜索结果截图仍为空，没有 QaDecB 名称或数值。普通点击职业筛选循环“全部职业→战士→法师→道士→刺客→全部职业”，每张截图结果区仍为空并恢复初始筛选；“仅显示在线”点击没有清晰可辨的选中状态，随即切回。未点“观察”，未产生 `Inspect`。

结论：新增窄范围 `PASS 1`，仅证明普通玩家搜索输入、`RankSearch` 出站与 `Rankings` 入站往返；实际排行结果显示、QaDecB 行、职业/在线筛选结果与 Inspect 仍 `BLOCKED`。不从未解码的排行榜包或空列表判服务端/客户端 BUG。未使用 GM、协议注入或婚姻/观战写状态操作。运行后 `System.db` SHA-256 保持 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`；`Users.db` 为 `ceded47501af903f7df070da33a651598e06674d3b6bc8be9a59a99310bcce63`。两客户端、ServerCore、Xvfb 与目标端口均清理。

证据：`/tmp/qa-m10-ranking-r2-screens/a-world.png`、`b-world.png`、`a-ranking-open.png`、`b-ranking-open.png`、`a-search-typed.png`、`a-search-result.png`、`a-class-filter-open.png`、`a-class-filter-2.png`–`a-class-filter-5.png`、`a-online-filter-on.png`、`a-online-filter-restored.png`、`/tmp/qa-m10-ranking-r2-a-events.txt`、`b-events.txt`、`/tmp/qa-m10-ranking-r2-server.strace`、`server.log`、两客户端日志及 `run.txt`。
## hx90 排行榜按名搜索事件接线修复 r3–r4（2026-12-10）

复核源码确认 r2 的空结果不是服务端问题：`ServerConnection` 把 `S.RankSearch` 派发到 `RankSearchEvent`，但 `GameScene` 只订阅 `RankingsEvent`，`RankingDialog` 也只实现了 `ApplyRankings`，因此按名搜索返回的单条 `RankInfo` 在客户端被直接丢弃（r2 已记录收到 276 字节 `入队: RankSearch`）。登记 BUG-014。

修复：`RankingDialog` 新增 `ApplyRankSearch(S.RankSearch)`——命中时把服务端返回的 `RankInfo` 作为单行列表显示（服务端 `Rank` 即真实名次，`StartIndex` 忽略），未命中时清空列表；`GameScene` 增加 `TrackEvent<S.RankSearch>` 订阅并在会话结束时退订。`dotnet build GodotClient/ZirconClient.csproj` 0 errors / 6 warnings。

两轮隔离复测（`/tmp/zircon-m10-rank-r3`、`/tmp/zircon-m10-rank-r4`，普通 `QaDecA`、`--zircon-ui`、`Xvfb :233/:235`、唯一 loopback ServerCore、`strace` 记录本目录数据库）中，`R` 打开排行榜、点击搜索框后 `C.RankSearch` 出站与 `S.RankSearch` 入站均成立；r3 服务端对乱码名回 11 字节空包，客户端清空列表且无异常。正向行显示未截到：本轮 `xdotool` 在 `Xvfb` 下按键映射错乱（输入 `QaDecB` 得到 `LaOoeL`、`madebi` 等），无法形成有效搜索名，故 BUG-014 状态保持 `IN_FIX`，M10 计数不变。

边界：现代 UI 下 `Alt+Q` 退出确认未出现（排行榜关闭后误开“판매 목록”空面板），两轮均由监督器停止客户端，记退出路径边界，不判产品缺陷。`System.db` 保持 `511595c3…dda865`；一次性 `Users.db` 分别为 `bfde665a…5449553c`（r3）与 `3aa1552e…58f04150`（r4）。服务、客户端、Xvfb 与 17000/17001 均清理。

证据：`/tmp/qa-m10-rank-r3-a-open.png`、`a-typed6.png`、`a-exit4.png`、`/tmp/qa-m10-rank-r3-client-A.log`、`/tmp/qa-m10-rank-r3-hashes.txt`、`/tmp/qa-m10-rank-r4-a-open.png`、`a-typed.png`、`/tmp/qa-m10-rank-r4-client-A.log`、`/tmp/qa-m10-rank-r4-hashes.txt`；源码 `GodotClient/Controls/RankingDialog.cs:57`、`GodotClient/Scripts/GameScene.cs:1499`。

## hx90 排行按名搜索结果显示复测 r35（2026-12-10）

用 `/tmp/zircon-m10-rank-r35`（`System.db` canonical、`Users.db` 取自 r27 快照）启动唯一 loopback ServerCore；普通 `QaDecA`、现代 `--zircon-ui`、`Xvfb :253`，`strace` 记录本目录数据库、仅监听 `127.0.0.1:17000/17001`。

文本注入修复：此前 `xdotool type` 在 Xvfb 上产生字符错位（`QaDecB`→`LaOoeL`）。本轮改为通过 `libXtst` 的 `XTestFakeKeyEvent` 直接发送 **US 键码**（q=24、a=38、d=40、e=26、c=54、b=56，大写加 Shift keycode 50，退格 22），输入框逐字得到 `QaDecB`，点击“搜索”（约 `(664,234)`）后服务器回包并显示结果。

结果：搜索 `QaDecA` 收到 73 字节 `S.RankSearch`，列表出现一行 `4 | Lv. 1 | QaDecA | —`；搜索 `QaDecC` 出现 `3 | Lv. 1 | QaDecC`。`RankSearchEvent` → `ApplyRankSearch` 的修复在实机生效，BUG-014 复测通过。附带观察：搜索 `QaDecB` 返回空 `RankInfo`（11/21 字节），而 B 可正常登录，怀疑其存档 `CharacterName` 与显示名存在差异，记为待数据核对现象，不判 BUG。

结论：M10 新增窄 `PASS`——“普通玩家按名搜索后，排行榜列表显示目标角色名次行（A/C 各一）”；BUG-014 更新为 `FIXED_VERIFIED`。职业/在线筛选、Inspect、婚姻、外观、观战、师徒仍未验收；现代 UI 退出确认仍未出现，客户端由监督器停止。未使用 GM、协议注入或人工改库；`System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 未变（`0695e7bf…cfccc1`）；服务、Xvfb 与端口清理。

证据：`/tmp/qa-m10-rank-r35-a-typed.png`（输入 `QaDecB`）、`/tmp/qa-m10-rank-r35-a-rowA.png`（QaDecA 行）、`/tmp/qa-m10-rank-r35-a-rowC.png`（QaDecC 行）、`/tmp/qa-m10-rank-r35-a-typedB2.png`、`/tmp/qa-m10-rank-r35-client-A.log`（`入队: RankSearch`、73 字节回包）、`/tmp/qa-m10-rank-r35-server.strace`、`/tmp/qa-m10-rank-r35-hashes.txt`；注入脚本 `/tmp/xtest_type.py`（一次性工具，未入库）。

## hx90 排行职业筛选观察 r76（2026-12-11）

使用 r63 含普通法师的保存副本，普通 QaDecA 现代界面打开排行榜，依次点击职业筛选至战士、法师，客户端收到两次 `Rankings`。截图识别战士页显示四名角色，法师页显示一条一级法师；法师身份与 r63 保存副本中的角色相符。该轮仅观察两个职业和当前副本，不外推在线过滤、其他职业或分页；截图中的小字尚未独立逐项核验，记窄观察，不增加 PASS。

操作前记录 CWD、loopback 监听与数据库打开路径；客户端退出码 0，服务及端口清理。证据：`/tmp/qa-rank-filter-r76-isolation.txt`、`/tmp/qa-rank-filter-r76-all.png`、`/tmp/qa-rank-filter-r76-warrior.png`、`/tmp/qa-rank-filter-r76-wizard.png`、`/tmp/qa-rank-filter-r76-client.log`、`/tmp/qa-rank-filter-r76-server.strace`、`/tmp/qa-rank-filter-r76-hashes.txt`。

## hx90 排行在线筛选往返 r77（2026-12-11）

使用 r63 同源一次性副本，唯一普通 QaDecA 在线并打开现代排行榜，职业选择战士。截图识别全部列表四行；点击在线筛选后客户端收到 `Rankings`，列表只显示一行及绿色状态图标，截图识别为 QaDecA（小字大小写有歧义）；再次点击恢复后收到新 `Rankings`，四行重新出现。该轮仅证明界面及列表在当前单在线角色场景的窄往返观察；未独立解码包内容或逐个核实离线角色状态，不增加 PASS。

操作前记录 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务及端口清理。证据：`/tmp/qa-rank-online-r77-isolation.txt`、`/tmp/qa-rank-online-r77-all.png`、`/tmp/qa-rank-online-r77-online.png`、`/tmp/qa-rank-online-r77-restored.png`、`/tmp/qa-rank-online-r77-client.log`、`/tmp/qa-rank-online-r77-server.strace`、`/tmp/qa-rank-online-r77-hashes.txt`。

## hx90 排行界面、筛选与观察面板 r130（2026-12-11）

普通 QaDecA 在隔离副本以现代界面登录，按 `R` 打开排行榜。窗口显示职业筛选、在线筛选、按名搜索与观察按钮；点击职业按钮后标签变为「战士」，点击在线按钮后标签变为「显示全部」，列表收到 `Rankings` 并显示 `Lv.1 QaDecA` 一行。选中该行后点击「观察」，窗口展开右侧观察面板，显示角色模型、装备格与 `Lv 1`、`FP 0`、`CP 0`、`AC 0-0`、`DC 3-6`、`MAC 0-0` 等数据。

该轮验证了排行窗口、两个筛选按钮、列表选择与观察面板的完整普通路径，记窄 `PASS`；未覆盖多页滚动、搜索联调、观战与婚姻/师徒外观分支，M10 计数 +1。

操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务与端口清理。证据：`/tmp/qa-rank-r130-isolation.txt`、`/tmp/qa-rank-r130-window.png`、`/tmp/qa-rank-r130-filters.png`、`/tmp/qa-rank-r130-inspect.png`、`/tmp/qa-rank-r130-client.log`、`/tmp/qa-rank-r130-server.strace`、`/tmp/qa-rank-r130-hashes.txt`。

## 2026-12-20 continuous route handoff

- No marriage, appearance, inspect or observer interaction was run after M09. Existing evidence remains authoritative: ranking search/filter narrow PASS and BUG-014 fixed verification; marriage, inspect, observer and mentor remain unclosed.
- No new M10 result is claimed. Continuing to M11.
