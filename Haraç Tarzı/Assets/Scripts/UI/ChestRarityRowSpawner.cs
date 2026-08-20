using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public static class ChestRarityRowSpawner
    {
        public static RectTransform ResolveTemplate(RectTransform explicitTemplate, Transform rowListParent, IReadOnlyList<ChestRarityRowView> existingRows)
        {
            if (explicitTemplate != null)
                return explicitTemplate;

            if (existingRows != null && existingRows.Count > 0 && existingRows[0].Root != null)
                return existingRows[0].Root;

            if (rowListParent != null && rowListParent.childCount > 0)
                return rowListParent.GetChild(0) as RectTransform;

            return FindPanelRowTemplate();
        }

        public static RectTransform FindPanelRowTemplate()
        {
            var panel = Object.FindAnyObjectByType<ChestRarityPanelUI>(FindObjectsInactive.Include);
            return panel != null ? panel.GetRowTemplate() : null;
        }

        public static GameObject CreateRow(Transform parent, RectTransform template, string rowName)
        {
            if (template != null)
            {
                var clone = Object.Instantiate(template.gameObject, parent);
                clone.name = rowName;
                clone.SetActive(true);
                return clone;
            }

            var rowGo = new GameObject(rowName, typeof(RectTransform), typeof(LayoutElement));
            rowGo.transform.SetParent(parent, false);
            rowGo.GetComponent<LayoutElement>().preferredHeight = 34f;
            return rowGo;
        }
    }
}
