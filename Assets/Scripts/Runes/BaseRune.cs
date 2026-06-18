using System;
using UnityEngine;
public class Rune : MonoBehaviour, IDeepCoppy<Rune>, IAmCard
{
    [SerializeField] Sprite rune;
    [SerializeField] Color color;
    Type effectType;
    Effect effect;
    private void Awake()
    {
        if(effect == null)
            effect = gameObject.GetComponent<Effect>();
        effectType = effect.GetType();
    }
    public void CoppyDataFrom(Rune source)
    {
        rune = source.rune;
        color = source.color;
        effect = source.effect;
    }
    public void Deselect()
    {
        throw new NotImplementedException();
    }
    public void ApplyEffect(GameObject target)
    {
        if (!(effectType is Effect))
        {
            Debug.LogWarning("effectType filled with wrong type");
            return;
        }
        Effect effect = (Effect)target.AddComponent(effectType);
        effect.CoppyDataFrom(effect);

    }
}