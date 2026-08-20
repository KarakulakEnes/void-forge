#if UNITY_EDITOR
using IdleGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IdleGame.Editor
{
    public static class IdleGameArmyUpgradeMultiplierSetup
    {
        const string MenuPath = "Idle Game/Add Army Upgrade Multiplier Bar";

        [MenuItem(MenuPath)]
        public static void AddUpgradeMultiplierBar()
        {
            var detail = Object.FindAnyObjectByType<ArmyClassDetailUI>(FindObjectsInactive.Include);
            if (detail == null)
            {
                EditorUtility.DisplayDialog(
                    "Idle Game",
                    "ArmyClassDetail bulunamadı.\nÖnce: Idle Game → Setup Army Tab UI",
                    "Tamam");
                return;
            }

            AutomationUIStyles.EnsureAssets();

            Undo.RegisterFullObjectHierarchyUndo(detail.gameObject, "Army Upgrade Multiplier Bar");

            if (detail.transform.Find("Window") == null)
                detail.BuildNow();

            detail.SetupUpgradeMultiplierBarInHierarchy();

            EditorUtility.SetDirty(detail.gameObject);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

            var bar = detail.transform.Find("Window/UpgradeMultiplierBar");
            if (bar != null)
            {
                Selection.activeGameObject = bar.gameObject;
                EditorGUIUtility.PingObject(bar.gameObject);
            }

            Debug.Log(
                "Geliştirme çarpanı eklendi: Window/UpgradeMultiplierBar (1x 3x 5x 10x 20x). Sahneyi kaydet (Ctrl+S).");
        }
    }
}
#endif
