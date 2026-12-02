using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Library;
using Library.SystemModels;
using ZirconClient.Controls;
using ZirconClient.HandheldActions;

namespace ZirconClient.Scripts;

public partial class GameScene
{
    private static readonly (string Key, string Label)[] HandheldFixedSlotDefs =
    {
        ("L2tap", "固定快捷 · L2 短按 (松手)"),
        ("L2hold", "固定快捷 · L2 长按"),
        ("R2tap", "固定快捷 · R2 短按 (松手)"),
        ("R2hold", "固定快捷 · R2 长按"),
        ("L1+R1", "固定快捷 · L1 + R1 (双肩键)"),
        ("L2+R2", "固定快捷 · L2 + R2 (双扳机)")
    };

    private static readonly (HandheldButton Button, string Label)[] HandheldActionSlotDefs =
    {
        (HandheldButton.X, "X"),
        (HandheldButton.Y, "Y"),
        (HandheldButton.Up, "↑"),
        (HandheldButton.Down, "↓"),
        (HandheldButton.Left, "←"),
        (HandheldButton.Right, "→")
    };

    internal IReadOnlyList<JournalAction> JournalHandheldItemSlotChoices(ClientUserItem item)
    {
        if (item?.Info == null) return Array.Empty<JournalAction>();
        string targetId = item.Info.Index.ToString(CultureInfo.InvariantCulture);
        string itemName = item.Info.Local();
        var actions = new List<JournalAction>(18);

        // Fixed slots
        for (int i = 0; i < HandheldFixedSlotDefs.Length; i++)
        {
            var def = HandheldFixedSlotDefs[i];
            string slotKey = def.Key;
            string slotLabel = def.Label;
            string currentDesc = DescribeHandheldFixedBindingText(slotKey);
            actions.Add(new JournalAction($"{slotLabel} · [{currentDesc}]", () =>
                CommitHandheldSlotItem(slotKey, targetId, itemName, slotLabel)));
        }

        // Page 1 actions
        for (int i = 0; i < HandheldActionSlotDefs.Length; i++)
        {
            var def = HandheldActionSlotDefs[i];
            var btn = def.Button;
            string slotLabel = $"第 1 页 · {def.Label}";
            string currentDesc = DescribeHandheldActionBindingText(0, btn);
            actions.Add(new JournalAction($"{slotLabel} · [{currentDesc}]", () =>
                CommitHandheldPageSlotItem(0, btn, targetId, itemName, slotLabel)));
        }

        // Page 2 actions
        for (int i = 0; i < HandheldActionSlotDefs.Length; i++)
        {
            var def = HandheldActionSlotDefs[i];
            var btn = def.Button;
            string slotLabel = $"第 2 页 · {def.Label}";
            string currentDesc = DescribeHandheldActionBindingText(1, btn);
            actions.Add(new JournalAction($"{slotLabel} · [{currentDesc}]", () =>
                CommitHandheldPageSlotItem(1, btn, targetId, itemName, slotLabel)));
        }

        return actions;
    }

    internal IReadOnlyList<JournalAction> JournalHandheldSkillSlotChoices(MagicInfo info, ClientUserMagic magic)
    {
        if (info == null || magic == null) return Array.Empty<JournalAction>();
        string targetId = info.Index.ToString(CultureInfo.InvariantCulture);
        string skillName = info.Local();
        bool isToggle = info.School == MagicSchool.Toggle || info.Property == MagicProperty.Toggle ||
            info.Magic is MagicType.Slaying or MagicType.Thrusting or MagicType.HalfMoon;
        SkillActionMode mode = isToggle ? SkillActionMode.Toggle : SkillActionMode.Active;
        var actions = new List<JournalAction>(18);

        // Page 1 actions (primary recommendation for skills)
        for (int i = 0; i < HandheldActionSlotDefs.Length; i++)
        {
            var def = HandheldActionSlotDefs[i];
            var btn = def.Button;
            string slotLabel = $"第 1 页 · {def.Label}";
            string currentDesc = DescribeHandheldActionBindingText(0, btn);
            actions.Add(new JournalAction($"{slotLabel} · [{currentDesc}]", () =>
                CommitHandheldPageSlotSkill(0, btn, targetId, mode, skillName, slotLabel)));
        }

        // Page 2 actions
        for (int i = 0; i < HandheldActionSlotDefs.Length; i++)
        {
            var def = HandheldActionSlotDefs[i];
            var btn = def.Button;
            string slotLabel = $"第 2 页 · {def.Label}";
            string currentDesc = DescribeHandheldActionBindingText(1, btn);
            actions.Add(new JournalAction($"{slotLabel} · [{currentDesc}]", () =>
                CommitHandheldPageSlotSkill(1, btn, targetId, mode, skillName, slotLabel)));
        }

        // Fixed slots
        for (int i = 0; i < HandheldFixedSlotDefs.Length; i++)
        {
            var def = HandheldFixedSlotDefs[i];
            string slotKey = def.Key;
            string slotLabel = def.Label;
            string currentDesc = DescribeHandheldFixedBindingText(slotKey);
            actions.Add(new JournalAction($"{slotLabel} · [{currentDesc}]", () =>
                CommitHandheldSlotSkill(slotKey, targetId, mode, skillName, slotLabel)));
        }

        return actions;
    }

