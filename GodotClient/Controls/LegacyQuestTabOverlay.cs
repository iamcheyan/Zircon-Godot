using Godot;
using ZirconClient.Scripts;
using ZirconClient.Translations;

namespace ZirconClient.Controls;

/// <summary>覆盖 F700 背景图内烘焙的英文任务页签文字。</summary>
internal static class LegacyQuestTabOverlay
{
    private static readonly Color CurrentTabFill = new(221f / 255f, 202f / 255f, 165f / 255f);
    private static readonly Color CompletedTabFill = new(211f / 255f, 190f / 255f, 150f / 255f);
    private static readonly Color TabText = new(64f / 255f, 45f / 255f, 27f / 255f);

    public static void AddTo(DXControl parent)
    {
        if (parent == null || Lang.Current is not ChineseMessages) return;
        parent.AddControl(CreateLabel("LegacyQuestCurrentTabLabel", Lang.QuestQuestLabel,
            new Vector2I(78, 68), new Vector2I(70, 18), CurrentTabFill));
        parent.AddControl(CreateLabel("LegacyQuestCompletedTabLabel", Lang.QuestCompletedTabLabel,
            new Vector2I(148, 68), new Vector2I(108, 18), CompletedTabFill));
    }

    private static DXLabel CreateLabel(string name, string text, Vector2I location, Vector2I size, Color fill)
        => new()
        {
            Name = name,
            Text = text,
            FontSize = 9,
            TextColour = TabText,
            Align = HorizontalAlignment.Center,
            VAlign = VerticalAlignment.Center,
            AutoSize = false,
            BackColour = fill,
            Location = location,
            Size = size,
            IsControl = false,
        };
}
