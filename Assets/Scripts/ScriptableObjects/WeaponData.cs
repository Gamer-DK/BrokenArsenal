using UnityEngine;
using UnityEngine.Serialization;


[CreateAssetMenu(fileName = "WeaponData", menuName = "Weapons")]
public class WeaponData : ScriptableObject
{
    [SerializeField] private float damage;
    [SerializeField] private float attackRange;
    public float Damage => damage;
    public float AttackRange => attackRange;
    
}