    private string DescribeHandheldFixedBindingText(string key)
    {
        var cfg = HandheldActionConfig;
        if (cfg?.FixedSlots != null && cfg.FixedSlots.TryGetValue(key, out var binding))
        {
            var choice = DescribeHandheldBinding(binding);
            if (choice != null && !string.IsNullOrEmpty(choice.Name)) return choice.Name;
        }
        return "当前空";
    }

    private string DescribeHandheldActionBindingText(int page, HandheldButton btn)
    {
        var cfg = HandheldActionConfig;
        if (cfg?.Pages != null && page < cfg.Pages.Count && cfg.Pages[page].Bindings.TryGetValue(btn, out var binding))
        {
            var choice = DescribeHandheldBinding(binding);
            if (choice != null && !string.IsNullOrEmpty(choice.Name)) return choice.Name;
        }
        return "当前空";
    }

    private string CommitHandheldSlotItem(string fixedKey, string stableId, string itemName, string slotLabel)
    {
        var draft = CloneHandheldActionConfig();
        draft.FixedSlots[fixedKey] = ActionBinding.Item(stableId);
        string err = SaveHandheldActionBindings(draft);
        if (err != null) return $"保存失败: {err}";
        _handheldHud?.ShowToast($"已将 [{itemName}] 绑定至 [{slotLabel}]");
        return $"已成功绑定至 {slotLabel}";
    }

    private string CommitHandheldPageSlotItem(int page, HandheldButton btn, string stableId, string itemName, string slotLabel)
    {
        var draft = CloneHandheldActionConfig();
        if (page >= draft.Pages.Count) return "动作页不存在";
        draft.Pages[page].Bindings[btn] = ActionBinding.Item(stableId);
        string err = SaveHandheldActionBindings(draft);
        if (err != null) return $"保存失败: {err}";
        _handheldHud?.ShowToast($"已将 [{itemName}] 绑定至 [{slotLabel}]");
        return $"已成功绑定至 {slotLabel}";
    }

    private string CommitHandheldSlotSkill(string fixedKey, string stableId, SkillActionMode mode, string skillName, string slotLabel)
    {
        var draft = CloneHandheldActionConfig();
        draft.FixedSlots[fixedKey] = ActionBinding.Skill(stableId, mode);
        string err = SaveHandheldActionBindings(draft);
        if (err != null) return $"保存失败: {err}";
        _handheldHud?.ShowToast($"已将 [{skillName}] 绑定至 [{slotLabel}]");
        return $"已成功绑定至 {slotLabel}";
    }

    private string CommitHandheldPageSlotSkill(int page, HandheldButton btn, string stableId, SkillActionMode mode, string skillName, string slotLabel)
    {
        var draft = CloneHandheldActionConfig();
        if (page >= draft.Pages.Count) return "动作页不存在";
        draft.Pages[page].Bindings[btn] = ActionBinding.Skill(stableId, mode);
        string err = SaveHandheldActionBindings(draft);
        if (err != null) return $"保存失败: {err}";
        _handheldHud?.ShowToast($"已将 [{skillName}] 绑定至 [{slotLabel}]");
        return $"已成功绑定至 {slotLabel}";
    }
}
