using System;
using System.Collections.Generic;
using Godot;
using Library;
using ZirconClient.Scripts;

namespace ZirconClient.Controls;

/// <summary>Draws legacy frames and optional texture-derived, text-local masks.</summary>
public partial class LegacyUiFrame : DXControl
{
    public enum GlyphColor { Gold, White, Light, DimWhite, Contrast }
    private const int MaxMaskExpansion = 16;
    public readonly record struct TextMask(string Id, Rect2I SourceRect, string Window, int Expansion = 1)
    {
        public GlyphColor Glyph { get; init; }
        public int ExpansionY { get; init; }
        internal int SampleRadius { get; init; }
    }
    public readonly record struct ReplacementLabel(string Id, string Text, Rect2I SourceRect, string Window);
    private readonly record struct WindowResource(LibraryFile Library, int Frame, Vector2I SourceOffset, Vector2I Origin, Vector2I Size, bool Stretch);
    private static readonly Dictionary<string, WindowResource> WindowResources = new(StringComparer.Ordinal)
    {
        ["ConfigDialog"] = new(LibraryFile.GameInter, 750, new Vector2I(-4, -119), new Vector2I(276, 114), new Vector2I(248, 264), false),
    };
    private readonly MaskCache _maskCache = new();

    public LibraryFile LibraryFile { get; set; } = LibraryFile.GameInter;
    public int Index { get; set; } = -1;
    public bool PreserveAspect { get; set; }
    public bool DrawFrame { get; set; } = true;
    public string MaskWindow { get; set; } = string.Empty;
    public Vector2I MaskSourceOffset { get; set; }

    private static readonly TextMask[] F750Masks =
    {
        new("ConfigDialog.F750.Title", new Rect2I(27, 138, 75, 22), "ConfigDialog"),
        new("ConfigDialog.F750.Bgm", new Rect2I(27, 164, 46, 22), "ConfigDialog"),
        new("ConfigDialog.F750.BgmVolume", new Rect2I(27, 194, 94, 21), "ConfigDialog"),
        new("ConfigDialog.F750.Effects", new Rect2I(27, 236, 47, 23), "ConfigDialog"),
        new("ConfigDialog.F750.EffectsVolume", new Rect2I(27, 266, 94, 21), "ConfigDialog"),
        new("ConfigDialog.F750.Ambience", new Rect2I(27, 311, 97, 22), "ConfigDialog"),
        new("ConfigDialog.F750.ShadowBlend", new Rect2I(27, 339, 100, 22), "ConfigDialog"),
    };
    private static readonly ReplacementLabel[] F750ReplacementLabels =
    {
        new("ConfigDialog.F750.Label.Title", "设置", new Rect2I(27, 138, 75, 22), "ConfigDialog"),
        new("ConfigDialog.F750.Label.Bgm", "背景音乐", new Rect2I(27, 164, 90, 22), "ConfigDialog"),
        new("ConfigDialog.F750.Label.BgmVolume", "背景音乐音量", new Rect2I(27, 194, 94, 21), "ConfigDialog"),
        new("ConfigDialog.F750.Label.Effects", "音效", new Rect2I(27, 236, 47, 23), "ConfigDialog"),
        new("ConfigDialog.F750.Label.EffectsVolume", "音效音量", new Rect2I(27, 266, 94, 21), "ConfigDialog"),
        new("ConfigDialog.F750.Label.Ambience", "环境音效", new Rect2I(27, 311, 97, 22), "ConfigDialog"),
        new("ConfigDialog.F750.Label.ShadowBlend", "阴影透明效果", new Rect2I(27, 339, 100, 22), "ConfigDialog"),
    };

    internal sealed record FrameOverlay(Vector2I CanvasSize, Vector2I ScreenOrigin, TextMask[] Masks, ReplacementLabel[] Labels);
    private static readonly Dictionary<(string Window, LibraryFile Library, int Frame), FrameOverlay> Overlays = CreateOverlays();

