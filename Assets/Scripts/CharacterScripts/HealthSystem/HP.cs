
    public class HP : HealthSystem
    {
        public override void Initionalize()
        {
            CharacterTypeData character = GetComponent<Character>().CharacterResolver.Resolve<CharacterTypeData>();
            resistance = character.BaseResistance;
            HitPoints = character.BaseHealth;
            OnTakeDamage += TakeDamage;
        }

        protected virtual void TakeDamage(Character attacker, float damage)
        {
            float resistanceReduction = gameObject.GetComponent<Poisen>()?.ImuneSystemPercentageReduction ?? 1f;
            HitPoints -= damage * (Resistance * resistanceReduction);
            DeathCheck();
        }
    }