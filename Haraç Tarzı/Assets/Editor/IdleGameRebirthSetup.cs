#if UNITY_EDITOR
using IdleGame.Core;
using IdleGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.Editor
{
    public static class IdleGameRebirthSetup
    {
        const string CanvasName = "IdleGameCanvas";
        const float ButtonSize = 64f;
        const float ButtonGap = 12f;
        const float TopInset = 20f;

        const string LevelButtonName = "LevelButton";
        const string LevelPanelName = "LevelPanel";
        const string LegacyButtonName = "RebirthButton";
        const string LegacyPanelName = "RebirthPanel";

        [MenuItem("Idle Game/Add Player Level UI To Scene")]
        public static void AddRebirthUI()
        {
            MigrateSceneNames(silent: true);
            AddOrRefreshLevelUi();
        }

        [MenuItem("Idle Game/Migrate Rebirth Names To Level")]
        public static void MigrateRebirthNamesMenu()
        {
            MigrateSceneNames(silent: false);
        }

        static void AddOrRefreshLevelUi()
        {
            var canvas = GameObject.Find(CanvasName);
            if (canvas == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Önce IdleGameCanvas olmalı.", "Tamam");
                return;
            }

            var root = canvas.transform.Find("Root") ?? canvas.transform;

            IdleGameAutomationSetup.EnsureSaveSystems();
            EnsurePlayerLevelManager(canvas);

            RebirthPanelUI panelUi = null;
            var existingPanel = root.Find(LevelPanelName) ?? root.Find(LegacyPanelName);
            if (existingPanel == null)
                panelUi = CreatePanel(root);
            else
            {
                existingPanel.gameObject.SetActive(true);
                panelUi = existingPanel.GetComponent<RebirthPanelUI>();
                if (panelUi == null)
                    panelUi = existingPanel.gameObject.AddComponent<RebirthPanelUI>();
            }

            var existingButton = root.Find(LevelButtonName) ?? root.Find(LegacyButtonName);
            if (existingButton == null)
                CreateLevelButton(root, panelUi);
            else
            {
                ApplyLevelButtonIcon(existingButton);
                WireOpenButton(existingButton, panelUi);
            }

            RepositionTopBarButtons(root);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("Seviye UI hazır. Sağ üstte ★ butonuna bas.");
        }

        public static void MigrateSceneNames(bool silent)
        {
            var root = GameObject.Find(CanvasName)?.transform.Find("Root");
            if (root == null)
            {
                if (!silent)
                    EditorUtility.DisplayDialog("Idle Game", "IdleGameCanvas / Root bulunamadı.", "Tamam");
                return;
            }

            RenameChild(root, LegacyButtonName, LevelButtonName);
            RenameChild(root, LegacyPanelName, LevelPanelName);

            var legacyButton = root.Find(LevelButtonName);
            if (legacyButton != null)
                ApplyLevelButtonIcon(legacyButton);

            MigrateManagerInScene();

            if (!silent)
            {
                EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
                Debug.Log("Rebirth adları Level olarak güncellendi.");
            }
        }

        static void RenameChild(Transform parent, string oldName, string newName)
        {
            var node = parent.Find(oldName);
            if (node == null || node.name != oldName)
                return;

            Undo.RecordObject(node.gameObject, "Rename " + oldName);
            node.name = newName;
        }

        static void MigrateManagerInScene()
        {
            var legacy = Object.FindAnyObjectByType<RebirthManager>();
            if (legacy != null)
            {
                var go = legacy.gameObject;
                Undo.RecordObject(go, "Rename Rebirth Manager");
                go.name = "PlayerLevelManager";

                Undo.DestroyObjectImmediate(legacy);
                if (go.GetComponent<PlayerLevelManager>() == null)
                    Undo.AddComponent<PlayerLevelManager>(go);
            }
            else
            {
                var canvas = GameObject.Find(CanvasName);
                if (canvas != null)
                    EnsurePlayerLevelManager(canvas);
            }
        }

        public static void RepositionTopBarButtons(Transform root)
        {
            RepositionTopButtons(root);

            var ad = root.Find("AdRewardButton");
            if (ad != null)
                PlaceTopLeft(ad, TopInset);
        }

        public static void RepositionTopButtons(Transform root)
        {
            var levelBtn = root.Find(LevelButtonName) ?? root.Find(LegacyButtonName);
            var upgrade = root.Find("UpgradeButton");
            var automation = root.Find("AutomationButton");

            if (levelBtn != null)
                PlaceTopRight(levelBtn, TopInset);

            if (upgrade != null)
                PlaceTopRight(upgrade, TopInset + ButtonSize + ButtonGap);

            if (automation != null)
                PlaceTopRight(automation, TopInset + (ButtonSize + ButtonGap) * 2f);
        }

        static void PlaceTopLeft(Transform target, float insetFromLeft)
        {
            var rect = target.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.sizeDelta = new Vector2(ButtonSize, ButtonSize);
            rect.anchoredPosition = new Vector2(insetFromLeft, -TopInset);
        }

        static void PlaceTopRight(Transform target, float insetFromRight)
        {
            var rect = target.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.sizeDelta = new Vector2(ButtonSize, ButtonSize);
            rect.anchoredPosition = new Vector2(-insetFromRight, -TopInset);
        }

        static void EnsurePlayerLevelManager(GameObject canvas)
        {
            if (Object.FindAnyObjectByType<PlayerLevelManager>() != null)
                return;

            var go = new GameObject("PlayerLevelManager");
            go.transform.SetParent(canvas.transform, false);
            go.AddComponent<PlayerLevelManager>();
            Undo.RegisterCreatedObjectUndo(go, "Create Player Level Manager");
        }

        static void CreateLevelButton(Transform parent, RebirthPanelUI panelUi)
        {
            AutomationUIStyles.EnsureAssets();

            var btnGo = new GameObject(LevelButtonName, typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(parent, false);
            Undo.RegisterCreatedObjectUndo(btnGo, "Level Button");

            PlaceTopRight(btnGo.transform, TopInset);
            AutomationUIStyles.SetupImage(btnGo.GetComponent<Image>(), new Color(0.34f, 0.18f, 0.42f, 1f));
            AutomationUIStyles.SetupButton(btnGo, new Color(0.34f, 0.18f, 0.42f, 1f), new Color(0.42f, 0.24f, 0.5f, 1f));

            var label = AutomationUIStyles.CreateText(btnGo.transform, "Icon", 30, TextAnchor.MiddleCenter, AutomationUIStyles.Gold, FontStyle.Bold);
            AutomationUIStyles.Stretch(label.GetComponent<RectTransform>());
            label.text = "★";

            var open = btnGo.AddComponent<RebirthOpenButton>();
            WireOpenButton(btnGo.transform, panelUi, open);
        }

        static void ApplyLevelButtonIcon(Transform buttonTransform)
        {
            if (buttonTransform == null)
                return;

            var icon = buttonTransform.Find("Icon")?.GetComponent<Text>();
            if (icon == null)
                return;

            Undo.RecordObject(icon, "Level Button Icon");
            icon.text = "★";
        }

        static void WireOpenButton(Transform buttonTransform, RebirthPanelUI panelUi, RebirthOpenButton open = null)
        {
            if (buttonTransform == null || panelUi == null)
                return;

            if (open == null)
                open = buttonTransform.GetComponent<RebirthOpenButton>();

            if (open == null)
                open = buttonTransform.gameObject.AddComponent<RebirthOpenButton>();

            var openSo = new SerializedObject(open);
            openSo.FindProperty("panel").objectReferenceValue = panelUi;
            openSo.ApplyModifiedPropertiesWithoutUndo();
        }

        static RebirthPanelUI CreatePanel(Transform parent)
        {
            AutomationUIStyles.EnsureAssets();

            var panelRoot = new GameObject(LevelPanelName, typeof(RectTransform));
            panelRoot.transform.SetParent(parent, false);
            Undo.RegisterCreatedObjectUndo(panelRoot, "Level Panel");
            AutomationUIStyles.Stretch(panelRoot.GetComponent<RectTransform>());
            panelRoot.SetActive(true);

            return panelRoot.AddComponent<RebirthPanelUI>();
        }
    }
}
#endif
