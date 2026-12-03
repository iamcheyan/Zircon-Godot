using System;
using System.Linq;
using Godot;
using Library;
using ZirconClient.Controls;

public partial class LegacyTextMaskChecks : SceneTree
{
    public override void _Initialize()
    {
        if (!LegacyUiFrame.ValidateTextMasks(out string details))
            throw new InvalidOperationException($"Legacy text overlay catalog invalid: {details}");

        var masks = LegacyUiFrame.TextMasks;
        if (masks.Select(mask => mask.Id).Distinct(StringComparer.Ordinal).Count() != masks.Count)
            throw new InvalidOperationException("F750 text mask IDs are not unique.");
        if (masks.Count(mask => mask.Window == "ConfigDialog") != 7
            || masks.Any(mask => mask.Window == "ChatOptionsDialog")
            || masks.Any(mask => mask.Window == "ConfigDialog" && mask.Expansion != 1))
            throw new InvalidOperationException("F750 masks must map seven ConfigDialog text rects only.");
        if (LegacyUiFrame.GetOverlay(nameof(ChatOptionsDialog), LibraryFile.GameInter, 750) != null)
            throw new InvalidOperationException("ChatOptionsDialog must not reuse the F750 settings background in classic mode.");
        if (masks.Any(mask => mask.SourceRect.Position.X < 0 || mask.SourceRect.Position.Y < 0
            || mask.SourceRect.End.X > 256 || mask.SourceRect.End.Y > 512))
            throw new InvalidOperationException("F750 mask extends outside the 256x512 source frame.");
        var labels = LegacyUiFrame.ReplacementLabels;
        if (labels.Count != 7 || labels.Select(label => label.Id).Distinct(StringComparer.Ordinal).Count() != labels.Count)
            throw new InvalidOperationException("ConfigDialog replacement label IDs are incomplete or duplicated.");
        if (labels.Any(label => label.Window != "ConfigDialog" || string.IsNullOrWhiteSpace(label.Text)
            || label.SourceRect.Position.X < 0 || label.SourceRect.Position.Y < 0
            || label.SourceRect.End.X > 256 || label.SourceRect.End.Y > 512))
            throw new InvalidOperationException("ConfigDialog replacement label has an invalid mapping or source bound.");
        if (!labels.Any(label => label.Id == "ConfigDialog.F750.Label.Bgm" && label.SourceRect.Size.X >= 80))
            throw new InvalidOperationException("Background music replacement label must fit on one line.");

        var unknownWindow = new[] { new LegacyUiFrame.TextMask("unknown-window", new Rect2I(0, 0, 1, 1), "UnknownDialog") };
        if (LegacyUiFrame.ValidateTextMasks(unknownWindow, Array.Empty<LegacyUiFrame.ReplacementLabel>(), out string mappingError)
            || !mappingError.Contains("unknown window/resource mapping", StringComparison.Ordinal))
            throw new InvalidOperationException("Unknown window/resource mappings must fail validation.");
        var invalidExpansion = new[] { new LegacyUiFrame.TextMask("invalid-expansion", new Rect2I(0, 0, 1, 1), "ConfigDialog", 17) };
        if (LegacyUiFrame.ValidateTextMasks(invalidExpansion, Array.Empty<LegacyUiFrame.ReplacementLabel>(), out string expansionError)
            || !expansionError.Contains("invalid mask expansion", StringComparison.Ordinal))
            throw new InvalidOperationException("Invalid text mask expansion must fail validation.");
        CheckFrames(nameof(GuildDialog), 600, 9, new[] { 611, 613, 615, 617, 619, 621, 623, 625 });
        CheckFrames(nameof(HorseDialog), 850, 6, new[] { 861, 863, 865, 867 });
        CheckFrames(nameof(NoticeDialog), 602, 1, Array.Empty<int>());
        CheckFrames(nameof(ExitGameDialog), 800, 3, Array.Empty<int>());
        CheckFrames(nameof(GroupDialog), 900, 3, Array.Empty<int>());
        CheckFrames(nameof(LegacyEiDialog), 150, 1, Array.Empty<int>());
        CheckCaptionFrame(nameof(LegacyEiDialog), 151, "是");
        CheckCaptionFrame(nameof(LegacyEiDialog), 152, "是");
        CheckCaptionFrame(nameof(LegacyEiDialog), 153, "否");
        CheckCaptionFrame(nameof(LegacyEiDialog), 154, "否");
        CheckCaptionFrame(nameof(LegacyEiDialog), 155, "否");
        CheckFrames(nameof(QuestDialog), 700, 2, Array.Empty<int>());
        CheckFrames(nameof(CharacterDialog), 201, 1, Array.Empty<int>());
        CheckMaskedSourcePixels(nameof(CharacterDialog), 201);
        CheckFrames(nameof(TradeDialog), 1050, 1, Array.Empty<int>());
        GD.Print("PASS: legacy text overlay IDs, bounds, frame mappings, and expansion validation");
        Quit(0);
    }

