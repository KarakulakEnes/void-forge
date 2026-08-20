#if UNITY_EDITOR
using IdleGame.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.Editor
{
    public static class IdleGameItemReplacePopupSetup
    {
        const string PopupPath = "IdleGameCanvas/Root/TabContentArea/Tab_Chest/ItemReplacePopup";
        const string PopupPathAlt = "IdleGameCanvas/Root/ItemReplacePopup";

        static readonly Color OldCardBg = new(0.28f, 0.1f, 0.1f, 0.96f);
        static readonly Color NewCardBg = new(0.1f, 0.26f, 0.14f, 0.96f);
        static readonly Color AcceptHintColor = new(0.45f, 0.92f, 0.55f, 1f);
        static readonly Color RejectHintColor = new(0.95f, 0.45f, 0.42f, 1f);

        [MenuItem("Idle Game/Setup Item Replace Popup UI")]
        public static void SetupItemReplacePopupUi()
        {
            var popupGo = GameObject.Find(PopupPath) ?? GameObject.Find(PopupPathAlt);
            if (popupGo == null)
            {
                EditorUtility.DisplayDialog("Idle Game", "ItemReplacePopup bulunamadı.\nTab_Chest altında oluşturun veya yolu kontrol edin.", "Tamam");
                return;
            }

            AutomationUIStyles.EnsureAssets();
            Undo.RegisterFullObjectHierarchyUndo(popupGo, "Setup Item Replace Popup UI");

            var popupRect = popupGo.GetComponent<RectTransform>() ?? popupGo.AddComponent<RectTransform>();
            AutomationUIStyles.Stretch(popupRect);

            var overlay = popupGo.GetComponent<Image>() ?? Undo.AddComponent<Image>(popupGo);
            AutomationUIStyles.SetupImage(overlay, AutomationUIStyles.Overlay);

            var popupUi = popupGo.GetComponent<ItemReplacePopupUI>();
            if (popupUi == null)
                popupUi = Undo.AddComponent<ItemReplacePopupUI>(popupGo);

            var existingWindow = popupGo.transform.Find("Window");
            if (existingWindow != null)
                Undo.DestroyObjectImmediate(existingWindow.gameObject);

            var window = CreatePanel(popupGo.transform, "Window", AutomationUIStyles.WindowBg);
            var windowRect = window.GetComponent<RectTransform>();
            windowRect.anchorMin = new Vector2(0.5f, 0.5f);
            windowRect.anchorMax = new Vector2(0.5f, 0.5f);
            windowRect.pivot = new Vector2(0.5f, 0.5f);
            windowRect.sizeDelta = new Vector2(920f, 640f);

            var windowVlg = window.AddComponent<VerticalLayoutGroup>();
            windowVlg.padding = new RectOffset(24, 24, 22, 22);
            windowVlg.spacing = 14;
            windowVlg.childAlignment = TextAnchor.UpperCenter;
            windowVlg.childControlWidth = true;
            windowVlg.childControlHeight = true;
            windowVlg.childForceExpandWidth = true;
            windowVlg.childForceExpandHeight = false;

            var title = CreateText(window.transform, "Title", 26, TextAnchor.MiddleCenter, AutomationUIStyles.Gold, FontStyle.Bold, 40f);
            title.text = "EŞYA DEĞİŞTİRİLSİN Mİ?";

            var message = CreateText(window.transform, "Message", 18, TextAnchor.MiddleCenter, Color.white, FontStyle.Normal, 44f);
            message.text = "Destek sınıfında Ayakkabı yuvasında zaten eşya var.";

            var compareRow = CreateLayoutRow(window.transform, "CompareRow", 230f, 12);
            var oldCard = BuildItemCard(compareRow.transform, "OldCard", OldCardBg, "ESKİ EŞYA", "Mevcut");
            var arrow = CreateText(compareRow.transform, "Arrow", 28, TextAnchor.MiddleCenter, AutomationUIStyles.Gold, FontStyle.Bold, 230f);
            arrow.gameObject.GetComponent<LayoutElement>().preferredWidth = 36f;
            arrow.gameObject.GetComponent<LayoutElement>().flexibleWidth = 0f;
            arrow.text = ">";
            var newCard = BuildItemCard(compareRow.transform, "NewCard", NewCardBg, "YENİ EŞYA", "Yeni");

            var acceptHint = CreateText(window.transform, "AcceptHint", 16, TextAnchor.MiddleCenter, AcceptHintColor, FontStyle.Normal, 40f);
            acceptHint.text = "Kabul: yeni eşya takılır, eski satılır (— altın, geliştirme iadesi dahil).";

            var rejectHint = CreateText(window.transform, "RejectHint", 16, TextAnchor.MiddleCenter, RejectHintColor, FontStyle.Normal, 36f);
            rejectHint.text = "Red: yeni eşya satılır (— altın).";

            var buttons = CreateLayoutRow(window.transform, "Buttons", 64f, 16);
            var acceptButton = CreateDialogButton(buttons.transform, "Accept", "TAK VE ESKİYİ SAT", AutomationUIStyles.BuyReady);
            var rejectButton = CreateDialogButton(buttons.transform, "Reject", "YENİ EŞYAYI SAT", AutomationUIStyles.CloseBtn);

            WirePopupUi(popupUi, title, message, oldCard, newCard, acceptHint, rejectHint, acceptButton, rejectButton);

            popupGo.SetActive(false);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Selection.activeGameObject = window;
            Debug.Log("ItemReplacePopup UI iskeleti hazır. Sprite ve fontları Inspector'dan özelleştirin.");
        }

        static GameObject BuildItemCard(Transform parent, string name, Color bgColor, string cardTitle, string badgeText)
        {
            var card = CreatePanel(parent, name, bgColor);
            var cardLe = card.GetComponent<LayoutElement>() ?? card.AddComponent<LayoutElement>();
            cardLe.flexibleWidth = 1f;
            cardLe.minHeight = 220f;
            cardLe.preferredHeight = 220f;

            var cardVlg = card.AddComponent<VerticalLayoutGroup>();
            cardVlg.padding = new RectOffset(12, 12, 10, 10);
            cardVlg.spacing = 8;
            cardVlg.childAlignment = TextAnchor.UpperLeft;
            cardVlg.childControlWidth = true;
            cardVlg.childControlHeight = true;
            cardVlg.childForceExpandWidth = true;
            cardVlg.childForceExpandHeight = false;

            var title = CreateText(card.transform, "CardTitle", 15, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold, 24f);
            title.text = cardTitle;

            var itemRow = CreateLayoutRow(card.transform, "ItemRow", 120f, 10);
            itemRow.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.MiddleLeft;

            var previewFrame = CreatePanel(itemRow.transform, "PreviewFrame", AutomationUIStyles.BadgeBg);
            var frameLe = previewFrame.GetComponent<LayoutElement>() ?? previewFrame.AddComponent<LayoutElement>();
            frameLe.preferredWidth = 104f;
            frameLe.preferredHeight = 104f;
            frameLe.minWidth = 104f;
            frameLe.minHeight = 104f;

            var preview = new GameObject("ItemPreview", typeof(RectTransform), typeof(Image));
            preview.transform.SetParent(previewFrame.transform, false);
            var previewRect = preview.GetComponent<RectTransform>();
            previewRect.anchorMin = new Vector2(0.08f, 0.08f);
            previewRect.anchorMax = new Vector2(0.92f, 0.92f);
            previewRect.offsetMin = Vector2.zero;
            previewRect.offsetMax = Vector2.zero;
            var previewImage = preview.GetComponent<Image>();
            AutomationUIStyles.SetupImage(previewImage, Color.white);
            previewImage.preserveAspect = true;

            var textColumn = new GameObject("TextColumn", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            textColumn.transform.SetParent(itemRow.transform, false);
            var textColumnLe = textColumn.GetComponent<LayoutElement>();
            textColumnLe.flexibleWidth = 1f;
            var textVlg = textColumn.GetComponent<VerticalLayoutGroup>();
            textVlg.spacing = 4;
            textVlg.childAlignment = TextAnchor.UpperLeft;
            textVlg.childControlWidth = true;
            textVlg.childControlHeight = true;
            textVlg.childForceExpandWidth = true;
            textVlg.childForceExpandHeight = false;

            var itemName = CreateText(textColumn.transform, "ItemName", 18, TextAnchor.UpperLeft, Color.white, FontStyle.Bold, 26f);
            itemName.text = "Parlak Ayakkabı";

            var badge = CreateText(textColumn.transform, "Badge", 13, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold, 22f);
            badge.text = badgeText;

            var stats = CreateText(textColumn.transform, "Stats", 14, TextAnchor.UpperLeft, AutomationUIStyles.Subtitle, FontStyle.Normal, 36f);
            stats.text = "Ordu +0,2% · İyileşme 1,2%";

            var meta = CreateText(textColumn.transform, "Meta", 13, TextAnchor.UpperLeft, AutomationUIStyles.Subtitle, FontStyle.Normal, 20f);
            meta.text = "Destek · Ayakkabı · +1";

            return card;
        }

        static void WirePopupUi(
            ItemReplacePopupUI popupUi,
            Text title,
            Text message,
            GameObject oldCard,
            GameObject newCard,
            Text acceptHint,
            Text rejectHint,
            Button acceptButton,
            Button rejectButton)
        {
            var so = new SerializedObject(popupUi);
            so.FindProperty("titleLabel").objectReferenceValue = title;
            so.FindProperty("messageLabel").objectReferenceValue = message;
            so.FindProperty("newItemLabel").objectReferenceValue = null;
            so.FindProperty("oldItemLabel").objectReferenceValue = null;
            so.FindProperty("sellHintLabel").objectReferenceValue = null;
            so.FindProperty("acceptHintLabel").objectReferenceValue = acceptHint;
            so.FindProperty("rejectHintLabel").objectReferenceValue = rejectHint;
            so.FindProperty("acceptButton").objectReferenceValue = acceptButton;
            so.FindProperty("rejectButton").objectReferenceValue = rejectButton;

            WireCard(so.FindProperty("oldCard"), oldCard.transform);
            WireCard(so.FindProperty("newCard"), newCard.transform);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void WireCard(SerializedProperty cardProp, Transform card)
        {
            cardProp.FindPropertyRelative("itemPreview").objectReferenceValue =
                card.Find("ItemRow/PreviewFrame/ItemPreview")?.GetComponent<Image>();
            cardProp.FindPropertyRelative("itemName").objectReferenceValue =
                card.Find("ItemRow/TextColumn/ItemName")?.GetComponent<Text>();
            cardProp.FindPropertyRelative("stats").objectReferenceValue =
                card.Find("ItemRow/TextColumn/Stats")?.GetComponent<Text>();
            cardProp.FindPropertyRelative("meta").objectReferenceValue =
                card.Find("ItemRow/TextColumn/Meta")?.GetComponent<Text>();
        }

        static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            AutomationUIStyles.SetupImage(go.GetComponent<Image>(), color);
            return go;
        }

        static GameObject CreateLayoutRow(Transform parent, string name, float height, float spacing)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var le = go.GetComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            var hlg = go.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = spacing;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;
            return go;
        }

        static Text CreateText(Transform parent, string name, int size, TextAnchor align, Color color, FontStyle style, float height)
        {
            var text = AutomationUIStyles.CreateText(parent, name, size, align, color, style);
            var le = text.gameObject.GetComponent<LayoutElement>() ?? text.gameObject.AddComponent<LayoutElement>();
            if (height > 0f)
                le.preferredHeight = height;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        static Button CreateDialogButton(Transform parent, string name, string label, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().flexibleWidth = 1f;
            AutomationUIStyles.SetupImage(go.GetComponent<Image>(), color);
            var button = AutomationUIStyles.SetupButton(go, color, color * 1.08f);
            var text = AutomationUIStyles.CreateText(go.transform, "Label", 17, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(text.GetComponent<RectTransform>());
            text.text = label;
            return button;
        }
    }
}
#endif
