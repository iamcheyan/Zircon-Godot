# 客户端开发、分享与资源准备

本文说明如何把 Zircon-Godot 客户端交给新的开发者，以及如何准备本地资源后自行编译、运行和导出。当前仓库是公开 fork，但仓库不包含完整游戏资源，也没有声明 SPDX 许可证；分享源码和分享原始游戏资源是两件事，必须分别确认授权。

## 先明确可以分享什么

可以直接分享：

- `GodotClient/`、`LibraryCore/`、`ServerCore/` 等源码；
- 仓库内已跟踪的 `ClientData/*.json`。这部分是 Zircon 自己维护的共享客户端数据层；
- Godot 场景、C# 代码、项目配置、构建脚本和文档；
- 自己制作且拥有版权的新增素材。

不要把下面内容直接上传到公开仓库、公开网盘或 release，除非已经取得相应授权：

- 原版 `.Zl` 图库和旧版 `.wil/.wzl/.wix` 等资源；
- 原版 `.map` 地图、`System.db`、`CMList.dat`、声音和音乐；
- 从原版客户端解出的图片、音频、字体或视频；
- 含账号、密码、服务器地址、私聊内容或本机路径的运行目录、截图和日志。

GitHub 当前显示这个 fork 和 `Suprcode/Zircon` 都没有 SPDX 许可证信息。不要根据“仓库是 public”推断原版资源可以再分发。对外发布前，应为源码补充明确的项目许可证，并单独核对原版资源、字体、音频和任何第三方依赖的授权范围。

## 新开发者需要准备的环境

推荐使用 Linux x86_64 开发环境；其他平台可以尝试，但本指南只保证以下组合：

- .NET SDK 10；
- Godot 4.6.3 .NET，命令名为 `godot-mono`；
- Git；
- 可访问 NuGet 的网络，用于还原 `BCnEncoder.NET` 和其他 .NET 依赖；
- 一份合法取得、与服务端数据库匹配的客户端运行资源；
- 如果要运行本地服务端，还需要服务端的 `System.db`、`Map/` 和 `Server.ini`。

检查工具：

```bash
dotnet --version
godot-mono --version
git --version
```

`GodotClient/ZirconClient.csproj` 使用 `net10.0` 和 Godot.NET SDK `4.6.3`。Godot 工程的 `config/features` 也固定为 Godot 4.6/C#，因此不要用普通 GDScript 版 Godot 代替 .NET 版。

## 获取源码

```bash
git clone https://github.com/iamcheyan/Zircon-Godot.git
cd Zircon-Godot
git submodule update --init --recursive   # 如果未来仓库启用 submodule
```

当前仓库没有把完整客户端资源放进 Git。`ClientData/` 是例外，它只有客户端逻辑需要的 JSON 表，不是 `.Zl`、`.map` 或 `System.db` 的替代品。

## 准备资源目录

在本机建立一个资源根目录，例如：

```text
mir2ei/
├── Data/
│   ├── System.db
│   ├── *.Zl
│   └── 其他客户端数据
├── Map/
│   └── *.map
├── LegacyEI/
│   └── Data/              # 仅启用复古 EI UI 时需要
├── CMList.dat             # 仅仍使用该旧文本路径的功能需要
├── Sound/                 # 如果发行资源把音频放在独立目录
└── ...
```

至少要注意这些资源类别：

| 类别 | 客户端用途 | 典型位置/配置 |
|---|---|---|
| `*.Zl` | 地面、角色、装备、接口、技能、特效、天气等图库 | `MIR3_EI_ROOT/Data`，现代 UI 也通常从这里读 |
| `*.map` | 地图格子、阻挡和地图光照等 | `MIR3_EI_ROOT/Map` 或 `ZIRCON_MAP_DATA` |
| `System.db` | 物品、地图、NPC、怪物、技能等系统表 | `MIR3_EI_ROOT/Data/System.db`；客户端和服务端必须匹配 |
| `LegacyEI/Data` | 复古 EI UI 模式的旧版图库 | `ZIRCON_LEGACY_UI_DATA_PATH` 或 `MIR3_EI_ROOT/LegacyEI/Data` |
| `CMList.dat` | 仍依赖旧版文本的兼容功能 | `MIR3_EI_ROOT/CMList.dat` |
| 音频文件 | 背景音乐、技能和怪物音效 | 按资源包原有目录放置，并检查 `sounds.json` 的文件名 |

