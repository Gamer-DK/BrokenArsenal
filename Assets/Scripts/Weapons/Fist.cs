using UnityEngine;
public class Fist : BaseWeapon
{
    BaseCharacterClass characterClass;
    CharacterTypeData characterType;
    public override void Initionalize(ObjectResolver componentResolver)
    {
        componentResolver.Register(this);
        characterClass = componentResolver.Resolve<BaseCharacterClass>();
        characterType = componentResolver.Resolve<CharacterTypeData>();
    }
    public override void Attack(Character target)
    {
        float trueDamage = (characterClass.Strength + characterType.baseStrength) * damage;
        DoDamage(target, trueDamage);
    }
}