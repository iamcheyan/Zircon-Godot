using System.Collections.Generic;
using System.Linq;
using Godot;
using Library;
using Library.SystemModels;
using ZirconClient.Scripts;
using ZirconClient.Translations;

namespace ZirconClient.Controls;

/// <summary>
/// 任务追踪窗口 (移植自 Client/Scenes/Views/QuestTrackerDialog.cs)。
/// 无标题/边框, 悬停半透明; 数据源 = StartInfo.Quests 中 Track=true 项。
/// QuestIcon 使用原版 QuestIcons.Zl 的分类/完成状态索引；Godot 版保留静态帧，避免把任务图标从追踪列表中省略。
/// </summary>
public partial class QuestTrackerDialog : DXWindow
{
    public bool TrackingEnabled { get; set; } = true;
    private DXVScrollBar ScrollBar;
    private DXControl TextPanel;
    private readonly List<DXLabel> Lines = new();
    private readonly List<DXAnimatedControl> _icons = new();

    public QuestTrackerDialog()
    {
        HasFooter = false;
        HasTitle = false;
        HasTopBorder = false;
        ShowCloseButton = false;
        Movable = true;
        AllowResize = true;
        Opacity = 0.0f;
        // QuestTracker 是 Zircon 扩展（EI 原版无此常驻条），只画任务文字，
        // 不应带 Zircon 窗口边框/底色。`DrawChrome` 默认 true 时 DXWindow._Draw
        // 会画 Interface 金色框 + 窗口底色（DXWindow.cs:160-161/170-224）；
        // Opacity=0 只在鼠标离开时整条压透明，有任务/悬停时就会露出非 EI 边框。
        DrawChrome = false;
        Size = new Vector2I(250, 100);

        ScrollBar = new DXVScrollBar { Change = 15 };
        TextPanel = new DXControl { PassThrough = true };

        AddControl(ScrollBar);
        AddControl(TextPanel);
        MouseEnter += (o, e) => Opacity = 0.3f;
        MouseLeave += (o, e) => Opacity = 0.0f;
        UpdateLayout();
    }

    public override void _Ready()
    {
        base._Ready();
        Resized += () => UpdateLayout();
        UpdateLayout();
    }

