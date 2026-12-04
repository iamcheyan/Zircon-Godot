# PC 经典界面中文标签覆盖台账

状态：**进行中，未完成**。本表区分资源/源码候选、真实窗口可见证据和覆盖后实机验收。只有“覆盖后实机验收”可计入已完成数量。

## 本轮统计

| 项目 | 数量 | 口径 |
|---|---:|---|
| 基线登记的固定韩文标签实例 | 49 | 37 个常态实例、8 个行会按下态实例、4 个坐骑按下态实例。含 ChatOptions 错误背景带出的 7 个实例。 |
| 覆盖前实屏确认可见 | 34 | F600/F750/F800/F850/F900/F602 常态页面已开窗；部分 ChatOptions F750 字样被动态控件遮住。 |
| 按下态覆盖后实屏确认 | 12 | Guild F611/613/615/617/619/621/623/625 与 Horse F861/863/865/867 均以鼠标按住截图；中文可读、无可辨 Hangul，按下帧与常态有像素差异。 |
| 已覆盖并经覆盖后实屏验证 | 42 | HUD 1、设置 7、行会 17、公告 1、退出 1、坐骑 10、组队 4、交易 1。 |
| 已从经典 UI 移除 | 7 | ChatOptions 不再拉伸错误复用的 F750 设置图；经典桌面改用无文字面板，7 个无关韩文底图标签不再可达。控件位置/回调未变，Save All→F602 已复测。 |
| 已改中文、待实机验证 | 0 | 所有已注册的活动标签均有 800×600 实屏检查。 |
| 当前已知活动项未覆盖 | 0 | 已登记活动界面标签均已覆盖或不再由该背景显示；静态/运行清单仍有未知候选。 |
| 资源候选、未计入上述 49 | 4+ | 背包/修理历史使用的 F263–275 韩文帧当前由代码隐藏。2026-12-05 已对 `GameInter.Zl` 做一次全量解码（9450 帧，2485 帧有像素）并抽样韩文 OCR：低编号段 0–1199 的 439 帧中 103 帧命中、其中 24 帧 Hangul ≥3 字符；抽查含 Hangul 的 F486「게임 종료」与 F491「도움말」在客户端**无任何代码引用**，属不可达资源，不计入可见缺陷。其余命中帧（如 F344/F345/F277/F471/F651/F801/F920/F921/F1002）仍待逐帧判定可达性，故**总数仍未封闭**。 |
| 全量清单中的未核实标签 | 未知 | 尚未逐屏运行所有候选窗。资源侧已完成一次全量解码 + 低编号段 OCR 抽样（见上行），但高编号段（1200+）与命中帧的可达性判定未完成；不能声称发现总数已封闭。 |

所有屏幕矩形、按钮 hitbox、常态/悬停/按下/禁用态都需要在目标窗口实际出现时逐项测量。表内标注为“帧坐标”的数字属于 EI WIL 帧坐标，不冒充屏幕矩形。

## 术语初稿

| 韩文 | 中文候选 | 语义依据/限制 |
|---|---|---|
| 환경설정 | 设置 | F750 设置窗口标题。 |
| 배경음 / 배경음 크기조절 | 背景音乐 / 背景音乐音量 | F750 标签及音量滑条代码。 |
| 효과음 / 효과음 크기조절 | 音效 / 音效音量 | F750 标签及音量滑条代码。 |
| 주변 효과음 | 环境音效 | F750 环境音选项；当前客户端开关实现未闭合原版业务语义。 |
| 그림자 투명효과 | 阴影透明效果 | 当前 800×600 实屏读作“透明效果”；F750 帧 OCR曾读作“투영효과”，保留原帧/截图识读差异。 |
| 게임을 종료하시겠습니까? | 是否退出游戏？ | F800 的 Yes/No 退出确认语义；具体按钮路径仍须实机确认。 |
| 공지 수정 | 系统提示 | F602 现在承载网络公告与“聊天布局已保存”两类通知，并非可编辑公告表单；按当前窗口用途标译。 |
| 말타기 / 말내리기 / 말숨기기 / 말꺼내기 | 上马 / 下马 / 收起坐骑 / 召出坐骑 | F850 标签候选；四个当前按钮的 `@上马`、`@遛马`、`@收马` 分派有重复，语义需点击核实后定稿。 |
| 무게 / 스태미너 | 重量 / 耐力 | F850 属性标签；**已实屏验证（2026-12-05，`193186142b`）**：六个标签（上马/下马/收起坐骑/召出坐骑/重量/耐力）均为中文、无 Hangul。原记“动态值绑定尚未核实”不成立——`HorseDialog` 只有背景与烘焙美术、没有承载数值的控件，实屏也确认两项旁无数字，故属静态烘焙标签；与下方 HORSE-850-005/006 的“没有对应动态值控件”一致。见[F850 标签报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-05-horse-window-f850-labels-r01/README.md)。 |
| 문파 | 行会 | 行会窗口标题及成员/行会操作上下文。 |
| 생성 / 추가 / 삭제 | 创建 / 添加 / 删除 | F900 组队窗底部标签实屏识别；当前左键打开邀请输入、中键禁用、右键发送离队包，须先闭合原版语义与回调映射。 |
| 其余 F600 按钮 | 已实屏验证（2026-12-05，`02fb0c3219`） | 八个动作按钮实屏均为中文、无 Hangul：会员升级 / 踢出成员 / 盟主转让 / 邀请入会 / 行会公告 / 退出行会 / 解散行会 / 关闭行会窗；标题“行会”。注意 `GuildDialog.BuildLegacyActionButtons()` 八钮为 `Index=-1`、仅按下态有帧，且 `LegacyUiFrame.WindowResources` 只有 `ConfigDialog`，故覆盖**不经过**该遮罩表（另有绘制路径），静态推断与实屏不一致处以实屏为准。见[F600 行会按钮报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-05-guild-window-f600-buttons-r01/README.md)。 |

## 固定韩文实例登记

矩形格式为 `(x,y,w,h)`。屏幕矩形未从当前运行实例测量时明确写“待测”。

