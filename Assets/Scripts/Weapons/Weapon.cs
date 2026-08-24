using DataBases;
using UnityEngine;
public abstract class Weapon : BaseWeapon
{
    protected Rune rune;
    protected Character  character;

    public override void Initionalize(ObjectResolver componentResolver)
    {
        rune = GetComponentInChildren<Rune>();
        character = GetComponentInParent<Character>();

        componentResolver.Register(this);
    }
}
