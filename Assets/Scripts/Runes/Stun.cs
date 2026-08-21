using UnityEngine;
public class Stun : Effect
{
    private Combat combatState;
    MonoBehaviour characterComponent;
    public override void CoppyDataFrom(Effect otherEffect)
    {
        Stun source = (Stun)otherEffect;
        duration = source.duration;

        combatState = FindAnyObjectByType<Combat>();
        combatState.OnStartTurn += ApplyEffect;
        combatState.OnTurnEnd += RemoveEffect;
    }
    
    //AI heeft op weg geholpen om de script met IAttack component te disablen
    public override void ApplyEffect()
    {
        characterComponent = gameObject.GetComponent<Character>();
        characterComponent.enabled = false;
    }
    public void RemoveEffect()
    {
        characterComponent.enabled = true;
        duration--;
        if(duration <0)
        {
            combatState.OnStartTurn -= ApplyEffect;
            combatState.OnTurnEnd -= RemoveEffect;
            Destroy(this);
        }
    }
}