using System.Collections;
using IdleGame.Core;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class OfflineEarningsPopupUI : MonoBehaviour
    {
        public static OfflineEarningsPopupUI Instance { get; private set; }

        const string CanvasName = "IdleGameCanvas";
        const float ShowDuration = 5f;
        const int UiVersion = 2;

        [SerializeField] int builtUiVersion;
        [SerializeField] GameObject panelRoot;
        [SerializeField] Text titleText;
        [SerializeField] Text timeText;
        [SerializeField] Text amountText;
        [SerializeField] Text hintText;
        [SerializeField] Button dismissButton;

        Coroutine showRoutine;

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

            if (dismissButton != null)
                dismissButton.onClick.AddListener(Hide);

            Hide();
        }

        void OnDestroy()
        {
            if (dismissButton != null)
                dismissButton.onClick.RemoveListener(Hide);

            if (Instance == this)
                Instance = null;
        }

        void EnsureUiBuilt()
        {
            if (panelRoot != null && builtUiVersion >= UiVersion)
                return;

            if (panelRoot != null)
                DestroyImmediate(panelRoot);

            panelRoot = null;
            titleText = null;
            timeText = null;
            amountText = null;
            hintText = null;
            dismissButton = null;

            BuildUi();
            builtUiVersion = UiVersion;
        }

        public static void TryShow(double earnings, double awaySeconds)
        {
            if (earnings <= 0 || awaySeconds < 1)
                return;

            var popup = Instance;
            if (popup == null)
                popup = EnsureInstance();

            popup?.Show(earnings, awaySeconds);
        }

        public static OfflineEarningsPopupUI EnsureInstance()
        {
            if (Instance != null)
                return Instance;

            var existing = FindAnyObjectByType<OfflineEarningsPopupUI>();
            if (existing != null)
                return existing;

            var canvas = GameObject.Find(CanvasName);
            if (canvas == null)
                return null;

            var root = canvas.transform.Find("Root") ?? canvas.transform;
            var go = new GameObject("OfflineEarningsPopup", typeof(RectTransform));
            go.transform.SetParent(root, false);
            go.transform.SetAsLastSibling();
            return go.AddComponent<OfflineEarningsPopupUI>();
        }

        public void Show(double earnings, double awaySeconds)
        {
            EnsureUiBuilt();

            if (titleText != null)
                titleText.text = "AFK Kazancı";
            if (timeText != null)
                timeText.text = "Yokluğunuz: " + FormatAwayTime(awaySeconds);
            if (amountText != null)
                amountText.text = "+" + NumberFormatUtility.Format(earnings) + " altın";
            if (hintText != null)
                hintText.text = "Aktif oyunda tam kazanç alırsınız";

            transform.SetAsLastSibling();

            if (showRoutine != null)
                StopCoroutine(showRoutine);

            showRoutine = StartCoroutine(ShowRoutine());
        }

        void Hide()
        {
            if (showRoutine != null)
            {
                StopCoroutine(showRoutine);
                showRoutine = null;
            }

            if (panelRoot != null)
                panelRoot.SetActive(false);
        }

        IEnumerator ShowRoutine()
        {
            panelRoot.SetActive(true);

            var panelRect = panelRoot.GetComponent<RectTransform>();
            var canvasGroup = panelRoot.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = panelRoot.AddComponent<CanvasGroup>();

            canvasGroup.alpha = 0f;
            panelRect.localScale = Vector3.one * 0.9f;

            var t = 0f;
            const float fadeIn = 0.28f;
            while (t < fadeIn)
            {
                t += Time.unscaledDeltaTime;
                var k = Mathf.Clamp01(t / fadeIn);
                canvasGroup.alpha = k;
                panelRect.localScale = Vector3.one * Mathf.Lerp(0.9f, 1f, k);
                yield return null;
            }

            canvasGroup.alpha = 1f;
            panelRect.localScale = Vector3.one;

            yield return new WaitForSecondsRealtime(ShowDuration);

            t = 0f;
            const float fadeOut = 0.22f;
            while (t < fadeOut)
            {
                t += Time.unscaledDeltaTime;
                canvasGroup.alpha = 1f - Mathf.Clamp01(t / fadeOut);
                yield return null;
            }

            panelRoot.SetActive(false);
            showRoutine = null;
        }

        static string FormatAwayTime(double seconds)
        {
            if (seconds < 60)
                return Mathf.CeilToInt((float)seconds) + " sn";

            if (seconds < 3600)
            {
                var minutes = Mathf.FloorToInt((float)seconds / 60f);
                var secs = Mathf.FloorToInt((float)seconds % 60f);
                return secs > 0 ? minutes + " dk " + secs + " sn" : minutes + " dk";
            }

            var hours = Mathf.FloorToInt((float)seconds / 3600f);
            var mins = Mathf.FloorToInt((float)seconds % 3600f / 60f);
            return mins > 0 ? hours + " sa " + mins + " dk" : hours + " sa";
        }

        void BuildUi()
        {
            var rect = GetComponent<RectTransform>();
            if (rect == null)
                rect = gameObject.AddComponent<RectTransform>();

            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -16f);
            rect.sizeDelta = new Vector2(560f, 230f);

            panelRoot = new GameObject("Panel", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            panelRoot.transform.SetParent(transform, false);

            var panelRect = panelRoot.GetComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            var panelCanvas = panelRoot.AddComponent<Canvas>();
            panelCanvas.overrideSorting = true;
            panelCanvas.sortingOrder = 400;
            panelRoot.AddComponent<GraphicRaycaster>();

            AutomationUIStyles.SetupImage(panelRoot.GetComponent<Image>(), AutomationUIStyles.WindowBg);

            var border = new GameObject("Border", typeof(RectTransform), typeof(Image));
            border.transform.SetParent(panelRoot.transform, false);
            var borderRect = border.GetComponent<RectTransform>();
            AutomationUIStyles.Stretch(borderRect);
            borderRect.offsetMin = new Vector2(3, 3);
            borderRect.offsetMax = new Vector2(-3, -3);
            AutomationUIStyles.SetupImage(border.GetComponent<Image>(), AutomationUIStyles.WindowBorder);

            var accent = new GameObject("Accent", typeof(RectTransform), typeof(Image));
            accent.transform.SetParent(panelRoot.transform, false);
            var accentRect = accent.GetComponent<RectTransform>();
            accentRect.anchorMin = new Vector2(0f, 1f);
            accentRect.anchorMax = new Vector2(1f, 1f);
            accentRect.pivot = new Vector2(0.5f, 1f);
            accentRect.sizeDelta = new Vector2(0f, 5f);
            AutomationUIStyles.SetupImage(accent.GetComponent<Image>(), AutomationUIStyles.Gold);

            titleText = CreateLabel(panelRoot.transform, "Title", 30, Color.white, FontStyle.Bold);
            PlaceTopBand(titleText.rectTransform, 18f, 40f);

            timeText = CreateLabel(panelRoot.transform, "Time", 22, AutomationUIStyles.Subtitle);
            PlaceTopBand(timeText.rectTransform, 58f, 30f);

            amountText = CreateLabel(panelRoot.transform, "Amount", 44, AutomationUIStyles.Gold, FontStyle.Bold);
            PlaceTopBand(amountText.rectTransform, 92f, 52f);
            AddTextOutline(amountText, new Color(0.05f, 0.05f, 0.08f, 0.95f), new Vector2(2f, -2f));

            hintText = CreateLabel(panelRoot.transform, "Hint", 18, AutomationUIStyles.Subtitle);
            PlaceTopBand(hintText.rectTransform, 148f, 26f);

            var btnGo = new GameObject("Dismiss", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(panelRoot.transform, false);
            var btnRect = btnGo.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0.5f, 0f);
            btnRect.anchorMax = new Vector2(0.5f, 0f);
            btnRect.pivot = new Vector2(0.5f, 0f);
            btnRect.sizeDelta = new Vector2(200f, 44f);
            btnRect.anchoredPosition = new Vector2(0f, 14f);
            AutomationUIStyles.SetupImage(btnGo.GetComponent<Image>(), AutomationUIStyles.BuyReady);
            dismissButton = AutomationUIStyles.SetupButton(btnGo, AutomationUIStyles.BuyReady, AutomationUIStyles.BuyReady * 1.1f);

            var btnLabel = CreateLabel(btnGo.transform, "Label", 20, Color.white, FontStyle.Bold);
            AutomationUIStyles.Stretch(btnLabel.rectTransform);
            btnLabel.text = "Tamam";
        }

        static Text CreateLabel(Transform parent, string name, int fontSize, Color color, FontStyle style = FontStyle.Normal)
        {
            var text = AutomationUIStyles.CreateText(parent, name, fontSize, TextAnchor.MiddleCenter, color, style);
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.resizeTextForBestFit = false;
            return text;
        }

        static void PlaceTopBand(RectTransform rect, float topOffset, float height)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(-48f, height);
            rect.anchoredPosition = new Vector2(0f, -topOffset);
        }

        static void AddTextOutline(Text text, Color color, Vector2 distance)
        {
            var outline = text.gameObject.GetComponent<Outline>();
            if (outline == null)
                outline = text.gameObject.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = distance;
        }
    }
}
