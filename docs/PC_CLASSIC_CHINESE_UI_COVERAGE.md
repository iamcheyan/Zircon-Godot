# PC 经典界面中文标签覆盖台账

状态：**进行中，未完成**。本表区分资源/源码候选、真实窗口可见证据和覆盖后实机验收。只有“覆盖后实机验收”可计入已完成数量。

## 本轮统计

| 项目 | 数量 | 口径 |
|---|---:|---|
| 基线登记的固定韩文标签实例 | 47 | 35 个常态实例与 Guild 8、Horse 4 个按下态实例；同文不同控件/状态分别计数。下限，含 7 个曾由 ChatOptions 误用 F750 背景带出的基线实例。 |
| 覆盖前实屏确认可见 | 34 | F600/F750/F800/F850/F900/F602 常态页面已开窗；部分 ChatOptions F750 字样被动态控件遮住。 |
| 按下态覆盖后实屏确认 | 12 | Guild F611/613/615/617/619/621/623/625 与 Horse F861/863/865/867 均以鼠标按住截图；中文可读、无可辨 Hangul，按下帧与常态有像素差异。 |
| 已覆盖并经覆盖后实屏验证 | 40 | HUD cap12 1 项、Config F750 7 项、Guild 17 项、F602 1 项、F800 1 项、Horse 10 项、Group 3 项；800×600 标签可读、无可辨 Hangul，交互路径已核对。 |
| 已从经典 UI 移除 | 7 | ChatOptions 不再拉伸错误复用的 F750 设置图；经典桌面改用无文字面板，7 个无关韩文底图标签不再可达。控件位置/回调未变，Save All→F602 已复测。 |
| 已改中文、待实机验证 | 0 | 所有已注册的活动标签均有 800×600 实屏检查。 |
| 当前已知活动项未覆盖 | 0 | 已登记活动界面标签均已覆盖或不再由该背景显示；静态/运行清单仍有未知候选。 |
| 资源候选、未计入上述 47 | 4+ | 背包/修理历史使用的 F263–275 韩文帧当前由代码隐藏；其它 UI 帧尚未全量扫描。 |
| 全量清单中的未核实标签 | 未知 | 尚未逐屏运行所有候选窗，也未扫描全部 UI 资源帧；不能声称发现总数已封闭。 |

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
| 무게 / 스태미너 | 重量 / 耐力 | F850 属性标签；当前窗口动态值绑定尚未核实。 |
| 문파 | 行会 | 行会窗口标题及成员/行会操作上下文。 |
| 생성 / 추가 / 삭제 | 创建 / 添加 / 删除 | F900 组队窗底部标签实屏识别；当前左键打开邀请输入、中键禁用、右键发送离队包，须先闭合原版语义与回调映射。 |
| 其余 F600 按钮 | 待逐项审校 | 下表保留原文。部分标签 OCR 在截图与资源帧之间存在分歧，且目前按钮坐标与回调语义静态对照不一致，先不按猜测覆盖。 |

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
| CONFIG-750-001 | 设置窗标题 | F750；screen `(299,133,75,22)` 估值 | 환경설정 | 设置 | 局部亮金字形遮盖后绘制中文 | 设置窗标题区；根窗约 `(276,114,248,264)` | 800×600 当前构建截图 `CONFIG-F750-after-overlay-800x600.png`：7 个中文标签可读、无可辨 Hangul；仅修改字形及 1px 邻域，标签边缘仍需最终视觉复查 |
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
| NOTICE-602-001 | 公告/系统提示窗标题，F602 普通态 | F602；screen `(129,132,66,17)` 估值；窗根 `(107,110)`、背景偏移 `(-220,-2)` | 공지 수정 | 系统提示 | 局部遮盖后绘制中文 | F606 确认约 `(602,136,40,22)`；X hitbox `(655,126,28,26)`；覆盖后 X 与绿勾 `(623,147)` 均实点关闭 F602，ChatOptions 保持打开 | `NOTICE-F602-after-overlay-800x600.png`：标题“系统提示”无 Hangul；两条打开路径均保留中文动态正文；网络 `@!` 公告通过 `OnChat(S.Chat)` 路由 |

## 资源扫描发现但暂不计入可见实例

