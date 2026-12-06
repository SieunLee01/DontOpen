using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace DontOpen.EditorTools
{
    /// <summary>
    /// 프로젝트 준비 도구.
    ///  - 코드로 그린 임시 그림을 Assets/Art/Sprites 에 PNG 로 저장
    ///  - 그 그림을 쓰는 프리팹을 Assets/Prefabs 에 생성
    ///  - GameAssets 에 프리팹을 연결하고, 씬의 GameManager 에 GameAssets 를 연결
    /// 이미 있는 PNG·프리팹은 절대 덮어쓰지 않는다 (직접 수정한 내용 보호).
    /// 스크립트가 컴파일될 때 빠진 것이 있으면 자동으로 실행된다.
    /// </summary>
    public static class DontOpenSetup
    {
        const string ScenePath = "Assets/Scenes/Game.unity";
        const string SpriteDir = "Assets/Art/Sprites";
        const string PrefabDir = "Assets/Prefabs";
        const string AssetsPath = PrefabDir + "/GameAssets.asset";

        // ---------------------------------------------------------------- menus

        [MenuItem("Do Not Open/Create Missing Prefabs & Art")]
        public static void BuildMissingMenu()
        {
            var a = BuildAll();
            WireOpenScenes(a);
            Selection.activeObject = a;
            EditorGUIUtility.PingObject(a);
        }

        [MenuItem("Do Not Open/Recreate Game Scene")]
        public static void SetupScene()
        {
            var assets = BuildAll();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.9f;
            cam.transform.position = new Vector3(0, 0, -10);
            camGo.AddComponent<AudioListener>();

            var gm = new GameObject("GameManager").AddComponent<GameManager>();
            gm.assets = assets;

            EditorSceneManager.SaveScene(scene, ScenePath);

            var scenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("[DontOpen] Game scene ready: " + ScenePath);
        }

        /// <summary>컴파일될 때마다: 빠진 프리팹·그림이 있으면 만들고, 열린 씬의 GameManager 에 연결.</summary>
        [InitializeOnLoadMethod]
        static void AutoWire()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                var existing = AssetDatabase.LoadAssetAtPath<GameAssets>(AssetsPath);
                var a = IsComplete(existing) ? existing : BuildAll();
                WireOpenScenes(a);
            };
        }

        static void WireOpenScenes(GameAssets a)
        {
            foreach (var gm in Object.FindObjectsByType<GameManager>(FindObjectsInactive.Include))
            {
                if (gm.assets != null) continue;
                var scene = gm.gameObject.scene;
                bool hadOtherChanges = scene.isDirty;
                Undo.RecordObject(gm, "Assign GameAssets");
                gm.assets = a;
                EditorUtility.SetDirty(gm);
                EditorSceneManager.MarkSceneDirty(scene);
                if (!hadOtherChanges) EditorSceneManager.SaveScene(scene); // 다른 작업 중이면 저장은 사용자 몫
                Debug.Log("[DontOpen] GameManager 에 GameAssets 를 연결했습니다: " + AssetsPath);
            }
        }

        static bool IsComplete(GameAssets a) =>
            a != null && a.player && a.talisman && a.enemyBullet && a.wisp && a.mulgwisin && a.cheonyeo && a.dalgyal &&
            a.dokkaebiBoss && a.jar && a.itemPickup && a.healPickup && a.exitPortal && a.floor && a.soul && a.soulEmpty &&
            a.itemIcons != null && a.itemIcons.Length >= Items.All.Count && a.itemIcons.Take(Items.All.Count).All(s => s != null);

        // ---------------------------------------------------------------- build

        static GameAssets BuildAll()
        {
            EnsureFolder(SpriteDir);
            foreach (var f in new[] { "Player", "Ghosts", "Room", "UI", "Items" }) EnsureFolder($"{SpriteDir}/{f}");
            EnsureFolder(PrefabDir);
            EnsureFolder(PrefabDir + "/Ghosts");

            // 1) 임시 그림 → PNG (고해상도로)
            Art.Resolution = 4;
            Art.ClearCache();
            Sprite sPlayer = Png("Player/player", Art.Player);
            Sprite sTalisman = Png("Player/talisman", Art.Talisman);
            Sprite sWisp = Png("Ghosts/wisp", Art.Wisp);
            Sprite sMul = Png("Ghosts/mulgwisin", Art.Mulgwisin);
            Sprite sCheonyeo = Png("Ghosts/cheonyeo", Art.Cheonyeo);
            Sprite sDalgyal = Png("Ghosts/dalgyal", Art.Dalgyal);
            Sprite sBoss = Png("Ghosts/dokkaebi_boss", Art.Dokkaebi);
            Sprite sBullet = Png("Ghosts/enemy_bullet", Art.Bullet);
            Sprite sJar = Png("Room/jar", Art.Jar);
            Sprite sPedestal = Png("Room/pedestal", Art.Pedestal);
            Sprite sPortal = Png("Room/exit_portal", Art.Portal);
            Sprite sFloor = Png("Room/floor", Art.Floor(15, 9, new Color(0.22f, 0.17f, 0.16f), 0), FilterMode.Point);
            Sprite sSoul = Png("UI/soul", Art.Soul);
            Sprite sSoulEmpty = Png("UI/soul_empty", Art.SoulEmpty);
            var icons = Items.All.Select(it => Png($"Items/item_{it.id}", Art.ItemIcon(it.id, it.color))).ToArray();
            Art.Resolution = 1;
            Art.ClearCache();

            // 2) 물리 재질
            var bouncy = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(PrefabDir + "/Bouncy.physicsMaterial2D");
            if (bouncy == null)
            {
                bouncy = new PhysicsMaterial2D("Bouncy") { bounciness = 1f, friction = 0f };
                AssetDatabase.CreateAsset(bouncy, PrefabDir + "/Bouncy.physicsMaterial2D");
            }

            // 3) 프리팹 (없을 때만 생성)
            var player = Prefab<Player>("Player", () =>
            {
                var go = Body(MakeSprite("Player", sPlayer, 10, 0.9f), 0f, 1f);
                go.AddComponent<CircleCollider2D>().radius = 0.38f;
                go.AddComponent<Player>();
                Light(go.transform, "Lantern", new Color(1f, 0.82f, 0.6f), 7.5f, 1.3f);
                return go;
            });
            var talisman = Prefab<Projectile>("Talisman", () => Shot("Talisman", sTalisman, true, new Color(1f, 0.85f, 0.3f)));
            var bullet = Prefab<Projectile>("EnemyBullet", () => Shot("EnemyBullet", sBullet, false, new Color(0.9f, 0.1f, 0.3f)));

            var wisp = Ghost<Wisp>("Wisp", sWisp, 0.8f, 6, 0.35f, go => Light(go.transform, "Glow", new Color(0.3f, 0.6f, 1f), 2.2f, 1f));
            var mul = Ghost<Mulgwisin>("Mulgwisin", sMul, 1.0f, 11, 0.4f);
            var cheonyeo = Ghost<Cheonyeo>("Cheonyeo", sCheonyeo, 1.1f, 9, 0.35f);
            var dalgyal = Ghost<Dalgyal>("Dalgyal", sDalgyal, 0.9f, 13, 0.4f, go =>
            {
                go.GetComponent<Rigidbody2D>().linearDamping = 0f;
                go.GetComponent<CircleCollider2D>().sharedMaterial = bouncy;
            });
            var boss = Ghost<DokkaebiBoss>("DokkaebiBoss", sBoss, 2.6f, 160, 0.42f, go =>
            {
                go.GetComponent<Rigidbody2D>().mass = 20f;
                Light(go.transform, "Glow", new Color(1f, 0.3f, 0.2f), 4f, 0.9f);
            });

            var jar = Prefab<Transform>("Jar", () =>
            {
                var go = MakeSprite("Jar", sJar, 8, 1f);
                go.AddComponent<CircleCollider2D>().radius = 0.4f;
                go.AddComponent<Solid>();
                return go;
            });
            var itemPickup = Prefab<ItemPickup>("ItemPickup", () =>
            {
                var go = MakeSprite("ItemPickup", sPedestal, 1, 1.2f);
                var col = go.AddComponent<CircleCollider2D>();
                col.isTrigger = true; col.radius = 0.5f;
                var p = go.AddComponent<ItemPickup>();
                var icon = MakeSprite("Icon", icons[0], 5, 0.6f);
                icon.transform.SetParent(go.transform, false);
                icon.transform.localPosition = new Vector3(0, 0.3f, 0);
                icon.AddComponent<Bob>();
                p.icon = icon.GetComponent<SpriteRenderer>();
                p.glow = Light(icon.transform, "Glow", Color.white, 2.5f, 0.8f);
                return go;
            });
            var heal = Prefab<HealPickup>("HealPickup", () =>
            {
                var go = MakeSprite("HealPickup", sSoul, 5, 0.6f);
                go.AddComponent<Bob>();
                var col = go.AddComponent<CircleCollider2D>();
                col.isTrigger = true; col.radius = 0.5f;
                go.AddComponent<HealPickup>();
                Light(go.transform, "Glow", new Color(1f, 0.6f, 0.25f), 2f, 0.9f);
                return go;
            });
            var portal = Prefab<ExitPortal>("ExitPortal", () =>
            {
                var go = MakeSprite("ExitPortal", sPortal, 1, 2.2f);
                var bob = go.AddComponent<Bob>();
                bob.spin = -60f; bob.amp = 0f;
                var col = go.AddComponent<CircleCollider2D>();
                col.isTrigger = true; col.radius = 0.3f;
                go.AddComponent<ExitPortal>();
                Light(go.transform, "Glow", new Color(0.6f, 0.3f, 1f), 3.5f, 1.2f);
                return go;
            });

            // 4) GameAssets: 비어 있는 칸만 채운다 (사용자가 바꿔 넣은 연결은 유지)
            var a = AssetDatabase.LoadAssetAtPath<GameAssets>(AssetsPath);
            if (a == null)
            {
                a = ScriptableObject.CreateInstance<GameAssets>();
                AssetDatabase.CreateAsset(a, AssetsPath);
            }
            if (!a.player) a.player = player;
            if (!a.talisman) a.talisman = talisman;
            if (!a.enemyBullet) a.enemyBullet = bullet;
            if (!a.wisp) a.wisp = wisp;
            if (!a.mulgwisin) a.mulgwisin = mul;
            if (!a.cheonyeo) a.cheonyeo = cheonyeo;
            if (!a.dalgyal) a.dalgyal = dalgyal;
            if (!a.dokkaebiBoss) a.dokkaebiBoss = boss;
            if (!a.jar) a.jar = jar.gameObject;
            if (!a.itemPickup) a.itemPickup = itemPickup;
            if (!a.healPickup) a.healPickup = heal;
            if (!a.exitPortal) a.exitPortal = portal;
            if (!a.floor) a.floor = sFloor;
            if (!a.soul) a.soul = sSoul;
            if (!a.soulEmpty) a.soulEmpty = sSoulEmpty;
            if (a.itemIcons == null || a.itemIcons.Length < icons.Length) Array.Resize(ref a.itemIcons, icons.Length);
            for (int i = 0; i < icons.Length; i++) if (!a.itemIcons[i]) a.itemIcons[i] = icons[i];
            EditorUtility.SetDirty(a);
            AssetDatabase.SaveAssets();
            Debug.Log("[DontOpen] 프리팹·그림 준비 완료: " + AssetsPath);
            return a;
        }

        // ---------------------------------------------------------------- helpers

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        /// <summary>임시 그림을 PNG 로 저장 (이미 있으면 그대로 두고 불러오기만).</summary>
        static Sprite Png(string relPath, Sprite generated, FilterMode filter = FilterMode.Bilinear)
        {
            string path = $"{SpriteDir}/{relPath}.png";
            if (!File.Exists(path))
            {
                File.WriteAllBytes(path, generated.texture.EncodeToPNG());
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
                var ti = (TextureImporter)AssetImporter.GetAtPath(path);
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.spritePixelsPerUnit = generated.pixelsPerUnit; // 임시 그림은 항상 1칸 크기 (바닥은 15x9칸)
                ti.filterMode = filter;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                var st = new TextureImporterSettings();
                ti.ReadTextureSettings(st);
                st.spriteMeshType = SpriteMeshType.FullRect;
                ti.SetTextureSettings(st);
                ti.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static T Prefab<T>(string relPath, Func<GameObject> build) where T : Component
        {
            string path = $"{PrefabDir}/{relPath}.prefab";
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null) return existing.GetComponent<T>();
            var go = build();
            var saved = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return saved.GetComponent<T>();
        }

        static T Ghost<T>(string name, Sprite sprite, float scale, float hp, float radius, Action<GameObject> extra = null) where T : Enemy
        {
            return Prefab<T>("Ghosts/" + name, () =>
            {
                var go = Body(MakeSprite(name, sprite, 9, scale), 4f, 1f);
                go.AddComponent<CircleCollider2D>().radius = radius;
                go.AddComponent<T>().maxHp = hp;
                extra?.Invoke(go);
                return go;
            });
        }

        static GameObject Shot(string name, Sprite sprite, bool rotate, Color pop)
        {
            var go = Body(MakeSprite(name, sprite, 20, 1f), 0f, 1f);
            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true; col.radius = 0.35f;
            var p = go.AddComponent<Projectile>();
            p.rotateToDirection = rotate;
            p.popColor = pop;
            return go;
        }

        static GameObject MakeSprite(string name, Sprite sprite, int order, float scale)
        {
            var go = new GameObject(name);
            go.transform.localScale = Vector3.one * scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = order;
            return go;
        }

        static GameObject Body(GameObject go, float damping, float mass)
        {
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.freezeRotation = true;
            rb.linearDamping = damping;
            rb.mass = mass;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            return go;
        }

        static Light2D Light(Transform parent, string name, Color c, float radius, float intensity)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var l = go.AddComponent<Light2D>();
            l.lightType = Light2D.LightType.Point;
            l.color = c;
            l.intensity = intensity;
            l.pointLightOuterRadius = radius;
            l.pointLightInnerRadius = radius * 0.15f;
            l.falloffIntensity = 0.6f;
            return l;
        }
    }

    /// <summary>
    /// Assets/Art/Sprites 에 새 그림을 넣으면 게임용 스프라이트 설정을 자동으로 맞춘다.
    /// 기준: 256px = 게임 속 1칸. (처음 들어올 때만 적용 — 이후 인스펙터에서 바꾼 설정은 유지)
    /// </summary>
    public class ArtSpriteImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/Sprites/") || !assetImporter.importSettingsMissing) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 256;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.textureCompression = TextureImporterCompression.CompressedHQ;
            var settings = new TextureImporterSettings();
            ti.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            ti.SetTextureSettings(settings);
        }
    }
}
