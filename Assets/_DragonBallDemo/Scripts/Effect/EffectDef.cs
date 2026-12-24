using System;
using UnityEngine;

namespace DragonBallDemo
{
    public enum EffectNodeKind { Group, Sprite, Particle, Sequence, Spine, Trail }

    [Serializable]
    public class EffectParticleDef
    {
        public float rate, life, lifeRandom, emitterLife, vx, vy, angle, spread, velocity, velocityRandom, areaX, areaY, startDelay;
        public int capacity;
        public float gravity, drag, spin, spinRandom;
        public float[] sx, sy, opacity;
    }

    [Serializable]
    public class EffectMeshDef
    {
        public int a, b;
        public float[] vertices;
    }

    [Serializable]
    public class EffectPartDef
    {
        public int mesh;
        public string texture;
        public float[] uv;
        public float x, y, scale, angle, speedU, speedV;
    }

    [Serializable]
    public class EffectFrameDef
    {
        public EffectPartDef[] parts;
    }

    [Serializable]
    public class EffectNodeDef
    {
        public int kind, parent;
        public float t0, t1, x, y;
        public float[] baseScale, baseRot, scaleX, scaleY, rotX, rotY, rotZ, posX, posY, rgba;
        public int blendSrc, blendDst;
        public float[] size;
        public string[] tex;
        public float[] frameUVs;
        public string spine, action;
        public float[] trail;
        public int trailCount, loopMode;
        public EffectParticleDef[] particles;
        public EffectMeshDef[] meshes;
        public EffectFrameDef[] frames;

        public EffectNodeKind Kind => (EffectNodeKind)kind;
        public bool Additive => blendDst == 1;
    }

    [Serializable]
    public class EffectDef
    {
        public int id;
        public float life;
        public EffectNodeDef[] nodes;

        // đọc định nghĩa hiệu ứng từ json
        public static EffectDef Parse(string json) => JsonUtility.FromJson<EffectDef>(json);
    }

    public static class EffectCurve
    {
        // lấy giá trị kênh của đường cong (t, v...) tại u, nội suy tuyến tính
        public static float Sample(float[] keys, int stride, int channel, float u, float fallback)
        {
            if (keys == null || keys.Length < stride) return fallback;
            int count = keys.Length / stride;
            if (u <= keys[0]) return keys[channel];
            for (int i = 1; i < count; i++)
            {
                int k = i * stride;
                if (u > keys[k]) continue;
                int p = k - stride;
                float span = keys[k] - keys[p];
                float f = span > 0.00001f ? (u - keys[p]) / span : 1f;
                return keys[p + channel] + (keys[k + channel] - keys[p + channel]) * f;
            }
            return keys[(count - 1) * stride + channel];
        }

        // có dữ liệu đường cong hay không
        public static bool Has(float[] keys) => keys != null && keys.Length > 0;
    }
}