| 候选 | 资源证据 | 当前运行时路径 | 处理状态 |
|---|---|---|---|
| 背包修理/出售/储存按钮 F263–265、F270–272、F273–275：수리、판매、보관 | 代码注释与 WIL 帧引用 | `InventoryDialog.ApplyLegacyModeArt()` 将这些帧设为 `Index=-1`/隐藏，另画中文“修理/出售/储存” | 当前可见 UI 中未发现这些韩文；待实机检查各模式与 hover/pressed |
| NPC 修理按钮 F263–265：수리 | `NPCRepairPanel.ApplyLegacyEiLayout()` | 当前切换到 Interface 文字按钮“修理”，帧索引为 -1 | 当前可见 UI 中未发现这些韩文；待实机检查 NPC 修理流程 |
| 未审读的可达窗口底图 | 静态代码引用：GameInter F201、F1000、F1100–1102、F1050、F705、F751、F280、F631、F51、F20–31；Interface1c F0–2、F50、F80–82 | 角色/装备、NPC 商品/对话、玩家交易、任务详情、设置滑杆、背包滚动、聊天滑杆、药带/技能栏、登录/选角 | 引用与 owner 已定位；帧像素内容和运行时状态尚未逐项审读，不能计入或排除 Hangul |
| 未审读的可达按钮态帧 | GameInter HUD pressed F81/83/85/91/93/95/97/101/103/105/109/111/113/115/159；聊天 F361/363/365/367/369/371；MagicDialog F410–465；Notice F607；NPC goods F1011/F1013；Login/Select 的 Interface1c 状态帧 | HUD、聊天频道、技能书页签、F602 勾选、NPC 商品、登录及角色创建 | 代码可达引用已定位；这些帧多为图标，但未做像素文字扫描与状态实屏检查，不计入 47 |
| 已知隐藏或不可达的帧引用 | GameInter F1014–1017、F169、F921、F722/F724、F52–55、F610/612/614/616/618/622/624；GameStore F4830 等 | 仓库翻页、角色视图、组队权限、任务条、NPC 滚动、行会尺寸辅助、商城 | 代码将控件隐藏/透明，或商城入口因功能禁用不会打开；无当前可见 Hangul 实例，仍保留为可达性边界记录 |
| 任务背景 F700：QUESTS / DONE QUESTS | F700 原帧视觉候选 | 纯英文固定文字，不是 Hangul | 不计入韩文实例；中文化范围待评估 |

## 可达界面候选矩阵（静态入口；尚非运行遍历清单）

