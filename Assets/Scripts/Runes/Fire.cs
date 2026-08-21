using UnityEngine;
public class Fire : Effect
{
    [SerializeField] private float MaxDamage = 10;
    [SerializeField] private float persentageDamage = 0.1f;
    private HealthSystem targetHP;
    //OpenAI helped me with deepCoppy these Effects
    public override void CoppyDataFrom(Effect otherEffect)
    {
        Fire source = (Fire)otherEffect;
        MaxDamage = source.MaxDamage;
        duration = source.duration;
        
        targetHP = gameObject.GetComponent<HealthSystem>();
        InitionalizeEffect();
    }
    public override void ApplyEffect()
    {
        if (targetHP == null)
            return;
        
        targetHP.TakeDamage(null,Mathf.Min(targetHP.Health * persentageDamage, MaxDamage));
        base.ApplyEffect();
    }
}