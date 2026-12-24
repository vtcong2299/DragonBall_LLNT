using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Vtcong.Pool;

namespace DragonBallDemo
{
    public enum DemoTab { Heroes, Monsters, OtherSpines, Equips, Runes, Items, Maps, Vfx, Ui, Audio, Icons, UiSprites }

    public class PanelBrowser : MonoBehaviour
    {
        public const int PageSize = 40;
        const int Columns = 8;
        const float Gap = 8f;
        static readonly string[] TabTitles = { "Nhân vật", "Quái vật", "Spine khác", "Trang bị", "Phù văn", "Vật phẩm", "Map", "VFX", "UI", "Âm thanh", "Icon UI", "Sprite UI" };
        static readonly string[] AtkShort = { "Gần", "Xa" };
        static readonly string[] AtkFilterTitles = { "Kiểu đánh: tất cả", "Chỉ đánh gần", "Chỉ đánh xa" };
        const int IconMax = 128;
        static readonly Color TabNormal = new(0.14f, 0.15f, 0.19f, 1f);
        static readonly Color TabSelected = new(0.24f, 0.43f, 0.95f, 1f);

        [SerializeField] private DemoCatalogData _catalog;
        [SerializeField] private PanelDetail _panelDetail;
        [SerializeField] private BrowserTileItem _tileItemPrefab;
        [SerializeField] private RectTransform _contentTiles;
        [SerializeField] private Image[] _imgTabs;
        [SerializeField] private TMP_Text[] _txtTabs;
        [SerializeField] private TMP_Text _txtPage;
        [SerializeField] private TMP_InputField _inputSearch;
        [SerializeField] private GameObject _btnAtk;
        [SerializeField] private TMP_Text _txtAtk;
        [SerializeField] private DemoAudio _audio;

        readonly List<int> _visible = new();
        readonly List<BrowserTileItem> _tiles = new();
        readonly List<ItemInfo> _runesAndCrystals = new();
        readonly List<UiSpriteAsset> _icons = new();
        readonly List<UiSpriteAsset> _pieces = new();
        DemoTab _tab;
        int _page;
        int _selected = -1;
        int _atkFilter = -1;
        string _query = "";

        public DemoTab Tab => _tab;
        public int VisibleCount => _visible.Count;
        public int Page => _page;
        public IReadOnlyList<BrowserTileItem> Tiles => _tiles;

        // tạo pool ô lưới, ghi số lượng lên tab, mở tab đầu
        public void StartClass()
        {
            _runesAndCrystals.AddRange(_catalog.runes);
            _runesAndCrystals.AddRange(_catalog.crystals);
            foreach (UiSpriteAsset u in _catalog.UiSprites)
            {
                if (!u.Texture || u.W <= 2 || u.H <= 2) continue;
                if (IsIcon(u)) _icons.Add(u);
                else _pieces.Add(u);
            }
            VtcFastPool.CreatePool(_tileItemPrefab.gameObject, PageSize, _contentTiles, keepParentOnReturn: true);
            for (int i = 0; i < _txtTabs.Length; i++) _txtTabs[i].SetText(TabTitles[i] + " <color=#9aa6c4>" + CountOf((DemoTab)i) + "</color>");
            OnClickTab(0);
        }

        // chuyển tab theo chỉ số nút
        public void OnClickTab(int tab)
        {
            _tab = (DemoTab)tab;
            for (int i = 0; i < _imgTabs.Length; i++) _imgTabs[i].color = i == tab ? TabSelected : TabNormal;
            _query = "";
            _inputSearch.SetTextWithoutNotify("");
            _page = 0;
            _atkFilter = -1;
            SetAtkButton();
            RebuildFilter();
            if (_visible.Count > 0) OnTileClicked(_visible[0]);
        }

        // lọc lại khi gõ ô tìm kiếm
        public void OnSearchChanged(string text)
        {
            _query = text.Trim();
            _page = 0;
            RebuildFilter();
        }

        // đổi bộ lọc kiểu đánh: tất cả, gần, xa
        public void OnClickAtk()
        {
            _atkFilter = _atkFilter == 1 ? -1 : _atkFilter + 1;
            SetAtkButton();
            _page = 0;
            RebuildFilter();
        }

        // về trang trước
        public void OnClickPrev()
        {
            if (_page == 0) return;
            _page--;
            ShowPage();
        }

        // sang trang sau
        public void OnClickNext()
        {
            if ((_page + 1) * PageSize >= _visible.Count) return;
            _page++;
            ShowPage();
        }

