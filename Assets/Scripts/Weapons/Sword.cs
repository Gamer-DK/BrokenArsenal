using UnityEngine;

public class Sword : Weapon
{
    public override void Initionalize(ObjectResolver componentResolver)
    {
        base.Initionalize(componentResolver);
        damage = 10;
    }

    public override float Attack()
    {
        if(rune != null)
            rune.ApplyEffect(character.Target.gameObject);
        
        return Damage;
    }
}
