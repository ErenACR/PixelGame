using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class AddSpaceBackgroundToScenes
{
    [MenuItem("Tools/Add Space Background To All Level Scenes")]
    public static void Execute()
    {
        string[] scenes = new string[]
        {
            "Assets/Scenes/Level1.unity",
            "Assets/Scenes/Level2.unity",
            "Assets/Scenes/Level3.unity",
            "Assets/Scenes/SampleScene.unity"
        };

        foreach (string scenePath in scenes)
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            // Check if SpaceBackground already exists
            SpaceBackground existing = Object.FindFirstObjectByType<SpaceBackground>();
            if (existing != null)
            {
                Debug.Log($"SpaceBackground already exists in {scenePath}, skipping.");
                continue;
            }

            // Create SpaceBackground object
            GameObject bgObj = new GameObject("SpaceBackground");
            bgObj.AddComponent<SpaceBackground>();

            // Set camera background to black for space feel
            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.backgroundColor = new Color(0.02f, 0.02f, 0.05f, 1f); // Very dark blue-black
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"Added SpaceBackground to {scenePath}");
        }

        // Reopen Level1
        EditorSceneManager.OpenScene("Assets/Scenes/Level1.unity", OpenSceneMode.Single);
        Debug.Log("Done! All scenes updated with SpaceBackground.");
    }
}