| ID | 窗口/页面/状态 | 资源或源码位置 | 原文 | 上下文释义/中文候选 | 覆盖方式 | 命中区/点击结果 | 当前证据与状态 |
|---|---|---|---|---|---|---|---|
| HUD-012-001 | 经典 HUD cap12，hover | `MainPanel.ApplyLegacyEiHudCaptions()`；F321 资源记录 | 도움말창(지원예정) | 帮助窗口（暂未开放）；cap12 在经典模式无动作 | 动态 HUD caption 文本；代码已替换 | `(664,551,40,38)` 候选；在 `(670,585)` hover 后以 `(670,585)` 单击，未打开窗口 | 800×600 覆盖后 hover/点击截图：`screenshots/pc-classic-chinese-ui/HUD-cap12-hover-800x600.png`、`HUD-cap12-click-noop-800x600.png`；已通过本实例验收 |
| GUILD-600-001 | 行会窗标题 | `GameInter.wil` F600；screen `(121,41,38,19)` 估值 | 문파 | 行会 | 局部字形遮盖后绘制中文 | 标题区；非按钮 | 覆盖后截图 `GUILD-F600-after-overlay-normal-800x600.png`：标题可读，无可辨 Hangul |
| GUILD-600-002 | 行会窗，第一行按钮 1 | F600；screen `(136,400,68,18)` 估值 | 공지 사항 | 实际动作：会员升级 | 局部字形遮盖后绘制中文 | hitbox `(136,398,80,20)`；覆盖后点击打开“会员升级”输入提示，取消退出 | 常态截图无 Hangul；pressed F611 截图 `GUILD-F600-pressed-001-800x600.png`；提示/取消路径复验 |
| GUILD-600-003 | 行会窗，第一行按钮 2 | F600；screen `(420,400,69,18)` 估值 | 공지 수정 | 字面：编辑公告；实际动作：邀请入会 | 局部字形遮盖后绘制中文 | hitbox `(411,398,80,20)`；覆盖后打开邀请提示，取消退出 | 显示按回调动作翻译；常态及 pressed F617 截图均无可辨 Hangul |
| GUILD-600-004 | 行会窗，第一行按钮 3 | F600；screen `(500,400,68,18)` 估值 | 동맹 삭제（普通态截图识读） | 字面：删除联盟；实际动作：行会公告 | 局部字形遮盖后绘制中文 | hitbox `(499,398,80,20)`；覆盖后打开公告提示，取消退出 | 普通态截图读法与 F619 pressed 源帧 `문원 삭제` 不同；两态覆盖截图均无可辨 Hangul |
| GUILD-600-005 | 行会窗，第一行按钮 4 | F600；screen `(587,400,62,18)` 估值 | 문파 해체（普通态截图识读） | 字面：解散行会；实际动作：退出行会 | 局部字形遮盖后绘制中文 | hitbox `(586,398,80,20)`；覆盖后打开离会确认，NO 取消，成员状态未改变 | F620 normal OCR `문파 해제` / F621 pressed `동맹 해제` 状态字样不一致；两态覆盖后无可辨 Hangul |
| GUILD-600-006 | 行会窗，第二行按钮 1 | F600；screen `(136,425,67,18)` 估值 | 문원 목록 | 字面：成员名单；实际动作：踢出成员 | 局部字形遮盖后绘制中文 | hitbox `(136,424,80,20)`；覆盖后打开踢出提示，取消退出 | 显示按回调动作翻译；常态截图无 Hangul，pressed F613 截图见 `GUILD-F600-pressed-002-800x600.png` |
| GUILD-600-007 | 行会窗，第二行按钮 2 | F600；screen `(223,425,68,18)` 估值 | 문파 채팅 | 字面：行会聊天；实际动作：盟主转让 | 局部字形遮盖后绘制中文 | hitbox `(223,424,80,20)`；覆盖后打开转让提示，取消退出 | 常态及 pressed F615 截图无可辨 Hangul；位置/字面回调冲突已记录 |
| GUILD-600-008 | 行会窗，第二行按钮 3 | F600；screen `(423,425,66,18)` 估值 | 직위 수정 | 字面：修改职位；实际动作：解散行会（当前不可用） | 局部字形遮盖后绘制“解散行会” | hitbox `(411,424,80,20)`；覆盖后打开服务端不支持提示，NO 取消；未执行数据操作 | 常态标签可读；pressed F623 截图无 Hangul；显示短标签以保留可读字号 |
| GUILD-600-009 | 行会窗，第二行按钮 4 | F600；screen `(500,425,68,18)` 估值 | 동맹 해제 | 字面：解除联盟；实际动作：关闭行会窗 | 局部字形遮盖后绘制中文 | hitbox `(499,424,80,20)`；覆盖后点击关闭行会窗 | 常态及 pressed F625 截图无可辨 Hangul；窗口确实关闭 |
| GUILD-600-P-001 | F600 按钮 1 pressed | GameInter F611；screen `(136,398,80,20)` | 공지 사항 | 会员升级 | 局部遮盖 pressed sprite 并绘制中文 | 与 GUILD-600-002 hitbox 相同；按住截图后在按钮外释放，避免提交 | `GUILD-F600-pressed-001-800x600.png`：中文可读、无 Hangul；pressed sprite 与常态有明显像素差异 |
| GUILD-600-P-002 | F600 按钮 2 pressed | GameInter F613；`(136,424,80,20)` | 문원 목록 | 踢出成员 | 局部遮盖 pressed sprite 并绘制中文 | 与 GUILD-600-006 hitbox 相同；输入提示已实点并取消 | `GUILD-F600-pressed-002-800x600.png`：中文可读、无 Hangul |
| GUILD-600-P-003 | F600 按钮 3 pressed | GameInter F615；`(223,424,80,20)` | 문파 채팅 | 盟主转让 | 局部遮盖 pressed sprite 并绘制中文 | 与 GUILD-600-007 hitbox 相同；输入提示已实点并取消 | `GUILD-F600-pressed-003-800x600.png`：中文可读、无 Hangul |
| GUILD-600-P-004 | F600 按钮 4 pressed | GameInter F617；`(411,398,80,20)` | 공지 수정 | 邀请入会 | 局部遮盖 pressed sprite 并绘制中文 | 与 GUILD-600-003 hitbox 相同；输入提示已实点并取消 | `GUILD-F600-pressed-004-800x600.png`：中文可读、无 Hangul |
| GUILD-600-P-005 | F600 按钮 5 pressed | GameInter F619；`(499,398,80,20)` | 문원 삭제 | 行会公告 | 局部遮盖 pressed sprite 并绘制中文 | 与 GUILD-600-004 hitbox 相同；公告输入提示已实点并取消 | `GUILD-F600-pressed-005-800x600.png`：中文可读、无 Hangul；与普通态源文有差异 |
| GUILD-600-P-006 | F600 按钮 6 pressed | GameInter F621；`(586,398,80,20)` | 동맹 해제 | 退出行会 | 局部遮盖 pressed sprite 并绘制中文 | 与 GUILD-600-005 hitbox 相同；离会确认 NO 已点选 | `GUILD-F600-pressed-006-800x600.png`：中文可读、无 Hangul |
| GUILD-600-P-007 | F600 按钮 7 pressed | GameInter F623；`(411,424,80,20)` | 직위 수정 | 解散行会（当前不可用） | 局部遮盖 pressed sprite 并绘制“解散行会” | 与 GUILD-600-008 hitbox 相同；不支持提示 NO 已点选，未执行数据操作 | `GUILD-F600-pressed-007-800x600.png`：短标签可读、无 Hangul |
| GUILD-600-P-008 | F600 按钮 8 pressed | GameInter F625；`(499,424,80,20)` | 동맹 해제 | 关闭行会窗 | 局部遮盖 pressed sprite 并绘制中文 | 与 GUILD-600-009 hitbox 相同；覆盖后实点关闭 | `GUILD-F600-pressed-008-800x600.png`：中文可读、无 Hangul；pressed sprite 与常态有明显像素差异 |
| CONFIG-750-001 | 设置窗标题 | F750；screen `(299,133,75,22)` 估值 | 환경설정 | 设置 | 局部亮金字形遮盖后绘制中文 | 设置窗标题区；根窗约 `(276,114,248,264)` | 800×600 当前构建截图 `CONFIG-F750-after-overlay-800x600.png`：7 个中文标签可读、无可辨 Hangul；1024×768 截图 `CONFIG-F750-after-overlay-1024x768.png`：7 个标签完整可读、无裁切/可辨 Hangul；仅修改字形及 1px 邻域，标签边缘仍需最终视觉复查 |
| CONFIG-750-002 | 设置窗，背景音乐开关标题 | F750；screen `(299,159,46,22)` | 배경음 | 背景音乐 | 局部遮盖后绘制中文 | ON `(424,157,32,22)` / OFF `(461,157,40,22)`；两态均实点 | 默认 ON；本地临时设置测试过 OFF/ON，最后恢复 ON |
| CONFIG-750-003 | 设置窗，第一条滑杆标签 | F750；screen `(299,189,94,21)` | 배경음 크기조절 | 背景音乐音量 | 局部遮盖后绘制中文 | slider `(310,210,180,16)`；拖至 -100 再恢复 0 | 临时 `Zircon.ini` 读回 `-100 → 0`；设置值已恢复 |
| CONFIG-750-004 | 设置窗，音效开关标题 | F750；screen `(299,231,47,23)` | 효과음 | 音效 | 局部遮盖后绘制中文 | ON `(424,230,32,22)` / OFF `(461,230,40,22)`；两态均实点 | 默认 ON；本地临时设置测试过 OFF/ON，最后恢复 ON |
| CONFIG-750-005 | 设置窗，第二条滑杆标签 | F750；screen `(299,261,94,21)` | 효과음 크기조절 | 音效音量 | 局部遮盖后绘制中文 | slider `(310,284,180,16)`；拖至 -100 再恢复 0 | 临时 `Zircon.ini` 读回 `-100 → 0`；设置值已恢复 |
| CONFIG-750-006 | 设置窗，环境音开关标题 | F750；screen `(299,306,97,22)` | 주변 효과음 | 环境音效 | 局部遮盖后绘制中文 | ON `(424,304,32,22)` / OFF `(461,304,40,22)`；两态均实点 | 初始 OFF；本地临时设置测试两态，最后恢复 OFF；实现只改视觉状态 |
| CONFIG-750-007 | 设置窗，阴影开关标题 | F750；screen `(299,334,100,22)` | 그림자 투명효과（实屏读法；原帧 OCR 曾读“투영효과”） | 阴影透明效果 | 局部遮盖后绘制中文 | ON `(424,331,32,22)` / OFF `(461,331,40,22)`；两态均实点 | 初始 ON；本地临时设置测试 OFF/ON，最后恢复 ON；无裁切 |
| CHATOPTIONS-750-001 | ChatOptions 原 F750 底图标题（基线实例；经典桌面已移除） | 原 `LegacyUiFrame(GameInter,750)` stretched 到 368×350；基线 screen `(258,220,93,14)` | 환경설정 | 与聊天选项页无关的“设置”标题 | 经典桌面不再绘制错误复用的 F750 底图；改用无文字深色面板 | 背景字无 hitbox；聊天控件位置保持不变 | 基线截图 `CHATOPTIONS-F750-before-coverage-800x600.png`；修正后 `CHATOPTIONS-after-background-fix-crop.png` 无 Hangul；Save All 仍打开 F602 |
| CHATOPTIONS-750-002 | ChatOptions 原 F750 背景音乐字样（基线实例；经典桌面已移除） | 原 F750；基线 screen `(259,240,55,13)` | 배경음 | 与本页无关的“背景音乐” | 经典桌面移除整幅错误 F750 皮肤，不另画替代标签 | 无专属热区；原聊天过滤/列表 hitbox 不变 | 修正后截图无 Hangul；不计为文字翻译，记录为背景更正 |
| CHATOPTIONS-750-003 | ChatOptions 原 F750 背景音乐音量字样（基线实例；经典桌面已移除） | 原 F750；基线 screen `(258,258,93,14)` | 배경음 크기조절（基线仅部分可见） | 与本页无关的“背景音乐音量” | 经典桌面移除错误复用底图 | 不改变列表/过滤器 hitbox | 修正后截图无 Hangul；Save All `(265,444)` 仍打开“聊天布局已保存”提示 |
| CHATOPTIONS-750-004 | ChatOptions 原 F750 音效字样（基线实例；经典桌面已移除） | 原 F750；基线 screen `(259,289,55,13)` | 효과음 | 与本页无关的“音效” | 经典桌面移除错误复用底图 | 背景字无 hitbox | 修正后 `CHATOPTIONS-after-background-fix-crop.png` 无 Hangul；中文控件可读 |
| CHATOPTIONS-750-005 | ChatOptions 原 F750 音效音量字样（基线实例；经典桌面已移除） | 原 F750；基线 screen `(258,307,93,14)` | 효과음 크기조절（基线仅部分可见） | 与本页无关的“音效音量” | 经典桌面移除错误复用底图 | 不改变列表/过滤器 hitbox | 修正后截图无 Hangul；不计为文字翻译，记录为背景更正 |
| CHATOPTIONS-750-006 | ChatOptions 原 F750 环境音字样（基线实例；经典桌面已移除） | 原 F750；基线 screen `(259,340,113,14)` | 주변 효과음 | 与本页无关的“环境音效” | 经典桌面移除错误复用底图 | 背景字无 hitbox | 修正后截图无 Hangul；开关和过滤控件可读 |
| CHATOPTIONS-750-007 | ChatOptions 原 F750 阴影字样（基线实例；经典桌面已移除） | 原 F750；基线 screen `(258,358,139,14)` | 그림자 투명효과 | 与本页无关的“阴影透明效果” | 经典桌面移除错误复用底图 | 背景字无 hitbox | 修正后截图无 Hangul；仅保留为基线资源记录 |
| EXIT-800-001 | 游戏退出确认窗，普通态 | F800；screen text `(300,242,203,21)` 估值；窗根 `(218,176)`、背景偏移 `(-74,-36)` | 게임을 종료하시겠습니까? | 是否退出游戏？ | 局部遮盖韩文与烘焙 YES/NO 后绘制“是否退出游戏？/退出/取消” | 原 YES `(386,276,44,20)`；NO `(437,276,44,20)`。覆盖后实点 NO `(459,286)` 关闭弹窗并留在游戏；YES 未点 | `EXIT-F800-after-overlay-800x600.png`：问句与按钮全中文、无可辨 Hangul；文字下保留一条窄的纹理修补带；取消后留在游戏的截图 `EXIT-F800-cancel-after-overlay-800x600.png` |
| HORSE-850-001 | 坐骑窗，按钮 1 | F850；screen label `(20,242,37,12)`；hitbox `(28,244,44,20)` | 말타기 | 上马 | 遮盖背景字并绘制中文 | 覆盖后实点 `(50,254)` 发出 `@上马`；loopback 返回 command-not-found，坐骑状态未变化 | `HORSE-F850-after-overlay-normal-800x600.png` 无 Hangul；按钮中文可读；点击结果见 `HORSE-F850-actions-after-overlay-800x600.png` |
| HORSE-850-002 | 坐骑窗，按钮 2 | F850；screen label `(67,242,47,12)`；hitbox `(74,244,60,20)` | 말내리기 | 下马 | 遮盖背景字并绘制中文 | 覆盖后实点 `(104,254)`；代码发 `@遛马`，收到命令失败反馈 | 常态/pressed 标签均无可辨 Hangul；`@遛马` 与召马按钮共用，业务重复保留为单独事项 |
| HORSE-850-003 | 坐骑窗，按钮 3 | F850；screen label `(127,242,46,12)`；hitbox `(133,244,60,20)` | 말숨기기 | 收起坐骑 | 遮盖背景字并绘制中文 | 覆盖后实点 `(163,254)` 发出 `@收马`；服务端未识别，状态未变化 | 常态/pressed 标签均无可辨 Hangul；命令支持问题不属于标签覆盖 |
| HORSE-850-004 | 坐骑窗，按钮 4 | F850；screen label `(185,242,45,12)`；hitbox `(192,244,56,20)` | 말꺼내기 | 召出坐骑 | 遮盖背景字并绘制中文 | 覆盖后实点 `(220,254)`；代码发 `@遛马`，返回命令失败 | 常态/pressed 标签均无可辨 Hangul；与下马按钮重复命令 |
| HORSE-850-005 | 坐骑窗，重量字段 | F850；screen label `(31,271,23,11)` | 무게 | 重量 | 遮盖背景字并绘制中文 | 非按钮；没有对应动态值控件 | 正常态 `HORSE-F850-after-overlay-normal-800x600.png` 无 Hangul；字段字样可读 |
| HORSE-850-006 | 坐骑窗，耐力字段 | F850；screen label `(137,271,49,11)` | 스태미너 | 耐力 | 遮盖背景字并绘制中文 | 非按钮；没有对应动态值控件 | 放大实屏读作“耐力”；正常态无 Hangul，截图见 HORSE-F850-after-overlay-normal-800x600.png |
| HORSE-850-P-001 | 上马按钮 pressed | GameInter F861；sprite-local `(1,1,42,18)` | 말타기 | 上马 | 遮盖 pressed sprite 字形并绘制中文 | 与 HORSE-850-001 hitbox 相同；按住截图、按钮外释放；像素差显示按下帧已变化 | `HORSE-F850-pressed-001-800x600.png`：屏幕位置 `(28,244,44,20)`，caption 可读、无 Hangul |
| HORSE-850-P-002 | 下马按钮 pressed | GameInter F863；sprite-local `(1,1,58,18)` | 말내리기 | 下马 | 遮盖 pressed sprite 字形并绘制中文 | 与 HORSE-850-002 hitbox 相同；按住截图、按钮外释放；像素差显示按下帧已变化 | `HORSE-F850-pressed-002-800x600.png`：caption 可读、无 Hangul |
| HORSE-850-P-003 | 收马按钮 pressed | GameInter F865；sprite-local `(1,1,58,18)` | 말숨기기 | 收起坐骑 | 遮盖 pressed sprite 字形并绘制中文 | 与 HORSE-850-003 hitbox 相同；按住截图、按钮外释放；像素差显示按下帧已变化 | `HORSE-F850-pressed-003-800x600.png`：caption 可读、无 Hangul |
| HORSE-850-P-004 | 取马按钮 pressed | GameInter F867；sprite-local `(1,1,54,18)` | 말꺼내기 | 召出坐骑 | 遮盖 pressed sprite 字形并绘制中文 | 与 HORSE-850-004 hitbox 相同；按住截图、按钮外释放；像素差显示按下帧已变化 | `HORSE-F850-pressed-004-800x600.png`：caption 可读、无 Hangul |
| GROUP-900-001 | 组队窗 F900，左侧按钮 | `GroupDialog` 背景 F900；screen hitbox `(289,320,60,20)` | 생성 | 字面：创建；实际动作：邀请 | 局部字形遮盖后绘制“邀请” | 覆盖后实点 `(319,330)` 打开组队邀请输入区，未提交请求 | `GROUP-F900-after-overlay-actions-crop.png` 无 Hangul；输入态点击结果另已实测；动态成员行含 Hangul 玩家名，不属固定标签 |
| GROUP-900-002 | 组队窗 F900，中间按钮 | F900；hitbox `(352,320,76,20)` | 추가 | 字面：添加；实际动作：移除成员 | 局部字形遮盖后绘制“移除” | 空队伍时 disabled；覆盖后实点 `(390,330)` 状态无变化 | 同一 crop 中标签明显变暗且无 Hangul；动态成员行不计入固定实例 |
| GROUP-900-003 | 组队窗 F900，右侧按钮 | F900；hitbox `(431,320,76,20)` | 삭제 | 字面：删除；实际动作：离开队伍 | 局部字形遮盖后绘制“离开队伍” | 预覆盖实点发送 `SendGroupSwitch(false)`；空队伍时无状态变化。覆盖后未重复发送离队操作 | `GROUP-F900-after-overlay-actions-crop.png` 标签中文、无 Hangul；保留原回调，不改变数据 |
| GROUP-900-004 | 组队窗 F900 权限状态行 | GameInter F900 原字约 `(44,63,60,13)`；遮罩 `(40,55,78,28)`，Gold、扩张 2/纵向 2、采样半径 8；动态状态控件 `(41,58,64,16)` | 그룹 허용 | 允许组队（状态显示 `[允许]` / `[拒绝]`） | 只遮盖 F900 烘焙字；`GroupDialog._legacyAllowLabel` 继续绘制中文状态，F920 hitbox/回调不变 | F920 root-local `(9,52,28,26)`；800×600 与 1024×768 均切换 `[拒绝]→[允许]→[拒绝]`，未发组队邀请；源字金色像素在投影位置复核为 0。截图 `GROUP-F900-after-overlay-permission-deny-800x600.png`、`GROUP-F900-after-overlay-permission-allow-800x600.png`、`GROUP-F900-after-overlay-permission-deny-1024x768.png`、`GROUP-F900-after-overlay-permission-allow-1024x768.png` |
| TRADE-1050-001 | 交易窗 F1050 确认按钮 | `TradeDialog.ApplyLegacyEiLayout()`；F1050 原文帧坐标 `(382,115,34,18)`，替换区 `(374,114,48,21)` | 교환 | 确认交易 | 局部字形遮盖后绘制中文 | 根窗 hitbox `(359,22,97,22)`；本地双客户端 loopback 请求/接受后打开窗口，未点击确认 | `TRADE-F1050-after-overlay-800x600.png`：实屏“确认交易”可读、无可辨 Hangul；按 Escape 关闭，未放入物品/金币、未确认交易 |
| NOTICE-602-001 | 公告/系统提示窗标题，F602 普通态 | F602；screen `(129,132,66,17)` 估值；窗根 `(107,110)`、背景偏移 `(-220,-2)` | 공지 수정 | 系统提示 | 局部遮盖后绘制中文 | F606 确认约 `(602,136,40,22)`；X hitbox `(655,126,28,26)`；覆盖后 X 与绿勾 `(623,147)` 均实点关闭 F602，ChatOptions 保持打开 | `NOTICE-F602-after-overlay-800x600.png`：标题“系统提示”无 Hangul；两条打开路径均保留中文动态正文；网络 `@!` 公告通过 `OnChat(S.Chat)` 路由 |

