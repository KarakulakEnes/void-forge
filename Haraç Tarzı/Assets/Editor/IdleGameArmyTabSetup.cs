#if UNITY_EDITOR
using IdleGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IdleGame.Editor
{
    public static class IdleGameArmyTabSetup
    {
        const string CanvasName = "IdleGameCanvas";

        [MenuItem("Idle Game/Setup Army Tab UI")]
        public static void SetupArmyTab()
        {
            var canvas = GameObject.Find(CanvasName);
            if (canvas == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Önce IdleGameCanvas olmalı.", "Tamam");
                return;
            }

            var root = canvas.transform.Find("Root") ?? canvas.transform;
            var contentArea = root.Find("TabContentArea");
            if (contentArea == null)
            {
                EditorUtility.DisplayDialog(
                    "Idle Game",
                    "Önce sekme navigasyonu eklenmeli:\nIdle Game → Add Tab Navigation",
                    "Tamam");
                return;
            }

            var armyPanel = contentArea.Find("Tab_Army");
            if (armyPanel == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Tab_Army bulunamadı.", "Tamam");
                return;
            }

            AutomationUIStyles.EnsureAssets();

            var placeholder = armyPanel.Find("Placeholder");
            if (placeholder != null)
                Undo.DestroyObjectImmediate(placeholder.gameObject);

            var armyUi = armyPanel.GetComponent<ArmyTabUI>();
            if (armyUi == null)
                armyUi = Undo.AddComponent<ArmyTabUI>(armyPanel.gameObject);

            if (Object.FindAnyObjectByType<Army.ArmyRosterManager>() == null)
            {
                var rosterGo = new GameObject("ArmyRosterManager");
                rosterGo.AddComponent<Army.ArmyRosterManager>();
                Undo.RegisterCreatedObjectUndo(rosterGo, "Army Roster Manager");
            }

            armyUi.BuildNow();

            var detail = armyPanel.GetComponentInChildren<ArmyClassDetailUI>(true);
            if (detail == null)
            {
                var detailGo = new GameObject("ArmyClassDetail", typeof(RectTransform));
                detailGo.transform.SetParent(armyPanel, false);
                detailGo.transform.SetAsLastSibling();
                var rect = detailGo.GetComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                detail = Undo.AddComponent<ArmyClassDetailUI>(detailGo);
            }

            detail.BuildNow();
            detail.SetupUpgradeMultiplierBarInHierarchy();

            EditorUtility.SetDirty(armyPanel.gameObject);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("Ordu sekmesi: eksik UI eklendi. Mevcut yerleşim korundu.");
        }
    }
}
#endif
