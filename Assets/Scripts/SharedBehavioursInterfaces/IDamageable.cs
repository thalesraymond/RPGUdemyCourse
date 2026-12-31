
using StatSystem;
using UnityEngine;

namespace SharedBehavioursInterfaces
{
    public interface IDamageable
    {
        public bool TakeDamage(PhysicalDamage physicalDamage, ElementalDamage elementalDamage, Transform attacker);
    }
}
 