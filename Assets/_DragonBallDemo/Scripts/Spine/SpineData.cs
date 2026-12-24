using System;
using System.Collections.Generic;
using UnityEngine;

namespace DragonBallDemo
{
    public class SpineBoneData
    {
        public string Name;
        public int Parent = -1;
        public float X, Y, Rotation, ScaleX = 1, ScaleY = 1;
    }

    public class SpineSlotData
    {
        public string Name;
        public int Bone;
        public Color Color = Color.white;
        public string Attachment;
    }

    public abstract class SpineAttachment
    {
        public string Name;
        public Color Color = Color.white;
    }

    public class SpineRegionAttachment : SpineAttachment
    {
        public readonly float[] Offset = new float[8];
        public readonly Vector2[] Uvs = new Vector2[4];
    }

    public class SpineMeshAttachment : SpineAttachment
    {
        public int[] Bones;
        public float[] Vertices;
        public Vector2[] Uvs;
        public int[] Triangles;
        public int VertexCount;
        public int DeformLength;
    }

    public class SpineCurve
    {
        public bool Stepped;
        public bool Bezier;
        public float Cx1, Cy1, Cx2, Cy2;

        // đổi tỉ lệ thời gian sang tỉ lệ giá trị theo đường cong
        public float Apply(float t)
        {
            if (Stepped) return 0;
            if (!Bezier) return t;
            float lo = 0, hi = 1, s = t;
            for (int i = 0; i < 12; i++)
            {
                s = (lo + hi) * 0.5f;
                if (Cubic(s, Cx1, Cx2) < t) lo = s; else hi = s;
            }
            return Cubic(s, Cy1, Cy2);
        }

        // giá trị bezier bậc 3 từ 0 tới 1 với 2 điểm điều khiển
        static float Cubic(float s, float p1, float p2)
        {
            float u = 1 - s;
            return 3 * u * u * s * p1 + 3 * u * s * s * p2 + s * s * s;
        }
    }

    public class SpineKey
    {
        public float Time;
        public float A, B, C, D;
        public string Name;
        public float[] Vertices;
        public int[] DrawOrder;
        public SpineCurve Curve;
    }

    public enum SpineTimelineType { Rotate, Translate, Scale, Attachment, Color, Deform, DrawOrder }

    public class SpineTimeline
    {
        public SpineTimelineType Type;
        public int Index;
        public SpineAttachment Attachment;
        public readonly List<SpineKey> Keys = new();
    }

    public class SpineAnimation
    {
        public string Name;
        public float Duration;
        public readonly List<SpineTimeline> Timelines = new();
    }

    public class SpineSkeletonData
    {
        public readonly List<SpineBoneData> Bones = new();
        public readonly List<SpineSlotData> Slots = new();
        public readonly List<Dictionary<string, SpineAttachment>> SkinBySlot = new();
        public readonly List<SpineAnimation> Animations = new();
        public string Version;

        // dựng dữ liệu skeleton từ json Spine 2.1 - 3.x và atlas
        public SpineSkeletonData(string json, SpineAtlas atlas)
        {
            var root = (Dictionary<string, object>)MiniJson.Parse(json);
            if (root.TryGetValue("skeleton", out object sk) && sk is Dictionary<string, object> skMap) Version = Str(skMap, "spine", "");
            var boneIndex = new Dictionary<string, int>();
            foreach (Dictionary<string, object> b in List(root, "bones"))
            {
                var bone = new SpineBoneData { Name = Str(b, "name", ""), X = Num(b, "x", 0), Y = Num(b, "y", 0), Rotation = Num(b, "rotation", 0), ScaleX = Num(b, "scaleX", 1), ScaleY = Num(b, "scaleY", 1) };
                if (b.TryGetValue("parent", out object p)) bone.Parent = boneIndex[(string)p];
                boneIndex[bone.Name] = Bones.Count;
                Bones.Add(bone);
            }

            var slotIndex = new Dictionary<string, int>();
            foreach (Dictionary<string, object> s in List(root, "slots"))
            {
                var slot = new SpineSlotData { Name = Str(s, "name", ""), Bone = boneIndex[Str(s, "bone", "")], Attachment = Str(s, "attachment", null) };
                if (s.TryGetValue("color", out object c)) slot.Color = HexColor((string)c);
                slotIndex[slot.Name] = Slots.Count;
                Slots.Add(slot);
                SkinBySlot.Add(new Dictionary<string, SpineAttachment>());
            }

            var skins = root.TryGetValue("skins", out object sv) ? sv as Dictionary<string, object> : null;
            var skin = skins != null && skins.TryGetValue("default", out object dv) ? dv as Dictionary<string, object> : null;
            if (skin != null)
                foreach (var slotPair in skin)
                {
                    if (!slotIndex.TryGetValue(slotPair.Key, out int si)) continue;
                    foreach (var attPair in (Dictionary<string, object>)slotPair.Value)
                    {
                        var att = ReadAttachment(attPair.Key, (Dictionary<string, object>)attPair.Value, atlas);
                        if (att != null) SkinBySlot[si][attPair.Key] = att;
                    }
                }

            var anims = root.TryGetValue("animations", out object av) ? av as Dictionary<string, object> : null;
            if (anims == null) return;
            foreach (var pair in anims) Animations.Add(ReadAnimation(pair.Key, (Dictionary<string, object>)pair.Value, boneIndex, slotIndex));
        }