    private static Dictionary<(string, LibraryFile, int), FrameOverlay> CreateOverlays()
    {
        var result = new Dictionary<(string, LibraryFile, int), FrameOverlay>();
        foreach (var (window, resource) in WindowResources)
            result.Add((window, resource.Library, resource.Frame), new(new(256, 512), resource.Origin + resource.SourceOffset,
                Array.FindAll(F750Masks, mask => mask.Window == window), Array.FindAll(F750ReplacementLabels, label => label.Window == window)));

        void Add(string window, int frame, Vector2I size, Vector2I origin,
            params (string Id, string Text, Rect2I Mask, Rect2I Label, GlyphColor Color)[] entries)
        {
            var masks = new TextMask[entries.Length];
            var labels = new ReplacementLabel[entries.Length];
            for (int i = 0; i < entries.Length; i++)
            {
                var entry = entries[i];
                string id = $"{window}.F{frame}.{entry.Id}";
                masks[i] = new(id, entry.Mask, window, 2) { Glyph = entry.Color };
                labels[i] = new(id + ".Label", entry.Text, entry.Label, window);
            }
            result.Add((window, LibraryFile.GameInter, frame), new(size, origin, masks, labels));
        }

        void AddMaskOnly(string window, int frame, TextMask mask)
        {
            var key = (window, LibraryFile.GameInter, frame);
            FrameOverlay overlay = result[key];
            var masks = new TextMask[overlay.Masks.Length + 1];
            Array.Copy(overlay.Masks, masks, overlay.Masks.Length);
            masks[^1] = mask;
            result[key] = overlay with { Masks = masks };
        }

        // Source rectangles are on the untrimmed canvases. Pressed frames use sprite-local coordinates.
        const string guild = nameof(GuildDialog);
        (string Id, string Text, int X, int Y, int Frame)[] guildButtons =
        {
            ("Promote", "会员升级", 136, 398, 611),
            ("Kick", "踢出成员", 136, 424, 613),
            ("Transfer", "盟主转让", 223, 424, 615),
            ("Invite", "邀请入会", 411, 398, 617),
            ("Notice", "行会公告", 499, 398, 619),
            ("Leave", "退出行会", 586, 398, 621),
            ("Disband", "解散行会", 411, 424, 623),
            ("Close", "关闭行会窗", 499, 424, 625),
        };
        var guildLabels = new List<(string, string, Rect2I, Rect2I, GlyphColor)>
        {
            ("Title", "行会", new(233, 50, 43, 21), new(233, 50, 43, 21), GlyphColor.Gold),
        };
        foreach (var (id, text, x, y, frame) in guildButtons)
        {
            guildLabels.Add((id, text, new(x + 122, y + 13, 57, 16), new(x + 116, y + 11, 72, 18), GlyphColor.White));
            Add(guild, frame, new(80, 20), new(x, y), (id, text, new(7, 2, 64, 16), new(4, 0, 72, 18), GlyphColor.Light));
        }
        Add(guild, 600, new(1024, 512), new(-112, -11), guildLabels.ToArray());

        Add(nameof(NoticeDialog), 602, new(1024, 256), new(-113, 108),
            ("Title", "系统提示", new(239, 21, 69, 22), new(239, 21, 69, 22), GlyphColor.Gold));
        Add(nameof(ExitGameDialog), 800, new(512, 256), new(144, 140),
            ("Question", "是否退出游戏？", new(153, 102, 207, 27), new(153, 102, 207, 27), GlyphColor.Light),
            ("Yes", "退出", new(247, 139, 33, 13), new(242, 137, 44, 18), GlyphColor.White),
            ("No", "取消", new(297, 139, 33, 13), new(293, 137, 44, 18), GlyphColor.White));
        var exitOverlay = result[(nameof(ExitGameDialog), LibraryFile.GameInter, 800)];
        exitOverlay.Masks[0] = exitOverlay.Masks[0] with { Expansion = 16, ExpansionY = 2 };

        const string horse = nameof(HorseDialog);
        Add(horse, 850, new(512, 512), new(-118, -94),
            ("Mount", "上马", new(137, 336, 38, 15), new(147, 339, 42, 18), GlyphColor.White),
            ("Dismount", "下马", new(184, 336, 51, 15), new(193, 339, 58, 18), GlyphColor.White),
            ("Hide", "收起坐骑", new(242, 335, 50, 16), new(252, 339, 58, 18), GlyphColor.White),
            ("Show", "召出坐骑", new(302, 336, 49, 15), new(311, 339, 54, 18), GlyphColor.White),
            ("Weight", "重量", new(147, 361, 29, 17), new(147, 361, 29, 17), GlyphColor.Gold),
            ("Stamina", "耐力", new(253, 360, 57, 17), new(253, 360, 57, 17), GlyphColor.Gold));
        Add(horse, 861, new(44, 20), new(28, 244), ("Mount", "上马", new(3, 2, 38, 16), new(1, 1, 42, 18), GlyphColor.Light));
        Add(horse, 863, new(60, 20), new(74, 244), ("Dismount", "下马", new(3, 2, 54, 16), new(1, 1, 58, 18), GlyphColor.Light));
        Add(horse, 865, new(60, 20), new(133, 244), ("Hide", "收起坐骑", new(3, 2, 54, 16), new(1, 1, 58, 18), GlyphColor.Light));
        Add(horse, 867, new(56, 20), new(192, 244), ("Show", "召出坐骑", new(2, 2, 52, 16), new(1, 1, 54, 18), GlyphColor.Light));

        Add(nameof(GroupDialog), 900, new(256, 256), new(272, 117),
            ("Invite", "邀请", new(26, 204, 37, 14), new(17, 203, 60, 20), GlyphColor.White),
            ("Remove", "移除", new(97, 204, 42, 14), new(80, 203, 76, 20), GlyphColor.DimWhite),
            ("Leave", "离开队伍", new(175, 204, 41, 14), new(159, 203, 76, 20), GlyphColor.White));
        // F900 的“그룹 허용”底字由现有 GroupDialog._legacyAllowLabel 绘制动态
        // “[允许]/[拒绝]”覆盖；只清除韩文，保留状态文字与权限按钮回调。
        AddMaskOnly(nameof(GroupDialog), 900,
            new TextMask("GroupDialog.F900.AllowState", new Rect2I(40, 55, 78, 28), nameof(GroupDialog), 2)
            {
                Glyph = GlyphColor.Gold,
                ExpansionY = 2,
                SampleRadius = 8,
            });

        Add(nameof(TradeDialog), 1050, new(512, 512), new(-14, -91),
            ("Confirm", "确认交易", new(382, 115, 34, 18), new(374, 114, 48, 21), GlyphColor.White));
        Add(nameof(LegacyEiDialog), 150, new(44, 20), new(0x33, 0x7D),
            ("Yes", "是", new(13, 5, 20, 11), new(0, 0, 44, 20), GlyphColor.White));
        Add(nameof(LegacyEiDialog), 151, new(44, 20), new(0x33, 0x7D),
            ("Yes", "是", new(13, 5, 20, 11), new(0, 0, 44, 20), GlyphColor.White));
        Add(nameof(LegacyEiDialog), 152, new(44, 20), new(0x33, 0x7D),
            ("Yes", "是", new(13, 5, 20, 11), new(0, 0, 44, 20), GlyphColor.White));
        Add(nameof(LegacyEiDialog), 153, new(44, 20), new(0xF4, 0x7D),
            ("No", "否", new(13, 5, 20, 11), new(0, 0, 44, 20), GlyphColor.White));
        Add(nameof(LegacyEiDialog), 154, new(44, 20), new(0xF4, 0x7D),
            ("No", "否", new(13, 5, 20, 11), new(0, 0, 44, 20), GlyphColor.White));
        Add(nameof(LegacyEiDialog), 155, new(44, 20), new(0xF4, 0x7D),
            ("No", "否", new(13, 5, 20, 11), new(0, 0, 44, 20), GlyphColor.White));
        Add(nameof(QuestDialog), 700, new(512, 512), new(-86, -36),
            ("Current", "任务", new(168, 106, 56, 16), new(168, 106, 56, 16), GlyphColor.Contrast),
            ("Done", "已完成任务", new(238, 106, 92, 16), new(238, 106, 92, 16), GlyphColor.Contrast));
        Add(nameof(CharacterDialog), 201, new(1024, 512), new(-252, -92),
            ("Status", "状态", new(538, 116, 78, 18), new(538, 116, 78, 18), GlyphColor.Gold));
        FrameOverlay status = result[(nameof(CharacterDialog), LibraryFile.GameInter, 201)];
        status.Masks[0] = status.Masks[0] with { Expansion = 4, ExpansionY = 3, SampleRadius = 12 };
        return result;
    }

