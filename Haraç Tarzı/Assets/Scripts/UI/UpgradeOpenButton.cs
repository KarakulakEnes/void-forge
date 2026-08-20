using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class UpgradeOpenButton : MonoBehaviour
    {
        [SerializeField] UpgradePanelUI panel;

        Button button;

        void Awake()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(OnClick);
            ResolvePanel();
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

            panel = FindAnyObjectByType<UpgradePanelUI>(FindObjectsInactive.Include);
        }

        void OnClick()
        {
            if (panel == null)
                panel = UpgradePanelUI.EnsureInstance();

            panel?.Toggle();
        }
    }
}
