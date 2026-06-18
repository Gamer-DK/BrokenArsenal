using UnityEngine;
public abstract class Effect : MonoBehaviour, IDeepCoppy<Effect>, IApplyEffect
{
    [SerializeField]protected int duration;

    public abstract void ApplyEffect();
    public abstract void CoppyDataFrom(Effect otherEffect);
}
