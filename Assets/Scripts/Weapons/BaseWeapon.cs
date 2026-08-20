using UnityEngine;
[System.Serializable]
public abstract class BaseWeapon : MonoBehaviour, IAttack
{
    // [SerializeField] protected WeaponData weaponInformation;
    [SerializeField] protected GameObject weapon;
    //[SerializeField] protected Rune rune;

    // public float Damage => weaponInformation.Damage;
    // public float AttackRange => weaponInformation.AttackRange;
    public float Damage => 10;
    public float AttackRange => 1;

    public abstract void Initionalize(ObjectResolver componentResolver/*, Transform hand*/);
    public abstract float Attack();
}