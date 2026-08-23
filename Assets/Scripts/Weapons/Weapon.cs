using DataBases;
using UnityEngine;
public abstract class Weapon : MonoBehaviour, IWeapon
{
    protected float damage = 10;
    protected float attackRange = 1;
    protected Rune rune;
    protected Character  character;
    public float Damage => damage;
    public float AttackRange => attackRange;

    public virtual void Initionalize(ObjectResolver componentResolver)
    {
        rune = GetComponentInChildren<Rune>();
        character = GetComponentInParent<Character>();

        componentResolver.Register(this);
    }

    public abstract float Attack();
}
