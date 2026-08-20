using IdleGame.Army;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    /// <summary>
    /// Sandık seviyesini sayı olarak gösterir. Font/konum Inspector'dan ayarlanır; kod yalnızca değeri günceller.
    /// </summary>
    public class ChestLevelDisplayUI : MonoBehaviour
    {
        [SerializeField] Text levelLabel;
        [SerializeField] bool displayOneBased = true;
        [SerializeField] string prefix = "";
        [SerializeField] string suffix = "";
        [SerializeField] bool useThousandsSeparator = true;

        void Awake()
        {
            WireFromHierarchy();
            Refresh();
        }

        void OnEnable()
        {
            if (ArmyEquipmentManager.Instance != null)
                ArmyEquipmentManager.Instance.OnChestChanged += Refresh;

            Refresh();
        }

        void OnDisable()
        {
            if (ArmyEquipmentManager.Instance != null)
                ArmyEquipmentManager.Instance.OnChestChanged -= Refresh;
        }

        void WireFromHierarchy()
        {
            if (levelLabel != null)
                return;

            levelLabel = GetComponent<Text>();
            levelLabel ??= transform.Find("LevelValue")?.GetComponent<Text>();
            levelLabel ??= transform.Find("Value")?.GetComponent<Text>();
            levelLabel ??= transform.Find("Label")?.GetComponent<Text>();
        }

        public void Refresh()
        {
            if (levelLabel == null)
                return;

            var level = ArmyEquipmentManager.Instance != null ? ArmyEquipmentManager.Instance.ChestLevel : 0;
            if (displayOneBased)
                level++;

            levelLabel.text = prefix + FormatLevel(level) + suffix;
        }

        string FormatLevel(int level)
        {
            return useThousandsSeparator ? level.ToString("N0") : level.ToString();
        }
    }
}