| 界面/子窗 | 经典入口或父子路径 | 关键页面/数据状态 | 含文字控件/动作候选 | 实测状态/证据 |
|---|---|---|---|---|
| 登录、注册、改密、激活、排行 | `LoginScene` 登录按钮及对话框工厂 | 登录错误、注册/激活、忘记/更改密码、排行 | 输入框、确认/取消、错误提示 | 800×600 实开登录页、注册与改密窗并取消；固定标签均为中文，未提交请求；激活/排行/失败分支未遍历 |
| 选角、建角、删角、开始确认 | `SelectScene` | 空账号、角色详情、三职业/两性别说明、删除/开始/错误弹窗 | 创建/删除/确认/返回 | 800×600 实测选角、三职业/两性别说明与 X 取消，均为中文；一次性 Users.db 角色数 `1→2→1`：创建 UiAuditTemp 成功，删角 NO 保留，YES 删除成功；删除/开始错误分支仍待查（截图索引含代表态） |
| HUD、聊天条、快捷栏 | `GameScene.CreateHud()`、主面板按钮、键位路由 | 悬停提示、按下、启用/禁用、聊天历史/选项、快捷栏显示 | HUD 16 个入口、文本输入、频道、技能槽 | cap12 韩文见实例 HUD-012-001；其余待遍历 |
| 聊天记录与聊天选项 | HUD cap9 / Ctrl+O / ChatOptions Save All | 频道标签、过滤列表、添加/删除/重置/保存；保存触发公告提示 | 输入、筛选、页签、保存/重载/取消 | 经典桌面 ChatOptions 不再绘制错误复用的 F750 设置图；7 个基线 Hangul 标签因此不再可达，改为无文字深色面板。修正后窗口裁剪截图无 Hangul、控件未移动；Save All `(265,444)` 仍打开 F602 并显示“聊天布局已保存”。非经典/handheld 背景分支未改 |
| 背包、角色、改点、仓库、腰带、货币 | `CreateHud()`、物品格菜单、快捷键、NPC 服务 | 空/满列表、4 模式、装备/属性、存取/翻页、确认框 | 格子、页签/模式、拖放、关闭、确认 | 800×600 实开背包和角色窗；样本画面为中文/物品图标，未见 Hangul；背包维修/出售/储存模式及仓库翻页仍未逐态检查 |
| 设置、帮助、退出/注销 | HUD Menu / cap12 / Alt+Q / Alt+X | F750 选项、帮助窗、F800/F950 两种确认 | 四个开关、两滑条、退出/返回/取消 | Config F750 七标签可读、无可辨 Hangul；两态开关与滑条已实点。F800 问句及按钮均中文、无可辨 Hangul，NO 取消后仍留在游戏；问句下有窄纹理修补带。F950 YES/NO 路径已测，资源本身无 Hangul、按钮为英文 |
| 技能书、技能栏、任务/追踪/奖励 | HUD cap2/cap8、B/Ctrl+E、任务入口、NPC 任务流 | 学派/空列表/有内容、追踪器、任务详情和奖励 | 页签、技能格、奖励选择、取消 | 800×600 实开 MagicDialog 与 QuestDialog 空状态，未见 Hangul；F400/F700 固定标题为英文；有内容、筛选/页签及奖励分支未遍历 |
| 行会、行会成员、公告、组队、LFG | HUD Ctrl+F / Ctrl+G、邀请包、行会/组队响应 | 无行会/成员、会长/普通成员、公告、邀请、滚动、权限 | 邀请/升职/踢出/转让/离开/公告/关闭 | F600 九个常态与八个 pressed 标签已覆盖并实屏验收；八个 hitbox 覆盖后均打开预期提示/确认/关闭，取消路径无数据提交。F900 三标签为“邀请/移除/离开队伍”，禁用态移除保持变暗，邀请输入路径可达；动态成员行出现韩文名字，属于变量数据，不计固定标签 |
| 通讯、好友、邮件、屏蔽 | 通讯入口、邮件事件、消息列表和详情 | 空/有邮件、在线/离线、写信/回复/附件/错误 | 标签页、发送/领取/删除/确认 | 旧截图覆盖邮件部分流程；本轮未复查所有状态 |
| NPC 对话、商店、修理、存储、任务、socket/精炼 | NPC 点击 → `NPCDialog` → 页面/服务面板 | 页面切换、物品列表、金额、确认/失败/取消 | 所有 NPC 文字选项、商品/修理/存取/插槽 | 既有 NPC live audit 遍历 230 NPC；本轮查看的对话/购买/仓库/传送图均为中文、未见 Hangul；不等于所有子页全量。修理韩文帧在当前 legacy 代码中隐藏 |
| 交易、摆摊/寄售、商城、市场历史 | 快捷键/物品格/功能入口 | 数量选择、价格、确认、成功/拒绝/空列表 | 买卖/赠送/下架/领取 | 商城/外部交易及支付入口必须保持阻断；完整状态未遍历 |
| 地图、小地图、状态、buff、坐骑、伙伴 | HUD/keybind/服务器事件 | 地图尺寸、状态值、buff 空/满、骑乘状态/伙伴存储 | 切换、关闭、召出/收起、信息标签 | F850 六个常态与四个 pressed 标签覆盖后实屏无 Hangul；四个原 hitbox 均点到，loopback 返回三种 command-not-found、坐骑未变；其它窗口状态未验 |
| 钓鱼、抓马、掉落/道具数量、确认类弹窗 | 游戏事件、NPC、物品格 | 成功/失败/冷却、数量 1/最大、确认/取消 | 投掷/领取/数量按钮/确认 | 尚未逐项运行；涉及持久状态只用一次性数据库 |
| 计时、幸运、过滤、包裹/礼包、地牢、排行榜 | `CreateHud()`、热键、事件/奖励路径 | 可见/隐藏、空/有条目、滚动、奖励确认 | 开关、页签、奖励/退出 | 构造不代表在经典配置中可达，待逐路核实 |
| 所有动态子对话框 | `WindowManager.Open()` 的控件回调及服务事件 | `ConfirmDialog`、`ItemAmountDialog`、改名/邀请/精炼/奖励等 | 每类 Yes/No、取消/失败路径 | 当前仅静态发现，未完成穷举 |

