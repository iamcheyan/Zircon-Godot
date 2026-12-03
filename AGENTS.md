# AGENTS.md — Zircon 智能体协作指引

本文件供所有智能体（AI agent）在 Zircon 仓库工作时参考。

## 查找文档与资料

**重要：需要找文档、研究资料、历史结论、交接说明时，优先去以下目录：**

1. **`/home/tetsuya/development/Mir3-Research/docs/`** — 原版客户端逆向研究、资源解码、
   地图审计、UI 证据、渲染对比、问题排查等**所有研究文档**都集中在这里。
   包括但不限于：
   - `MAP_TILE_DESERTED_MINE_BUG.md` — 矿区/僵尸洞地面贴图问题完整分析（含终局裁决）
   - `GODOT_RENDERING_AUDIT.md`、`RENDER_PARITY_AUDIT_*.md` — 渲染对比审计
   - `AGENT_HANDOFF_PARITY_GOAL.md`、`OPERATION_PARITY_*.md` — 交接文档
   - `docs/database/`、`docs/notes/`、`docs/handoffs/`、`docs/research/` — 子目录分类
   - `Tools/` — 解码/审计工具（`Tools/common/wilsdk.py` 为 WIL/WIX 解码库，
     `Tools/maps/` 为地图工具）

2. **本仓库 `docs/`** — Zircon 自身项目文档（修复记录、迁移文档、部署说明）：
   - `MAP_FORMAT_COMPARISON.md` — .map 格式对比（Zircon .Zl vs NAS .wil）
   - `MAGIC_FULL_AUDIT.md`、`MAGIC_GROUND_EFFECT_FIXES.md` — 魔法特效审计
   - `REMOTE_SERVER_AND_CLIENT_SETUP.md` — 服务器部署说明
   - `Docs/`（大写）— 其它临时分析文档

3. **Mir3-Research 环境变量约定**（工具脚本依赖）：
   ```bash
   export MIR3_EI_ROOT=/home/tetsuya/mir2ei
   export MIR3_MUD3_ROOT=/home/tetsuya/NAS/TMP/Mud3
   # ⚠ 该路径需要先挂载 NAS。2026-10-18 实测两台机器上都不存在（NAS 未挂载）→
   #   依赖 MUD3 源的任务（如从原版脚本恢复 NPC 对话，工具见 Mir3-Research/Tools/NpcMover）
   #   会因此阻塞；动手前先确认路径可用。
   export MIR3_ZIRCON_ROOT=/home/tetsuya/development/Zircon
   ```

## 客户端与一键启动

所有客户端运行资源统一存放于 `/home/tetsuya/mir2ei`（NVMe 本地高速存储，无网络延迟）：
- 启动游戏：`cd /home/tetsuya/mir2ei && ./login_game.sh`（或 `./start.sh`）
- 重启全套：`cd /home/tetsuya/mir2ei && ./login_game.sh all`
- 资源软链：`Zircon/Debug/Client` -> `/home/tetsuya/mir2ei`

## 掌机包（TrimUI Smart Pro / TG5040）

掌机版是独立打包，不改桌面启动路径：`Tools/trimui-tg5040/`（详见该目录 `README.md`）。

- 包部署在卡上 `/mnt/SDCARD/Apps/Zircon`；启动器里多一张 Zircon 封面卡。
- 点卡片 → 运行时 `LAUNCH zircon` → `System/compat/bin/pocketjs-native-launch` 写
  `System/pocketjs/active=@zircon` 并交出屏幕 → `trimui/app/MainUI` 跑 `Apps/Zircon/launch.sh`
  （自包含 ARM64 ServerCore + Godot 客户端，自动登录并自动建号建角）。
- 构建：`dotnet publish ServerCore -r linux-arm64 --self-contained` + Godot arm64 导出 +
  `bun Tools/trimui-tg5040/launcher/repack-launcher.ts`（给现有 boot.pocket 加卡，
  identity/plan/pak/profile hash 逐字节不变）。
