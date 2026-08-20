using IdleGame.Army;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    /// <summary>
    /// "Seviye: N" metnini gösterir. Ayrı bir GameObject'e ekleyin; ChestLevel ile karıştırmayın.
    /// </summary>
    public class ChestLevelText : MonoBehaviour
    {
        [SerializeField] Text label;
        [SerializeField] string format = "Seviye: {0}";
        [SerializeField] bool displayOneBased = true;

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
            if (label != null)
                return;

            label = GetComponent<Text>();
            label ??= transform.Find("Label")?.GetComponent<Text>();
        }

        public void Refresh()
        {
            if (label == null)
                return;

            var level = ArmyEquipmentManager.Instance != null ? ArmyEquipmentManager.Instance.ChestLevel : 0;
            if (displayOneBased)
                level++;

            label.text = string.Format(format, level);
        }
    }
}
