using System;
using System.Collections.Generic;
using Godot;
using Library;
using ZirconClient.Scripts;
using ZirconClient.HandheldActions;
using Time = Godot.Time;

namespace ZirconClient.Controls;

/// <summary>
/// 掌机专用极简优雅 HUD (TG5040 640x360 内部视口)。
/// - 左上角：生命红条、魔法蓝条、经验金条及 Buff 栏
/// - 顶部居中：目标/怪物属性条 (仅在有目标时浮现，不占常驻空间)
/// - 右上角：圆形雷达小地图
/// - 左下角：固定药水/功能槽 (透明悬浮圆形按钮群，无死板黑框)
/// - 右下角：技能与操作动作栏 (透明悬浮圆形按钮群，支持冷却倒计时与翻页提示)
/// </summary>
public partial class HandheldHud : Control
{
    private readonly GameScene _game;
    private readonly List<int> _buffIcons = new();
    private readonly HandheldBindingChoice[] _directActions = new HandheldBindingChoice[6];
    private readonly HandheldBindingChoice[] _fixedActions = new HandheldBindingChoice[6];
    private readonly HandheldMiniMap _map = new();
    private HandheldActionSnapshot _actionState;
    private Rect2[] _layout, _actionSlots;
    private int _shownPage = -1;
    private Font _font;
    private double _nextRefresh, _toastUntil;
    private string _toast = "";

    // 优雅掌机调色盘 (微透墨绿、柔金、亮金、绯红、海蓝、琥珀金)
    private static readonly Color BarBg = new(0.04f, 0.06f, 0.05f, 0.72f);
    private static readonly Color BarEdge = new(0.55f, 0.60f, 0.50f, 0.45f);
    private static readonly Color Text = new(0.95f, 0.94f, 0.90f);
    private static readonly Color Muted = new(0.72f, 0.76f, 0.70f);
    private static readonly Color Gold = new(0.88f, 0.76f, 0.46f);
    private static readonly Color GoldBright = new(1.0f, 0.88f, 0.55f);
    private static readonly Color HealthRed = new(0.85f, 0.22f, 0.20f, 0.95f);
    private static readonly Color ManaBlue = new(0.20f, 0.52f, 0.88f, 0.95f);
    private static readonly Color XpGold = new(0.95f, 0.75f, 0.25f, 0.95f);
    private static readonly Color CircleSlotBg = new(0.06f, 0.10f, 0.08f, 0.76f);
    private static readonly Color CircleSlotPressed = new(0.24f, 0.38f, 0.22f, 0.90f);
    private static readonly Color CircleSlotEdge = new(0.68f, 0.72f, 0.60f, 0.65f);

    public static float ResourceFraction(int current, int maximum) => maximum <= 0 ? 0 : Math.Clamp(current / (float)maximum, 0, 1);

    internal static Rect2[] ActionSlotBounds() => ActionSlotBounds(new Vector2(640, 360));
    internal static Rect2[] ActionSlotBounds(Vector2 viewport)
    {
        var area = new Rect2(viewport.X - 16 - 148, viewport.Y - 16 - 94, 148, 94);
        return new[] {
            new Rect2(area.Position + new Vector2(108, 20), new Vector2(28, 28)), // X
            new Rect2(area.Position + new Vector2(108, 54), new Vector2(28, 28)), // Y
            new Rect2(area.Position + new Vector2(44, 20), new Vector2(28, 28)),  // ↑
            new Rect2(area.Position + new Vector2(44, 54), new Vector2(28, 28)),  // ↓
            new Rect2(area.Position + new Vector2(10, 54), new Vector2(28, 28)),  // ←
            new Rect2(area.Position + new Vector2(76, 54), new Vector2(28, 28))   // →
        };
    }

    public static Rect2[] LayoutForViewport(Vector2 v)
    {
        float m = 16;
        var actions = new Rect2(v.X - m - 148, v.Y - m - 94, 148, 94);
        return new[] {
            new Rect2(m, 14, 180, 9),                 // 0: 生命值槽
            new Rect2(m, 26, 155, 7),                 // 1: 魔法值槽
            new Rect2(v.X - m - 78, 12, 78, 78),      // 2: 小地图
            new Rect2(m, v.Y - m - 76, 150, 76),      // 3: 左下角固定快捷位 (Fixed Actions)
            actions,                                   // 4: 右下角操作位 (Direct Actions)
            new Rect2((v.X - 190) / 2f, 12, 190, 26)  // 5: 顶部中央怪物属性条
        };
    }

