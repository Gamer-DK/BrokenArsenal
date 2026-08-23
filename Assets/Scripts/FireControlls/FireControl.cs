using UnityEngine;
public abstract class FireControl : MonoBehaviour, IDeepCoppy<FireControl>
{
    public delegate void OnChosenTarget(Character target);
    public event OnChosenTarget ChosenTarget;
    protected float maxViewDistance;

    protected Character character;
    protected Character target;
    public TeamID TeamId {get; private set;}
    public virtual void Start()
    {
        character = GetComponent<Character>();
        if (character == null)
            return;
        ChosenTarget += character.SetTarget;
        TeamId = GetComponent<TeamHandler>()?.TeamID ?? TeamID.None;
        maxViewDistance = GetComponent<BaseCharacterClass>().FiewDistance;
    }
    protected void InvokeChosenTarget() => ChosenTarget?.Invoke(target);
    public abstract void ChooseTarget();

    public abstract void CoppyDataFrom(FireControl source);
    protected bool TargetIsActive(Collider2D target) => !target.isTrigger;
    protected bool TargetIsNotTeamMate(Character character) => !character.IsTeamMate(TeamId);
}
