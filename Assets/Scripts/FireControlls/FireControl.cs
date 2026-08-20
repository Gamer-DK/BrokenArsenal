using UnityEngine;
public abstract class FireControl : MonoBehaviour, IDeepCoppy<FireControl>
{
    public delegate void OnChosenTarget(Character target);
    public event OnChosenTarget ChosenTarget;
    protected float maxViewDistance;

    protected Character target;
    public int TeamId {get; private set;}
    public virtual void Start()
    {
        if (GetComponent<Character>() == null)
            return;
        TeamId = GetComponent<TeamHandler>()?.TeamID ?? -1;
        maxViewDistance = GetComponent<BaseCharacterClass>().FiewDistance;
    }
    protected void InvokeChosenTarget() => ChosenTarget?.Invoke(target);
    public abstract void ChooseTarget();
    public virtual void ChooseTarget(Character target) => this.target = target;

    public abstract void CoppyDataFrom(FireControl source);
    protected bool TargetIsActive(Collider2D target) => !target.isTrigger;
    protected bool TargetIsNotTeamMate(Character character) => !character.IsTeamMate(TeamId);
}
