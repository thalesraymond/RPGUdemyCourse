namespace StatSystem
{
    public class PhysicalDamageResult
    {
        public float Damage { get; }
        public bool IsCritical { get; }

        public PhysicalDamageResult(float damage, bool isCritical)
        {
            this.Damage = damage;
            this.IsCritical = isCritical;
        }
    }
}