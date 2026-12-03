# EI 复古选角界面运行取证 — 2026-09-28

## 范围与环境

- 通过仓库推荐入口 `login_game.sh test` 启动，复古界面参数保持开启；使用已运行的隔离测试服务，不重启服务端，不连接开发用默认服务。
- 服务端 `Users.db` 在测试前确认与默认服务端数据库不同；本轮没有创建、删除角色，也没有进入游戏世界。
- 登录响应成功，服务端返回 3 个角色；EI 选角页展示两个槽位。此轮实际切换并验证了前两个槽位，第三个角色的显示/翻页行为未验证。
- 两张截图均为 800×600 客户端窗口；复古游戏画布为左上角 640×480，周边空白区域保留在截图中，没有裁剪。

## 截图

1. [01-slot0-initial.png](https://github.com/iamcheyan/Zircon-Godot/blob/a4433fc626b148b7db0b080d2d67a8d035b26b91/screenshots/ei-legacy-character-selection-2026-09-28/01-slot0-initial.png) — 登录后停留在选角页，初始选中第一个槽位。
2. [02-slot1-selected.png](https://github.com/iamcheyan/Zircon-Godot/blob/a4433fc626b148b7db0b080d2d67a8d035b26b91/screenshots/ei-legacy-character-selection-2026-09-28/02-slot1-selected.png) — 点击第二个槽位后仍停留在选角页；两个名称标签的亮/暗颜色互换，确认选择状态已切换，未触发“开始游戏”。

## 结果与限制

- **人物选择：鼠标槽位交互观察到切换；视觉/动画 parity 未通过/未验证**。这两张截图只
  证明槽位标签颜色随点击切换，**不是原版 EI 参照**，也不构成尺寸/位置/动画 parity 证据
  （2026-09-28 第二轮实读反汇编后确认：此前的帧段/坐标取值与原版不符，见
  `docs/EI_CHARACTER_SELECT_ANIMATION_PARITY_2026-09.md` §6；修正后的实机取证见
  同目录 `godot-offline-preview-2026-09-28/`）。
- **未测试**：创建、删除、进入游戏及第三个角色的呈现。
- 运行日志显示 EI 复古布局/F50 洞窟背景已应用；部分缺失的 UI 图库仍按现有逻辑回退到客户端标准图库。本证据不代表所有 UI 贴图都来自 EI 原始素材。
- 本次启动发现仓库中的 `Server.ini` 为 UTF-16，启动脚本原先用文本 `grep` 解析会提前退出。脚本已改为兼容 UTF-16/UTF-8，并增加隔离客户端端口与停留选角屏的选项；`bash -n`、参数拒绝检查、`git diff --check` 均通过。
