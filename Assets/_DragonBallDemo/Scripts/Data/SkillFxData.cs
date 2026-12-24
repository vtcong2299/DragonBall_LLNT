using System;
using UnityEngine;

namespace DragonBallDemo
{
    [Serializable]
    public class SkillMove
    {
        public int ski;
        public int range;
        public int tp;
        public int dash;
        public int push;
        public int lift;
        public int self;
        public string geo;
        public float ext;
        public float ang;
    }

    [Serializable]
    public class HeroSkillInfo
    {
        public int id;
        public int hero;
        public int sys;
        public int ski;
        public string snd;
        public string name;
        public string desc;
        public int range;
        public float mult;
        public int passive;
        public SkillMove mv;
    }

    [Serializable]
    public class SkillFxRef
    {
        public int eff;
        public float x;
        public float y;
        public float delay;
        public string bone;
        public int mode;
        public int z;
    }

    [Serializable]
    public class SkillBullet
    {
        public float speed;
        public float delay;
        public string fromBone;
        public string toBone;
        public SkillFxRef[] effects;
    }

    [Serializable]
    public class SkillVisual
    {
        public int id;
        public string anim;
        public string anim2;
        public float[] scaleK;
        public SkillFxRef[] cast;
        public SkillFxRef[] hit;
        public SkillFxRef[] screen;
        public SkillBullet[] bullets;
    }

    [Serializable]
    public class MonsterSkillInfo
    {
        public string anim;
        public int[] ski;
    }

    [Serializable]
    public class EffectInfo
    {
        public int id;
        public float life;
        public int nodes;
        public string tex;
        public TextAsset Json;
    }

    [Serializable]
    public class LayoutInfo
    {
        public string name;
        public int nodes;
        public int timeline;
        public string icon;
        public TextAsset Layout;
        public TextAsset Timeline;
    }

    [Serializable]
    public class UiSpriteInfo
    {
        public string path;
        public string file;
        public int w;
        public int h;
        public int hd;
        public int uses;
        public string[] layouts;
    }

    [Serializable]
    public class UiSpriteAsset
    {
        public string Path;
        public Texture2D Texture;
        public int W;
        public int H;
        public float Scale = 1f;
        public int Uses;
        public string[] Layouts;
    }
}
