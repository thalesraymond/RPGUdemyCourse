namespace StatSystem
{
    public readonly struct ElementalDamage
    {
        public ElementType HighestElementTypeDamage { get; }
        
        public float Damage { get; }
        
        public ElementalDamage(ElementType highestElementTypeDamage, float damage)
        {
            this.HighestElementTypeDamage = highestElementTypeDamage;
            this.Damage = damage;
            }
    }
}