    private static void CheckFrames(string window, int backgroundFrame, int count, int[] pressedFrames)
    {
        var background = LegacyUiFrame.GetOverlay(window, LibraryFile.GameInter, backgroundFrame);
        int expectedMasks = window == nameof(GroupDialog) ? count + 1 : count;
        if (background == null || background.Masks.Length != expectedMasks || background.Labels.Length != count
            || LegacyUiFrame.GetOverlay(window, LibraryFile.Interface, backgroundFrame) != null
            || LegacyUiFrame.GetOverlay("UnknownDialog", LibraryFile.GameInter, backgroundFrame) != null)
            throw new InvalidOperationException($"Invalid background overlay mapping for {window} F{backgroundFrame}.");

        if (window == nameof(GroupDialog)
            && !background.Masks.Any(mask => mask.Id == "GroupDialog.F900.AllowState"
                && mask.SourceRect.Position == new Vector2I(40, 55)
                && mask.SourceRect.Size == new Vector2I(78, 28)
                && mask.Glyph == LegacyUiFrame.GlyphColor.Gold && mask.ExpansionY == 2 && mask.SampleRadius == 8))
            throw new InvalidOperationException("F900 baked group-permission text must be masked beneath its dynamic Chinese status label.");

        if (window == nameof(ExitGameDialog)
            && background.Masks.Single(mask => mask.Id.EndsWith(".Question", StringComparison.Ordinal)) is not { Expansion: 16, ExpansionY: 2 })
            throw new InvalidOperationException("F800 question mask must include the embossed glyph fringe.");

        var mappedActions = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
        foreach (int frame in pressedFrames)
        {
            var pressed = LegacyUiFrame.GetOverlay(window, LibraryFile.GameInter, frame);
            if (pressed == null || pressed.Labels.Length != 1 || pressed.Masks.Length != 1
                || !mappedActions.Add(pressed.Labels[0].Text)
                || !background.Labels.Any(label => label.Text == pressed.Labels[0].Text
                    && label.SourceRect.Size == pressed.Labels[0].SourceRect.Size
                    && label.SourceRect.Position + background.ScreenOrigin
                        == pressed.Labels[0].SourceRect.Position + pressed.ScreenOrigin)
                || LegacyUiFrame.GetOverlay(window, LibraryFile.GameInter, frame - 1) != null)
                throw new InvalidOperationException($"Invalid pressed overlay mapping for {window} F{frame}.");
        }
    }
    private static void CheckCaptionFrame(string window, int frame, string text)
    {
        var overlay = LegacyUiFrame.GetOverlay(window, LibraryFile.GameInter, frame);
        if (overlay == null || overlay.Masks.Length != 1 || overlay.Labels.Length != 1
            || overlay.Labels[0].Text != text)
            throw new InvalidOperationException($"Invalid Chinese confirmation caption mapping for F{frame}.");
    }
    private static void CheckMaskedSourcePixels(string window, int frame)
    {
        var overlay = LegacyUiFrame.GetOverlay(window, LibraryFile.GameInter, frame);
        var source = MirSkin.GetTexture(LibraryFile.GameInter, frame);
        using var original = source?.GetImage();
        if (overlay == null || original == null)
            throw new InvalidOperationException($"Missing source frame for {window} F{frame}.");
        var maskedTexture = new LegacyUiFrame.MaskCache().GetTexture(source, overlay);
        using var masked = maskedTexture.GetImage();
        var rect = overlay.Masks[0].SourceRect;
        int changed = 0, originalGold = 0, remainingGold = 0;
        for (int y = rect.Position.Y; y < rect.End.Y; y++)
        for (int x = rect.Position.X; x < rect.End.X; x++)
        {
            Color before = original.GetPixel(x, y);
            Color after = masked.GetPixel(x, y);
            if (before != after) changed++;
            if (IsGoldCaptionPixel(before)) originalGold++;
            if (IsGoldCaptionPixel(after)) remainingGold++;
        }
        if (changed == 0 || remainingGold >= originalGold / 2)
            throw new InvalidOperationException($"F201 status glyph mask is incomplete: changed={changed}, gold={originalGold}->{remainingGold}.");
        GD.Print($"PASS: {window} F{frame} source mask changed {changed} pixels, gold {originalGold}->{remainingGold}");
    }

    private static bool IsGoldCaptionPixel(Color color)
        => color.A > .2f && color.R > .50f && color.G > .30f && color.B < .70f
            && color.R - color.G > .12f && color.G - color.B > .10f;
}