## 运行与环境证据

- 经典资源根存在：`/home/tetsuya/mir2ei/LegacyEI/Data/GameInter.wil/.wix`；本轮只读解码 F0、F50、F200、F250、F350、F400、F600、F602、F700、F750、F800、F850、F900、F1001 与 F263–275。F0 通知框帧无固定文字，F200 角色窗运行画面未见韩文；离线资源扫描只产生候选。
- Unicode Hangul 扫描：GodotClient C# 只有已知 HUD 字面量与资源说明注释；`ServerLibrary`、`LibraryCore`、`ServerCore` C# 文本无韩文命中。GodotClient 的 GDScript、scene/resource/project/config 与 JSON/TXT/CSV/Markdown 文本资源，以及 `ClientData` JSON/TXT/CSV 均无韩文命中。该负扫描不覆盖未解码 EI 二进制帧、服务器运行数据库或自由输入。
- 已有覆盖前屏幕证据：`screenshots/pc-classic-guild-mail/02-guild-roster-after-login.png`（800×600）。图中 F600 行会窗韩文标题和 8 个按钮可见。OCR 文字框是估值，帧 OCR 个别字符仍须人工核验。
- 已在 `/tmp/zircon-pc-classic-ui.L4ul50/server` 构建并启动独立 ServerCore，TCP 与人数端口仅绑定 `127.0.0.1:17000` / `127.0.0.1:13000`。服务端使用临时 `Database/System.db`（由 worktree 客户端 System.db 复制）和 `Database/Users.db` 副本，默认备份也落在临时输出目录；地图从只读 `/home/tetsuya/mir2ei/Map` 加载。Web 服务、商城支付开关关闭；邮件主机指向 `127.0.0.1:1`，不使用外部服务。
- Godot 在 Xvfb `:108` 的完整 800×600 viewport 中运行并进入游戏；资源目录只读，`ClientSettings` 的 `user://` 实际路径隔离在 `/tmp/zircon-pc-classic-ui.L4ul50`。本轮实测 HUD cap12 hover/click、F750 四开关与两滑杆两端、F800 NO 取消、F850 四个动作 hitbox 和失败反馈、F600 八个按钮的提示/确认/关闭路径、Ctrl+O ChatOptions 与 Save All→F602。所有设置保存只写 XDG 临时文件，行会提示均取消，坐骑命令未改变状态。
- 实测发现旧 `GameScene.OnChat()` 收到 `S.Chat(MessageType.Announcement)` 只写聊天记录，不开 F602；已加入经典桌面 `ShowLegacyNotice` 路由。重建客户端后，隔离服 `@! PC classic UI audit` 和登录欢迎公告都真实打开 F602；正文保持动态中文。ChatOptions Save All 本地路径也能打开 F602，X 关闭只关闭公告窗。
- 已知窗口覆盖检查点：最近一次 `dotnet build GodotClient/ZirconClient.csproj --no-incremental` 成功（2 projects、0 errors、6 warnings）；`godot-mono --headless --path GodotClient --script res://Tests/LegacyTextMaskChecks.cs` 返回 PASS，检查含唯一 ID、源帧/viewport bounds、未知映射、按下态映射及横纵扩张范围。800×600 ConfigDialog、Guild F600 常态/按下态、F602、F800、Horse F850 常态/按下态、Group F900 标签均无可辨 Hangul；Guild 提示/确认/关闭、F602 X/绿勾、F800 NO、F900 邀请/禁用移除、Horse 四个命中区均实屏操作。ChatOptions 经典桌面已停止绘制错误复用的 F750 底图，改为无文字面板；中文控件位置不变，Save All 仍打开 F602、绿勾可关闭，窗口截图无 Hangul。F800 问句下留窄纹理修补带。四条坐骑命令仍由隔离服返回 command-not-found，状态未变。其它候选 EI 帧、1024×768 与非经典路径仍未复核。
- `login_game.sh` 未运行：其流程会清理本 checkout 客户端并在工作树默认目录启动服务端，不能保证数据库副本隔离。`openbox` 与 `tesseract` 不在 PATH；Xvfb、scrot、Xdotool 均可用。外部 EI 资源全程只读。

