using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public static class PanelListScroll
    {
        public static void EnsureConfigured(Transform panelRoot, ref Transform rowListParent)
        {
            if (panelRoot == null)
                return;

            var scroll = panelRoot.Find("Window/Scroll");
            if (scroll == null)
                return;

            var scrollRect = scroll.GetComponent<ScrollRect>();
            if (scrollRect == null)
                return;

            var viewport = scroll.Find("Viewport") as RectTransform;
            Transform content;

            if (viewport == null)
            {
                content = scroll.Find("Content");
                if (content == null)
                    return;

                var viewportGo = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
                viewport = viewportGo.GetComponent<RectTransform>();
                viewport.SetParent(scroll, false);
                viewport.SetAsFirstSibling();
                AutomationUIStyles.Stretch(viewport);

                content.SetParent(viewport, false);
                ConfigureContentRect(content as RectTransform);

                scrollRect.viewport = viewport;
                scrollRect.content = content as RectTransform;
            }
            else
            {
                if (viewport.GetComponent<RectMask2D>() == null)
                    viewport.gameObject.AddComponent<RectMask2D>();

                content = viewport.Find("Content");
                if (content == null)
                    content = scroll.Find("Content");

                scrollRect.viewport = viewport;
                if (content is RectTransform contentRect)
                    scrollRect.content = contentRect;
            }

            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;

            if (content != null)
                rowListParent = content;
        }

        public static RectTransform CreateScrollArea(Transform windowParent)
        {
            var scrollGo = new GameObject("Scroll", typeof(RectTransform), typeof(ScrollRect), typeof(Image));
            scrollGo.transform.SetParent(windowParent, false);
            var scrollTransform = scrollGo.GetComponent<RectTransform>();
            scrollTransform.anchorMin = Vector2.zero;
            scrollTransform.anchorMax = Vector2.one;
            scrollTransform.offsetMin = new Vector2(16, 16);
            scrollTransform.offsetMax = new Vector2(-16, -104);
            AutomationUIStyles.SetupImage(scrollGo.GetComponent<Image>(), AutomationUIStyles.ScrollBg);

            var viewportGo = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D));
            viewportGo.transform.SetParent(scrollGo.transform, false);
            var viewport = viewportGo.GetComponent<RectTransform>();
            AutomationUIStyles.Stretch(viewport);

            var contentGo = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentGo.transform.SetParent(viewportGo.transform, false);
            var contentRect = contentGo.GetComponent<RectTransform>();
            ConfigureContentRect(contentRect);

            var vlg = contentGo.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 10;
            vlg.padding = new RectOffset(6, 6, 6, 12);
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            contentGo.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.content = contentRect;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.viewport = viewport;
            scroll.movementType = ScrollRect.MovementType.Clamped;

            return contentRect;
        }

        static void ConfigureContentRect(RectTransform contentRect)
        {
            if (contentRect == null)
                return;

            contentRect.anchorMin = new Vector2(0f, 1f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.anchoredPosition = Vector2.zero;
            contentRect.sizeDelta = Vector2.zero;
        }
    }
}