    public HandheldHud(GameScene game)
    {
        _game = game;
        MouseFilter = MouseFilterEnum.Ignore;
        ZIndex = 80;
        _font = MirSkin.GetFont() ?? ThemeDB.FallbackFont;
        AddChild(_map);
        SetProcess(true);
    }

    public void ShowToast(string text)
    {
        _toast = text ?? "";
        _toastUntil = Time.GetTicksMsec() + 1400;
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        if (_game == null || !Visible) return;
        if (_font == null) _font = MirSkin.GetFont() ?? ThemeDB.FallbackFont;
        Scale = Vector2.One / Math.Max(0.01f, GameScene.UiScale);
        var v = GetViewport().GetVisibleRect().Size;
        if (v.X <= 0 || v.Y <= 0) return;
        if (_layout == null || Size != v)
        {
            Size = v;
            _layout = LayoutForViewport(v);
            _actionSlots = ActionSlotBounds(v);
            _map.Position = _layout[2].Position;
            _map.Size = _layout[2].Size;
        }
        _map.Source = _game.HandheldMiniMapSource;
        _map.PlayerDirection = _game.HandheldPlayerDirection;
        double now = Time.GetTicksMsec();
        _actionState = _game.HandheldActionState;
        if (now >= _nextRefresh || (_actionState != null && _shownPage != _actionState.CurrentPage))
        {
            _shownPage = _actionState?.CurrentPage ?? 0;
            _nextRefresh = now + 200;
            for (int i = 0; i < _directActions.Length; i++) _directActions[i] = _game.HandheldDirectAction(i);
            for (int i = 0; i < _fixedActions.Length; i++) _fixedActions[i] = _game.HandheldFixedAction(FixedKeys[i]);
            _game.FillHandheldHudBuffs(_buffIcons);
        }
        QueueRedraw();
    }

    private void Label(Vector2 at, string text, int size = 9, Color? colour = null, float width = -1)
    {
        if (_font == null || string.IsNullOrEmpty(text)) return;
        int px = MirSkin.ScaledSize(size);
        DrawString(_font, at + new Vector2(0, 1), text, HorizontalAlignment.Left, width, px, new Color(0, 0, 0, 0.92f));
        DrawString(_font, at, text, HorizontalAlignment.Left, width, px, colour ?? Text);
    }

    private string Fit(string text, int size, float width)
    {
        if (string.IsNullOrEmpty(text) || width <= 0) return text ?? "";
        if (_font == null) return text;
        int px = MirSkin.ScaledSize(size);
        if (_font.GetStringSize(text, fontSize: px).X <= width) return text;
        string cut = text;
        while (cut.Length > 1 && _font.GetStringSize(cut + "…", fontSize: px).X > width) cut = cut[..^1];
        return cut + "…";
    }

    private void DrawBar(Rect2 r, float fraction, Color fill, string labelText = null)
    {
        DrawRect(r, BarBg);
        DrawRect(r, BarEdge, false, 1);
        var inner = new Rect2(r.Position + Vector2.One, new Vector2(Math.Max(0, (r.Size.X - 2) * fraction), r.Size.Y - 2));
        if (inner.Size.X > 0) DrawRect(inner, fill);
        if (!string.IsNullOrEmpty(labelText) && _font != null)
        {
            int px = MirSkin.ScaledSize(7);
            float textW = _font.GetStringSize(labelText, fontSize: px).X;
            Vector2 textPos = new(r.Position.X + (r.Size.X - textW) / 2f, r.Position.Y + r.Size.Y - 1);
            DrawString(_font, textPos + new Vector2(0, 1), labelText, HorizontalAlignment.Left, -1, px, new Color(0, 0, 0, 0.85f));
            DrawString(_font, textPos, labelText, HorizontalAlignment.Left, -1, px, Text);
        }
    }

    private void Icon(Rect2 rect, Texture2D texture, float alpha = 1)
    {
        if (texture == null) return;
        var size = texture.GetSize();
        if (size.X <= 0 || size.Y <= 0) return;
        size *= Math.Min(rect.Size.X / size.X, rect.Size.Y / size.Y);
        DrawTextureRect(texture, new Rect2(rect.Position + (rect.Size - size) / 2, size), false, new Color(1, 1, 1, alpha));
    }

