using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// One-click scene builder: Tools > Escape the Obstacle Valley > Build Game Scene
/// </summary>
public static class SceneSetup
{
    const string ScenePath = "Assets/Scenes/EscapeTheObstacleValley.unity";

    [MenuItem("Tools/Escape the Obstacle Valley/Build Game Scene")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Player
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0f, 1.2f, 2f);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>()); // CharacterController replaces it
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2f; cc.radius = 0.5f; cc.center = Vector3.zero;
        player.AddComponent<PlayerController>();

        // Camera
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
        }
        cam.transform.position = new Vector3(0f, 6.2f, -6f);
        CameraFollow follow = cam.gameObject.AddComponent<CameraFollow>();
        follow.target = player.transform;

        // Level generator + game manager
        new GameObject("LevelGenerator").AddComponent<LevelGenerator>();
        new GameObject("GameManager").AddComponent<GameManager>();

        // Save scene + add to build settings
        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Escape the Obstacle Valley",
            "Scene created and saved.\n\nPress the Play button to start the game!", "OK");
    }
}
