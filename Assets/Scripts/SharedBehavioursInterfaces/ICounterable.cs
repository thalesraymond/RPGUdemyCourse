using UnityEngine;

namespace SharedBehavioursInterfaces
{
    public interface ICounterable
    {
        public bool CanBeCountered { get; }
        public bool HandleCounterAttackReceived(Transform attacker);
    }
}
