using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Godot;
using Library;
using ZirconClient.Formats;

namespace ZirconClient.Controls;

/// <summary>
/// 皮肤基础设施: .Zl 图库缓存 + 贴图缓存 + 中文字体。
/// 控件库统一从这里取图, 避免每个控件自己开文件流。
/// </summary>
public static class MirSkin
{
    /// <summary>
    /// 默认使用 EI 旧版 UI 图库；只有显式 --zircon-ui 且未指定旧版参数时才关闭。
    /// </summary>
    private static readonly bool LegacyUiRequested = ResolveLegacyUiRequested();

    private static bool ResolveLegacyUiRequested()
    {
        string[] args = Godot.OS.GetCmdlineUserArgs();
        bool hasLegacyFlag = args.Any(x =>
            string.Equals(x, "--legacy-hud", StringComparison.OrdinalIgnoreCase)
            || string.Equals(x, "--legacy-ui", StringComparison.OrdinalIgnoreCase));
        bool hasModernFlag = args.Any(x =>
            string.Equals(x, "--zircon-ui", StringComparison.OrdinalIgnoreCase));
        return hasLegacyFlag || !hasModernFlag;
    }

    /// <summary>客户端数据目录。原硬编码为 /home/tetsuya/development/Zircon/...（大写），
    /// 实际检出目录是小写 zircon；Linux 大小写敏感导致 UI 图库加载静默失败、
    /// 背景贴图全部缺失。复用 LibraryCache 的动态解析（相对 res:// 探测），
    /// 与地图/角色/快捷栏图库的加载路径保持一致。</summary>
    /// <summary>世界/角色/物品图库路径，始终保持正式客户端资源。</summary>
    public static string DataPath = ResolveDataPath();

    /// <summary>界面图库路径；旧版 HUD 开启时可与世界资源分离。</summary>
    public static string UiDataPath = ResolveUiDataPath();