    private void UpdateLayout()
    {
        if (ScrollBar == null || TextPanel == null) return;

        int resizeBuffer = 4;
        ScrollBar.Size = new Vector2I(14, (int)Size.Y - resizeBuffer * 2);
        ScrollBar.Location = new Vector2I((int)(Size.X - ScrollBar.Size.X) - resizeBuffer, resizeBuffer);
        ScrollBar.VisibleSize = (int)TextPanel.Size.Y;
        ScrollBar.HideWhenNoScroll = true;

        TextPanel.Location = new Vector2I(0, resizeBuffer);
        TextPanel.Size = new Vector2I((int)(Size.X - ScrollBar.Size.X - 1) - resizeBuffer, (int)Size.Y - resizeBuffer * 2);
        ScrollBar.VisibleSize = (int)TextPanel.Size.Y;
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (!IsEnabled)
        {
            if (@event is InputEventMouseButton or InputEventMouseMotion) AcceptEvent();
            return;
        }
        base._GuiInput(@event);
        if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.WheelUp && mb.Pressed)
            ScrollBar.Value -= ScrollBar.Change;
        if (@event is InputEventMouseButton mb2 && mb2.ButtonIndex == MouseButton.WheelDown && mb2.Pressed)
            ScrollBar.Value += ScrollBar.Change;
    }

    /// <summary>任务行 (Track=true), 滚动条复位</summary>
    public void PopulateQuests(IEnumerable<ClientUserQuest> quests)
    {
        foreach (var line in Lines)
        {
            TextPanel.RemoveControl(line);
            line.QueueFree();
        }
        Lines.Clear();
        foreach (var icon in _icons)
        {
            TextPanel.RemoveControl(icon);
            icon.QueueFree();
        }
        _icons.Clear();

        if (!TrackingEnabled || quests == null)
        {
            Visible = false;
            return;
        }

        foreach (var userQuest in quests.Where(q => q.Track))
        {
            var quest = userQuest.Quest;
            if (quest == null) continue;
            bool chinese = Lang.Current is ChineseMessages;
            int iconBaseY = Lines.Count * 15;
            string title = quest.Local();
            if (userQuest.IsComplete) title += chinese ? "（已完成）" : " (Complete)";
            AddTextLines(title, 15, 10);

            var icon = new DXAnimatedControl
            {
                LibraryFile = LibraryFile.QuestIcon,
                BaseIndex = QuestIconIndex(userQuest),
                FrameCount = 2,
                AnimationDelay = System.TimeSpan.FromSeconds(1),
                Animated = true,
                Loop = true,
                Location = new Vector2I(0, iconBaseY),
                IsControl = false,
            };
            icon.SetMeta("base_y", iconBaseY);
            TextPanel.AddControl(icon);
            _icons.Add(icon);

            if (userQuest.IsComplete)
            {
                string finish = chinese
                    ? $"前往{quest.FinishNPC?.Local()}：{quest.FinishNPC?.LocalRegionName()}"
                    : $"Goto {quest.FinishNPC?.Local()} in {quest.FinishNPC?.RegionName}";
                AddTextLines(finish, 25, 10);
            }
            else
            {
                foreach (var task in quest.Tasks ?? System.Linq.Enumerable.Empty<QuestTask>())
                {
                    var userTask = userQuest.Tasks.FirstOrDefault(x => x.Task == task);
                    if (userTask != null && userTask.Completed) continue;
                    AddTextLines(GameScene.Game?.GetTaskText(task, userQuest) ?? string.Empty, 25, 10);
                }
            }
        }

        Visible = Lines.Count > 0;
        ScrollBar.Value = 0;
        UpdateScrollBar();
    }

    /// <summary>自检用：追踪器当前文本行，避免通过控件树顺序推断显示内容。</summary>
    internal IReadOnlyList<string> TextLinesForTest => Lines.Select(line => line.Text).ToList();

    private void AddTextLines(string text, int x, int fontSize)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        int width = System.Math.Max(1, (int)TextPanel.Size.X - x - 2);
        float scale = TextPanel.GetGlobalTransformWithCanvas().X.Length();
        if (scale < 0.01f) scale = 1f;
        string wrapped = QuestTextLayout.Wrap(text, fontSize, width * scale);
        foreach (string lineText in wrapped.Split('\n'))
        {
            var label = new DXLabel
            {
                Text = lineText,
                FontSize = fontSize,
                TextColour = Colors.White,
                DrawOutline = true,
                OutlineColour = Colors.Black,
                IsControl = false,
                Location = new Vector2I(x, Lines.Count * 15),
                Size = new Vector2I(width, 15),
                AutoSize = false,
            };
            TextPanel.AddControl(label);
            Lines.Add(label);
        }
    }

    private void UpdateScrollBar()
    {
        ScrollBar.MaxValue = Lines.Count * 15;

        for (int i = 0; i < Lines.Count; i++)
        {
            var pos = Lines[i].Location;
            Lines[i].Location = new Vector2I(pos.X, i * 15 - ScrollBar.Value);
        }
        foreach (var icon in _icons)
            icon.Position = new Vector2(0, (int)icon.GetMeta("base_y") - ScrollBar.Value);
    }

    private static int QuestIconIndex(ClientUserQuest userQuest)
    {
        if (userQuest?.Quest == null) return 2;
        int start = userQuest.Quest.QuestType switch
        {
            QuestType.Daily or QuestType.Weekly => 76,
            QuestType.Story => 56,
            QuestType.Account => 36,
            _ => 16,
        };
        return userQuest.IsComplete ? start + 2 : 2;
    }

}
