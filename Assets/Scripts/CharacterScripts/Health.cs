using UnityEngine;
public class HealthSystem : MonoBehaviour
{
    public delegate void TakingDamage(BaseWeapon weapon);
    public float Health { get; private set; } = 10;
    public float Resistance { get; private set; }
    public event TakingDamage OnTakeDamage;

    void Awake()
    {
        Character character = GetComponent<Character>();
        Health = character.BaseHealt;
        Resistance = character.Resistance;
        OnTakeDamage += (BaseWeapon weapon) => Health -= weapon.Damage * (Resistance * (gameObject.GetComponent<Poisen>()?.ImuneSystemPercentageReduction ?? 1f));
    }
    public void TakeDamage(BaseWeapon weapon) => OnTakeDamage?.Invoke(weapon);
}