using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Vtcong.Pool;

namespace DragonBallDemo
{
    public class PanelDetail : MonoBehaviour
    {
        enum PlayMode { None, Audio, Timeline }

        public static readonly Color[] StarColors =
        {
            new(0.45f, 0.48f, 0.55f), new(0.85f, 0.85f, 0.85f), new(0.37f, 0.83f, 0.37f), new(0.29f, 0.64f, 1f),
            new(0.72f, 0.49f, 1f), new(1f, 0.62f, 0.23f), new(1f, 0.35f, 0.35f), new(1f, 0.82f, 0.25f),
        };
        static readonly string[] StarHex = { "#737a8c", "#d9d9d9", "#5fd35f", "#4aa3ff", "#b77cff", "#ff9f3a", "#ff5a5a", "#ffd23f" };
        static readonly string[] Parts = { "Vũ khí", "Mũ", "Áo", "Găng / Nhẫn", "Giày", "Quần" };
        static readonly string[] RuneParts = { "Tinh hoa năng lượng", "Phù văn Bạo/Trúng", "Phù văn Né/Dẻo", "Phù văn Giáp/Xuyên", "Tinh hoa Công/HP/Thủ" };
        static readonly string[] AtkTypes = { "Cận chiến", "Tầm xa" };
        static readonly string[] NodeKinds = { "nhóm", "sprite", "hạt", "chuỗi frame", "spine", "vệt" };
        const int AnimColumns = 5;
        const int MaxSkills = 8;
        const float GridTop = 580f;
        const float RowHeight = 40f;
        const float MonsterMoveSpeed = 150f;
        const int MonsterDefaultRange = 60;

        [SerializeField] private DemoCatalogData _catalog;
        [SerializeField] private SpineView _spineView;
        [SerializeField] private SkillStage _stage;
        [SerializeField] private UILayoutView _layoutView;
        [SerializeField] private Camera _previewCamera;
        [SerializeField] private RectTransform _previewFrame;
        [SerializeField] private RawImage _rawPreview;
        [SerializeField] private TMP_Text _txtName;
        [SerializeField] private TMP_Text _txtMeta;
        [SerializeField] private TMP_Text _txtInfo;
        [SerializeField] private RectTransform _contentInfo;
        [SerializeField] private RectTransform _scrollInfo;
        [SerializeField] private RectTransform _contentAnims;
        [SerializeField] private DetailAnimItem _animItemPrefab;
        [SerializeField] private GameObject _groupMode;
        [SerializeField] private Image _imgModeBattle;
        [SerializeField] private Image _imgModeCard;
        [SerializeField] private GameObject _groupSpeed;
        [SerializeField] private Slider _sliderSpeed;
        [SerializeField] private TMP_Text _txtSpeed;
        [SerializeField] private GameObject _btnPlay;
        [SerializeField] private TMP_Text _txtPlay;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private Image _imgRange;
        [SerializeField] private TMP_Text _txtRange;
        [SerializeField] private DemoAudio _audio;

        readonly List<DetailAnimItem> _animItems = new();
        readonly List<HeroSkillInfo> _heroSkills = new();
        readonly List<int> _skillIds = new();
        readonly List<string> _skillSounds = new();
        readonly List<SkillMove> _skillMoves = new();
        readonly List<string> _skillNames = new();
        readonly List<string> _skillDescs = new();
        readonly StringBuilder _sb = new();
        RenderTexture _rt;
        HeroInfo _hero;
        SpineAsset _spine;
        AudioClip _clip;
        PlayMode _playMode;
        string _targetSpine;
        string _baseInfo = "";
        float _moveSpeed = 200f;
        int _skillIndex = -1;

        public SpineView SpineView => _spineView;
        public SkillStage Stage => _stage;
        public UILayoutView LayoutView => _layoutView;
        public IReadOnlyList<DetailAnimItem> AnimItems => _animItems;
        public RenderTexture PreviewTexture => _rt;
        public RawImage PreviewImage => _rawPreview;

