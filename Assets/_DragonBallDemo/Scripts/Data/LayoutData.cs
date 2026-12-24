using System;
using UnityEngine;

namespace DragonBallDemo
{
    [Serializable]
    public class LayoutNodeDef
    {
        public int parent;
        public string key;
        public string type;
        public int visible = 1;
        public int alpha = 255;
        public int r = 255, g = 255, b = 255;
        public float x, y, w, h, px, py, sx = 1, sy = 1, rot;
        public float cl, cr, ct, cb9, pct;
        public string sprite, pressed, disabled, sel;
        public string text, ph, font;
        public float fontSize;
        public int olr, olg, olb, ola = 255;
        public float ols;
        public int shr, shg, shb, sha = 255;
        public float shx, shy;
        public int s9, clip, bgType, bgr, bgg, bgb, bga, ha, va, tr = 255, tg = 255, tb = 255, bdir, dir;
    }

    [Serializable]
    public class LayoutDef
    {
        public string name;
        public float width, height;
        public LayoutNodeDef[] nodes;

        // đọc layout từ json
        public static LayoutDef Parse(string json) => JsonUtility.FromJson<LayoutDef>(json);
    }

    [Serializable]
    public class TimelineAnimDef
    {
        public string name;
        public int start, end;
    }

    [Serializable]
    public class TimelineTrackDef
    {
        public int node;
        public string prop;
        public float[] f;
        public float[] v;
    }

    [Serializable]
    public class TimelineDef
    {
        public TimelineAnimDef[] anims;
        public TimelineTrackDef[] tracks;

        // đọc timeline từ json
        public static TimelineDef Parse(string json) => JsonUtility.FromJson<TimelineDef>(json);
    }
}
