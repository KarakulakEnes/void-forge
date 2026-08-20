using IdleGame.Army;
using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class ItemReplacePopupUI : MonoBehaviour
    {
        public static ItemReplacePopupUI Instance { get; private set; }

        [System.Serializable]
        class ItemCardRefs
        {
            public Image itemPreview;
            public Text itemName;
            public Text stats;
            public Text meta;
        }

        [SerializeField] Text titleLabel;
        [SerializeField] Text messageLabel;
        [SerializeField] Text newItemLabel;
        [SerializeField] Text oldItemLabel;
        [SerializeField] Text sellHintLabel;
        [SerializeField] Text acceptHintLabel;
        [SerializeField] Text rejectHintLabel;
        [SerializeField] ItemCardRefs oldCard;
        [SerializeField] ItemCardRefs newCard;
        [SerializeField] Button acceptButton;
        [SerializeField] Button rejectButton;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            AutomationUIStyles.EnsureAssets();
            WireFromHierarchy();
            gameObject.SetActive(false);

            if (acceptButton != null)
                acceptButton.onClick.AddListener(OnAccept);
            if (rejectButton != null)
                rejectButton.onClick.AddListener(OnReject);
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            if (acceptButton != null)
                acceptButton.onClick.RemoveListener(OnAccept);
            if (rejectButton != null)
                rejectButton.onClick.RemoveListener(OnReject);
        }

        void OnEnable()
        {
            if (ArmyEquipmentManager.Instance != null)
                ArmyEquipmentManager.Instance.OnPendingReplace += ShowIfPending;
        }

        void OnDisable()
        {
            if (ArmyEquipmentManager.Instance != null)
                ArmyEquipmentManager.Instance.OnPendingReplace -= ShowIfPending;
        }

        public void BuildNow()
        {
            if (transform.Find("Window") != null)
            {
                WireFromHierarchy();
                return;
            }

            AutomationUIStyles.Stretch((RectTransform)transform);
            var overlay = GetComponent<Image>() ?? gameObject.AddComponent<Image>();
            AutomationUIStyles.SetupImage(overlay, AutomationUIStyles.Overlay);

            var window = new GameObject("Window", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            window.transform.SetParent(transform, false);
            var windowRect = window.GetComponent<RectTransform>();
            windowRect.anchorMin = new Vector2(0.5f, 0.5f);
            windowRect.anchorMax = new Vector2(0.5f, 0.5f);
            windowRect.sizeDelta = new Vector2(640f, 520f);
            AutomationUIStyles.SetupImage(window.GetComponent<Image>(), AutomationUIStyles.WindowBg);

            var vlg = window.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(24, 24, 24, 24);
            vlg.spacing = 12;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            titleLabel = AutomationUIStyles.CreateText(window.transform, "Title", 28, TextAnchor.MiddleCenter, AutomationUIStyles.Gold, FontStyle.Bold);
            titleLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 40f;
            titleLabel.text = "Eşya değiştirilsin mi?";

            messageLabel = AutomationUIStyles.CreateText(window.transform, "Message", 20, TextAnchor.UpperLeft, Color.white);
            messageLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 72f;

            newItemLabel = AutomationUIStyles.CreateText(window.transform, "NewItem", 22, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            newItemLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

            oldItemLabel = AutomationUIStyles.CreateText(window.transform, "OldItem", 22, TextAnchor.MiddleLeft, AutomationUIStyles.Subtitle);
            oldItemLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

            sellHintLabel = AutomationUIStyles.CreateText(window.transform, "SellHint", 18, TextAnchor.UpperLeft, AutomationUIStyles.Subtitle);
            sellHintLabel.gameObject.AddComponent<LayoutElement>().preferredHeight = 64f;

            var buttons = new GameObject("Buttons", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            buttons.transform.SetParent(window.transform, false);
            buttons.GetComponent<LayoutElement>().preferredHeight = 56f;
            var hlg = buttons.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 16;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;

            acceptButton = CreateDialogButton(buttons.transform, "Accept", "Tak ve eskiyi sat", AutomationUIStyles.BuyReady);
            rejectButton = CreateDialogButton(buttons.transform, "Reject", "Yeni eşyayı sat", AutomationUIStyles.CloseBtn);

            WireFromHierarchy();
        }

        static Button CreateDialogButton(Transform parent, string name, string label, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<LayoutElement>().flexibleWidth = 1f;
            AutomationUIStyles.SetupImage(go.GetComponent<Image>(), color);
            var button = AutomationUIStyles.SetupButton(go, color, color * 1.08f);
            var text = AutomationUIStyles.CreateText(go.transform, "Label", 20, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(text.GetComponent<RectTransform>());
            text.text = label;
            return button;
        }

        void WireFromHierarchy()
        {
            var window = transform.Find("Window");
            if (window == null)
                return;

            titleLabel ??= window.Find("Title")?.GetComponent<Text>();
            messageLabel ??= window.Find("Message")?.GetComponent<Text>();
            newItemLabel ??= window.Find("NewItem")?.GetComponent<Text>();
            oldItemLabel ??= window.Find("OldItem")?.GetComponent<Text>();
            sellHintLabel ??= window.Find("SellHint")?.GetComponent<Text>();
            acceptHintLabel ??= window.Find("AcceptHint")?.GetComponent<Text>();
            rejectHintLabel ??= window.Find("RejectHint")?.GetComponent<Text>();
            acceptButton ??= window.Find("Buttons/Accept")?.GetComponent<Button>();
            rejectButton ??= window.Find("Buttons/Reject")?.GetComponent<Button>();

            WireCard(window.Find("CompareRow/OldCard"), ref oldCard);
            WireCard(window.Find("OldCard"), ref oldCard);
            WireCard(window.Find("CompareRow/NewCard"), ref newCard);
            WireCard(window.Find("NewCard"), ref newCard);
        }

        static void WireCard(Transform card, ref ItemCardRefs refs)
        {
            if (card == null)
                return;

            refs ??= new ItemCardRefs();
            refs.itemPreview ??= card.Find("ItemPreview")?.GetComponent<Image>();
            refs.itemName ??= card.Find("ItemName")?.GetComponent<Text>();
            refs.stats ??= card.Find("Stats")?.GetComponent<Text>();
            refs.meta ??= card.Find("Meta")?.GetComponent<Text>();
        }

        void ShowIfPending()
        {
            if (ArmyEquipmentManager.Instance != null && ArmyEquipmentManager.Instance.HasPendingReplace)
                Show();
            else
                Hide();
        }

        public void Show()
        {
            var equipment = ArmyEquipmentManager.Instance;
            if (equipment == null || !equipment.HasPendingReplace)
            {
                Hide();
                return;
            }

            var newItem = equipment.PendingNewItem;
            var oldItem = equipment.PendingOldItem;
            var info = ArmyClassCatalog.Get(newItem.classType);

            if (messageLabel != null)
            {
                messageLabel.text = info.displayName + " sınıfında " +
                                    ItemSlotTypeExtensions.GetDisplayName(newItem.slot) +
                                    " yuvasında zaten eşya var.";
            }

            BindItemCard(oldCard, oldItem);
            BindItemCard(newCard, newItem);

            if (newItemLabel != null)
            {
                newItemLabel.text = "Yeni: " + newItem.GetDisplayName();
                newItemLabel.color = ItemRarityCatalog.GetColor(newItem.rarity);
                newItemLabel.gameObject.SetActive(newCard?.itemPreview == null);
            }

            if (oldItemLabel != null)
            {
                oldItemLabel.text = "Mevcut: " + oldItem.GetDisplayName();
                oldItemLabel.color = ItemRarityCatalog.GetColor(oldItem.rarity);
                oldItemLabel.gameObject.SetActive(oldCard?.itemPreview == null);
            }

            var sellNew = ArmyItemEconomy.GetSellValue(newItem);
            var sellOld = ArmyItemEconomy.GetSellValue(oldItem) + ArmyItemEconomy.GetReplaceRefund(oldItem);
            var acceptText = "Kabul: yeni eşya takılır, eski satılır (" + NumberFormatUtility.Format(sellOld) +
                             " altın, geliştirme iadesi dahil).";
            var rejectText = "Red: yeni eşya satılır (" + NumberFormatUtility.Format(sellNew) + " altın).";

            if (acceptHintLabel != null)
            {
                acceptHintLabel.text = acceptText;
                acceptHintLabel.gameObject.SetActive(true);
            }

            if (rejectHintLabel != null)
            {
                rejectHintLabel.text = rejectText;
                rejectHintLabel.gameObject.SetActive(true);
            }

            if (sellHintLabel != null)
            {
                var useSplitHints = acceptHintLabel != null || rejectHintLabel != null;
                sellHintLabel.gameObject.SetActive(!useSplitHints);
                if (!useSplitHints)
                    sellHintLabel.text = acceptText + "\n" + rejectText;
            }

            gameObject.SetActive(true);
        }

        static void BindItemCard(ItemCardRefs card, ArmyItemInstance item)
        {
            if (card == null || !item.IsValid)
                return;

            var rarityColor = ItemRarityCatalog.GetColor(item.rarity);

            if (card.itemPreview != null)
            {
                var sprite = ItemSlotIconSet.GetIcon(item.slot, item.rarity);
                card.itemPreview.sprite = sprite;
                card.itemPreview.enabled = sprite != null;
                card.itemPreview.preserveAspect = true;
                card.itemPreview.color = Color.white;
            }

            if (card.itemName != null)
            {
                card.itemName.text = item.GetDisplayName();
                card.itemName.color = rarityColor;
            }

            if (card.stats != null)
                card.stats.text = ArmyStatsFormatter.FormatEquipmentSummary(item.GetStats());

            if (card.meta != null)
            {
                var className = ArmyClassCatalog.Get(item.classType).displayName;
                var slotName = ItemSlotTypeExtensions.GetDisplayName(item.slot);
                card.meta.text = className + " · " + slotName + " · +" + item.upgradeLevel;
            }
        }

        public void Hide() => gameObject.SetActive(false);

        void OnAccept()
        {
            ArmyEquipmentManager.Instance?.AcceptPendingReplace();
            Hide();
            ChestTabUI.RefreshOpenButtonStatic();
        }

        void OnReject()
        {
            ArmyEquipmentManager.Instance?.RejectPendingReplace();
            Hide();
            ChestTabUI.RefreshOpenButtonStatic();
        }
    }
}