        // tìm attachment theo slot và tên trong skin mặc định
        public SpineAttachment GetAttachment(int slot, string name) => name != null && SkinBySlot[slot].TryGetValue(name, out var a) ? a : null;

        // tìm animation theo tên
        public SpineAnimation FindAnimation(string name)
        {
            for (int i = 0; i < Animations.Count; i++) if (Animations[i].Name == name) return Animations[i];
            return null;
        }

        // đọc một attachment region hoặc mesh
        static SpineAttachment ReadAttachment(string name, Dictionary<string, object> map, SpineAtlas atlas)
        {
            string type = Str(map, "type", "region");
            string path = Str(map, "path", name);
            if (!atlas.Regions.TryGetValue(path, out SpineAtlasRegion region)) return null;
            Color color = map.TryGetValue("color", out object c) ? HexColor((string)c) : Color.white;
            if (type == "region") return ReadRegion(name, map, region, color);
            if (type != "mesh" && type != "skinnedmesh" && type != "weightedmesh") return null;

            float[] regionUvs = Floats(List(map, "uvs"));
            float[] verts = Floats(List(map, "vertices"));
            var mesh = new SpineMeshAttachment { Name = name, Color = color, Triangles = Ints(List(map, "triangles")), VertexCount = regionUvs.Length / 2 };
            mesh.Uvs = new Vector2[mesh.VertexCount];
            float w = region.U2 - region.U, h = region.V2 - region.V;
            for (int i = 0; i < mesh.VertexCount; i++)
            {
                float ru = regionUvs[i * 2], rv = regionUvs[i * 2 + 1];
                float u = region.Rotate ? region.U + rv * w : region.U + ru * w;
                float v = region.Rotate ? region.V + h - ru * h : region.V + rv * h;
                mesh.Uvs[i] = new Vector2(u, 1 - v);
            }

            if (verts.Length == regionUvs.Length)
            {
                mesh.Vertices = verts;
                mesh.DeformLength = verts.Length;
                return mesh;
            }
            var bones = new List<int>();
            var weights = new List<float>();
            for (int i = 0; i < verts.Length;)
            {
                int count = (int)verts[i++];
                bones.Add(count);
                for (int n = i + count * 4; i < n; i += 4)
                {
                    bones.Add((int)verts[i]);
                    weights.Add(verts[i + 1]);
                    weights.Add(verts[i + 2]);
                    weights.Add(verts[i + 3]);
                }
            }
            mesh.Bones = bones.ToArray();
            mesh.Vertices = weights.ToArray();
            mesh.DeformLength = weights.Count / 3 * 2;
            return mesh;
        }

        // tính 4 góc và uv của attachment region
        static SpineRegionAttachment ReadRegion(string name, Dictionary<string, object> map, SpineAtlasRegion r, Color color)
        {
            var att = new SpineRegionAttachment { Name = name, Color = color };
            float x = Num(map, "x", 0), y = Num(map, "y", 0), rot = Num(map, "rotation", 0);
            float sx = Num(map, "scaleX", 1), sy = Num(map, "scaleY", 1);
            float width = Num(map, "width", r.OriginalWidth), height = Num(map, "height", r.OriginalHeight);
            float rsx = width / r.OriginalWidth * sx, rsy = height / r.OriginalHeight * sy;
            float lx = -width / 2 * sx + r.OffsetX * rsx, ly = -height / 2 * sy + r.OffsetY * rsy;
            float lx2 = lx + r.Width * rsx, ly2 = ly + r.Height * rsy;
            float rad = rot * Mathf.Deg2Rad, cos = Mathf.Cos(rad), sin = Mathf.Sin(rad);
            SetCorner(att.Offset, 0, lx, ly, cos, sin, x, y);
            SetCorner(att.Offset, 1, lx, ly2, cos, sin, x, y);
            SetCorner(att.Offset, 2, lx2, ly2, cos, sin, x, y);
            SetCorner(att.Offset, 3, lx2, ly, cos, sin, x, y);
            if (r.Rotate)
            {
                att.Uvs[0] = new Vector2(r.U2, 1 - r.V2);
                att.Uvs[1] = new Vector2(r.U, 1 - r.V2);
                att.Uvs[2] = new Vector2(r.U, 1 - r.V);
                att.Uvs[3] = new Vector2(r.U2, 1 - r.V);
            }
            else
            {
                att.Uvs[0] = new Vector2(r.U, 1 - r.V2);
                att.Uvs[1] = new Vector2(r.U, 1 - r.V);
                att.Uvs[2] = new Vector2(r.U2, 1 - r.V);
                att.Uvs[3] = new Vector2(r.U2, 1 - r.V2);
            }
            return att;
        }

