#if UNITY_EDITOR
using IdleGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.Editor
{
    public static class IdleGameChestTabSetup
    {
        const string CanvasName = "IdleGameCanvas";

        [MenuItem("Idle Game/Setup Chest Tab UI")]
        public static void SetupChestTabUi()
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

            var chestTab = content.Find("Tab_Chest");
            if (chestTab == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Tab_Chest bulunamadı.", "Tamam");
                return;
            }

            ClearPlaceholder(chestTab);

            var chestUi = chestTab.GetComponent<ChestTabUI>();
            if (chestUi == null)
                chestUi = Undo.AddComponent<ChestTabUI>(chestTab.gameObject);

            chestUi.BuildNow();

            var popupRoot = root.Find("ItemReplacePopup");
            if (popupRoot == null)
            {
                var popupGo = new GameObject("ItemReplacePopup", typeof(RectTransform));
                popupGo.transform.SetParent(root, false);
                popupGo.transform.SetAsLastSibling();
                var popupRect = popupGo.GetComponent<RectTransform>();
                AutomationUIStyles.EnsureAssets();
                popupRect.anchorMin = Vector2.zero;
                popupRect.anchorMax = Vector2.one;
                popupRect.offsetMin = Vector2.zero;
                popupRect.offsetMax = Vector2.zero;
                Undo.RegisterCreatedObjectUndo(popupGo, "Item Replace Popup");
                popupRoot = popupGo.transform;
            }

            var popupUi = popupRoot.GetComponent<ItemReplacePopupUI>();
            if (popupUi == null)
                popupUi = Undo.AddComponent<ItemReplacePopupUI>(popupRoot.gameObject);
            popupUi.BuildNow();

            EnsureAllRaritiesPopup(root);

            var detail = Object.FindAnyObjectByType<ArmyClassDetailUI>(FindObjectsInactive.Include);
            if (detail != null)
                detail.BuildNow();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("Sandık sekmesi ve eşya değiştirme penceresi hazır.");
        }

        static void ClearPlaceholder(Transform chestTab)
        {
            for (var i = chestTab.childCount - 1; i >= 0; i--)
            {
                var child = chestTab.GetChild(i);
                if (child.name == "Placeholder")
                    Undo.DestroyObjectImmediate(child.gameObject);
            }
        }

        static void EnsureAllRaritiesPopup(Transform root)
        {
            var popupRoot = root.Find("ChestAllRaritiesPopup");
            if (popupRoot == null)
            {
                var popupGo = new GameObject("ChestAllRaritiesPopup", typeof(RectTransform), typeof(ChestAllRaritiesPopupUI));
                popupGo.transform.SetParent(root, false);
                popupGo.transform.SetAsLastSibling();
                AutomationUIStyles.EnsureAssets();
                AutomationUIStyles.Stretch(popupGo.GetComponent<RectTransform>());
                Undo.RegisterCreatedObjectUndo(popupGo, "Chest All Rarities Popup");
                popupRoot = popupGo.transform;
            }

            var popupUi = popupRoot.GetComponent<ChestAllRaritiesPopupUI>();
            if (popupUi == null)
                popupUi = Undo.AddComponent<ChestAllRaritiesPopupUI>(popupRoot.gameObject);

            popupUi.BuildNow();
        }

        [MenuItem("Idle Game/Add Last Drop Panel To Chest Tab")]
        public static void AddLastDropPanel()
        {
            var chestTab = GameObject.Find("IdleGameCanvas/Root/TabContentArea/Tab_Chest");
            if (chestTab == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "Tab_Chest bulunamadı.", "Tamam");
                return;
            }

            AutomationUIStyles.EnsureAssets();

            var panelTr = chestTab.transform.Find("LastDropPanel");
            if (panelTr == null)
            {
                var panelGo = new GameObject("LastDropPanel", typeof(RectTransform), typeof(Image), typeof(ChestLastDropPanelUI));
                panelGo.transform.SetParent(chestTab.transform, false);
                var panelRect = panelGo.GetComponent<RectTransform>();
                panelRect.anchorMin = new Vector2(0f, 0.5f);
                panelRect.anchorMax = new Vector2(0f, 0.5f);
                panelRect.pivot = new Vector2(0f, 0.5f);
                panelRect.anchoredPosition = new Vector2(280f, 40f);
                panelRect.sizeDelta = new Vector2(300f, 260f);
                AutomationUIStyles.SetupImage(panelGo.GetComponent<Image>(), new Color(0.06f, 0.1f, 0.16f, 0.92f));

                var contentGo = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup));
                contentGo.transform.SetParent(panelGo.transform, false);
                var contentRect = contentGo.GetComponent<RectTransform>();
                contentRect.anchorMin = Vector2.zero;
                contentRect.anchorMax = Vector2.one;
                contentRect.offsetMin = new Vector2(14f, 14f);
                contentRect.offsetMax = new Vector2(-14f, -14f);
                var vlg = contentGo.GetComponent<VerticalLayoutGroup>();
                vlg.spacing = 8;
                vlg.childAlignment = TextAnchor.UpperLeft;
                vlg.childControlWidth = true;
                vlg.childControlHeight = true;
                vlg.childForceExpandWidth = true;
                vlg.childForceExpandHeight = false;
                vlg.padding = new RectOffset(4, 4, 4, 4);

                var title = CreatePanelText(contentGo.transform, "Title", 18, AutomationUIStyles.Gold, FontStyle.Bold, 28f);
                title.text = "SON AÇILAN";

                var header = new GameObject("Header", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
                header.transform.SetParent(contentGo.transform, false);
                header.GetComponent<LayoutElement>().preferredHeight = 32f;
                var hlg = header.GetComponent<HorizontalLayoutGroup>();
                hlg.spacing = 8;
                hlg.childAlignment = TextAnchor.MiddleLeft;
                hlg.childControlWidth = true;
                hlg.childControlHeight = true;
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = true;

                var iconGo = new GameObject("RarityIcon", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                iconGo.transform.SetParent(header.transform, false);
                var iconLe = iconGo.GetComponent<LayoutElement>();
                iconLe.preferredWidth = 28f;
                iconLe.preferredHeight = 28f;
                AutomationUIStyles.SetupImage(iconGo.GetComponent<Image>(), Color.white);

                var itemName = CreatePanelText(header.transform, "ItemName", 20, Color.white, FontStyle.Bold, 32f);
                itemName.gameObject.GetComponent<LayoutElement>().flexibleWidth = 1f;

                CreatePanelText(contentGo.transform, "Stats", 15, AutomationUIStyles.Subtitle, FontStyle.Normal, 40f);
                CreatePanelText(contentGo.transform, "Meta", 14, new Color(0.78f, 0.84f, 0.92f, 1f), FontStyle.Normal, 22f);
                CreatePanelText(contentGo.transform, "Status", 14, new Color(0.95f, 0.78f, 0.28f, 1f), FontStyle.Italic, 36f);
                CreatePanelText(contentGo.transform, "Summary", 14, Color.white, FontStyle.Normal, 48f);

                var empty = CreatePanelText(panelGo.transform, "EmptyState", 16, AutomationUIStyles.Subtitle, FontStyle.Italic, 0f);
                AutomationUIStyles.Stretch(empty.rectTransform);
                empty.alignment = TextAnchor.MiddleCenter;
                empty.text = "Henüz sandık açılmadı";

                Undo.RegisterCreatedObjectUndo(panelGo, "Last Drop Panel");
                panelTr = panelGo.transform;
            }

            var panelUi = panelTr.GetComponent<ChestLastDropPanelUI>();
            if (panelUi == null)
                panelUi = Undo.AddComponent<ChestLastDropPanelUI>(panelTr.gameObject);

            var chestUi = chestTab.GetComponent<ChestTabUI>();
            if (chestUi != null)
            {
                Undo.RecordObject(chestUi, "Wire Last Drop Panel");
                var so = new SerializedObject(chestUi);
                so.FindProperty("lastDropPanel").objectReferenceValue = panelUi;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            var legacyDrop = chestTab.transform.Find("Body/LastDrop");
            if (legacyDrop != null)
            {
                Undo.RecordObject(legacyDrop.gameObject, "Hide legacy LastDrop");
                legacyDrop.gameObject.SetActive(false);
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Selection.activeGameObject = panelTr.gameObject;
            Debug.Log("LastDropPanel eklendi. Konumu ve görselleri Inspector'dan özelleştirin.");
        }

        static Text CreatePanelText(Transform parent, string name, int size, Color color, FontStyle style, float height)
        {
            var text = AutomationUIStyles.CreateText(parent, name, size, TextAnchor.UpperLeft, color, style);
            if (height > 0f)
            {
                var le = text.gameObject.GetComponent<LayoutElement>() ?? text.gameObject.AddComponent<LayoutElement>();
                le.preferredHeight = height;
            }

            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }
    }
}
#endif
