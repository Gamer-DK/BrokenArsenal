using UnityEngine;
public abstract class BaseWeapon : MonoBehaviour, IAttack
{
    [SerializeField] protected float damage;
    [SerializeField] protected float attackRange;



    public float Damage => damage;
    public float AttackRange => attackRange;

    public abstract void Initionalize(ObjectResolver componentResolver);
    public abstract void Attack(Character target);
    protected virtual async void DoDamage(Character target, float damage) => await target.TakeDamage(damage, gameObject);
}