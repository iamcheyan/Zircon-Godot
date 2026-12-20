# M13 hx90 UI 与交互验收记录

## 当前结果（2026-12-10）

M13 保持 `IN_PROGRESS`。本地进度矩阵为 PASS 37、KNOWN_LIMIT 4、BLOCKED 18、BUG 1；本轮修复并复测现代键位设置窗口的键盘事件路由。BGM、效果音、阴影混合三类开关和两条 legacy 音量滑块均已取得 UI 落盘与重启恢复证据，实际音频输出受宿主 PipeWire 节点阻塞，窗口层级/遮挡、滚动穿点、多分辨率与多项 legacy 技能/聊天路径仍未验收。

| 项目 | 结果 | 证据 |
|---|---|---|
| 设置开关、BGM/音效状态与 BGM/音效音量滑块 | BGM、效果音、阴影混合三类开关及两条 legacy 音量滑块均已取得 UI 落盘与重启恢复 PASS；实际音频输出仍未测 | [设置开关 r01](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m13-ui/2026-12-04-hx90-r01/README.md)、[音效开关 r02](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m13-ui/2026-12-05-hx90-r02/README.md)、[BGM 滑块 r04](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m13-ui/2026-12-05-hx90-r04/README.md) |
| Q/W 窗口可达与并开 | PASS；源码核对后的 EI/legacy 映射为 Q=背包、W=角色，旧 r01 的按键归因以 r08 更正为准 | [窗口入口 r08](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m13-ui/2026-12-05-hx90-r08/README.md) |
| 背包空格不穿透地图 | PASS（单步） | [空格点击 r06](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m13-ui/2026-12-05-hx90-r06/README.md) |
| E/P/F/J 主面板可达 | PASS；技能窗条目为空，未据此声称技能功能完成 | [主 HUD 入口 r08](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m13-ui/2026-12-05-hx90-r08/README.md) |
| Z 腰带显示/隐藏、技能书 Fire/Ice/Lightning 页签 | PASS | [Z 腰带 r09](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m13-ui/2026-12-05-hx90-r09/README.md)、[技能页签 r10](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m13-ui/2026-12-05-hx90-r10/README.md) |
| legacy 键位与固定行行为 | KNOWN_LIMIT：N=设置、S=坐骑；legacy 腰带位置固定，不支持拖动 | [N/S 键位 r07](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m13-ui/2026-12-05-hx90-r07/README.md)、[固定行 r11](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m13-ui/2026-12-05-hx90-r11/README.md) |
| 帮助内容 | 窗口可达 PASS；内容为空，后续条目检查 BLOCKED | [Help r05](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/reports/zircon/m13-ui/2026-12-05-hx90-r05/README.md) |

## 未计入验收的探索

05:50 JST 的窗口层级探索遇到未能隔离的既有面板状态；一次关闭控件定位误触发退出确认，随后点击 `NO` 取消，游戏窗口仍在线。未查看或公开聊天内容；未据此判断 ESC/置顶行为，也未登记 BUG。
## hx90 续测：窗口层级与穿点证据边界（2026-12-06）

QaDecA 普通 legacy UI 中，Q/W 窗口可再次打开；一次 ESC 可关闭当前合并面板。双窗置顶、逐层 ESC 和物品格点击后的穿点结果本轮没有可靠的图像或独立日志证据：远程图像读取中断后改用本机 OCR，文字定位不足以证明面板状态，`ObjectMove` 计数也无法排除正常同步事件。因此这些子项保持未验收/BLOCKED，不登记新 BUG。

本轮未使用 GM，未修改数据库或客户端代码。

## 范围

仅使用 QaDecB 的普通 PC 游戏界面；未改代码、设置、物品或数据库，未重启客户端。后续需单独验证窗口置顶/遮挡、滚动条与穿点、分辨率、音频输出、设置持久化及技能绑定/施放。
## hx90 设置持久化命中边界（2026-12-06）

QaDecA 通过普通 legacy UI 打开设置窗口。`ConfigDialog` 源码显示音效开关变更会调用 `ClientSettings.Save()`，配置文件路径为 `user://Zircon.ini`，本机对应文件的 `LegacyEffectSoundEnabled` 初始值为 `true`。本轮按截图与源码坐标多次点击音效关闭控件，配置值始终保持 `true`，说明当前窗口缩放/坐标下没有可靠命中该控件；未产生设置变更，也未执行伪持久化结论。实际音频输出与重启持久化继续 BLOCKED，不登记 BUG。

证据：`/tmp/qa-r12-a-config-before.png`、`/tmp/qa-r12-a-config-toggled.png`、`/tmp/qa-r12-a-config-off.png`、`/tmp/qa-r12-a-config-off2.png`；ServerCore `3843342`、QaDecA `3843930`，均已正常退出。
## hx90 1280×720 分辨率子项（2026-12-07）

同一 loopback ServerCore 与 QaDecA 普通账号进入比奇县后，将客户端窗口调整为 `1280×720`。直接截图确认地图世界与底部 HUD 可见，无黑屏/空白；按 `Q` 打开背包后，直接截图确认背包完整位于 1280×720 画面内，没有飞出或裁切。客户端日志仍报告 logical viewport `800×600`、MapView 首帧绘制 `480` 格、`missingLibraries=0`、`missingTextures=0`、`emptyImageEntries=0`。本轮仅确认 720p 显示与 Q 窗口布局，不据此通过音频、设置持久化、窗口层级或滚动穿点。

证据：`/tmp/qa-r17-a-800x600.png`、`/tmp/qa-r17-a-1280x720.png`、`/tmp/qa-r17-a-1280x720-q.png`；ServerCore `1260311`、QaDecA `1261862`，均已正常退出。
## hx90 1920×1080 分辨率限制（2026-12-07）

同一 loopback ServerCore 与 QaDecA 普通账号进入比奇县后，将窗口调整为 `1920×1080`。地图世界仍可见，日志报告 viewport `1280×720`、首帧绘制 `600` 格，`missingLibraries=0`、`missingTextures=0`、`emptyImageEntries=0`；但直接截图显示底部 HUD 在边缘裁切。按 `Q` 打开背包后，直接截图确认背包顶部越出可见画面，窗口被裁切。该子项记为 `BLOCKED`/分辨率布局限制，不能由地图资源正常推导为通过。

证据：`/tmp/qa-r18-a-1920x1080.png`、`/tmp/qa-r18-a-1920x1080-q.png`；ServerCore `1282920`、QaDecA `1283444`，均已退出，7000/3000 已释放。
## hx90 1600×900 分辨率限制（2026-12-08）

同一 loopback ServerCore 与 QaDecA 普通账号进入比奇县后，将窗口调整为 `1600×900`。运行日志仍报告 logical viewport `1400×900`、首帧绘制 `620` 格、`missingLibraries=0`、`missingTextures=0`、`emptyImageEntries=0`；直接截图显示世界/建筑和底部 HUD 在边缘裁切。按 `Q` 打开背包后，截图确认背包顶部越出画面。该子项记为 `BLOCKED`/分辨率布局限制，不能由资源缺失计数为 0 推导为通过。

证据：`/tmp/qa-r35-a-1600x900.png`、`/tmp/qa-r35-a-1600x900-q.png`；ServerCore `1684887`、QaDecA `1686045`，7000/3000 已释放。
## hx90 2K 窗口分辨率边界（2026-12-08）

同一 loopback ServerCore 与 QaDecA 普通账号进入比奇县后，将窗口调整为 `2560×1440`。窗口几何确认为 `2560×1440`，但客户端日志仍报告 logical viewport `1400×900`、首帧绘制 `620` 格、`missingLibraries=0`、`missingTextures=0`、`emptyImageEntries=0`；独立 `file`/`identify` 核对两张截图实际均为 `1400×900`。Q 背包截图中顶部贴住逻辑画面上边缘。该子项记为 `BLOCKED`：未获得原生 2K 渲染，布局限制仍存在。

证据：`/tmp/qa-r40-a-2560x1440.png`、`/tmp/qa-r40-a-2560x1440-q.png`；ServerCore `1763859`、QaDecA `1764544`，7000/3000 已释放。
## hx90 4K 窗口分辨率边界（2026-12-08）

同一 loopback ServerCore 与 QaDecA 普通账号进入比奇县后，将窗口调整为 `3840×2160`。窗口几何确认为 `3840×2160`，但日志仍报告 logical viewport `1400×900`、首帧绘制 `620` 格、资源缺失计数为 0；独立 `file` 核对两张截图实际均为 `1400×900`，Q 背包顶部越界。该子项记为 `BLOCKED`：未获得原生 4K 渲染，继续记录高分辨率布局限制。

证据：`/tmp/qa-r41-a-3840x2160.png`、`/tmp/qa-r41-a-3840x2160-q.png`；ServerCore `1782028`、QaDecA `1783978`，7000/3000 已释放。
## hx90 窗口层级与逐层 ESC（2026-12-07）

QaDecA 普通 legacy UI 在默认逻辑视口中按 `Q` 打开背包，再按 `W` 打开角色/装备面板。直接截图确认两个面板同时可见、并排且互不重叠，地图世界仍可见。第一次 `Escape` 后只剩一个面板；第二次 `Escape` 后两个面板均关闭，地图与底部 HUD 仍可见。该轮确认双窗布局与逐层 ESC 关闭行为；未据此判断系统级置顶、滚动穿点、音频或设置持久化。

