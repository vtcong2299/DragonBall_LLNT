using System.Collections;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace DragonBallDemo.Tests
{
    public class DemoPlayModeTests
    {
        const string ScenePath = "Assets/_DragonBallDemo/Scenes/Scn_DragonBallDemo.unity";
        const string CatalogPath = "Assets/_DragonBallDemo/Data/DemoCatalogData.asset";
        static string ShotDir => Path.Combine(Application.dataPath, "..", "Logs", "DragonBallDemoShots");

        // mọi bộ spine đọc được và dựng được mesh ở mọi animation
        [Test]
        public void AllSpinesBuildEveryAnimation()
        {
#if UNITY_EDITOR
            var catalog = UnityEditor.AssetDatabase.LoadAssetAtPath<DemoCatalogData>(CatalogPath);
            Assert.IsNotNull(catalog);
            var failures = new List<string>();
            var verts = new List<Vector3>();
            var uvs = new List<Vector2>();
            var colors = new List<Color32>();
            var tris = new List<int>();
            int anims = 0;
            foreach (SpineAsset asset in catalog.SpineAssets)
            {
                try
                {
                    var data = new SpineSkeletonData(asset.Json.text, new SpineAtlas(asset.Atlas.text));
                    var sk = new SpineSkeleton(data);
                    int maxVerts = 0;
                    foreach (SpineAnimation a in data.Animations)
                    {
                        anims++;
                        for (int s = 0; s <= 4; s++)
                        {
                            sk.Apply(a, a.Duration * s / 4f);
                            sk.UpdateWorldTransform();
                            sk.BuildMesh(verts, uvs, colors, tris);
                            maxVerts = Mathf.Max(maxVerts, verts.Count);
                            foreach (Vector3 v in verts) if (float.IsNaN(v.x) || float.IsNaN(v.y)) throw new System.Exception("NaN ở " + a.Name);
                            foreach (int t in tris) if (t >= verts.Count) throw new System.Exception("index tam giác vượt ở " + a.Name);
                        }
                    }
                    if (maxVerts == 0) failures.Add(asset.Id + ": không có đỉnh nào");
                }
                catch (System.Exception e)
                {
                    failures.Add(asset.Id + ": " + e.Message);
                }
            }
            Debug.Log("[DragonBallDemoTest] spine " + catalog.SpineAssets.Length + ", animation " + anims + ", lỗi " + failures.Count);
            Assert.IsEmpty(failures, string.Join("\n", failures));
#endif
        }

        class CatalogResources : IEffectResources
        {
            readonly DemoCatalogData _c;

            // bọc catalog làm nguồn texture cho hiệu ứng
            public CatalogResources(DemoCatalogData c) => _c = c;

            // texture theo tên
            public Texture GetTexture(string name) => _c.GetFxTexture(name);

            // hệ số HD của texture
            public float TextureScale(Texture tex) => _c.TextureScale(tex);

            // spine theo id
            public SpineAsset GetSpine(string id) => _c.GetSpine(id);
        }

        // mọi VFX đọc được, chạy hết thời lượng không lỗi và đa số có hình
        [Test]
        public void AllEffectsSimulate()
        {
#if UNITY_EDITOR
            var catalog = UnityEditor.AssetDatabase.LoadAssetAtPath<DemoCatalogData>(CatalogPath);
            catalog.BuildLookup();
            var res = new CatalogResources(catalog);
            var builder = new EffectMeshBuilder();
            var failures = new List<string>();
            int drawn = 0;
            foreach (EffectInfo info in catalog.effects)
            {
                try
                {
                    EffectDef def = EffectDef.Parse(info.Json.text);
                    var inst = new EffectInstance(def, 1);
                    int maxVerts = 0;
                    for (float t = 0; t <= def.life + 0.05f; t += 1f / 30f)
                    {
                        builder.Clear();
                        inst.Update(t, builder, res);
                        maxVerts = Mathf.Max(maxVerts, builder.VertexCount);
                        foreach (Vector3 v in builder.Verts) if (float.IsNaN(v.x) || float.IsNaN(v.y)) throw new System.Exception("NaN lúc " + t);
                    }
                    if (maxVerts > 0) drawn++;
                }
                catch (System.Exception e)
                {
                    failures.Add(info.id + ": " + e.Message);
                }
            }
            Debug.Log("[DragonBallDemoTest] vfx " + catalog.effects.Length + ", có hình " + drawn + ", lỗi " + failures.Count);
            Assert.IsEmpty(failures, string.Join("\n", failures));
            Assert.Greater(drawn, catalog.effects.Length * 9 / 10);
#endif
        }

        // mọi skill trỏ tới VFX có thật, trừ vài id game gốc cũng thiếu
        [Test]
        public void SkillVisualsReferenceEffects()
        {
#if UNITY_EDITOR
            var catalog = UnityEditor.AssetDatabase.LoadAssetAtPath<DemoCatalogData>(CatalogPath);
            catalog.BuildLookup();
            var missing = new HashSet<int>();
            int refs = 0;
            foreach (SkillVisual v in catalog.skillVisuals)
            {
                var all = new List<SkillFxRef>(v.cast);
                all.AddRange(v.hit);
                all.AddRange(v.screen);
                foreach (SkillBullet b in v.bullets) all.AddRange(b.effects);
                foreach (SkillFxRef r in all)
                {
                    refs++;
                    if (catalog.GetEffect(r.eff) == null) missing.Add(r.eff);
                }
            }
            int heroMissing = 0;
            foreach (HeroSkillInfo s in catalog.heroSkills) if (catalog.GetSkillVisual(s.ski) == null) heroMissing++;
            Debug.Log("[DragonBallDemoTest] tham chiếu vfx " + refs + ", id thiếu " + missing.Count + " (" + string.Join(",", missing) + "), skill nhân vật không có hình " + heroMissing);
            Assert.LessOrEqual(missing.Count, 14);
            Assert.AreEqual(0, heroMissing);
#endif
        }

        // mở scene, duyệt từng tab, bấm thử và chụp ảnh
        [UnityTest]
        public IEnumerator SceneBrowsesEveryTab()
        {
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            yield return null;
            var gc = Object.FindAnyObjectByType<GameController>();
            Assert.IsNotNull(gc);
            PanelBrowser browser = gc.UIManager.PanelBrowser;
            PanelDetail detail = gc.UIManager.PanelDetail;
            Directory.CreateDirectory(ShotDir);
            for (int tab = 0; tab < 12; tab++)
            {
                browser.OnClickTab(tab);
                yield return null;
                Assert.Greater(browser.VisibleCount, 0, "tab " + tab + " trống");
                Assert.AreEqual(Mathf.Min(PanelBrowser.PageSize, browser.VisibleCount), browser.Tiles.Count, "tab " + tab + " sai số ô");
                if (browser.Tiles.Count > 1) browser.Tiles[1].OnClickTile();
                for (int f = 0; f < 10; f++) yield return null;
                if (tab <= 2)
                {
                    Assert.Greater(detail.AnimItems.Count, 0, "tab " + tab + " không có animation");
                    detail.AnimItems[detail.AnimItems.Count - 1].OnClickAnim();
                    for (int f = 0; f < 20; f++) yield return null;
                    Assert.Greater(detail.SpineView.VertexCount, 0, "tab " + tab + " spine không có đỉnh");
                }
                if (tab == 7)
                {
                    int vfx = 0;
                    for (int f = 0; f < 90 && vfx == 0; f++)
                    {
                        yield return null;
                        vfx = detail.Stage.EffectVertices;
                    }
                    Assert.Greater(vfx, 0, "tab VFX không vẽ gì");
                    yield return new WaitForSeconds(0.4f);
                }
                if (tab == 8)
                {
                    Assert.Greater(detail.LayoutView.NodeCount, 0, "tab UI không dựng node nào");
                }
                if (tab >= 10) Assert.IsNotNull(detail.PreviewImage.texture, "tab " + tab + " không hiện sprite");
                Capture(gc, detail, "tab" + tab + ".png");
            }
            browser.OnClickTab(8);
            browser.OnSearchChanged("beibao");
            yield return null;
            browser.Tiles[0].OnClickTile();
            yield return null;
            Capture(gc, detail, "ui_beibao.png");

            browser.OnClickTab(0);
            yield return null;
            int skills = 0;
            int maxFx = 0;
            foreach (DetailAnimItem item in detail.AnimItems) if (item.IsSkill) skills++;
            Assert.Greater(skills, 0, "nhân vật không có nút skill");
            for (int s = 0; s < skills; s++)
            {
                detail.AnimItems[s].OnClickAnim();
                for (int shot = 0; shot < 3; shot++)
                {
                    yield return new WaitForSeconds(0.3f);
                    maxFx = Mathf.Max(maxFx, detail.Stage.EffectVertices);
                    Capture(gc, detail, "skill" + s + "_" + shot + ".png");
                }
            }
            Assert.Greater(maxFx, 0, "skill không vẽ VFX nào");

            // đánh thường của Young Goku: tầm 18 tính từ mép thân, phải dừng đúng khoảng hở đó rồi trúng
            browser.OnClickTab(0);
            yield return null;
            browser.Tiles[0].OnClickTile();
            yield return null;
            detail.AnimItems[0].OnClickAnim();
            for (int f = 0; f < 600 && detail.Stage.LastHit < 0; f++) yield return null;
            Debug.Log("[DragonBallDemoTest] khoảng hở lúc ra chiêu " + detail.Stage.LastCastGap + ", trúng " + detail.Stage.LastHit);
            Assert.AreEqual(18f, detail.Stage.LastCastGap, 2f, "đánh thường dừng sai tầm");
            Assert.AreEqual(1, detail.Stage.LastHit, "đánh thường không trúng");
            Capture(gc, detail, "range_basic.png");
            browser.OnClickTab(0);
            browser.OnSearchChanged("Vegeta");
            Assert.Greater(browser.VisibleCount, 0);
            browser.OnClickTab(0);
            browser.OnClickNext();
            Assert.AreEqual(1, browser.Page);
            yield return null;
            browser.Tiles[0].OnClickTile();
            detail.OnClickModeCard();
            for (int f = 0; f < 20; f++) yield return null;
            Assert.Greater(detail.SpineView.VertexCount, 0, "spine thẻ bài không có đỉnh");
            Capture(gc, detail, "hero_card.png");
#else
            yield break;
#endif
        }

        // render camera preview và camera chính ra file png
        static void Capture(GameController gc, PanelDetail detail, string file)
        {
            Camera main = Camera.main;
            Camera preview = null;
            foreach (Camera c in Object.FindObjectsByType<Camera>()) if (c != main) preview = c;
            if (preview) RenderTo(preview, detail.PreviewTexture);
            var rt = new RenderTexture(1920, 1080, 24);
            RenderTo(main, rt);
            RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            tex.Apply();
            RenderTexture.active = null;
            File.WriteAllBytes(Path.Combine(ShotDir, file), tex.EncodeToPNG());
            Object.Destroy(tex);
            rt.Release();
        }

        // yêu cầu pipeline render một camera vào render texture
        static void RenderTo(Camera cam, RenderTexture target)
        {
            var request = new RenderPipeline.StandardRequest { destination = target };
            if (RenderPipeline.SupportsRenderRequest(cam, request))
            {
                RenderPipeline.SubmitRenderRequest(cam, request);
                return;
            }
            RenderTexture old = cam.targetTexture;
            cam.targetTexture = target;
            cam.Render();
            cam.targetTexture = old;
        }
    }
}
