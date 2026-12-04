using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Vlitz.Config;
using VlitzExample.Backend;

namespace VlitzExample.EditorTools
{
    /// <summary>
    /// One-shot project scaffolding: creates the Vlitz config asset and a Bootstrap scene wired to
    /// <see cref="VlitzBoot"/>. Safe to re-run; existing assets are reused.
    /// </summary>
    public static class VlitzExampleSetup
    {
        private const string ConfigPath = "Assets/Vlitz/VlitzConfig.asset";
        private const string ScenePath = "Assets/Scenes/Bootstrap.unity";

        [MenuItem("Vlitz/Set Up Example Project")]
        public static void SetUp()
        {
            Directory.CreateDirectory("Assets/Vlitz");
            Directory.CreateDirectory("Assets/Scenes");
            AssetDatabase.Refresh();

            var config = AssetDatabase.LoadAssetAtPath<Object>(ConfigPath) as VlitzConfig;
            if (config == null)
            {
                // The SDK's defaults are the right ones: the hosted gateway, and the platform and version
                // detected at run time. A clientPlatform written here is an override, and the editor's
                // platform (OSXEditor) on an Android build filters out every store product. The
                // environment id is the one value to set, with the SDK's "Save to VlitzConfig"
                // (vlitz.docs.getting-started, section 1).
                config = ScriptableObject.CreateInstance<VlitzConfig>();
                AssetDatabase.CreateAsset(config, ConfigPath);
                AssetDatabase.SaveAssets();
                AssetDatabase.ImportAsset(ConfigPath, ImportAssetOptions.ForceSynchronousImport);
                config = AssetDatabase.LoadAssetAtPath<Object>(ConfigPath) as VlitzConfig;
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var go = new GameObject("VlitzBoot");
            var boot = go.AddComponent<VlitzBoot>();

            // Re-resolve from the AssetDatabase: the handle obtained before the scene switch can be
            // stale in batch mode, which silently serializes a null reference.
            config = AssetDatabase.LoadAssetAtPath<Object>(ConfigPath) as VlitzConfig;
            var so = new SerializedObject(boot);
            so.FindProperty("config").objectReferenceValue = config;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(boot);
            EditorSceneManager.MarkSceneDirty(scene);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            AssetDatabase.SaveAssets();
            Debug.Log($"[Vlitz] Example project set up: {ConfigPath}, {ScenePath}");
            if (string.IsNullOrWhiteSpace(config.environmentId))
                Debug.LogWarning($"[Vlitz] {ConfigPath} names no environmentId, so the gateway uses its default environment. "
                    + "Sign in with Vlitz > Account, select the environment in the Vlitz toolbar dropdown, and click Save to VlitzConfig.");
        }
    }
}
