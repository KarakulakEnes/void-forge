#if UNITY_EDITOR
using System.IO;
using IdleGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IdleGame.Editor
{
    public static class IdleGameUpgradeRowPrefabSetup
    {
        public const string PrefabAssetPath = "Assets/Prefabs/UI/UpgradeRow.prefab";
        public const string ResourcesPrefabPath = "Assets/Resources/UI/UpgradeRow.prefab";

        [MenuItem("Idle Game/Create Or Update Upgrade Row Prefab")]
        public static void CreateOrUpdatePrefab()
        {
            AutomationUIStyles.EnsureAssets();

            var prototype = UpgradeRowUiFactory.CreatePrototype();
            prototype.name = UpgradeRowUiFactory.RootName;

            var entry = prototype.GetComponent<UpgradeRowEntry>();
            entry.WireReferences();

            EnsureDirectory(PrefabAssetPath);
            EnsureDirectory(ResourcesPrefabPath);

            var prefab = SavePrefab(prototype, PrefabAssetPath);
            if (AssetDatabase.LoadAssetAtPath<GameObject>(ResourcesPrefabPath) != null)
                AssetDatabase.DeleteAsset(ResourcesPrefabPath);
            AssetDatabase.CopyAsset(PrefabAssetPath, ResourcesPrefabPath);

            Object.DestroyImmediate(prototype);

            var wired = WireAllPanelsInScene(prefab);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

            Debug.Log(
                $"UpgradeRow prefab güncellendi: {PrefabAssetPath}\n" +
                $"Resources yedeği: {ResourcesPrefabPath}\n" +
                $"Sahnedeki panel sayısı: {wired}. Prefab'ı açıp görseli düzenleyebilirsin.");
        }

        public static UpgradeRowEntry EnsurePrefabExists()
        {
            var existing = AssetDatabase.LoadAssetAtPath<UpgradeRowEntry>(PrefabAssetPath);
            if (existing != null)
                return existing;

            CreateOrUpdatePrefab();
            return AssetDatabase.LoadAssetAtPath<UpgradeRowEntry>(PrefabAssetPath);
        }

        public static void AssignRowPrefabToPanel(UpgradePanelUI panel)
        {
            if (panel == null)
                return;

            var prefab = AssetDatabase.LoadAssetAtPath<UpgradeRowEntry>(PrefabAssetPath);
            if (prefab == null)
                prefab = EnsurePrefabExists();
            if (prefab == null)
                return;

            var so = new SerializedObject(panel);
            so.FindProperty("rowPrefab").objectReferenceValue = prefab;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(panel);
        }

        static UpgradeRowEntry SavePrefab(GameObject source, string path)
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
                return PrefabUtility.SaveAsPrefabAsset(source, path).GetComponent<UpgradeRowEntry>();

            return PrefabUtility.SaveAsPrefabAsset(source, path).GetComponent<UpgradeRowEntry>();
        }

        static int WireAllPanelsInScene(UpgradeRowEntry prefab)
        {
            var count = 0;
            var panels = Object.FindObjectsByType<UpgradePanelUI>(FindObjectsInactive.Include);
            foreach (var panel in panels)
            {
                var so = new SerializedObject(panel);
                so.FindProperty("rowPrefab").objectReferenceValue = prefab;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(panel);
                count++;
            }

            return count;
        }

        static void EnsureDirectory(string assetPath)
        {
            var dir = Path.GetDirectoryName(assetPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
        }
    }
}
#endif
