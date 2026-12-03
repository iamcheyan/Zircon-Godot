# 换装与已穿标记：部署前验证

日期：2026-11-25。用户要求部署到 TG5040、多轮操作测试、推送真机截图供仓库验收。

## 当前状态

**尚未部署，尚无本轮真机截图。** Debian 本机 ADB（5037/5038）列表为空；上次连接设备的 hx90 当前离线，配置的 `pjos-tg5040` SSH `127.0.0.1:2222` 返回 `ECONNREFUSED`。在连接恢复前未修改掌机或存档。

下面的图片是 **本地 Godot/OpenGL 640×360 离线夹具渲染**，不是 TG5040 图，也不代表联机穿戴/卸下完成。

## 验证版本与包

源码：`7f5ad2c1d6a72e24c90dbaeb83ca015e6f7fde82`。从独立干净 worktree 构建，不混入工作区的旧 HUD、手札、按键等未提交修改。

- 客户端构建成功：0 错误，6 条既有警告。
- ARM64 fbdev 导出成功，无导出错误；可执行文件尾 `GDPC`，配套运行文件 197 个。
- `Mir2eiClient` SHA-256：`730dad1a29a1583a7d3857de911b823032eaeb061fd75ff9915705e2f3ff3ed5`。
- `ZirconClient.dll` SHA-256：`9062ed2d5c7e52203ebafe218ca590f3c771009ecccf78cfbed56576f40b1661`。
- 本地包与详细日志位于 `.artifacts/tg5040-equipment-7f5ad2c1/`，不提交二进制包或运行数据。

## 自动检查

以下检查在该源码版本的独立 worktree 执行，共 154 条 PASS：

| 检查 | PASS 数 | 覆盖 |
|---|---:|---|
| HandheldEquipmentSwitchChecks | 16 | 按部位候选、空头盔/鞋子、等级/职业/性别/负重原因、不可穿不发包、左右戒指目标、保留卸下、旧选择失效 |
| HandheldEquippedMarkersChecks | 9 | 实际穿戴实例标记、同名备用件不标、部位详情、卸下刷新、重复数组引用去重 |
| HandheldBagFootprintChecks | 95 | PC 多格对照、长武器、分页不截断、相邻不重叠、底栏宽度 |
| HandheldJournalExitChecks | 8 | 系统页退出入口、确认默认取消、返回 |
| HandheldActionIntegrationChecks | 26 | 动作配置、输入门控与按角色保存 |

## 图像证据

1. [换装候选列表（本地）](https://github.com/iamcheyan/Zircon-Godot/blob/a4433fc626b148b7db0b080d2d67a8d035b26b91/Tools/trimui-tg5040/evidence/equipment-switch-2026-11-25/equipment-switch-local.png)：人物页选择空头盔位，A 打开候选，上下选择；需 30 级的头盔在 10 级角色上灰显并标原因，A 不发送请求，B 返回装备页。

2. [已穿戴标记与同名备用件（本地）](https://github.com/iamcheyan/Zircon-Godot/blob/a4433fc626b148b7db0b080d2d67a8d035b26b91/Tools/trimui-tg5040/evidence/equipment-switch-2026-11-25/equipped-markers-local.png)：一件衣服有「已穿」角标，同款备用件无标记；计数区分背包与身上展示项。夹具未连接服务端，卸下入口显示当前无法操作，不是实机卸下通过。

## 部署前发现

提交源码版仍为旧的绿色/双行顶部，而之前展示的深灰紧凑顶部在未提交工作区中。**已发现样式差异，不能把当前导出包宣称为最终掌机视觉验收版本。** 在明确选择/整理正确 UI 源码并再次验证前，不应覆盖掌机现有 UI。

## 真机待验收

连接恢复后：核实设备身份及活动路径 → 正常退出客户端并等待其服务端保存 → 备份客户端/启动脚本/当前数据库 → 校验新包 → 仅换客户端不覆盖数据库 → 由 MainUI 原生启动入口启动 → 核对进程 DLL 哈希、一个显示所有者 → 操作测试与逐帧截图。

- 空头盔和空鞋子选装；服务器回应后确认穿戴状态。
- 已有装备替换；被替换件回背包，标记只指向真正穿戴实例。
- 不可穿戴候选灰显、原因可读、无错误发包/物品变化。
- X 卸下、B 返回、重开手札，标记及数量更新；同名备用件不误标。
- 重登绑定/物品状态保持，PC 界面不启用掌机专用控件。

真机完成前不写“已部署/实机通过”。
