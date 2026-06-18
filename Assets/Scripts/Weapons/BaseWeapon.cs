using UnityEngine;
public abstract class BaseWeapon : MonoBehaviour, IAttack
{
    [SerializeField] protected float damage;
    [SerializeField] protected float attackRange;
    [SerializeField] protected GameObject weapon;
    [SerializeField] protected Rune rune;



    public float Damage => damage;
    public float AttackRange => attackRange;

    public abstract void Initionalize(ObjectResolver componentResolver, Transform hand);
    public abstract void Attack(Character target);
    protected virtual async void DoDamage(Character target, float damage)
    {
        /*await target.TakeDamage(damage, gameObject);
        target.AddEffect(rune.ApplyEffect());*/
    }
}