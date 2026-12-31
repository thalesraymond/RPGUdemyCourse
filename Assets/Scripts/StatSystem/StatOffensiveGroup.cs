using System;

namespace StatSystem
{
    [Serializable]
    public class StatOffensiveGroup
    {
        // physical
        public Stat damage;
        public Stat criticalChance;
        public Stat criticalPower;
        public Stat armorReduction;
        
        //elemental
        public Stat fireDamage;
        public Stat iceDamage;
        public Stat lightningDamage;
    }
}