        // tạo render texture cho khung xem, pool nút, mục tiêu mặc định
        public void StartClass()
        {
            Vector2 size = _previewFrame.rect.size;
            _rt = new RenderTexture(Mathf.RoundToInt(size.x * 1.5f), Mathf.RoundToInt(size.y * 1.5f), 16) { name = "SpinePreview" };
            _previewCamera.targetTexture = _rt;
            _previewCamera.aspect = size.x / size.y;
            VtcFastPool.CreatePool(_animItemPrefab.gameObject, 24, _contentAnims, keepParentOnReturn: true);
            _layoutView.StartClass();
            OnSpeedChanged(_sliderSpeed.value);
            SetRangeButton();
        }

        // hiển thị nhân vật: spine chiến đấu, nút skill, chỉ số, mô tả
        public void ShowHero(HeroInfo h)
        {
            ResetView();
            _hero = h;
            _catalog.GetHeroSkills(h.id, _heroSkills);
            ClearSkills();
            _moveSpeed = h.move;
            var labels = new List<string>();
            foreach (HeroSkillInfo s in _heroSkills)
            {
                if (_skillIds.Count >= MaxSkills) break;
                string label = string.IsNullOrEmpty(s.name) ? "Skill " + s.sys : s.name;
                AddSkill(s.ski, s.snd, WithRange(s.mv, s.range), label, s.desc);
                labels.Add(label);
            }
            _targetSpine = _catalog.monsters.Length > 0 ? _catalog.monsters[0].anim : h.anim;
            ShowSpine(h.anim, labels);
            _groupMode.SetActive(!string.IsNullOrEmpty(h.card));
            SetMode(false);
            SetHeader(Colored(h.name, h.star), h.star + " sao · ID " + h.id + " · " + (h.atkType < AtkTypes.Length ? AtkTypes[h.atkType] : "Kiểu " + h.atkType) + " · Spine " + h.anim);
            _sb.Clear();
            _sb.Append("HP <b>").Append(h.hp).Append("</b>   Công <b>").Append(h.atk).Append("</b>   Thủ <b>").Append(h.def).Append("</b>   Trí lực <b>").Append(h.intel).Append("</b>   Tốc chạy <b>").Append(h.move).Append("</b>   Tốc đánh <b>").Append(h.aspd).Append("</b>\n\n");
            _sb.Append(h.desc).Append("\n\n<color=#959ba6>Nút vàng: phát skill kèm VFX, đạn, trúng đòn và âm thanh. Nút xám: chỉ animation.</color>\n");
            foreach (SkillInfo s in h.skills) _sb.Append("\n<color=#ffd23f><b>").Append(s.name).Append(s.passive != 0 ? " (bị động)" : "").Append("</b></color>\n<color=#c2c6cd>").Append(s.desc).Append("</color>\n");
            if (_heroSkills.Count > 0) _sb.Append("\n<b>Dữ liệu chiến đấu</b>\n");
            foreach (HeroSkillInfo s in _heroSkills) _sb.Append("• Ô ").Append(s.sys).Append(" · ").Append(s.name).Append(" · tầm ").Append(s.range).Append(" · hệ số ").Append(s.mult.ToString("0.##")).Append(" · VFX skill ").Append(s.ski).Append(" · ").Append(MoveText(WithRange(s.mv, s.range))).Append('\n');
            SetBaseInfo();
        }

        // hiển thị quái vật dùng chung một spine, kèm skill của nhóm
        public void ShowMonster(MonsterInfo m)
        {
            ResetView();
            ClearSkills();
            _moveSpeed = MonsterMoveSpeed;
            var labels = new List<string>();
            MonsterSkillInfo ms = _catalog.GetMonsterSkills(m.anim);
            if (ms != null)
            {
                for (int i = 0; i < ms.ski.Length && i < MaxSkills; i++)
                {
                    if (_catalog.GetSkillVisual(ms.ski[i]) == null) continue;
                    string label = "Skill " + (labels.Count + 1);
                    SkillMove mv = _catalog.GetSkillMove(ms.ski[i]);
                    AddSkill(ms.ski[i], "", mv != null ? WithRange(mv, mv.range) : new SkillMove { range = MonsterDefaultRange }, label, "");
                    labels.Add(label);
                }
            }
            _targetSpine = _catalog.heroes.Length > 0 ? _catalog.heroes[0].anim : m.anim;
            ShowSpine(m.anim, labels);
            SetHeader(m.name, (m.atkType < AtkTypes.Length ? AtkTypes[m.atkType] : "Kiểu " + m.atkType) + " · Spine " + m.anim + " · " + m.count + " biến thể · Lv " + m.lvMin + "-" + m.lvMax + (m.boss != 0 ? " · có bản Boss" : ""));
            _sb.Clear();
            if (m.near > 0 && m.far > 0) _sb.Append("Spine này dùng cho ").Append(m.near).Append(" quái đánh gần và ").Append(m.far).Append(" quái đánh xa.\n\n");
            _sb.Append("HP tối đa: ").Append(m.hpMax.ToString("N0")).Append("\n\nTên dùng chung spine này:\n");
            foreach (string n in m.names) _sb.Append("• ").Append(n).Append('\n');
            SetBaseInfo();
        }

