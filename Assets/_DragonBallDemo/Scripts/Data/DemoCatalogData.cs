using System;
using System.Collections.Generic;
using UnityEngine;

namespace DragonBallDemo
{
    [Serializable]
    public class SpineAsset
    {
        public string Id;
        public TextAsset Json;
        public TextAsset Atlas;
        public Texture2D Texture;
    }

    [Serializable]
    public class IconAsset
    {
        public int Id;
        public Texture2D Texture;
    }

    [Serializable]
    public class SkillInfo
    {
        public string name;
        public string desc;
        public int icon;
        public int passive;
    }

    [Serializable]
    public class HeroInfo
    {
        public int id;
        public string name;
        public string desc;
        public int star;
        public int atkType;
        public int hp;
        public int atk;
        public int def;
        public int intel;
        public int move;
        public int aspd;
        public string anim;
        public string card;
        public int head;
        public int photo;
        public SkillInfo[] skills;
    }

    [Serializable]
    public class MonsterInfo
    {
        public string anim;
        public string name;
        public int photo;
        public int boss;
        public int count;
        public int atkType;
        public int near;
        public int far;
        public int lvMin;
        public int lvMax;
        public long hpMax;
        public string[] names;
    }

    [Serializable]
    public class ItemInfo
    {
        public int id;
        public string kind;
        public string name;
        public string desc;
        public string remark;
        public int photo;
        public int star;
        public int part;
        public int cat;
        public int suit;
    }

    [Serializable]
    public class SuitInfo
    {
        public int id;
        public string name;
        public string desc;
    }

    [Serializable]
    public class MapInfo
    {
        public string id;
        public int stages;
        public string[] chapters;
        public string[] music;
        public Texture2D Texture;
    }

    [Serializable]
    public class FileAsset<T> where T : UnityEngine.Object
    {
        public string Path;
        public T Asset;
    }

    [Serializable] public class FxAsset : FileAsset<Texture2D> { public float Scale = 1f; }

    [Serializable] public class AudioAsset : FileAsset<AudioClip> { }

    public class DemoCatalogData : ScriptableObject
    {
        public HeroInfo[] heroes;
        public MonsterInfo[] monsters;
        public string[] otherSpines;
        public ItemInfo[] equips;
        public ItemInfo[] runes;
        public ItemInfo[] crystals;
        public ItemInfo[] items;
        public SuitInfo[] suits;
        public MapInfo[] maps;
        public FxAsset[] FxAssets;
        public AudioAsset[] AudioAssets;
        public SpineAsset[] SpineAssets;
        public IconAsset[] IconAssets;
        public HeroSkillInfo[] heroSkills;
        public SkillVisual[] skillVisuals;
        public MonsterSkillInfo[] monsterSkills;
        public EffectInfo[] effects;
        public LayoutInfo[] layouts;
        public UiSpriteAsset[] UiSprites;
        public SkillMove[] skiMoves;

        [NonSerialized] Dictionary<string, SpineAsset> _spineById;
        [NonSerialized] Dictionary<int, Texture2D> _iconById;
        [NonSerialized] Dictionary<int, SuitInfo> _suitById;
        [NonSerialized] Dictionary<int, SkillVisual> _skillById;
        [NonSerialized] Dictionary<int, EffectInfo> _effectById;
        [NonSerialized] Dictionary<string, Texture2D> _fxByName;
        [NonSerialized] Dictionary<string, Texture2D> _uiByPath;
        [NonSerialized] Dictionary<string, MonsterSkillInfo> _monsterSkillByAnim;
        [NonSerialized] Dictionary<string, AudioClip> _audioByPath;
        [NonSerialized] Dictionary<Texture, float> _texScale;
        [NonSerialized] Dictionary<string, UiSpriteAsset> _uiAssetByPath;
        [NonSerialized] Dictionary<int, SkillMove> _moveBySki;

