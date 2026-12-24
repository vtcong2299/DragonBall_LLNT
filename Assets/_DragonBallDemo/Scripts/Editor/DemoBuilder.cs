using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine.TextCore.LowLevel;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using Vtcong.Core;
using Object = UnityEngine.Object;

namespace DragonBallDemo.Editor
{
    public static class DemoBuilder
    {
        const string Root = "Assets/_DragonBallDemo";
        const string Art = Root + "/Art";
        const string CatalogPath = Root + "/Data/DemoCatalogData.asset";
        const string MaterialPath = Root + "/Data/SpineMaterial.mat";
        const string TilePrefabPath = Root + "/Prefabs/UI/Elements/BrowserTileItem.prefab";
        const string AnimPrefabPath = Root + "/Prefabs/UI/Elements/DetailAnimItem.prefab";
        const string LayoutNodePrefabPath = Root + "/Prefabs/UI/Elements/LayoutNodeItem.prefab";
        const string EffectMaterialPath = Root + "/Data/EffectMaterial.mat";
        const string EffectShaderPath = Root + "/Shaders/DemoEffect.shader";
        const string RangeMaterialPath = Root + "/Data/RangeMaterial.mat";
        const string GameFontPath = Root + "/Data/GameFont.asset";
        const string GameFontSource = Art + "/UI/Fonts/mnjzy.ttf";
        const string GameFontOutlinePath = Root + "/Data/GameFont Outline.mat";
        const string GameFontYellowPath = Root + "/Data/GameFont Yellow Outline.mat";
        const string GameFontGoldPath = Root + "/Data/GameFont Gold Outline.mat";
        public const string ScenePath = Root + "/Scenes/Scn_DragonBallDemo.unity";
        const int LayerUI = 5;

        static readonly Color PanelColor = new(0.09f, 0.1f, 0.13f, 1f);
        static readonly Color ButtonColor = new(0.14f, 0.15f, 0.19f, 1f);
        static readonly Color Muted = new(0.6f, 0.63f, 0.68f, 1f);

        [Serializable]
        class CatalogJson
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
            public string[] fx;
            public string[] audio;
            public string[] spines;
            public string[] hd;
        }

        [Serializable]
        class SkillsJson
        {
            public HeroSkillInfo[] heroSkills;
            public SkillVisual[] ski;
            public MonsterSkillInfo[] monsterSkills;
            public EffectInfo[] effects;
            public LayoutInfo[] layouts;
            public SkillMove[] skiMoves;
            public UiSpriteInfo[] uiSprites;
        }

        // dựng toàn bộ demo: import, catalog, prefab, scene
        [MenuItem("Tools/DragonBall Demo/Build All")]
        public static void BuildAll()
        {
            ConfigureTextures();
            BuildCatalog();
            BuildMaterial();
            BuildTilePrefab();
            BuildAnimPrefab();
            BuildEffectMaterial();
            BuildLayoutNodePrefab();
            BuildRangeMaterial();
            BuildFontPresets(BuildGameFont());
            AssetDatabase.SaveAssets();
            BuildScene();
            Debug.Log("[DragonBallDemo] Build xong: " + ScenePath);
        }

        // mở scene demo
        [MenuItem("Tools/DragonBall Demo/Open Scene")]
        public static void OpenScene() => EditorSceneManager.OpenScene(ScenePath);