        // hiển thị spine không gắn với nhân vật hay quái
        public void ShowOtherSpine(string id)
        {
            ResetView();
            ShowSpine(id, null);
            SetHeader(id, "Spine NPC / UI / hiệu ứng giao diện");
            _sb.Clear();
            SetInfoText();
        }

        // hiển thị trang bị, phù văn, tinh thể, vật phẩm
        public void ShowItem(ItemInfo i)
        {
            ResetView();
            ShowTexture(_catalog.GetIcon(i.photo));
            string where = i.kind == "equip" ? Part(Parts, i.part) : i.kind == "rune" ? Part(RuneParts, i.part) : i.kind == "crystal" ? "Tinh thể" : "Nhóm " + i.cat;
            SetHeader(Colored(i.name, i.star), i.star + " sao · ID " + i.id + " · " + where + " · icon " + i.photo);
            _sb.Clear();
            if (!string.IsNullOrEmpty(i.remark)) _sb.Append(i.remark).Append("\n\n");
            if (!string.IsNullOrEmpty(i.desc)) _sb.Append("<color=#959ba6>").Append(i.desc).Append("</color>\n");
            SuitInfo suit = i.suit != 0 ? _catalog.GetSuit(i.suit) : null;
            if (suit != null) _sb.Append("\n<color=#ffd23f><b>Bộ: ").Append(suit.name).Append("</b></color>\n").Append(suit.desc);
            SetInfoText();
        }

        // hiển thị map và nhạc nền màn chơi
        public void ShowMap(MapInfo m)
        {
            ResetView();
            ShowTexture(m.Texture);
            SetHeader("Map " + m.id, m.stages + " màn chơi dùng map này");
            _sb.Clear();
            if (m.music.Length > 0) _sb.Append("Nhạc nền: ").Append(string.Join(", ", m.music)).Append("\n\n");
            if (m.chapters.Length > 0) _sb.Append("Chương: ").Append(string.Join(" · ", m.chapters));
            SetInfoText();
            SetClip(m.music.Length > 0 ? _catalog.GetAudio("bg/" + m.music[0] + ".ogg") : null, "Phát nhạc nền");
        }

        // phát lặp một VFX đã ghép từ định nghĩa gốc
        public void ShowEffect(EffectInfo e)
        {
            ResetView();
            ClearAnimItems();
            ShowRenderTexture();
            _groupMode.SetActive(false);
            _groupSpeed.SetActive(true);
            _stage.PlayEffect(e.id);
            EffectDef def = _stage.Front.GetDef(e.id);
            SetHeader("VFX " + e.id, e.life.ToString("0.##") + " giây · " + e.nodes + " node" + (string.IsNullOrEmpty(e.tex) ? "" : " · " + e.tex));
            _sb.Clear();
            if (def != null) AppendEffectInfo(def);
            SetInfoText();
            LayoutGrid(0);
        }

        // dựng lại một màn hình UI gốc từ layout Cocos
        public void ShowLayout(LayoutInfo l)
        {
            ResetView();
            ShowTexture(null);
            _rawPreview.enabled = false;
            LayoutDef def = _layoutView.Show(l);
            SetHeader(l.name, def.width + " × " + def.height + " · " + l.nodes + " node" + (l.timeline != 0 ? " · có animation" : ""));
            _sb.Clear();
            var types = new SortedDictionary<string, int>();
            foreach (LayoutNodeDef n in def.nodes) types[n.type] = types.TryGetValue(n.type, out int c) ? c + 1 : 1;
            _sb.Append("Loại node: ");
            foreach (KeyValuePair<string, int> t in types) _sb.Append(t.Key).Append(" ").Append(t.Value).Append(" · ");
            _sb.Append("\n\nDựng lại bằng uGUI từ file layout gốc (Cocos Studio). Chữ dùng font gốc của game (GameFont, TMP động), viền và bóng chữ lấy theo layout.");
            SetInfoText();
            if (!_layoutView.HasTimeline) return;
            _playMode = PlayMode.Timeline;
            _btnPlay.SetActive(true);
            _txtPlay.SetText("Chạy animation UI");
        }

