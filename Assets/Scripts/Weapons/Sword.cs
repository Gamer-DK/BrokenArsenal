using DataBases;
using UnityEngine;

public class Sword : Weapon
{
    public override float Attack()
    {
        if(rune != null)
            rune.ApplyEffect(character.Target.gameObject);
        
        return Damage;
    }
}