    public override void _Draw()
    {
        if (_layout == null || _layout.Length < 6 || _actionSlots == null || _actionSlots.Length < 6 || _game == null) return;

        // 1. 左上角：生命红条、魔法蓝条、经验金条及 Buff 栏
        DrawTopStatusBars();

        // 2. 顶部中央：目标/怪物属性条 (有目标时居中优雅浮现)
        DrawTopTargetBar();

        // 3. 左下角：固定药水/功能槽 (透明悬浮圆形群)
        DrawCircularFixedActions();

        // 4. 右下角：技能与操作动作栏 (透明悬浮圆形群)
        DrawCircularDirectActions();

        // 5. 肩键长按/组合键悬浮提示
        DrawShoulderHint();

        // 6. 浮动 Toast 消息
        if (Time.GetTicksMsec() < _toastUntil && _font != null && !string.IsNullOrEmpty(_toast))
        {
            float w = _font.GetStringSize(_toast, fontSize: MirSkin.ScaledSize(10)).X;
            Label(new Vector2((Size.X - w) / 2, Size.Y - 56), _toast, 10, GoldBright);
        }
    }

    /// <summary>
    /// 顶部状态条：HP 红条、MP 蓝条、EXP 经验条与 Buff 栏
    /// </summary>
    private void DrawTopStatusBars()
    {
        float curHp = _game.CurrentHealth;
        float maxHp = Math.Max(1, _game.PlayerStats?[Stat.Health] ?? 1);
        float hpFrac = ResourceFraction((int)curHp, (int)maxHp);
        var hpRect = _layout[0];
        DrawBar(hpRect, hpFrac, HealthRed, $"{curHp:N0}/{maxHp:N0}");

        float curMp = _game.CurrentMana;
        float maxMp = Math.Max(1, _game.PlayerStats?[Stat.Mana] ?? 1);
        float mpFrac = ResourceFraction((int)curMp, (int)maxMp);
        var mpRect = _layout[1];
        DrawBar(mpRect, mpFrac, ManaBlue, $"{curMp:N0}/{maxMp:N0}");

        // 经验条 (EXP Bar)
        decimal curXp = _game.PlayerExperience;
        decimal maxXp = _game.PlayerMaxExperience;
        float xpFrac = maxXp > 0 ? (float)Math.Clamp(curXp / maxXp, 0, 1) : 0f;
        var xpRect = new Rect2(mpRect.Position.X, mpRect.Position.Y + mpRect.Size.Y + 3, mpRect.Size.X, 4);
        DrawRect(xpRect, BarBg);
        DrawRect(xpRect, BarEdge, false, 1);
        if (xpFrac > 0) DrawRect(new Rect2(xpRect.Position + Vector2.One, new Vector2(Math.Max(0, (xpRect.Size.X - 2) * xpFrac), xpRect.Size.Y - 2)), XpGold);
        Label(new Vector2(xpRect.End.X + 6, xpRect.Position.Y + 4), $"Lv.{_game.PlayerLevel}  {xpFrac * 100:0.0}%", 7, Gold);

        // Buff 栏
        float buffY = xpRect.End.Y + 4;
        for (int i = 0; i < Math.Min(8, _buffIcons.Count); i++)
            Icon(new Rect2(hpRect.Position.X + i * 14, buffY, 12, 12), MirSkin.GetTexture(LibraryFile.CBIcon, _buffIcons[i]));
        if (_buffIcons.Count > 8) Label(new Vector2(hpRect.Position.X + 8 * 14 + 2, buffY + 10), $"+{_buffIcons.Count - 8}", 7, Muted);
    }

    /// <summary>
    /// 顶部中央目标条：有选中/锁定目标时浮现，无目标时完全隐藏
    /// </summary>
    private void DrawTopTargetBar()
    {
        if (_layout == null || _layout.Length <= 5) return;
        var targetInfo = _game.HandheldHudTarget();
        if (string.IsNullOrWhiteSpace(targetInfo.Name)) return;

        var area = _layout[5];
        DrawRect(area, BarBg);
        DrawRect(area, targetInfo.Locked ? Gold : BarEdge, false, targetInfo.Locked ? 2 : 1);

        string lockPrefix = targetInfo.Locked ? "⌖ " : "";
        string title = Fit(lockPrefix + targetInfo.Name, 9, area.Size.X - 52);
        Label(area.Position + new Vector2(6, 11), title, 9, targetInfo.Locked ? GoldBright : Text);

        if (targetInfo.Health.HasValue)
        {
            var hpRect = new Rect2(area.Position + new Vector2(6, 15), new Vector2(area.Size.X - 12, 6));
            DrawBar(hpRect, targetInfo.Health.Value, HealthRed);
            int pct = (int)(targetInfo.Health.Value * 100);
            Label(area.Position + new Vector2(area.Size.X - 44, 11), $"{pct}%", 8, Gold);
        }

        var focusObj = _game._handheldFocusObject;
        if (focusObj != null && focusObj.Type == ObjectRenderer.Kind.Monster && focusObj.Stats != null)
        {
            int ac = focusObj.Stats[Stat.MaxAC];
            int mr = focusObj.Stats[Stat.MaxMR];
            string extra = $"Lv.{focusObj.Level}" + (ac > 0 || mr > 0 ? $" · 防{ac} 魔{mr}" : "");
            Label(new Vector2(area.Position.X + area.Size.X + 8, area.Position.Y + 14), extra, 8, Muted);
        }
    }