## 资源扫描发现但暂不计入可见实例

| 候选 | 资源证据 | 当前运行时路径 | 处理状态 |
|---|---|---|---|
| 背包修理/出售/储存按钮 F263–265、F270–272、F273–275：수리、판매、보관 | 逐帧解码确认 F264 就画着像素韩文“수리”；代码见 `InventoryDialog.ApplyLegacyModeArt()` | 该组帧被设为 `Index=-1`/不可见，另画中文“修理/出售/储存”文字钮 | 当前可见 UI 中未发现这些韩文；800×600 背包实开与卖出模式实屏复核仍无韩文 |
| NPC 修理按钮 F263–265：수리 | `NPCRepairPanel.ApplyLegacyEiLayout()` | 当前切换到 Interface 文字按钮“修理”，帧索引为 -1 | 当前可见 UI 中未发现这些韩文；待实机检查 NPC 修理流程 |
| 已静态审读的可达窗口底图 | GameInter F201（仅固定英文 STATUS）、F1000、F1100–1102、F705、F751、F280、F631、F51、F20–31、F900（固定 `그룹 허용`，见 GROUP-900-004）；Interface1c F0–2/F50/F80–82；F1050（`교환`，见 TRADE-1050-001） | 角色/装备、NPC 商品/对话、玩家交易、任务详情、设置滑杆、背包滚动、聊天滑杆、药带/技能栏、登录/选角 | WIL 帧像素已逐项审读；固定韩文仅为单列的 F900/F1050，F201 只有英文 STATUS，其它已审读帧未见固定 Hangul。对应运行时子状态未全部遍历，其他 EI 帧全量清单仍开放 |
| 已静态审读的按钮态候选/尚未审读 | GameInter HUD pressed F81/83/85/91/93/95/97/101/103/105/109/111/113/115/159；聊天 F361/363/365/367/369/371；MagicDialog F410–465；Notice F607；NPC goods F1011/F1013；Interface1c 登录/选角 F0–2/F11–17/F50–58/F80–82/F85–98 | HUD、聊天频道、技能书页签、F602 勾选、NPC 商品、登录及角色创建 | 已解码并视读所列静态帧，未见 Hangul；Interface1c F2 有英文 ID/PASSWORD，F11–17 与 F51–58 是中文按钮字样，F85–98 为无文字图标；F109 有“?”，MagicDialog F421–431 有 F2–F12 英文按键标记；F101/F111 黄色图形与 F456/F457 徽记无可读文字但装饰含义不确定。登录/选角错误及按下态仍未实屏遍历，不计入 49 |
| 已知隐藏或不可达的帧引用 | GameInter F1014–1017、F169、F921、F722/F724、F52–55、F610/612/614/616/618/622/624；GameStore F4830 等 | 仓库翻页、角色视图、组队权限、任务条、NPC 滚动、行会尺寸辅助、商城 | 代码将控件隐藏/透明，或商城入口因功能禁用不会打开；无当前可见 Hangul 实例，仍保留为可达性边界记录 |
| 任务背景 F700：QUESTS / DONE QUESTS | F700 原帧视觉候选 | 纯英文固定文字，不是 Hangul | 不计入韩文实例；中文化范围待评估 |
| 本轮追加静态复查（代码引用但此前未逐帧视读） | GameInter F60/61/62/63/67/68（HUD 装饰小圆盘与链饰，其上极小的浮雕字在 5× 放大后仍不可辨；这些控件在全部 800×600 HUD 实屏截图中均可见且未见 Hangul）、F160–162/250/280/354/358/360/364/400/410/412/440/441/464/606/831/950/960/1001/1014/1016 | HUD、聊天链饰、MagicDialog 页签与箭头、F602 勾选、注销确认、仓库窗 | 25 个可解码帧逐一视读：除单列的 F264 外未见可辨 Hangul；F950 为空框（文字由代码绘制），F1001 顶部只有石纹无烤字，F400/F410/F412/F440/F441/F464 为书本与箭头图形，F606/F1014 为勾选/箭头图标 |
| 追加静态帧 F264：수리 | GameInter F264（64×20），Hover/Pressed 用 F265 | 经典背包右下模式动作钮；`ApplyLegacyModeArt` 已改用 Interface 文字钮并隐藏该帧 | 代码隐藏，不计入当前活动实例；若将来恢复该美术必须同时中文化 |

