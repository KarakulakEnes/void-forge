using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class ArmyUpgradeMultiplierBarUI : MonoBehaviour
    {
        Button[] optionButtons;
        Image[] optionImages;
        Text[] optionLabels;

        void Awake()
        {
            AutomationUIStyles.EnsureAssets();
            EnsureBuilt();
            RefreshSelection();
        }

        void OnEnable()
        {
            EnsureBuilt();
            ArmyUpgradeBatchSettings.OnChanged += RefreshSelection;
            RefreshSelection();
        }

        void OnDisable()
        {
            ArmyUpgradeBatchSettings.OnChanged -= RefreshSelection;
        }

        public void EnsureBuilt()
        {
            if (transform.Find("Options") == null)
                BuildHierarchy();
            else
                WireFromHierarchy();

            BindButtonListeners();
            RefreshSelection();
        }

        void BuildHierarchy()
        {
            var le = GetComponent<LayoutElement>() ?? gameObject.AddComponent<LayoutElement>();
            le.preferredHeight = 44f;
            le.minHeight = 44f;

            if (transform.Find("Title") == null)
            {
                var title = AutomationUIStyles.CreateText(transform, "Title", 16, TextAnchor.MiddleLeft, AutomationUIStyles.Subtitle);
                var titleLe = title.gameObject.AddComponent<LayoutElement>();
                titleLe.preferredWidth = 88f;
                titleLe.minWidth = 88f;
                title.text = "Geliştirme";
            }

            var options = new GameObject("Options", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            options.transform.SetParent(transform, false);
            var optionsLe = options.GetComponent<LayoutElement>();
            optionsLe.flexibleWidth = 1f;
            var hlg = options.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            var count = ArmyUpgradeBatchSettings.Multipliers.Length;
            optionButtons = new Button[count];
            optionImages = new Image[count];
            optionLabels = new Text[count];

            for (var i = 0; i < count; i++)
            {
                var mult = ArmyUpgradeBatchSettings.Multipliers[i];
                var go = new GameObject("Opt_" + mult, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
                go.transform.SetParent(options.transform, false);

                optionImages[i] = go.GetComponent<Image>();
                optionButtons[i] = AutomationUIStyles.SetupButton(go, AutomationUIStyles.BadgeBg, AutomationUIStyles.BuyReady);
                optionLabels[i] = AutomationUIStyles.CreateText(go.transform, "Label", 18, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
                AutomationUIStyles.Stretch(optionLabels[i].rectTransform);
                optionLabels[i].text = mult + "x";
                optionLabels[i].raycastTarget = false;
            }

            if (GetComponent<HorizontalLayoutGroup>() == null)
            {
                var rootHlg = gameObject.AddComponent<HorizontalLayoutGroup>();
                rootHlg.spacing = 8;
                rootHlg.padding = new RectOffset(0, 0, 4, 4);
                rootHlg.childControlWidth = true;
                rootHlg.childControlHeight = true;
                rootHlg.childForceExpandWidth = false;
                rootHlg.childForceExpandHeight = true;
            }
        }

        void WireFromHierarchy()
        {
            var options = transform.Find("Options");
            if (options == null)
                return;

            var count = ArmyUpgradeBatchSettings.Multipliers.Length;
            optionButtons = new Button[count];
            optionImages = new Image[count];
            optionLabels = new Text[count];

            for (var i = 0; i < count; i++)
            {
                var mult = ArmyUpgradeBatchSettings.Multipliers[i];
                var child = options.Find("Opt_" + mult);
                if (child == null)
                    continue;

                optionButtons[i] = child.GetComponent<Button>();
                optionImages[i] = child.GetComponent<Image>();
                optionLabels[i] = child.Find("Label")?.GetComponent<Text>();
                if (optionLabels[i] != null)
                    optionLabels[i].raycastTarget = false;
            }
        }

        void BindButtonListeners()
        {
            if (optionButtons == null)
                WireFromHierarchy();

            if (optionButtons == null)
                return;

            for (var i = 0; i < optionButtons.Length; i++)
            {
                var button = optionButtons[i];
                if (button == null)
                    continue;

                button.onClick.RemoveAllListeners();
                var index = i;
                button.onClick.AddListener(() => OnOptionClicked(index));
            }
        }

        void OnOptionClicked(int index)
        {
            ArmyUpgradeBatchSettings.SetSelectedIndex(index);
            RefreshSelection();
        }

        void RefreshSelection()
        {
            if (optionButtons == null && transform.Find("Options") != null)
                WireFromHierarchy();

            if (optionButtons == null)
                return;

            var selected = ArmyUpgradeBatchSettings.SelectedIndex;
            for (var i = 0; i < optionButtons.Length; i++)
            {
                if (optionButtons[i] == null)
                    continue;

                var on = i == selected;
                if (optionImages[i] != null)
                    optionImages[i].color = on ? AutomationUIStyles.BuyReady : AutomationUIStyles.BadgeBg;
                if (optionLabels[i] != null)
                    optionLabels[i].color = on ? Color.white : AutomationUIStyles.Subtitle;
            }
        }
    }
}
