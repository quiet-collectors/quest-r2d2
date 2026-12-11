using System.Collections.Generic;
using UnityEngine;

// Unity 2 stores glyph quads in GUI line coordinates and a prebaked alpha atlas.
// TextCore requires a scalable font face, so draw these particular quads through IMGUI.
public static class QuestBitmapText
{
    private sealed class Face
    {
        public readonly Dictionary<char, CharacterInfo> Glyphs = new Dictionary<char, CharacterInfo>();
        public readonly Texture Atlas;
        public readonly Font Font;
        public readonly float LineHeight;

        public Face(Font font)
        {
            Font = font;
            Atlas = QuestBitmapFontData.TintAtlas(font);
            LineHeight = QuestBitmapFontData.LineHeight(font);
            foreach (CharacterInfo info in font.characterInfo)
                Glyphs[(char)info.index] = info;
        }
    }

    private static readonly Dictionary<Font, Face> faces = new Dictionary<Font, Face>();
    private static readonly Dictionary<GUIStyle, GUIStyle> nativeStyles = new Dictionary<GUIStyle, GUIStyle>();
    private static readonly List<(int Start, int End, float Width)> lines = new List<(int, int, float)>();
    private static Font defaultFont;

    private static Face GetFace(GUIStyle style, GUISkin skin)
    {
        Font font = style.font ? style.font : skin ? skin.font : null;
        if (!font) return null;
        if (!faces.TryGetValue(font, out Face face))
        {
            face = QuestBitmapFontData.Contains(font) ? new Face(font) : null;
            faces.Add(font, face);
        }
        return face;
    }

    private static GUIStyle NativeStyle(GUIStyle original)
    {
        if (!nativeStyles.TryGetValue(original, out GUIStyle style))
        {
            if (!defaultFont) defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            style = new GUIStyle(original) { font = defaultFont };
            foreach (GUIStyleState state in new[] { style.normal, style.hover, style.active, style.focused,
                         style.onNormal, style.onHover, style.onActive, style.onFocused })
                state.textColor = Color.clear;
            nativeStyles.Add(original, style);
        }
        return style;
    }

    private static float Scale(Face face, GUIStyle style) =>
        style.fontSize > 0 && face.Font.fontSize > 0 ? (float)style.fontSize / face.Font.fontSize : 1f;

    private static bool Glyph(Face face, char c, out CharacterInfo glyph) =>
        face.Glyphs.TryGetValue(c, out glyph) || face.Glyphs.TryGetValue('?', out glyph);

    private static void Layout(Face face, string text, float maxWidth)
    {
        lines.Clear();
        int start = 0;
        while (start <= text.Length)
        {
            int end = start, space = -1;
            float width = 0f, beforeSpace = 0f;
            while (end < text.Length && text[end] != '\n' && text[end] != '\r')
            {
                char c = text[end];
                float advance = Glyph(face, c, out CharacterInfo glyph) ? glyph.advance : 0f;
                if (end > start) advance += QuestBitmapFontData.PairAdjustment(face.Font, text[end - 1], c);
                if (c == ' ') { space = end; beforeSpace = width; }
                if (end > start && width + advance > maxWidth) break;
                width += advance;
                end++;
            }
            if (end < text.Length && text[end] != '\n' && text[end] != '\r' && space >= start)
            {
                lines.Add((start, space, beforeSpace));
                start = space + 1;
                while (start < text.Length && text[start] == ' ') start++;
                continue;
            }
            lines.Add((start, end, width));
            if (end == text.Length) break;
            start = end;
            if (text[start] == '\r') { start++; if (start < text.Length && text[start] == '\n') start++; }
            else if (text[start] == '\n') start++;
        }
    }

    public static Vector2 Size(GUIStyle style, GUISkin skin, string text)
    {
        Face face = GetFace(style, skin);
        if (face == null) return style.CalcSize(new GUIContent(text));
        float scale = Scale(face, style);
        Layout(face, text ?? string.Empty, float.PositiveInfinity);
        float longest = 0f;
        foreach (var line in lines) longest = Mathf.Max(longest, line.Width);
        return new Vector2(style.fixedWidth > 0 ? style.fixedWidth : Mathf.Ceil(longest * scale) + style.padding.horizontal,
            style.fixedHeight > 0 ? style.fixedHeight : Mathf.Ceil(lines.Count * face.LineHeight * scale) + style.padding.vertical);
    }

