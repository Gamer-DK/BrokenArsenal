using UnityEngine;
public class Fire : Effect
{
    [SerializeField] private float damage;
    private ITakeDamage target;
    private Combat combatState;
    //OpenAI helped me with deepCoppy these Effects
    public override void CoppyDataFrom(Effect otherEffect)
    {
        Fire source = (Fire)otherEffect;
        damage = source.damage;
        duration = source.duration;
        
        target = gameObject.GetComponent<ITakeDamage>();
        combatState = FindAnyObjectByType<Combat>();
        combatState.OnStartTurn += ApplyEffect;
    }
    public override void ApplyEffect()
    {
        target.TakeDamage(damage);

        duration--;
        if (duration < 0)
        {
            combatState.OnStartTurn -= ApplyEffect;
            Destroy(this);
        }
    }
}