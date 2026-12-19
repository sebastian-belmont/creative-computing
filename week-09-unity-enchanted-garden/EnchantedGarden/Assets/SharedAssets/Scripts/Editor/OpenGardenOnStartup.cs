using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

internal sealed class OpenGardenOnStartup : AssetPostprocessor
{
    private const string GardenScenePath = "Assets/Scenes/Garden/GardenScene.unity";
    private const string StartupChecked = "EnchantedGarden.StartupChecked";

    private static void OnPostprocessAllAssets(
        string[] importedAssets, string[] deletedAssets, string[] movedAssets,
        string[] movedFromAssetPaths, bool didDomainReload)
    {
        if (didDomainReload && !Application.isBatchMode && !SessionState.GetBool(StartupChecked, false))
            EditorApplication.delayCall += OpenGardenIfNeeded;
    }

    private static void OpenGardenIfNeeded()
    {
        SessionState.SetBool(StartupChecked, true);
        if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.sceneCount != 1)
            return;

        var current = SceneManager.GetActiveScene();
        if (!current.IsValid() || !current.isLoaded || current.isDirty || !string.IsNullOrEmpty(current.path))
            return;

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(GardenScenePath) != null)
            EditorSceneManager.OpenScene(GardenScenePath, OpenSceneMode.Single);
    }
}
