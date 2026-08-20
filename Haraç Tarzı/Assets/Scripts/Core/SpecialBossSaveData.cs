using System;

namespace IdleGame.Core
{
    [Serializable]
    public class SpecialBossSaveData
    {
        public int itemBossLevel = 1;
        public int petBossLevel = 1;
        public int immortalFightsToday;
        public int immortalAdWatchesToday;
        public int itemFightsToday;
        public int itemAdWatchesToday;
        public int petFightsToday;
        public int petAdWatchesToday;
        public long lastLocalDateTicks;
    }
}
