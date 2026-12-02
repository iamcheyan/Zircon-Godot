using System;
using System.Collections.Generic;

namespace Library.Network
{
    // Local-only evidence model contains only inspection facts and local timestamps.
    public sealed class GmInspectionRecord
    {
        public string Type { get; set; } = string.Empty;
        public int TargetIndex { get; set; } = -1;
        public string DatabaseVersion { get; set; } = string.Empty;
        public string Evidence { get; set; } = string.Empty;
        public string Map { get; set; } = string.Empty;
        public int X { get; set; }
        public int Y { get; set; }
        public string Expected { get; set; } = string.Empty;
        public string Actual { get; set; } = string.Empty;
        public string Status { get; set; } = "未测";
        public string Note { get; set; } = string.Empty;
        public DateTime TimeUtc { get; set; }
    }

    public sealed class GmInspectionRecordFile
    {
        public int Version { get; set; } = 1;
        public int LastMapIndex { get; set; } = -1;
        public int LastTab { get; set; }
        public int LastSelection { get; set; } = -1;
        public List<int> Favorites { get; set; } = new();
        public List<int> Recent { get; set; } = new();
        public List<GmInspectionRecord> Records { get; set; } = new();
    }
}
