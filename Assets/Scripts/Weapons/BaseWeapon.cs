using UnityEngine;
[System.Serializable]
public abstract class BaseWeapon : MonoBehaviour
{
    [SerializeField] protected WeaponData weaponInformation;
    public float Damage => weaponInformation.Damage;
    public float AttackRange => weaponInformation.AttackRange;
    
    public abstract void Initionalize(ObjectResolver componentResolver);
    public abstract float Attack();
}
