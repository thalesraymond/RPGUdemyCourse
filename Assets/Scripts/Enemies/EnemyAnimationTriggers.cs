using BaseEntity;

namespace Enemies
{
    public class EnemyAnimationTriggers : EntityAnimationTriggers
    {
        private Enemy _enemy;
        private EnemyVFX _enemyVFX;

        protected override void Awake()
        {
            base.Awake();
            this._enemy = this.GetComponentInParent<Enemy>();
            this._enemyVFX = this.GetComponentInParent<EnemyVFX>();
        }

        private void EnableCounterWindow()
        {
            this._enemy.EnableCounterWindow(true);
            this._enemyVFX.EnableCounterWindow(true);
        }

        private void DisableCounterWindow()
        {
            this._enemy.EnableCounterWindow(false);
            this._enemyVFX.EnableCounterWindow(false);
        }
    }
}