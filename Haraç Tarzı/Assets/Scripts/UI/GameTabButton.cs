using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class GameTabButton : MonoBehaviour
    {
        [SerializeField] GameTabId tabId;
        [SerializeField] Button button;
        [SerializeField] Image background;
        [SerializeField] Text label;

        static readonly Color SelectedBg = new(0.22f, 0.34f, 0.52f, 1f);
        static readonly Color NormalBg = new(0.12f, 0.15f, 0.22f, 1f);
        static readonly Color SelectedLabel = new(0.98f, 0.86f, 0.42f, 1f);
        static readonly Color NormalLabel = new(0.72f, 0.76f, 0.84f, 1f);

        public GameTabId TabId => tabId;

        void Awake()
        {
            if (button == null)
                button = GetComponent<Button>();

            button.onClick.AddListener(OnClicked);
        }

        void OnDestroy()
        {
            if (button != null)
                button.onClick.RemoveListener(OnClicked);
        }

        void OnClicked()
        {
            GameTabManager.Instance?.SelectTab(tabId);
        }

        public void Configure(GameTabId id, string text)
        {
            tabId = id;
            if (label != null)
                label.text = text;
        }

        public void SetSelected(bool selected)
        {
            if (background != null)
            {
                // Özel sprite varsa Image.color sprite'ı boyar; beyaz = orijinal görünüm.
                background.color = background.sprite != null
                    ? Color.white
                    : selected ? SelectedBg : NormalBg;
            }

            if (label != null)
            {
                label.color = selected ? SelectedLabel : NormalLabel;
                label.fontStyle = selected ? FontStyle.Bold : FontStyle.Normal;
            }
        }
    }
}
