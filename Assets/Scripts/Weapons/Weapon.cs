using DataBases;
using UnityEngine;
public abstract class Weapon : BaseWeapon
{
    protected Rune rune;
    /*public override void Initionalize(ObjectResolver componentResolver, Transform hand)
    {
        rune = gameObject.GetComponentInChildren<Rune>();
        
        weapon.transform.SetParent(hand);
        weapon.transform.localPosition = Vector2.zero;
        componentResolver.Register(this);
    }*/
}
