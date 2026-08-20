#if UNITY_EDITOR
using IdleGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IdleGame.Editor
{
    public static class IdleGameSpecialBossTabSetup
    {
        const string CanvasName = "IdleGameCanvas";

        [MenuItem("Idle Game/Setup Special Boss Tab UI")]
        public static void SetupSpecialBossTabUi()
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
                IdleGameTabSetup.AddTabNavigation();
                content = root.Find("TabContentArea");
            }

            if (content == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "TabContentArea bulunamadı.", "Tamam");
                return;
            }

            var tab = content.Find("Tab_SpecialBoss");
            if (tab == null)
            {
                IdleGameTabSetup.AddTabNavigation();
                tab = content.Find("Tab_SpecialBoss");
            }

            if (tab == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Tab_SpecialBoss oluşturulamadı.", "Tamam");
                return;
            }

            var ui = tab.GetComponent<SpecialBossTabUI>();
            if (ui == null)
                ui = Undo.AddComponent<SpecialBossTabUI>(tab.gameObject);

            ui.BuildNow();

            var bar = root.Find("TabBar");
            if (bar != null && bar.Find("TabBtn_SpecialBoss") == null)
                IdleGameTabSetup.AddTabNavigation();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("Özel Boss sekmesi hazır.");
        }
    }
}
#endif
