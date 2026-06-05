using UnityEngine;
public interface IApplyEffect
{
    public int EffectDuration { get; }
    void ApplyEffect(GameObject target);
}