证据：`/tmp/qa-r19-a-base.png`、`/tmp/qa-r19-a-q.png`、`/tmp/qa-r19-a-qw.png`、`/tmp/qa-r19-a-after-esc1.png`、`/tmp/qa-r19-a-after-esc2.png`；ServerCore `1316047`、QaDecA `1316788`，均已退出，7000/3000 已释放。
## hx90 背包空格点击穿透预检（2026-12-07）

QaDecA 在比奇县先打开背包；截图确认背包网格有空格且地图仍可见。对截图中一个目视空格执行单击后，背包仍保持打开，但后续直接截图显示角色从中心区域移到了窗口下方的空地，表现为疑似点击穿透。客户端日志在该会话含有 `ObjectMove`，但前后事件不足以把移动唯一归因于此点击；未重复验证，故记为 `BLOCKED`/疑似现象，不登记已确认 BUG。关闭背包后的独立短走对照未执行。

证据：`/tmp/qa-r20-a-before-q.png`、`/tmp/qa-r20-a-open-q.png`、`/tmp/qa-r20-a-after-empty-click.png`；ServerCore `1334834`、QaDecA `1335711`，7000/3000 已释放。退出时日志显示 Alt+Q 被可见的背包窗口早退拦截，监督进程随后退出但未回报退出码，因此不将退出方式记为正常完成。
## hx90 音效开关坐标复测（2026-12-07）

源码确认 `ConfigDialog` legacy 音效开关相对坐标为 `(148,116)`，本轮根据运行日志窗口位置 `ConfigDialog@(276,113)` 点击约 `(459,241)`。点击前后截图中控件视觉状态均无法证明发生变化；本机 `user://Zircon.ini` 的 `LegacyEffectSoundEnabled` 点击前后仍为 `true`，客户端日志没有对应保存或音效开关变更记录。该轮记为 `BLOCKED`：未取得设置持久化或实际音频变化的直接证据，不登记 BUG。

证据：`/tmp/qa-r21-a-config-before.png`、`/tmp/qa-r21-a-config-after.png`、`/home/tetsuya/.local/share/godot/app_userdata/ZirconClient/Zircon.ini`；源码坐标见 `GodotClient/Controls/ConfigDialog.cs`；ServerCore `1354349`、QaDecA `1355307`，7000/3000 已释放。停止命令尝试使用 `xdotool key escape`，该键名被 xdotool 拒绝；随后监督进程退出但未回报退出码。
## hx90 N/S legacy 键位复核（2026-12-08）

QaDecA 普通 legacy UI 按 `N` 后直接截图确认设置/配置窗口打开，地图/HUD 仍可见。随后关闭窗口按裸 `S`；截图显示一个库存样式窗口，但其外观不足以独立证明坐骑窗，运行日志也没有专用窗口切换记录。源码 `GameScene.cs` 明确 legacy 裸 `S` 分支调用 `ToggleHorseWindow()`，因此本轮只复核 N=设置、S=坐骑的 legacy 映射约定；不把坐骑功能、坐骑状态或该截图外观记为通过，固定 legacy 腰带位置仍为 KNOWN_LIMIT。

证据：`/tmp/qa-r28-a-n.png`、`/tmp/qa-r28-a-s.png`、客户端 `client-A.log`、`GodotClient/Scripts/GameScene.cs:11967-11973`；ServerCore `1518634`、QaDecA `1519627`，7000/3000 已释放。
## hx90 背包空格点击穿点复测（2026-12-08）

重复上一轮流程：打开背包，截取点击前画面；对目视空格执行一次单击，再截取点击后画面。背包前后均保持打开，临时并排对照图确认角色像素位置没有变化；客户端日志虽持续出现 `ObjectMove`，但没有点击前后独立玩家坐标，不能把事件归因于空格点击。本轮未复现穿点，结论保持 `BLOCKED`/疑似现象，不登记 BUG。

证据：`/tmp/qa-r30-a-open-q.png`、`/tmp/qa-r30-a-after-click.png`、`/tmp/qa-r30-a-click-compare.png`；ServerCore `1564898`、QaDecA `1565946`，7000/3000 已释放。
## hx90 Q/W 窗口地图点击遮挡复测（2026-12-08）

QaDecA 普通 legacy UI 打开 Q 背包与 W 角色/装备面板后，直接截图确认两窗并排、不重叠，地图世界可见。点击窗口外地图区域后再次截图，两个面板仍可见、位置未改变，地图与底部 HUD 仍可见。该轮确认窗口在地图点击后的遮挡/层级保持；不把它扩展为物品格穿点、音频或设置持久化结论。

证据：`/tmp/qa-r31-a-qw-before-mapclick.png`、`/tmp/qa-r31-a-qw-after-mapclick.png`；ServerCore `1588664`、QaDecA `1589657`，7000/3000 已释放。
## hx90 H 帮助窗口内容边界（2026-12-08）

QaDecA 普通 legacy UI 按 `H` 打开帮助窗口。直接截图确认窗口可达，地图与 HUD 仍可见；主内容区域基本为空，只看到标题/框架，没有有意义的帮助正文。该轮记录帮助入口 PASS、内容检查 BLOCKED，不把窗口存在误记为帮助内容完成。

证据：`/tmp/qa-r32-a-help.png`、客户端 `client-A.log`、`GodotClient/Controls/HelpDialog.cs`；ServerCore `1607254`、QaDecA `1608059`，7000/3000 已释放。
## hx90 legacy H 帮助窗口同键关闭闭环（2026-12-08）

普通 QaDecA legacy UI 按 `H` 打开帮助窗口，截图可见标题「帮助」及正文「当前没有可用的帮助内容。」；再次按 `H` 后窗口关闭，世界与 HUD 恢复。帮助入口打开/关闭子项 PASS；正文内容仍按既有记录 `BLOCKED`，不把空内容当作完成。

证据：`/tmp/qa-r69-a-help-before.png`、`/tmp/qa-r69-a-help-open.png`、`/tmp/qa-r69-a-help-closed.png`；ServerCore `2542670`、QaDecA `2543289`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy 聊天 PageUp/PageDown 翻页未取得位移证据（2026-12-08）

普通 QaDecA legacy UI 按 `R` 打开聊天窗口；窗口仅有一条欢迎公告。随后发送 `PageUp`、`PageDown`，聊天窗口保持可见，前后截图没有新增消息或可辨认滚动位移，也未出现错误日志。聊天翻页子项记 `BLOCKED`，不把窗口入口 PASS 扩大为翻页通过。

证据：`/tmp/qa-r70-a-chat-open.png`、`/tmp/qa-r70-a-chat-paged.png`；`GodotClient/Scripts/GameScene.cs:11869-11886`；ServerCore `2559366`、QaDecA `2560653`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy 裸 K 聊天模式未取得可见切换（2026-12-08）

普通 QaDecA legacy UI 打开聊天后，输入框有焦点时按 `K` 只留下字符 `k`，未触发全局模式切换；Escape 释放焦点后再按 `K` 两次，客户端出现两条 `Chat` 出站及两条 `Hint` 回执，但截图没有频道标签、模式指示或可辨认提示文本。源码 `ChangeChatMode` 仅调用 `ChatTextBox.CycleMode()`，legacy HUD 隐藏频道按钮；聊天模式子项记 `BLOCKED`，不把内部事件当作可见 PASS。

证据：`/tmp/qa-r75-a-chatmode-open.png`、`/tmp/qa-r75-a-chatmode-k1.png`、`/tmp/qa-r75-a-chatmode-k2.png`、`/tmp/qa-r75-a-chatmode-closed.png`、`/tmp/qa-r75-a-chatmode-global-k1.png`、`/tmp/qa-r75-a-chatmode-global-k2.png`；`GodotClient/Scripts/GameScene.cs:2363-2365`、`ChatTextBox.cs:133-137,183-198`；ServerCore `2675518`、QaDecA `2679374`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 B 技能条切换未证实（2026-12-08）

QaDecA 普通 legacy UI 下截取 B 前、第一次 B、第二次 B 三张截图。三张画面均显示底部技能快捷条可见且技能槽为空；客户端日志没有技能条切换事件。该轮没有取得隐藏/恢复的直接证据，不记为 PASS，也不把技能施放功能与快捷条入口混同；M03 的技能前置阻塞保持独立。

证据：`/tmp/qa-r33-a-before-b.png`、`/tmp/qa-r33-a-after-b1.png`、`/tmp/qa-r33-a-after-b2.png`、客户端 `client-A.log`；ServerCore `1628411`、QaDecA `1629237`，7000/3000 已释放。
## hx90 设置开关重启持久化未证实（2026-12-08）

QaDecA 普通 legacy UI 按 `N` 打开配置窗。按截图定位点击阴影透明效果 ON 后，控件截图显示 ON，但 `user://Zircon.ini` 的 `LegacyShadowBlendEnabled` 仍为 `false`。完整退出并重启客户端后再次打开配置窗，截图仍显示 ON，而 INI 仍为 `false`。UI 与配置文件证据互相矛盾，无法确认有效状态及持久化结果；记为 `BLOCKED`，不登记已确认 BUG，也不把源码中的 `Save()` 调用当作持久化通过。

证据：`/tmp/qa-r44-a-config-before-toggle.png`、`/tmp/qa-r44-a-config-after-toggle.png`、`/tmp/qa-r44-a-config-shadow-on.png`、`/tmp/qa-r44-a-before-restart.png`、`/tmp/qa-r44-a-config-after-restart.png`；`Zircon.ini` 在点击后及重启后均为 `LegacyShadowBlendEnabled=false`。ServerCore `1829649`；QaDecA 首轮 `1831500`、重启 `1840665`，7000/3000 已释放。
## hx90 ZIRCON_UI_SCALE=2 高分屏边界（2026-12-08）