## 界面截图索引

| 路径 | 状态 | 用途 |
|---|---|---|
| `screenshots/pc-classic-chinese-ui/F600-guild-before-coverage.png` | 覆盖前、800×600、两成员状态 | 行会标题和 8 个按钮标签；既有联机实测图 |
| `screenshots/pc-classic-chinese-ui/GUILD-F600-single-member-before-coverage-800x600.png` | 覆盖前、800×600、单成员状态 | 本轮隔离服截图；行会按钮 OCR rect 估值见实例表 |
| `screenshots/pc-classic-chinese-ui/PREGAME-SELECT-800x600.png` | 选角页、800×600 | 中文角色详情与入口；未见 Hangul |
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
| `screenshots/pc-classic-chinese-ui/HUD-cap12-hover-800x600.png` | 覆盖后、hover、800×600 | “帮助窗口（暂未开放）”完整可见；主控件与提示同时入图 |
| `screenshots/pc-classic-chinese-ui/HUD-cap12-click-noop-800x600.png` | 覆盖后、单击后、800×600 | 点击后仍在游戏 HUD，未打开帮助/组队窗口 |
| `screenshots/pc-classic-chinese-ui/NOTICE-F602-after-overlay-800x600.png` | 覆盖后、800×600 | “系统提示”标题、动态欢迎消息及绿勾；标题无 Hangul，X/确认均可关闭 |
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
| `screenshots/pc-classic-chinese-ui/GROUP-F900-after-overlay-actions-crop.png` | 覆盖后、三动作按钮裁剪 | 邀请/移除/离开队伍；中间禁用态变暗；裁剪避开动态 Hangul 玩家名 |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-after-overlay-normal-800x600.png` | 覆盖后、常态、800×600 | 四个坐骑动作、重量与耐力；无可辨 Hangul |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-actions-after-overlay-800x600.png` | 覆盖后、四动作点击结果 | loopback command-not-found；坐骑状态未改变 |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-pressed-001-800x600.png` | 覆盖后、F861 按下态 | 上马；pressed 图已变化，标签无 Hangul |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-pressed-002-800x600.png` | 覆盖后、F863 按下态 | 下马；pressed 图已变化，标签无 Hangul |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-pressed-003-800x600.png` | 覆盖后、F865 按下态 | 收起坐骑；pressed 图已变化，标签无 Hangul |
| `screenshots/pc-classic-chinese-ui/HORSE-F850-pressed-004-800x600.png` | 覆盖后、F867 按下态 | 召出坐骑；pressed 图已变化，标签无 Hangul |
| `screenshots/pc-classic-chinese-ui/` | 其余覆盖后截图待补 | 只放每种页面/状态的代表截图；提交前检查不含账号、密码、日志或运行数据库 |

## 阻塞与后续

1. 完成静态帧引用清单的像素审读与运行时可达性核验：至少覆盖 F201、F1000、F1100–1102、F1050、F705、F751、F280、F631、F51、F20–31 及 Interface1c F0–2/F50/F80–82；只把运行中确实出现的固定文字追加到实例表。按钮态候选和动态玩家名另行核对，不把变量名计作固定标签。
2. F750 Config 与 ChatOptions 背景修正已在 800×600 实屏检查；ChatOptions 经典桌面改用无文字面板，原 F750 重复字样不再进入该窗口。第二尺寸和非经典/handheld 门控仍待验证。
3. 在支持的第二窗口尺寸（如 1024×768）复核窗口裁切与标签位置，并对非经典桌面/handheld 检查覆盖门控。
4. 完成界面矩阵的剩余可达页签/数据状态检查，特别是钱包/交易输入、NPC 商品/任务、技能书分页与其它候选背景；外部支付/邮件/商城副作用保持阻断。
5. 最终运行 Godot 构建、覆盖注册表检查、`git diff --check` 与交付文件白名单审阅。
6. 按中文提交约定分批提交并推送 `origin/fix/npc-dialog-layout-20261202`，用 `git ls-remote` 核对远端 SHA。

当前仍不得报告“已完成”：47 个基线实例中 40 个以中文覆盖并经 800×600 实屏验收，7 个 ChatOptions F750 底图字样通过移除错误背景而不再进入经典桌面；额外可达帧、全量运行矩阵、第二尺寸和非经典门控尚未闭合。