    internal static FrameOverlay FindOverlay(string window, LibraryFile library, int frame)
        => AutoLoginArgs.LegacyUi && !AutoLoginArgs.Handheld ? GetOverlay(window, library, frame) : null;

    internal static FrameOverlay GetOverlay(string window, LibraryFile library, int frame)
        => Overlays.GetValueOrDefault((window, library, frame));

    internal sealed class MaskCache
    {
        private Texture2D _source;
        private Texture2D _masked;
        private FrameOverlay _overlay;

        public Texture2D GetTexture(Texture2D source, FrameOverlay overlay)
        {
            if (_source == source && _overlay == overlay) return _masked;
            using var image = source.GetImage();
            _masked = source;
            if (image != null && !image.IsEmpty())
            {
                using var patched = InpaintLegacyText(image, overlay.Masks);
                _masked = ImageTexture.CreateFromImage(patched);
            }
            _source = source;
            _overlay = overlay;
            return _masked;
        }
    }

    internal static void DrawReplacementText(CanvasItem canvas, Rect2 destination, Vector2 sourceSize,
        ReplacementLabel[] labels, Color tint, Func<ReplacementLabel, bool> isEnabled)
    {
        var font = MirSkin.GetFont();
        if (font == null || labels.Length == 0) return;
        float scale = canvas.GetGlobalTransformWithCanvas().X.Length();
        if (scale < .01f) return;
        Vector2 ratio = destination.Size / sourceSize;
        canvas.DrawSetTransform(Vector2.Zero, 0, Vector2.One / scale);
        foreach (var label in labels)
        {
            Vector2 size = (Vector2)label.SourceRect.Size * ratio * scale;
            Vector2 center = (destination.Position + (Vector2)label.SourceRect.Position * ratio) * scale + size / 2;
            int fontSize = MirSkin.PhysicalSize(10);
            Vector2 measured = font.GetStringSize(label.Text, HorizontalAlignment.Left, -1, fontSize);
            while (fontSize > 1 && (measured.X > size.X - 2 || measured.Y > size.Y))
                measured = font.GetStringSize(label.Text, HorizontalAlignment.Left, -1, --fontSize);
            Vector2 baseline = new(Mathf.Round(center.X - measured.X / 2),
                Mathf.Round(center.Y - measured.Y / 2 + font.GetAscent(fontSize)));
            Color colour = new Color(1f, .85f, .3f) * tint;
            if (isEnabled?.Invoke(label) == false) colour *= new Color(.55f, .55f, .55f, 1f);
            canvas.DrawStringOutline(font, baseline, label.Text, HorizontalAlignment.Left, -1, fontSize, 1, new Color(0, 0, 0, tint.A));
            canvas.DrawString(font, baseline, label.Text, HorizontalAlignment.Left, -1, fontSize, colour);
        }
        canvas.DrawSetTransform(Vector2.Zero, 0, Vector2.One);
    }

