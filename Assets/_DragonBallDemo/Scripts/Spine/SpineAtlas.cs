using System.Collections.Generic;
using System.Globalization;

namespace DragonBallDemo
{
    public class SpineAtlasRegion
    {
        public float U, V, U2, V2;
        public bool Rotate;
        public float X, Y, Width, Height, OffsetX, OffsetY, OriginalWidth, OriginalHeight;
    }

    public class SpineAtlas
    {
        public readonly Dictionary<string, SpineAtlasRegion> Regions = new();
        float _pageW = 1, _pageH = 1;

        // đọc file atlas libgdx một trang của Spine 3.x
        public SpineAtlas(string text)
        {
            bool expectPage = true;
            SpineAtlasRegion region = null;
            foreach (string raw in text.Replace("\r", "").Split('\n'))
            {
                string line = raw.TrimEnd();
                if (line.Length == 0)
                {
                    expectPage = true;
                    continue;
                }
                int colon = line.IndexOf(':');
                if (!char.IsWhiteSpace(line[0]) && colon < 0)
                {
                    region = expectPage ? null : new SpineAtlasRegion();
                    if (region != null) Regions[line.Trim()] = region;
                    expectPage = false;
                    continue;
                }
                if (colon > 0) ReadProperty(region, line.Substring(0, colon).Trim(), line.Substring(colon + 1).Split(','));
            }
            foreach (SpineAtlasRegion r in Regions.Values) Finish(r);
        }

        // đọc một dòng thuộc tính của trang hoặc vùng
        void ReadProperty(SpineAtlasRegion r, string key, string[] val)
        {
            if (r == null)
            {
                if (key != "size") return;
                _pageW = F(val[0]);
                _pageH = F(val[1]);
                return;
            }
            if (key == "rotate") r.Rotate = val[0].Trim() == "true" || val[0].Trim() == "90";
            else if (key == "xy") SetPair(val, out r.X, out r.Y);
            else if (key == "size") SetPair(val, out r.Width, out r.Height);
            else if (key == "orig") SetPair(val, out r.OriginalWidth, out r.OriginalHeight);
            else if (key == "offset") SetPair(val, out r.OffsetX, out r.OffsetY);
        }

        // tính uv của vùng theo kích thước trang
        void Finish(SpineAtlasRegion r)
        {
            r.U = r.X / _pageW;
            r.V = r.Y / _pageH;
            r.U2 = (r.X + (r.Rotate ? r.Height : r.Width)) / _pageW;
            r.V2 = (r.Y + (r.Rotate ? r.Width : r.Height)) / _pageH;
            if (r.OriginalWidth == 0) r.OriginalWidth = r.Width;
            if (r.OriginalHeight == 0) r.OriginalHeight = r.Height;
        }

        // đọc cặp số "a, b"
        static void SetPair(string[] val, out float a, out float b)
        {
            a = F(val[0]);
            b = val.Length > 1 ? F(val[1]) : 0;
        }

        // đổi chuỗi sang số theo culture bất biến
        static float F(string s) => float.Parse(s.Trim(), CultureInfo.InvariantCulture);
    }
}
