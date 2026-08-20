using UnityEngine;

namespace IdleGame.Army
{
    [CreateAssetMenu(fileName = "ItemSlotIcons", menuName = "Idle Game/Item Slot Icons")]
    public class ItemSlotIconSet : ScriptableObject
    {
        public const string ResourcesPath = "ItemSlotIcons";
        public const int RarityCount = ItemRarityCatalog.Count;

        [Header("Silah — 22 nadirlik (Element 0 = Kırık … 21 = Kıyamet)")]
        [SerializeField] Sprite[] weapons = new Sprite[RarityCount];

        [Header("Kask")]
        [SerializeField] Sprite[] helmets = new Sprite[RarityCount];

        [Header("Zırh")]
        [SerializeField] Sprite[] armors = new Sprite[RarityCount];

        [Header("Ayakkabı")]
        [SerializeField] Sprite[] boots = new Sprite[RarityCount];

        [Header("Yüzük")]
        [SerializeField] Sprite[] rings = new Sprite[RarityCount];

        [Header("Aksesuar")]
        [SerializeField] Sprite[] accessories = new Sprite[RarityCount];

        static ItemSlotIconSet cached;

        public static ItemSlotIconSet Instance
        {
            get
            {
                if (cached == null)
                    cached = Resources.Load<ItemSlotIconSet>(ResourcesPath);

                return cached;
            }
        }

        public static Sprite GetIcon(ItemSlotType slot, ItemRarity rarity)
        {
            var set = Instance;
            if (set == null)
                return null;

            return set.GetIconInternal(slot, rarity);
        }

        public Sprite GetIconInternal(ItemSlotType slot, ItemRarity rarity)
        {
            var array = GetArrayForSlot(slot);
            if (array == null)
                return null;

            var index = (int)rarity;
            if (index < 0 || index >= array.Length)
                return null;

            return array[index];
        }

        Sprite[] GetArrayForSlot(ItemSlotType slot)
        {
            return slot switch
            {
                ItemSlotType.Weapon => weapons,
                ItemSlotType.Helmet => helmets,
                ItemSlotType.Armor => armors,
                ItemSlotType.Boots => boots,
                ItemSlotType.Ring => rings,
                ItemSlotType.Accessory => accessories,
                _ => null
            };
        }
    }
}