- 部署：`ADB_SERIAL=<serial> Tools/trimui-tg5040/deploy.sh`（自动备份 boot.pocket 与 MainUI）。
- **掌机显示后端**：已通过自编译 Godot 4.6.3 `fbdev` DisplayServer 上屏；设备运行
  `--display-driver fbdev --rendering-driver opengl3_es`，内部 640×360、物理 1280×720。
  EGL pbuffer 离屏渲染后回读写 `/dev/fb0`，默认 `ZIRCON_FBDEV_RENDER_SCALE=2`。
- **掌机界面**：`ZIRCON_HANDHELD=1` 启用掌机输入层；Start/F10 在默认 HUD 与紧凑掌机
  HUD 间切换。方向键上/下打开技能/腰带选择器，左摇杆移动、右摇杆选目标；桌面端
  不进入这些分支。

## 测试账号

```bash
godot-mono --path /home/tetsuya/development/Zircon/GodotClient -- --server 127.0.0.1 --port 7000 --user test@test.com --pass test123 --char TestHero --window

# 连接 82 远程服务端时改为：
# godot-mono --path /home/tetsuya/development/Zircon/GodotClient -- --server 192.168.3.82 --port 7000 --user test@test.com --pass test123 --char TestHero --window
```

- 账号：`test@test.com`，密码：`test123`，角色：`TestHero`
- 用途：登录本地/远程测试服务器进行游戏内验证
- 构建客户端：`cd /home/tetsuya/development/Zircon && dotnet build GodotClient/ZirconClient.csproj`
  （注意必须在仓库根目录执行，`~` 下找不到项目文件）
- GM 权限：**该账号 `Admin = True`（永久 GM）**，可直接使用所有 `@` 管理命令；
  另外服务器支持 `MasterPassword` 机制（非邮箱格式登录名 + 主密码 → TempAdmin），
  详见 `ServerLibrary/Envir/SEnvir.cs` Login 逻辑

## GM 命令（管理员权限）

**用法**：游戏内聊天框直接输入，`@` 开头 + 空格分隔参数。
命令定义在 `ServerLibrary/Envir/Commands/Command/Admin/`，仅 `Account.Admin` 或
`TempAdmin` 可用（`AdminCommandHandler.IsAllowedByPlayer`）。

### 传送类

| 命令 | 用途 | 示例 |
|------|------|------|
| `@move 地图  x  y` | 传送到地图指定坐标（省略坐标=随机点） | `@move D202`、`@move D202 54 287` |
| `@goto 角色名` | 传送到某角色身边 | `@goto TestHero` |
| `@recall 角色名` | 把某角色拉到身边 | `@recall TestHero` |

### 角色/状态类

| 命令 | 用途 | 示例 |
|------|------|------|
| `@level 数字` | 设置等级 | `@level 50` |
| `@addstat 属性 值` | 加属性点 | `@addstat` |
| `@giveSkills` | 给技能 | `@giveSkills` |
| `@levelSkill` | 技能升级 | `@levelSkill` |
| `@levelWeapon` | 武器升级 | `@levelWeapon` |
| `@gamemaster` | 切换 GameMaster 模式（怪物不主动攻击） | `@gamemaster` |
| `@superman` | 超人模式（无敌） | `@superman` |
| `@observer` | 观察者模式 | `@observer` |
| `@resetDiscipline` | 重置修炼 | `@resetDiscipline` |
| `@removePKPoints` | 清除 PK 值 | `@removePKPoints` |

### 物品/生成类

| 命令 | 用途 | 示例 |
|------|------|------|
| `@make 物品名` | 刷物品到背包 | `@make 金创药` |
| `@giveHorse` | 给马 | `@giveHorse` |
| `@monster 怪物 [数量]` | 刷怪（注意：**不是** `@spawn`） | `@monster GhostSorcerer 5` |
| `@setCompanionLevel/Stat` | 宠物等级/属性 | `@setCompanionLevel` |
| `@setHermitStat` | 隐士属性 | `@setHermitStat` |

### 服务器管理类

| 命令 | 用途 | 示例 |
|------|------|------|
| `@kick 角色名` | 踢人下线 | `@kick TestHero` |
| `@ban 账号 天数 原因` | 封禁 | `@ban` |
| `@chatban` | 禁言 | `@chatban` |
| `@clearIPBlocks` | 清空 IP 封禁 | `@clearIPBlocks` |
| `@reboot` | 重启服务器 | `@reboot` |
| `@createGuild` | 创建公会 | `@createGuild` |
| `@giveGameGold` | 发游戏金币 | `@giveGameGold` |
| `@takeGameGold` | 扣游戏金币 | `@takeGameGold` |
| `@promoteFame` | 提升声望 | `@promoteFame` |