## 可达界面候选矩阵（静态入口；尚非运行遍历清单）
| 界面/子窗 | 经典入口或父子路径 | 关键页面/数据状态 | 含文字控件/动作候选 | 实测状态/证据 |
|---|---|---|---|---|
| 登录、注册、改密 | `LoginScene` 登录按钮及对话框工厂 | 登录状态/错误提示、注册、改密、退出 | 输入框、确认/取消、错误提示 | 800×600 中文经典登录现显示“账号/密码”；英文模式保留 `ID/PASSWORD`。r01发现 `LoginScene.tscn` 含场景默认填充值，未提交登录，初始截图已删除；场景默认值已在 `b1303f20` 清空。全新 XDG 会话字段为空；隔离 loopback 回包后仍留登录页、按钮恢复，`BadEMail` 显示“邮箱格式错误”。中文 11 个 `LoginResult` 全部本地化，英语/日语保留枚举回退（`8b0214d8`）。错误密码、连接拒绝提示为中文；忘记/重置密码、激活/重发、排行入口在经典 PC 布局中隐藏。 |
| 选角、建角、删角、开始响应 | `SelectScene` | 空账号、角色详情、三职业/两性别说明、删除确认、开始结果/断线错误 | 创建/删除/结果通知/返回 | 800×600 实测选角、三职业/两性别说明与 X 取消，均为中文；一次性 Users.db 角色数 `1→2→1`：创建 UiAuditTemp 成功，删角 NO 保留，YES 删除成功。本轮用不存在邮箱登录，隔离服的单机模式自动建号并自动建角，因同名已存在返回 `AlreadyExists`，建角页弹出“此角色名已经存在。”并保留职业说明，全程中文、无 Hangul（`CREATE-name-exists-800x600.png`）。源码确认 Start 按钮直接发送 `SendStartGame`；成功响应后会出现 GameInter F0 单按钮通知，没有预发送确认/NO。StartGame 成功后的 `Welcome` 公告已在真实经典客户端实屏验收，显示“欢迎来到传奇3，请开启您的游戏之旅吧！”，无英文或 Hangul；[欢迎提示报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-startgame-welcome-localization/README.md)。选角页断线实屏显示“与服务器的连接被断开。”与“连接已断开”，并禁用开始/创建/删除控件；[断线提示报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-selectscene-disconnect-localization/README.md)。`AllowStartGame=False` 后收到 `StartGameResult.Disabled`，实屏显示“无法开始游戏。”，确认后仍留在选角页；[StartGame 禁用提示报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-startgame-disabled-localization/README.md)。客户端 SHA `ca57a38275cf6b94bbdf1892ee10329b12abe2f9`，服务端 SHA `442b1ee65011f996019d4bc31d09b41403c3951e`。本轮 Delayed 冷却实屏 PASS：首次 StartGame Success 后关闭客户端，在隔离冷却期内重登；客户端收到 `Result=Delayed`，选角页显示“冷却中, 3秒后重试...”，自动重试仍留选角页；[Delayed 实屏报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-startgame-delayed-localization-r01/README.md)。本轮测试源码 SHA `4b5da94844f6186b233a6a3a61cd1f140a323467`。补记：经典选角页的“开始游戏”需先点选角色槽才启用（`ApplyLegacySlotSelection` 里 `_skinStart.Enabled = has`），未选中时点击不发 `SendStartGame`，这是复测时明确的可操作事实。 |
| ↳ StartGame 其它失败码 | `SelectScene.ShowStartGameResult()` 的非 Success/Delayed 分支 | `Deleted`、`UnableToSpawn`、`NotFound` | EI 失败提示 | 三种结果均落 `LegacyEiText.CannotStartGame`（“无法开始游戏。”），与已实屏的 `Disabled` 共用同一句中文，源码无按结果码分支的文案差异。**可达性已按源码判定**：`SEnvir.StartGame` 的 `Deleted` 要求 `character.Deleted`，而 `AccountInfo.GetSelectInfo()` 用 `if (character.Deleted) continue;` 过滤已删角色，正常会话拿不到该索引；`NotFound` 要求 `Character.Index` 在整个账号角色列表中不存在，同样只能在客户端持有过期索引时出现；`UnableToSpawn` 只在 `SetBindPoint()` 失败且比奇城兜底也失败时产出（`PlayerObject.StartGame` 三处），正常库有两层兜底。因此三者都是异常/竞态路径，单会话无法自然构造。未用伪造包或改写库去强凑，三种结果码保持“未逐项注入”。 |
| ↳ 建角两角色上限提示 | `SelectScene` F51 创建角色；账号已有 2 个角色 | 两角色时出现 EI 单按钮提示 | 创建按钮、确认返回 | 800×600 实屏显示“您可以为每个单独的帐号建立两个角色。”；确认后仍在选角页，未出现第三个建角表单，客户端未发第三个 `NewCharacter`；停服读回 `CharacterInfo=2`。见[两角色上限报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-character-limit-two-localization-r01/README.md)；测试源码 SHA `9238761ae536cd8a7612f9da1579aed63c70c7d7`。 |
| ↳ 建角非法角色名提示 | `SelectScene` 提交 `BadCharacterName` | 1 个合法角色，非法名请求被拒 | EI 单按钮错误提示/确认返回 | 800×600 实屏收到 `NewCharacterResult.BadCharacterName` 并显示“此角色名不正确。”；确认后仍在建角页，临时库仍为 1 个角色。见[非法角色名报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-character-name-invalid-localization-r01/README.md)；测试源码 SHA `857440a8d1cb54c73c1b31be2aded60d25f5ef68`。 |
| HUD、聊天条、快捷栏 | `GameScene.CreateHud()`、主面板按钮、键位路由 | 悬停提示、按下、启用/禁用、聊天历史/选项、快捷栏显示 | HUD 16 个入口、文本输入、频道、技能槽 | cap12 韩文见实例 HUD-012-001，已覆盖；MainPanel 16 个按钮在原 hitbox 内逐一 mouse-down 截图、按钮外释放，按下帧无 Hangul，且未触发回调（总览见 `HUD-buttons-pressed-contact.png`）。悬停提示经源码核查全部来自 `Lang.MainPanel*ButtonHint`（中文资源，键位名动态拼接）与两处中文字面量“战斗力/贡献”，没有烤在帧里的固定文字；HUD 装饰帧 F63/F67/F68 已在静态复查中视读。**disabled 组合已按源码定性**（`GameStoreEnabled`、`ConsignmentEnabled`、`DungeonEnabled`、`CompanionEnabled` 全为 `false` 且是编译期常量）：`CashShopButton.Visible` 取 `LegacyHud` 与 `GameStoreEnabled` 的逻辑或，经典 HUD 下可见但点击走 `ToggleCharacterWindow`；`OpenGameStoreDialog()`、`OpenConsignmentDialog()`、`OpenCompanionDialog()` 首行 `if (!XxxEnabled) return;`，启用时是静默 no-op 而非置灰；副本入口 `if (DungeonEnabled)` 直接跳过；宠物模式标签由 `SetPetModeEnabled(CompanionEnabled)` 改成 `Visible=false` 隐藏。这些入口按下不打开任何窗口、不产生英文/Hangul 文本，因此“disabled 态可读性”无新增可见字符串；其禁用态外观（置灰与否）仍是未实点的视觉细节，已在下方保留。聊天频道仍未逐一实点 |
| 聊天记录与聊天选项 | HUD cap9 / Ctrl+O / ChatOptions Save All | 频道标签、过滤列表、添加/删除/重置/保存；保存触发公告提示 | 输入、筛选、页签、保存/重载/取消 | 经典桌面 ChatOptions 不再绘制错误复用的 F750 设置图；7 个基线 Hangul 标签因此不再可达，改为无文字深色面板。修正后窗口裁剪截图无 Hangul、控件未移动；Save All `(265,444)` 仍打开 F602 并显示“聊天布局已保存”。R 可打开 LegacyChatDialog；六个频道图标源码绑定中文 hover tooltip、静态帧无 Hangul；鼠标按下对比显示 F366/367 与 F368/369 为金态，其余四对无可辨变化，按钮外释放后输入仍空、未发消息。非经典桌面 1024×768 的 ChatOptions/ConfigDialog 显示现代窗口、无 F750 覆盖；`--legacy-ui --handheld` 下 Config F750 保留原始韩文底图且未叠加中文，符合模式门控。 |
| 背包、角色、改点、仓库、腰带 | `CreateHud()`、物品格菜单、快捷键、NPC 服务 | 空/满列表、4 模式、装备/属性、存取/翻页、确认框 | 格子、页签/模式、拖放、关闭、确认 | 800×600 实开普通背包和角色窗，未见固定 Hangul；F201 运行时属性行“LEVEL/HP/MP”已覆盖成“等级/生命/魔法”，英文语言保留原标签，见 `CHARACTER-F201-level-health-mana-zh-crop.png`。InventoryDialog 将历史韩文 F263–275 设为隐藏帧，NPC 模式改用中文修理/出售/储存按钮。2026-12-05 仓库翻页 BLOCKED：临时库里以 13 件不同物品和 CharPosSetter 定位到 NPC #24，普通会话可打开中文菜单，但整轮只有一次 `[NPCLegacy] button id=1` 日志、F1001 未出现；后续点击很可能未命中 `[寄存:1]` 锚点热区，客户端命中与服务端推进本轮无法区分。未伪造包或 GM 发页，分页仍记为未验，见[仓库分页阻塞报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-05-storage-dialog-pagination-localization-r01/README.md)。另修一处 i18n 缺陷（`6c2d5157`）：`InventoryDialog.TrySelectForSale` 的两处出售拒绝提示原本是**硬编码中文**（`无法出售 X, 该物品不可出售。`、`无法在 X 这里进行售卖。`），英文/日文客户端也会显示中文；且后者把物品名当成了地点。现改为 `Lang.UnableToSellHereCannotSold`（无法出售 {0}，它不能被出售。）与 `Lang.UnableToSellHere`（无法在 {0} 这里进行售卖.），随语言切换。背包服务模式其余态仍未逐态实点。CurrencyDialog 的 Ctrl+C 在 LegacyUi 下被 C 键交易请求分支截获，未发现经典 HUD 入口；现代 `--zircon-ui` 下 Ctrl+C 实开“货币”窗，分类为 English、无 Hangul，见 CURRENCY-modern-boundary-1024x768.png |
| 设置、帮助、退出/注销 | HUD Menu / cap12 / Alt+Q / Alt+X | F750 选项、F800/F950 两种确认 | 四个开关、两滑条、退出/返回、确认/取消 | Config F750 七标签在 800×600 和 1024×768 均可读、无可辨 Hangul 或裁切；两态开关与滑条已实点。F800 问句及按钮均中文、无可辨 Hangul，NO 取消后仍留在游戏；1024×768 也完整显示同一问句与按钮，取消后客户端仍在游戏；800×600 问句下有窄纹理修补带。F950 原烤 YES/NO 已覆盖为“是/否”，800×600 删除确认实屏可读，点击“否”保留角色且未发删除包 |
| 技能书、技能栏、任务/追踪/奖励 | HUD cap2/cap8、B/Ctrl+E、任务入口、NPC 任务流 | 学派/空列表/有内容、追踪器、任务详情和奖励 | 页签、技能格、奖励选择、取消 | 800×600 实开 MagicDialog 与 QuestDialog 空状态，未见 Hangul；F700 原烤英文页签已遮盖并改为“任务/已完成任务”，实屏复核无可读英文残字（`QUEST-F700-after-chinese-overlay-800x600.png`）。源码/帧审读确认 F410–465 无 Hangul，F421–431 只含 F2–F12 英文快捷键字样。隔离 loopback 用 `@level 50` 与 `@giveSkills TestHero` 填充技能，八个经典学派逐项切换，固定标题“魔法”、页码无 Hangul；Dark 学派第 2 页显示 2 行，上一页返回 6 行，未施放技能。QuestDialog 有内容/奖励分支仍待查 |
| 行会、行会成员、公告、组队、LFG | HUD Ctrl+F / Ctrl+G、邀请包、行会/组队响应 | 无行会/成员、会长/普通成员、公告、邀请、滚动、权限 | 邀请/升职/踢出/转让/离开/公告/关闭 | F600 九个常态与八个 pressed 标签已覆盖并实屏验收；八个 hitbox 覆盖后均打开预期提示/确认/关闭，取消路径无数据提交。1024×768 截图中标题和八个标签仍完整可读、无 Hangul；滚动条压住“退出行会”按钮边缘但未遮字。F900 三标签为“邀请/移除/离开队伍”，禁用态移除保持变暗，邀请输入路径可达；动态成员行出现韩文名字，属于变量数据，不计固定标签 |
| 通讯、好友、邮件、屏蔽 | 逗号打开 `CommunicationDialog`，点击页签切换 | 好友、收件箱、写邮件、阅读、删除 | 标签页、发送/领取/删除/确认 | 1024×768 已实测好友、收件箱、写邮件、屏蔽页；本轮 800×600 复核好友空态与收件箱空态，全部中文无 Hangul。为填充正文态，仅在隔离服内用 `C.MailSend` 由 TradePeer 发给 TestHero 一封游戏内邮件（主题/正文均显示“隔离服邮件正文验证，无附件。”，Gold=0、无附件）；代码路径写入 `MailInfo` 并发 `S.MailNew`，不调用 SMTP。TestHero 收到 `MailNew`，阅读页显示发件人 TradePeer、主题/正文与金币 0；点击“删除邮件”后客户端收到 `MailDelete`，收件箱恢复空态（`COMM-mail-read-detail-800x600.png`、`COMM-mail-deleted-empty-800x600.png`）。普通 TestHero 以自己为收件人提交 0 金、无附件表单，服务端回“你不能给自己发邮件”；客户端收到 `MailSend`/`ItemsChanged`、无 `MailNew`，表单仍开且未创建邮件记录（`COMM-mail-self-send-error-800x600.png`）。另输入单字符 `A`（角色名最小长度 3），按钮呈灰暗禁用态；点击无动作、客户端日志无 `MailSend`（`COMM-mail-invalid-recipient-disabled-800x600.png`）。源码路径只处理游戏内 `MailInfo`，不调用 SMTP；未发送外部邮件。有效但不存在的收件人提示已在中文与英文客户端实屏验收；客户端握手现按所选语言向服务器发送语言包。附件安全区拒绝分支因经典 UI 不可达而 SKIPPED，详情见下行 r02 报告。 |
| ↳ 邮件错误提示与附件安全区 | CommunicationDialog → 写邮件 → 不存在的收件人 | `NoSuchMailPeer`；金币 0；无附件 | `MailNotFound` 与 `MailSendSafeZone` | 中文与英文 loopback 实屏 PASS：`NoSuchMailPeer不存在` / `NoSuchMailPeer does not exist.`。`ServerConnection.Process(G.GoodVersion)` 现在发送客户端所选语言；两次请求均无附件、金币 0。停服后 MirDB 回读 `MailInfo=0`。附件安全区 SKIPPED：UI 在安全区外拒绝背包附件，不伪造包。 | [r02 双语报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-mail-notfound-error-localization-r02/README.md)，客户端源码 SHA `ca57a38275cf6b94bbdf1892ee10329b12abe2f9`，服务端源码 SHA `442b1ee65011f996019d4bc31d09b41403c3951e`。 |
| NPC 对话、商店、修理、存储、任务、socket/精炼 | NPC 点击 → `NPCDialog` → 页面/服务面板 | 页面切换、物品列表、金额、确认/失败/取消 | 所有 NPC 文字选项、商品/修理/存取/插槽 | 本轮以隔离服主密码登录取得 TempAdmin（`[Account Logon] Admin: True`，仅内存标记），用 `@move` 逐个走到服务 NPC。六面神石入口/传送选项为中文；#62 啊宋“出售材料”页与 #214 医神“出售药品”页为中文，未选物品/出售；药房今日任务页显示“今天没事情可拜托你了”。#60 铁汉“修理武器”页实开 `NPCRepairPanel`：标题“修理物品”、“维修费用: 0”、背包/装备/仓库/行会仓库、特殊修理、使用行会资金、修理，均中文无 Hangul（`NPC-repair-panel-800x600.png`），未提交修理。#147 赵老头“查看物品”实开 F1001 仓库窗：标题“仓库”与页码，翻页/确认/关闭为图标，无 Hangul（`STORAGE-F1001-800x600.png`），未取放物品。#157 智善当日无任务，仅“结束”（`NPC-quest-empty-zhishan-800x600.png`）。该隔离库没有任何提供镶嵌/打孔/精炼或灵兽管理的服务页 NPC，socket/refine 与伙伴存储面板因此不可达，未计入已验。#60 铁汉“购买武器”第二次点击后实开 F1000 商品面板（木剑 50/匕首 100/青铜剑 500/乌木剑 1,000/短剑 1,000），标题与价格均中文，未下单；药房“购买药品”两次点击均停在原菜单，未进入商品页，原因未查明，仍记为未验。修理历史 Hangul 帧在 legacy 代码中隐藏 |
| ↳ 普通玩家 NPC 出售实测 | 一次性普通账号（服务端 `Admin: False`）→ #60 铁汉 → 出售武器 | 木剑×1（`Wood Sword`，售价 25） | 经典 800×600 背包首格右键选中后点“出售” | **PASS（复测）**。首次打开出售模式显示真实余额 5,000；实屏提示“你出售1件商品获得25金币”，面板余额为 5,025。服务端停止后从隔离 `Users.db` 读回木剑 `1 → 0`、金币 `5,000 → 5,025`，Gold `CurrencyGain` 记录累计 `25 → 50`（本次差额 25）；客户端收到 `ItemsChanged`、`CurrencyChanged` 并播放 `GoldGained`。不以打开面板计成功。  **r03（2026-12-05，当前 HEAD `0277c599`）复跑为 BLOCKED**：隔离环境普通账号 `Admin: False` 建角成功后，停服写入 NPC 邻格的位置在登录时被 `PlayerObject.StartGame` 的 `Map map = SEnvir.GetMap(CurrentMap.Info.ReconnectMap); if (map != null && !InSafeZone) Teleport(map, map.GetRandomLocation());` 覆盖（实测写 `(450,412)`、`(402,357)`，读回 `(459,398)`、`(459,388)`、`(454,406)`）；出生点到商店 NPC 之间地形不可通过（在 `(446,486)` 连续 4.5–6 秒按住方向键坐标不变），普通账号无 `@move` 兜底。未打开出售面板、无物品/金币变化，按目标要求记 BLOCKED，见[出售 r03 报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/npc-shops/2026-12-05-ordinary-sale-r03/README.md)。三条绕行路径已按数据层全部排除："换到商店位于安全区的城镇"不可行——把全部安全区（含 `BitRegion` 位图区，地图宽高取自 `.map` 头 22–25 字节）展开比对 294 个 NPC，全库仅 `map 7` 的 `#279 六面神石 @(51,222)` 在安全区内且无商店类型；"合法 `BindPoint` 落在 NPC 邻格"不可行——`SEnvir.EnsureSafeZoneBindPoints()` 只从 `BindRegion.PointList` 取值；"安全区外登录保留坐标"不可行——登录即被 `ReconnectMap` 传送。故本项在现有测试前置下不可测，需改变前置（预置商店邻格的持久位置）才可复测，见[r03 报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/npc-shops/2026-12-05-ordinary-sale-r03/README.md)。 |
| ↳ NPC 修理面板截图 | 铁汉 → 修理武器 | 800×600 | [实屏证据](../screenshots/pc-classic-chinese-ui/NPC-repair-panel-800x600.png) |
| ↳ 仓库窗截图 | 赵老头 → 查看物品 | 800×600 | [实屏证据](../screenshots/pc-classic-chinese-ui/STORAGE-F1001-800x600.png) |
| ↳ 任务 NPC 截图 | 智善 | 800×600 | [实屏证据](../screenshots/pc-classic-chinese-ui/NPC-quest-empty-zhishan-800x600.png) |
| 交易、摆摊/寄售、商城、市场历史 | 快捷键/物品格/功能入口 | 数量选择、价格、确认、成功/拒绝/空列表 | 买卖/赠送/下架/领取 | F1050 双客户端 loopback 请求/接受已实开；交易双方标签“用户/角色名/确认交易”为中文。点击 TestHero 金币 0 打开 `ItemAmountDialog`：“选择数量/确定”，输入为空、无 Hangul；Escape 取消后两侧金币仍为 0、物品栏为空（`TRADE-gold-amount-empty-800x600.png`）。另实点 TradePeer 的“拒绝交易”后请求框关闭，未进入交易窗、未交换物品/金币（`TRADE-request-rejectable-800x600.png`、`TRADE-reject-closed-800x600.png`）；TradePeer AllowTrade 已恢复关闭。源码中 `TradeDialog.ShowRequest` 只创建允许/拒绝按钮，Escape 发送拒绝；`PlayerObject.TradeRequest()` 设置待请求后没有计时器或超时清理路径，因此自动超时不是当前实现可达状态。本轮 2026-12-04 双普通客户端 loopback 实屏 PASS：TradeOne 从经典交易入口请求，TradeTwo 收到请求并接受，双方打开空交易窗，中文标题/双方栏/金币/确认标签可读；未放物品、未输入金币、未确认。停服 MirDB 与交易前备份均为 2 账号、2 角色、6 个 UserItem、每角色 3 件、金币 0、邮件 0。TradeTwo.AllowTrade=True、TradeOne=False；服务端只检查接收方权限，请求仍成功。[双人交易实屏报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-trade-empty-state-localization-r01/README.md)。物品报价/取消实屏因 6 件初始物品全部 `Bound=true` 而 BLOCKED；未发 `TradeAddItem`、未使用 GM，详情见[物品报价阻塞报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-trade-item-offer-cancel-localization-r01/README.md)。商城/外部支付入口保持阻断 |
| 地图、小地图、状态、buff、坐骑、伙伴 | HUD/keybind/服务器事件 | 地图尺寸、状态值、buff 空/满、骑乘状态/伙伴存储 | 切换、关闭、召出/收起、信息标签 | F850 六个常态与四个 pressed 标签覆盖后实屏无 Hangul；四个原 hitbox 均点到，loopback 返回三种 command-not-found、坐骑未变；1024×768 六个标签可读且无裁切，本次只开窗未点动作；其它窗口状态未验 |
| 大地图与小地图 | `Tab` 开关大地图，返回 HUD；`V` 经典显隐；经典小地图右上尺寸按钮 | 沙漠土城地图与坐标、128×128 与 256×256 surface | 回到中心、关闭地图、尺寸切换 | 800×600 实测开关大地图，“回到中心”可读，地图名是动态数据，大小地图均无固定韩文。经典小地图是程序绘制的表面加 1px 灰边框，无烘焙文字：128 态贴右上 (672,0)、边框列 x=671/799、底边 y=127（`MINIMAP-128-800x600.png`）；`V` 已实测显隐。右上尺寸按钮点击后客户端日志为 `toggle size=(256, 256) loc=(544, 0) area=(0, 0), (256, 256) panel=(256, 256)`，实屏表面扩到 256×256 且仍贴右边缘（`MINIMAP-256-800x600.png`），无文字/Hangul。旧复位原因是 `LayoutChanged → LayoutHud → ApplyLegacyEiLayout` 曾强制回 128，现保留 `IsLarge` 并按真实宽度定位。本轮在武器商地图用 V 显示小地图后连续按 B，表面仍为 128×128，日志无 `toggle size`；B 键动作未通过实测，截图 `MINIMAP-B-key-no-size-change-800x600.png`。T 在经典模式仍被 `TradeRequest` 绑定提前消费；商城/外部支付入口保持阻断 |
| ↳ 大地图截图 | `Tab` | 800×600 | 回到中心 | [实屏证据](../screenshots/pc-classic-chinese-ui/MAP-bigmap-800x600.png) |
| 钓鱼、抓马、掉落/道具数量、确认类弹窗 | 游戏事件、NPC、物品格 | 成功/失败/冷却、数量 1/最大、确认/取消 | 投掷/领取/数量按钮/确认 | 尚未逐项运行；涉及持久状态只用一次性数据库 |
| 计时、幸运、过滤、包裹/礼包、地牢、排行榜 | `CreateHud()`、热键、事件/奖励路径 | 可见/隐藏、空/有条目、滚动、奖励确认 | 开关、页签、奖励/退出 | 构造不代表在经典配置中可达，待逐路核实 |
| 所有动态子对话框 | `WindowManager.Open()` 的控件回调及服务事件 | `ConfirmDialog`、`ItemAmountDialog`、改名/邀请/精炼/奖励等 | 每类确认/取消/失败路径 | 800×600 背包内 `Shift`+左键可堆叠物品（太阳水 50 个）实开 `ItemAmountDialog`：标题“选择数量”、按钮“确认”、数量 1，无 Hangul（`ITEMAMOUNT-split-800x600.png`）；按 X 取消后未拆分、物品与金币未变。物品提示 Health/Mana、Consumable 与 2 Seconds 已按中文界面改为“生命/魔法/消耗品/2秒”；普通合成消耗品 `万年雪霜`（Health +170、Mana +250）实屏提示可读，数量保持 1/750、未使用（见 `ITEM-tooltip-health-mana-chinese-crop.png`）。r01 已覆盖当前 38 个 ItemType 中文名；`UIItemTooltipLocaleAudit` 全量核对中文与英文回退，真实 System.db Weapon tooltip 预览验证“类型: 武器”。训练/宝石 r01 已核验武器与饰品等级、训练进度、可精炼状态及 SocketGem Shape 0–4（见训练/宝石报告）。动态状态 r01 已中文化并通过中英文 audit：复活就绪/倒计时、Fragment 名称、Gem Purity 五档、需求性别与 Max/Unknown、空插槽、修理/出售/存放/交易/丢弃限制、绑定与书页精炼状态、套装/部件/套装加成标题及锁定提示；英语复活倒计时精确回退为 `Revival ready in 2 Seconds`。详见[动态状态复测报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-tooltip-status-localization-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-tooltip-dynamic-status-r01/README.md)。本轮 StatDescription 属性行 r01 覆盖当前 System.db 的 54 个可见 Stat key（装备/物品行 873 条、套装行 51 条）；元素/法术分组、出售阈值、复活冷却和中英文回退均通过，宝石属性行以纯内存 FireAttack Stats fixture 验证（当前库无 SocketGem ItemInfo），详见[StatDescription 属性名报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-tooltip-stat-localization-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-tooltip-stat-names-r01/README.md)。数据库文本 r01 核验：4 个唯一非空 `ItemInfo.Description` 保持原有中文；5 个 `SetInfo.SetName` 与 16 个套装部件名通过中文映射/英文逐字回退审计（详见[数据库文本复测报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-tooltip-data-text-localization-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-tooltip-data-text-r01/README.md)）。当前 System.db 未出现的 StatDescription enum 值仍待审。同屏其余固定标签为中文（名称/类型/数量/冷却/售价/说明）；英语回退逐项通过 audit，日文 ItemType 回退由同一非中文分支处理、未实屏运行。新增 `--stay-select` 选角停留：固定标签“选择角色后点进入游戏/开始游戏/创建角色/删除角色/结束”均中文；F950 删除确认正文与“是/否”中文；点击“否”保留角色，未发 `DeleteCharacter`。截图见 `CHARACTER-select-stay-800x600.png`、`CHARACTER-delete-confirm-chinese-800x600.png`、`CHARACTER-delete-cancelled-chinese-800x600.png`。其它改名/邀请/精炼/奖励等动态框仍未穷举 |
| QuestDialog / NPC 任务列表与详情 / 追踪器 | `QuestDialog`、`NPCQuestDialogs`、`QuestTrackerDialog` | System.db 38 QuestInfo、45 条挂接 QuestTask；另有 1 条无关联空任务 | 任务名/叙述/目标/状态/区域、F700 页签、经典列表行 | 中文/英文 UI audit PASS；800×600 双窗口与追踪器截图及数据边界见[Quest 动态文本复测报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-quest-task-text-localization-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-quest-task-text-r01/README.md)；源码 SHA `f9410e5a5711b51f860b19042f27e19de9205318`。 |
| HelpDialog / 帮助正文与分页 | H / MenuDialog“帮助” | 当前 System.db 的 HelpInfo、HelpPageInfo、HelpItemInfo 均为空 | 固定标题与空态正文 | 中英文空态实屏和断言 PASS：“帮助 / 当前没有可用的帮助内容。”、`Help / No help content is currently available.`；720×401 窗口在 800×600 内无裁切。H 键绑定与菜单按钮回调经源码确认；离线预览直接打开真实控件。当前无动态帮助数据可映射，数据非空时的正文与分页仍待验；[空态审计报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-help-text-localization-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-help-dialog-empty-state/README.md)；源码 SHA `c6516ce8fc8addfa3e19903fdc091da6fff5ad5e`。 |
| QuestInfo.Rewards / QuestRewardChoiceDialog | F700 完成任务行；仅在有 `Choice=true` 奖励时打开选择窗 | 当前库 38 QuestInfo、38 条 QuestReward：38 普通、0 Choice、3 条缺少 Item 引用 | 选择窗标题/提示/物品名/数量 | 中文/英文数据审计计数一致；两个选择窗用例均 `SKIPPED`（当前库无可选奖励）。F700 详情不显示现代布局普通奖励格，不将不可见内容算作覆盖；后续库出现有效 Choice 时再验；[奖励数据边界报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-quest-reward-ui-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-quest-reward-ui-r01/README.md)；源码 SHA `5cf9b2b4abbe7e8f1c9862ca7ab43705874c34ab`。 |
| MilestoneDialog / MilestoneInfo | MilestoneEarned 提示；QuestDialog F700 第三页候选 | 当前 System.db MilestoneInfo 与关联任务均为 0 | 达成标题、Title/Description/Task、领取按钮 | 中英文库审计均为空；空窗口壳固定文案/布局 PASS（“称号达成/领取”与“Title Achieved/Claim”）。动态字段用例 SKIPPED；F700 页签无可见入口。标题已改用 Lang 资源；[空数据审计报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-milestone-ui-localization-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-milestone-empty-data-r01/README.md)；源码 SHA `269910d9d37eaadae5b16f0c308a8177c3341adc`。 |
| 药房商品面板 / NPCGoodsPanel | NPC #214 医神入口页 37331 → ButtonID 1 → BuySell 页 37332 | 13 件有效商品、0 缺失 Item；首屏 5 行 | 商品名/价格、购买图标 | 商品中英文与 13 行滚动 PASS；真实服务端入口实屏 PASS：点击黄色链接“购买”后记录 `NPCButton id=1`、收到 `NPCResponse` 并显示商品页首屏 5 行；尾缀“药品”为普通文本，不在链接命中区。未购买；无 `NPCBuy`/`NPCSell`，最终隔离库角色物品 3、金币 0、邮件 0。见[商品面板报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-npc-pharmacy-goods-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-npc-pharmacy-goods-r01/README.md)、[入口实屏报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-mail-notfound-errors-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-npc-pharmacy-entry-route-r01/README.md)；源码 SHA `c612b68a491cbf7b31c39da8942a23e322af5a08`。 |
| ↳ 药房商品列表滚动复核 | NPC #214 医神 / page 37332 / F1000 | 13 条有效商品 | DXVScrollBar 起点 0、5、8 覆盖 13 行 | 中英文逐行核对全部名称与 CostFor 价格 PASS；中文无英文残留、英文逐字回退。末页截图与首屏复测见[全表滚动报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-npc-pharmacy-scroll-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-npc-pharmacy-scroll-r01/README.md)。离线直开真实 Goods，不验证服务器菜单跳转或购买；源码 SHA `e06e3b74c03b9b8f59fdde99d868cd4a58669eeb`。 |

