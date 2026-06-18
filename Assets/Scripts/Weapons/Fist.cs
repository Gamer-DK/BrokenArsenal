using UnityEngine;
public class Fist : BaseWeapon
{
    BaseCharacterClass characterClass;
    CharacterTypeData characterType;
    public override void Initionalize(ObjectResolver componentResolver, Transform hand)
    {
        weapon.transform.SetParent(hand);
        weapon.transform.localPosition = Vector2.zero;
        componentResolver.Register(this);
        characterClass = componentResolver.Resolve<BaseCharacterClass>();
        characterType = componentResolver.Resolve<CharacterTypeData>();
    }
    public override void Attack(Character target)
    {
        float trueDamage = (characterClass.Strength + characterType.BaseStrength) * damage;
        DoDamage(target, trueDamage);
    }
}