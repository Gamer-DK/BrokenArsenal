using System;
using UnityEngine;
public class Rune : MonoBehaviour, IDeepCoppy<Rune>, IAmCard
{
    [SerializeField] Sprite rune;
    [SerializeField] Color color;
    Effect effect;
    private void Awake()
    {
        if(effect == null)
            effect = gameObject.GetComponent<Effect>();
    }
    public void CoppyDataFrom(Rune source)
    {
        rune = source.rune;
        color = source.color;
        effect = source.effect;
    }
    // public void Deselect()
    // {
    //     throw new NotImplementedException();
    // }
    public void ApplyEffect(GameObject target)
    {
        if(this.effect == null)
        {
            Debug.LogWarning("No effect on this rune: " + name);
            return;
        }
        Effect effect = (Effect)target.AddComponent(this.effect.GetType());
        effect.CoppyDataFrom(this.effect);
    }
}