        // hiển thị một sprite UI ở kích thước gốc, kèm layout dùng nó
        public void ShowUiSprite(UiSpriteAsset u)
        {
            ResetView();
            ShowTexture(u.Texture);
            if (u.Texture) FitPreviewNative(u.W, u.H);
            string name = System.IO.Path.GetFileName(u.Path);
            SetHeader(name, "ui/sprites/" + u.Path + " · " + u.W + " × " + u.H + " px" + (u.Scale != 1f ? " · đang xem bản HD x2" : ""));
            _sb.Clear();
            if (u.Path.StartsWith("llnt_convert/")) _sb.Append("Atlas lấy từ LLNT_CONVERT (ETC1 .pkm). Không có file plist nên chưa cắt được thành từng sprite.\n\n");
            if (u.Uses > 0) _sb.Append("Dùng trong ").Append(u.Uses).Append(" layout: ").Append(string.Join(", ", u.Layouts)).Append(u.Uses > u.Layouts.Length ? ", ..." : "");
            else _sb.Append("Không layout nào dùng trực tiếp (có thể code game gọi).");
            SetInfoText();
        }

        // bật tắt vòng tầm đánh và vùng sát thương
        public void OnClickRange()
        {
            _stage.ShowRange = !_stage.ShowRange;
            SetRangeButton();
        }

        // hiển thị và phát một file âm thanh
        public void ShowAudio(AudioAsset a)
        {
            ResetView();
            ShowTexture(null);
            SetHeader(System.IO.Path.GetFileName(a.Path), "audio/" + a.Path + (a.Asset ? " · " + a.Asset.length.ToString("0.00") + " giây" : ""));
            _sb.Clear();
            _sb.Append("Thư mục bg là nhạc nền, battle là âm thanh chiến đấu và skill, ui là âm giao diện.");
            SetInfoText();
            SetClip(a.Asset, "Phát lại");
            OnClickPlay();
        }

        // chuyển sang spine chiến đấu của nhân vật
        public void OnClickModeBattle()
        {
            if (_hero == null) return;
            ShowSpine(_hero.anim, SkillLabels());
            SetMode(false);
        }

        // chuyển sang spine thẻ bài của nhân vật
        public void OnClickModeCard()
        {
            if (_hero == null || string.IsNullOrEmpty(_hero.card)) return;
            ShowSpine(_hero.card, null);
            SetMode(true);
        }

        // đổi tốc độ phát animation và hiệu ứng
        public void OnSpeedChanged(float value)
        {
            _stage.SetSpeed(value);
            _txtSpeed.SetText("Tốc độ {0:1}x", value);
        }

        // phát âm thanh hoặc bật animation UI tuỳ nội dung đang xem
        public void OnClickPlay()
        {
            if (_playMode == PlayMode.Timeline)
            {
                _layoutView.ToggleTimeline();
                _txtPlay.SetText(_layoutView.IsPlaying ? "Dừng animation UI" : "Chạy animation UI");
                return;
            }
            if (!_clip) return;
            _audioSource.Stop();
            _audioSource.clip = _clip;
            _audioSource.Play();
            if (_audio) _audio.PauseMusic(true);
        }

        // dọn trạng thái của nội dung trước
        void ResetView()
        {
            _hero = null;
            _playMode = PlayMode.None;
            _layoutView.Clear();
            _stage.ShowSingle();
            _audioSource.Stop();
            if (_audio) _audio.PauseMusic(false);
            ClearSkills();
            SetClip(null, "");
        }