    private static void Draw(Rect rect, string text, GUIStyle style, Face face)
    {
        if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(text) || !face.Atlas) return;
        float scale = Scale(face, style);
        float width = Mathf.Max(0f, rect.width - style.padding.horizontal);
        float height = Mathf.Max(0f, rect.height - style.padding.vertical);
        Layout(face, text, style.wordWrap ? width / scale : float.PositiveInfinity);
        float lineHeight = face.LineHeight * scale;
        int anchor = (int)style.alignment;
        float y = rect.y + style.padding.top + style.contentOffset.y +
            (height - lines.Count * lineHeight) * (anchor / 3) * .5f;
        Color old = GUI.color;
        GUI.color = old * GUI.contentColor * style.normal.textColor;
        bool clip = style.clipping == TextClipping.Clip;
        foreach (var line in lines)
        {
            float x = rect.x + style.padding.left + style.contentOffset.x + (width - line.Width * scale) * (anchor % 3) * .5f;
            for (int i = line.Start; i < line.End; i++)
            {
                char c = text[i];
                if (i > line.Start) x += QuestBitmapFontData.PairAdjustment(face.Font, text[i - 1], c) * scale;
                if (!Glyph(face, c, out CharacterInfo glyph)) continue;
#pragma warning disable 618
                Rect vert = glyph.vert;
                Rect uv = glyph.uv;
#pragma warning restore 618
                Rect target = new Rect(x + vert.x * scale, y - vert.y * scale, vert.width * scale, -vert.height * scale);
                if (target.width > 0 && target.height > 0)
                {
                    if (clip && (!rect.Contains(target.min) || !rect.Contains(target.max)))
                    {
                        Rect crop = Rect.MinMaxRect(Mathf.Max(rect.xMin, target.xMin), Mathf.Max(rect.yMin, target.yMin),
                            Mathf.Min(rect.xMax, target.xMax), Mathf.Min(rect.yMax, target.yMax));
                        if (crop.width > 0 && crop.height > 0)
                        {
                            Rect slice = new Rect(uv.x + (crop.xMin-target.xMin)/target.width*uv.width,
                                uv.y + (target.yMax-crop.yMax)/target.height*uv.height,
                                uv.width*crop.width/target.width, uv.height*crop.height/target.height);
                            GUI.DrawTextureWithTexCoords(crop, face.Atlas, slice);
                        }
                    }
                    else GUI.DrawTextureWithTexCoords(target, face.Atlas, uv);
                }
                x += glyph.advance * scale;
            }
            y += lineHeight;
        }
        GUI.color = old;
    }

    public static void Label(Rect rect, string text, GUIStyle style, GUISkin skin)
    {
        Face face = GetFace(style, skin);
        if (face == null) { GUI.Label(rect, text, style); return; }
        if (style.normal.background) GUI.Label(rect, GUIContent.none, NativeStyle(style));
        Draw(rect, text, style, face);
    }

    public static void Button(Rect rect, string text, GUIStyle style, GUISkin skin)
    {
        Face face = GetFace(style, skin);
        if (face == null) { GUI.Button(rect, text, style); return; }
        GUI.Button(rect, GUIContent.none, NativeStyle(style));
        Draw(rect, text, style, face);
    }

    public static void Box(Rect rect, string text, GUIStyle style, GUISkin skin)
    {
        Face face = GetFace(style, skin);
        if (face == null) { GUI.Box(rect, text, style); return; }
        GUI.Box(rect, GUIContent.none, NativeStyle(style));
        Draw(rect, text, style, face);
    }

    public static string TextField(Rect rect, string text, int limit, GUIStyle style, GUISkin skin)
    {
        Face face = GetFace(style, skin);
        GUIStyle input = face == null ? style : NativeStyle(style);
        string value = limit > 0 ? GUI.TextField(rect, text, limit, input) : GUI.TextField(rect, text, input);
        if (face != null) Draw(rect, value, style, face);
        return value;
    }
}
