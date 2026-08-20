using UnityEngine;
public class HealthSystem : MonoBehaviour
{
    public delegate void TakingDamage(Character attacker, float  damage);

    public delegate void OnDeath();
    [SerializeField]private float health = 10;
    [SerializeField]private float resistance = 1;

    public event OnDeath Death;
    public float Health => health;
    public float Resistance => resistance;
    public event TakingDamage OnTakeDamage;

    public void Initionalize()
    {
        CharacterTypeData character = GetComponent<Character>().CharacterResolver.Resolve<CharacterTypeData>();
        resistance = character.BaseResistance;
        health = character.BaseHealth;
        OnTakeDamage += (attacker, damage) =>
        {
            health -= damage * (Resistance /* (gameObject.GetComponent<Poisen>()?.ImuneSystemPercentageReduction ?? 1f)*/);
            if (Health <= 0)
                Death?.Invoke();
        };
    }
    public void TakeDamage(Character attacker, float damage) => OnTakeDamage?.Invoke(attacker, damage);
}
