using UnityEngine;
public abstract class HealthSystem : MonoBehaviour
{
    public delegate void TakingDamage(Character attacker, float  damage);

    public delegate void OnDeath();
    [SerializeField]protected float HitPoints = 10;
    [SerializeField]protected float resistance = 1;

    public event OnDeath Death;
    
    public float Health => HitPoints;
    public float Resistance => resistance;
    public event TakingDamage OnTakeDamage;

    public abstract void Initionalize();
    public void TakeDamage(Character attacker, float damage) => OnTakeDamage?.Invoke(attacker, damage);

    protected void DeathCheck()
    {
        if (Health <= 0)
            Death?.Invoke();
    }
}