        // xoay và dời một góc của region rồi ghi vào mảng offset
        static void SetCorner(float[] o, int corner, float lx, float ly, float cos, float sin, float x, float y)
        {
            o[corner * 2] = lx * cos - ly * sin + x;
            o[corner * 2 + 1] = ly * cos + lx * sin + y;
        }

        // đọc toàn bộ timeline của một animation
        SpineAnimation ReadAnimation(string name, Dictionary<string, object> map, Dictionary<string, int> boneIndex, Dictionary<string, int> slotIndex)
        {
            var anim = new SpineAnimation { Name = name };
            if (map.TryGetValue("bones", out object bv))
                foreach (var bp in (Dictionary<string, object>)bv)
                {
                    if (!boneIndex.TryGetValue(bp.Key, out int bi)) continue;
                    foreach (var tp in (Dictionary<string, object>)bp.Value)
                    {
                        SpineTimelineType type;
                        if (tp.Key == "rotate") type = SpineTimelineType.Rotate;
                        else if (tp.Key == "translate") type = SpineTimelineType.Translate;
                        else if (tp.Key == "scale") type = SpineTimelineType.Scale;
                        else continue;
                        var tl = new SpineTimeline { Type = type, Index = bi };
                        foreach (Dictionary<string, object> k in (List<object>)tp.Value)
                            tl.Keys.Add(new SpineKey { Time = Num(k, "time", 0), A = type == SpineTimelineType.Rotate ? Num(k, "angle", 0) : Num(k, "x", type == SpineTimelineType.Scale ? 1 : 0), B = Num(k, "y", type == SpineTimelineType.Scale ? 1 : 0), Curve = ReadCurve(k) });
                        AddTimeline(anim, tl);
                    }
                }

            if (map.TryGetValue("slots", out object sv))
                foreach (var sp in (Dictionary<string, object>)sv)
                {
                    if (!slotIndex.TryGetValue(sp.Key, out int si)) continue;
                    foreach (var tp in (Dictionary<string, object>)sp.Value)
                    {
                        if (tp.Key == "attachment")
                        {
                            var tl = new SpineTimeline { Type = SpineTimelineType.Attachment, Index = si };
                            foreach (Dictionary<string, object> k in (List<object>)tp.Value) tl.Keys.Add(new SpineKey { Time = Num(k, "time", 0), Name = Str(k, "name", null) });
                            AddTimeline(anim, tl);
                        }
                        else if (tp.Key == "color")
                        {
                            var tl = new SpineTimeline { Type = SpineTimelineType.Color, Index = si };
                            foreach (Dictionary<string, object> k in (List<object>)tp.Value)
                            {
                                Color c = HexColor(Str(k, "color", "ffffffff"));
                                tl.Keys.Add(new SpineKey { Time = Num(k, "time", 0), A = c.r, B = c.g, C = c.b, D = c.a, Curve = ReadCurve(k) });
                            }
                            AddTimeline(anim, tl);
                        }
                    }
                }

            object deform = map.TryGetValue("deform", out object dv) ? dv : map.TryGetValue("ffd", out object fv) ? fv : null;
            if (deform is Dictionary<string, object> deformMap)
                foreach (var skinPair in deformMap)
                {
                    if (skinPair.Key != "default") continue;
                    foreach (var sp in (Dictionary<string, object>)skinPair.Value)
                    {
                        if (!slotIndex.TryGetValue(sp.Key, out int si)) continue;
                        foreach (var ap in (Dictionary<string, object>)sp.Value)
                        {
                            if (!(GetAttachment(si, ap.Key) is SpineMeshAttachment mesh)) continue;
                            var tl = new SpineTimeline { Type = SpineTimelineType.Deform, Index = si, Attachment = mesh };
                            foreach (Dictionary<string, object> k in (List<object>)ap.Value)
                            {
                                var verts = new float[mesh.DeformLength];
                                if (k.TryGetValue("vertices", out object vv))
                                {
                                    float[] delta = Floats((List<object>)vv);
                                    int start = (int)Num(k, "offset", 0);
                                    Array.Copy(delta, 0, verts, start, Mathf.Min(delta.Length, verts.Length - start));
                                }
                                if (mesh.Bones == null) for (int i = 0; i < verts.Length; i++) verts[i] += mesh.Vertices[i];
                                tl.Keys.Add(new SpineKey { Time = Num(k, "time", 0), Vertices = verts, Curve = ReadCurve(k) });
                            }
                            AddTimeline(anim, tl);
                        }
                    }
                }

            object order = map.TryGetValue("drawOrder", out object ov) ? ov : map.TryGetValue("draworder", out object ov2) ? ov2 : null;
            if (order is List<object> orderList)
            {
                var tl = new SpineTimeline { Type = SpineTimelineType.DrawOrder };
                foreach (Dictionary<string, object> k in orderList) tl.Keys.Add(new SpineKey { Time = Num(k, "time", 0), DrawOrder = ReadDrawOrder(k, slotIndex) });
                AddTimeline(anim, tl);
            }
            return anim;
        }

