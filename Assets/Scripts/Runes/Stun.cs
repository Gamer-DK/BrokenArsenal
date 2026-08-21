using UnityEngine;
public class Stun : Effect
{
    Character characterComponent;
    public override void CoppyDataFrom(Effect otherEffect)
    {
        Stun source = (Stun)otherEffect;
        duration = source.duration;
        
        characterComponent = GetComponent<Character>();
        InitionalizeEffect();
    }
    
    //AI heeft op weg geholpen om de script met IAttack component te disablen
    public override void ApplyEffect()
    {
        if(characterComponent != null)
            characterComponent.SetInActive();
        else
            Debug.Log("No character component attached on :" + name);
        base.ApplyEffect();
    }
}