### 常用矿区传送（测试用）

> 数据库已于 2026-10-03 做「经典纯净」清洗（见
> `docs/DATABASE_CLASSIC_PURITY_CLEANUP_PLAN.md`），部分地图已从 `System.db`
> 移除。**传送前先用下面的命令确认地图仍登记在库里**，否则服务端会回
> `Could not find map with index: <名>`（客户端不会切图）。

```
@move D202    ← 废矿2层（Deserted Mine Lv 2）
@move D203    ← 废矿3层（Deserted Mine Lv 3）

# 已随清洗移除、现在不可用：D201（废矿1层）、D101（比奇矿洞1层）
# 查当前可用地图：见 `System.db` 的 MapInfo 表（客户端库与服务端库必须一致）
```

## 工作约定

### 开发-测试分工与提交纪律（重要，所有流程都按这个来）

- **开发只在 82（debian，本机）进行**；其他机器一律只做测试，不在这台机上开发。
- **每次工作改完，立刻 commit + push**。其他机器靠拉取已提交代码测试；
  不提交，它们就永远看不到改动。
- 测试链路（测试机执行 `bash login_game.sh remote 192.168.3.82`）：
  - **服务端**：SSH 到 82，从 `82:/home/tetsuya/development/zircon` 的**工作区**构建并重启。
    未提交的服务端改动**也会生效**。
  - **客户端**：在测试机上 `git fetch ssh://debian/home/tetsuya/development/zircon/.git master`
    后本地构建，**只包含已提交的代码**。未提交的客户端改动在测试机上完全看不到。
  - 结论：只改服务端可以立即远程测；**只要动了 `GodotClient/`（客户端），就必须先提交**。
- `login_game.sh remote` 只检查**测试机**工作区是否干净（脏则拒绝运行），
  **不检查 82 的工作区**。因此 82 上忘记提交时，表现就是"改完测试机毫无变化"。
- 提交前先确认提交版能构建，且不含无关 WIP：
  - `git worktree add /tmp/<name> HEAD && (cd /tmp/<name> && dotnet build GodotClient/ZirconClient.csproj)`
  - `GameScene.cs` 等文件常有他任务/他人在改的内容；只 stage 本次任务的 hunk
    （`git diff` 过滤出本任务的 hunk 后 `git apply --cached`），不要把别人的 WIP 一起提交。
- 推送远程是 `origin`（iamcheyan/Zircon fork）；`upstream` 是 Suprcode/Zircon，**只读，不要推**。
- 不要触碰原版 `Client/` 源码（除非通过 `NoColourKey` 机制等明确手段）
- 用 `dotnet build GodotClient/ZirconClient.csproj` 验证 Godot 端修复
- 用 `hub` 启动/停止服务（`zircon-dev`、`zircon-server`）
- commit 信息用中文，遵循仓库现有风格
- 切勿泄露个人信息或 API keys

## 验证深度约定（防"编译通过但逻辑全错"）

**教训记录**：
- 2026-08-11 `SelectScene.cs`：注释与 `if` 写在同一行，导致自动登录逻辑被整体注释掉——
  客户端停在选人界面，服务器看不到 StartGame。`dotnet build` 通过（注释后语法仍合法），
  只有跑完整登录流程才暴露。
- 2026-08-11 沙巴克移植：中层/前景索引 `-1/+1` 双重偏移，离线渲染验证用了同样错误的
  约定所以"验证通过"，实际游戏墙体缺口。工具逻辑错误必须用**独立于工具的正确约定**验证。

**强制规则**（任何涉及登录/进游戏/地图渲染的改动）：

1. **行为验证 ≥ 编译验证**：`dotnet build` 通过只证明语法正确，不证明逻辑正确。
   涉及以下场景必须跑真实流程验证：
   - 登录/进游戏逻辑 → 用测试账号完整登录到进入游戏（不能只看 build + 启动日志）
   - 地图/贴图渲染 → 游戏内实际查看（或独立离线渲染对照）
   - 数据转换/索引映射 → 用独立于转换工具的方法交叉验证
