using UnityEngine;
public class Stun : Effect
{
    private Combat combatState;
    MonoBehaviour attackComponent;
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
        attackComponent = gameObject.GetComponent(typeof(IAttack)) as MonoBehaviour;
        attackComponent.enabled = false;
    }
    public void RemoveEffect()
    {
        attackComponent.enabled = true;
        duration--;
        if(duration <0)
        {
            combatState.OnStartTurn -= ApplyEffect;
            combatState.OnTurnEnd -= RemoveEffect;
            Destroy(this);
        }
    }
}