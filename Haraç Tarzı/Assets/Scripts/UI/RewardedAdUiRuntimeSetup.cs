using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    /// <summary>
    /// Sahneye reklam butonu eklenmemişse oyun başında oluşturur (editör menüsüne gerek kalmadan).
    /// </summary>
    [DefaultExecutionOrder(50)]
    public class RewardedAdUiRuntimeSetup : MonoBehaviour
    {
        const float ButtonSize = 64f;
        const float TopInset = 20f;

        void Start()
        {
            var root = transform;
            RemoveLegacyEconomyPanel(root);

            var panel = EnsurePanel(root);
            if (panel == null)
                return;

            panel.BuildNow();

            var button = root.Find("AdRewardButton");
            if (button == null)
            {
                button = CreateOpenButton(root, panel).transform;
                PlaceTopLeft(button);
            }

            WireOpenButton(button, panel);

            var tabManager = root.GetComponent<GameTabManager>();
            tabManager?.RefreshEconomyChrome();
        }

        static void RemoveLegacyEconomyPanel(Transform root)
        {
            var legacy = root.Find("TabContentArea/Tab_Economy/RewardedAdPanel");
            if (legacy != null)
                Destroy(legacy.gameObject);
        }

        static RewardedAdPopupUI EnsurePanel(Transform root)
        {
            var existing = root.Find("RewardedAdPanel");
            if (existing != null)
            {
                var ui = existing.GetComponent<RewardedAdPopupUI>();
                return ui != null ? ui : existing.gameObject.AddComponent<RewardedAdPopupUI>();
            }

            var panelGo = new GameObject("RewardedAdPanel", typeof(RectTransform));
            panelGo.transform.SetParent(root, false);
            panelGo.transform.SetAsLastSibling();
            return panelGo.AddComponent<RewardedAdPopupUI>();
        }

        static GameObject CreateOpenButton(Transform root, RewardedAdPopupUI panel)
        {
            AutomationUIStyles.EnsureAssets();

            var btnGo = new GameObject("AdRewardButton", typeof(RectTransform), typeof(Image), typeof(Button));
            btnGo.transform.SetParent(root, false);

            AutomationUIStyles.SetupImage(btnGo.GetComponent<Image>(), new Color(0.2f, 0.38f, 0.28f, 1f));
            AutomationUIStyles.SetupButton(btnGo, new Color(0.2f, 0.38f, 0.28f, 1f), new Color(0.26f, 0.48f, 0.34f, 1f));

            var label = AutomationUIStyles.CreateText(btnGo.transform, "Icon", 28, TextAnchor.MiddleCenter, AutomationUIStyles.Gold, FontStyle.Bold);
            AutomationUIStyles.Stretch(label.GetComponent<RectTransform>());
            label.text = "▶";

            btnGo.AddComponent<RewardedAdOpenButton>();
            WireOpenButton(btnGo.transform, panel);
            return btnGo;
        }

        static void WireOpenButton(Transform buttonTransform, RewardedAdPopupUI panel)
        {
            var open = buttonTransform.GetComponent<RewardedAdOpenButton>();
            open?.SetPanel(panel);
        }

        static void PlaceTopLeft(Transform target)
        {
            var rect = target.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.sizeDelta = new Vector2(ButtonSize, ButtonSize);
            rect.anchoredPosition = new Vector2(TopInset, -TopInset);
        }
    }
}
