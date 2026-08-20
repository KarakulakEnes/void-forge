using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class RewardedAdOpenButton : MonoBehaviour
    {
        [SerializeField] RewardedAdPopupUI panel;

        public void SetPanel(RewardedAdPopupUI value) => panel = value;

        void Awake()
        {
            var button = GetComponent<Button>();
            if (button != null)
                button.onClick.AddListener(OnClick);

            if (panel == null)
                panel = FindAnyObjectByType<RewardedAdPopupUI>(FindObjectsInactive.Include);
        }

        void OnClick()
        {
            if (panel == null)
                panel = RewardedAdPopupUI.EnsureInstance();

            panel?.Toggle();
        }
    }
}
