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
