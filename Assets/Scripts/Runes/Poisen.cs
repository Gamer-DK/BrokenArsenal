using UnityEngine;
public class Poisen : Effect
{
    [Range(0, 1)][SerializeField] private float effectivenessPercentage;
    /// <summary>
    /// returns the Reduction where 0 = take all the damage and 1 means that the Poisen has no effect
    /// </summary>
    public float ImuneSystemPercentageReduction => effectivenessPercentage;
    MonoBehaviour attackComponent;

    //OpenAI helped me with deepCoppy these Effects
    public override void CoppyDataFrom(Effect otherEffect)
    {
        Poisen source = (Poisen)otherEffect;
        effectivenessPercentage = source.effectivenessPercentage;
        duration = source.duration;
        InitionalizeEffect();
    }
}