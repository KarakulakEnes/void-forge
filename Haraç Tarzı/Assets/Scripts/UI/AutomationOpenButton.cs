using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class AutomationOpenButton : MonoBehaviour
    {
        [SerializeField] AutomationPanelUI panel;

        void Awake()
        {
            GetComponent<Button>().onClick.AddListener(OnClick);
            if (panel == null)
                panel = FindAnyObjectByType<AutomationPanelUI>();
        }

        void OnClick()
        {
            panel?.Toggle();
        }
    }
}