        // tạo bảng tra spine, icon, bộ trang bị
        public void BuildLookup()
        {
            _spineById = new Dictionary<string, SpineAsset>();
            foreach (SpineAsset s in SpineAssets) _spineById[s.Id] = s;
            _iconById = new Dictionary<int, Texture2D>();
            foreach (IconAsset i in IconAssets) _iconById[i.Id] = i.Texture;
            _suitById = new Dictionary<int, SuitInfo>();
            foreach (SuitInfo s in suits) _suitById[s.id] = s;
            _skillById = new Dictionary<int, SkillVisual>();
            foreach (SkillVisual v in skillVisuals) _skillById[v.id] = v;
            _effectById = new Dictionary<int, EffectInfo>();
            foreach (EffectInfo e in effects) _effectById[e.id] = e;
            _fxByName = new Dictionary<string, Texture2D>();
            foreach (FxAsset f in FxAssets) _fxByName[System.IO.Path.GetFileNameWithoutExtension(f.Path)] = f.Asset;
            _uiByPath = new Dictionary<string, Texture2D>();
            _uiAssetByPath = new Dictionary<string, UiSpriteAsset>();
            _texScale = new Dictionary<Texture, float>();
            foreach (UiSpriteAsset u in UiSprites)
            {
                _uiByPath[u.Path] = u.Texture;
                _uiAssetByPath[u.Path] = u;
                if (u.Texture && u.Scale != 1f) _texScale[u.Texture] = u.Scale;
            }
            foreach (FxAsset f in FxAssets) if (f.Asset && f.Scale != 1f) _texScale[f.Asset] = f.Scale;
            _moveBySki = new Dictionary<int, SkillMove>();
            if (skiMoves != null) foreach (SkillMove m in skiMoves) _moveBySki[m.ski] = m;
            _monsterSkillByAnim = new Dictionary<string, MonsterSkillInfo>();
            foreach (MonsterSkillInfo m in monsterSkills) _monsterSkillByAnim[m.anim] = m;
            _audioByPath = new Dictionary<string, AudioClip>();
            foreach (AudioAsset a in AudioAssets) _audioByPath[a.Path] = a.Asset;
        }

        // texture HD to gấp mấy lần ảnh gốc (1 nếu không phải HD)
        public float TextureScale(Texture tex) => tex && _texScale.TryGetValue(tex, out float s) ? s : 1f;

        // thông tin sprite UI theo đường dẫn chữ thường
        public UiSpriteAsset GetUiSprite(string path) => path != null && _uiAssetByPath.TryGetValue(path, out UiSpriteAsset u) ? u : null;

        // cách di chuyển và vùng sát thương của skill quái theo id hình ảnh skill
        public SkillMove GetSkillMove(int ski) => _moveBySki.TryGetValue(ski, out SkillMove m) ? m : null;

        // tìm hình ảnh skill theo id
        public SkillVisual GetSkillVisual(int id) => _skillById.TryGetValue(id, out SkillVisual v) ? v : null;

        // tìm hiệu ứng theo id
        public EffectInfo GetEffect(int id) => _effectById.TryGetValue(id, out EffectInfo e) ? e : null;

        // tìm texture hiệu ứng theo tên file không đuôi
        public Texture2D GetFxTexture(string name) => name != null && _fxByName.TryGetValue(name, out Texture2D t) ? t : null;

        // tìm sprite UI theo đường dẫn chữ thường
        public Texture2D GetUiTexture(string path) => path != null && _uiByPath.TryGetValue(path, out Texture2D t) ? t : null;

        // skill của nhóm quái dùng chung spine
        public MonsterSkillInfo GetMonsterSkills(string anim) => anim != null && _monsterSkillByAnim.TryGetValue(anim, out MonsterSkillInfo m) ? m : null;

        // tìm âm thanh theo đường dẫn tương đối
        public AudioClip GetAudio(string path) => path != null && _audioByPath.TryGetValue(path, out AudioClip a) ? a : null;

        // lấy các skill của một nhân vật theo thứ tự ô
        public void GetHeroSkills(int heroId, List<HeroSkillInfo> result)
        {
            result.Clear();
            foreach (HeroSkillInfo s in heroSkills)
                if (s.hero == heroId) result.Add(s);
            result.Sort((a, b) => a.sys != b.sys ? a.sys.CompareTo(b.sys) : a.id.CompareTo(b.id));
        }

        // tìm bộ spine theo id
        public SpineAsset GetSpine(string id) => id != null && _spineById.TryGetValue(id, out SpineAsset s) ? s : null;

        // tìm icon theo photo id
        public Texture2D GetIcon(int id) => _iconById.TryGetValue(id, out Texture2D t) ? t : null;

        // tìm bộ trang bị theo id
        public SuitInfo GetSuit(int id) => _suitById.TryGetValue(id, out SuitInfo s) ? s : null;
    }
}
