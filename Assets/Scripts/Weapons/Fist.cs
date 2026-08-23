/*using DataBases;
using UnityEngine;
public class Fist : BaseWeapon
{
    private CharacterTypeData character;
    public override void Initionalize(ObjectResolver componentResolver/*, Transform hand#1#)
    {
        // weapon.transform.SetParent(hand);
        // weapon.transform.localPosition = Vector2.zero;
        componentResolver.Register(this);
        character =  componentResolver.Resolve<CharacterTypeData>();

        // if (weaponInformation == null)
        //     weaponInformation = FindAnyObjectByType<WeaponDataBase>().Resolve<Fist>();
    }

    public override float Attack() => Damage * character.BaseStrength;
}*/

using DataBases;
using UnityEngine;
public class Fist : MonoBehaviour, IWeapon
{
    private CharacterTypeData character;
    public float Damage { get; }
    public float AttackRange { get; }
    public void Initionalize(ObjectResolver componentResolver)
    {
        componentResolver.Register(this);
        character =  componentResolver.Resolve<CharacterTypeData>();

        // if (weaponInformation == null)
        //     weaponInformation = FindAnyObjectByType<WeaponDataBase>().Resolve<Fist>();
    }

    public float Attack() => Damage * character.BaseStrength;

}