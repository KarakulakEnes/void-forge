namespace IdleGame.Army
{
    public enum ItemSlotType
    {
        Weapon = 0,
        Helmet = 1,
        Armor = 2,
        Boots = 3,
        Ring = 4,
        Accessory = 5
    }

    public static class ItemSlotTypeExtensions
    {
        public const int Count = 6;

        public static string GetDisplayName(this ItemSlotType slot)
        {
            return slot switch
            {
                ItemSlotType.Weapon => "Silah",
                ItemSlotType.Helmet => "Kask",
                ItemSlotType.Armor => "Zırh",
                ItemSlotType.Boots => "Ayakkabı",
                ItemSlotType.Ring => "Yüzük",
                ItemSlotType.Accessory => "Aksesuar",
                _ => slot.ToString()
            };
        }
    }
}
