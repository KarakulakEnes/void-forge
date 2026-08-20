#if UNITY_EDITOR
using IdleGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.Editor
{
    public static class IdleGameRewardedAdSetup
    {
        const string CanvasName = "IdleGameCanvas";

        [MenuItem("Idle Game/Setup Rewarded Ad Button")]
        public static void SetupRewardedAdButton()
        {
            var canvas = GameObject.Find(CanvasName);
            if (canvas == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Önce IdleGameCanvas olmalı.", "Tamam");
                return;
            }

            var root = canvas.transform.Find("Root") ?? canvas.transform;
            RemoveLegacyEconomyPanel(root);

            RewardedAdPopupUI panelUi;
            var panelRoot = root.Find("RewardedAdPanel");
            if (panelRoot == null)
            {
                var panelGo = new GameObject("RewardedAdPanel", typeof(RectTransform));
                panelGo.transform.SetParent(root, false);
                panelGo.transform.SetAsLastSibling();
                Undo.RegisterCreatedObjectUndo(panelGo, "Rewarded Ad Panel");
                panelRoot = panelGo.transform;
            }

            panelUi = panelRoot.GetComponent<RewardedAdPopupUI>();
            if (panelUi == null)
                panelUi = Undo.AddComponent<RewardedAdPopupUI>(panelRoot.gameObject);

            panelUi.BuildNow();

            if (root.Find("AdRewardButton") == null)
                CreateOpenButton(root, panelUi);
            else
                WireOpenButton(root.Find("AdRewardButton"), panelUi);

            IdleGameRebirthSetup.RepositionTopBarButtons(root);
            IdleGameTabSetup.RefreshEconomyOnlyUi(root);

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("Reklam butonu sol üste eklendi; tıklayınca popup açılır.");
        }

        static void RemoveLegacyEconomyPanel(Transform root)
        {
            var economy = root.Find("TabContentArea/Tab_Economy");
            if (economy == null)
                return;

            var legacy = economy.Find("RewardedAdPanel");
            if (legacy != null)
                Undo.DestroyObjectImmediate(legacy.gameObject);

        }

        static void CreateOpenButton(Transform parent, RewardedAdPopupUI panelUi)
        {
            AutomationUIStyles.EnsureAssets();

            var btnGo = new GameObject("AdRewardButton", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(parent, false);
            Undo.RegisterCreatedObjectUndo(btnGo, "Ad Reward Button");

            AutomationUIStyles.SetupImage(btnGo.GetComponent<Image>(), new Color(0.2f, 0.38f, 0.28f, 1f));
            AutomationUIStyles.SetupButton(btnGo, new Color(0.2f, 0.38f, 0.28f, 1f), new Color(0.26f, 0.48f, 0.34f, 1f));

            var label = AutomationUIStyles.CreateText(btnGo.transform, "Icon", 28, TextAnchor.MiddleCenter, AutomationUIStyles.Gold, FontStyle.Bold);
            AutomationUIStyles.Stretch(label.GetComponent<RectTransform>());
            label.text = "▶";

            var open = btnGo.AddComponent<RewardedAdOpenButton>();
            WireOpenButton(btnGo.transform, panelUi, open);
        }

        static void WireOpenButton(Transform buttonTransform, RewardedAdPopupUI panelUi, RewardedAdOpenButton open = null)
        {
            if (buttonTransform == null || panelUi == null)
                return;

            if (open == null)
                open = buttonTransform.GetComponent<RewardedAdOpenButton>();

            if (open == null)
                open = buttonTransform.gameObject.AddComponent<RewardedAdOpenButton>();

            var so = new SerializedObject(open);
            so.FindProperty("panel").objectReferenceValue = panelUi;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif
