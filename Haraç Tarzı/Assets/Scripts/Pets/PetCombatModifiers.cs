namespace IdleGame.Pets
{
    public struct PetCombatModifiers
    {
        public float comboChance;
        public float dodgeChance;
        public float healthPercent;
        public float dpsPercent;
        public float armorPercent;

        public static PetCombatModifiers None => default;
    }
}