        // nạp spine vào khung xem và dựng nút skill rồi nút animation
        void ShowSpine(string id, List<string> skillLabels)
        {
            _spine = _catalog.GetSpine(id);
            _stage.ShowSingle();
            ClearAnimItems();
            ShowRenderTexture();
            _groupMode.SetActive(false);
            _groupSpeed.SetActive(true);
            if (_spine == null)
            {
                _spineView.Clear();
                LayoutGrid(0);
                return;
            }
            SpineSkeletonData data = _spineView.SetInfo(_spine);
            int count = skillLabels != null ? Mathf.Min(skillLabels.Count, _skillIds.Count) : 0;
            for (int i = 0; i < count; i++) AddGridItem(skillLabels[i], "#" + i, OnSkillClicked, true);
            if (count % AnimColumns != 0) count += AnimColumns - count % AnimColumns;
            int slot = count;
            foreach (SpineAnimation a in data.Animations)
            {
                DetailAnimItem item = AddGridItem(a.Name, a.Name, OnAnimClicked, false, slot++);
                item.SetSelected(a.Name == _spineView.CurrentAnimation);
            }
            LayoutGrid(slot);
        }

        // lấy nút từ pool và đặt vào ô lưới
        DetailAnimItem AddGridItem(string label, string key, System.Action<string> onClick, bool skill, int slot = -1)
        {
            if (slot < 0) slot = _animItems.Count;
            var item = VtcFastPool.GetPool<DetailAnimItem>(_animItemPrefab.gameObject, _contentAnims);
            item.SetInfo(label, key, onClick, skill);
            Vector2 size = item.Rect.sizeDelta;
            item.Rect.anchoredPosition = new Vector2(slot % AnimColumns * (size.x + 6f), -(slot / AnimColumns) * (size.y + 6f));
            _animItems.Add(item);
            return item;
        }

        // dời khung thông tin xuống dưới lưới nút
        void LayoutGrid(int slots)
        {
            int rows = (slots + AnimColumns - 1) / AnimColumns;
            float top = GridTop + rows * RowHeight + 10f;
            float height = ((RectTransform)transform).rect.height - top - 20f;
            _scrollInfo.anchoredPosition = new Vector2(_scrollInfo.anchoredPosition.x, -top);
            _scrollInfo.sizeDelta = new Vector2(_scrollInfo.sizeDelta.x, Mathf.Max(120f, height));
        }

        // hiển thị texture tĩnh thay cho spine
        void ShowTexture(Texture tex)
        {
            _spineView.Clear();
            ClearAnimItems();
            LayoutGrid(0);
            _groupMode.SetActive(false);
            _groupSpeed.SetActive(false);
            _rawPreview.texture = tex;
            _rawPreview.enabled = tex;
            if (tex) FitPreview(tex.width, tex.height);
        }

        // gắn render texture của camera xem trước vào khung
        void ShowRenderTexture()
        {
            _rawPreview.texture = _rt;
            FitPreview(_rt.width, _rt.height);
        }

        // phát skill trên sân khấu với mục tiêu đứng đối diện
        void OnSkillClicked(string key)
        {
            int index = int.Parse(key.Substring(1));
            if (index < 0 || index >= _skillIds.Count) return;
            if (!_spineView.HasSkeleton || _spineView.CurrentData != SpineCache.Get(_spine)) _spineView.SetInfo(_spine, false);
            if (!_stage.PlaySkill(_skillIds[index], _targetSpine, _skillMoves[index], _moveSpeed, OnSkillHit)) return;
            _skillIndex = index;
            ShowSkillInfo(null);
            AudioClip clip = string.IsNullOrEmpty(_skillSounds[index]) ? null : _catalog.GetAudio("battle/" + _skillSounds[index] + ".ogg");
            if (clip) _audioSource.PlayOneShot(clip);
            foreach (DetailAnimItem item in _animItems) item.SetSelected(item.AnimName == key);
        }

        // về chế độ xem đơn và phát animation khi bấm nút
        void OnAnimClicked(string animName)
        {
            _stage.ShowSingle();
            if (_spine != null) _spineView.SetInfo(_spine);
            _spineView.Play(animName);
            foreach (DetailAnimItem item in _animItems) item.SetSelected(item.AnimName == animName);
        }

        // ghi kết quả trúng hoặc trượt của lần phát skill
        void OnSkillHit(bool hit) => ShowSkillInfo(hit);

