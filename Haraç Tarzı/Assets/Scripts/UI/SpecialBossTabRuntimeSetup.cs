using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    /// <summary>
    /// Sahnedeki sekme navigasyonuna Özel Boss sekmesini çalışma anında ekler.
    /// </summary>
    [DefaultExecutionOrder(45)]
    public class SpecialBossTabRuntimeSetup : MonoBehaviour
    {
        void Start()
        {
            var root = transform;
            var content = root.Find("TabContentArea");
            if (content == null)
                return;

            if (content.Find("Tab_SpecialBoss") == null)
                CreateSpecialBossPanel(content);

            var bar = root.Find("TabBar");
            if (bar != null && bar.Find("TabBtn_SpecialBoss") == null)
                CreateSpecialBossTabButton(bar, content);

            var manager = root.GetComponent<GameTabManager>();
            manager?.RefreshTabWiring();
        }

        static void CreateSpecialBossPanel(Transform content)
        {
            var panel = new GameObject("Tab_SpecialBoss", typeof(RectTransform));
            panel.transform.SetParent(content, false);
            AutomationUIStyles.EnsureAssets();
            AutomationUIStyles.Stretch(panel.GetComponent<RectTransform>());
            panel.SetActive(false);
            panel.AddComponent<SpecialBossTabUI>().BuildNow();
        }

        static void CreateSpecialBossTabButton(Transform bar, Transform content)
        {
            AutomationUIStyles.EnsureAssets();

            var btnGo = new GameObject("TabBtn_SpecialBoss", typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            btnGo.transform.SetParent(bar, false);

            var le = btnGo.GetComponent<LayoutElement>();
            le.flexibleWidth = 1f;
            le.minHeight = 100f;

            var bg = btnGo.GetComponent<Image>();
            AutomationUIStyles.SetupImage(bg, new Color(0.12f, 0.15f, 0.22f, 1f));
            AutomationUIStyles.SetupButton(btnGo, new Color(0.12f, 0.15f, 0.22f, 1f), new Color(0.18f, 0.22f, 0.32f, 1f));

            var text = AutomationUIStyles.CreateText(btnGo.transform, "Label", 20, TextAnchor.MiddleCenter,
                new Color(0.72f, 0.76f, 0.84f, 1f), FontStyle.Normal);
            AutomationUIStyles.Stretch(text.GetComponent<RectTransform>());
            text.text = "Boss";

            var tabButton = btnGo.AddComponent<GameTabButton>();
            tabButton.Configure(GameTabId.SpecialBoss, "Boss");
        }
    }
}