        // tính danh sách mục khớp từ khoá
        void RebuildFilter()
        {
            _visible.Clear();
            int count = CountOf(_tab);
            for (int i = 0; i < count; i++)
            {
                if (_atkFilter >= 0 && HasAtk(_tab) && AtkOf(i) != _atkFilter) continue;
                if (_query.Length == 0 || SearchText(i).IndexOf(_query, StringComparison.OrdinalIgnoreCase) >= 0) _visible.Add(i);
            }
            // melee first, then ranged, keeping the table order inside each group
            if (HasAtk(_tab)) _visible.Sort((a, b) => AtkOf(a) != AtkOf(b) ? AtkOf(a).CompareTo(AtkOf(b)) : a.CompareTo(b));
            ShowPage();
        }

        // lấy ô từ pool cho trang hiện tại
        void ShowPage()
        {
            foreach (BrowserTileItem t in _tiles) VtcFastPool.ReturnPool(t);
            _tiles.Clear();
            int start = _page * PageSize, end = Mathf.Min(start + PageSize, _visible.Count);
            Vector2 size = _tileItemPrefab.Rect.sizeDelta;
            for (int v = start; v < end; v++)
            {
                int index = _visible[v], slot = v - start;
                var tile = VtcFastPool.GetPool<BrowserTileItem>(_tileItemPrefab.gameObject, _contentTiles);
                tile.Rect.anchoredPosition = new Vector2(slot % Columns * (size.x + Gap), -(slot / Columns) * (size.y + Gap));
                tile.SetInfo(index, Icon(index), Title(index), Sub(index), PanelDetail.StarColors[Mathf.Clamp(Star(index), 0, 7)], OnTilePressed);
                tile.SetSelected(index == _selected);
                _tiles.Add(tile);
            }
            int pages = Mathf.Max(1, (_visible.Count + PageSize - 1) / PageSize);
            _txtPage.SetText("Trang {0} / {1}  ·  {2} mục", _page + 1, pages, _visible.Count);
        }

        // người dùng bấm ô: kêu tiếng bấm rồi mở chi tiết (chọn ô tự động khi đổi tab thì không kêu)
        void OnTilePressed(int index)
        {
            if (_audio) _audio.PlayClick();
            OnTileClicked(index);
        }

        // chọn một mục và mở chi tiết
        void OnTileClicked(int index)
        {
            _selected = index;
            foreach (BrowserTileItem t in _tiles) t.SetSelected(false);
            int slot = _visible.IndexOf(index) - _page * PageSize;
            if (slot >= 0 && slot < _tiles.Count) _tiles[slot].SetSelected(true);
            if (_tab == DemoTab.Heroes) _panelDetail.ShowHero(_catalog.heroes[index]);
            else if (_tab == DemoTab.Monsters) _panelDetail.ShowMonster(_catalog.monsters[index]);
            else if (_tab == DemoTab.OtherSpines) _panelDetail.ShowOtherSpine(_catalog.otherSpines[index]);
            else if (_tab == DemoTab.Equips || _tab == DemoTab.Runes || _tab == DemoTab.Items) _panelDetail.ShowItem(ItemAt(index));
            else if (_tab == DemoTab.Maps) _panelDetail.ShowMap(_catalog.maps[index]);
            else if (_tab == DemoTab.Vfx) _panelDetail.ShowEffect(_catalog.effects[index]);
            else if (_tab == DemoTab.Ui) _panelDetail.ShowLayout(_catalog.layouts[index]);
            else if (_tab == DemoTab.Icons) _panelDetail.ShowUiSprite(_icons[index]);
            else if (_tab == DemoTab.UiSprites) _panelDetail.ShowUiSprite(_pieces[index]);
            else _panelDetail.ShowAudio(_catalog.AudioAssets[index]);
        }

        // số mục của một tab
        int CountOf(DemoTab tab) => tab switch
        {
            DemoTab.Heroes => _catalog.heroes.Length,
            DemoTab.Monsters => _catalog.monsters.Length,
            DemoTab.OtherSpines => _catalog.otherSpines.Length,
            DemoTab.Equips => _catalog.equips.Length,
            DemoTab.Runes => _runesAndCrystals.Count,
            DemoTab.Items => _catalog.items.Length,
            DemoTab.Maps => _catalog.maps.Length,
            DemoTab.Vfx => _catalog.effects.Length,
            DemoTab.Ui => _catalog.layouts.Length,
            DemoTab.Icons => _icons.Count,
            DemoTab.UiSprites => _pieces.Count,
            _ => _catalog.AudioAssets.Length,
        };

        // tab có phân nhóm đánh gần / đánh xa
        static bool HasAtk(DemoTab tab) => tab == DemoTab.Heroes || tab == DemoTab.Monsters;

        // 0 đánh gần, 1 đánh xa
        int AtkOf(int i) => _tab == DemoTab.Heroes ? (_catalog.heroes[i].atkType != 0 ? 1 : 0) : _tab == DemoTab.Monsters ? (_catalog.monsters[i].atkType != 0 ? 1 : 0) : 0;

        // sprite vừa 128 px và không phải thanh dài thì xếp vào icon
        static bool IsIcon(UiSpriteAsset u) => Mathf.Max(u.W, u.H) <= IconMax && Mathf.Max(u.W, u.H) <= 2 * Mathf.Min(u.W, u.H);