        // ép cài đặt import cho mọi texture trong Art
        static void ConfigureTextures()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { Art });
            int changed = 0;
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (!(AssetImporter.GetAtPath(path) is TextureImporter ti) || !DemoArtPostprocessor.Apply(ti, path)) continue;
                    ti.SaveAndReimport();
                    changed++;
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }
            Debug.Log("[DragonBallDemo] Texture: " + guids.Length + ", đổi cài đặt: " + changed);
        }

        // đọc catalog.json và gắn reference asset vào ScriptableObject
        static DemoCatalogData BuildCatalog()
        {
            var json = JsonUtility.FromJson<CatalogJson>(File.ReadAllText(Art + "/catalog.json"));
            var catalog = AssetDatabase.LoadAssetAtPath<DemoCatalogData>(CatalogPath);
            if (!catalog)
            {
                EnsureFolder(Root + "/Data");
                catalog = ScriptableObject.CreateInstance<DemoCatalogData>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }
            catalog.monsters = json.monsters;
            catalog.otherSpines = json.otherSpines;
            catalog.equips = json.equips;
            catalog.runes = json.runes;
            catalog.crystals = json.crystals;
            catalog.items = json.items;
            catalog.suits = json.suits;
            catalog.maps = json.maps;
            foreach (MapInfo m in catalog.maps) m.Texture = Load<Texture2D>(Art + "/Maps/" + m.id + ".png");

            var spines = new List<SpineAsset>();
            foreach (string id in json.spines)
                spines.Add(new SpineAsset { Id = id, Json = Load<TextAsset>(Art + "/Spine/" + id + ".json"), Atlas = Load<TextAsset>(Art + "/Spine/" + id + ".atlas.txt"), Texture = Load<Texture2D>(Art + "/Spine/" + id + ".png") });
            catalog.SpineAssets = spines.ToArray();

            var icons = new List<IconAsset>();
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Art + "/Icons" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (int.TryParse(Path.GetFileNameWithoutExtension(path), out int id)) icons.Add(new IconAsset { Id = id, Texture = Load<Texture2D>(path) });
            }
            catalog.IconAssets = icons.ToArray();

            var hd = new HashSet<string>(json.hd ?? Array.Empty<string>());
            var fx = new List<FxAsset>();
            foreach (string p in json.fx) fx.Add(new FxAsset { Path = p, Asset = Load<Texture2D>(Art + "/Fx/" + p), Scale = hd.Contains("Fx/" + p) ? 2f : 1f });
            catalog.FxAssets = fx.ToArray();
            var audio = new List<AudioAsset>();
            foreach (string p in json.audio) audio.Add(new AudioAsset { Path = p, Asset = Load<AudioClip>(Art + "/Audio/" + p) });
            catalog.AudioAssets = audio.ToArray();

            var skills = JsonUtility.FromJson<SkillsJson>(File.ReadAllText(Art + "/skills.json"));
            catalog.heroes = MergeDuplicateHeroes(json.heroes, skills.heroSkills);
            catalog.heroSkills = skills.heroSkills;
            catalog.skillVisuals = skills.ski;
            catalog.monsterSkills = skills.monsterSkills;
            catalog.skiMoves = skills.skiMoves;
            catalog.effects = skills.effects;
            foreach (EffectInfo e in catalog.effects) e.Json = Load<TextAsset>(Art + "/Effects/" + e.id + ".json");
            catalog.layouts = skills.layouts;
            foreach (LayoutInfo l in catalog.layouts)
            {
                l.Layout = Load<TextAsset>(Art + "/UI/Layouts/" + l.name + ".json");
                l.Timeline = l.timeline != 0 ? Load<TextAsset>(Art + "/UI/Timelines/" + l.name + ".json") : null;
            }
            var ui = new List<UiSpriteAsset>();
            foreach (UiSpriteInfo u in skills.uiSprites)
                ui.Add(new UiSpriteAsset { Path = u.path, Texture = Load<Texture2D>(Art + "/UI/" + (string.IsNullOrEmpty(u.file) ? "Sprites/" + u.path : u.file)), W = u.w, H = u.h, Scale = u.hd != 0 ? 2f : 1f, Uses = u.uses, Layouts = u.layouts });
            catalog.UiSprites = ui.ToArray();

            EditorUtility.SetDirty(catalog);
            int missing = 0;
            foreach (EffectInfo e in catalog.effects) if (!e.Json) missing++;
            foreach (LayoutInfo l in catalog.layouts) if (!l.Layout || (l.timeline != 0 && !l.Timeline)) missing++;
            foreach (SpineAsset s in catalog.SpineAssets) if (!s.Json || !s.Atlas || !s.Texture) missing++;
            foreach (FxAsset f in catalog.FxAssets) if (!f.Asset) missing++;
            foreach (AudioAsset a in catalog.AudioAssets) if (!a.Asset) missing++;
            foreach (UiSpriteAsset u in catalog.UiSprites) if (!u.Texture) missing++;
            Debug.Log("[DragonBallDemo] Catalog: " + catalog.heroes.Length + " nhân vật, " + catalog.SpineAssets.Length + " spine, " + catalog.IconAssets.Length + " icon, " + catalog.FxAssets.Length + " fx, " + catalog.AudioAssets.Length + " audio, " + catalog.effects.Length + " vfx, " + catalog.heroSkills.Length + " skill, " + catalog.layouts.Length + " layout, " + catalog.UiSprites.Length + " sprite UI, thiếu " + missing);
            return catalog;
        }

        // gộp nhân vật trùng (bản tân thủ, bản N sao) thành một, giữ bản nhiều skill nhất, cùng số thì giữ bản đứng trước
        static HeroInfo[] MergeDuplicateHeroes(HeroInfo[] heroes, HeroSkillInfo[] heroSkills)
        {
            var skillCount = new Dictionary<int, int>();
            foreach (HeroSkillInfo s in heroSkills) skillCount[s.hero] = skillCount.TryGetValue(s.hero, out int c) ? c + 1 : 1;
            var bestByKey = new Dictionary<string, int>();
            for (int i = 0; i < heroes.Length; i++)
            {
                string key = HeroMergeKey(heroes[i].name);
                if (!bestByKey.TryGetValue(key, out int best)) bestByKey[key] = i;
                else if (skillCount.GetValueOrDefault(heroes[i].id) > skillCount.GetValueOrDefault(heroes[best].id)) bestByKey[key] = i;
            }
            var kept = new List<HeroInfo>();
            var dropped = new List<string>();
            for (int i = 0; i < heroes.Length; i++)
            {
                if (bestByKey[HeroMergeKey(heroes[i].name)] == i) kept.Add(heroes[i]);
                else dropped.Add(heroes[i].name + " #" + heroes[i].id);
            }
            if (dropped.Count > 0) Debug.Log("[DragonBallDemo] Gộp " + dropped.Count + " nhân vật trùng: " + string.Join(", ", dropped));
            return kept.ToArray();
        }

        // khoá so trùng: tên chữ thường, bỏ tiền tố "N-Star ", Saiyan Goku tân thủ tính là Super Saiyan Goku
        static string HeroMergeKey(string name)
        {
            string key = System.Text.RegularExpressions.Regex.Replace(name.Trim().ToLowerInvariant(), @"^\d+-star\s+", "");
            return key == "saiyan goku" ? "super saiyan goku" : key;
        }

        // tạo material vẽ spine bằng shader sprite có màu đỉnh
        static Material BuildMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            if (mat) return mat;
            mat = new Material(Shader.Find("Sprites/Default")) { name = "SpineMaterial" };
            AssetDatabase.CreateAsset(mat, MaterialPath);
            return mat;
        }

        // tạo material vẽ vòng tầm đánh bằng màu đỉnh
        static Material BuildRangeMaterial()
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(RangeMaterialPath);
            if (mat) return mat;
            mat = new Material(Shader.Find("Sprites/Default")) { name = "RangeMaterial" };
            AssetDatabase.CreateAsset(mat, RangeMaterialPath);
            return mat;
        }

        // tạo font TMP động từ font gốc của game (có đủ tiếng Việt)
        static TMP_FontAsset BuildGameFont()
        {
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(GameFontPath);
            if (existing) return existing;
            var font = Load<Font>(GameFontSource);
            if (!font) throw new Exception("Thiếu font " + GameFontSource);
            TMP_FontAsset fa = TMP_FontAsset.CreateFontAsset(font, 64, 8, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
            fa.name = "GameFont";
            AssetDatabase.CreateAsset(fa, GameFontPath);
            fa.atlasTextures[0].name = "GameFont Atlas";
            AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
            fa.material.name = "GameFont Material";
            AssetDatabase.AddObjectToAsset(fa.material, fa);
            AssetDatabase.SaveAssets();
            return fa;
        }

        // tạo preset viền đen 2px của game cho font: chữ trắng, vàng (nút "Hàng Loạt", số chỉ số) và vàng cam (chỉ số tinh thể)
        static void BuildFontPresets(TMP_FontAsset fa)
        {
            BuildFontPreset(fa, GameFontOutlinePath, Color.white);
            BuildFontPreset(fa, GameFontYellowPath, new Color32(255, 255, 0, 255));
            BuildFontPreset(fa, GameFontGoldPath, new Color32(253, 218, 57, 255));
        }

        // một preset: cùng atlas với font nên hiện trong danh sách Material Preset của TMP
        static void BuildFontPreset(TMP_FontAsset fa, string path, Color face)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!mat)
            {
                mat = new Material(fa.material);
                AssetDatabase.CreateAsset(mat, path);
            }
            else mat.CopyPropertiesFromMaterial(fa.material);
            mat.name = System.IO.Path.GetFileNameWithoutExtension(path);
            mat.EnableKeyword(ShaderUtilities.Keyword_Outline);
            mat.SetColor(ShaderUtilities.ID_FaceColor, face);
            mat.SetColor(ShaderUtilities.ID_OutlineColor, Color.black);
            mat.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.3f);
            EditorUtility.SetDirty(mat);
        }

        // tạo material hiệu ứng dùng shader trộn alpha / cộng sáng theo đỉnh
        static Material BuildEffectMaterial()
        {
            var shader = Load<Shader>(EffectShaderPath);
            if (!shader) throw new Exception("Thiếu shader " + EffectShaderPath);
            var mat = AssetDatabase.LoadAssetAtPath<Material>(EffectMaterialPath);
            if (mat)
            {
                mat.shader = shader;
                return mat;
            }
            mat = new Material(shader) { name = "EffectMaterial" };
            AssetDatabase.CreateAsset(mat, EffectMaterialPath);
            return mat;
        }

        // dựng prefab node layout UI gốc
        static LayoutNodeItem BuildLayoutNodePrefab()
        {
            var root = new GameObject("LayoutNodeItem", typeof(RectTransform));
            root.layer = LayerUI;
            var rt = (RectTransform)root.transform;
            SetRect(rt, Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(100, 100));
            var img = root.AddComponent<Image>();
            img.raycastTarget = false;
            var mask = root.AddComponent<RectMask2D>();
            mask.enabled = false;
            TMP_Text txt = AddText("TxtLabel", rt, "", 20, TextAlignmentOptions.Center, Vector2.zero, Vector2.zero, Color.white);
            Stretch(txt.rectTransform);
            txt.overflowMode = TextOverflowModes.Overflow;
            var item = root.AddComponent<LayoutNodeItem>();
            SetRefs(item, ("_rect", rt), ("_img", img), ("_txtLabel", txt), ("_mask", mask));
            return SavePrefab(root, LayoutNodePrefabPath).GetComponent<LayoutNodeItem>();
        }

        // tạo một renderer mesh động con của gốc sân khấu
        static GameObject NewMeshObject(string name, Transform parent, Material mat, int sortingOrder, float scale)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.transform.localScale = new Vector3(scale, scale, 1f);
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.sortingOrder = sortingOrder;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go;
        }

        // dựng prefab ô lưới
        static BrowserTileItem BuildTilePrefab()
        {
            var root = new GameObject("BrowserTileItem", typeof(RectTransform));
            root.layer = LayerUI;
            var rt = (RectTransform)root.transform;
            SetRect(rt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, new Vector2(136, 150));
            Image bg = AddImage(root, ButtonColor, true);
            Button btn = root.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.targetGraphic = bg;

            RectTransform pic = NewRect("Pic", rt, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(124, 96));
            pic.gameObject.AddComponent<RectMask2D>();
            RectTransform icon = NewRect("IconTile", pic, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(96, 96));
            icon.gameObject.AddComponent<RawImage>().raycastTarget = false;
            AddText("TxtName", rt, "Tên", 15, TextAlignmentOptions.Center, new Vector2(0, -104), new Vector2(128, 22), Color.white);
            AddText("TxtSub", rt, "", 12, TextAlignmentOptions.Center, new Vector2(0, -125), new Vector2(128, 18), Muted);
            RectTransform star = NewRect("ImgStar", rt, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), Vector2.zero, new Vector2(0, 4));
            AddImage(star.gameObject, Color.gray, false);

            var item = root.AddComponent<BrowserTileItem>();
            SetRefs(item, ("_imgBg", bg), ("_icon", icon.GetComponent<RawImage>()), ("_imgStar", star.GetComponent<Image>()), ("_txtName", rt.Find("TxtName").GetComponent<TMP_Text>()), ("_txtSub", rt.Find("TxtSub").GetComponent<TMP_Text>()), ("_rect", rt));
            UnityEventTools.AddPersistentListener(btn.onClick, item.OnClickTile);
            return SavePrefab(root, TilePrefabPath).GetComponent<BrowserTileItem>();
        }

        // dựng prefab nút animation
        static DetailAnimItem BuildAnimPrefab()
        {
            var root = new GameObject("DetailAnimItem", typeof(RectTransform));
            root.layer = LayerUI;
            var rt = (RectTransform)root.transform;
            SetRect(rt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), Vector2.zero, new Vector2(132, 34));
            Image bg = AddImage(root, ButtonColor, true);
            Button btn = root.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.targetGraphic = bg;
            TMP_Text txt = AddText("TxtName", rt, "idle", 15, TextAlignmentOptions.Center, Vector2.zero, Vector2.zero, Color.white);
            Stretch(txt.rectTransform);
            var item = root.AddComponent<DetailAnimItem>();
            SetRefs(item, ("_imgBg", bg), ("_txtName", txt), ("_rect", rt));
            UnityEventTools.AddPersistentListener(btn.onClick, item.OnClickAnim);
            return SavePrefab(root, AnimPrefabPath).GetComponent<DetailAnimItem>();
        }

        // dựng scene demo hoàn chỉnh
        static void BuildScene()
        {
            EnsureFolder(Root + "/Scenes");
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var catalog = Load<DemoCatalogData>(CatalogPath);
            var material = Load<Material>(MaterialPath);
            var tilePrefab = Load<BrowserTileItem>(TilePrefabPath);
            var animPrefab = Load<DetailAnimItem>(AnimPrefabPath);
            var effectMaterial = Load<Material>(EffectMaterialPath);
            var nodePrefab = Load<LayoutNodeItem>(LayoutNodePrefabPath);
            var rangeMaterial = Load<Material>(RangeMaterialPath);
            var gameFont = Load<TMP_FontAsset>(GameFontPath);
            if (!catalog || !material || !tilePrefab || !animPrefab || !effectMaterial || !nodePrefab || !rangeMaterial || !gameFont) throw new Exception("Thiếu asset để dựng scene");

            var mainCam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            mainCam.tag = "MainCamera";
            mainCam.orthographic = true;
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = new Color(0.07f, 0.08f, 0.1f, 1f);
            mainCam.cullingMask = 1 << LayerUI;
            mainCam.transform.position = new Vector3(0, 0, -10);

            var previewCam = new GameObject("PreviewCamera", typeof(Camera)).GetComponent<Camera>();
            previewCam.orthographic = true;
            previewCam.orthographicSize = 4f;
            previewCam.clearFlags = CameraClearFlags.SolidColor;
            previewCam.backgroundColor = new Color(0.15f, 0.17f, 0.22f, 1f);
            previewCam.cullingMask = 1;
            previewCam.depth = -1;
            previewCam.transform.position = new Vector3(1000, 0, -10);

            var spineRoot = new GameObject("SpineRoot");
            spineRoot.transform.position = new Vector3(1000, 0, 0);
            GameObject rangeGo = NewMeshObject("RangeView", spineRoot.transform, rangeMaterial, -20, SkillStage.StageScale);
            GameObject back = NewMeshObject("EffectBack", spineRoot.transform, effectMaterial, -10, SkillStage.StageScale);
            GameObject spineGo = NewMeshObject("SpineView", spineRoot.transform, material, 0, 1f);
            GameObject targetGo = NewMeshObject("TargetView", spineRoot.transform, material, 0, 1f);
            GameObject front = NewMeshObject("EffectFront", spineRoot.transform, effectMaterial, 10, SkillStage.StageScale);
            var spineView = spineGo.AddComponent<SpineView>();
            SetRefs(spineView, ("_meshFilter", spineGo.GetComponent<MeshFilter>()), ("_meshRenderer", spineGo.GetComponent<MeshRenderer>()));
            var targetView = targetGo.AddComponent<SpineView>();
            SetRefs(targetView, ("_meshFilter", targetGo.GetComponent<MeshFilter>()), ("_meshRenderer", targetGo.GetComponent<MeshRenderer>()));
            var effectBack = back.AddComponent<EffectView>();
            SetRefs(effectBack, ("_meshFilter", back.GetComponent<MeshFilter>()), ("_meshRenderer", back.GetComponent<MeshRenderer>()), ("_baseMaterial", effectMaterial), ("_catalog", catalog));
            var effectFront = front.AddComponent<EffectView>();
            SetRefs(effectFront, ("_meshFilter", front.GetComponent<MeshFilter>()), ("_meshRenderer", front.GetComponent<MeshRenderer>()), ("_baseMaterial", effectMaterial), ("_catalog", catalog));
            var rangeView = rangeGo.AddComponent<RangeView>();
            SetRefs(rangeView, ("_meshFilter", rangeGo.GetComponent<MeshFilter>()));
            var stage = spineRoot.AddComponent<SkillStage>();
            SetRefs(stage, ("_catalog", catalog), ("_caster", spineView), ("_target", targetView), ("_front", effectFront), ("_back", effectBack), ("_range", rangeView));

            new GameObject("BehaviourManager").AddComponent<BehaviourManager>();
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var canvasGo = new GameObject("UIManager", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.layer = LayerUI;
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = mainCam;
            canvas.planeDistance = 5f;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var canvasRt = (RectTransform)canvasGo.transform;

            PanelDetail detail = BuildPanelDetail(canvasRt, catalog, spineView, stage, previewCam, animPrefab, nodePrefab, gameFont);
            PanelBrowser browser = BuildPanelBrowser(canvasRt, catalog, detail, tilePrefab);
            var ui = canvasGo.AddComponent<UIManager>();
            SetRefs(ui, ("_panelDetail", detail), ("_panelBrowser", browser));

            var audioGo = new GameObject("DemoAudio");
            var music = audioGo.AddComponent<AudioSource>();
            var sfx = audioGo.AddComponent<AudioSource>();
            music.playOnAwake = false;
            sfx.playOnAwake = false;
            var demoAudio = audioGo.AddComponent<DemoAudio>();
            Button btnMusic = AddButton("BtnMusic", (RectTransform)browser.transform, "Nhạc nền: bật", new Vector2(-16, -12), new Vector2(170, 36), Vector2.one, out _, out TMP_Text txtMusic);
            txtMusic.fontSize = 15;
            UnityEventTools.AddPersistentListener(btnMusic.onClick, demoAudio.OnClickMusic);
            SetRefs(demoAudio, ("_catalog", catalog), ("_music", music), ("_sfx", sfx), ("_txtMusic", txtMusic));
            // every button built into the scene gives the game's own click sound; tiles play it from PanelBrowser
            foreach (Button b in canvasGo.GetComponentsInChildren<Button>(true)) UnityEventTools.AddPersistentListener(b.onClick, demoAudio.PlayClick);
            SetRefs(browser, ("_audio", demoAudio));
            SetRefs(detail, ("_audio", demoAudio));

            var gc = new GameObject("GameController").AddComponent<GameController>();
            SetRefs(gc, ("_catalog", catalog), ("_spineView", spineView), ("_skillStage", stage), ("_uiManager", ui), ("_audio", demoAudio));
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
        }

        // dựng panel lưới bên trái
        static PanelBrowser BuildPanelBrowser(RectTransform canvas, DemoCatalogData catalog, PanelDetail detail, BrowserTileItem tilePrefab)
        {
            RectTransform panel = NewRect("PanelBrowser", canvas, new Vector2(0, 0), new Vector2(0, 1), new Vector2(0, 0.5f), Vector2.zero, new Vector2(1180, 0));
            AddImage(panel.gameObject, new Color(0.07f, 0.08f, 0.1f, 1f), false);
            var browser = panel.gameObject.AddComponent<PanelBrowser>();

            AddText("TxtTitle", panel, "<b>DragonBall Asset Demo</b> <size=16><color=#959ba6>trích từ bản Unity</color></size>", 24, TextAlignmentOptions.Left, new Vector2(20, -12), new Vector2(700, 36), Color.white, new Vector2(0, 1));
            // tab order follows DemoTab, wrapping to a second row when the first is full
            float[] widths = { 120, 112, 124, 118, 112, 124, 80, 104, 84, 124, 110, 120 };
            var imgTabs = new Image[widths.Length];
            var txtTabs = new TMP_Text[widths.Length];
            float x = 16, y = -54;
            for (int i = 0; i < widths.Length; i++)
            {
                if (x + widths[i] > 1166)
                {
                    x = 16;
                    y -= 42;
                }
                Button b = AddButton("BtnTab" + i, panel, "", new Vector2(x, y), new Vector2(widths[i], 36), new Vector2(0, 1), out Image img, out TMP_Text txt);
                txt.fontSize = 15;
                UnityEventTools.AddIntPersistentListener(b.onClick, browser.OnClickTab, i);
                imgTabs[i] = img;
                txtTabs[i] = txt;
                x += widths[i] + 6;
            }

            float row = y - 46;
            TMP_InputField input = BuildInput(panel, new Vector2(16, row), new Vector2(300, 38));
            UnityEventTools.AddPersistentListener(input.onValueChanged, browser.OnSearchChanged);
            Button atk = AddButton("BtnAtk", panel, "Kiểu đánh: tất cả", new Vector2(326, row), new Vector2(200, 38), new Vector2(0, 1), out _, out TMP_Text txtAtk);
            txtAtk.fontSize = 15;
            UnityEventTools.AddPersistentListener(atk.onClick, browser.OnClickAtk);
            Button prev = AddButton("BtnPrev", panel, "< Trang trước", new Vector2(620, row), new Vector2(150, 38), new Vector2(0, 1), out _, out _);
            Button next = AddButton("BtnNext", panel, "Trang sau >", new Vector2(1010, row), new Vector2(150, 38), new Vector2(0, 1), out _, out _);
            UnityEventTools.AddPersistentListener(prev.onClick, browser.OnClickPrev);
            UnityEventTools.AddPersistentListener(next.onClick, browser.OnClickNext);
            TMP_Text txtPage = AddText("TxtPage", panel, "Trang 1 / 1", 15, TextAlignmentOptions.Center, new Vector2(776, row), new Vector2(230, 38), Muted, new Vector2(0, 1));
            RectTransform content = NewRect("ContentTiles", panel, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(16, row - 52), new Vector2(1150, 900));

            SetRefs(browser, ("_catalog", catalog), ("_panelDetail", detail), ("_tileItemPrefab", tilePrefab), ("_contentTiles", content), ("_txtPage", txtPage), ("_inputSearch", input), ("_btnAtk", atk.gameObject), ("_txtAtk", txtAtk));
            SetArray(browser, "_imgTabs", imgTabs);
            SetArray(browser, "_txtTabs", txtTabs);
            return browser;
        }

        // dựng panel chi tiết bên phải
        static PanelDetail BuildPanelDetail(RectTransform canvas, DemoCatalogData catalog, SpineView spineView, SkillStage stage, Camera previewCam, DetailAnimItem animPrefab, LayoutNodeItem nodePrefab, TMP_FontAsset gameFont)
        {
            RectTransform panel = NewRect("PanelDetail", canvas, new Vector2(1, 0), new Vector2(1, 1), new Vector2(1, 0.5f), Vector2.zero, new Vector2(740, 0));
            AddImage(panel.gameObject, PanelColor, false);
            var detail = panel.gameObject.AddComponent<PanelDetail>();
            var audio = panel.gameObject.AddComponent<AudioSource>();
            audio.playOnAwake = false;
            var tl = new Vector2(0, 1);

            TMP_Text txtName = AddText("TxtName", panel, "Tên", 28, TextAlignmentOptions.Left, new Vector2(20, -14), new Vector2(700, 40), Color.white, tl);
            TMP_Text txtMeta = AddText("TxtMeta", panel, "", 15, TextAlignmentOptions.Left, new Vector2(20, -54), new Vector2(700, 24), Muted, tl);
            RectTransform frame = NewRect("PreviewFrame", panel, tl, tl, tl, new Vector2(20, -84), new Vector2(700, 440));
            AddImage(frame.gameObject, new Color(0.13f, 0.15f, 0.19f, 1f), false);
            frame.gameObject.AddComponent<RectMask2D>();
            RectTransform raw = NewRect("RawPreview", frame, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700, 440));
            var rawImg = raw.gameObject.AddComponent<RawImage>();
            rawImg.raycastTarget = false;
            RectTransform layoutGo = NewRect("LayoutView", frame, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            RectTransform layoutRoot = NewRect("ContentLayout", layoutGo, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1280, 720));
            var layoutView = layoutGo.gameObject.AddComponent<UILayoutView>();
            SetRefs(layoutView, ("_catalog", catalog), ("_frame", frame), ("_root", layoutRoot), ("_nodePrefab", nodePrefab), ("_gameFont", gameFont));

            RectTransform groupMode = NewRect("GroupMode", panel, tl, tl, tl, new Vector2(20, -534), new Vector2(260, 36));
            Button battle = AddButton("BtnModeBattle", groupMode, "Chiến đấu", Vector2.zero, new Vector2(124, 36), tl, out Image imgBattle, out _);
            Button card = AddButton("BtnModeCard", groupMode, "Thẻ bài", new Vector2(132, 0), new Vector2(124, 36), tl, out Image imgCard, out _);
            UnityEventTools.AddPersistentListener(battle.onClick, detail.OnClickModeBattle);
            UnityEventTools.AddPersistentListener(card.onClick, detail.OnClickModeCard);

            RectTransform groupSpeed = NewRect("GroupSpeed", panel, tl, tl, tl, new Vector2(300, -534), new Vector2(420, 36));
            TMP_Text txtSpeed = AddText("TxtSpeed", groupSpeed, "Tốc độ 1.0x", 15, TextAlignmentOptions.Left, Vector2.zero, new Vector2(110, 36), Muted, tl);
            Slider slider = BuildSlider(groupSpeed, new Vector2(112, -8), new Vector2(150, 20));
            Button range = AddButton("BtnRange", groupSpeed, "Tầm đánh: bật", new Vector2(272, 0), new Vector2(148, 36), tl, out Image imgRange, out TMP_Text txtRange);
            txtRange.fontSize = 15;
            UnityEventTools.AddPersistentListener(range.onClick, detail.OnClickRange);
            UnityEventTools.AddPersistentListener(slider.onValueChanged, detail.OnSpeedChanged);

            Button play = AddButton("BtnPlay", panel, "Phát", new Vector2(20, -534), new Vector2(200, 36), tl, out _, out TMP_Text txtPlay);
            UnityEventTools.AddPersistentListener(play.onClick, detail.OnClickPlay);

            RectTransform anims = NewRect("ContentAnims", panel, tl, tl, tl, new Vector2(20, -580), new Vector2(700, 120));
            ScrollRect scroll = BuildScroll(panel, new Vector2(20, -712), new Vector2(700, 350), out TMP_Text txtInfo);

            SetRefs(detail, ("_catalog", catalog), ("_spineView", spineView), ("_stage", stage), ("_layoutView", layoutView), ("_scrollInfo", (RectTransform)scroll.transform), ("_previewCamera", previewCam), ("_previewFrame", frame), ("_rawPreview", rawImg), ("_txtName", txtName), ("_txtMeta", txtMeta), ("_txtInfo", txtInfo), ("_contentInfo", scroll.content),
                ("_contentAnims", anims), ("_animItemPrefab", animPrefab), ("_groupMode", groupMode.gameObject), ("_imgModeBattle", imgBattle), ("_imgModeCard", imgCard), ("_groupSpeed", groupSpeed.gameObject), ("_sliderSpeed", slider), ("_txtSpeed", txtSpeed),
                ("_btnPlay", play.gameObject), ("_txtPlay", txtPlay), ("_audioSource", audio), ("_imgRange", imgRange), ("_txtRange", txtRange));
            return detail;
        }

        // tạo ô tìm kiếm TMP
        static TMP_InputField BuildInput(RectTransform parent, Vector2 pos, Vector2 size)
        {
            GameObject go = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources { inputField = Builtin("UI/Skin/InputFieldBackground.psd") });
            go.name = "InputSearch";
            go.transform.SetParent(parent, false);
            SetLayer(go);
            SetRect((RectTransform)go.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), pos, size);
            go.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 1f);
            var input = go.GetComponent<TMP_InputField>();
            input.textComponent.color = Color.white;
            input.textComponent.fontSize = 17;
            var placeholder = (TMP_Text)input.placeholder;
            placeholder.text = "Tìm theo tên hoặc ID...";
            placeholder.fontSize = 17;
            return input;
        }

        // tạo thanh trượt tốc độ
        static Slider BuildSlider(RectTransform parent, Vector2 pos, Vector2 size)
        {
            GameObject go = DefaultControls.CreateSlider(new DefaultControls.Resources { standard = Builtin("UI/Skin/UISprite.psd"), background = Builtin("UI/Skin/Background.psd"), knob = Builtin("UI/Skin/Knob.psd") });
            go.name = "SliderSpeed";
            go.transform.SetParent(parent, false);
            SetLayer(go);
            SetRect((RectTransform)go.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), pos, size);
            var slider = go.GetComponent<Slider>();
            slider.minValue = 0.1f;
            slider.maxValue = 2f;
            slider.value = 1f;
            return slider;
        }

        // tạo vùng cuộn chứa khối thông tin
        static ScrollRect BuildScroll(RectTransform parent, Vector2 pos, Vector2 size, out TMP_Text txt)
        {
            RectTransform rt = NewRect("ScrollInfo", parent, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), pos, size);
            AddImage(rt.gameObject, new Color(0, 0, 0, 0.01f), true);
            var scroll = rt.gameObject.AddComponent<ScrollRect>();
            RectTransform viewport = NewRect("Viewport", rt, Vector2.zero, Vector2.one, new Vector2(0, 1), Vector2.zero, Vector2.zero);
            viewport.gameObject.AddComponent<RectMask2D>();
            txt = AddText("TxtInfo", viewport, "", 17, TextAlignmentOptions.TopLeft, Vector2.zero, new Vector2(0, 100), new Color(0.85f, 0.86f, 0.88f, 1f), new Vector2(0, 1));
            RectTransform content = txt.rectTransform;
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0, 1);
            content.sizeDelta = new Vector2(-10, 100);
            txt.textWrappingMode = TextWrappingModes.Normal;
            txt.overflowMode = TextOverflowModes.Overflow;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 30f;
            return scroll;
        }

        // tạo nút có nền và chữ
        static Button AddButton(string name, RectTransform parent, string label, Vector2 pos, Vector2 size, Vector2 anchor, out Image img, out TMP_Text txt)
        {
            RectTransform rt = NewRect(name, parent, anchor, anchor, anchor, pos, size);
            img = AddImage(rt.gameObject, ButtonColor, true);
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            txt = AddText("Txt" + name.Replace("Btn", ""), rt, label, 16, TextAlignmentOptions.Center, Vector2.zero, Vector2.zero, Color.white);
            Stretch(txt.rectTransform);
            return btn;
        }

        // tạo chữ TMP
        static TMP_Text AddText(string name, RectTransform parent, string text, float size, TextAlignmentOptions align, Vector2 pos, Vector2 box, Color color, Vector2? anchor = null)
        {
            Vector2 a = anchor ?? new Vector2(0.5f, 1);
            RectTransform rt = NewRect(name, parent, a, a, a, pos, box);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = TMP_Settings.defaultFontAsset;
            t.text = text;
            t.fontSize = size;
            t.alignment = align;
            t.color = color;
            t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Ellipsis;
            return t;
        }

        // gắn Image dùng sprite UI mặc định
        static Image AddImage(GameObject go, Color color, bool raycast)
        {
            var img = go.AddComponent<Image>();
            img.sprite = Builtin("UI/Skin/UISprite.psd");
            img.type = Image.Type.Sliced;
            img.color = color;
            img.raycastTarget = raycast;
            return img;
        }

        // tạo RectTransform con trên layer UI
        static RectTransform NewRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = LayerUI };
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            SetRect(rt, anchorMin, anchorMax, pivot, pos, size);
            return rt;
        }

        // đặt anchor, pivot, vị trí, kích thước
        static void SetRect(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        // kéo giãn hết cha
        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.zero;
        }

        // đặt layer UI cho cả cây object
        static void SetLayer(GameObject go)
        {
            foreach (Transform t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = LayerUI;
        }

        // gán các field SerializeField theo tên
        static void SetRefs(Object target, params (string field, Object value)[] refs)
        {
            var so = new SerializedObject(target);
            foreach ((string field, Object value) in refs)
            {
                SerializedProperty p = so.FindProperty(field);
                if (p == null) throw new Exception(target.GetType().Name + " thiếu field " + field);
                if (!value) throw new Exception(target.GetType().Name + "." + field + " bị null");
                p.objectReferenceValue = value;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // gán mảng reference theo tên field
        static void SetArray(Object target, string field, Object[] values)
        {
            var so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(field);
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // lưu prefab rồi huỷ object tạm
        static GameObject SavePrefab(GameObject root, string path)
        {
            EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        // tạo folder lồng nhau nếu chưa có
        static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }

        // nạp asset theo đường dẫn
        static T Load<T>(string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path);

        // lấy sprite UI có sẵn của Unity
        static Sprite Builtin(string path) => AssetDatabase.GetBuiltinExtraResource<Sprite>(path);
    }
}
