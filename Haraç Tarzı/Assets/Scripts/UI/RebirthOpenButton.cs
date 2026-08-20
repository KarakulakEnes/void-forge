using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class RebirthOpenButton : MonoBehaviour
    {
        [SerializeField] RebirthPanelUI panel;

        Button button;

        void Awake()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(OnClick);
            ResolvePanel();
            ApplyLevelButtonIcon();
        }

        void ApplyLevelButtonIcon()
        {
            var icon = transform.Find("Icon")?.GetComponent<Text>();
            if (icon != null)
                icon.text = "★";
        }

        void OnDestroy()
        {
            if (button != null)
                button.onClick.RemoveListener(OnClick);
        }

        void ResolvePanel()
        {
            if (panel != null)
                return;

            panel = FindAnyObjectByType<RebirthPanelUI>(FindObjectsInactive.Include);
        }

        void OnClick()
        {
            if (panel == null)
                panel = RebirthPanelUI.EnsureInstance();

            panel?.Toggle();
        }
    }
}