2. **注释不能吞代码**：写完含注释的代码，检查注释行是否把后续语句整行注释掉。
   可用 `grep -n "//.*if\|//.*{"` 快速扫描。
3. **数据约定先确认再写工具**：涉及 `.map` 帧索引、`+1/-1` 偏移、字节布局等格式约定，
   先读原版客户端/服务端源码确认约定（如 `MapControl.cs` 的 `+1` 存储），再写转换工具。
4. **验证工具不得与生产工具共用同一错误**：校验脚本若复用了生产工具的解析逻辑，
   错误会被"自洽"掩盖。校验必须用独立实现或对照真实游戏表现。

## 今日新工具（2026-08-14）

| 工具 | 端口 | 用途 |
|---|---|---|
| uieditor | :8820 | UI 所见即所得编辑器：`--ui-export` 导出控件树 → 浏览器拖拽改 → 保存 ui_overlay.json → 游戏内 F12 热重载生效 |
| webclient | :8822 | 静态世界测试台（不连服）：627 地图+连接切图+四职业 255 级 GM+全技能装备+NPC/怪物摆放+GM 面板。详见 Mir3-Research/Tools/webclient/README.md |
| zdocs 文档库 | — | docs/codebase/ 23 篇原版代码深度文档（战斗公式/怪物AI/协议/玩法/基础设施）——移植任何功能前先查这里 |

## 模型交接注意

