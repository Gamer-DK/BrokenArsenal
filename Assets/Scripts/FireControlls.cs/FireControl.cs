using UnityEngine;
public abstract class FireControl : MonoBehaviour, IDeepCoppy<FireControl>
{
    //ToDo:Make the character fight back when attacked
    public delegate void OnAttacked(GameObject attacker, FireControl attackersFireControl);
    public event OnAttacked Attacked;
    public delegate void OnChosenTarget(GameObject target);
    public event OnChosenTarget ChosenTarget;

    protected GameObject target;
    public int TeamId {get; private set;}
    public virtual void Start()
    {
        Attacked += OnGettingAttacked;
        TeamId = transform.parent.GetComponentInChildren<TeamHandler>()?.TeamID ?? -1;
    }
    protected virtual void OnGettingAttacked(GameObject attacker, FireControl attackersFireControl)
    {
        if (attackersFireControl != null && attackersFireControl.GetType() != typeof(RetaliateFireControll))
            ChooseTarget(attacker);
    }
    protected void InvokeChosenTarget() => ChosenTarget?.Invoke(target);
    public abstract void ChooseTarget();
    public virtual void ChooseTarget(GameObject target) => this.target = target;

    public abstract void CoppyDataFrom(FireControl source);
    protected bool TargetIsActive(Collider2D target) => !target.isTrigger;
    protected bool TargetIsNotTeamMate(GameObject go) => go.GetComponent<TeamHandler>().TeamID != TeamId;
}