    public static IReadOnlyList<ReplacementLabel> ReplacementLabels => F750ReplacementLabels;

    public static IReadOnlyList<TextMask> TextMasks => F750Masks;

    public static bool ValidateTextMasks(out string details)
        => ValidateTextMasks(F750Masks, F750ReplacementLabels, out details) && ValidateAdditionalOverlays(out details);

    private static bool ValidateAdditionalOverlays(out string details)
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var mask in F750Masks) ids.Add(mask.Id);
        foreach (var label in F750ReplacementLabels) ids.Add(label.Id);
        var errors = new List<string>();
        foreach (var (key, overlay) in Overlays)
        {
            if (key.Frame == 750) continue;
            if (overlay.Masks.Length < overlay.Labels.Length)
                errors.Add($"replacement labels exceed masks for {key}");
            foreach (var mask in overlay.Masks)
            {
                Check(mask.Id, mask.Window, mask.SourceRect);
                if (mask.Expansion < 0 || mask.Expansion > MaxMaskExpansion || mask.ExpansionY < 0 || mask.ExpansionY > MaxMaskExpansion)
                    errors.Add($"invalid mask expansion {mask.Id}");
            }
            foreach (var label in overlay.Labels)
            {
                string maskId = label.Id.EndsWith(".Label", StringComparison.Ordinal)
                    ? label.Id.Substring(0, label.Id.Length - ".Label".Length)
                    : string.Empty;
                bool hasMask = false;
                foreach (var mask in overlay.Masks)
                    if (mask.Id == maskId) { hasMask = true; break; }
                if (!hasMask) errors.Add($"replacement label has no source mask {label.Id}");
                Check(label.Id, label.Window, label.SourceRect);
                if (string.IsNullOrWhiteSpace(label.Text)) errors.Add($"empty replacement label {label.Id}");
            }

            void Check(string id, string window, Rect2I rect)
            {
                if (!ids.Add(id)) errors.Add($"duplicate id {id}");
                if (window != key.Window || key.Library != LibraryFile.GameInter
                    || !id.StartsWith($"{key.Window}.F{key.Frame}.", StringComparison.Ordinal))
                    errors.Add($"unknown window/resource mapping {window} for {id}");
                if (rect.Size.X <= 0 || rect.Size.Y <= 0 || !new Rect2I(Vector2I.Zero, overlay.CanvasSize).Encloses(rect))
                    errors.Add($"out-of-frame text {id}");
                if (!new Rect2I(0, 0, 800, 600).Encloses(new Rect2I(rect.Position + overlay.ScreenOrigin, rect.Size)))
                    errors.Add($"out-of-viewport text {id}");
            }
        }
        details = string.Join("; ", errors);
        return errors.Count == 0;
    }

    public static bool ValidateTextMasks(IEnumerable<TextMask> masks, IEnumerable<ReplacementLabel> labels, out string details)
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);
        var errors = new List<string>();
        foreach (TextMask mask in masks)
        {
            if (!ids.Add(mask.Id)) errors.Add($"duplicate id {mask.Id}");
            if (mask.SourceRect.Position.X < 0 || mask.SourceRect.Position.Y < 0
                || mask.SourceRect.End.X > 256 || mask.SourceRect.End.Y > 512
                || mask.SourceRect.Size.X <= 0 || mask.SourceRect.Size.Y <= 0)
                errors.Add($"out-of-frame mask {mask.Id}");
            if (mask.Expansion < 0 || mask.Expansion > MaxMaskExpansion || mask.ExpansionY < 0 || mask.ExpansionY > MaxMaskExpansion)
                errors.Add($"invalid mask expansion {mask.Id}");
            if (!WindowResources.TryGetValue(mask.Window, out WindowResource resource)
                || resource.Library != LibraryFile.GameInter || resource.Frame != 750)
            {
                errors.Add($"unknown window/resource mapping {mask.Window} for {mask.Id}");
                continue;
            }
            Vector2 scale = resource.Stretch
                ? new Vector2(resource.Size.X / 256f, resource.Size.Y / 512f)
                : Vector2.One;
            Vector2I frameOrigin = resource.Origin + resource.SourceOffset;
            Rect2I screenRect = new(frameOrigin + new Vector2I(Mathf.FloorToInt(mask.SourceRect.Position.X * scale.X), Mathf.FloorToInt(mask.SourceRect.Position.Y * scale.Y)),
                new Vector2I(Mathf.CeilToInt(mask.SourceRect.Size.X * scale.X), Mathf.CeilToInt(mask.SourceRect.Size.Y * scale.Y)));
            if (screenRect.Position.X < 0 || screenRect.Position.Y < 0
                || screenRect.End.X > 800 || screenRect.End.Y > 600)
                errors.Add($"out-of-viewport text {mask.Id}");
        }
        foreach (ReplacementLabel label in labels)
        {
            if (!ids.Add(label.Id)) errors.Add($"duplicate id {label.Id}");
            if (string.IsNullOrWhiteSpace(label.Text)) errors.Add($"empty replacement label {label.Id}");
            if (label.SourceRect.Position.X < 0 || label.SourceRect.Position.Y < 0
                || label.SourceRect.End.X > 256 || label.SourceRect.End.Y > 512
                || label.SourceRect.Size.X <= 0 || label.SourceRect.Size.Y <= 0)
                errors.Add($"out-of-frame replacement label {label.Id}");
            if (!WindowResources.TryGetValue(label.Window, out WindowResource resource)
                || resource.Library != LibraryFile.GameInter || resource.Frame != 750)
            {
                errors.Add($"unknown window/resource mapping {label.Window} for {label.Id}");
                continue;
            }
            Vector2 scale = resource.Stretch
                ? new Vector2(resource.Size.X / 256f, resource.Size.Y / 512f)
                : Vector2.One;
            Vector2I origin = resource.Origin + resource.SourceOffset;
            Rect2I screenRect = new(origin + new Vector2I(Mathf.FloorToInt(label.SourceRect.Position.X * scale.X), Mathf.FloorToInt(label.SourceRect.Position.Y * scale.Y)),
                new Vector2I(Mathf.CeilToInt(label.SourceRect.Size.X * scale.X), Mathf.CeilToInt(label.SourceRect.Size.Y * scale.Y)));
            if (screenRect.Position.X < 0 || screenRect.Position.Y < 0
                || screenRect.End.X > 800 || screenRect.End.Y > 600)
                errors.Add($"out-of-viewport replacement label {label.Id}");
        }
        details = string.Join("; ", errors);
        return errors.Count == 0;
    }

    public bool ConfigureF750Masks(string window, Vector2I sourceOffset)
    {
        if (!AutoLoginArgs.LegacyUi || AutoLoginArgs.Handheld || LibraryFile != LibraryFile.GameInter || Index != 750
            || !WindowResources.TryGetValue(window, out WindowResource resource)
            || resource.Library != LibraryFile || resource.Frame != Index || resource.SourceOffset != sourceOffset)
            return false;
        MaskWindow = window;
        MaskSourceOffset = sourceOffset;
        Visible = true;
        QueueRedraw();
        return true;
    }

    private static bool IsLegacyTextPixel(Color color, GlyphColor glyph)
    {
        if (color.A <= .2f) return false;
        bool gold = color.R > .50f && color.G > .30f && color.B < .70f
            && color.R - color.G > .12f && color.G - color.B > .10f;
        float low = Mathf.Min(color.R, Mathf.Min(color.G, color.B));
        float high = Mathf.Max(color.R, Mathf.Max(color.G, color.B));
        bool white = low > .66f && high - low < .18f;
        return glyph switch
        {
            GlyphColor.White => white,
            GlyphColor.Light => gold || white,
            GlyphColor.DimWhite => low > .20f && high - low < .075f,
            _ => gold,
        };
    }
    private static bool IsLegacyContrastTextPixel(Image source, int x, int y)
    {
        Color target = source.GetPixel(x, y);
        if (target.A <= .2f) return false;
        float targetLuminance = target.R * .299f + target.G * .587f + target.B * .114f;
        float surroundingLuminance = 0;
        int samples = 0;
        for (int dy = -2; dy <= 2; dy++)
        for (int dx = -2; dx <= 2; dx++)
        {
            if (dx == 0 && dy == 0) continue;
            int px = x + dx;
            int py = y + dy;
            if (px < 0 || py < 0 || px >= source.GetWidth() || py >= source.GetHeight()) continue;
            Color sample = source.GetPixel(px, py);
            if (sample.A <= .2f) continue;
            surroundingLuminance += sample.R * .299f + sample.G * .587f + sample.B * .114f;
            samples++;
        }
        return samples > 0 && Mathf.Abs(surroundingLuminance / samples - targetLuminance) > .078f;
    }

    private static Image InpaintLegacyText(Image source, TextMask[] masks)
    {
        Image result = (Image)source.Duplicate();
        foreach (TextMask mask in masks)
        {
            Rect2I rect = mask.SourceRect.Intersection(new Rect2I(0, 0, source.GetWidth(), source.GetHeight()));
            if (rect.Size.X <= 0 || rect.Size.Y <= 0) continue;
            int width = rect.Size.X;
            int height = rect.Size.Y;
            var glyphPixels = new bool[width, height];
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                glyphPixels[x, y] = mask.Glyph == GlyphColor.Contrast
                    ? IsLegacyContrastTextPixel(source, rect.Position.X + x, rect.Position.Y + y)
                    : IsLegacyTextPixel(source.GetPixel(rect.Position.X + x, rect.Position.Y + y), mask.Glyph);

            var expanded = (bool[,])glyphPixels.Clone();
            int expansionY = mask.ExpansionY == 0 ? mask.Expansion : mask.ExpansionY;
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                if (!glyphPixels[x, y]) continue;
                for (int dy = -expansionY; dy <= expansionY; dy++)
                for (int dx = -mask.Expansion; dx <= mask.Expansion; dx++)
                {
                    int px = x + dx;
                    int py = y + dy;
                    if (px >= 0 && px < width && py >= 0 && py < height)
                        expanded[px, py] = true;
                }
            }

            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                if (!expanded[x, y]) continue;
                float originalAlpha = source.GetPixel(rect.Position.X + x, rect.Position.Y + y).A;
                if (originalAlpha <= .2f) continue;
                bool found = false;
                Color fill = default;
                int defaultRadius = mask.Glyph == GlyphColor.Gold ? 4 : 8;
                int maxSampleRadius = Math.Max(Math.Max(defaultRadius, mask.SampleRadius), Math.Max(mask.Expansion, expansionY));
                for (int radius = 1; radius <= maxSampleRadius && !found; radius++)
                {
                    int bestDistance = int.MaxValue;
                    for (int dy = -radius; dy <= radius; dy++)
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        int distance = dx * dx + dy * dy;
                        if (distance > radius * radius || distance >= bestDistance) continue;
                        int px = x + dx;
                        int py = y + dy;
                        if (px < 0 || px >= width || py < 0 || py >= height || expanded[px, py]) continue;
                        Color sample = source.GetPixel(rect.Position.X + px, rect.Position.Y + py);
                        if (sample.A <= .2f || IsLegacyTextPixel(sample, mask.Glyph)) continue;
                        bestDistance = distance;
                        fill = sample;
                        found = true;
                    }
                }
                if (found)
                    result.SetPixel(rect.Position.X + x, rect.Position.Y + y, new Color(fill, originalAlpha));
            }
        }
        return result;
    }

    protected override void DrawControl()
    {
        if (Index < 0 || Size.X <= 0 || Size.Y <= 0) return;
        Texture2D texture = MirSkin.GetTexture(LibraryFile, Index);
        if (texture == null) return;
        Rect2 destination = new(Vector2.Zero, Size);
        if (PreserveAspect)
        {
            float scale = Mathf.Min(Size.X / texture.GetWidth(), Size.Y / texture.GetHeight());
            Vector2 scaled = texture.GetSize() * scale;
            destination = new Rect2((Size - scaled) / 2f, scaled);
        }
        var overlay = FindOverlay(MaskWindow, LibraryFile, Index);
        if (overlay != null)
        {
            DrawTextureRect(_maskCache.GetTexture(texture, overlay), destination, false);
            return;
        }
        if (DrawFrame) DrawTextureRect(texture, destination, false);
    }
}