    private static string ResolveDataPath()
    {
        string overridePath = System.Environment.GetEnvironmentVariable("ZIRCON_UI_DATA_PATH");
        if (string.IsNullOrWhiteSpace(overridePath))
        {
            string clientRoot = System.Environment.GetEnvironmentVariable("MIR3_EI_ROOT");
            if (!string.IsNullOrWhiteSpace(clientRoot))
                overridePath = Path.Combine(clientRoot, "Data");
        }
        if (string.IsNullOrWhiteSpace(overridePath))
            overridePath = "/home/tetsuya/mir2ei/Data";
        if (Directory.Exists(overridePath))
            return Path.GetFullPath(overridePath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
                + Path.DirectorySeparatorChar;

        try
        {
            string projectDir = ProjectSettings.GlobalizePath("res://");
            string resolved = Path.GetFullPath(Path.Combine(projectDir, "..", "Debug", "Client", "Data"));
            if (Directory.Exists(resolved)) return resolved + Path.DirectorySeparatorChar;
        }
        catch
        {
            // 回退到候选列表
        }
        string[] candidates =
        {
            "/home/tetsuya/mir2ei/Data/",
            "/home/tetsuya/development/Zircon/Debug/Client/Data/",
            "/home/tetsuya/development/zircon/Debug/Client/Data/",
        };
        foreach (string candidate in candidates)
        {
            if (Directory.Exists(candidate)) return candidate;
        }
        // 兜底：取第一个候选（保持原行为，便于报错定位）
        return candidates[0];
    }

    private static string ResolveUiDataPath()
    {
        if (!LegacyUiRequested) return DataPath;

        string legacyOverride = System.Environment.GetEnvironmentVariable("ZIRCON_LEGACY_UI_DATA_PATH");
        if (!string.IsNullOrWhiteSpace(legacyOverride) && Directory.Exists(legacyOverride))
            return Path.GetFullPath(legacyOverride.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
                + Path.DirectorySeparatorChar;

        string zirconEiRoot = System.Environment.GetEnvironmentVariable("ZIRCON_EI_ROOT");
        string mir3EiRoot = System.Environment.GetEnvironmentVariable("MIR3_EI_ROOT");
        string homeEiData = Path.Combine(
            System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile),
            "mir2ei", "LegacyEI", "Data");
        string[] legacyCandidates =
        {
            string.IsNullOrWhiteSpace(zirconEiRoot) ? null : Path.Combine(zirconEiRoot, "Data"),
            string.IsNullOrWhiteSpace(mir3EiRoot) ? null : Path.Combine(mir3EiRoot, "LegacyEI", "Data"),
            homeEiData,
            "/home/tetsuya/mir2ei/LegacyEI/Data/",
            "/home/tetsuya/development/Mir3-Research/LegacyEI/Data/",
        };
        foreach (string candidate in legacyCandidates)
            if (!string.IsNullOrWhiteSpace(candidate) && Directory.Exists(candidate))
                return Path.GetFullPath(candidate.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
                    + Path.DirectorySeparatorChar;

        string expectedPath = !string.IsNullOrWhiteSpace(zirconEiRoot)
            ? Path.Combine(zirconEiRoot, "Data")
            : !string.IsNullOrWhiteSpace(mir3EiRoot)
                ? Path.Combine(mir3EiRoot, "LegacyEI", "Data")
                : homeEiData;
        GD.PrintErr($"[MirSkin] EI 复古 UI 默认开启，但找不到 EI UI 资源目录: {expectedPath}; 不回退到现代 Zircon 素材");
        return Path.GetFullPath(expectedPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar))
            + Path.DirectorySeparatorChar;
    }

    private static readonly Dictionary<LibraryFile, ZlLibrary> _libraries = new();
    private static readonly Dictionary<LibraryFile, LegacyWilLibrary> _legacyWilLibraries = new();
    private static readonly Dictionary<(LibraryFile, int), Texture2D> _textures = new();
    private static readonly Dictionary<(LibraryFile, int), Texture2D> _overlayTextures = new();
    private static readonly Dictionary<(LibraryFile, int), Texture2D> _effectTextures = new();

    private static FontFile _font;
    private static readonly List<Font> _fontFallbacks = new();
    private static bool _fontFailed;
    private static float _uiScale = 1f;

    /// <summary>界面缩放倍率；像素字体随 HUD 一起放大，避免窗口贴图变大而文字仍偏小。</summary>
    public static void SetUiScale(float scale) => _uiScale = Mathf.Max(1f, scale);

    public static ZlLibrary GetLibrary(LibraryFile file)
    {
        if (_libraries.TryGetValue(file, out var lib)) return lib;
        if (!Libraries.LibraryList.TryGetValue(file, out string path)) return null;

        // LibraryList 路径是 Windows 格式 "Data\xxx.Zl": 先转正斜杠再剥 Data/ 前缀
        string p = path.Replace('\\', '/');
        if (p.StartsWith("Data/")) p = p.Substring(5);
        string libraryDataPath = IsUiLibrary(file) ? UiDataPath : DataPath;
        string full = Path.Combine(libraryDataPath, p);
        full = ResolvePath(full);
        // legacy 的 UI 目录只提供 EI 那套素材（GameInter / ProgUse / Interface1c 等），
        // 不含 Interface.Zl。Zircon 自有窗口用的正是 Interface —— 例如
        // CommunicationDialog（好友/邮件窗），EI 侧是**负结果**（social_window_evidence.
        // friend_entry_audit 枚举 15 个 ctor 都找不到独立好友窗），所以它没有「原版素材」
        // 可依。若不回退，整窗取不到贴图：实测表现为一块扁平深色矩形、无外框无关闭键。
        // 故 UI 库在 legacy 目录缺失时回退到现代 UI 目录。
        if (!File.Exists(full) && IsUiLibrary(file)
            && !string.Equals(libraryDataPath, DataPath, StringComparison.Ordinal))
        {
            string fallback = ResolvePath(Path.Combine(DataPath, p));
            if (File.Exists(fallback))
            {
                full = fallback;
                GD.Print($"[MirSkin] UI 库 {file} 在 legacy 目录缺失，回退到 {DataPath}: {p}");
            }
        }
        if (!File.Exists(full)) return null;

        lib = new ZlLibrary(full);
        _libraries[file] = lib;
        return lib;
    }

    private static bool IsUiLibrary(LibraryFile file)
        => file is LibraryFile.Interface or LibraryFile.Interface1c or LibraryFile.Interface1cExtended
            or LibraryFile.GameInter or LibraryFile.GameInter2 or LibraryFile.ProgUse
            or LibraryFile.MagicIcon or LibraryFile.Inventory
            // NPCImage = Data\NPCface.Zl。EI 原版的 NPCface.wil 帧数远多于 ZL 转换产物
            // （帧 110 等只在 WIL 里有），NPCIMG 头像必须走 WIL 才能取到帧。
            or LibraryFile.NPCImage;

    private static string ResolvePath(string fullPath)
    {
        if (File.Exists(fullPath)) return fullPath;
        string dir = Path.GetDirectoryName(fullPath);
        string filename = Path.GetFileName(fullPath);
        if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return fullPath;
        foreach (string file in Directory.EnumerateFiles(dir))
        {
            if (string.Equals(Path.GetFileName(file), filename, StringComparison.OrdinalIgnoreCase))
                return file;
        }
        return fullPath;
    }

    /// <summary>取图库第 index 帧的 Texture2D; 缺图返回 null (控件应静默跳过)</summary>
    public static Texture2D GetTexture(LibraryFile file, int index)
    {
        if (index < 0) return null;
        var key = (file, index);
        if (_textures.TryGetValue(key, out var tex) && tex != null) return tex;

        // In EI mode the source WIL is the visual reference being audited. If
        // both it and a converted ZL exist, prefer the source WIL so that a
        // stale/partial conversion cannot silently omit chat controls.
        if (LegacyUiRequested)
        {
            LegacyWilLibrary legacy = GetLegacyWilLibrary(file);
            if (legacy != null && index < legacy.Count)
            {
                tex = legacy.GetImageTexture(index);
                if (tex != null)
                {
                    _textures[key] = tex;
                    return tex;
                }
            }
        }

        var lib = GetLibrary(file);
        if (lib == null)
        {
            LegacyWilLibrary wil = GetLegacyWilLibrary(file);
            if (wil == null || index >= wil.Count) return null;
            tex = wil.GetImageTexture(index);
            if (tex != null) _textures[key] = tex;
            return tex;
        }
        if (index >= lib.Images.Length) return null;

        tex = lib.GetImageTexture(index);
        if (tex == null) return null;
        _textures[key] = tex;
        return tex;
    }

    public static Texture2D GetOverlayTexture(LibraryFile file, int index)
    {
        if (index < 0) return null;
        var key = (file, index);
        if (_overlayTextures.TryGetValue(key, out var tex) && tex != null) return tex;

        var lib = GetLibrary(file);
        if (lib == null || index >= lib.Images.Length) return null;
        tex = lib.GetOverlayTexture(index);
        if (tex == null) return null;
        _overlayTextures[key] = tex;
        return tex;
    }

    /// <summary>
    /// 特效颜色键纹理（黑=透明）。元素特效帧（火球/闪电/光球）四周带不透明纯黑，
    /// 普通 <see cref="GetTexture"/> 会把它当实体盖住底下的人物。
    /// </summary>
    public static Texture2D GetEffectTexture(LibraryFile file, int index)
    {
        if (index < 0) return null;
        var key = (file, index);
        if (_effectTextures.TryGetValue(key, out var cached) && cached != null) return cached;

        if (LegacyUiRequested)
        {
            LegacyWilLibrary legacy = GetLegacyWilLibrary(file);
            if (legacy != null && index < legacy.Count)
            {
                Texture2D effectTex = legacy.GetEffectTexture(index);
                if (effectTex != null) _effectTextures[key] = effectTex;
                return effectTex;
            }
        }
        var lib = GetLibrary(file);
        if (lib == null) return null;
        if (index < lib.Images.Length) return lib.GetEffectTexture(index);
        LegacyWilLibrary fallback = GetLegacyWilLibrary(file);
        return fallback != null && index < fallback.Count ? fallback.GetEffectTexture(index) : null;
    }

    public static Vector2I GetSize(LibraryFile file, int index)
    {
        if (index < 0) return Vector2I.Zero;
        if (LegacyUiRequested)
        {
            Vector2I legacySize = GetLegacyWilLibrary(file)?.GetSize(index) ?? Vector2I.Zero;
            if (legacySize != Vector2I.Zero) return legacySize;
        }
        var lib = GetLibrary(file);
        if (lib == null)
            return GetLegacyWilLibrary(file)?.GetSize(index) ?? Vector2I.Zero;
        if (index >= lib.Images.Length || lib.Images[index] == null) return Vector2I.Zero;
        return new Vector2I(lib.Images[index].Width, lib.Images[index].Height);
    }
    /// <summary>
    /// 仅查 EI 原版 WIL（WIX offset > 0 且帧头 W/H > 0），
    /// **不**回退到现代 .Zl 素材。
    ///
    /// EI 旧版 UI 把 WIX offset 0 视为"此索引无图"（= 绘制跳过），
    /// 而现代 ZL 在同索引上常有另一套完全不同的素材（典型例：Interface1c[1560..]
    /// 是 Zircon 上游新角色动画，但 EI 选角屏的 +40 块本来在该索引上就是空帧）。
    /// 双层回退管线（`LEGACY_ITEM_GRID_AND_TEXTURE_ARCHITECTURE.md`）仅在
    /// **索引超出 WIL 帧数**或 WIL 完全不存在时回退；blank WIL ≠ 缺图。
    ///
    /// 选角 / 建角屏的 +40 特效层门控（`SyncLegacySlotGeometry`、
    /// `SyncLegacyCreateFrameIndexes`）走这里判断"是否真的有 EI 特效帧"，
    /// 是 EI 旧版的**正本语义**，避免现代 ZL 角色帧经 `DXImageControl.DrawControl`
    /// → `GetTexture` → ZL 回退路径泄漏到选角屏。
    /// </summary>
    public static bool LegacyWilHasFrame(LibraryFile file, int index)
    {
        if (index < 0) return false;
        if (!LegacyUiRequested) return false;
        var legacy = GetLegacyWilLibrary(file);
        if (legacy == null || index >= legacy.Count) return false;
        // `LegacyWilLibrary.GetSize` 已经按 WIX offset > 0 且 W/H > 0 判定；
        // 4x2 是 EI 自身的占位帧（不视为真实内容，但尺寸非零，故再卡一道 > 4/> 2）。
        var size = legacy.GetSize(index);
        return size.X > 4 && size.Y > 2;
    }

    public static Vector2I GetOffset(LibraryFile file, int index)
    {
        if (index < 0) return Vector2I.Zero;
        if (LegacyUiRequested)
        {
            LegacyWilLibrary legacy = GetLegacyWilLibrary(file);
            if (legacy != null)
            {
                Vector2I legacySize = legacy.GetSize(index);
                if (legacySize != Vector2I.Zero) return legacy.GetOffset(index);
            }
        }
        var lib = GetLibrary(file);
        if (lib == null)
            return GetLegacyWilLibrary(file)?.GetOffset(index) ?? Vector2I.Zero;
        if (index >= lib.Images.Length || lib.Images[index] == null) return Vector2I.Zero;
        return new Vector2I(lib.Images[index].OffSetX, lib.Images[index].OffSetY);
    }

    /// <summary>
    /// Read the original EI WIL for legacy UI libraries when available. Normal
    /// client and world-resource paths continue to use the existing ZL loader.
    /// </summary>
    private static LegacyWilLibrary GetLegacyWilLibrary(LibraryFile file)
    {
        if (!IsUiLibrary(file)) return null;
        if (_legacyWilLibraries.TryGetValue(file, out LegacyWilLibrary cached)) return cached;
        if (!Libraries.LibraryList.TryGetValue(file, out string path)) return null;

        string name = Path.GetFileNameWithoutExtension(path.Replace('\\', '/'));
        string wilPath = ResolvePath(Path.Combine(UiDataPath, name + ".wil"));
        string wixPath = ResolvePath(Path.Combine(UiDataPath, name + ".wix"));
        if (!File.Exists(wilPath) || !File.Exists(wixPath)) return null;

        try
        {
            var library = new LegacyWilLibrary(wilPath, wixPath);
            _legacyWilLibraries[file] = library;
            GD.Print($"[MirSkin] legacy UI WIL source: {file} -> {wilPath} ({library.Count} frames)");
            return library;
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MirSkin] legacy UI WIL load failed: {wilPath}: {ex.Message}");
            return null;
        }
    }