        // khối mô tả skill đang phát nằm trên phần thông tin chung
        void ShowSkillInfo(bool? hit)
        {
            if (_skillIndex < 0 || _skillIndex >= _skillNames.Count) return;
            _sb.Clear();
            _sb.Append("<color=#ffd23f><b>").Append(_skillNames[_skillIndex]).Append("</b></color>");
            if (!string.IsNullOrEmpty(_skillDescs[_skillIndex])) _sb.Append(" · ").Append(_skillDescs[_skillIndex]);
            _sb.Append("\n<color=#e8c66a>").Append(MoveText(_skillMoves[_skillIndex])).Append("</color>\n");
            if (hit.HasValue) _sb.Append(hit.Value ? "<color=#7ee08a>Trúng: mục tiêu nằm trong vùng sát thương.</color>\n" : "<color=#ff7a6a>Trượt: mục tiêu nằm ngoài vùng sát thương.</color>\n");
            _sb.Append('\n').Append(_baseInfo);
            SetInfoText();
        }

        // câu mô tả cách di chuyển và vùng sát thương của skill
        static string MoveText(SkillMove mv)
        {
            string move = mv.self != 0 ? "đứng tại chỗ (buff / bị động)" : mv.tp == 2 ? "dịch chuyển ra sau lưng mục tiêu" : mv.tp == 1 ? "dịch chuyển tới trước mặt mục tiêu" : mv.dash != 0 ? "lao tới mục tiêu" : "chạy tới khi khoảng hở giữa hai thân còn " + mv.range;
            if (mv.push != 0) move += ", đẩy lùi";
            if (mv.lift != 0) move += ", hất tung " + mv.lift;
            string area = mv.geo switch
            {
                "rect" => "dải " + mv.ext + "×" + mv.ang + " phía trước",
                "sector" => "hình quạt bán kính " + mv.ext + ", góc " + mv.ang + "°",
                "circle" => "vòng tròn bán kính " + mv.ext + " quanh mục tiêu",
                "circlemine" => "vòng tròn bán kính " + mv.ext + " quanh bản thân",
                "team" => "cả đội",
                "lock" => "mục tiêu đã khoá",
                _ => "một mục tiêu",
            };
            return "Di chuyển: " + move + ". Vùng sát thương: " + area + ".";
        }

        // bản sao cách di chuyển kèm tầm đánh, không sửa dữ liệu trong catalog
        static SkillMove WithRange(SkillMove m, int range)
        {
            if (m == null) return new SkillMove { range = range };
            return new SkillMove { ski = m.ski, range = range, tp = m.tp, dash = m.dash, push = m.push, lift = m.lift, self = m.self, geo = m.geo, ext = m.ext, ang = m.ang };
        }

        // thêm một skill vào danh sách nút
        void AddSkill(int ski, string snd, SkillMove mv, string name, string desc)
        {
            _skillIds.Add(ski);
            _skillSounds.Add(snd);
            _skillMoves.Add(mv);
            _skillNames.Add(name);
            _skillDescs.Add(desc ?? "");
        }

        // xoá danh sách skill của nội dung trước
        void ClearSkills()
        {
            _skillIds.Clear();
            _skillSounds.Clear();
            _skillMoves.Clear();
            _skillNames.Clear();
            _skillDescs.Clear();
            _skillIndex = -1;
        }

        // lưu phần thông tin chung rồi hiển thị
        void SetBaseInfo()
        {
            _baseInfo = _sb.ToString();
            SetInfoText();
        }

        // tô nút tầm đánh theo trạng thái bật tắt
        void SetRangeButton()
        {
            if (_imgRange) _imgRange.color = _stage.ShowRange ? StarColors[7] * 0.55f + Color.black * 0.45f : StarColors[0] * 0.5f;
            if (_txtRange) _txtRange.SetText(_stage.ShowRange ? "Tầm đánh: bật" : "Tầm đánh: tắt");
        }

        // nhãn nút skill hiện có của nhân vật
        List<string> SkillLabels()
        {
            var labels = new List<string>();
            for (int i = 0; i < _heroSkills.Count && i < _skillIds.Count; i++) labels.Add(_heroSkills[i].name);
            return labels;
        }

