using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class StreetBossProjectSetup
{
    [MenuItem("STREET BOSS/Generate Starter Scene")]
    public static void GenerateStarterScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Simple placeholder test ground and lighting; replace with real art assets later.
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Temporary_Test_Ground";
        ground.transform.localScale = new Vector3(8f, 1f, 8f);

        var car = GameObject.CreatePrimitive(PrimitiveType.Cube);
        car.name = "Temporary_Car_Blockout";
        car.transform.position = new Vector3(0f, 0.8f, 0f);
        car.transform.localScale = new Vector3(1.8f, 0.7f, 3.6f);

        var camera = Camera.main;
        if (camera != null)
        {
            camera.transform.position = new Vector3(0f, 5f, -8f);
            camera.transform.rotation = Quaternion.Euler(20f, 0f, 0f);
        }

        string folder = "Assets/Scenes";
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        EditorSceneManager.SaveScene(scene, folder + "/StreetBoss_Prototype.unity");

        var buildScenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/StreetBoss_Prototype.unity", true)
        };
        EditorBuildSettings.scenes = buildScenes;
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("STREET BOSS starter scene created. Replace placeholder objects with proper vehicle and environment assets.");
    }
}