## 运行与环境证据

- 普通玩家出售复验（hx90，2026-12-03，基线 `95f8dbd0`）：1 级普通角色预置于沙漠土城 `(189,253)`，与 #60 铁汉 `(189,252)` 相邻。常规登录日志标记 `Admin: False`。售前状态来自隔离库快照（木剑×1、金币 5,000）；在 800×600 Godot PC 实屏打开“出售武器”，出售面板初始余额显示 5,000，右键首格木剑并点击“出售”后显示成功消息和 5,025。客户端收到 `ItemsChanged`、`CurrencyChanged` 并播放 `GoldGained`。服务端停止后 MirDB 读回 `CharacterInfo.Items`、`AccountInfo.Currencies`：木剑 `1 → 0`、金币 `5,000 → 5,025`；`CurrencyGain` 累计 `25 → 50`，本次差额 25。截图 [售前面板](../screenshots/pc-classic-chinese-ui/NPC-sale-post-fix-panel-800x600.png)、[木剑待售](../screenshots/pc-classic-chinese-ui/NPC-sale-post-fix-selected-800x600.png)、[成交后](../screenshots/pc-classic-chinese-ui/NPC-sale-post-fix-after-800x600.png)。
- 服务端 PID `3226766`，cwd `/tmp/zircon-classic-sale.LwBrTM/server`；启动后 `ss` 确认仅监听 `127.0.0.1:17262`（游戏）与 `127.0.0.1:13262`（人数），`strace openat` 确认使用该目录下的临时 `Database/System.db` 与 `Users.db` 副本。客户端 `user://` 及 XDG 配置隔离在同一临时根；地图与 EI 资源只读；Web、支付关闭，邮件指向回环。凭据不写入证据。
- 经典任务 F700 与角色 F201 固定英文标签现在分别显示“任务/已完成任务”和“状态”；800×600 实屏复核 F700 无可读英文残字、F201 无可辨 `STATUS` 残字。选择角色 F950 的固定按钮改为“是/否”，中文确认正文与按钮实屏可读。截图 `QUEST-F700-after-chinese-overlay-800x600.png`、`CHARACTER-F201-after-chinese-overlay-800x600.png`、`CHARACTER-delete-confirm-chinese-800x600.png`。
- Unicode Hangul 扫描：GodotClient C# 只有已知 HUD 字面量与资源说明注释；`ServerLibrary`、`LibraryCore`、`ServerCore` C# 文本无韩文命中。GodotClient 的 GDScript、scene/resource/project/config 与 JSON/TXT/CSV/Markdown 文本资源，以及 `ClientData` JSON/TXT/CSV 均无韩文命中。该负扫描不覆盖未解码 EI 二进制帧、服务器运行数据库或自由输入。
- 经典登录实测：使用全新 XDG 临时目录、未传账号/密码且未连服；800×600 登录页 ID/PASSWORD 为空，连接/创建账号/修改密码/结束标签中文、无 Hangul（`LOGIN-classic-800x600-empty.png`）。loopback 隔离服错误凭据显示 `登录失败: WrongPassword`；另用未监听的 `127.0.0.1:17999` 得到“无法连接服务端”。清空两个字段后各自错误仍可见，截图均不含凭据（`LOGIN-wrong-password-800x600.png`、`LOGIN-connection-refused-800x600.png`）。拒绝连接未发送登录包；未进入角色选择/游戏，也未触发外部服务。
- 已有覆盖前屏幕证据：`screenshots/pc-classic-guild-mail/02-guild-roster-after-login.png`（800×600）。图中 F600 行会窗韩文标题和 8 个按钮可见。OCR 文字框是估值，帧 OCR 个别字符仍须人工核验。
- 已在 `/tmp/zircon-pc-classic-ui.L4ul50/server` 构建并启动独立 ServerCore，TCP 与人数端口仅绑定 `127.0.0.1:17000` / `127.0.0.1:13000`。服务端使用临时 `Database/System.db`（由 worktree 客户端 System.db 复制）和 `Database/Users.db` 副本，默认备份也落在临时输出目录；地图从只读 `/home/tetsuya/mir2ei/Map` 加载。Web 服务、商城支付开关关闭；邮件主机指向 `127.0.0.1:1`，不使用外部服务。
- Godot 在 Xvfb `:108` 的完整 800×600 viewport 中运行并进入游戏；资源目录只读，`ClientSettings` 的 `user://` 实际路径隔离在 `/tmp/zircon-pc-classic-ui.L4ul50`。本轮实测 HUD cap12 hover/click、MainPanel 16 个 hitbox 的 mouse-down 状态（按钮外释放，未触发回调）、F750 四开关与两滑杆两端、F800 NO 取消、F850 四个动作 hitbox 和失败反馈、F600 八个按钮的提示/确认/关闭路径、Ctrl+O ChatOptions 与 Save All→F602。所有设置保存只写 XDG 临时文件，行会提示均取消，坐骑命令未改变状态。技能页通过 GM `@level 50`/`@giveSkills TestHero` 仅修改隔离服临时 Users.db；未施放技能、未进行交易。
- CurrencyDialog 可达性边界：`KeyBindManager` 默认将 Ctrl+C 绑定到货币窗口，但 `GameScene` 的 classic `Key.C` 分支先把裸 C 与 Ctrl+C 路由为 `C.TradeRequest`；经典 HUD 未发现其它货币入口。隔离 `--zircon-ui` 客户端中 Ctrl+C 实开 CurrencyDialog，标题“货币”、分类英文、无 Hangul，见 `CURRENCY-modern-boundary-1024x768.png`。
- 第二尺寸及模式门控实测：隔离 `Zircon.ini` 临时设置 `LegacyWindowSize=Vector2i(1024, 768)`，Xvfb `:110` 实际窗口为 1024×768；Config F750 七个中文标签完整可读，无裁切/可辨 Hangul，截图 `CONFIG-F750-after-overlay-1024x768.png`。`--zircon-ui` 的 ChatOptions 与 ConfigDialog 以现代窗口显示，无 F750 覆盖；`--legacy-ui --handheld` 的 ConfigDialog 仍显示原始韩文 F750 背景，无中文 overlay。结束后停止测试客户端并恢复临时设置。
- 实测发现旧 `GameScene.OnChat()` 收到 `S.Chat(MessageType.Announcement)` 只写聊天记录，不开 F602；已加入经典桌面 `ShowLegacyNotice` 路由。重建客户端后，隔离服 `@! PC classic UI audit` 和登录欢迎公告都真实打开 F602；正文保持动态中文。ChatOptions Save All 本地路径也能打开 F602，X 关闭只关闭公告窗。
- 最新检查（2026-12-03）：GodotClient 构建成功（6 warnings、0 errors）；独立 Xvfb 上 `UITestScene --ui-audit` 的 `UIItemTooltipLocaleAudit`、`UIItemHoverAudit`、`UIInventorySaleAudit` 均 PASS；`--character-audit` 中 `UICharacterCaptionAudit` 与布局/属性检查 PASS。800×600 普通玩家实屏确认 F700/F201/F950 标签以及运行时“等级1/生命52/52/魔法17/17”中文可读。物品悬停合成消耗品显示“万年雪霜/类型: 消耗品/数量: 1/750/生命: +170/魔法: +250/冷却: 2秒/售价: 2,500”；停服后隔离 Users.db 读回 `Admin=False`、数量 1、金币 1,000，确认未使用。固定韩文实例仍为 49 个；全量 EI 帧库存、其它 ItemType 名称、其它动态窗口与全量运行矩阵仍未闭合。
- `login_game.sh` 未运行：其流程会清理本 checkout 客户端并在工作树默认目录启动服务端，不能保证数据库副本隔离。`openbox` 与 `tesseract` 不在 PATH；Xvfb、scrot、Xdotool 均可用。外部 EI 资源全程只读。

