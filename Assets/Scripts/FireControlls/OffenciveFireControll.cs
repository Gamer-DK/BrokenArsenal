using UnityEngine;
public class OffenciveFireControll : FireControl //Probalby Refactor this Script
{
    [SerializeField] private float damageAmplifier = 1f;
    [SerializeField] private float speedAmplifier = 1f;
    public float DamageAmplifier => damageAmplifier;
    public float SpeedAmplifier => speedAmplifier;

    public override void CoppyDataFrom(FireControl source)
    {
        OffenciveFireControll sourceData = (OffenciveFireControll)source;
        
        damageAmplifier = sourceData.damageAmplifier;
        maxViewDistance = sourceData.maxViewDistance;
        speedAmplifier = sourceData.speedAmplifier;
    }
    /// <summary>
    /// Chose the first enemy he sees
    /// </summary>
    public override void ChooseTarget()
    {
        print("ChooseTarget OffenciveFireControll");

        Vector2 origin = transform.position;
        Vector2 direction = transform.right*-1;
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, maxViewDistance);
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null)
                continue;

            GameObject go = hit.collider.gameObject;
            if (go == gameObject)
                continue;
                
            Character target = go.GetComponent<Character>();
            if (target == null)
                continue;
            bool isVallidTarget = TargetIsActive(hit.collider) && TargetIsNotTeamMate(target);
            if (isVallidTarget)
            {
                this.target = target;
                InvokeChosenTarget();
                break;
            }
        }
    }
}
