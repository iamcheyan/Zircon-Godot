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
