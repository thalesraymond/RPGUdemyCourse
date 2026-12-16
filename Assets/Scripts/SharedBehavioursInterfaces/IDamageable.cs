
using UnityEngine;

namespace SharedBehavioursInterfaces
{
    public interface IDamageable
    {
        public bool TakeDamage(float damage, Transform attacker);
    }
}
 