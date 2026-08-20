using IdleGame.Army;
using IdleGame.Pets;
using UnityEngine;
using UnityEngine.UI;

namespace IdleGame.UI
{
    public class ArmySummaryPanelUI : MonoBehaviour
    {
        [SerializeField] internal Text powerValueText;
        [SerializeField] Text healthValueText;
        [SerializeField] Text armorValueText;
        [SerializeField] Text dpsValueText;
        [SerializeField] Text critChanceValueText;
        [SerializeField] Text critDamageValueText;
        [SerializeField] Text statBonusValueText;
        [SerializeField] Text healChanceValueText;
        [SerializeField] Text healAmountValueText;

        public void Configure(
            Text power,
            Text health,
            Text armor,
            Text dps,
            Text critChance,
            Text critDamage,
            Text statBonus,
            Text healChance,
            Text healAmount)
        {
            powerValueText = power;
            healthValueText = health;
            armorValueText = armor;
            dpsValueText = dps;
            critChanceValueText = critChance;
            critDamageValueText = critDamage;
            statBonusValueText = statBonus;
            healChanceValueText = healChance;
            healAmountValueText = healAmount;
        }

        void OnEnable()
        {
            if (ArmyRosterManager.Instance != null)
                ArmyRosterManager.Instance.OnRosterChanged += Refresh;

            if (ArmyEquipmentManager.Instance != null)
                ArmyEquipmentManager.Instance.OnEquipmentChanged += Refresh;

            if (PetManager.Instance != null)
                PetManager.Instance.OnPetsChanged += Refresh;

            Refresh();
        }

        void OnDisable()
        {
            if (ArmyRosterManager.Instance != null)
                ArmyRosterManager.Instance.OnRosterChanged -= Refresh;

            if (ArmyEquipmentManager.Instance != null)
                ArmyEquipmentManager.Instance.OnEquipmentChanged -= Refresh;

            if (PetManager.Instance != null)
                PetManager.Instance.OnPetsChanged -= Refresh;
        }

        public void Refresh()
        {
            var roster = ArmyRosterManager.Instance;
            if (roster == null)
                return;

            var total = roster.GetTotalArmyStats();

            if (powerValueText != null)
                powerValueText.text = ArmyStatsFormatter.FormatValue(roster.GetArmyPower());

            var hint = transform.Find("Hint")?.GetComponent<Text>();
            if (hint != null)
            {
                hint.text = PetManager.Instance != null &&
                            PetManager.Instance.TryGetActivePetBuffDescription(out var petDesc)
                    ? "Aktif pet: " + petDesc
                    : "Tüm sınıfların katkıları toplanır (pet takılı değil)";
            }

            SetStat(healthValueText, total.health);
            SetStat(armorValueText, total.armor);
            SetStat(dpsValueText, total.dps);
            SetPercent(critChanceValueText, total.critChance);
            SetPercent(critDamageValueText, total.critDamageBonus);
            SetPercent(statBonusValueText, total.statBonusPercent);
            SetPercent(healChanceValueText, total.healChance);
            SetStat(healAmountValueText, total.healAmount);
        }

        static void SetStat(Text label, double value)
        {
            if (label == null)
                return;

            label.text = value > 0.001d ? ArmyStatsFormatter.FormatValue(value) : "—";
        }

        static void SetPercent(Text label, float value)
        {
            if (label == null)
                return;

            label.text = value > 0.0001f ? ArmyStatsFormatter.FormatPercent(value) : "—";
        }
    }
}