按目标卡使用 `ZIRCON_UI_SCALE=2` 与 `--window=2560x1440` 启动 QaDecA。客户端日志明确 `[UiScaler] force=2`，但实际 viewport 仍为 `1400×900`，窗口几何也为 `1400×900`；截图文件均为 `1400×900`。Q 背包被放大并锚定在右上，顶部和右侧边缘裁切；Tab 大地图可读，但被放大背包遮挡上方区域。该缩放子项记为 `BLOCKED`，未把倍率生效误记为布局通过。

证据：`/tmp/qa-r45-a-scale2-2560x1440-q.png`、`/tmp/qa-r45-a-scale2-2560x1440-q-tab.png`；日志 `client-A.log` 含 `force=2`、`viewport=(1400,900)`、`LegacyHud location=(0,317)`；ServerCore `1852254`、QaDecA `1852849`，7000/3000 已释放。
## hx90 Ctrl+F legacy 入口复核（2026-12-08）

普通 QaDecA 在独立隔离副本中按 `Ctrl+F`，前景直接出现行会管理窗口“문파”，可见公告、成员和行会操作区域；没有掉落过滤字段、过滤保存按钮或 `SetDropFilters` 运行日志。该结果与此前“覆盖层辨认为行会”的边界一致：当前 legacy 快捷键被行会入口占用，掉落过滤保存闭环仍 `BLOCKED`，不判 BUG；客户端、ServerCore 与 17000/17001 已停止/释放。

证据：`/tmp/qa-isolated-m13-filter-r2-open.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m13-filter-r2.log`。

## hx90 Ctrl+O 聊天选项窗口边界（2026-12-08）

QaDecA 普通 legacy UI 按 `Ctrl+O` 可打开聊天选项窗口。截图确认标题、聊天窗口列表、透明/频道选项、添加、保存所有、重新加载、重置所有等控件可见，世界与 HUD 保持可见。保存所有、重新加载、重置所有和关闭已取得后续独立实机证据，均记 `PASS`。
## hx90 Ctrl+C 货币窗口入口边界（2026-12-08）

QaDecA 普通 legacy UI 按 `Ctrl+C` 后，截图仍为无覆盖层的比奇世界与 HUD，没有货币窗口标题、余额字段或专用关闭控件；客户端日志也没有 Currency 窗口事件。记录货币窗口入口 `BLOCKED`，未执行资产操作。

证据：`/tmp/qa-r48-a-currency-open.png`、客户端 `client-A.log`；ServerCore `1901392`、QaDecA `1902165`，7000/3000 已释放。
## hx90 Ctrl+O 保存所有按钮通过（2026-12-08）

复用普通 QaDecA 的聊天选项窗口，按源码相对坐标点击“保存所有”。窗口保持打开，聊天区出现“聊天布局已保存”，独立临时 `XDG_DATA_HOME` 下生成 `godot/app_userdata/ZirconClient/chat_tabs.cfg`；保存按钮行为记 `PASS`。

证据：`/tmp/qa-r49-a-chat-before-save.png`、`/tmp/qa-r49-a-chat-after-save2.png`、客户端 `client-A.log`；ServerCore `1917748`、QaDecA `1918530`，7000/3000 已释放。
## hx90 Ctrl+O 重载按钮状态恢复闭环（2026-12-08）

在独立临时 `XDG_DATA_HOME` 中使用普通 QaDecA 打开 `Ctrl+O` 聊天选项窗口，新增第二页签并将当前页签命名为 `ReloadTab`，点击“保存所有”后确认 `chat_tabs.cfg` 写入两个页签。随后点击“删除页签”，截图确认列表只剩“聊天 3”；再点击“重新加载”，截图确认 `ReloadTab` 与“聊天 3”均恢复，名称框回到 `ReloadTab`。这证明按钮不仅保持窗口可见，而且从用户配置重新构建页签和名称状态，记 `PASS`。关闭窗口后世界/HUD 恢复；本轮客户端、ServerCore 与 17000/17001 已停止/释放。

证据：`/tmp/qa-isolated-m13-chat-options-open.png`、`/tmp/qa-isolated-m13-chat-options-added.png`、`/tmp/qa-isolated-m13-chat-options-saved.png`、`/tmp/qa-isolated-m13-chat-options-after-notice-close.png`、`/tmp/qa-isolated-m13-chat-options-tab-deleted.png`、`/tmp/qa-isolated-m13-chat-options-after-reload.png`、`/tmp/qa-isolated-m13-chat-options-closed.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m13-chat-reload.log`、`/tmp/zircon-m00-isolated.VguFtc/client-data-m13-chat-reload/godot/app_userdata/ZirconClient/chat_tabs.cfg`。

## hx90 Ctrl+O 重置所有状态恢复闭环（2026-12-08）

在独立临时 `XDG_DATA_HOME` 中使用普通 QaDecA 打开 `Ctrl+O` 聊天选项窗口，先确认列表包含“主聊天”和“聊天 3”两个页签。点击“重置所有”后截图确认只剩“主聊天”，没有错误提示；独立用户目录中 `chat_tabs.cfg` 被清除。关闭窗口后世界/HUD恢复。该按钮使页签状态回到单一默认值并清除持久化配置，记 `PASS`；本轮客户端、ServerCore 与 17000/17001 已停止/释放。

证据：`/tmp/qa-isolated-m13-chat-reset-open.png`、`/tmp/qa-isolated-m13-chat-reset-added.png`、`/tmp/qa-isolated-m13-chat-reset-after.png`、`/tmp/qa-isolated-m13-chat-reset-closed.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m13-chat-reset.log`；独立临时目录 `/tmp/zircon-m00-isolated.VguFtc/client-data-m13-chat-reset/godot/app_userdata/ZirconClient/`。
## hx90 legacy 设置窗快捷键入口阻塞（2026-12-08）

复用普通 QaDecA，正常登录后按 `O` 打开设置窗。运行态日志显示 `ConfigDialog` 位于 legacy 布局；源码 `ApplyLegacyEiLayout()` 将现代 `_page` 与五个页签隐藏，只显示原版 F750 音频/阴影选项。因此普通 `O` 设置窗没有可见“快捷键设置”按钮，无法进入 `KeyBindDialog`，也没有修改或写入按键配置。现代 `ConfigDialog.BuildUiPage()` 与 `KeyBindDialog` 的源码入口不能替代 legacy 实机证据，按键绑定入口记 `BLOCKED`。

证据：`/tmp/qa-r52-a-config.png`、`/tmp/qa-r52-a-keybind-open2.png`、`/home/tetsuya/.local/state/zircon-hx90-qa/client-A.log`（`LegacyWindowLoc ... cfg=ConfigDialog@(276, 113)`）；`GodotClient/Controls/ConfigDialog.cs:148-178`、`:498-508`。ServerCore PID `2038042`、QaDecA PID `2039149`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy 角色窗属性/装备视图往返（2026-12-08）

复用普通 QaDecA，按 `Q` 打开角色窗。初始 F200 属性视图显示角色纸娃娃与属性文本；点击角色窗右下视图切换按钮后，截图显示 F201 扩展装备视图，角色/状态/装备与包袱区域展开，客户端日志记录 `switch view=equipment root=(520,328) background=F201`。再次点击同一按钮返回 F200，日志记录 `switch view=attribute root=(244,328) background=F200`。该 legacy 两态往返记 `PASS`。

当前 legacy 仍隐藏 CharacterDialog 现代主页签与七个 stat 页签；Discipline、Fame、Hermit 没有可点击运行态入口，完整 T-03 全页签验收继续 `BLOCKED`。

证据：`/tmp/qa-r53-a-character-q.png`、`/tmp/qa-r53-a-character-toggle2.png`、`/tmp/qa-r53-a-character-attribute-return.png`、客户端 `client-A.log`；ServerCore `2096947`、QaDecA `2097736`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 背包木剑 Tooltip 内容与边界（2026-12-08）

普通 QaDecA 打开 legacy 背包，将鼠标悬停在现有木剑图标上（未点击/移动物品）。截图显示 Tooltip 包含“木剑”、武器类型、耐久 `4/4`、重量 `5`、攻击 `2–5` 等信息，提示框完整位于 1400×900 画面内；Tooltip 内容与本次屏幕边界子项记 `PASS`。悬停前后日志仍有 `ObjectMove`，无法排除正常角色同步，故不据此判定背包区域地图穿点。

证据：`/tmp/qa-r54-a-inventory.png`、`/tmp/qa-r54-a-tooltip-item1.png`、客户端 `client-A.log`；ServerCore `2134312`、QaDecA `2134889`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy 背包标题栏拖动与屏幕边界（2026-12-08）

普通 QaDecA 打开 legacy 背包。拖动前日志位置为 `inv=InventoryDialog@(518,0)`，截图显示窗口顶部被屏幕裁切；只在 `[包袱]` 标题带拖动热区按住并移至画面中央，拖动后截图显示窗口约 `x=512–934, y=125–611`，标题栏完整可见且未出 1400×900 边界。未点击物品或改变资产，背包标题栏拖动与屏幕内约束记 `PASS`。

