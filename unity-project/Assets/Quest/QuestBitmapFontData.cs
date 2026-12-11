using System;
using System.Collections.Generic;
using UnityEngine;

// Unity 2 stored line spacing and pair kerning on its bitmap Font.
// Unity 6 exposes CharacterInfo but has no public getter for that kerning table.
public static class QuestBitmapFontData
{
    [Serializable]
    private class Metrics
    {
        public string name;
        public float lineHeight;
        public float baseline;
        public int[] keys;
        public float[] values;
    }

    [Serializable]
    private class Table
    {
        public Metrics[] fonts;
    }

    private static Dictionary<string, Metrics> byName;
    private static readonly Dictionary<Font, Metrics> byFont = new Dictionary<Font, Metrics>();

    private static Metrics Find(Font font)
    {
        if (font == null)
            return null;
        if (byFont.TryGetValue(font, out var cached))
            return cached;
        if (byName == null)
        {
            var resource = Resources.Load<TextAsset>("QuestBitmapFontMetrics");
            if (resource == null)
                throw new InvalidOperationException("The recovered bitmap font metrics resource is missing.");
            var table = JsonUtility.FromJson<Table>(resource.text);
            byName = new Dictionary<string, Metrics>(StringComparer.Ordinal);
            foreach (var entry in table.fonts)
                byName.Add(entry.name, entry);
        }
        byName.TryGetValue(font.name, out var metrics);
        byFont.Add(font, metrics);
        return metrics;
    }

    public static bool Contains(Font font) => Find(font) != null;

    public static float LineHeight(Font font) => Find(font)?.lineHeight ?? 0f;

    public static float Baseline(Font font) => Find(font)?.baseline ?? 0f;

    public static float PairAdjustment(Font font, char left, char right)
    {
        var metrics = Find(font);
        if (metrics == null)
            return 0f;
        int index = Array.BinarySearch(metrics.keys, (left << 16) | right);
        return index >= 0 ? metrics.values[index] : 0f;
    }
}
