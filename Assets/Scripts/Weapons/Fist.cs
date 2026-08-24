using DataBases;
using UnityEngine;
public class Fist : BaseWeapon
{
    private CharacterTypeData character;
    public override void Initionalize(ObjectResolver componentResolver)
    {
        componentResolver.Register(this);
        character =  componentResolver.Resolve<CharacterTypeData>();
    }

    public override float Attack() => Damage * character.BaseStrength;

}