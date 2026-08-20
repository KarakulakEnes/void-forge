#if UNITY_EDITOR
using IdleGame.Units;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.Editor
{
    public static class IdleGameIncomeRowLayoutFix
    {
        [MenuItem("Idle Game/Fix Income Row Text Layout")]
        public static void FixAllRows()
        {
            var units = Object.FindObjectsByType<IncomeUnit>(FindObjectsInactive.Include);
            var fixedCount = 0;

            foreach (var unit in units)
            {
                var center = unit.transform.Find("CenterColumn");
                if (center == null)
                    continue;

                FixText(center, "RowNameText", 0.54f, 1f, 20);

                var slider = center.GetComponentInChildren<Slider>(true);
                if (slider != null)
                {
                    var bar = slider.GetComponent<RectTransform>();
                    bar.anchorMin = new Vector2(0f, 0f);
                    bar.anchorMax = new Vector2(1f, 0.52f);
                    bar.anchoredPosition = Vector2.zero;
                    bar.sizeDelta = Vector2.zero;
                    bar.offsetMin = Vector2.zero;
                    bar.offsetMax = Vector2.zero;

                    var reward = center.Find("RewardText") ?? slider.transform.Find("RewardText");
                    if (reward != null)
                    {
                        reward.SetParent(slider.transform, false);
                        Stretch(reward as RectTransform);
                        var rewardText = reward.GetComponent<Text>();
                        if (rewardText != null)
                        {
                            rewardText.alignment = TextAnchor.MiddleCenter;
                            rewardText.horizontalOverflow = HorizontalWrapMode.Wrap;
                            rewardText.fontSize = 28;
                            rewardText.fontStyle = FontStyle.Bold;
                            rewardText.color = new Color(1f, 0.9f, 0.38f, 1f);
                            rewardText.raycastTarget = false;
                            Undo.RecordObject(rewardText, "Fix Row Text Layout");

                            var so = new SerializedObject(unit);
                            so.FindProperty("rewardLabel").objectReferenceValue = rewardText;
                            so.ApplyModifiedPropertiesWithoutUndo();
                        }

                        reward.SetAsLastSibling();
                        Undo.RecordObject(reward, "Fix Row Text Layout");
                    }
                }

                EnsureRowName(center, unit);
                WireRowName(unit, center);
                fixedCount++;
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log($"Kazanç satırı düzeni düzeltildi ({fixedCount} satır).");
        }

        static void EnsureRowName(Transform center, IncomeUnit unit)
        {
            if (center.Find("RowNameText") != null)
                return;

            var reward = center.GetComponentInChildren<Text>(true);
            var font = reward != null ? reward.font : null;
            var go = new GameObject("RowNameText", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(center, false);
            var text = go.GetComponent<Text>();
            text.font = font;
            text.fontSize = 20;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.color = new Color(0.82f, 0.87f, 0.95f, 1f);
            text.text = "Row";
            Undo.RegisterCreatedObjectUndo(go, "Row Name Text");
        }

        static void WireRowName(IncomeUnit unit, Transform center)
        {
            var rowName = center.Find("RowNameText")?.GetComponent<Text>();
            if (rowName == null)
                return;

            var so = new SerializedObject(unit);
            so.FindProperty("rowNameLabel").objectReferenceValue = rowName;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static void FixText(Transform center, string name, float minY, float maxY, int fontSize)
        {
            var t = center.Find(name);
            if (t == null)
                return;

            var rect = t.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, minY);
            rect.anchorMax = new Vector2(1f, maxY);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var text = t.GetComponent<Text>();
            if (text == null)
                return;

            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.fontSize = fontSize;
            Undo.RecordObject(rect, "Fix Row Text Layout");
            Undo.RecordObject(text, "Fix Row Text Layout");
        }

        static void Stretch(RectTransform rect)
        {
            if (rect == null)
                return;

            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
#endif
