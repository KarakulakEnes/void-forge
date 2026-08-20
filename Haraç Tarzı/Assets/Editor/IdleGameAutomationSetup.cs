using IdleGame.Core;
using IdleGame.Game;
using IdleGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.Editor
{
    public static class IdleGameAutomationSetup
    {
        const string CanvasName = "IdleGameCanvas";

        [MenuItem("Idle Game/Add Automation UI To Scene")]
        [MenuItem("Idle Game/Upgrade Automation Panel Design")]
        public static void AddAutomationUI()
        {
            var canvas = GameObject.Find(CanvasName);
            if (canvas == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Önce IdleGameCanvas olmalı.", "Tamam");
                return;
            }

            var root = canvas.transform.Find("Root");
            if (root == null)
                root = canvas.transform;

            EnsureManager(canvas);
            EnsureSaveSystems();

            if (root.Find("AutomationButton") == null)
                CreateOpenButton(root);

            var existingPanel = root.Find("AutomationPanel");
            if (existingPanel == null)
                CreatePanel(root);
            else
                existingPanel.gameObject.SetActive(false);

            EnsureOfflinePopup(root);
            IdleGameRebirthSetup.RepositionTopBarButtons(root);

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("Otomasyon UI hazır. Play'de ⚙ butonuna bas.");
        }

        static void EnsureManager(GameObject canvas)
        {
            if (Object.FindAnyObjectByType<IdleAutomationManager>() != null)
                return;

            var go = new GameObject("IdleAutomationManager");
            go.transform.SetParent(canvas.transform, false);
            go.AddComponent<IdleAutomationManager>();
            Undo.RegisterCreatedObjectUndo(go, "Create Automation Manager");
        }

        public static void EnsureSaveSystems()
        {
            if (Object.FindAnyObjectByType<IdleGameSaveManager>() == null)
            {
                var saveGo = new GameObject("IdleGameSaveManager");
                saveGo.AddComponent<IdleGameSaveManager>();
                Undo.RegisterCreatedObjectUndo(saveGo, "Create Save Manager");
            }

            if (Object.FindAnyObjectByType<IdleGameBootstrap>() == null)
            {
                var bootstrapGo = new GameObject("IdleGameBootstrap");
                bootstrapGo.AddComponent<IdleGameBootstrap>();
                Undo.RegisterCreatedObjectUndo(bootstrapGo, "Create Bootstrap");
            }

            if (Object.FindAnyObjectByType<IdleRowSpeedManager>() == null)
            {
                var speedGo = new GameObject("IdleRowSpeedManager");
                speedGo.AddComponent<IdleRowSpeedManager>();
                Undo.RegisterCreatedObjectUndo(speedGo, "Create Speed Manager");
            }

            if (Object.FindAnyObjectByType<PlayerLevelManager>() == null)
            {
                var levelGo = new GameObject("PlayerLevelManager");
                levelGo.AddComponent<PlayerLevelManager>();
                Undo.RegisterCreatedObjectUndo(levelGo, "Create Player Level Manager");
            }

            if (Object.FindAnyObjectByType<IdleUpgradeManager>() == null)
            {
                var upgradeGo = new GameObject("IdleUpgradeManager");
                upgradeGo.AddComponent<IdleUpgradeManager>();
                Undo.RegisterCreatedObjectUndo(upgradeGo, "Create Upgrade Manager");
            }
        }

        public static void EnsureOfflinePopup(Transform root)
        {
            if (Object.FindAnyObjectByType<OfflineEarningsPopupUI>() != null)
                return;

            var go = new GameObject("OfflineEarningsPopup", typeof(RectTransform));
            go.transform.SetParent(root, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -16f);
            rect.sizeDelta = new Vector2(560f, 230f);
            go.AddComponent<OfflineEarningsPopupUI>();
            Undo.RegisterCreatedObjectUndo(go, "Offline Earnings Popup");
        }

        static void CreateOpenButton(Transform parent)
        {
            AutomationUIStyles.EnsureAssets();

            var btnGo = new GameObject("AutomationButton", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(parent, false);
            Undo.RegisterCreatedObjectUndo(btnGo, "Automation Button");

            var rect = btnGo.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.sizeDelta = new Vector2(64, 64);
            IdleGameRebirthSetup.RepositionTopBarButtons(parent);

            AutomationUIStyles.SetupImage(btnGo.GetComponent<Image>(), AutomationUIStyles.OpenBtn);
            AutomationUIStyles.SetupButton(btnGo, AutomationUIStyles.OpenBtn, new Color(0.24f, 0.3f, 0.45f));

            var label = AutomationUIStyles.CreateText(btnGo.transform, "Icon", 30, TextAnchor.MiddleCenter, AutomationUIStyles.Gold, FontStyle.Bold);
            AutomationUIStyles.Stretch(label.GetComponent<RectTransform>());
            label.text = "⚙";

            btnGo.AddComponent<AutomationOpenButton>();
        }

        static void CreatePanel(Transform parent)
        {
            AutomationUIStyles.EnsureAssets();

            var panelRoot = new GameObject("AutomationPanel", typeof(RectTransform), typeof(Image));
            panelRoot.transform.SetParent(parent, false);
            Undo.RegisterCreatedObjectUndo(panelRoot, "Automation Panel");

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

            var accent = new GameObject("Accent", typeof(RectTransform), typeof(Image));
            accent.transform.SetParent(header.transform, false);
            var accentRect = accent.GetComponent<RectTransform>();
            accentRect.anchorMin = new Vector2(0, 0);
            accentRect.anchorMax = new Vector2(1, 0);
            accentRect.pivot = new Vector2(0.5f, 0);
            accentRect.sizeDelta = new Vector2(0, 3);
            AutomationUIStyles.SetupImage(accent.GetComponent<Image>(), AutomationUIStyles.Gold);

            var title = AutomationUIStyles.CreateText(header.transform, "Title", 34, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.45f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.offsetMin = new Vector2(20, 0);
            titleRect.offsetMax = new Vector2(-60, -12);
            title.text = "Otomatikleştirme";

            var subtitle = AutomationUIStyles.CreateText(header.transform, "Subtitle", 20, TextAnchor.MiddleLeft, AutomationUIStyles.Subtitle);
            var subRect = subtitle.GetComponent<RectTransform>();
            subRect.anchorMin = new Vector2(0, 0);
            subRect.anchorMax = new Vector2(1, 0.42f);
            subRect.offsetMin = new Vector2(20, 10);
            subRect.offsetMax = new Vector2(-60, 0);
            subtitle.text = "Birimlerin kendi kendine çalışmasını satın al";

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

            var panelUi = panelRoot.AddComponent<AutomationPanelUI>();
            var so = new SerializedObject(panelUi);
            so.FindProperty("panelRoot").objectReferenceValue = panelRoot;
            so.FindProperty("rowListParent").objectReferenceValue = contentRect;
            so.FindProperty("closeButton").objectReferenceValue = closeGo.GetComponent<Button>();
            so.ApplyModifiedPropertiesWithoutUndo();

            var openBtn = parent.Find("AutomationButton")?.GetComponent<AutomationOpenButton>();
            if (openBtn != null)
            {
                var openSo = new SerializedObject(openBtn);
                openSo.FindProperty("panel").objectReferenceValue = panelUi;
                openSo.ApplyModifiedPropertiesWithoutUndo();
            }

            panelRoot.SetActive(false);
        }
    }
}
