using BaseEntity;
using UnityEngine;

namespace Enemies
{
    public class EnemyVFX : EntityVFX
    {
        [Header("Counter Attack Window")] 
        [SerializeField] private GameObject attackAlert;
        
        public void EnableCounterWindow(bool enable)
        {
            if (this.attackAlert != null)
                this.attackAlert.SetActive(enable);
        }
    }
}
