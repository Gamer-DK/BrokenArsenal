using UnityEngine;
public class Fire : Effect
{
    [SerializeField] private float MaxDamage = 10;
    [SerializeField] private float persentageDamage = 0.1f;
    private HealthSystem targetHP;
    private Combat combatState;
    //OpenAI helped me with deepCoppy these Effects
    public override void CoppyDataFrom(Effect otherEffect)
    {
        Fire source = (Fire)otherEffect;
        MaxDamage = source.MaxDamage;
        duration = source.duration;
        
        targetHP = gameObject.GetComponent<HealthSystem>();
        combatState = FindAnyObjectByType<Combat>();
        combatState.OnStartTurn += ApplyEffect;
    }
    public override void ApplyEffect()
    {
        targetHP.TakeDamage(null,Mathf.Min(targetHP.Health * persentageDamage, MaxDamage));
        duration--;
        if (duration < 0)
        {
            combatState.OnStartTurn -= ApplyEffect;
            Destroy(this);
        }
    }
}