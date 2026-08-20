#if UNITY_EDITOR
using IdleGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.Editor
{
    public static class IdleGameTabSetup
    {
        const string CanvasName = "IdleGameCanvas";
        const float TabBarHeight = 140f;

        [MenuItem("Idle Game/Add Tab Navigation")]
        public static void AddTabNavigation()
        {
            var canvas = GameObject.Find(CanvasName);
            if (canvas == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Önce IdleGameCanvas olmalı.", "Tamam");
                return;
            }

            var root = canvas.transform.Find("Root") ?? canvas.transform;
            AutomationUIStyles.EnsureAssets();

            var contentArea = GetOrCreateContentArea(root);
            var economyPanel = GetOrCreateTabPanel(contentArea, "Tab_Economy", true);
            GetOrCreateTabPanel(contentArea, "Tab_Chest", false,
                "Sandık", "Orduna eşya çıkarmak için sandık açma alanı burada olacak.");
            var armyPanel = GetOrCreateTabPanel(contentArea, "Tab_Army", false);
            EnsureArmyTabUi(armyPanel.transform);
            GetOrCreateTabPanel(contentArea, "Tab_Battle", false,
                "Savaş", "Savaş levellarını seçeceğin alan burada olacak.");
            var petPanel = GetOrCreateTabPanel(contentArea, "Tab_Pet", false);
            EnsurePetTabUi(petPanel.transform);
            var specialBossPanel = GetOrCreateTabPanel(contentArea, "Tab_SpecialBoss", false);
            EnsureSpecialBossTabUi(specialBossPanel.transform);

            ReparentEconomyRows(root, economyPanel.transform);
            var tabBar = GetOrCreateTabBar(root);
            EnsureTabManager(root, contentArea.gameObject, tabBar);
            RefreshEconomyOnlyUi(root);

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("Sekme navigasyonu eklendi. Alttaki sekmelerle geçiş yapabilirsin.");
        }

        static RectTransform GetOrCreateContentArea(Transform root)
        {
            var existing = root.Find("TabContentArea") as RectTransform;
            if (existing != null)
            {
                ConfigureContentArea(existing);
                return existing;
            }

            var go = new GameObject("TabContentArea", typeof(RectTransform));
            go.transform.SetParent(root, false);
            go.transform.SetAsFirstSibling();
            var rect = go.GetComponent<RectTransform>();
            ConfigureContentArea(rect);
            Undo.RegisterCreatedObjectUndo(go, "Tab Content Area");
            return rect;
        }

        static void ConfigureContentArea(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(0f, TabBarHeight);
            rect.offsetMax = Vector2.zero;
        }

        static GameObject GetOrCreateTabPanel(Transform parent, string name, bool active, string placeholderTitle = null, string placeholderSubtitle = null)
        {
            var existing = parent.Find(name);
            if (existing != null)
            {
                existing.gameObject.SetActive(active);
                if (!string.IsNullOrEmpty(placeholderTitle))
                    EnsurePlaceholder(existing, placeholderTitle, placeholderSubtitle);
                return existing.gameObject;
            }

            var panel = new GameObject(name, typeof(RectTransform));
            panel.transform.SetParent(parent, false);
            var rect = panel.GetComponent<RectTransform>();
            AutomationUIStyles.Stretch(rect);
            panel.SetActive(active);

            if (!string.IsNullOrEmpty(placeholderTitle))
                EnsurePlaceholder(panel.transform, placeholderTitle, placeholderSubtitle);

            Undo.RegisterCreatedObjectUndo(panel, "Create " + name);
            return panel;
        }

        static void EnsureArmyTabUi(Transform armyPanel)
        {
            var placeholder = armyPanel.Find("Placeholder");
            if (placeholder != null)
                Object.DestroyImmediate(placeholder.gameObject);

            if (armyPanel.GetComponent<ArmyTabUI>() == null)
                armyPanel.gameObject.AddComponent<ArmyTabUI>();
        }

        static void EnsurePetTabUi(Transform petPanel)
        {
            var placeholder = petPanel.Find("Placeholder");
            if (placeholder != null)
                Object.DestroyImmediate(placeholder.gameObject);

            var ui = petPanel.GetComponent<PetTabUI>();
            if (ui == null)
                ui = petPanel.gameObject.AddComponent<PetTabUI>();

            ui.BuildNow();
        }

        static void EnsureSpecialBossTabUi(Transform panel)
        {
            var placeholder = panel.Find("Placeholder");
            if (placeholder != null)
                Object.DestroyImmediate(placeholder.gameObject);

            var ui = panel.GetComponent<SpecialBossTabUI>();
            if (ui == null)
                ui = panel.gameObject.AddComponent<SpecialBossTabUI>();

            ui.BuildNow();
        }

        static void EnsurePlaceholder(Transform panel, string title, string subtitle)
        {
            if (panel.Find("Placeholder") != null)
                return;

            var holder = new GameObject("Placeholder", typeof(RectTransform));
            holder.transform.SetParent(panel, false);
            AutomationUIStyles.Stretch(holder.GetComponent<RectTransform>());

            var titleText = AutomationUIStyles.CreateText(holder.transform, "Title", 36, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(titleText.GetComponent<RectTransform>());
            titleText.rectTransform.offsetMax = new Vector2(0f, 40f);
            titleText.text = title;

            var subText = AutomationUIStyles.CreateText(holder.transform, "Subtitle", 22, TextAnchor.MiddleCenter, AutomationUIStyles.Subtitle);
            AutomationUIStyles.Stretch(subText.GetComponent<RectTransform>());
            subText.rectTransform.offsetMin = new Vector2(40f, -80f);
            subText.rectTransform.offsetMax = new Vector2(-40f, 0f);
            subText.text = subtitle;
        }

        static void ReparentEconomyRows(Transform root, Transform economyPanel)
        {
            for (var i = root.childCount - 1; i >= 0; i--)
            {
                var child = root.GetChild(i);
                if (!child.name.StartsWith("UnitRow"))
                    continue;

                Undo.SetTransformParent(child, economyPanel, "Move UnitRow To Economy Tab");
                child.SetParent(economyPanel, true);
            }
        }

        static Transform GetOrCreateTabBar(Transform root)
        {
            var existing = root.Find("TabBar");
            if (existing != null)
            {
                if (existing.Find("TabBtn_Pet") == null)
                    CreateTabButton(existing, "TabBtn_Pet", GameTabId.Pet, "Pet");
                if (existing.Find("TabBtn_SpecialBoss") == null)
                    CreateTabButton(existing, "TabBtn_SpecialBoss", GameTabId.SpecialBoss, "Boss");
                return existing;
            }

            var barGo = new GameObject("TabBar", typeof(RectTransform), typeof(Image), typeof(HorizontalLayoutGroup));
            barGo.transform.SetParent(root, false);
            PlaceTabBarBeforeOverlays(root, barGo.transform);
            Undo.RegisterCreatedObjectUndo(barGo, "Tab Bar");

            var rect = barGo.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.sizeDelta = new Vector2(0f, TabBarHeight);
            rect.anchoredPosition = Vector2.zero;

            AutomationUIStyles.SetupImage(barGo.GetComponent<Image>(), new Color(0.08f, 0.1f, 0.16f, 0.98f));

            var layout = barGo.GetComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(8, 8, 10, 10);
            layout.spacing = 8;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            CreateTabButton(barGo.transform, "TabBtn_Economy", GameTabId.Economy, "Kazanç");
            CreateTabButton(barGo.transform, "TabBtn_Chest", GameTabId.Chest, "Sandık");
            CreateTabButton(barGo.transform, "TabBtn_Army", GameTabId.Army, "Ordu");
            CreateTabButton(barGo.transform, "TabBtn_Battle", GameTabId.Battle, "Savaş");
            CreateTabButton(barGo.transform, "TabBtn_Pet", GameTabId.Pet, "Pet");
            CreateTabButton(barGo.transform, "TabBtn_SpecialBoss", GameTabId.SpecialBoss, "Boss");

            return barGo.transform;
        }

        static void CreateTabButton(Transform parent, string name, GameTabId tabId, string label)
        {
            var btnGo = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            btnGo.transform.SetParent(parent, false);

            var le = btnGo.GetComponent<LayoutElement>();
            le.flexibleWidth = 1f;
            le.minHeight = 100f;

            var bg = btnGo.GetComponent<Image>();
            AutomationUIStyles.SetupImage(bg, new Color(0.12f, 0.15f, 0.22f, 1f));
            AutomationUIStyles.SetupButton(btnGo, new Color(0.12f, 0.15f, 0.22f, 1f), new Color(0.18f, 0.22f, 0.32f, 1f));

            var text = AutomationUIStyles.CreateText(btnGo.transform, "Label", 22, TextAnchor.MiddleCenter, new Color(0.72f, 0.76f, 0.84f, 1f), FontStyle.Normal);
            AutomationUIStyles.Stretch(text.GetComponent<RectTransform>());
            text.text = label;

            var tabButton = btnGo.AddComponent<GameTabButton>();
            var so = new SerializedObject(tabButton);
            so.FindProperty("tabId").enumValueIndex = (int)tabId;
            so.FindProperty("button").objectReferenceValue = btnGo.GetComponent<Button>();
            so.FindProperty("background").objectReferenceValue = bg;
            so.FindProperty("label").objectReferenceValue = text;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void PlaceTabBarBeforeOverlays(Transform root, Transform tabBar)
        {
            var insertIndex = root.childCount;
            for (var i = 0; i < root.childCount; i++)
            {
                var name = root.GetChild(i).name;
                if (!name.EndsWith("Panel") && name != "OfflineEarningsPopup")
                    continue;

                insertIndex = i;
                break;
            }

            tabBar.SetSiblingIndex(insertIndex);
        }

        static void EnsureTabManager(Transform root, GameObject contentArea, Transform tabBar)
        {
            var manager = root.GetComponent<GameTabManager>();
            if (manager == null)
                manager = root.gameObject.AddComponent<GameTabManager>();

            var so = new SerializedObject(manager);
            so.FindProperty("tabPanels").arraySize = GameTabIds.Count;
            so.FindProperty("tabPanels").GetArrayElementAtIndex(0).objectReferenceValue = contentArea.transform.Find("Tab_Economy")?.gameObject;
            so.FindProperty("tabPanels").GetArrayElementAtIndex(1).objectReferenceValue = contentArea.transform.Find("Tab_Chest")?.gameObject;
            so.FindProperty("tabPanels").GetArrayElementAtIndex(2).objectReferenceValue = contentArea.transform.Find("Tab_Army")?.gameObject;
            so.FindProperty("tabPanels").GetArrayElementAtIndex(3).objectReferenceValue = contentArea.transform.Find("Tab_Battle")?.gameObject;
            so.FindProperty("tabPanels").GetArrayElementAtIndex(4).objectReferenceValue = contentArea.transform.Find("Tab_Pet")?.gameObject;
            so.FindProperty("tabPanels").GetArrayElementAtIndex(5).objectReferenceValue = contentArea.transform.Find("Tab_SpecialBoss")?.gameObject;

            so.FindProperty("tabButtons").arraySize = GameTabIds.Count;
            so.FindProperty("tabButtons").GetArrayElementAtIndex(0).objectReferenceValue = tabBar.Find("TabBtn_Economy")?.GetComponent<GameTabButton>();
            so.FindProperty("tabButtons").GetArrayElementAtIndex(1).objectReferenceValue = tabBar.Find("TabBtn_Chest")?.GetComponent<GameTabButton>();
            so.FindProperty("tabButtons").GetArrayElementAtIndex(2).objectReferenceValue = tabBar.Find("TabBtn_Army")?.GetComponent<GameTabButton>();
            so.FindProperty("tabButtons").GetArrayElementAtIndex(3).objectReferenceValue = tabBar.Find("TabBtn_Battle")?.GetComponent<GameTabButton>();
            so.FindProperty("tabButtons").GetArrayElementAtIndex(4).objectReferenceValue = tabBar.Find("TabBtn_Pet")?.GetComponent<GameTabButton>();
            so.FindProperty("tabButtons").GetArrayElementAtIndex(5).objectReferenceValue = tabBar.Find("TabBtn_SpecialBoss")?.GetComponent<GameTabButton>();

            RefreshEconomyOnlyUi(root);
        }

        public static void RefreshEconomyOnlyUi(Transform root)
        {
            var manager = root.GetComponent<GameTabManager>();
            if (manager == null)
                return;

            var so = new SerializedObject(manager);
            var economyUi = so.FindProperty("economyOnlyUi");
            economyUi.arraySize = 4;
            economyUi.GetArrayElementAtIndex(0).objectReferenceValue = root.Find("AdRewardButton")?.gameObject;
            economyUi.GetArrayElementAtIndex(1).objectReferenceValue = root.Find("AutomationButton")?.gameObject;
            economyUi.GetArrayElementAtIndex(2).objectReferenceValue = root.Find("UpgradeButton")?.gameObject;
            economyUi.GetArrayElementAtIndex(3).objectReferenceValue =
                root.Find("LevelButton")?.gameObject ?? root.Find("RebirthButton")?.gameObject;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif
