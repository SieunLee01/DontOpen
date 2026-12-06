using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DontOpen.EditorTools
{
    /// <summary>Menu: Do Not Open > Setup Game Scene. Creates Assets/Scenes/Game.unity and puts it first in the build.</summary>
    public static class DontOpenSetup
    {
        const string ScenePath = "Assets/Scenes/Game.unity";
        const string ArtSetPath = "Assets/Art/ArtSet.asset";
        static readonly string[] SpriteFolders = { "Player", "Ghosts", "Room", "UI", "Items" };

        [MenuItem("Do Not Open/Setup Game Scene")]
        public static void SetupScene()
        {
            var artSet = EnsureArtSet();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.9f;
            cam.transform.position = new Vector3(0, 0, -10);
            camGo.AddComponent<AudioListener>();

            var gm = new GameObject("GameManager").AddComponent<GameManager>();
            gm.artSet = artSet;

            EditorSceneManager.SaveScene(scene, ScenePath);

            var scenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("[DontOpen] Game scene ready: " + ScenePath);
        }

        /// <summary>
        /// 스크립트가 컴파일될 때마다 확인: ArtSet 이 없으면 만들고,
        /// 열려 있는 씬의 GameManager 칸이 비어 있으면 자동으로 연결한다.
        /// </summary>
        [InitializeOnLoadMethod]
        static void AutoWire()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                var set = EnsureArtSet();
                foreach (var gm in Object.FindObjectsByType<GameManager>(FindObjectsInactive.Include))
                {
                    if (gm.artSet != null) continue;
                    var scene = gm.gameObject.scene;
                    bool hadOtherChanges = scene.isDirty;
                    Undo.RecordObject(gm, "Assign ArtSet");
                    gm.artSet = set;
                    EditorUtility.SetDirty(gm);
                    EditorSceneManager.MarkSceneDirty(scene);
                    // 사용자가 작업 중인 다른 변경이 없을 때만 자동 저장 (있으면 Ctrl+S 는 사용자 몫)
                    if (!hadOtherChanges) EditorSceneManager.SaveScene(scene);
                    Debug.Log("[DontOpen] GameManager 에 ArtSet 을 연결했습니다: " + ArtSetPath);
                }
            };
        }

        /// <summary>Assets/Art 폴더 구조와 ArtSet 에셋을 만든다 (이미 있으면 그대로 둔다).</summary>
        static ArtSet EnsureArtSet()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Art")) AssetDatabase.CreateFolder("Assets", "Art");
            if (!AssetDatabase.IsValidFolder("Assets/Art/Sprites")) AssetDatabase.CreateFolder("Assets/Art", "Sprites");
            foreach (var f in SpriteFolders)
                if (!AssetDatabase.IsValidFolder("Assets/Art/Sprites/" + f)) AssetDatabase.CreateFolder("Assets/Art/Sprites", f);

            var set = AssetDatabase.LoadAssetAtPath<ArtSet>(ArtSetPath);
            if (set == null)
            {
                set = ScriptableObject.CreateInstance<ArtSet>();
                AssetDatabase.CreateAsset(set, ArtSetPath);
            }
            return set;
        }
    }

    /// <summary>
    /// Assets/Art/Sprites 안에 새 그림을 넣으면 게임용 스프라이트 설정을 자동으로 맞춰준다.
    /// (처음 들어올 때만 적용 — 이후 인스펙터에서 바꾼 설정은 그대로 유지된다)
    /// </summary>
    public class ArtSpriteImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/Sprites/") || !assetImporter.importSettingsMissing) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.textureCompression = TextureImporterCompression.CompressedHQ;
            var settings = new TextureImporterSettings();
            ti.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect; // 크기 자동 맞춤(Sliced)에 필요
            ti.SetTextureSettings(settings);
        }
    }
}
