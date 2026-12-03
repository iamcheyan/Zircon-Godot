using System.Collections.Generic;
using Godot;
using ZirconClient.Scripts;

namespace ZirconClient.Controls;

internal static class QuestTextLayout
{
    public static string Wrap(DXLabel label, string text)
    {
        if (label == null) return text ?? string.Empty;
        float scale = label.GetGlobalTransformWithCanvas().X.Length();
        if (scale < 0.01f) scale = 1f;
        return Wrap(text, label.FontSize, label.Size.X * scale);
    }

    public static string Wrap(string text, int fontSize, float availableWidth)
    {
        if (string.IsNullOrEmpty(text) || availableWidth <= 0f) return text ?? string.Empty;

        var output = new List<string>();
        foreach (string sourceLine in text.Replace("\r", string.Empty).Split('\n'))
        {
            if (sourceLine.Length == 0)
            {
                output.Add(string.Empty);
                continue;
            }

            string line = string.Empty;
            foreach (string word in sourceLine.Split(' ', System.StringSplitOptions.RemoveEmptyEntries))
            {
                string candidate = line.Length == 0 ? word : $"{line} {word}";
                if (line.Length > 0 && MirSkin.MeasureTextPhysical(candidate, fontSize).X > availableWidth)
                {
                    output.Add(line);
                    line = word;
                }
                else
                    line = candidate;

                while (line.Length > 0 && MirSkin.MeasureTextPhysical(line, fontSize).X > availableWidth)
                {
                    int count = 1;
                    while (count < line.Length
                        && MirSkin.MeasureTextPhysical(line[..(count + 1)], fontSize).X <= availableWidth)
                        count++;
                    output.Add(line[..count]);
                    line = line[count..];
                }
            }
            output.Add(line);
        }
        return string.Join("\n", output);
    }
}
