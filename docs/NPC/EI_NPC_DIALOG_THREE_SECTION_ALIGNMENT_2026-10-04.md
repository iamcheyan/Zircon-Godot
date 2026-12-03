# EI 原版 NPC 对话框三段式拉伸与左对齐排版对齐报告 (2026-10-04)

## 1. 概述与问题背景

在对 Zircon 的 NPC 对话框重构过程中，前序版本存在严重偏离原版 EI 规范的问题：
1. **背景单图拉伸变形**：将 `GameInter.wil` 帧 1100 作为固定/单张拉伸背景，造成边框失真拉伸。
2. **错误引入横条菜单**：将帧 1101（原为中段 18px 拼接行）误解为菜单选项的底色条（`LegacyMenuStrips`），在对话框内画出突兀的黑色横条，遮挡文字。
3. **死板双列切分排版**：无条件将整个对话框划分为左侧 135px 头像区和右侧 229px 正文区，导致大量普通商贩/功能 NPC（如肉铺老板）在没有头像的情况下，正文被严重推挤到右半边，左半边留有大片黑色死区。
4. **关闭按钮悬浮脱节**：将原版底段帧 1102 自带的烤制圆圈关闭按钮【✕】脱节，额外放置浮动关闭按钮且位置错乱（甚至漂浮在左下角）。
5. **换页滚动未复位**：NPC 脚本翻页时（如点击选项后进入子菜单）未重置滚动位置，导致切换至短页面时文本被推至可视区域上方。
6. **子面板重叠**：购买、修理、高级修理等子面板在三段式高度变化后，未能动态定位在主对话框底部，造成界面穿插重叠。

---

## 2. 原版 EI 事实与素材分析

经对照原版 Mir3 客户端反编译代码（`FState.pas:6960`、`0x440630`）及 `GameInter.wil` 原始资源分析：

| 帧索引 | 尺寸 | 原版语义与作用 |
|---|---|---|
| **Frame 1100** | 384 × 138 | **顶部 Header**：包含顶部雕花边框、左上/右上包角，底部开口无封底。 |
| **Frame 1101** | 384 × 18 | **中段 Middle 行**：木板质感与左右边框，步进高度为 `18px`（`0x12`）。根据实际正文行数（0..6 行）动态循环绘制平铺。 |
| **Frame 1102** | 384 × 44 | **底部 Footer**：包含底部边框、左下/右下包角，右下角位置原生带有圆圈关闭按钮【✕】。 |

### 选项渲染与文字样式
- 原版 NPC 对话框选项**绝无**黑色矩形背景底条。
- 选项文字为**金色**（或黄色），带有下划线（Underline）；鼠标悬停时高亮为**红色**并保留下划线。

---

## 3. 架构重构与核心修复

### 3.1 三段式动态平铺渲染 (`NPCDialog.cs`)
- 放弃 `StretchImage = true` 单图缩放方式，使用组合式贴图与原生步进平铺：
  - 顶段 `F1100`：坐标 `(0, 0)`，尺寸 `384 × 138`。
  - 中段 `F1101`：起始 `Y = 138`，按内容高度计算行数 `rowCount = Math.Clamp(extraRows, 0, 6)`，循环平铺绘制 `rowCount` 次。
  - 底段 `F1102`：紧接中段底部 `footerY = 138 + rowCount * 18`，绘制尺寸 `384 × 44`。
  - 整体对话框尺寸动态更新：`Size = Vector2(384, 138 + rowCount * 18 + 44)`。

### 3.2 自适应头像与自然左对齐排版
取消硬编码双列机制，改为自适应内容检测：
- **检测逻辑**：
  1. 正文内包含 `{NPCIMG/<index>}` 特殊标记；或
  2. `GameScene.Game.CurrentNPCInfo?.FaceImage > 0`。
- **布局规则**：
  - **有头像模式**：
    - 头像控件 `_faceImage` 启用并定位于 `(25, 20)`；
    - 文本控件 `_text` 定位于 `(135, 20)`，排版宽度为 `229px`，段落自然**左对齐**。
  - **无头像模式（普通商贩/对话）**：
    - 头像控件 `_faceImage` 隐藏；
    - 文本控件 `_text` 定位于 `(20, 20)`，排版宽度全宽扩展至 `344px`，段落自然**左对齐**，左侧无任何死区。

### 3.3 选项下划线与去除黑条 (`NPCTextControl.cs`)
- 彻底移除 `DrawLegacyMenuStrips`、`LegacyMenuStrips` 及 `StripsOnly` 逻辑，杜绝黑色横条遮挡。
- 在 `DrawControl` 中恢复选项文本下划线渲染，正常状态下为黄色/金色下划线，悬停时转换为红色下划线。

### 3.4 原生关闭按钮与换页滚动修复
- **关闭按钮**：取消独立浮动外观，改为覆盖在 `F1102` 右下角原生圆圈关闭钮上方的透明热区 `(342, footerY + 8)`（尺寸 `28 × 28`）。
- **换页复位**：在 `ShowPage` 切换对话页面时，强制执行：
  ```csharp
  _scrollLine = 0;
  _text.Position = Vector2.Zero;
  _scroll.Value = 0;
  ```
  保证所有页面打开时从第一行开始渲染。
- **子面板联动**：交易面板（`_goods`）、修理面板（`_repair`）、高级修理（`_advanced`）相对坐标统一设定为 `(0, (int)Size.Y)`，紧贴当前对话框底部展开，杜绝错位和重叠。

---

## 4. 验证与测试结果

### 4.1 编译验证
- 执行 `dotnet build GodotClient/ZirconClient.csproj`：0 个错误，0 个新增警告。

### 4.2 单元与布局自动化审计
- 运行 `godot-mono --headless --path GodotClient -- LegacyHudLayoutLab.tscn --legacy-audit`：
  - 全套 HUD/对话框布局审计通过（`character=True inventory=True magic=True horse=True npc=True ...`）。
- 运行 `godot-mono --headless --path GodotClient -- LegacyHudLayoutLab.tscn --legacy-npc-selftest`：
  - `[NpcF1100SelfTest] PASS failures=0`。
  - 无头像商贩及带头像剧情两种场景均通过渲染比对校验。

### 4.3 渲染验收截图
1. [.artifacts/npc-f1100-acceptance-2026-09-25/npc-f1100-self-01-open-top.png](https://github.com/iamcheyan/Zircon-Godot/blob/a4433fc626b148b7db0b080d2d67a8d035b26b91/.artifacts/npc-f1100-acceptance-2026-09-25/npc-f1100-self-01-open-top.png)：
   - 包含头像的长文本 NPC，中段 F1101 动态平铺，右侧正文左对齐排版整齐，金色选项带下划线。
2. [.artifacts/npc-f1100-acceptance-2026-09-25/npc-f1100-self-06-no-portrait.png](https://github.com/iamcheyan/Zircon-Godot/blob/a4433fc626b148b7db0b080d2d67a8d035b26b91/.artifacts/npc-f1100-acceptance-2026-09-25/npc-f1100-self-06-no-portrait.png)：
   - 无头像肉铺老板，正文从 `X=20` 起排版，全宽 344px 紧凑自然，消除左侧大块黑斑。
