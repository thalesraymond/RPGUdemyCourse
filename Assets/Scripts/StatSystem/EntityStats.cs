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

        public ElementalDamage GetElementalDamage()
        {
            var fireDamage = this.offensiveStats.fireDamage.GetValue();
            var iceDamage = this.offensiveStats.iceDamage.GetValue();
            var lightningDamage = this.offensiveStats.lightningDamage.GetValue();
            
            var bonusElementalDamage = this.majorStats.intelligence.GetValue();

            if (fireDamage <= 0 && iceDamage <= 0 && lightningDamage <= 0)
                return new ElementalDamage(ElementType.None, 0);

            var highestDamage = fireDamage;
            var highestDamageType = ElementType.Fire;

            if (iceDamage > highestDamage)
            {
                highestDamageType = ElementType.Ice;
                highestDamage = iceDamage;
            }
            if (lightningDamage > highestDamage)
            {
                highestDamageType = ElementType.Lightning;
                highestDamage = lightningDamage;
            }

            var secondaryElementalDamageBonus = GetSecondaryElementalDamageBonus(highestDamageType, fireDamage, iceDamage, lightningDamage);
            var finalDamage = highestDamage + secondaryElementalDamageBonus + bonusElementalDamage;
            
            return new ElementalDamage(highestDamageType, finalDamage);
        }
        
        private static float GetSecondaryElementalDamageBonus(ElementType highestDamageType, float fireDamage, float iceDamage, float lightningDamage)
        {
            if (highestDamageType == ElementType.None)
                return 0f;

            const float multiplier = 0.5f;
            var bonusFire = fireDamage * (highestDamageType == ElementType.Fire ? 0f : multiplier);
            var bonusIce = iceDamage * (highestDamageType == ElementType.Ice ? 0f : multiplier);
            var bonusLightning = lightningDamage * (highestDamageType == ElementType.Lightning ? 0f : multiplier);

            return bonusFire + bonusIce + bonusLightning;
        }
        
        public PhysicalDamage GetPhysicalDamage()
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

            return new PhysicalDamage(finalDamage, isCritical);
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
