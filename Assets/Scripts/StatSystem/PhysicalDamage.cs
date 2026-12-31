namespace StatSystem
{
    public readonly struct PhysicalDamage
    {
        public float Damage { get; }
        public bool IsCritical { get; }

        public PhysicalDamage(float damage, bool isCritical)
        {
            this.Damage = damage;
            this.IsCritical = isCritical;
        }
    }
}