    /// <summary>中文字体 (Fusion Pixel 12px / Noto Sans CJK)。优先用客户端自带 Fonts/, 其次系统路径与
    /// ~/.local/share/fonts。Godot 默认字体不含 CJK, UI 文字必须用它。</summary>
    public static FontFile GetFont()
    {
        if (_font != null) return _font;
        if (_fontFailed) return null;
        var candidates = new List<string>();

        // 1. 显式环境变量优先 (如掌机 launch.sh 指定)
        string envFont = System.Environment.GetEnvironmentVariable("ZIRCON_FONT_PATH");
        if (!string.IsNullOrEmpty(envFont)) candidates.Add(envFont);

        string projectDir = string.Empty;
        try { projectDir = ProjectSettings.GlobalizePath("res://"); }
        catch { }
        if (!string.IsNullOrEmpty(projectDir))
        {
            // Fusion Pixel 的中文和拉丁字符分包；中文主字体保持 12px 点阵，
            // 拉丁字体作为 fallback，避免数字/英文又回退到平滑的系统字体。
            candidates.Add(Path.Combine(projectDir, "Fonts/third_party/fusion-pixel/fusion-pixel-12px-proportional-zh_hans.otf"));
            // 掌机打包布局：可执行程序位于 GodotClient/，而 Fonts/ 在其父级
            candidates.Add(Path.Combine(projectDir, "..", "Fonts/third_party/fusion-pixel/fusion-pixel-12px-proportional-zh_hans.otf"));
        }

        string home = System.Environment.GetEnvironmentVariable("HOME") ?? "";
        if (home.Length > 0)
        {
            string userFonts = Path.Combine(home, ".local/share/fonts");
            // 用户字体目录优先查找点阵字体
            candidates.Add(Path.Combine(userFonts, "fusion-pixel-12px-proportional-zh_hans.otf"));
            candidates.Add(Path.Combine(userFonts, "FusionPixel-12px-monospaced-zh_hans.ttf"));
            try
            {
                if (Directory.Exists(userFonts))
                {
                    candidates.AddRange(Directory.EnumerateFiles(userFonts, "*fusion*"));
                    candidates.AddRange(Directory.EnumerateFiles(userFonts, "*pixel*"));
                    candidates.AddRange(Directory.EnumerateFiles(userFonts, "NotoSansCJK*"));
                }
            }
            catch (Exception) { /* 目录不可读 */ }
        }

        // 客户端自带字体 (GodotClient/Fonts/NotoSansCJK*, 随仓库分发)
        try
        {
            if (!string.IsNullOrEmpty(projectDir) && Directory.Exists(Path.Combine(projectDir, "Fonts")))
            {
                candidates.AddRange(Directory.EnumerateFiles(
                    Path.Combine(projectDir, "Fonts"), "NotoSansCJK*"));
            }
            string parentFonts = Path.Combine(projectDir, "..", "Fonts");
            if (Directory.Exists(parentFonts))
            {
                candidates.AddRange(Directory.EnumerateFiles(parentFonts, "NotoSansCJK*"));
            }
        }
        catch (Exception) { /* 目录不存在或不可读 */ }

        candidates.AddRange(new[]
        {
            "/usr/share/fonts/google-noto-sans-cjk-vf-fonts/NotoSansCJK-VF.ttc",
            "/usr/share/fonts/noto-cjk/NotoSansCJK-Regular.ttc",
            "/usr/share/fonts/opentype/noto/NotoSansCJK-Regular.ttc",
        });

        foreach (string path in candidates)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) continue;
            var font = new FontFile();
            if (font.LoadDynamicFont(path) == Error.Ok)
            {
                bool isPixel = path.Contains("pixel", StringComparison.OrdinalIgnoreCase)
                    || path.Contains("12px", StringComparison.OrdinalIgnoreCase);
                ConfigurePixelFont(font, isPixel);
                _font = font;
                LoadFusionLatinFallback(projectDir, home);
                if (_fontFallbacks.Count > 0)
                    _font.Fallbacks = new Godot.Collections.Array<Font>(_fontFallbacks);
                GD.Print($"[MirSkin] 中文字体加载: {path} (点阵模式: {isPixel})");
                return font;
            }
            font.Dispose();
        }

        _fontFailed = true;
        GD.PrintErr("[MirSkin] 找不到中文字体 (Fusion Pixel / Noto Sans CJK), UI 中文将无法显示");
        return null;
    }

    private static void LoadFusionLatinFallback(string projectDir, string home)
    {
        var candidates = new List<string>();
        string envLatin = System.Environment.GetEnvironmentVariable("ZIRCON_LATIN_FONT_PATH");
        if (!string.IsNullOrEmpty(envLatin)) candidates.Add(envLatin);
        if (!string.IsNullOrEmpty(projectDir))
        {
            candidates.Add(Path.Combine(projectDir, "Fonts/third_party/fusion-pixel/fusion-pixel-12px-proportional-latin.otf"));
            candidates.Add(Path.Combine(projectDir, "..", "Fonts/third_party/fusion-pixel/fusion-pixel-12px-proportional-latin.otf"));
        }
        if (!string.IsNullOrEmpty(home))
        {
            candidates.Add(Path.Combine(home, ".local/share/fonts/fusion-pixel-12px-proportional-latin.otf"));
            candidates.Add(Path.Combine(home, ".local/share/fonts/fusion-pixel-12px-monospaced-ja.ttf"));
        }

        foreach (string path in candidates)
        {
            if (!File.Exists(path)) continue;
            var latin = new FontFile();
            if (latin.LoadDynamicFont(path) == Error.Ok)
            {
                ConfigurePixelFont(latin, true);
                _fontFallbacks.Add(latin);
                return;
            }
            latin.Dispose();
        }
    }

    private static void ConfigurePixelFont(FontFile font, bool isPixelFont = true)
    {
        if (isPixelFont)
        {
            // Fusion Pixel 是按固定像素网格设计的；禁用灰度抗锯齿和亚像素定位，
            // 确保每个字形点位精准落在网格像素上。
            font.Antialiasing = TextServer.FontAntialiasing.None;
            font.SubpixelPositioning = TextServer.SubpixelPositioning.Disabled;
        }
        else
        {
            // 矢量字体（如 Noto Sans）必须保持抗锯齿，否则小字号下笔画严重缺失破碎
            font.Antialiasing = TextServer.FontAntialiasing.Gray;
            font.SubpixelPositioning = TextServer.SubpixelPositioning.Auto;
        }
    }

    /// <summary>
    /// 像素字体（Fusion Pixel 12px）的规范字号档位：
    /// 基础正文字号统一为 12px（1x 像素点阵），大标题/突出文本统一为 24px（2x 整数倍点阵）。
    /// 严禁使用 8/9/10/11/13/14/15/16/18 等非整数倍字号，否则无抗锯齿光栅化会造成断笔、重合及笔画粗细不均。
    /// 文字测量和实际绘制共用此映射。
    /// </summary>
    public static int ScaledSize(int size)
    {
        return size >= 20 ? 24 : 12;
    }

    public static int ScaledSize(float size) => ScaledSize(Mathf.RoundToInt(size));

    /// <summary>像素字体的屏幕字号，跟随 HUD CanvasLayer 整数倍放大。</summary>
    public static int PhysicalSize(int size)
    {
        int baseSize = size >= 20 ? 24 : 12;
        int intScale = Mathf.Max(1, Mathf.RoundToInt(_uiScale));
        return baseSize * intScale;
    }

    public static Vector2 MeasureTextPhysical(string text, int fontSize)
    {
        var font = GetFont();
        if (font == null || string.IsNullOrEmpty(text)) return Vector2.Zero;
        return font.GetStringSize(text, HorizontalAlignment.Left, -1, PhysicalSize(fontSize));
    }


    public static Vector2 MeasureText(string text, int fontSize)
    {
        var font = GetFont();
        if (font == null || string.IsNullOrEmpty(text)) return Vector2.Zero;
        return font.GetStringSize(text, HorizontalAlignment.Left, -1, ScaledSize(fontSize));
    }

    /// <summary>进程退出前调用: 释放所有静态资源, 消除 Godot 退出时的 RID 泄漏警告。
    /// 纹理对象的所有权在 ZlLibrary 的缓存里 (GetPartTexture 写入), 此处不重复
    /// Dispose 纹理, 只清引用并释放图库 (图库 Dispose 会释放自己的纹理缓存)。</summary>
    public static void DisposeAll()
    {
        foreach (var lib in _libraries.Values)
            lib?.Dispose();
        _libraries.Clear();

        foreach (LegacyWilLibrary lib in _legacyWilLibraries.Values)
            lib?.Dispose();
        _legacyWilLibraries.Clear();

        _textures.Clear();
        _overlayTextures.Clear();

        _font?.Dispose();
        _font = null;
        foreach (var fallback in _fontFallbacks) fallback.Dispose();
        _fontFallbacks.Clear();
        _fontFailed = false;
    }
}
