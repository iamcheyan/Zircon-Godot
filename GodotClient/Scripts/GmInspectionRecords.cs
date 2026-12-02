using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Godot;
using Library.Network;

namespace ZirconClient.Scripts;

internal static class GmInspectionRecords
{
    internal static string PathFor(string host, int port, string version) => ProjectSettings.GlobalizePath(
        $"user://gm-inspection/{($"{host}:{port}/{version}").Sha256Text()}/records.json");
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    internal static GmInspectionRecordFile Load(string path)
    {
        try
        {
            if (!File.Exists(path)) return new GmInspectionRecordFile();
            var loaded = JsonSerializer.Deserialize<GmInspectionRecordFile>(File.ReadAllText(path), Json) ?? new();
            loaded.Records ??= new();
            loaded.Records.RemoveAll(record => record == null);
            loaded.Favorites ??= new();
            loaded.Recent ??= new();
            return loaded;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException)
        {
            GD.PrintErr($"[GmInspection] 无法读取本地记录：{error.Message}");
            return new GmInspectionRecordFile();
        }
    }

    internal static bool Save(string path, GmInspectionRecordFile data)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            string temp = path + ".tmp";
            File.WriteAllText(temp, JsonSerializer.Serialize(data, Json));
            File.Move(temp, path, true);
            return true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            GD.PrintErr($"[GmInspection] 无法保存本地记录：{error.Message}");
            return false;
        }
    }

    internal static GmInspectionRecord Add(GmInspectionRecordFile data, string type, int targetIndex, string map, int x, int y,
        string expected, string actual, string status, string note, string version, string evidence)
    {
        var record = new GmInspectionRecord
        {
            Type = type ?? string.Empty, Map = map ?? string.Empty, X = x, Y = y,
            Expected = expected ?? string.Empty, Actual = actual ?? string.Empty,
            Status = string.IsNullOrWhiteSpace(status) ? "未测" : status,
            Note = note ?? string.Empty, TimeUtc = DateTime.UtcNow, TargetIndex = targetIndex,
            DatabaseVersion = version ?? string.Empty, Evidence = evidence ?? string.Empty
        };
        data.Records ??= new List<GmInspectionRecord>();
        data.Records.Add(record);
        return record;
    }

    internal static string Summary(GmInspectionRecordFile data)
    {
        int passed = 0, failed = 0, pending = 0, blocked = 0;
        var seen = new HashSet<(string, string, int)>();
        for (int i = data.Records.Count - 1; i >= 0; i--)
        {
            var record = data.Records[i];
            if (!seen.Add((record.Type, record.Map, record.TargetIndex))) continue;
            if (record.Status is "踩门通过" or "功能生效") passed++;
            else if (record.Status is "异常" or "落点异常") failed++;
            else if (record.Status is "条件未满足" or "受阻") blocked++;
            else pending++;
        }
        return $"通过 {passed} · 异常 {failed} · 未测/待验证 {pending} · 受阻 {blocked}";
    }
}
