#if UNITY_EDITOR
using IdleGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IdleGame.Editor
{
    public static class IdleGameBattleTabSetup
    {
        const string CanvasName = "IdleGameCanvas";

        [MenuItem("Idle Game/Setup Battle Tab UI")]
        public static void SetupBattleTabUi()
        {
            var canvas = GameObject.Find(CanvasName);
            if (canvas == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Önce IdleGameCanvas olmalı.", "Tamam");
                return;
            }

            var root = canvas.transform.Find("Root") ?? canvas.transform;
            var content = root.Find("TabContentArea");
            if (content == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Önce Idle Game/Add Tab Navigation çalıştır.", "Tamam");
                return;
            }

            var battleTab = content.Find("Tab_Battle");
            if (battleTab == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Tab_Battle bulunamadı.", "Tamam");
                return;
            }

            ClearPlaceholder(battleTab);

            var battleUi = battleTab.GetComponent<BattleTabUI>();
            if (battleUi == null)
                battleUi = Undo.AddComponent<BattleTabUI>(battleTab.gameObject);

            battleUi.BuildNow();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("Savaş sekmesi hazır.");
        }

        static void ClearPlaceholder(Transform battleTab)
        {
            for (var i = battleTab.childCount - 1; i >= 0; i--)
            {
                var child = battleTab.GetChild(i);
                if (child.name == "Placeholder")
                    Undo.DestroyObjectImmediate(child.gameObject);
            }
        }
    }
}
#endif