不要只复制一个 `Data/Interface.Zl` 就开始排错。`Libraries.LibraryList` 会按库名加载多种 `.Zl`；地图测试还会从 `Map/` 读取地图文件；登录后物品、NPC 和地图表由 `System.db` 提供。缺少某个库时，部分场景可能只表现为贴图空白或功能不显示。

### 路径环境变量

客户端按以下规则寻找资源：

```bash
export MIR3_EI_ROOT="$HOME/mir2ei"
export ZIRCON_UI_DATA_PATH="$MIR3_EI_ROOT/Data"
export ZIRCON_LEGACY_UI_DATA_PATH="$MIR3_EI_ROOT/LegacyEI/Data"
export ZIRCON_CLIENT_DATA="$PWD/ClientData"
export ZIRCON_MAP_DATA="$MIR3_EI_ROOT/Map"
```

实际含义如下：

- `MIR3_EI_ROOT`：资源根目录。`System.db` 默认从 `$MIR3_EI_ROOT/Data` 读取，找不到时才回退到 `$HOME/mir2ei/Data` 或开发树中的候选路径；
- `ZIRCON_UI_DATA_PATH`：世界、角色、物品和现代界面 `.Zl` 的目录；
- `ZIRCON_LEGACY_UI_DATA_PATH`：启用旧版 EI UI 时使用的界面资源目录；
- `ZIRCON_CLIENT_DATA`：覆盖 `ClientData/*.json` 的位置。导出包会优先使用包内 `res://ClientData`；
- `ZIRCON_MAP_DATA`：地图测试场景的 `.map` 目录。普通运行也应让地图资源位于资源根的 `Map/` 目录。

可以把这些变量写入一个本地、不提交的启动脚本：

```bash
#!/usr/bin/env bash
set -euo pipefail
repo_root="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
export MIR3_EI_ROOT="${MIR3_EI_ROOT:-$HOME/mir2ei}"
export ZIRCON_UI_DATA_PATH="${ZIRCON_UI_DATA_PATH:-$MIR3_EI_ROOT/Data}"
export ZIRCON_LEGACY_UI_DATA_PATH="${ZIRCON_LEGACY_UI_DATA_PATH:-$MIR3_EI_ROOT/LegacyEI/Data}"
export ZIRCON_CLIENT_DATA="${ZIRCON_CLIENT_DATA:-$repo_root/ClientData}"
export ZIRCON_MAP_DATA="${ZIRCON_MAP_DATA:-$MIR3_EI_ROOT/Map}"
exec godot-mono --path "$repo_root/GodotClient" "$@"
```

不要把这个脚本里的账号、密码或私有服务器地址提交进仓库。

## 编译客户端和服务端

在仓库根目录执行：

```bash
dotnet restore ServerCore/ServerCore.csproj
dotnet build GodotClient/ZirconClient.csproj
dotnet build ServerCore/ServerCore.csproj
```

客户端项目会引用 `LibraryCore`，并通过 NuGet 还原 `BCnEncoder.NET`。编译通过只代表 C# 和项目引用正确；没有运行时资源时，编译仍然可以成功，但客户端无法完整进入游戏或渲染地图。

启动 Godot 客户端连接一个已经运行的兼容服务端：