## 界面截图索引

| 路径 | 状态 | 用途 |
|---|---|---|
| `screenshots/pc-classic-chinese-ui/F600-guild-before-coverage.png` | 覆盖前、800×600、两成员状态 | 行会标题和 8 个按钮标签；既有联机实测图 |
| `screenshots/pc-classic-chinese-ui/GUILD-F600-single-member-before-coverage-800x600.png` | 覆盖前、800×600、单成员状态 | 本轮隔离服截图；行会按钮 OCR rect 估值见实例表 |
| `screenshots/pc-classic-chinese-ui/LOGIN-classic-800x600-empty.png` | 覆盖前、经典登录页、800×600、输入为空 | 按钮中文，ID/PASSWORD 英文；保留为原始基线证据 |
| `screenshots/pc-classic-chinese-ui/LOGIN-wrong-password-800x600.png` | loopback 错误凭据拒绝页，清空用户名/密码后、800×600 | `登录失败: WrongPassword`；字段为空；未见 Hangul |
| `screenshots/pc-classic-chinese-ui/LOGIN-connection-refused-800x600.png` | loopback 端口拒绝连接页，清空用户名/密码后、800×600 | “无法连接服务端”；字段为空；未见 Hangul |
| `screenshots/pc-classic-chinese-ui/LOGIN-bad-password-status-crop.png` | 手动登录失败、800×600 状态栏裁剪 | `登录失败: BadPassword`，未见韩文。截图仅保留状态栏。 |
| `screenshots/pc-classic-chinese-ui/LOGIN-zh-empty-fields-800x600.png` | 覆盖后、中文经典登录页、800×600 | “账号/密码”中文、字段为空；无凭据 |
| `screenshots/pc-classic-chinese-ui/LOGIN-en-empty-fields-800x600.png` | 覆盖后、英文经典登录页、800×600 | `ID/PASSWORD` 英文回退、字段为空；无凭据 |
| `screenshots/pc-classic-chinese-ui/LOGIN-empty-disabled-click-800x600.png` | 中文经典登录页空字段点击“登录”后、800×600 | 断连禁用态，仍留空白登录页；连接状态下提交未验证 |
| `screenshots/pc-classic-chinese-ui/PREGAME-SELECT-800x600.png` | 选角页、800×600 | 中文角色详情与入口；未见 Hangul |
| `screenshots/pc-classic-chinese-ui/PREGAME-SELECT-FULL-800x600.png` | 选角满槽提示、800×600 | 离线双角色预览点击“创建角色”，显示中文两角色上限提示，点击勾号后返回选角。 |
| `screenshots/pc-classic-chinese-ui/PREGAME-CREATE-WARRIOR-800x600.png` | 建角页、男战士 | 中文职业/性别标题与说明；未见 Hangul |
| `screenshots/pc-classic-chinese-ui/PREGAME-CREATE-MAGE-800x600.png` | 建角页、男法师 | 中文职业说明；未见 Hangul |
| `screenshots/pc-classic-chinese-ui/PREGAME-CREATE-TAOIST-800x600.png` | 建角页、男道士 | 中文职业说明；未见 Hangul |
| `screenshots/pc-classic-chinese-ui/PREGAME-CREATE-FEMALE-TAOIST-800x600.png` | 建角页、女道士 | 切换性别后的中文标题与说明；未见 Hangul |
| `screenshots/pc-classic-chinese-ui/PREGAME-CREATE-CANCEL-800x600.png` | 建角页 X 取消返回 | 返回现有角色选角页；未提交新角色 |
| `screenshots/pc-classic-chinese-ui/PREGAME-DELETE-CONFIRM-800x600.png` | 删除确认弹窗 | 中文警告与 YES/NO 按钮；本地一次性角色 |
| `screenshots/pc-classic-chinese-ui/PREGAME-DELETE-NO-800x600.png` | 删除取消后 | UiAuditTemp 仍可选中 |
| `screenshots/pc-classic-chinese-ui/PREGAME-DELETE-SUCCESS-800x600.png` | 删除成功后 | 临时角色移除，TestHero 保留；状态消息中文 |
| `screenshots/pc-classic-chinese-ui/CONFIG-F750-before-coverage-800x600.png` | 覆盖前、800×600 | ConfigDialog F750；7 个韩文标签、初始开关/滑杆态 |
| `screenshots/pc-classic-chinese-ui/CONFIG-F750-all-off-before-coverage-800x600.png` | 覆盖前、800×600 | 四开关均 OFF；标签仍烘焙在背景帧 |
| `screenshots/pc-classic-chinese-ui/CONFIG-F750-after-overlay-800x600.png` | 覆盖后、800×600 | F750 7 个中文标签可读，无可辨 Hangul；开关/滑条可交互 |
| `screenshots/pc-classic-chinese-ui/CHATOPTIONS-F750-before-coverage-800x600.png` | 覆盖前、800×600 | ChatOptionsDialog 重用 F750；韩文底字部分被动态中文控件遮盖 |
| `screenshots/pc-classic-chinese-ui/CHATOPTIONS-after-background-fix-crop.png` | 经典桌面背景修正后、窗口裁剪 | 不再绘制无关 F750 韩文底图；中文控件清晰，Save All 与 F602 路径已复测 |
| `screenshots/pc-classic-chinese-ui/NOTICE-F602-over-CHATOPTIONS-before-coverage-800x600.png` | 覆盖前、800×600、模态叠层 | 点击“保存所有”后真实打开 F602；显示韩文标题和中文通知正文 |
| `screenshots/pc-classic-chinese-ui/NOTICE-F602-network-before-coverage-800x600.png` | 覆盖前、800×600 | 登录欢迎公告经 `OnChat(S.Chat)` 打开 F602；韩文标题、中文动态正文 |
| `screenshots/pc-classic-chinese-ui/NOTICE-F602-loopback-announcement-before-coverage-800x600.png` | 覆盖前、800×600 | TempAdmin `@!` loopback 公告；验证网络 Announcement 路由，正文按动态测试数据记录 |
| `screenshots/pc-classic-chinese-ui/EXIT-F800-before-coverage-800x600.png` | 覆盖前、800×600 | F800 韩文确认句与 YES/NO；点击 NO 的结果见 `EXIT-F800-no-cancel-after-800x600.png` |
| `screenshots/pc-classic-chinese-ui/GROUP-F900-empty-before-coverage-800x600.png` | 覆盖前、800×600、空组队列表 | F900 3 个韩文动作标签；静态标题为中文“队伍” |
| `screenshots/pc-classic-chinese-ui/GROUP-F900-remove-disabled-before-coverage-800x600.png` | 覆盖前、800×600、禁用态 | 空成员时中间按钮灰化；原始 hitbox 点击无动作 |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-before-coverage-800x600.png` | 覆盖前、800×600 | F850 四个韩文动作标签及重量/耐力标签 |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-command-failures-before-coverage-800x600.png` | 覆盖前、800×600、失败状态 | 点击坐骑动作后 command-not-found 错误；本地服务未改变坐骑状态 |
| `screenshots/pc-classic-chinese-ui/CHAT-channel-normal-pressed-pairs.png` | LegacyChatDialog 六个频道图标常态/按下态对比 | 800×600 实屏裁剪；F366/367、F368/369 显示金色按下态，其它帧无可辨变化；图标无 Hangul |
| `screenshots/pc-classic-chinese-ui/HUD-buttons-pressed-contact.png` | 经典 HUD 16 个 MainPanel 按钮按下态裁剪总览 | 源 hitbox 内 mouse-down 后截图、按钮外释放；所有候选帧无 Hangul，未触发回调 |
| `screenshots/pc-classic-chinese-ui/HUD-cap12-hover-800x600.png` | 覆盖后、hover、800×600 | “帮助窗口（暂未开放）”完整可见；主控件与提示同时入图 |
| `screenshots/pc-classic-chinese-ui/HUD-cap12-click-noop-800x600.png` | 覆盖后、单击后、800×600 | 点击后仍在游戏 HUD，未打开帮助/组队窗口 |
| `screenshots/pc-classic-chinese-ui/NOTICE-F602-after-overlay-800x600.png` | 覆盖后、800×600 | “系统提示”标题、动态欢迎消息及绿勾；标题无 Hangul，X/确认均可关闭 |
| `screenshots/pc-classic-chinese-ui/NOTICE-F602-after-overlay-1024x768.png` | 覆盖后、1024×768 | 登录公告标题“系统提示”四字完整可读 |
| `screenshots/pc-classic-chinese-ui/EXIT-F800-after-overlay-800x600.png` | 覆盖后、800×600 | “是否退出游戏？/退出/取消”；无可辨 Hangul，文字下有窄纹理修补带 |
| `screenshots/pc-classic-chinese-ui/EXIT-F800-cancel-after-overlay-800x600.png` | 覆盖后、NO 取消、800×600 | 点击取消后留在游戏 HUD |
| `screenshots/pc-classic-chinese-ui/GUILD-F600-after-overlay-normal-800x600.png` | 覆盖后、常态、800×600 | 行会标题与八个按回调语义译写的标签；无可辨 Hangul |
| `screenshots/pc-classic-chinese-ui/GUILD-F600-pressed-001-800x600.png` | 覆盖后、F611 按下态 | 会员升级；pressed 图已变化，未触发回调 |
| `screenshots/pc-classic-chinese-ui/GUILD-F600-pressed-002-800x600.png` | 覆盖后、F613 按下态 | 踢出成员；pressed 图已变化，未提交名字 |
| `screenshots/pc-classic-chinese-ui/GUILD-F600-pressed-003-800x600.png` | 覆盖后、F615 按下态 | 盟主转让；pressed 图已变化，未提交名字 |
| `screenshots/pc-classic-chinese-ui/GUILD-F600-pressed-004-800x600.png` | 覆盖后、F617 按下态 | 邀请入会；pressed 图已变化，未提交名字 |
| `screenshots/pc-classic-chinese-ui/GUILD-F600-pressed-005-800x600.png` | 覆盖后、F619 按下态 | 行会公告；pressed 图已变化，未提交正文 |
| `screenshots/pc-classic-chinese-ui/GUILD-F600-pressed-006-800x600.png` | 覆盖后、F621 按下态 | 退出行会；pressed 图已变化，未提交离会确认 |
| `screenshots/pc-classic-chinese-ui/GUILD-F600-pressed-007-800x600.png` | 覆盖后、F623 按下态 | 解散行会；pressed 图已变化，未执行不支持动作 |
| `screenshots/pc-classic-chinese-ui/GUILD-F600-pressed-008-800x600.png` | 覆盖后、F625 按下态 | 关闭行会窗；pressed 图已变化 |
| `screenshots/pc-classic-chinese-ui/GROUP-F900-after-overlay-permission-deny-800x600.png` | 覆盖后、800×600、权限拒绝态 | 动态 `[拒绝]` 可读；源 F900 金色字形投影位置残余 0 像素 |
| `screenshots/pc-classic-chinese-ui/GROUP-F900-after-overlay-permission-allow-800x600.png` | 覆盖后、800×600、权限允许态 | 动态 `[允许]` 可读；源 F900 金色字形投影位置残余 0 像素；测试后恢复拒绝 |
| `screenshots/pc-classic-chinese-ui/GROUP-F900-after-overlay-permission-deny-1024x768.png` | 覆盖后、1024×768、权限拒绝态 | 动态 `[拒绝]` 可读；源 `그룹 허용` 金色字形投影位置残余 0 像素 |
| `screenshots/pc-classic-chinese-ui/GROUP-F900-after-overlay-permission-allow-1024x768.png` | 覆盖后、1024×768、权限允许态 | 动态 `[允许]` 可读；源 F900 金色字形投影位置残余 0 像素；权限测试后恢复拒绝 |
| `screenshots/pc-classic-chinese-ui/GROUP-F900-after-overlay-actions-crop.png` | 覆盖后、三动作按钮裁剪 | 邀请/移除/离开队伍；中间禁用态变暗；裁剪避开动态 Hangul 玩家名 |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-after-overlay-normal-800x600.png` | 覆盖后、常态、800×600 | 四个坐骑动作、重量与耐力；无可辨 Hangul |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-actions-after-overlay-800x600.png` | 覆盖后、四动作点击结果 | loopback command-not-found；坐骑状态未改变 |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-pressed-001-800x600.png` | 覆盖后、F861 按下态 | 上马；pressed 图已变化，标签无 Hangul |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-pressed-002-800x600.png` | 覆盖后、F863 按下态 | 下马；pressed 图已变化，标签无 Hangul |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-pressed-003-800x600.png` | 覆盖后、F865 按下态 | 收起坐骑；pressed 图已变化，标签无 Hangul |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-pressed-004-800x600.png` | 覆盖后、F867 按下态 | 召出坐骑；pressed 图已变化，标签无 Hangul |
| `screenshots/pc-classic-chinese-ui/CURRENCY-modern-boundary-1024x768.png` | 非经典 `--zircon-ui` 模式 | Ctrl+C 打开“货币”窗口；分类为 English，未见 Hangul；经典模式下该键保留交易请求语义 |
| `screenshots/pc-classic-chinese-ui/EXIT-F800-after-overlay-1024x768.png` | 覆盖后、1024×768 | “是否退出游戏？/退出/取消”可读、无 Hangul，文本未裁切 |
| `screenshots/pc-classic-chinese-ui/EXIT-F800-cancel-after-overlay-1024x768.png` | 覆盖后、1024×768、点击取消 | 弹窗关闭且客户端仍在游戏 |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-after-overlay-1024x768.png` | 覆盖后、1024×768 legacy window | 六个中文坐骑标签可读、无 Hangul 或字形裁切；本次只打开窗口，未点动作 |
| `screenshots/pc-classic-chinese-ui/GUILD-F600-after-overlay-1024x768.png` | 覆盖后、1024×768 legacy window | 行会标题与八个中文按钮完整可读、无 Hangul；竖向滚动条压住“退出行会”按钮边缘但未遮字 |
| `screenshots/pc-classic-chinese-ui/CONFIG-F750-after-overlay-1024x768.png` | 覆盖后、1024×768 legacy window | 七个 F750 中文标签无裁切、无可辨 Hangul；对话框和控件完整位于视口内 |
| `screenshots/pc-classic-chinese-ui/MAGIC-dark-page2-800x600.png` | MagicDialog、Dark 学派第 2 页、800×600 | 隔离 `@level 50`/`@giveSkills` 数据下显示 2 行、页码 2；固定标题“魔法”，无可辨 Hangul，未施放技能 |
| `screenshots/pc-classic-chinese-ui/QUEST-empty-800x600.png` | 覆盖后、任务空列表、800×600 | F700 `QUESTS` / `DONE QUESTS` 为英文；无可见 Hangul |
| `screenshots/pc-classic-chinese-ui/TRADE-F1050-after-overlay-800x600.png` | 覆盖后、双客户端交易请求已接受、未确认交易 | F1050 “确认交易”中文可读，无可辨 Hangul；Escape 安全关闭 |
| `screenshots/pc-classic-chinese-ui/COMMUNICATION-tabs-1024x768-crops.png` | 1024×768 实屏裁剪 | 收件箱、写邮件、屏蔽页签固定文字为中文。 |
| `screenshots/pc-classic-chinese-ui/COMMUNICATION-tabs-800x600-crops.png` | 800×600 实屏裁剪 | 好友、收件箱、写邮件、屏蔽四页固定文字为简体中文。 |
| `screenshots/pc-classic-chinese-ui/COMM-mail-inbox-empty-800x600.png` | 收件箱空态、800×600 | 分类/标题/日期与领取全部/删除全部/新邮件；无 Hangul |
| `screenshots/pc-classic-chinese-ui/NPC-stone-dialog-800x600.png` | 隔离 loopback 可达 NPCDialog，关闭前、800×600 | 六面神石传送对话与“离开”中文，无可辨 Hangul；Escape 关闭，未选择传送目的地 |
| `screenshots/pc-classic-chinese-ui/NPC-material-seller-entry-800x600.png` | 隔离地图 NPC #62 入口页、800×600 | “出售材料” / “结束”，无固定 Hangul；服务端确认 NPC 为啊宋 |
| `screenshots/pc-classic-chinese-ui/NPC-material-seller-service-800x600.png` | 同 NPC 出售材料页、800×600 | “你要出售什么?” / “前一步”与 `[卖东西]` 面板；未选物品、未出售 |
| `screenshots/pc-classic-chinese-ui/NPC-pharmacy-entry-800x600.png` | 隔离 loopback 药房 NPC #214 入口、800×600 | “购买药品/出售药品/对今日的任务进行了解/结束”，无可见 Hangul |
| `screenshots/pc-classic-chinese-ui/NPC-pharmacy-sell-800x600.png` | 药房 NPC #214 出售态、800×600 | “你要出售什么药品?”与“出售”按钮；未选物品、未提交出售 |
| `screenshots/pc-classic-chinese-ui/NPC-pharmacy-empty-quest-800x600.png` | 药房 NPC #214 今日任务咨询、800×600 | “今天没事情可拜托你了” / “结束”；未接受或领取任务 |
| `screenshots/pc-classic-chinese-ui/ITEMAMOUNT-split-800x600.png` | 背包拆分数量弹窗、800×600 | “选择数量” / “确认”；无 Hangul，取消后未拆分 |
| `screenshots/pc-classic-chinese-ui/NPC-repair-panel-800x600.png` | 铁汉 → 修理武器、800×600 | “修理物品/维修费用: 0/背包/装备/仓库/行会仓库/特殊修理/使用行会资金/修理”；无 Hangul，未提交修理 |
| `screenshots/pc-classic-chinese-ui/STORAGE-F1001-800x600.png` | 赵老头 → 查看物品、F1001 仓库窗、800×600 | 标题“仓库”与页码；无 Hangul，未取放物品 |
| `screenshots/pc-classic-chinese-ui/NPC-quest-empty-zhishan-800x600.png` | 智善任务页、800×600 | 当日无任务，仅“结束”；无可辨 Hangul |
| `screenshots/pc-classic-chinese-ui/CREATE-name-exists-800x600.png` | 建角页、`AlreadyExists` 错误、800×600 | “此角色名已经存在。”与职业说明；无 Hangul |
| `screenshots/pc-classic-chinese-ui/NPC-goods-list-800x600.png` | 铁汉 → 购买武器、F1000 商品面板、800×600 | 木剑/匕首/青铜剑/乌木剑/短剑与价格均为中文；无 Hangul，未下单 |
| `screenshots/pc-classic-chinese-ui/NPC-audit-ahkang-goods-800x600.png` | NPC #13 啊康、NpcAudit BuySell 页、800×600 | 五种武器与价格中文；巡检只打开页面，未双击商品或购买；无 Hangul |
| `screenshots/pc-classic-chinese-ui/NPC-audit-ahkang-buy-sell-800x600.png` | NPC #13 啊康、`NpcAudit` 五页遍历中的 BuySell 页、800×600 | 商品名称与价格中文；未双击商品或购买；无 Hangul |
| `screenshots/pc-classic-chinese-ui/TRADE-gold-amount-empty-800x600.png` | 双客户端 F1050、金币数量输入空态、800×600 | “选择数量/确定”中文，输入为空；取消后金币仍为 0、未交易 |
| `screenshots/pc-classic-chinese-ui/TRADE-request-rejectable-800x600.png` | TradePeer 收到 TestHero 交易请求、800×600 | “允许交易/拒绝交易”中文按钮；无 Hangul |
| `screenshots/pc-classic-chinese-ui/TRADE-reject-closed-800x600.png` | 点击“拒绝交易”后、800×600 | 请求框关闭，没有交易窗或物品/金币交换 |
| `screenshots/pc-classic-chinese-ui/NPC-sale-before-800x600.png` | 原普通账号出售前、800×600 | 短剑×1，GoldLabel 100,000,000 |
| `screenshots/pc-classic-chinese-ui/NPC-sale-selected-800x600.png` | 原普通账号短剑待售、800×600 | 短剑×1，小计 543，未提交 |
| `screenshots/pc-classic-chinese-ui/NPC-sale-after-800x600.png` | 原普通账号出售后、800×600 | “你出售1件商品获得543金币”；GoldLabel 100,000,543 |
| `screenshots/pc-classic-chinese-ui/NPC-sale-empty-cell-800x600.png` | 原普通账号出售后检查物品格、800×600 | 原格无 tooltip；客户端收到 ItemsChanged/CurrencyChanged |
| `screenshots/pc-classic-chinese-ui/NPC-sale-post-fix-panel-800x600.png` | 普通玩家第二次出售、覆盖后、800×600 | 出售面板初始金币 5,000；显示木剑 |
| `screenshots/pc-classic-chinese-ui/NPC-sale-post-fix-selected-800x600.png` | 同一普通玩家、木剑待售、800×600 | 木剑×1，售价 25；未提交 |
| `screenshots/pc-classic-chinese-ui/NPC-sale-post-fix-after-800x600.png` | 同一普通玩家、成交后、800×600 | 成功提示 25 金币、余额 5,025；隔离库复核木剑已移除 |
| `screenshots/pc-classic-chinese-ui/QUEST-F700-after-chinese-overlay-800x600.png` | 经典 QuestDialog F700、覆盖后、800×600 | “任务/已完成任务”，无可读英文残字 |
| `screenshots/pc-classic-chinese-ui/CHARACTER-F201-after-chinese-overlay-800x600.png` | 经典角色面板 F201、覆盖后、800×600 | “状态”，无可辨 STATUS 残字 |
| `screenshots/pc-classic-chinese-ui/CHARACTER-F201-level-health-mana-zh-crop.png` | F201 运行时属性行，800×600 窗口裁剪 | “等级1/生命52/52/魔法17/17”可读；无可辨英文或登录凭据 |
| `screenshots/pc-classic-chinese-ui/CHARACTER-delete-confirm-chinese-800x600.png` | 选角删除确认 F950、覆盖后、800×600 | 删除正文与“是/否”均中文；不含登录凭据 |
| `screenshots/pc-classic-chinese-ui/CHARACTER-delete-cancelled-chinese-800x600.png` | 点击“否”后的选角页、覆盖后、800×600 | SaleAudit 仍显示；未发删除包 |
| `screenshots/pc-classic-chinese-ui/ITEM-tooltip-health-mana-chinese-crop.png` | 合成普通消耗品万年雪霜的经典悬停提示裁剪图 | “生命 +170/魔法 +250/类型 消耗品/冷却 2秒/数量 1/750”，物品未使用；不含凭据 |
| `screenshots/pc-classic-chinese-ui/COMM-mail-read-detail-800x600.png` | TradePeer → TestHero 隔离游戏邮件阅读页、800×600 | 正文与发件人中文、金币 0、无附件；未回复 |
| `screenshots/pc-classic-chinese-ui/COMM-mail-deleted-empty-800x600.png` | 删除临时测试信后收件箱、800×600 | 收到 MailDelete 后列表为空；无 Hangul |
| `screenshots/pc-classic-chinese-ui/COMM-mail-self-send-error-800x600.png` | TestHero 本人给本人写信、服务端自寄拦截、800×600 | “你不能给自己发邮件”；0 金、无附件；邮件记录未创建 |
| `screenshots/pc-classic-chinese-ui/COMM-mail-invalid-recipient-disabled-800x600.png` | 写邮件页收件人只有 `A`、800×600 | 角色名长度校验禁用发送；点击无动作、无 MailSend 包 |
| `screenshots/pc-classic-chinese-ui/CHARACTER-select-stay-800x600.png` | `--stay-select` 普通测试账号角色选择页、800×600 | 开始游戏/创建角色/删除角色/结束等固定标签中文；未开始游戏 |
| `screenshots/pc-classic-chinese-ui/CHARACTER-delete-confirm-800x600.png` | 角色选择页 F950 删除确认框、800×600 | 删除警告中文、YES/NO 英文；未确认 |
| `screenshots/pc-classic-chinese-ui/CHARACTER-delete-cancelled-800x600.png` | 点击 NO 后返回角色选择页、800×600 | TestHero 仍在；未发 DeleteCharacter 包 |
| `screenshots/pc-classic-chinese-ui/MINIMAP-B-key-no-size-change-800x600.png` | 经典模式显示小地图后按 B、800×600 | 仍为 128×128；未见 toggle size 日志，按键未通过 |
| `screenshots/pc-classic-chinese-ui/` | 其余覆盖后截图待补 | 只放每种页面/状态的代表截图；提交前检查不含账号、密码、日志或运行数据库 |

## 阻塞与后续

1. 已静态审读表列的可达底图、按钮态与登录/选角 Interface1c 候选，含 F1050 并完成其双客户端运行验收；完整 EI 帧库存及尚未映射的代码引用仍未全量扫描。继续只把运行中确实出现的固定文字追加到实例表；按钮态候选和动态玩家名另行核对，不把变量名计作固定标签。
2. F750 Config 与 ChatOptions 背景修正已在 800×600 实屏检查；ChatOptions 经典桌面改用无文字面板，原 F750 重复字样不再进入该窗口。Config F750 另在 1024×768 验证无裁切；非经典/handheld 代表性窗口门控已检查，完整窗口矩阵仍待核验。
3. 1024×768 已复核设置、行会、退出确认、坐骑、组队权限、登录公告与 F900 权限两态；800×600 已实测经典小地图 128/256、NPC 修理/仓库/任务页、普通玩家 NPC 出售、邮件阅读/错误态、F950 中文确认并取消。新增经典 F700/F201 固定与动态标签覆盖并实屏验收。屏幕尺寸按钮能扩到 256×256；经典模式 `B` 键在小地图可见时仍未观察到尺寸切换。交易等其它窗口第二尺寸仍待测。
4. 剩余未验：交易物品输入（未放物品/未确认交易）、有效但不存在的邮件收件人与附件错误、改名/邀请/精炼/奖励等其它动态框、登录/选角更多错误态、HUD disabled 组合。客户端 `TradeDialog.ShowRequest` 与服务端 `PlayerObject.TradeRequest()` 均无计时器/超时清理，自动超时不是当前实现的可达 UI 状态。邮件正文/阅读/删除、自寄拦截、短收件名禁用态已实测；F950 删除确认已点 NO、未发删除包。socket/精炼与灵兽管理在当前数据库无对应服务页 NPC，属数据不可达，不计入待验。CurrencyDialog 的 Ctrl+C 在经典模式被交易请求语义占用，现代窗口已实测且不计入经典可达范围；外部支付/邮件/商城副作用保持阻断。
5. 最终运行 Godot 构建、覆盖注册表检查、`git diff --check` 与交付文件白名单审阅。
6. 已按中文提交约定选择性提交并分批推送，最近一次推送后用 `git ls-remote` 核对；后续覆盖差异继续按此约定提交。
7. 长期归档按 [mir2ei-test-reports/AGENTS.md](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-pc-classic-2026-12-03/AGENTS.md) 执行：每个独立验收部分（包括 FAIL、BLOCKED、复测）都建立项目/模块/轮次目录，先计划，测后写脱敏报告并逐张审核合成截图；各部分独立提交推送，报告附 URL/SHA。并行归档用独立目录和分支，不覆盖其他任务；不得公开凭据、真实个人资料、原始日志或数据库。
- 普通玩家 NPC 出售 r02：[报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-pc-classic-2026-12-03/reports/zircon/npc-shops/2026-12-03-ordinary-weapon-sale-r02/README.md)，内容 commit `c0d465e890f6dc52fd2090b503e242f3563b1dc1`，去元数据截图 commit `dc83a4dd2a8c7daa82d543fde890f1a552a41e01`。
- F700/F201/F950 固定标签：[报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-pc-classic-2026-12-03/reports/zircon/classic-ui-chinese/2026-12-03-f700-f201-f950/README.md)，报告 commit `1a69210add62460f4db6028877ca6eb1253e05ac`，去元数据截图 commit `8bb75a567b44b85349e643a8cfddaeecdba6ad8d`。
- 物品提示 Health/Mana/Consumable/冷却复测：[报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-pc-classic-2026-12-03/reports/zircon/classic-ui-chinese/2026-12-03-item-tooltip-localization/README.md)，报告 commit `020118aef47aaaad4c454e5d5473d10873997d8d`，截图元数据清理 commit `ce0bfd4426baad2bf80387c88a0b84f2f92b4ca8`。
- F201 运行时 LEVEL/HP/MP 中文标签：[报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-pc-classic-2026-12-03/reports/zircon/classic-ui-chinese/2026-12-03-f201-dynamic-labels/README.md)，report/archive branch commit `7a1112c4f9cea2b1d32768dcea5bff3c638202af`。该归档分支 HEAD 为此 SHA。
- 登录页账号密码字段：[报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-pc-classic-2026-12-03/reports/zircon/classic-ui-chinese/2026-12-03-login-labels/README.md)，归档 commit `0c0a3a4fd6541155ce03e26b2381d292bac0fd78`。断连禁用态已验证，连接状态下空字段提交仍未覆盖。归档分支当前 HEAD 为 `0c0a3a4fd6541155ce03e26b2381d292bac0fd78`。
- 连接状态空字段验证 r01（登录未提交，BLOCKED）：[报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-login-empty-connected-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-login-connected-empty-fields-r01/README.md)，归档 commit `b176a263424ce746474445bea9252ceaddb91cf2`。
- 连接状态空字段验证 r02（请求拒绝通过、英文结果码 FAIL）：[报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-login-empty-connected-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-login-connected-empty-fields-r02/README.md)，归档 commit `a1e1bbd0aa5a92a89f6c2dda9cce476ea3e590a4`。
- 登录结果码中文化 r03：[报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-login-empty-connected-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-login-result-localization-r03/README.md)，计划 commit `6cfc7023568ec63d0e127a8a8cfaab2e07bbfd61`，报告及截图 commit `78dca77148397e60f98ab04f899040c544631e51`。归档分支 HEAD 为 `78dca77148397e60f98ab04f899040c544631e51`。
- 物品提示 ItemType 中文化 r01：[报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-item-type-localization-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-item-type-localization-r01/README.md)，计划 commit `e0d54eeb3c12b8926fbbb1b8d658e28af273536d`，报告与截图 commit `11e687df51fc759e46370817cc61d9b4ebffa8aa`。归档分支 HEAD 为 `11e687df51fc759e46370817cc61d9b4ebffa8aa`。
- 物品提示训练、精炼与宝石类别 r01：[报告](https://github.com/iamcheyan/mir2ei-test-reports/blob/zircon-tooltip-training-gem-2026-12-04/reports/zircon/classic-ui-chinese/2026-12-04-tooltip-training-gem-localization-r01/README.md)，计划 commit `44ea18b5ce920503cbc665accd935612c4e5ff93`，报告与截图 commit `992eaca08aa2163583640fc3cf27544e3acd9395`。归档分支 HEAD 为 `992eaca08aa2163583640fc3cf27544e3acd9395`。

目前登记 49 个实例。42 个已覆盖并通过 800×600 实屏检查，7 个通过纠正 ChatOptions 背景移除。其余候选资源和界面状态仍待核验，尚未达到全量验收条件。
