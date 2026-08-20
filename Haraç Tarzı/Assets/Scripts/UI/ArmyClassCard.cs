using System;
using IdleGame.Army;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class ArmyClassCard : MonoBehaviour
    {
        [SerializeField] Image cardBackground;
        [SerializeField] Image portraitBackground;
        [SerializeField] Image accentBar;
        [SerializeField] Text iconLabel;
        [SerializeField] Text nameLabel;
        [SerializeField] Text summaryLabel;
        [SerializeField] Button button;

        [SerializeField] bool preserveCardVisuals = true;
        [SerializeField] bool updateIconGlyph = true;

        ArmyClassType classType;
        Action<ArmyClassType> onClicked;

        public ArmyClassType ClassType
        {
            get
            {
                TryResolveTypeFromName();
                return classType;
            }
        }

        void Awake()
        {
            TryResolveTypeFromName();
            WireFromHierarchy();
            if (!preserveCardVisuals)
                preserveCardVisuals = HasCustomCardVisuals();
        }

        bool HasCustomCardVisuals()
        {
            if (cardBackground == null || cardBackground.sprite == null)
                return false;

            AutomationUIStyles.EnsureAssets();
            return cardBackground.sprite != AutomationUIStyles.Sprite;
        }

        void WireFromHierarchy()
        {
            button ??= GetComponent<Button>();
            cardBackground ??= GetComponent<Image>();
            portraitBackground ??= transform.Find("Portrait")?.GetComponent<Image>();
            accentBar ??= transform.Find("Accent")?.GetComponent<Image>();
            iconLabel ??= transform.Find("Portrait/Icon")?.GetComponent<Text>();
            nameLabel ??= transform.Find("Name")?.GetComponent<Text>();
            summaryLabel ??= transform.Find("Summary")?.GetComponent<Text>();
        }

        void TryResolveTypeFromName()
        {
            if (!name.StartsWith("Card_"))
                return;

            if (System.Enum.TryParse(name.Substring(5), out ArmyClassType parsed))
                classType = parsed;
        }

        public void BindClick(Action<ArmyClassType> clicked)
        {
            onClicked = clicked;
            if (button == null)
                button = GetComponent<Button>();

            if (button != null)
            {
                button.onClick.RemoveListener(OnCardClicked);
                button.onClick.AddListener(OnCardClicked);
            }
        }

        public void Setup(
            ArmyClassInfo info,
            Image cardBg,
            Image portraitBg,
            Image accent,
            Text icon,
            Text name,
            Text summary,
            Button cardButton,
            Action<ArmyClassType> clicked)
        {
            classType = info.type;
            cardBackground = cardBg;
            portraitBackground = portraitBg;
            accentBar = accent;
            iconLabel = icon;
            nameLabel = name;
            summaryLabel = summary;
            button = cardButton;
            onClicked = clicked;
            preserveCardVisuals = false;
            updateIconGlyph = true;

            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(OnCardClicked);
            }

            ApplyDefaultVisuals(info);
            Refresh();
        }

        void OnDestroy()
        {
            if (button != null)
                button.onClick.RemoveListener(OnCardClicked);
        }

        void OnCardClicked()
        {
            onClicked?.Invoke(classType);
        }

        public void Refresh()
        {
            WireFromHierarchy();

            var info = ArmyClassCatalog.Get(classType);
            var stats = ArmyRosterManager.Instance != null
                ? ArmyRosterManager.Instance.GetClassStats(classType)
                : ArmyClassStatsDatabase.GetBaseStats(classType, 1);

            if (!preserveCardVisuals)
                ApplyDefaultVisuals(info);

            if (updateIconGlyph && iconLabel != null)
            {
                iconLabel.text = info.iconGlyph;
                iconLabel.color = Color.white;
            }

            var level = ArmyRosterManager.Instance != null
                ? ArmyRosterManager.Instance.GetClassLevel(classType)
                : 1;

            if (nameLabel != null)
                nameLabel.text = info.displayName + " · Sv " + level;

            if (summaryLabel != null)
                summaryLabel.text = BuildSummary(classType, stats);
        }

        void ApplyDefaultVisuals(ArmyClassInfo info)
        {
            if (cardBackground != null)
                AutomationUIStyles.SetupImage(cardBackground, AutomationUIStyles.CardBg);

            if (portraitBackground != null)
                AutomationUIStyles.SetupImage(portraitBackground, info.portraitColor);

            if (accentBar != null)
                AutomationUIStyles.SetupImage(accentBar, info.accentColor);
        }

        static string BuildSummary(ArmyClassType type, ArmyCombatStats stats)
        {
            return type switch
            {
                ArmyClassType.Tank =>
                    "Can " + ArmyStatsFormatter.FormatValue(stats.health) +
                    " · Zırh " + ArmyStatsFormatter.FormatValue(stats.armor),
                ArmyClassType.Archer =>
                    "DPS " + ArmyStatsFormatter.FormatValue(stats.dps) +
                    " · Can " + ArmyStatsFormatter.FormatValue(stats.health),
                ArmyClassType.Assassin =>
                    "DPS " + ArmyStatsFormatter.FormatValue(stats.dps) +
                    " · Krit " + ArmyStatsFormatter.FormatPercent(stats.critChance),
                ArmyClassType.Support =>
                    "Ordu " + ArmyStatsFormatter.FormatSignedPercent(stats.statBonusPercent) +
                    " Can/Zırh/DPS · İyileşme " + ArmyStatsFormatter.FormatPercent(stats.healChance),
                _ => string.Empty
            };
        }
    }
}
