using UnityEngine;
public abstract class FireControl : MonoBehaviour
{
    //ToDo:Make the character fight back when attacked
    public delegate void OnAttacked(GameObject attacker, FireControl attackersFireControl);
    public event OnAttacked Attacked;
    public delegate void OnChosenTarget(GameObject target);
    public event OnChosenTarget ChosenTarget;

    protected GameObject target;
    public virtual void Start()
    {
        Attacked += OnGettingAttacked;
    }
    protected virtual void OnGettingAttacked(GameObject attacker, FireControl attackersFireControl)
    {
        if (attackersFireControl != null && attackersFireControl.GetType() != typeof(RetaliateFireControll))
            ChooseTarget(attacker);
    }
    protected void InvokeChosenTarget() => ChosenTarget?.Invoke(target);
    public abstract void ChooseTarget();
    public abstract void ChooseTarget(GameObject attacker);
}