证据：`/tmp/qa-r55-a-inventory-before-drag.png`、`/tmp/qa-r55-a-inventory-after-drag.png`、`/home/tetsuya/.local/state/zircon-hx90-qa/client-A.log`；`GodotClient/Controls/DXWindow.cs:377-404`；ServerCore `2155046`、QaDecA `2155930`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 Q/W 窗口遮挡后点击置顶（2026-12-08）

普通 QaDecA 同时打开 Q 背包与 W 角色窗。先将背包标题带拖到角色窗上方，截图确认重叠区域由背包显示在前景、角色窗部分位于后方；再点击仍露出的角色窗顶部拖动带，截图确认角色窗回到前景，背包仍保持打开。该轮验证 `BringToFront` 的普通鼠标路径，未点击物品格或改变资产，窗口置顶子项记 `PASS`。

证据：`/tmp/qa-r56-a-qw.png`、`/tmp/qa-r56-a-inventory-over-character.png`、`/tmp/qa-r56-a-character-raised.png`；`GodotClient/Controls/WindowManager.cs:71-100`、`GodotClient/Controls/DXWindow.cs:346-405`；ServerCore `2178299`、QaDecA `2179024`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy 背包滚轮翻页未证实（2026-12-08）

普通 QaDecA 打开 legacy 背包，在网格空白区和右侧锁链热区分别发送滚轮事件。背包始终保持打开，独立拼图对照显示物品网格与锁链滑块没有可辨认位移；差异主要是鼠标/高亮反馈。客户端未给出滚动值日志，源码虽保留至少 30 行并绑定滚轮转发，但本轮未取得运行态翻页证据，滚动条/鼠标滚轮子项记 `BLOCKED`，不判定 BUG。

证据：`/tmp/qa-r57-a-scroll-before.png`、`/tmp/qa-r57-a-scroll-after-grid.png`、`/tmp/qa-r57-a-scroll-after-chain.png`、`/tmp/qa-r57-scroll-montage.png`；ServerCore `2198034`、QaDecA `2198940`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 已穿戴装备 Tooltip 未取得（2026-12-08）

普通 QaDecA 复用 Q 角色窗并尝试进入 F201 扩展装备视图后悬停装备槽。实际运行日志始终只有 F200 `switch view=attribute`，右侧包袱窗口遮住角色窗视图切换按钮；多次点击未产生 `switch view=equipment`，因此未取得已穿戴装备槽的 Tooltip 名称/属性证据。右侧包袱物品路径未重复计入，装备 Tooltip 子项记 `BLOCKED`。

证据：`/tmp/qa-r58-a-equipment.png`、`/tmp/qa-r58-a-equipment-tooltip.png`、`/tmp/qa-r58-a-equipment-correct.png`、`/tmp/qa-r58-a-after-toggle.png`、`/tmp/qa-r58-a-f201-view.png`、`/tmp/qa-r58-a-toggle-attempt.png`、`/tmp/qa-r58-a-f201-raised.png`；客户端 `client-A.log`；ServerCore `2237510`、QaDecA `2237876`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 聊天输入焦点拦截全局快捷键（2026-12-08）

普通 QaDecA 按 Enter 打开聊天输入框，输入 `QW EBP`。截图显示文字完整出现在聊天输入区域；期间没有背包、角色、技能或腰带窗口打开，日志只有正常 `ObjectMove`，没有快捷键窗口或功能请求。按 Escape 取消输入后，截图确认聊天输入关闭、世界与 HUD 恢复，未发送聊天消息。聊天焦点拦截 `Q/W/E/B/P` 全局快捷键子项记 `PASS`。

证据：`/tmp/qa-r60-a-chat-open.png`、`/tmp/qa-r60-a-chat-keys.png`、`/tmp/qa-r60-a-chat-after-escape.png`、客户端 `client-A.log`；`GodotClient/Controls/ChatTextBox.cs:183-198`；ServerCore `2316179`、QaDecA `2316480`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy Ctrl+E 技能条路径矛盾（2026-12-08）

源码默认绑定将 `Ctrl+E` 指向 `MagicBarWindow`，legacy 运行态按 `Ctrl+E` 两次后，拼图显示第一次打开技能书覆盖层、第二次关闭；底部原有 1–6 腰带行未变化，没有独立 12 槽技能条出现。该运行态与源码绑定/legacy 技能条预期不一致，技能条显示/隐藏子项记 `BLOCKED`，不判定 BUG。

证据：`/tmp/qa-r61-a-magicbar-before.png`、`/tmp/qa-r61-a-magicbar-on.png`、`/tmp/qa-r61-a-magicbar-off.png`、`/tmp/qa-r61-magicbar-montage.png`；`GodotClient/Controls/KeyBindManager.cs:110-118`、`GodotClient/Scripts/GameScene.cs:2325-2326`；ServerCore `2341759`、QaDecA `2342475`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy HUD 技能入口未取得可见技能条（2026-12-08）

普通 QaDecA 点击 legacy HUD 右上技能入口（源码 `SkillEntryButton` 相对 MainPanel `(252,2)`，屏幕约 `(1185,22)`）。正确命中后客户端日志出现 `MagicLegacy` Fire school refresh，但前后截图拼图未显示独立新增技能条，也未打开技能书覆盖层；底部原有 1–6 腰带行无可辨认变化。HUD 鼠标技能入口子项记 `BLOCKED`，不把日志刷新当作视觉 PASS。

证据：`/tmp/qa-r62-a-hud-before.png`、`/tmp/qa-r62-a-hud-skill-correct.png`、`/tmp/qa-r62-hud-skill-montage.png`；`GodotClient/Controls/MainPanel.cs:167-178`、`GameScene.cs:5004-5018`；ServerCore `2371834`、QaDecA `2372644`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy 裸 B 技能条显隐未取得可见变化（2026-12-08）

普通 QaDecA 在 legacy UI 按裸 `B` 两次；源码分支 `GameScene.cs:11982-11989` 直接切换 `_magicBar.Visible`，运行日志同时出现 `MagicLegacy` Fire school refresh。三张前后截图及底部 HUD 裁剪拼图中，原有 1–6 技能行位置和外观无可辨认变化，也未出现技能书覆盖层；像素差异来自动态世界/HUD，不能证明技能条显隐。裸 B 技能条显隐记 `BLOCKED`，不判 BUG，独立于 Ctrl+E 与 HUD 鼠标入口子项记录。

证据：`/tmp/qa-r64-a-b-before.png`、`/tmp/qa-r64-a-b-on.png`、`/tmp/qa-r64-a-b-off.png`、`/tmp/qa-r64-b-montage.png`；`GodotClient/Scripts/GameScene.cs:11982-11989`；ServerCore `2433472`、QaDecA `2434575`，7000/3000 已释放；监督器报告两进程退出码 143。
## hx90 legacy F10 HUD 显隐未形成输入闭环（2026-12-08）

普通 QaDecA legacy UI 在确认窗口获得焦点后再次按 `F10` 两次；三张直接截图仍显示底部 HUD、聊天和 1–6 技能行，客户端日志没有 `[Game] HUD 界面: 已隐藏/已恢复显示`，仅出现“地面物品名称: 隐藏”，说明运行态未进入 `ToggleHudVisibility()`。F10 HUD 显隐继续 `BLOCKED`，不把源码入口当 PASS。