    /// <summary>
    /// 绘制单个圆形快捷动作槽位 (无矩形黑底，轻盈圆润)
    /// </summary>
    private void DrawCircularSlot(Vector2 center, float radius, HandheldBindingChoice choice, string keyBadge, bool pressed, double cooldownSeconds = 0)
    {
        // 1. 圆盘底座
        DrawCircle(center, radius, pressed ? CircleSlotPressed : CircleSlotBg);

        // 2. 微光金环外边框
        DrawArc(center, radius, 0, Mathf.Tau, 32, pressed ? GoldBright : CircleSlotEdge, pressed ? 2.0f : 1.2f, true);

        // 3. 图标渲染
        if (choice?.Icon != null)
        {
            float iconSize = radius * 1.35f;
            Icon(new Rect2(center - new Vector2(iconSize / 2f, iconSize / 2f), new Vector2(iconSize, iconSize)), choice.Icon);
        }
        else if (choice?.Binding.Kind == ActionKind.Menu)
        {
            Label(center + new Vector2(-4, 4), "⌖", 11, Gold);
        }
        else
        {
            DrawCircle(center, 2f, new Color(0.6f, 0.65f, 0.55f, 0.45f));
        }

        // 4. 技能冷却倒计时半透明遮罩与数字
        if (cooldownSeconds > 0)
        {
            DrawCircle(center, radius - 1, new Color(0.02f, 0.02f, 0.02f, 0.75f));
            string cdText = Math.Ceiling(cooldownSeconds).ToString();
            int px = MirSkin.ScaledSize(10);
            float tw = _font != null ? _font.GetStringSize(cdText, fontSize: px).X : 0;
            Label(new Vector2(center.X - tw / 2f, center.Y + 4), cdText, 10, GoldBright);
        }

        // 5. 按键小角标 (右下微型徽章)
        if (!string.IsNullOrEmpty(keyBadge))
        {
            Vector2 badgePos = center + new Vector2(radius * 0.52f, radius * 0.45f);
            DrawCircle(badgePos, 5.5f, new Color(0.04f, 0.08f, 0.05f, 0.90f));
            DrawArc(badgePos, 5.5f, 0, Mathf.Tau, 16, Gold, 1.0f, true);
            int px = MirSkin.ScaledSize(7);
            if (_font != null)
            {
                float bw = _font.GetStringSize(keyBadge, fontSize: px).X;
                DrawString(_font, new Vector2(badgePos.X - bw / 2f, badgePos.Y + 2.5f), keyBadge, HorizontalAlignment.Left, -1, px, Text);
            }
        }

        // 6. 物品数量标
        if (choice?.Binding.Kind == ActionKind.Item && choice.Detail != null && choice.Detail.StartsWith("持有 ", StringComparison.Ordinal))
        {
            string count = choice.Detail[3..];
            if (count.Length != 0) Label(new Vector2(center.X - radius + 2, center.Y + radius + 1), "x" + count, 7, Gold);
        }
    }

    private static readonly string[] DirectLabels = { "X", "Y", "↑", "↓", "←", "→" };
    private static readonly string[] FixedKeys = { "L2tap", "L2hold", "R2tap", "R2hold", "L1+R1", "L2+R2" };
    private static readonly string[] FixedLabels = { "L2", "L2·", "R2", "R2·", "L1R1", "L2R2" };