```bash
export MIR3_EI_ROOT="$HOME/mir2ei"
export ZIRCON_UI_DATA_PATH="$MIR3_EI_ROOT/Data"
export ZIRCON_MAP_DATA="$MIR3_EI_ROOT/Map"
export ZIRCON_DEV_USER="从本地安全配置读取"
export ZIRCON_DEV_PASSWORD="从本地安全配置读取"
godot-mono --path GodotClient -- \
  --server 127.0.0.1 --port 7000 \
  --user "$ZIRCON_DEV_USER" \
  --pass "$ZIRCON_DEV_PASSWORD" \
  --char TestHero --window
```

账号通过本地受保护环境变量或密码管理器提供。不要在 shell 历史、文档、截图或 CI 日志中写入实际密码。

本地服务端必须在自己的运行目录中找到 `Server.ini`、`Database/` 和 `Map/`。如果只是开发客户端，可以连接团队提供的 QA 端点，但应先确认端口、账号和数据授权；不要把私有 QA 地址写入公开文档。

## 从 Godot 导出可运行客户端

仓库已经有 `GodotClient/export_presets.cfg` 的 Linux 预设：

- 预设名：`Linux`；
- 导出过滤：`all_resources`；
- 默认输出：`deploy-out/Mir2eiClient`；
- 当前预设的架构选项是 `arm64`，适用于仓库现有的掌机/ARM64 打包链。

因此在 x86_64 Linux 桌面上直接导出前，应在 Godot 编辑器里复制一个 Linux 预设并选择匹配目标架构；不要把 arm64 可执行文件当作普通 x86_64 桌面发行包。命令行示例：

```bash
mkdir -p deploy-out
godot-mono --path GodotClient --editor --headless --quit
# 按本机 Godot 版本支持的模板安装方式准备 export templates
godot-mono --path GodotClient --headless --export-release Linux deploy-out/ZirconClient
```

如果目标是掌机 ARM64，则保留或使用现有 Linux/arm64 预设，并另外准备 ARM64 Godot export template。导出只会打包仓库内项目资源，包括 `ClientData/*.json`；它不会替你取得外部 `.Zl`、`.map`、`System.db`、声音或 `LegacyEI` 资源。

建议发行目录分成两层：

```text
release/
├── ZirconClient                 # Godot 导出的程序/PCK
├── ClientData/                  # 导出包内已有；仅在外置运行时覆盖时才需要
└── runtime-data/                # 另行准备且授权明确的 Data、Map、System.db、音频
```

发行说明要明确服务端地址、协议端口、资源授权、目标架构和所需资源版本。不要把团队 QA 账号或测试数据库随发行包提供给公众。

## 资源转换和工具边界

仓库里的 `GodotClient/Formats/ZlReader.cs`、`MapReader.cs` 和 `Tools/zl2writer.py` 用于读取或处理既有格式；`LibraryEditor/` 和 `Tools/` 中的工具面向开发、审计或转换。它们不会自动授予原始素材的再分发权，也不应被用来绕过资源授权。

如果你制作了自己的资源，应优先使用开放格式或明确授权的素材，并在资源包中附带来源、许可证和版本清单。若必须转换已获授权的原版资源，保留转换脚本和输入/输出版本记录，但只向获授权的开发者提供转换结果。

## 贡献流程

1. 从公开 fork 创建分支；
2. 只提交源码、`ClientData`、文档和拥有授权的素材；
3. 用干净 worktree 编译 `GodotClient/ZirconClient.csproj`；
4. 涉及登录、进游戏、地图、渲染、资源转换或索引的改动，必须实际运行验证；
5. 提交信息遵循仓库现有中文风格，并在 PR 中说明所需资源版本和环境变量；
6. 不提交 `.env`、账号密码、原始数据库、完整日志或包含个人信息的截图。

提交前可以执行：

```bash
git status --short
dotnet build GodotClient/ZirconClient.csproj
```

如果只改客户端，先提交再交给其他机器测试，因为测试机通常只拉取已提交代码。
