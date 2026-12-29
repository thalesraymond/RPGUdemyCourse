using UnityEngine;

namespace StatSystem
{
    public class EntityStats : MonoBehaviour
    {
        public Stat maxHealthPoints;
        
        public StatMajorGroup majorStats;
        public StatOffensiveGroup offensiveStats;
        public StatDefensiveGroup defensiveStats;
        
        private const float ArmorMitigationCap = 0.85f;

        public PhysicalDamageResult GetPhysicalDamage()
        {
            var baseDamage = this.offensiveStats.damage.GetValue();
            var bonusDamage = this.majorStats.strength.GetValue();
            var totalBaseDamage = baseDamage + bonusDamage;

            var baseCritChance = this.offensiveStats.criticalChance.GetValue();
            var bonusCritChance = this.majorStats.agility.GetValue() * 0.3f;
            var critChance = baseCritChance + bonusCritChance;

            var baseCritPower = this.offensiveStats.criticalPower.GetValue();
            var bonusCritPower = this.majorStats.strength.GetValue() * 0.5f;
            var critPower = (baseCritPower + bonusCritPower) / 100f;
            
            var isCritical = Random.Range(0f, 100f) < critChance;
            
            var finalDamage = isCritical ? totalBaseDamage * critPower : totalBaseDamage;

            return new PhysicalDamageResult(finalDamage, isCritical);
        }

        public float GetArmorMitigation(float armorReduction)
        {
            var baseArmor = this.defensiveStats.armor.GetValue();
            var bonusArmor = this.majorStats.vitality.GetValue();
            var totalArmor = baseArmor + bonusArmor;

            var reductionMultiplier = Mathf.Clamp01(1f - armorReduction);
            var effectiveArmor = totalArmor * reductionMultiplier;
            
            var mitigation = effectiveArmor / (effectiveArmor + 100f);
            
            return Mathf.Clamp(mitigation, 0f, ArmorMitigationCap);
        }

        public float GetArmorReduction()
        {
            var finalReduction = this.offensiveStats.armorReduction.GetValue() / 100f;

            return finalReduction;
        }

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
