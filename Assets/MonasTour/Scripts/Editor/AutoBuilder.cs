using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public class AutoBuilder
{
    static AutoBuilder()
    {
        EditorApplication.delayCall += AutoBuild;
    }

    static void AutoBuild()
    {
        if (SessionState.GetBool("MonasTour_AutoBuilt", false)) return;
        SessionState.SetBool("MonasTour_AutoBuilt", true);

        string scenePath = "Assets/MonasTour/Scenes/MonasTour.unity";

        if (System.IO.File.Exists(scenePath))
        {
            EditorSceneManager.OpenScene(scenePath);
            Debug.Log("MonasTour scene loaded. Press Play!");
            return;
        }

        Debug.Log("Building MonasTour scene for the first time...");
        SceneBuilder.BuildCompleteScene();

        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), scenePath);
        Debug.Log("MonasTour scene saved to " + scenePath);

        EditorSceneManager.OpenScene(scenePath);

        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        bool found = false;
        for (int i = 0; i < scenes.Length; i++)
        {
            if (scenes[i].path == scenePath)
            {
                found = true;
                break;
            }
        }
        if (!found)
        {
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(scenes);
            list.Insert(0, new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
