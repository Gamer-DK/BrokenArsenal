/*using UnityEngine;
[System.Serializable]
public abstract class BaseWeapon : MonoBehaviour, IWeapon
{
    // [SerializeField] protected WeaponData weaponInformation;
    [SerializeField] protected GameObject weapon;

    // public float Damage => weaponInformation.Damage;
    // public float AttackRange => weaponInformation.AttackRange;
    protected float damage = .1f;
    protected float attackRange = 1f;
    public float Damage => damage;
    public float AttackRange => attackRange;

    public abstract void Initionalize(ObjectResolver componentResolver);
    public abstract float Attack();
}*/