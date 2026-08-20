#if UNITY_EDITOR
using IdleGame.Core;
using IdleGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.Editor
{
    public static class IdleGameUpgradeSetup
    {
        const string CanvasName = "IdleGameCanvas";

        [MenuItem("Idle Game/Add Upgrades UI To Scene")]
        public static void AddUpgradesUI()
        {
            var canvas = GameObject.Find(CanvasName);
            if (canvas == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Önce IdleGameCanvas olmalı.", "Tamam");
                return;
            }

            var root = canvas.transform.Find("Root") ?? canvas.transform;

            IdleGameAutomationSetup.EnsureSaveSystems();
            EnsureUpgradeManager(canvas);

            UpgradePanelUI panelUi = null;
            var existingPanel = root.Find("UpgradePanel");
            if (existingPanel == null)
                panelUi = CreatePanel(root);
            else
            {
                existingPanel.gameObject.SetActive(true);
                panelUi = existingPanel.GetComponent<UpgradePanelUI>();
                if (panelUi == null)
                    panelUi = existingPanel.gameObject.AddComponent<UpgradePanelUI>();
            }

            if (root.Find("UpgradeButton") == null)
                CreateUpgradeButton(root, panelUi);
            else
                WireOpenButton(root.Find("UpgradeButton"), panelUi);

            IdleGameUpgradeRowPrefabSetup.EnsurePrefabExists();
            IdleGameUpgradeRowPrefabSetup.AssignRowPrefabToPanel(panelUi);

            IdleGameRebirthSetup.RepositionTopBarButtons(root);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("Geliştirme UI hazır. Sağ üstte ★ butonuna bas.");
        }

        static void EnsureUpgradeManager(GameObject canvas)
        {
            if (Object.FindAnyObjectByType<IdleUpgradeManager>() != null)
                return;

            var go = new GameObject("IdleUpgradeManager");
            go.transform.SetParent(canvas.transform, false);
            go.AddComponent<IdleUpgradeManager>();
            Undo.RegisterCreatedObjectUndo(go, "Create Upgrade Manager");
        }

        static void CreateUpgradeButton(Transform parent, UpgradePanelUI panelUi)
        {
            AutomationUIStyles.EnsureAssets();

            var btnGo = new GameObject("UpgradeButton", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(parent, false);
            Undo.RegisterCreatedObjectUndo(btnGo, "Upgrade Button");

            IdleGameRebirthSetup.RepositionTopBarButtons(parent);
            AutomationUIStyles.SetupImage(btnGo.GetComponent<Image>(), new Color(0.22f, 0.34f, 0.28f, 1f));
            AutomationUIStyles.SetupButton(btnGo, new Color(0.22f, 0.34f, 0.28f, 1f), new Color(0.28f, 0.42f, 0.34f, 1f));

            var label = AutomationUIStyles.CreateText(btnGo.transform, "Icon", 30, TextAnchor.MiddleCenter, AutomationUIStyles.Gold, FontStyle.Bold);
            AutomationUIStyles.Stretch(label.GetComponent<RectTransform>());
            label.text = "★";

            var open = btnGo.AddComponent<UpgradeOpenButton>();
            WireOpenButton(btnGo.transform, panelUi, open);
        }

        static void WireOpenButton(Transform buttonTransform, UpgradePanelUI panelUi, UpgradeOpenButton open = null)
        {
            if (buttonTransform == null || panelUi == null)
                return;

            if (open == null)
                open = buttonTransform.GetComponent<UpgradeOpenButton>();

            if (open == null)
                open = buttonTransform.gameObject.AddComponent<UpgradeOpenButton>();

            var openSo = new SerializedObject(open);
            openSo.FindProperty("panel").objectReferenceValue = panelUi;
            openSo.ApplyModifiedPropertiesWithoutUndo();
        }

        static UpgradePanelUI CreatePanel(Transform parent)
        {
            AutomationUIStyles.EnsureAssets();

            var panelRoot = new GameObject("UpgradePanel", typeof(RectTransform), typeof(Image));
            panelRoot.transform.SetParent(parent, false);
            Undo.RegisterCreatedObjectUndo(panelRoot, "Upgrade Panel");
            AutomationUIStyles.Stretch(panelRoot.GetComponent<RectTransform>());
            AutomationUIStyles.SetupImage(panelRoot.GetComponent<Image>(), AutomationUIStyles.Overlay);

            var window = new GameObject("Window", typeof(RectTransform), typeof(Image));
            window.transform.SetParent(panelRoot.transform, false);
            var windowRect = window.GetComponent<RectTransform>();
            windowRect.anchorMin = new Vector2(0.5f, 0.5f);
            windowRect.anchorMax = new Vector2(0.5f, 0.5f);
            windowRect.sizeDelta = new Vector2(680, 860);
            AutomationUIStyles.SetupImage(window.GetComponent<Image>(), AutomationUIStyles.WindowBg);

            var header = new GameObject("Header", typeof(RectTransform), typeof(Image));
            header.transform.SetParent(window.transform, false);
            var headerRect = header.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0, 1);
            headerRect.anchorMax = new Vector2(1, 1);
            headerRect.pivot = new Vector2(0.5f, 1);
            headerRect.sizeDelta = new Vector2(0, 96);
            AutomationUIStyles.SetupImage(header.GetComponent<Image>(), AutomationUIStyles.HeaderBg);

            var title = AutomationUIStyles.CreateText(header.transform, "Title", 34, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.45f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.offsetMin = new Vector2(20, 0);
            titleRect.offsetMax = new Vector2(-60, -12);
            title.text = "Geliştirmeler";

            var subtitle = AutomationUIStyles.CreateText(header.transform, "Subtitle", 20, TextAnchor.MiddleLeft, AutomationUIStyles.Subtitle);
            var subRect = subtitle.GetComponent<RectTransform>();
            subRect.anchorMin = new Vector2(0, 0);
            subRect.anchorMax = new Vector2(1, 0.42f);
            subRect.offsetMin = new Vector2(20, 10);
            subRect.offsetMax = new Vector2(-60, 0);
            subtitle.text = "Kalıcı kazanç ve seviye bonus güçlendirmeleri";

            var closeGo = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(header.transform, false);
            var closeRect = closeGo.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(1, 1);
            closeRect.anchorMax = new Vector2(1, 1);
            closeRect.pivot = new Vector2(1, 1);
            closeRect.sizeDelta = new Vector2(44, 44);
            closeRect.anchoredPosition = new Vector2(-10, -10);
            AutomationUIStyles.SetupImage(closeGo.GetComponent<Image>(), AutomationUIStyles.CloseBtn);
            AutomationUIStyles.SetupButton(closeGo, AutomationUIStyles.CloseBtn, new Color(0.55f, 0.22f, 0.24f));
            var closeLabel = AutomationUIStyles.CreateText(closeGo.transform, "X", 26, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(closeLabel.GetComponent<RectTransform>());
            closeLabel.text = "×";

            var contentRect = PanelListScroll.CreateScrollArea(window.transform);

            var panelUi = panelRoot.AddComponent<UpgradePanelUI>();
            var so = new SerializedObject(panelUi);
            so.FindProperty("panelRoot").objectReferenceValue = panelRoot;
            so.FindProperty("rowListParent").objectReferenceValue = contentRect;
            so.FindProperty("closeButton").objectReferenceValue = closeGo.GetComponent<Button>();
            so.ApplyModifiedPropertiesWithoutUndo();

            IdleGameUpgradeRowPrefabSetup.AssignRowPrefabToPanel(panelUi);

            panelRoot.SetActive(false);
            return panelUi;
        }
    }
}
#endif
