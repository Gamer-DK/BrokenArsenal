using DataBases;
using UnityEngine;
public class Fist : BaseWeapon, IAmCard
{
    private CharacterTypeData character;
    public override void Initionalize(ObjectResolver componentResolver/*, Transform hand*/)
    {
        // weapon.transform.SetParent(hand);
        // weapon.transform.localPosition = Vector2.zero;
        componentResolver.Register(this);
        character =  componentResolver.Resolve<CharacterTypeData>();

        // if (weaponInformation == null)
        //     weaponInformation = FindAnyObjectByType<WeaponDataBase>().Resolve<Fist>();
    }

    public override float Attack() => Damage * character.BaseStrength;
}