#if UNITY_EDITOR
using IdleGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace IdleGame.Editor
{
    public static class IdleGamePetTabSetup
    {
        const string CanvasName = "IdleGameCanvas";

        [MenuItem("Idle Game/Setup Pet Tab UI")]
        public static void SetupPetTabUi()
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

            var petTab = content.Find("Tab_Pet");
            if (petTab == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Tab_Pet yok. Add Tab Navigation'ı yeniden çalıştır.", "Tamam");
                return;
            }

            var ui = petTab.GetComponent<PetTabUI>();
            if (ui == null)
                ui = Undo.AddComponent<PetTabUI>(petTab.gameObject);

            ui.BuildNow();

            var bar = root.Find("TabBar");
            if (bar != null && bar.Find("TabBtn_Pet") == null)
                IdleGameTabSetup.AddTabNavigation();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("Pet sekmesi hazır.");
        }
    }
}
#endif
