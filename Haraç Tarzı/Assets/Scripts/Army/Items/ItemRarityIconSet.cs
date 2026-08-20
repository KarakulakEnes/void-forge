using UnityEngine;

namespace IdleGame.Army
{
    [CreateAssetMenu(fileName = "ItemRarityIcons", menuName = "Idle Game/Item Rarity Icons")]
    public class ItemRarityIconSet : ScriptableObject
    {
        public const string ResourcesPath = "ItemRarityIcons";

        [SerializeField] Sprite[] icons = new Sprite[ItemRarityCatalog.Count];

        static ItemRarityIconSet cached;

        public static ItemRarityIconSet Instance
        {
            get
            {
                if (cached == null)
                    cached = Resources.Load<ItemRarityIconSet>(ResourcesPath);

                return cached;
            }
        }

        public static Sprite GetIcon(ItemRarity rarity)
        {
            var set = Instance;
            if (set == null)
                return null;

            return set.GetIconInternal(rarity);
        }

        public Sprite GetIconInternal(ItemRarity rarity)
        {
            var index = (int)rarity;
            if (icons == null || index < 0 || index >= icons.Length)
                return null;

            return icons[index];
        }
    }
}
