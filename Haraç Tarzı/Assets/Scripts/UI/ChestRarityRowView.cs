using IdleGame.Army;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public sealed class ChestRarityRowView
    {
        public RectTransform Root { get; }

        readonly Image icon;
        readonly Text nameLabel;
        readonly Text percentLabel;

        public ChestRarityRowView(GameObject root)
        {
            Root = root.GetComponent<RectTransform>();

            var iconTr = root.transform.Find("Icon");
            var nameTr = root.transform.Find("Name");
            var percentTr = root.transform.Find("Percent");

            if (iconTr != null)
                icon = iconTr.GetComponent<Image>();
            if (nameTr != null)
                nameLabel = nameTr.GetComponent<Text>();
            if (percentTr != null)
                percentLabel = percentTr.GetComponent<Text>();

            if (icon != null && nameLabel != null && percentLabel != null)
                return;

            var hlg = root.GetComponent<HorizontalLayoutGroup>() ?? root.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;
            hlg.padding = new RectOffset(4, 4, 2, 2);

            if (icon == null)
            {
                var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                iconGo.transform.SetParent(root.transform, false);
                var iconLe = iconGo.GetComponent<LayoutElement>();
                iconLe.preferredWidth = 28f;
                iconLe.preferredHeight = 28f;
                iconLe.minWidth = 28f;
                iconLe.minHeight = 28f;
                icon = iconGo.GetComponent<Image>();
                AutomationUIStyles.SetupImage(icon, Color.white);
            }

            if (nameLabel == null)
            {
                nameLabel = AutomationUIStyles.CreateText(root.transform, "Name", 16, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
                var nameLe = nameLabel.gameObject.AddComponent<LayoutElement>();
                nameLe.flexibleWidth = 1f;
                nameLe.preferredHeight = 28f;
            }

            if (percentLabel == null)
            {
                percentLabel = AutomationUIStyles.CreateText(root.transform, "Percent", 16, TextAnchor.MiddleRight, AutomationUIStyles.Subtitle, FontStyle.Bold);
                var pctLe = percentLabel.gameObject.AddComponent<LayoutElement>();
                pctLe.preferredWidth = 72f;
                pctLe.minWidth = 72f;
                pctLe.preferredHeight = 28f;
            }
        }

        public void Apply(ChestRarityDisplayEntry entry)
        {
            if (nameLabel == null || percentLabel == null)
                return;

            var color = ItemRarityCatalog.GetColor(entry.rarity);
            if (icon != null)
            {
                var sprite = ItemRarityIconSet.GetIcon(entry.rarity);
                if (sprite != null)
                {
                    icon.sprite = sprite;
                    icon.color = Color.white;
                    icon.preserveAspect = true;
                }
                else
                {
                    icon.sprite = null;
                    icon.color = color;
                }
            }

            nameLabel.text = ItemRarityCatalog.GetDisplayName(entry.rarity);
            nameLabel.color = color;
            percentLabel.text = ChestRarityDisplayUtility.FormatWeight(entry.weightPercent, entry.isActiveDrop);
            percentLabel.color = entry.isActiveDrop ? Color.white : AutomationUIStyles.Subtitle;
        }
    }
}
