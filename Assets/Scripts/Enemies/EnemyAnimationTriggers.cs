using BaseEntity;

namespace Enemies
{
    public class EnemyAnimationTriggers : EntityAnimationTriggers
    {
        private Enemy _enemy;

        protected override void Awake()
        {
            base.Awake();
            this._enemy = this.GetComponentInParent<Enemy>();
        }

        private void EnableCounterWindow()
        {
            this._enemy.EnableCounterWindow(true);
        }

        private void DisableCounterWindow()
        {
            this._enemy.EnableCounterWindow(false);
        }
    }
}