证据：`/tmp/qa-isolated-m13-f10-r3-before.png`、`/tmp/qa-isolated-m13-f10-r3-hidden.png`、`/tmp/qa-isolated-m13-f10-r3-restored.png`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m13-f10-r3.log`；`GameScene.cs:469-475,11855-11865`；ServerCore/client 已停止，17000/17001 已释放。另有一轮因 Godot 路径拼写错误在客户端启动前超时，未作为功能证据。
## hx90 legacy F10 HUD 显隐复测仍落入地面名称路径（2026-12-09）

在独立 `Xvfb :109` 上启动唯一 loopback ServerCore 与普通 QaDecA legacy 客户端；三张截图分别记录 F10 前、第一次 F10、第二次 F10。源码 `_Input` 的 F10 分支应在网络门之前调用桌面 `ToggleHudVisibility()`，但客户端日志实际只出现 `地面物品名称: 显示` 与 `地面物品名称: 隐藏`，没有 `[Game] HUD 界面: 已隐藏/已恢复显示`。三张 1600×1000 截图的整体和 HUD 区域像素差均很小，不能证明 HUD 隐藏或恢复；不把读取器对截图的相互矛盾描述当作视觉证据。

未修改设置、资产或数据库；System.db 保持 `511595c3…dda865`，Users.db 为一次性隔离登录写入 `8e498ff8…c78008`。ServerCore、客户端、Xvfb 和 17000/17001 已停止。结论：F10 HUD 显隐继续 `BLOCKED`，新增“F10 与地面物品名称路径冲突/输入归因不稳定”边界，不判 BUG。证据：`/tmp/qa-m13-f10-r4-before.png`、`/tmp/qa-m13-f10-r4-hidden.png`、`/tmp/qa-m13-f10-r4-restored.png`、`client-m13-f10-r4.log`、`server-m13-f10-r4.log`。
## hx90 实际音频输出采样受 PipeWire 节点阻塞（2026-12-08）

本轮先检查宿主音频采样条件：`pipewire.service`、`pipewire-pulse.service`、`wireplumber.service` 均为 active，pipewire/pipewire-pulse/wireplumber 进程及用户 socket 存在；但 `pactl info` 返回 `Connection failure: Connection refused`，`pw-cli` 返回 `failed to connect: Host is down`，且无法列出 sink/source。没有可用音频节点，不能把实际输出静音归因客户端；M13 实际音频输出继续记 `KNOWN_LIMIT`，未启动无效客户端轮次，不登记 BUG。

证据：本机 `pactl info`、`pw-cli info 0`、`systemctl --user is-active pipewire.service pipewire-pulse.service wireplumber.service`；工具不一致已通过 `report_issue` 记录。
## hx90 legacy 阴影混合设置持久化闭环（2026-12-08）

QaDecA 普通 legacy UI 按 `N` 打开设置窗口，在专用临时 `XDG_DATA_HOME` 中确认 `Zircon.ini` 的 `LegacyShadowBlendEnabled=false`。依据运行窗口几何和源码相对坐标 `(148,217)` 点击阴影混合 ON 控件后，独立配置立即变为 `true`；关闭并完整重启普通客户端后再次打开设置窗口，配置仍为 `true`，截图中 ON 状态高亮。设置变更、落盘和重启恢复均有直接证据，该阴影混合持久化子项记 `PASS`。实际音频输出与其它设置项不由此推定。

证据：`/tmp/qa-isolated-m13-persist-r1-open.png`、`/tmp/qa-isolated-m13-persist-r1-after-click.png`、`/tmp/qa-isolated-m13-persist-r1-restart-open.png`；`/tmp/zircon-m00-isolated.VguFtc/client-data-m13-persist-r1/godot/app_userdata/ZirconClient/Zircon.ini`（前后值 false→true，重启后 true）；`client-m13-persist-r1.log`、`client-m13-persist-r1-restart.log`；ServerCore/client 两轮均停止，loopback 端口释放。
## hx90 legacy BGM 开关持久化闭环（2026-12-08）

QaDecA 普通 legacy UI 在专用临时 `XDG_DATA_HOME` 中按 `N` 打开设置窗口，BGM 行初始 ON；依据窗口位置和源码相对坐标 `(148,43)` 点击 OFF 后，独立 `Zircon.ini` 从 `LegacyBgmEnabled=true` 变为 `false`，截图显示 OFF 被选中。完整停止并使用同一临时用户目录重启客户端，再打开设置窗口，配置仍为 `false` 且 OFF 仍高亮。BGM 开关的 UI 状态、落盘和重启恢复记 `PASS`；宿主没有可用 PipeWire sink，因此不把实际声音输出计入通过。

证据：`/tmp/qa-isolated-m13-bgm-r1-before.png`、`/tmp/qa-isolated-m13-bgm-r1-after-click.png`、`/tmp/qa-isolated-m13-bgm-r1-restart-open.png`；`/tmp/zircon-m00-isolated.VguFtc/client-data-m13-bgm-r1/godot/app_userdata/ZirconClient/Zircon.ini`（前后值 true→false，重启后 false）；`client-m13-bgm-r1.log`、`client-m13-bgm-r1-restart.log`；两轮 ServerCore/client 均停止，loopback 端口释放。
## hx90 legacy 效果音开关持久化闭环（2026-12-08）

QaDecA 普通 legacy UI 在专用临时 `XDG_DATA_HOME` 中按 `N` 打开设置窗口，效果音行初始 ON；依据窗口位置和源码相对坐标 `(148,116)` 点击 OFF 后，独立 `Zircon.ini` 从 `LegacyEffectSoundEnabled=true` 变为 `false`，截图显示 OFF 被选中。完整停止并使用同一临时用户目录重启客户端，再打开设置窗口，配置仍为 `false` 且 OFF 仍高亮。效果音开关的 UI 状态、落盘和重启恢复记 `PASS`；宿主没有可用 PipeWire sink，因此不把实际声音输出计入通过。

证据：`/tmp/qa-isolated-m13-sfx-r1-before.png`、`/tmp/qa-isolated-m13-sfx-r1-after-click.png`、`/tmp/qa-isolated-m13-sfx-r1-restart-open.png`；`/tmp/zircon-m00-isolated.VguFtc/client-data-m13-sfx-r1/godot/app_userdata/ZirconClient/Zircon.ini`（前后值 true→false，重启后 false）；`client-m13-sfx-r1.log`、`client-m13-sfx-r1-restart.log`；两轮 ServerCore/client 均停止，loopback 端口释放。
## hx90 legacy BGM 音量滑块持久化闭环（2026-12-08）

QaDecA 普通 legacy UI 在专用临时 `XDG_DATA_HOME` 中按 `N` 打开设置窗口，BGM 音量滑块初始 `LegacyBgmLevel=0`，拇指位于轨道右侧。按源码滑块位置 `(34,96)` 将拇指拖到约本地 x=90 后，独立 `Zircon.ini` 写入 `LegacyBgmLevel=-71`，截图显示拇指移动到轨道左侧；完整停止并使用同一临时用户目录重启客户端，再打开设置窗口，文件仍为 `-71`，截图显示滑块保持左侧低音量位置。BGM 音量 UI、落盘和重启恢复记 `PASS`；宿主没有可用 PipeWire sink，因此不把实际声音输出计入通过。

证据：`/tmp/qa-isolated-m13-bgm-slider-r2-before.png`、`/tmp/qa-isolated-m13-bgm-slider-r2-after-click.png`、`/tmp/qa-isolated-m13-bgm-slider-r2-restart-open.png`；`/tmp/zircon-m00-isolated.VguFtc/client-data-m13-bgm-slider-r2/godot/app_userdata/ZirconClient/Zircon.ini`（`LegacyBgmLevel=0→-71`，重启后 `-71`）；`client-m13-bgm-slider-r2.log`、`client-m13-bgm-slider-r2-restart.log`；两轮 ServerCore/client 均停止，loopback 端口释放。
## hx90 legacy 效果音音量滑块持久化闭环（2026-12-08）

QaDecA 普通 legacy UI 在专用临时 `XDG_DATA_HOME` 中按 `N` 打开设置窗口，效果音音量滑块初始 `LegacyEffectSoundLevel=0`，拇指位于轨道右侧。按源码滑块位置 `(34,170)` 将拇指拖到约本地 x=90 后，独立 `Zircon.ini` 写入 `LegacyEffectSoundLevel=-71`，截图显示拇指移动到轨道左侧；完整停止并使用同一临时用户目录重启客户端，再打开设置窗口，文件仍为 `-71`，截图显示滑块保持左侧低音量位置。效果音音量 UI、落盘和重启恢复记 `PASS`；宿主没有可用 PipeWire sink，因此不把实际声音输出计入通过。

证据：`/tmp/qa-isolated-m13-sfx-slider-r1-before.png`、`/tmp/qa-isolated-m13-sfx-slider-r1-after-click.png`、`/tmp/qa-isolated-m13-sfx-slider-r1-restart-open.png`；`/tmp/zircon-m00-isolated.VguFtc/client-data-m13-sfx-slider-r1/godot/app_userdata/ZirconClient/Zircon.ini`（`LegacyEffectSoundLevel=0→-71`，重启后 `-71`）；`client-m13-sfx-slider-r1.log`、`client-m13-sfx-slider-r1-restart.log`；两轮 ServerCore/client 均停止，loopback 端口释放。
## hx90 legacy 环绕音开关非持久化边界（2026-12-08）

QaDecA 普通 legacy UI 在专用临时 `XDG_DATA_HOME` 中按 `N` 打开设置窗口，环绕音行初始 OFF；按源码相对坐标 `(148,190)` 点击 ON 后，截图显示 ON，但独立 `Zircon.ini` 的 `LegacyAmbienceEnabled` 点击前后都为 `false`。完整停止并使用同一临时用户目录重启客户端，再打开设置窗口，环绕音恢复 OFF。源码该行只更新 `_legacyAmbienceVisualState`，没有调用 `ClientSettings.Save()`；结论为 UI 可切换但不持久化，记 `KNOWN_LIMIT`，不计 PASS。实际音频输出仍未测。

证据：`/tmp/qa-isolated-m13-ambience-r1-before.png`、`/tmp/qa-isolated-m13-ambience-r1-after-click.png`、`/tmp/qa-isolated-m13-ambience-r1-restart-open.png`；`/tmp/zircon-m00-isolated.VguFtc/client-data-m13-ambience-r1/godot/app_userdata/ZirconClient/Zircon.ini`（点击前后及重启后均 `LegacyAmbienceEnabled=false`）；`client-m13-ambience-r1.log`、`client-m13-ambience-r1-restart.log`；源码 `GodotClient/Controls/ConfigDialog.cs:201-206`；两轮 ServerCore/client 均停止，loopback 端口释放。
## hx90 legacy 背包明确空槽点击未观察到地图穿透（2026-12-09）

专用隔离副本中使用普通 QaDecA 打开 legacy 背包；截图确认窗口约 `(516,0)–(799,324)`，选择窗口内明确空槽中心 `(712,218)` 单击一次。点击后背包仍保持打开，空槽显示高亮，HUD 地图坐标仍为 `[311,297]`，角色没有可见位置变化。客户端日志末尾只有周期性 `DataObjectLocation`/`ObjectMove` 同批事件，不能将其归因到该单击；因此本轮只记录“该明确空槽未观察到穿透”，不扩展为整个背包或所有窗口区域 PASS。
## hx90 Ctrl+F 掉落过滤窗口复测未形成可归因证据（2026-12-09）

本轮在专用临时副本和 loopback ServerCore 上以普通 QaDecA 尝试 `Ctrl+F`、输入和 Escape 关闭。窗口基线截图为黑屏；所谓“打开”截图显示与目标 FilterDropDialog 不匹配的管理窗口，不能确认实际客户端窗口句柄/焦点；输入截图没有可辨认的过滤字段，关闭截图又显示世界画面。由于窗口链路和焦点无法一致绑定，本轮不能证明 FilterDropDialog 打开、文本输入、关闭或保存，也不能据此判定 UI 缺陷。

结论：该次复测无效，不新增 PASS/KNOWN_LIMIT/BUG，既有 Ctrl+F 过滤入口状态保持 `BLOCKED`。未点击勾选/保存控件，未改变游戏数据。隔离 System.db 与 Users.db 前后 hash 不变，服务端/客户端停止且目标端口释放。证据：`/tmp/qa-isolated-m13-filter-before.png`、`/tmp/qa-isolated-m13-filter-open.png`、`/tmp/qa-isolated-m13-filter-typed.png`、`/tmp/qa-isolated-m13-filter-closed.png`、`client-m13-filter-live-A.log`、`server-m13-filter-live.log`。
## hx90 GodotClient HUD 入口实机审计（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore 上以普通 QaDecA 运行 `--hud-ui-audit --hud-ui-audit-phase hud`。审计从 HUD 真实命中路径尝试 16 个安全入口，结果 `results.jsonl` 逐项记录 `handlers=1`、命中坐标、窗口打开/关闭、灰块增量和截图；`[HudUi] SUMMARY clicks=16 gray_blocks=0 PASS`。其中 7 项产生窗口响应：`hud_mail→LegacyChatDialog`、`hud_guild→GuildDialog`、`hud_party→GroupDialog`、`hud_menu→ConfigDialog`、`hud_cashshop→CharacterDialog`、`hud_exit→ExitGameDialog`、`hud_logout→LogoutConfirmDialog`（退出/注销仅打开确认框，未确认）；其余入口 `hud_inventory`、`hud_character`、`hud_spell`、`hud_quest`、`hud_group`、`hud_exchange`、`hud_minimap`、`hud_skill_entry`、`hud_belt` 均 `handlers=1` 但 `responded=false`。

结论：新增窄范围 `PASS`：16 个 HUD 入口均有 handler，审计过程新增灰块为 0；窗口响应矩阵仍部分 BLOCKED，不能把自动 summary 的灰块 PASS 扩大为全入口可用 PASS。未确认退出/注销，不改变物品、金币或角色状态。System.db hash 前后保持 `511595c3…dda865`；Users.db 从审计前 `de0fcd4d…8850bd` 变为 `3bbe84a5…f17fe7`，属于一次性副本运行时写入，未触碰 live 数据。用于完整性探针的本机 sqlite3 返回 `file is not a database`，本轮不宣称 Users.db 完整性通过。ServerCore/客户端与目标端口已停止。

证据：`/tmp/qa-m13-hud-audit-r1/results.jsonl`、`/tmp/qa-m13-hud-audit-r1/hud_*.png`、`client-m13-hud-audit-live-A.log`、`server-m13-hud-audit-live.log`、`GodotClient/Scripts/GameScene.HudUiAudit.cs`。
## hx90 GodotClient HUD 窗口控件审计（2026-12-09）

在同一专用临时副本和唯一 loopback ServerCore 上以普通 QaDecA 运行 `--hud-ui-audit --hud-ui-audit-phase windows`。审计枚举并打开 32 个窗口，逐个重开窗口后通过真实 `DXControl._GuiInput → MouseClick` 命中 123 个窗口内控件；结果 `[HudUi] SUMMARY clicks=155 gray_blocks=0 PASS`，`results.jsonl` 记录 32 个 window 行和 123 个 click 行，新增灰块为 0。32 个窗口中 31 个在 800×600 逻辑视口内；`big_map` 矩形为 `(0,0,818,620)`，记高分辨率/逻辑视口裁切边界。

123 次点击中 50 次记录 `no_visible_effect`，涉及空文本按钮、切换控件、需要业务数据的窗口控件和 legacy 控件；该字段只表示截图签名未变化，不能单独判定死按钮或 BUG。其余点击产生画面变化或打开其它窗口。窗口审计本身不执行退出/注销/删除等危险动作；退出日志出现 Godot `CanvasItem`、纹理、字体和 `ObjectDB` 资源泄漏，记运行时清理边界，不把退出码 0 扩大为资源生命周期 PASS。

结论：新增窄范围 `PASS`：32 个窗口均可枚举/尝试打开，123 个安全控件命中路径执行且无灰块；窗口内部可用性仍部分 BLOCKED，`no_visible_effect` 和大地图越界需逐项普通 UI 复核。System.db hash 保持 `511595c3…dda865`；Users.db 保持前轮 `3bbe84a5…f17fe7`，本轮未新增数据库变化。证据：`/tmp/qa-m13-hud-windows-r1/results.jsonl`、`/tmp/qa-m13-hud-windows-r1/win_*.png`、`/tmp/qa-m13-hud-windows-r1/*_b*.png`、`client-m13-hud-windows-live-A.log`、`server-m13-hud-windows-live.log`；ServerCore/客户端已停止且目标端口释放。
## hx90 legacy 效果音开关持久化闭环复测 r02（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 上使用普通 QaDecA、唯一 loopback ServerCore、`Xvfb :136`、新建临时 `XDG_DATA_HOME=/tmp/zircon-m00-isolated.VguFtc/client-data-m13-legacy-sfx-r2`。ServerCore path-check 记录实际 CWD 为该隔离目录、命令为指定 .NET 10 `dotnet ServerCore.dll`，监听仅为 `127.0.0.1:17000/17001`；客户端日志确认从隔离 `client-root/Data/` 加载 System.db。首轮通过已核实的 legacy `N` 设置入口打开 ConfigDialog，排除误按 `O` 的无效尝试；依据 `ConfigDialog@(276,113)` 和源码相对 OFF 热区 `(185,116)` 点击屏幕约 `(481,240)`。

截图直接显示“效果音”从 ON 变为 OFF，`Zircon.ini` 从 `LegacyEffectSoundEnabled=true` 写为 `false`；Escape 后世界和 HUD 恢复。首轮完整退出后立即启动的重登因旧会话尚未释放而停在 `AlreadyLoggedIn`/Ping 循环，未作为持久化结果；停止旧客户端和服务后重新启动同一隔离 ServerCore 与同一临时用户目录，QaDecA 正常 `Login`、`StartGame=Success` 进入世界，重启后读取 `LegacyEffectSoundEnabled=false`，设置窗 OFF 仍高亮。随后用正常 UI 恢复为 `true`，避免留下测试配置。

结论：legacy 效果音开关的正常 UI 切换、配置写入、完整客户端/服务端重启和 OFF 状态回读均 `PASS`；不包含实际可听输出结论，宿主 PipeWire sink 缺失的既有边界继续为 `KNOWN_LIMIT`。System.db 未变化；Users.db 变化属于一次性隔离登录写入。M13 总体仍 `IN_PROGRESS`，计数新增 PASS 1，其他音画、分辨率、滚轮/穿点、键位、过滤和全量窗口可用性边界不外推。

证据：`/tmp/qa-m13-legacy-sfx-r2-config-before-n.png`、`config-off-n.png`、`world-off-n.png`、`restart-config.png`、`restart-config-restored.png`、`/tmp/qa-m13-legacy-sfx-r2-run.txt`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m13-legacy-sfx-r2.log`、`client-m13-legacy-sfx-r2-readback.log`、`server-m13-legacy-sfx-r2-pathcheck.log`；最终 System.db `511595c3…dda865`、Users.db `beb8a983…68f72b`，结束后客户端、ServerCore、Xvfb 与目标端口均清理。
## hx90 legacy 背包网格与锁链滚轮复核 r1（2026-12-09）

在 `/tmp/zircon-m00-isolated.VguFtc` 的唯一 loopback ServerCore 上以普通 QaDecA、独立 `XDG_DATA_HOME=/tmp/qa-m13-scroll-r1-data` 和 `Xvfb :147` 进入默认 legacy UI。客户端从隔离 `client-root/Data/` 加载 System.db 且 `StartGame=Success`。正常按 `Q` 打开角色窗、按 `W` 打开背包，截图确认两窗同时可见，背包在右侧并显示网格与 F280 锁链滚动槽。

在背包网格区域正常发送 3 次滚轮上滚，再在锁链热区发送 3 次滚轮上滚。前后截图均显示角色窗和背包仍打开；可见网格行与锁链滑块没有可辨认位移。客户端没有 ScrollValue 诊断日志，末尾 `ObjectMove` 为周期同步事件，不能归因到滚轮操作。未点击或移动物品，未使用/出售物品，未改数据库。

结论：背包网格和锁链滚轮翻页仍 `BLOCKED`/未证实；不据此判 BUG，也不新增 PASS。证据：`/tmp/qa-m13-scroll-r1-qw.png`、`/tmp/qa-m13-scroll-r1-qw-grid-wheel.png`、`/tmp/qa-m13-scroll-r1-qw-chain-wheel.png`、`/tmp/qa-m13-scroll-r1-run.txt`、`/tmp/qa-m13-scroll-r1-server.log`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m13-scroll-r1.log`。运行后 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` SHA-256 为 `0aa743ca5f38720ddac8ba09d463071a72d77f444b0ea5cd3563167009a8d35b`；17000/17001、ServerCore、GodotClient 和 Xvfb 均已释放。
## hx90 现代键位绑定重绑定与输入路由修复复测 r2（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 唯一 loopback ServerCore 上，以普通 `QaDecA`、`--zircon-ui`、独立 `Xvfb :150` 和 `XDG_DATA_HOME=/tmp/qa-m13-keybind-r2-data` 进入世界。ServerCore 实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`；`strace` 直接记录打开隔离 `Database/System.db` 与 `Database/Users.db`；客户端 `StartGame=Success`，`UiScaler=1.28`。

修复前 r1 已取得可归因失败：`KeyBindDialog` 首行 `MenuWindow` 已被鼠标选中，但普通键盘 `F24`、`F12` 均保持 `[N]`，客户端没有键位更新日志或配置文件。源码路径显示 `GameScene._Input` 先处理全局 Escape/快捷键和可见窗口早退，而自绘 `DXControl` 不使用 Godot 原生键盘焦点，导致 `KeyBindDialog._GuiInput` 未收到重绑定键。

本轮在 `GameScene._Input` 的全局分支前，将按键转发给最上层可见 `KeyBindDialog`；非 Escape 键由对话框消费，Escape 先恢复当前条目再沿统一关闭路径处理。`dotnet build GodotClient/ZirconClient.csproj --no-restore` 成功（0 errors，6 warnings）。修复后普通 UI 打开“配置→界面→快捷键设置”，选中 `MenuWindow`，使用正常键盘输入改为 `Alt+F12`，界面文本从 `[N]` 变为 `[Alt + F12]`；Apply 后隔离用户目录写入 `ZirconKeyBinds.ini`。从确认关闭窗口的世界基线按 `Alt+F12` 打开菜单，证明重绑定动作可触发；随后 Defaults→Apply 将 `MenuWindow` 恢复为 `Key1=78 (N)`、`Alt1=false`。恢复后的关闭窗口基线中 `Alt+F12` 无响应，N 打开菜单。

停止客户端并用同一临时用户目录重启后，`ZirconKeyBinds.ini` 仍回读默认 `N`；再次确认关闭窗口，`Alt+F12` 不打开菜单，N 打开菜单。未执行角色资产、交易或服务端状态操作。该轮将键位重绑定与应用/恢复/跨进程回读记 `PASS 1`；修复前自绘键位窗口吞键记 `BUG-008`，已按原普通玩家路径当场修复并复测为 `FIXED_VERIFIED`。M13 其它窗口可用性、滚轮/穿点、分辨率、音频输出和 legacy 键位边界仍未完成。

证据：`/tmp/qa-m13-keybind-r1-screens/menu-binding-f12.png`、`/tmp/qa-m13-keybind-r1-screens/menu-row-selected.png`、`/tmp/qa-m13-keybind-r2-screens/menu-binding-f12.png`、`/tmp/qa-m13-keybind-r2-screens/menu-alt-f12.png`、`/tmp/qa-m13-keybind-r2-screens/keybind-defaults.png`、`/tmp/qa-m13-keybind-r2-screens/alt-f12-rejected.png`、`/tmp/qa-m13-keybind-r2-screens/n-opens-menu.png`、`/tmp/qa-m13-keybind-r2-screens/readback-alt-f12-final.png`、`/tmp/qa-m13-keybind-r2-screens/readback-n-final.png`、`/tmp/qa-m13-keybind-r2-run.txt`、`/tmp/qa-m13-keybind-r2-server.strace`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m13-keybind-r2.log`、`client-m13-keybind-r2-readback.log`、隔离 `ZirconKeyBinds.ini`。
## hx90 legacy 角色/背包窗口拖动、置顶与逐层 Escape 复核 r1（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 的唯一 loopback ServerCore 上，以普通 `QaDecA`（`Admin=False`）、默认 legacy UI、`Xvfb :155`、独立 `XDG_DATA_HOME=/tmp/qa-m13-window-r1-data` 登录。ServerCore CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`，`strace` 直接记录隔离 `Database/System.db` 与 `Database/Users.db`；`StartGame=Success`，角色 `(316,299)`。

普通按 `Q`、`W` 打开角色窗和背包窗，初始位置约为角色窗 `(0,0)-(240,324)`、背包窗 `(518,0)-(800,324)`。从背包标题栏 `(610,21)` 正常拖到 `(180,100)` 后，背包实际移动到约 `(85,79)-(367,403)`，与角色窗形成可见重叠；在重叠区域依次点击角色窗 `(30,20)`、背包窗 `(180,91)`，截图显示对应窗口交替前置。两窗重新打开后，第一次 Escape 关闭角色窗并保留背包，第二次 Escape 关闭背包并恢复世界/HUD。

结论：新增窄范围 `PASS 1`，覆盖真实背包标题栏拖动、重叠窗口 BringToFront 和逐层 Escape。首次角色窗标题拖动未移动，不把角色窗或所有窗口拖动外推为通过；滚轮、地图穿点、所有窗口和多分辨率仍未验收。全程未点击物品格、未移动/使用资产、未改数据库。结束 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` SHA-256 为 `a4df01b78cd2260d7746b993f7dcb7f11b6bcff4028f98081dfc9c3d555f6f16`；服务、客户端、Xvfb 与目标端口已清理。

证据：`/tmp/qa-m13-window-r1-screens/character-inventory-open.png`、`character-dragged.png`、`before-inventory-drag.png`、`after-inventory-drag.png`、`character-front.png`、`inventory-front.png`、`reopened-qw.png`、`reopened-after-escape1.png`、`reopened-after-escape2.png`、`/tmp/qa-m13-window-r1-run.txt`、`/tmp/qa-m13-window-r1-server.strace`、`/tmp/qa-m13-window-r1-server.log`、`/tmp/zircon-m00-isolated.VguFtc/client-logs/client-m13-window-r1.log`。
## hx90 legacy 背包网格与锁链滚轮复核 r2（2026-12-10）

在 `/tmp/zircon-m00-isolated.VguFtc` 的唯一 loopback ServerCore 上，以普通 `QaDecA`（`Admin=False`）、独立 `XDG_DATA_HOME=/tmp/qa-m13-scroll-r2-data`、`Xvfb :170` 和默认 legacy EI UI 进入世界。ServerCore 实际 CWD 为隔离目录，仅监听 `127.0.0.1:17000/17001`；`strace` 直接记录隔离 `Database/System.db`、`Database/Users.db` 及一次性 `Users.db.TMP`。客户端 `StartGame=Success`，位置 `(318,302)`，从隔离 `client-root/Data/` 加载 System.db。

正常按 `Q`、`W` 打开角色窗和背包，保存基线后在背包网格中心发送 3 次上滚、3 次下滚，再在 F280 锁链热区发送 3 次上滚、3 次下滚。窗口始终可见；像素比较显示网格上滚与基线几乎不变，锁链上滚与基线相同，链条下滚有面板差异，但截图无法稳定证明可见行或滑块发生滚动位移。客户端没有 `ScrollValue`、`LegacyScroll`、`MouseWheel` 或其它滚动诊断；日志新增内容只有周期 `DataObjectLocation`/`ObjectMove`、Ping 和 DayChanged，不能归因于滚轮。未点击、移动、使用、出售物品，也未修改 System.db。

结论：M13 legacy 背包网格与锁链滚轮仍 `BLOCKED`/未证实；不新增 PASS 或 BUG。一次退出操作中 xdotool 的 `escape` 别名未被识别，因此不把客户端正常退出路径记为 PASS；监督服务随后停止并确认无目标进程、无 `17000/17001` 监听。结束隔离 `System.db` SHA-256 为 `511595c3f5709d21f6d771641ce3b5730a556da2e0b1cccfe05ca07b26dda865`，`Users.db` 为一次性登录/运行时写入；未触碰 PC 中文专项工作树。

证据：`/tmp/qa-m13-scroll-r2-world.png`、`/tmp/qa-m13-scroll-r2-qw-baseline.png`、`/tmp/qa-m13-scroll-r2-grid-up.png`、`/tmp/qa-m13-scroll-r2-grid-down.png`、`/tmp/qa-m13-scroll-r2-chain-up.png`、`/tmp/qa-m13-scroll-r2-chain-down.png`、`/tmp/qa-m13-scroll-r2-server.strace`、`/tmp/qa-m13-scroll-r2-data/godot/app_userdata/ZirconClient/logs/godot.log`、`/tmp/qa-m13-scroll-r2-users-after.txt`。

## hx90 legacy K 聊天记录与 F10 HUD 开关入口复核 r30（2026-12-10）

用 `/tmp/zircon-m13-chat-r30`（`System.db` canonical、`Users.db` 取自 r27 快照）启动唯一 loopback ServerCore；普通 `QaDecA`（`402,344`）legacy EI UI、`Xvfb :248`，`strace` 记录本目录数据库、仅监听 `127.0.0.1:17000/17001`。

世界内收到公告消息（`[LegacyChat] receive type=Announcement textLength=19`，HUD 一行）后裸按 `K`：截图无任何独立聊天记录窗口，`LegacyWindowLoc` 各窗口坐标不变、`cht=LegacyChatDialog@(114,76)` 仍为默认位置、`f350Visible=False`，客户端无聊天翻页/历史窗口事件。

裸按 `F10` 两次（切换后再恢复）：两张截图逐像素差异仅 222 px（约 0.05%，来自场景/动画），HUD 布局、血量球、快捷栏、小地图均无显隐变化，未发现 HUD 开关行为。

结论：M13 的 legacy `K` 聊天记录入口与 `F10` HUD 开关在本轮普通客户端上均未触发，记入口/键位 `BLOCKED`，不判缺陷、计数不变。分辨率/UI scale、过滤、货币、技能条、穿点等仍未验收。未使用 GM、协议注入或人工改库；`System.db` 保持 `511595c3…dda865`，一次性 `Users.db` 未变（`0695e7bf…cfccc1`）；服务、客户端、Xvfb 与端口清理，`Alt+Q`/YES `(406,286)` 退出码 0。

证据：`/tmp/qa-m13-chat-r30-a-k.png`、`/tmp/qa-m13-chat-r30-a-f10a.png`、`/tmp/qa-m13-chat-r30-a-f10b.png`、`/tmp/qa-m13-chat-r30-client-A.log`、`/tmp/qa-m13-chat-r30-server.strace`、`/tmp/qa-m13-chat-r30-hashes.txt`。

## hx90 强制 UI scale 2 的背包点击映射 r106（2026-12-11）

普通 QaDecA 现代界面在隔离副本以 `ZIRCON_UI_SCALE=2`、`--window=800x600` 启动；客户端日志记录 `force=2`、`scale=2`、逻辑视口 `1024x768`，实际 X 窗口被调整为 1024x768。打开背包后按截图坐标对首个背包格做鼠标中键，客户端收到 `ItemLock`；周期保存后只读副本显示 `Pork slot=0 flags=Locked`，证明缩放 2 下的槽位命中与锁定落库有效，记窄 `PASS`。

同轮截图显示背包窗口右缘贴住 1024 边界、下缘疑似越过 768，设备槽与底部内容有裁切；该视口是否属于 `ZIRCON_UI_SCALE` 支持范围未定义，本轮不据此登记缺陷，布局完整性仍未验收。M13 计数 +1（该窄项），分辨率切换与设置界面持久化仍未覆盖。

操作前核验 CWD、loopback 监听和数据库打开路径；客户端退出码 0，服务、显示器和端口清理。证据：`/tmp/qa-uiscale-r106-isolation.txt`、`/tmp/qa-uiscale-r106-inv.png`、`/tmp/qa-uiscale-r106-inv-crop.png`、`/tmp/qa-uiscale-r106-locked.png`、`/tmp/qa-uiscale-r106-client.log`、`/tmp/qa-uiscale-r106-readback.txt`、`/tmp/qa-uiscale-r106-server.strace`、`/tmp/qa-uiscale-r106-hashes.txt`。

## hx90 设置界面音效项跨客户端重启持久化 r142（2026-12-11）

普通 QaDecA 现代界面按 `O` 打开配置窗口，切到「声音」页：将「后台播放声音」由勾选改为未勾选，并把音乐音量滑块拖到约 63%。客户端目录 `Zircon.ini` 立即写入 `SoundInBackground=false`、`MusicVolume=63`。

退出客户端后用同一数据目录重启并重新登录，再次打开配置→声音页：勾选框保持未勾选，音乐音量滑块位于约 60% 位置，`Zircon.ini` 仍为 `SoundInBackground=false`、`MusicVolume=63`。该轮证明两项设置写入与跨进程读取有效，记窄 `PASS`；未验证实际音量输出、静音项、分辨率与全屏切换，M13 计数 +1。

操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务与端口清理。证据：`/tmp/qa-settings-r142-isolation.txt`、`/tmp/qa-settings-r142-sound.png`、`/tmp/qa-settings-r142-after-restart.png`、`/tmp/qa-settings-r142-before-restart.ini`、`/tmp/qa-settings-r142-client.log`、`/tmp/qa-settings-r142-server.strace`、`/tmp/qa-settings-r142-hashes.txt`。

## hx90 货币窗口与掉落过滤窗口 r143（2026-12-11）

普通 QaDecA 现代界面按 `Ctrl+C` 打开货币窗口，显示贡献点 0、声望 0、游戏金币 0、金币 715、狩猎金币 1，与当前存档金币一致；可关闭，记货币窗口显示窄 `PASS`。

随后按 `Ctrl+F` 打开掉落过滤窗口，窗口含「Filter 1」至「Filter 10」十个输入框与「保存」按钮；在 Filter 1 键入 `Pork` 后点击保存，窗口文本保留，但客户端目录 `Zircon.ini` 未出现对应条目。因未确认过滤条目的落盘位置与实际掉落过滤效果，该部分只记观察，不增加 PASS；实际过滤行为、重启保留与清空操作仍未验收。M13 计数 +1。

操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务与端口清理。证据：`/tmp/qa-currencyfilter-r143-isolation.txt`、`/tmp/qa-currencyfilter-r143-currency.png`、`/tmp/qa-currencyfilter-r143-filter2.png`、`/tmp/qa-currencyfilter-r143-client.log`、`/tmp/qa-currencyfilter-r143-server.strace`、`/tmp/qa-currencyfilter-r143-hashes.txt`。

## hx90 游戏分辨率切换与跨重启生效 r157（2026-12-11）

普通 QaDecA 现代界面按 `O` 打开配置→游戏页，将「游戏分辨率」由 `1280 x 768` 改为 `1024 x 768`；窗口几何立即从 `1280x768` 变为 `1024x768`，客户端目录 `Zircon.ini` 写入 `GameSize=Vector2i(1024, 768)`。

退出客户端后不带 `--window` 重启，仍以 `1024x768` 启动并进入游戏，`Zircon.ini` 保持相同值。该轮证明分辨率切换即时生效且跨进程持久化，记窄 `PASS`；未验证全屏/无边框组合、超出显示器高度的其他档位与缩放输入映射，M13 计数 +1。

操作前核验 CWD、loopback 监听及数据库打开路径；客户端退出码 0，服务与端口清理。证据：`/tmp/qa-res-r157-isolation.txt`、`/tmp/qa-res-r157-game.png`、`/tmp/qa-res-r157-options.png`、`/tmp/qa-res-r157-before-restart.ini`、`/tmp/qa-res-r157-client.log`、`/tmp/qa-res-r157-server.strace`、`/tmp/qa-res-r157-hashes.txt`。

## hx90 legacy HUD 聊天 PageUp/PageDown 翻页 r194（2026-12-12）

普通 QaDecA 在 loopback 隔离副本登录后，通过普通聊天输入发送 `ChatPage04`–`ChatPage08` 五条测试文本。客户端日志确认五条普通聊天均被服务端回送，聊天记录文件也保存了完整文本。

HUD 底部聊天面板在初始状态显示 `ChatPage05`–`ChatPage08`；按一次 PageUp 后显示较早的一组 `ChatPage04`–`ChatPage07`；再按 PageDown 返回 `ChatPage05`–`ChatPage08`。因此本轮仅将 HUD 聊天单行翻页记窄 `PASS`。独立 F350 聊天弹窗及其大段历史页边界未覆盖，不将 HUD 证据扩大到该路径。

证据：`/tmp/zircon-m13-chat-r194.9O4qts/resource-gate.log`（11 个连续合格样本）、`server-cwd-final.txt`、`listen-final-before.txt`、`listen-final.txt`、`strace-db-bind.txt`（仅 loopback `127.0.0.1:17000/17001`，且打开本轮隔离 `System.db`/`Users.db`）、`01-login.png`、`02-chat-open.png`、`03-chat-messages.png`、`04-chat-pageup.png`、`05-chat-pagedown.png`、`Chat Logs.txt`、`client.log`、`server.log`、`database-hashes-final.txt`、`evidence.sha256`。System.db SHA-256 保持 `511595c3…dda865`；Users.db 为本轮一次性副本。客户端、ServerCore、Xvfb 已停止，17000/17001 无监听。

## hx90 legacy F350 聊天窗口前置未形成 r195（2026-12-12）

普通 QaDecA 在一次性 loopback 隔离副本中登录成功，连续发送 25 条短测试文本；客户端日志确认普通聊天消息持续回送，消息记录文件保存了 `F350Line05`–`F350Line25`。本轮先按 `R`，再按 Escape 释放底部聊天输入焦点后再次按 `R`，两次均未产生 `LegacyOpen`，运行日志中的 `f350Visible` 始终为 `false`；输入仍由底部 `ChatTextBox` 接管。因此没有取得独立 F350 弹窗、其滚动条或 PageUp/PageDown 的有效运行态证据，记 `BLOCKED`，不判产品缺陷，也不改变 M13 计数。

资源门保存 11 个连续合格样本；ServerCore 实际 CWD 为本轮临时目录，仅监听 `127.0.0.1:17000/17001`，strace 打开本轮隔离 `System.db`/`Users.db`。System.db SHA-256 保持 `511595c3…dda865`；客户端、ServerCore、Xvfb 已停止，目标端口无监听。

证据：`/tmp/zircon-m13-f350-r195.KEfxFY/resource-gate.log`、`server-cwd.txt`、`listen.txt`、`strace-db-bind.txt`、`client.log`、`server.log`、`01-world-before.png`、`02-f350-open.png`、`03-f350-bottom.png`、`04-f350-pageup.png`、`05-f350-pagedown.png`、`06-f350-after-escape-r.png`、`Chat Logs.txt`、`database-hashes-final.txt`、`evidence.sha256`。

## 2026-12-20 continuous route handoff

- No new full UI audit or resolution sweep was run after M12. Existing evidence remains authoritative: settings/audio/keybind/window/escape and scaled UI narrow passes, plus BUG-008 fixed verification; full control sweep, independent chat popup, audio/visual and resolution matrix remain partial.
- No new M13 result is claimed. Continuing to M14.
