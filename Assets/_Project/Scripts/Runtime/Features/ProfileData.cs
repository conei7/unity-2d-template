using System;
using System.Collections.Generic;

namespace Unity2DTemplate.Features
{
    /// <summary>ID の付いた記録1つ。</summary>
    [Serializable]
    public abstract class ProfileRecord
    {
        public string id;
    }

    [Serializable]
    public sealed class StatisticRecord : ProfileRecord
    {
        public double value;
    }

    [Serializable]
    public sealed class UnlockRecord : ProfileRecord
    {
        public long unlockedUtcTicks;
    }

    [Serializable]
    public sealed class TextRecord : ProfileRecord
    {
        public string value;
    }

    /// <summary>ファイルに残す記録の全部。</summary>
    [Serializable]
    public sealed class ProfileData
    {
        public int version = 1;
        public long revision;
        public string integrityMarker;
        public List<StatisticRecord> statistics = new List<StatisticRecord>();
        public List<UnlockRecord> achievements = new List<UnlockRecord>();
        public List<TextRecord> texts = new List<TextRecord>();
    }
}