        // sprite UI của tab icon hoặc tab sprite
        UiSpriteAsset SpriteAt(int i) => _tab == DemoTab.Icons ? _icons[i] : _pieces[i];

        // hiện nút lọc kiểu đánh ở tab nhân vật và quái
        void SetAtkButton()
        {
            if (_btnAtk) _btnAtk.SetActive(HasAtk(_tab));
            if (_txtAtk) _txtAtk.SetText(AtkFilterTitles[_atkFilter + 1]);
        }

        // mục item của tab vật phẩm đang mở
        ItemInfo ItemAt(int i) => _tab == DemoTab.Equips ? _catalog.equips[i] : _tab == DemoTab.Runes ? _runesAndCrystals[i] : _catalog.items[i];

        // chữ dùng để tìm kiếm
        string SearchText(int i) => _tab switch
        {
            DemoTab.Heroes => _catalog.heroes[i].name + " " + _catalog.heroes[i].id + " " + _catalog.heroes[i].anim,
            DemoTab.Monsters => string.Join(" ", _catalog.monsters[i].names) + " " + _catalog.monsters[i].anim,
            DemoTab.Equips or DemoTab.Runes or DemoTab.Items => ItemAt(i).name + " " + ItemAt(i).id,
            DemoTab.Vfx => _catalog.effects[i].id + " " + _catalog.effects[i].tex,
            DemoTab.Icons or DemoTab.UiSprites => SpriteAt(i).Path,
            _ => Title(i),
        };

        // tên hiển thị trên ô
        string Title(int i) => _tab switch
        {
            DemoTab.Heroes => _catalog.heroes[i].name,
            DemoTab.Monsters => _catalog.monsters[i].name,
            DemoTab.OtherSpines => _catalog.otherSpines[i],
            DemoTab.Equips or DemoTab.Runes or DemoTab.Items => ItemAt(i).name,
            DemoTab.Maps => "Map " + _catalog.maps[i].id,
            DemoTab.Vfx => "VFX " + _catalog.effects[i].id,
            DemoTab.Ui => _catalog.layouts[i].name,
            DemoTab.Icons or DemoTab.UiSprites => System.IO.Path.GetFileNameWithoutExtension(SpriteAt(i).Path),
            _ => System.IO.Path.GetFileNameWithoutExtension(_catalog.AudioAssets[i].Path),
        };

        // dòng phụ dưới tên
        string Sub(int i) => _tab switch
        {
            DemoTab.Heroes => AtkShort[AtkOf(i)] + " · " + _catalog.heroes[i].star + " sao",
            DemoTab.Monsters => AtkShort[AtkOf(i)] + " · Lv " + _catalog.monsters[i].lvMin + "-" + _catalog.monsters[i].lvMax,
            DemoTab.OtherSpines => "spine",
            DemoTab.Equips or DemoTab.Runes or DemoTab.Items => ItemAt(i).star + " sao",
            DemoTab.Maps => _catalog.maps[i].stages + " màn",
            DemoTab.Vfx => _catalog.effects[i].nodes + " node · " + _catalog.effects[i].life.ToString("0.#") + "s",
            DemoTab.Ui => _catalog.layouts[i].nodes + " node" + (_catalog.layouts[i].timeline != 0 ? " · anim" : ""),
            DemoTab.Icons or DemoTab.UiSprites => SpriteAt(i).W + "×" + SpriteAt(i).H + (SpriteAt(i).Uses > 0 ? " · " + SpriteAt(i).Uses + " layout" : ""),
            _ => System.IO.Path.GetDirectoryName(_catalog.AudioAssets[i].Path),
        };

        // số sao để tô màu viền ô
        int Star(int i) => _tab switch
        {
            DemoTab.Heroes => _catalog.heroes[i].star,
            DemoTab.Equips or DemoTab.Runes or DemoTab.Items => ItemAt(i).star,
            _ => 0,
        };

        // ảnh hiển thị trên ô
        Texture Icon(int i) => _tab switch
        {
            DemoTab.Heroes => _catalog.GetIcon(_catalog.heroes[i].head),
            DemoTab.Monsters => _catalog.GetIcon(_catalog.monsters[i].photo),
            DemoTab.OtherSpines => _catalog.GetSpine(_catalog.otherSpines[i])?.Texture,
            DemoTab.Equips or DemoTab.Runes or DemoTab.Items => _catalog.GetIcon(ItemAt(i).photo),
            DemoTab.Maps => _catalog.maps[i].Texture,
            DemoTab.Vfx => _catalog.GetFxTexture(_catalog.effects[i].tex),
            DemoTab.Ui => _catalog.GetUiTexture(_catalog.layouts[i].icon),
            DemoTab.Icons or DemoTab.UiSprites => SpriteAt(i).Texture,
            _ => null,
        };
    }
}
