using UnityEngine;
public class Fire : Effect
{
    [SerializeField] private float damage;
    private HealthSystem target;
    private Combat combatState;
    //OpenAI helped me with deepCoppy these Effects
    public override void CoppyDataFrom(Effect otherEffect)
    {
        Fire source = (Fire)otherEffect;
        damage = source.damage;
        duration = source.duration;
        
        target = gameObject.GetComponent<HealthSystem>();
        combatState = FindAnyObjectByType<Combat>();
        combatState.OnStartTurn += ApplyEffect;
    }
    public override void ApplyEffect()
    {
        //target.TakeDamage(damage);
        Debug.LogWarning("Fire can't do damage");
        duration--;
        if (duration < 0)
        {
            combatState.OnStartTurn -= ApplyEffect;
            Destroy(this);
        }
    }
}