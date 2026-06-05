using UnityEngine;

public interface IAttack
{
    float Damage { get; }
    float AttackRange { get; }
    void Attack(Character target);   
}
