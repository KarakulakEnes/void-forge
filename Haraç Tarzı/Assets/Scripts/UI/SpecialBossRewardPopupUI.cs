using IdleGame.Battle;
using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class SpecialBossRewardPopupUI : MonoBehaviour
    {
        public static SpecialBossRewardPopupUI Instance { get; private set; }

        const string CanvasName = "IdleGameCanvas";

        [SerializeField] GameObject panelRoot;
        [SerializeField] Text titleLabel;
        [SerializeField] Text detailLabel;
        [SerializeField] Text rewardLabel;
        [SerializeField] Button closeButton;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            AutomationUIStyles.EnsureAssets();
            EnsureUiBuilt();

            if (closeButton != null)
                closeButton.onClick.AddListener(Hide);

            Hide();
        }

        void OnDestroy()
        {
            if (closeButton != null)
                closeButton.onClick.RemoveListener(Hide);

            if (Instance == this)
                Instance = null;
        }

        public static void TryShow(SpecialBossFightResult result)
        {
            var popup = Instance ?? EnsureInstance();
            popup?.Show(result);
        }

        public static SpecialBossRewardPopupUI EnsureInstance()
        {
            if (Instance != null)
                return Instance;

            var existing = FindAnyObjectByType<SpecialBossRewardPopupUI>(FindObjectsInactive.Include);
            if (existing != null)
                return existing;

            var canvas = GameObject.Find(CanvasName);
            if (canvas == null)
                return null;

            var root = canvas.transform.Find("Root") ?? canvas.transform;
            var go = new GameObject("SpecialBossRewardPopup", typeof(RectTransform));
            go.transform.SetParent(root, false);
            go.transform.SetAsLastSibling();
            return go.AddComponent<SpecialBossRewardPopupUI>();
        }

        public void Show(SpecialBossFightResult result)
        {
            EnsureUiBuilt();
            transform.SetAsLastSibling();

            if (titleLabel != null)
            {
                titleLabel.text = result.bossType == SpecialBossType.Immortal
                    ? "Ölümsüz Colossus — Bitti"
                    : SpecialBossCatalog.GetDisplayName(result.bossType);
            }

            if (detailLabel != null)
            {
                if (result.bossType == SpecialBossType.Immortal)
                {
                    detailLabel.text = "30 sn toplam hasar: " + NumberFormatUtility.Format(result.damageDealt) +
                                       "\nÖdül hesabına eklendi.";
                }
                else if (result.playerWon)
                {
                    detailLabel.text = "Seviye " + result.bossLevel + " yenildi!";
                }
                else
                {
                    detailLabel.text = "Seviye " + result.bossLevel + " yenilmedin.\nHak harcandı, ödül yok.";
                }
            }

            if (rewardLabel != null)
            {
                if (result.bossType == SpecialBossType.Immortal)
                {
                    rewardLabel.text = result.goldReward > 0d
                        ? "+" + NumberFormatUtility.Format(result.goldReward) + " altın"
                        : "Ödül yok";
                    rewardLabel.color = AutomationUIStyles.Gold;
                }
                else if (result.playerWon && result.itemCardsReward > 0)
                {
                    rewardLabel.text = "+" + result.itemCardsReward + " eşya kartı";
                    rewardLabel.color = AutomationUIStyles.Gold;
                }
                else if (result.playerWon && result.petCardsReward > 0)
                {
                    rewardLabel.text = "+" + result.petCardsReward + " pet kartı";
                    rewardLabel.color = AutomationUIStyles.Gold;
                }
                else
                {
                    rewardLabel.text = "—";
                    rewardLabel.color = AutomationUIStyles.Subtitle;
                }
            }

            panelRoot.SetActive(true);
        }

        public void Hide()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
        }

        void EnsureUiBuilt()
        {
            if (panelRoot != null)
            {
                WireFromHierarchy();
                return;
            }

            BuildUi();
        }

        void WireFromHierarchy()
        {
            panelRoot ??= transform.Find("Overlay")?.gameObject;
            if (panelRoot == null)
                return;

            var window = panelRoot.transform.Find("Window");
            titleLabel ??= window?.Find("Title")?.GetComponent<Text>();
            detailLabel ??= window?.Find("Detail")?.GetComponent<Text>();
            rewardLabel ??= window?.Find("Reward")?.GetComponent<Text>();
            closeButton ??= window?.Find("CloseButton")?.GetComponent<Button>();
        }

        void BuildUi()
        {
            AutomationUIStyles.Stretch((RectTransform)transform);

            panelRoot = new GameObject("Overlay", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            panelRoot.transform.SetParent(transform, false);
            AutomationUIStyles.Stretch(panelRoot.GetComponent<RectTransform>());
            AutomationUIStyles.SetupImage(panelRoot.GetComponent<Image>(), AutomationUIStyles.Overlay);

            var overlayCanvas = panelRoot.AddComponent<Canvas>();
            overlayCanvas.overrideSorting = true;
            overlayCanvas.sortingOrder = 430;
            panelRoot.AddComponent<GraphicRaycaster>();

            var window = new GameObject("Window", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup));
            window.transform.SetParent(panelRoot.transform, false);
            var windowRect = window.GetComponent<RectTransform>();
            windowRect.anchorMin = new Vector2(0.5f, 0.5f);
            windowRect.anchorMax = new Vector2(0.5f, 0.5f);
            windowRect.pivot = new Vector2(0.5f, 0.5f);
            windowRect.sizeDelta = new Vector2(520f, 320f);
            AutomationUIStyles.SetupImage(window.GetComponent<Image>(), AutomationUIStyles.WindowBg);

            var vlg = window.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(24, 24, 22, 22);
            vlg.spacing = 14;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            titleLabel = CreateBlock(window.transform, "Title", 28, AutomationUIStyles.Gold, 40f, FontStyle.Bold);
            detailLabel = CreateBlock(window.transform, "Detail", 19, Color.white, 72f, FontStyle.Normal);
            detailLabel.alignment = TextAnchor.MiddleCenter;
            rewardLabel = CreateBlock(window.transform, "Reward", 36, AutomationUIStyles.Gold, 52f, FontStyle.Bold);
            rewardLabel.alignment = TextAnchor.MiddleCenter;

            var closeGo = new GameObject("CloseButton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            closeGo.transform.SetParent(window.transform, false);
            closeGo.GetComponent<LayoutElement>().preferredHeight = 48f;
            AutomationUIStyles.SetupImage(closeGo.GetComponent<Image>(), AutomationUIStyles.BuyReady);
            AutomationUIStyles.SetupButton(closeGo, AutomationUIStyles.BuyReady, AutomationUIStyles.BuyReady * 1.08f);
            closeButton = closeGo.GetComponent<Button>();
            var closeLabel = AutomationUIStyles.CreateText(closeGo.transform, "Label", 20, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(closeLabel.GetComponent<RectTransform>());
            closeLabel.text = "Tamam";
        }

        static Text CreateBlock(Transform parent, string name, int size, Color color, float height, FontStyle style)
        {
            var text = AutomationUIStyles.CreateText(parent, name, size, TextAnchor.MiddleLeft, color, style);
            var le = text.gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight = height;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            return text;
        }
    }
}
