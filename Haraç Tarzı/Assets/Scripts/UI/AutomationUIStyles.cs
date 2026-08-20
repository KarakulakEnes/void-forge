using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public static class AutomationUIStyles
    {
        public static readonly Color Gold = new(0.95f, 0.78f, 0.28f, 1f);
        public static readonly Color GoldDim = new(0.95f, 0.78f, 0.28f, 0.35f);
        public static readonly Color Overlay = new(0.02f, 0.04f, 0.1f, 0.82f);
        public static readonly Color WindowBg = new(0.11f, 0.13f, 0.2f, 0.98f);
        public static readonly Color WindowBorder = new(0.28f, 0.32f, 0.45f, 1f);
        public static readonly Color HeaderBg = new(0.14f, 0.17f, 0.26f, 1f);
        public static readonly Color ScrollBg = new(0.08f, 0.1f, 0.15f, 1f);
        public static readonly Color CardBg = new(0.15f, 0.18f, 0.26f, 1f);
        public static readonly Color CardBorder = new(0.24f, 0.28f, 0.38f, 1f);
        public static readonly Color CardOwned = new(0.14f, 0.24f, 0.18f, 1f);
        public static readonly Color Subtitle = new(0.65f, 0.7f, 0.8f, 1f);
        public static readonly Color BuyReady = new(0.22f, 0.52f, 0.88f, 1f);
        public static readonly Color BuyOwned = new(0.28f, 0.62f, 0.38f, 1f);
        public static readonly Color BuyLocked = new(0.22f, 0.24f, 0.3f, 0.85f);
        public static readonly Color BadgeBg = new(0.2f, 0.24f, 0.34f, 1f);
        public static readonly Color CloseBtn = new(0.45f, 0.18f, 0.2f, 1f);
        public static readonly Color OpenBtn = new(0.18f, 0.22f, 0.34f, 1f);

        public static Font Font;
        public static Sprite Sprite;

        public static void EnsureAssets()
        {
            if (Font == null)
            {
                Font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (Font == null)
                    Font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            if (Sprite != null)
                return;

            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            Sprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 100f);
        }

        public static void SetupImage(Image image, Color color)
        {
            EnsureAssets();
            image.sprite = Sprite;
            image.type = Image.Type.Simple;
            image.color = color;
        }

        public static Text CreateText(Transform parent, string name, int size, TextAnchor align, Color color, FontStyle style = FontStyle.Normal)
        {
            EnsureAssets();
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var text = go.AddComponent<Text>();
            text.font = Font;
            text.fontSize = size;
            text.fontStyle = style;
            text.alignment = align;
            text.color = color;
            text.supportRichText = false;
            return text;
        }

        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        public static Button SetupButton(GameObject go, Color normal, Color highlight)
        {
            var button = go.GetComponent<Button>();
            var colors = button.colors;
            colors.normalColor = normal;
            colors.highlightedColor = highlight;
            colors.pressedColor = normal * 0.85f;
            colors.disabledColor = BuyLocked;
            button.colors = colors;
            return button;
        }
    }
}
