using UnityEngine;
public class OpperTunicFireControll : FireControl
{
    [SerializeField] private float maxVisualDistance = 20f;
    [SerializeField] private float damageAmplifier = 1f;
    [SerializeField] private float speedAmplifier = 1f;
    [Range(0, 1)][SerializeField] private float resistanceTreshHold;
    public float DamageAmplifier => damageAmplifier;
    public float SpeedAmplifier => speedAmplifier;

    private BaseWeapon ownWeapon;

    public override void CoppyDataFrom(FireControl source)
    {
        OpperTunicFireControll sourceData = (OpperTunicFireControll)source;

        damageAmplifier = sourceData.damageAmplifier;
        maxVisualDistance = sourceData.maxVisualDistance;
        speedAmplifier = sourceData.speedAmplifier;

        ownWeapon = transform.parent.GetComponentInChildren<BaseWeapon>();
    }
    /// <summary>
    /// Chose the first enemy he sees that can't fight back or takes more damage
    /// </summary>
    public override void ChooseTarget()
    {
        Vector2 origin = transform.position;
        Vector2 direction = transform.right;
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, direction, maxVisualDistance);
        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null)
                continue;

            GameObject go = hit.collider.gameObject;
            if (go == gameObject)
                continue;

            if (!TargetIsNotTeamMate(go)) 
                continue;

            HealthSystem targetHP = go.GetComponent<HealthSystem>();
            if (!TargetIsActive(hit.collider) || TargetIsOneHit(targetHP, ownWeapon) || TargetTakesFullDamage(targetHP))
            {
                target = go;
                return;
            }

        }
    }

    private bool TargetTakesFullDamage(HealthSystem targetHP) => targetHP.Resistance < resistanceTreshHold;
    private bool TargetIsOneHit(HealthSystem targetHP, BaseWeapon weapon) => targetHP.Health < (weapon?.Damage ?? 0) * targetHP.Resistance;
}