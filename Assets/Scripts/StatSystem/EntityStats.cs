using UnityEngine;

namespace StatSystem
{
    public class EntityStats : MonoBehaviour
    {
        public Stat maxHealthPoints;
        
        public StatMajorGroup majorStats;
        public StatOffensiveGroup offensiveStats;
        public StatDefensiveGroup defensiveStats;

        public float GetMaxHealth()
        {
            var baseHealthPoints = this.maxHealthPoints.GetValue();
            var bonusHealthPoints = this.majorStats.vitality.GetValue() * 5;
        
            return baseHealthPoints + bonusHealthPoints;
        }

        public float GetEvasion()
        {
            var baseEvasion = this.defensiveStats.evasion.GetValue();
            var bonusEvasion = this.majorStats.agility.GetValue() * 0.5f;

            const float evasionCap = 80f;

            return Mathf.Clamp(baseEvasion + bonusEvasion, 0f, evasionCap);
        }
    }
}
