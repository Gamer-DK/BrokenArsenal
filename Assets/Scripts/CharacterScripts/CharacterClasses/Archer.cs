using UnityEngine;
using System;
public class Archer : BaseCharacterClass, IMediumArmor
{ 
    public override float Attack(BaseCharacterClass target)
    {
        Debug.LogWarning("!!!UntestedFeature AttackSystem!!!");
        Debug.LogWarning("Attack from warior needs more depth");
        
        switch (target)
        {
            case ILightArmor:
                return lightArmorDamageAmplifier;
            case IHeavyArmor:
                return  heavyArmorDamageAmplifier;
            case IMediumArmor:
                return  mediumArmorDamageAmplifier;
            default:
                Debug.LogWarning($"No BaseCharacterClass found on {target.gameObject.name}");
                return 0f;
        }
    }
}