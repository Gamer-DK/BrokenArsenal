using UnityEngine;
public class OpperTunicFireControll : FireControl
{
    [SerializeField] private float damageAmplifier = 1f;
    [SerializeField] private float speedAmplifier = 1f;
    [Range(0, 1)][SerializeField] private float resistanceThreshold;
    public float DamageAmplifier => damageAmplifier;
    public float SpeedAmplifier => speedAmplifier;

    private BaseWeapon ownWeapon;

    public override void CoppyDataFrom(FireControl source)
    {
        OpperTunicFireControll sourceData = (OpperTunicFireControll)source;

        damageAmplifier = sourceData.damageAmplifier;
        maxViewDistance = sourceData.maxViewDistance;
        speedAmplifier = sourceData.speedAmplifier;

        ownWeapon = transform.parent.GetComponentInChildren<BaseWeapon>();
    }
    /// <summary>
    /// Chose the first enemy he sees that can't fight back or takes more damage
    /// </summary>
    public override void ChooseTarget()
    {
        print("ChooseTarget OppertunicFireControll");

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
            Character target =  go.GetComponent<Character>();
            if (target == null || !TargetIsNotTeamMate(target)) 
                continue;

            HealthSystem targetHP = go.GetComponent<HealthSystem>();
            if (targetHP == null)
                continue;
            if (!TargetIsActive(hit.collider) || TargetIsOneHit(targetHP, ownWeapon) /*|| TargetTakesFullDamage(targetHP)*/)
            {
                this.target = target;
                InvokeChosenTarget();
                break;
            }

        }
    }

   // private bool TargetTakesFullDamage(HealthSystem targetHP) => targetHP.Resistance < resistanceThreshold;
    private bool TargetIsOneHit(HealthSystem targetHP, BaseWeapon weapon) => targetHP.Health < (weapon?.Damage ?? 0);
}