- **无头验证配方**：Xvfb :100 + openbox + godot-mono（/tmp/godot-mono）+ scrot；用户参数在 `--` 之后；4K 缩放测试用 ZIRCON_UI_SCALE=2
- **构建**：`dotnet build GodotClient/ZirconClient.csproj`（仓库根目录执行；增量有缓存坑用 --no-incremental）
- **服务端口表**：7000 ServerCore / 8810 dbeditor / 8820 uieditor / 8822 webclient / 8800 dbviewer / 8899 mapviewer / 8765 wilviewer / 8830 yomu / 8831 fudoki / 80 svc-dashboard
- **写库纪律**：服务端运行中绝不写 System.db；写前备份；round-trip 读回验证。工具模板见 Mir3-Research/AGENTS.md
  - **System.db 必须保持 4 处完全一致**（MD5 相同）。漏掉任何一处都会造成
    客户端/服务端的地图或物品索引错位：
    ```
    Debug/ServerCore/Database/System.db    ← 服务端实际读取（相对 ServerCore 可执行目录）
    /home/tetsuya/mir2ei/Data/System.db    ← 客户端读取（Debug/Client -> mir2ei 软链）
    /home/tetsuya/mir2ei/Database/System.db
    /home/tetsuya/development/zircon/System.db
    ```
  - 症状：服务端库比客户端库「旧」时，`@move` 到客户端没有的地图会让**客户端停在
    旧图但坐标已被改写**（玩家与服务端失联）；服务端库缺少客户端的地图时，那些
    地图无法进入。诊断与修复记录见 [docs/CLIENT_GAMEPLAY_TEST_2026-10-04.md](https://github.com/iamcheyan/Zircon-Godot/blob/a4433fc626b148b7db0b080d2d67a8d035b26b91/docs/CLIENT_GAMEPLAY_TEST_2026-10-04.md) 第四节。
- **goal 体系**：omp goal 跑在 tmux（一 goal 一会话）；goal_watchdog.sh GOALS 数组注册（id|jsonl|tmux会话|workdir|label）；终态自动回收记 ~/.omp/logs/goal-completed.log

---

## Zircon: agent navigation（upstream 版，2026-09 合并自 Suprcode/Zircon）

Legend of Mir 3 client, server simulation, shared game definitions/MirDB, graphics, and Windows content tools. Source is authoritative; these documents are navigation aids. Inspect the referenced implementation before changing behavior. Preserve the existing architecture and distinguish the identically named client/server types.

### Context-efficiency rules

1. Read `/AGENTS.md` first and identify the subsystem involved.
2. Read only the single most relevant documentation file initially, then open its referenced source files.
3. Read additional documentation only when the source change demonstrably crosses another subsystem boundary.
4. Do not preload every file in `/docs` "for context" or perform repository-wide searches when documentation already identifies likely source files.
5. Prefer canonical examples and directly referenced dependencies over broad discovery searches.

If the starting subsystem is unclear, use [TASK_ROUTER](docs/TASK_ROUTER.md) to map request terms and intent to one guide and source area.

Normal route: `AGENTS.md` → [TASK_ROUTER](docs/TASK_ROUTER.md) or [GAMEPLAY_SYSTEMS](docs/GAMEPLAY_SYSTEMS.md) → one relevant detailed section → initially 2–6 source files. This is a starting budget, not a limit when direct dependencies require more. Skip the router when the owner is already clear; never preload all docs.

| Known task | Detailed entry → source | Usually skip initially |
| --- | --- | --- |
| Monster targeting | [COMBAT_AND_MAGIC](docs/gameplay/COMBAT_AND_MAGIC.md#monsters-and-spawning) → server MonsterObject and relevant subclass | Client UI/rendering and packets unless visible state changes |
| Dialog layout | [CLIENT_UI](docs/CLIENT_UI.md) → owning Client/Scenes/Views file | ServerLibrary and networking unless gameplay changes |
| Packet/client-server | [NETWORKING](docs/NETWORKING.md) → concrete sender/receiver | Unrelated UI and persistence |
| Persisted property | [DATA_MODEL](docs/DATA_MODEL.md) → concrete SystemModel/DBModel | Editor/network/client unless the property crosses those boundaries |

### Repository map

| Area | Responsibility / main interaction |
| --- | --- |
| `LibraryCore` | `Library` namespaces: definitions, enums, client transfer structures, packets, configuration; `MirDB` persistence. Shared by client/server. |
| `ServerLibrary` | `Server` namespaces: authoritative simulation in `Models`, persistence in `DBModels`, networking/runtime in `Envir`. |
| `Server` | Windows `SMain` server administration and system-data editors in `Views`; hosts ServerLibrary and editor plugins. |
| `ServerCore` | Console entry point to the same ServerLibrary simulation. |
| `Client` | Input, server-state representation, scenes, DX controls, animation and sound; consumes LibraryCore and RenderingCore. |
| `RenderingCore` | `Shared.Rendering` / `Shared.Envir`: graphics pipelines, textures, caches and ZL reader; used by Client, Server and LibraryEditor. |
| `LibraryEditor` | Image-library viewer/converter/editor (`LMain`, `Mir3Library`), not the game-definition editor. |
| `ImageManager` | Separate batch image/WTL-to-ZL conversion tool (`IMain`), with its own library implementation. |
| `Components` | Bundled binary dependencies, not a C# project. |
| `PluginCore` / `PluginStandalone` | Server-editor plugin contracts/loader and separate form-plugin host. |
| `Launcher` / `Patcher` / `PatchManager` | Patch download/client launch, launcher replacement helper, and patch publication tool. |
| `Tools` | Audio conversion script and rendering-cache check executable. |

Exact project references and test projects: [PROJECT_MAP](docs/PROJECT_MAP.md).

### Client / server / shared distinction

* `LibraryCore/SystemModels/ItemInfo.cs` defines an item; `ServerLibrary/DBModels/UserItem.cs` persists an instance; `LibraryCore/Globals.cs: ClientUserItem` represents it on the client. Item flows are mapped in [GAMEPLAY_SYSTEMS](docs/GAMEPLAY_SYSTEMS.md).
* `ServerLibrary/Models/MonsterObject.cs` selects targets and executes combat. `Client/Models/MonsterObject.cs` selects image frames/effects. Changing one does not change the other.
* Local movement has client prediction and server reconciliation; do not mistake client coordinates or animation for the authoritative server cell. See [CLIENT_RUNTIME](docs/CLIENT_RUNTIME.md).

### Critical rules

* After implementation, use [VERIFICATION](docs/VERIFICATION.md) to choose the smallest relevant build/test/manual validation path. Do not claim unrelated checks validate the change.
* Packet dispatch is `public Process(ConcretePacket p)` discovered by reflection, not a central opcode switch. Packet IDs and property order are derived by reflection; changes require compatible client/server builds. See [NETWORKING](docs/NETWORKING.md).
* Receive callbacks queue packets; the environment's processing loop invokes gameplay handlers. Preserve that ownership for mutable game objects. Startup/loading also uses background work; do not infer that every method is thread-safe.
* Use MirDB collection creation and model setters calling `OnChanged`. Relationship setters maintain inverse links; aggregate deletion can delete related objects. A collection's integer indexer is a list position, not a DBObject identity lookup. See [DATA_MODEL](docs/DATA_MODEL.md).
* Server `MapObject.Spawn`/`Despawn` and cell/map setters maintain multiple registries and visibility. Do not replace them with a list edit.
* Asset identity is library plus image index; frame/direction offsets matter. Register new libraries in `LibraryCore/Libraries.cs` and check runtime/editor format compatibility.
* DX controls own children and cached graphics. Preserve parent assignment, invalidation and disposal; see [CLIENT_UI](docs/CLIENT_UI.md).
* System definitions are edited in `Server/Views`, distributed to the client's `Data/System.db`, and resolved by index. An instance packet is not automatically a definition update.

### Naming aliases and specialist routes

`C = Library.Network.ClientPackets` means client → server; `S = Library.Network.ServerPackets` means server → client; `G = Library.Network.GeneralPackets` supplies handshake/ping/disconnect. `Frame = Library.Frame` appears in client models. Project folders and namespaces differ; see the repository map above.

For runtime or partial-class navigation, choose [SERVER_RUNTIME](docs/SERVER_RUNTIME.md) or [CLIENT_RUNTIME](docs/CLIENT_RUNTIME.md) as the initial guide when relevant. For a change already known to span subsystems, start with [FEATURE_CHANGE_GUIDE](docs/FEATURE_CHANGE_GUIDE.md). These are alternative routes, not a required reading list.

### Documentation maintenance

For a representative implementation, use [CANONICAL_EXAMPLES](docs/CANONICAL_EXAMPLES.md) and open the selected method first. It covers UI, packet flow, models, player/monster behavior, visuals and editor integration; do not read every example for one task.

Documentation is a navigation index, not a second copy of the source. Keep feature-specific guidance concise.

#### Update docs when

* A feature moves to another file/project or a project dependency changes.
* A significant packet flow changes, including a new major ClientPacket/ServerPacket in a documented feature.
* A new PlayerObject partial or major GameScene partial is introduced.
* A canonical example disappears or stops being representative.
* A new SystemModel/DBModel pattern or major relationship changes how future features should be implemented.
* A major rendering/backend/library mechanism changes or a documented invariant stops being true.

#### Do not update docs when

* A local implementation detail or method body changes without changing navigation or feature boundaries.
* A minor helper, balance value or monster-specific constant changes.
* A one-off bug fix leaves documented architecture and flows unchanged.

#### Documentation validation

Run the [documentation reference check](docs/VERIFICATION.md#documentation-reference-check) after moving/renaming documented files or headings.

When modifying a documented subsystem:

1. Check that its referenced paths and method names still exist.
2. Check that its documented “Start here” files remain representative.
3. Update only affected documentation; do not regenerate every document.

Never automatically rewrite the entire documentation set after every feature change.

## 测试报告归档

人工测试、自动化测试和派给其他执行者的任务，都使用 [MIR2EI 测试档案](https://github.com/iamcheyan/mir2ei-test-reports) 作为交付入口。派单时必须附上该仓库的[归档规则](https://github.com/iamcheyan/mir2ei-test-reports/blob/main/AGENTS.md)。

- 开测前按项目和模块写计划，说明环境、前置条件、操作步骤、预期结果和取证方式。计划放在报告仓库的 `plans/<项目>/<模块>.md`。
- 每完成一个可独立验收的部分，就提交并推送报告和已审核的截图。报告按 `reports/<项目>/<模块>/<日期>-<轮次>/README.md` 归档，截图放在该轮的 `screenshots/`，注明对应的用例和客户端视角。
- 报告记录测试时间、客户端和服务端的源码提交、预期与实际结果。失败、阻塞和复测也要留档。复测另开一轮，链接原报告。每次推送后回传报告链接和提交号。
- 公开前检查报告、截图画面和元数据。凭据、私人聊天、原始日志、数据库和内部连接信息留在本地。源码仓库保留运行资源、测试代码、工具和所需数据。