        // liệt kê loại node, texture và skill dùng hiệu ứng
        void AppendEffectInfo(EffectDef def)
        {
            var kinds = new int[NodeKinds.Length];
            var textures = new SortedSet<string>();
            foreach (EffectNodeDef n in def.nodes)
            {
                if (n.kind >= 0 && n.kind < kinds.Length) kinds[n.kind]++;
                if (n.tex != null) foreach (string t in n.tex) textures.Add(t);
                if (n.frames == null) continue;
                foreach (EffectFrameDef f in n.frames) foreach (EffectPartDef p in f.parts) textures.Add(p.texture);
            }
            _sb.Append("Node: ");
            for (int i = 0; i < kinds.Length; i++) if (kinds[i] > 0) _sb.Append(NodeKinds[i]).Append(' ').Append(kinds[i]).Append(" · ");
            _sb.Append("\n\nTexture (").Append(textures.Count).Append("): ");
            int missing = 0;
            foreach (string t in textures)
            {
                bool ok = _catalog.GetFxTexture(t);
                if (!ok) missing++;
                _sb.Append(ok ? t : "<color=#ff5a5a>" + t + "</color>").Append(", ");
            }
            if (missing > 0) _sb.Append("\n\n<color=#ff5a5a>").Append(missing).Append(" texture không có trong bản trích xuất nên bị bỏ qua.</color>");
            _sb.Append("\n\nDùng trong skill: ");
            int used = 0;
            foreach (SkillVisual v in _catalog.skillVisuals)
                if (Uses(v, def.id) && used++ < 20) _sb.Append(v.id).Append(' ');
            if (used == 0) _sb.Append("không có (hiệu ứng UI hoặc buff)");
        }

        // skill có dùng hiệu ứng này hay không
        static bool Uses(SkillVisual v, int id)
        {
            foreach (SkillFxRef f in v.cast) if (f.eff == id) return true;
            foreach (SkillFxRef f in v.hit) if (f.eff == id) return true;
            foreach (SkillFxRef f in v.screen) if (f.eff == id) return true;
            foreach (SkillBullet b in v.bullets) foreach (SkillFxRef f in b.effects) if (f.eff == id) return true;
            return false;
        }

        // trả các nút về pool
        void ClearAnimItems()
        {
            foreach (DetailAnimItem item in _animItems) VtcFastPool.ReturnPool(item);
            _animItems.Clear();
        }

        // sprite nhỏ hiện đúng kích thước gốc, sprite lớn thu lại vừa khung
        void FitPreviewNative(float w, float h)
        {
            Vector2 box = _previewFrame.rect.size;
            float scale = Mathf.Min(1f, box.x / w, box.y / h);
            _rawPreview.rectTransform.sizeDelta = new Vector2(w * scale, h * scale);
        }

        // giữ tỉ lệ ảnh xem trước trong khung
        void FitPreview(float w, float h)
        {
            _rawPreview.enabled = true;
            Vector2 box = _previewFrame.rect.size;
            float scale = Mathf.Min(box.x / w, box.y / h);
            if (_rawPreview.texture != _rt) scale = Mathf.Min(scale, 3f);
            _rawPreview.rectTransform.sizeDelta = new Vector2(w * scale, h * scale);
        }

        // tô màu nút chế độ chiến đấu / thẻ bài
        void SetMode(bool card)
        {
            _imgModeBattle.color = card ? StarColors[0] : StarColors[4] * 0.6f + Color.black * 0.4f;
            _imgModeCard.color = card ? StarColors[4] * 0.6f + Color.black * 0.4f : StarColors[0];
        }

        // gán clip cho nút phát
        void SetClip(AudioClip clip, string label)
        {
            _clip = clip;
            if (clip) _playMode = PlayMode.Audio;
            _btnPlay.SetActive(clip);
            _txtPlay.SetText(label);
        }

        // ghi tiêu đề và dòng mô tả ngắn
        void SetHeader(string title, string meta)
        {
            _txtName.SetText(title);
            _txtMeta.SetText(meta);
        }

        // ghi khối thông tin và cuộn lên đầu
        void SetInfoText()
        {
            _txtInfo.SetText(_sb);
            _contentInfo.anchoredPosition = Vector2.zero;
        }

        // bọc tên trong màu theo số sao
        static string Colored(string text, int star) => "<color=" + StarHex[Mathf.Clamp(star, 0, 7)] + ">" + text + "</color>";

        // tên vị trí theo chỉ số, an toàn khi vượt mảng
        static string Part(string[] names, int i) => i >= 0 && i < names.Length ? names[i] : "";

        // giải phóng render texture
        void OnDestroy()
        {
            if (!_rt) return;
            _rt.Release();
            Destroy(_rt);
        }
    }
}
