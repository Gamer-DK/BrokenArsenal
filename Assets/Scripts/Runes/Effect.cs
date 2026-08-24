using UnityEngine;
public abstract class Effect : MonoBehaviour, IDeepCoppy<Effect>
{
    [SerializeField]protected int duration;
    private Combat combatState;

    public virtual void ApplyEffect()
    {
        duration--;
        if (duration < 0)
            RemoveCompoment();
    }
    
    public abstract void CoppyDataFrom(Effect otherEffect);

    protected void InitionalizeEffect()
    {
        combatState = FindAnyObjectByType<Combat>();
        if(combatState != null)
            combatState.OnStartTurn += ApplyEffect;
    }

    private void RemoveCompoment()
    {
        if(combatState != null)
            combatState.OnStartTurn -= ApplyEffect;
        Destroy(this);
    }
}