        // đọc offset draw order thành mảng thứ tự slot
        int[] ReadDrawOrder(Dictionary<string, object> key, Dictionary<string, int> slotIndex)
        {
            if (!key.TryGetValue("offsets", out object ov) || !(ov is List<object> offsets)) return null;
            int count = Slots.Count;
            var order = new int[count];
            for (int i = 0; i < count; i++) order[i] = -1;
            var unchanged = new int[count];
            int original = 0, unchangedIndex = 0;
            foreach (Dictionary<string, object> o in offsets)
            {
                if (!slotIndex.TryGetValue(Str(o, "slot", ""), out int si)) continue;
                while (original != si) unchanged[unchangedIndex++] = original++;
                int target = original + (int)Num(o, "offset", 0);
                if (target >= 0 && target < count) order[target] = original;
                original++;
            }
            while (original < count) unchanged[unchangedIndex++] = original++;
            for (int i = count - 1; i >= 0; i--) if (order[i] == -1) order[i] = unchanged[--unchangedIndex];
            return order;
        }

        // thêm timeline và cập nhật độ dài animation
        static void AddTimeline(SpineAnimation anim, SpineTimeline tl)
        {
            if (tl.Keys.Count == 0) return;
            anim.Timelines.Add(tl);
            anim.Duration = Mathf.Max(anim.Duration, tl.Keys[tl.Keys.Count - 1].Time);
        }

        // đọc kiểu đường cong của một key
        static SpineCurve ReadCurve(Dictionary<string, object> key)
        {
            if (!key.TryGetValue("curve", out object c) || c == null) return null;
            if (c is string s) return s == "stepped" ? new SpineCurve { Stepped = true } : null;
            if (c is List<object> l && l.Count >= 4) return new SpineCurve { Bezier = true, Cx1 = F(l[0]), Cy1 = F(l[1]), Cx2 = F(l[2]), Cy2 = F(l[3]) };
            if (c is double d) return new SpineCurve { Bezier = true, Cx1 = (float)d, Cy1 = Num(key, "c2", 0), Cx2 = Num(key, "c3", 1), Cy2 = Num(key, "c4", 1) };
            return null;
        }

        // đổi chuỗi RRGGBBAA thành màu
        static Color HexColor(string hex)
        {
            if (string.IsNullOrEmpty(hex) || hex.Length < 6) return Color.white;
            uint v = Convert.ToUInt32(hex.Length >= 8 ? hex.Substring(0, 8) : hex.Substring(0, 6) + "ff", 16);
            return new Color((v >> 24 & 255) / 255f, (v >> 16 & 255) / 255f, (v >> 8 & 255) / 255f, (v & 255) / 255f);
        }

        // lấy mảng con, trả mảng rỗng nếu thiếu
        static List<object> List(Dictionary<string, object> map, string key) => map.TryGetValue(key, out object v) && v is List<object> l ? l : new List<object>();

        // lấy số, trả mặc định nếu thiếu
        static float Num(Dictionary<string, object> map, string key, float def) => map.TryGetValue(key, out object v) && v is double d ? (float)d : def;

        // lấy chuỗi, trả mặc định nếu thiếu
        static string Str(Dictionary<string, object> map, string key, string def) => map.TryGetValue(key, out object v) && v is string s ? s : def;

        // ép object json sang float
        static float F(object v) => v is double d ? (float)d : 0;

        // đổi mảng json sang float[]
        static float[] Floats(List<object> list)
        {
            var arr = new float[list.Count];
            for (int i = 0; i < arr.Length; i++) arr[i] = F(list[i]);
            return arr;
        }

        // đổi mảng json sang int[]
        static int[] Ints(List<object> list)
        {
            var arr = new int[list.Count];
            for (int i = 0; i < arr.Length; i++) arr[i] = (int)F(list[i]);
            return arr;
        }
    }
}