    /// <summary>
    /// 左下角固定快捷药水/扳机栏 (透明悬浮圆形群)
    /// </summary>
    private void DrawCircularFixedActions()
    {
        if (_layout == null || _layout.Length <= 3) return;
        var p = _layout[3].Position;
        float r = 13f;
        Vector2[] centers = {
            p + new Vector2(16, 48),  // 0: L2 tap
            p + new Vector2(36, 20),  // 1: L2 hold
            p + new Vector2(62, 48),  // 2: R2 tap
            p + new Vector2(82, 20),  // 3: R2 hold
            p + new Vector2(110, 48), // 4: L1+R1
            p + new Vector2(138, 48)  // 5: L2+R2
        };

        for (int i = 0; i < 6; i++)
        {
            var choice = _fixedActions[i];
            bool active = i < 2 ? _actionState?.Pressed.Contains(HandheldButton.L2) == true
                : i < 4 ? _actionState?.Pressed.Contains(HandheldButton.R2) == true
                : i == 4 ? _actionState?.Pressed.Contains(HandheldButton.L1) == true && _actionState.Pressed.Contains(HandheldButton.R1)
                : _actionState?.Pressed.Contains(HandheldButton.L2) == true && _actionState.Pressed.Contains(HandheldButton.R2);

            DrawCircularSlot(centers[i], r, choice, FixedLabels[i], active);
        }
    }

    /// <summary>
    /// 右下角直接操作图标 (透明悬浮圆形群)
    /// </summary>
    private void DrawCircularDirectActions()
    {
        int page = _actionState?.CurrentPage ?? 0;
        var slots = _actionSlots;
        if (slots == null || slots.Length < 6) return;
        float r = 14f;

        // 翻页小指示 (上方优雅微光点)
        Vector2 pageIndicatorCenter = slots[2].Position + new Vector2(14, -8);
        DrawCircle(pageIndicatorCenter + new Vector2(-6, 0), 2.5f, page == 0 ? Gold : BarEdge);
        DrawCircle(pageIndicatorCenter + new Vector2(6, 0), 2.5f, page == 1 ? Gold : BarEdge);
        Label(pageIndicatorCenter + new Vector2(14, 3), "R1", 7, Muted);

        for (int i = 0; i < slots.Length; i++)
        {
            var slotRect = slots[i];
            Vector2 center = slotRect.Position + slotRect.Size / 2f;
            var choice = _directActions[i];
            bool pressed = _actionState?.Pressed.Contains(HandheldActionPage.DirectButtons()[i]) == true;

            double cd = 0;
            if (choice?.Binding.Kind == ActionKind.Skill && TryCooldown(choice.Binding.StableId, out double sec)) cd = sec;

            DrawCircularSlot(center, r, choice, DirectLabels[i], pressed, cd);
        }
    }

    private bool TryCooldown(string stableId, out double seconds)
    {
        seconds = 0;
        if (!int.TryParse(stableId, out int id)) return false;
        var magic = _game.FindHandheldSkillForHud(id);
        if (magic == null) return false;
        var next = magic.NextCast;
        bool toggle = magic.Info.School == MagicSchool.Toggle || magic.Info.Property == MagicProperty.Toggle
            || magic.Info.Magic is MagicType.Thrusting or MagicType.HalfMoon or MagicType.DestructiveSurge or MagicType.FlameSplash;
        if (toggle && _game.ToggleTime > next) next = _game.ToggleTime;
        seconds = Math.Max(0, (next - Library.Time.Now).TotalSeconds);
        return true;
    }

    private void DrawShoulderHint()
    {
        if (_actionState == null) return;
        bool left = _actionState.Pressed.Contains(HandheldButton.L2);
        bool right = _actionState.Pressed.Contains(HandheldButton.R2);
        bool shoulders = _actionState.Pressed.Contains(HandheldButton.L1) && _actionState.Pressed.Contains(HandheldButton.R1);
        if (!left && !right && !shoulders) return;
        var r = new Rect2(10, Math.Max(90, Size.Y - 214), 180, 96);
        DrawRect(r, BarBg);
        DrawRect(r, BarEdge, false, 1);
        string key = left ? "L2" : right ? "R2" : "L1 + R1";
        Label(r.Position + new Vector2(9, 16), key + " · 快捷触发", 10, Text);
        int tapIndex = left ? 0 : right ? 2 : 4;
        int holdIndex = left ? 1 : right ? 3 : 5;
        Label(r.Position + new Vector2(9, 36), "松手  " + (_fixedActions[tapIndex]?.Name ?? "空"), 9);
        Label(r.Position + new Vector2(9, 54), "长按  " + (_fixedActions[holdIndex]?.Name ?? "空"), 9);
        Label(r.Position + new Vector2(9, 72), "组合  " + (_fixedActions[shoulders ? 4 : 5]?.Name ?? "空"), 9);
        var progress = _actionState.LongPressProgress;
        DrawRect(new Rect2(r.Position + new Vector2(9, 82), new Vector2(162, 4)), new Color("203527"));
        DrawRect(new Rect2(r.Position + new Vector2(9, 82), new Vector2(162 * (float)progress, 4)), Gold);
    }
}