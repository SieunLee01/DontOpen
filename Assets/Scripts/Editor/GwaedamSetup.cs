using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Gwaedam.EditorTools
{
    /// <summary>Menu: Gwaedam > Setup Game Scene. Creates Assets/Scenes/Game.unity and puts it first in the build.</summary>
    public static class GwaedamSetup
    {
        const string ScenePath = "Assets/Scenes/Game.unity";

        [MenuItem("Gwaedam/Setup Game Scene")]
        public static void SetupScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.9f;
            cam.transform.position = new Vector3(0, 0, -10);
            camGo.AddComponent<AudioListener>();

            new GameObject("GameManager").AddComponent<GameManager>();

            EditorSceneManager.SaveScene(scene, ScenePath);

            var scenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
            Debug.Log("[Gwaedam] Game scene ready: " + ScenePath);
        }
    }
}
