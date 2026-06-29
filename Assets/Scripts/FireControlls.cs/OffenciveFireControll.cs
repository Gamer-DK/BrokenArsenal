using System;
using UnityEngine;
public class OffenciveFireControll : FireControl
{
    [SerializeField] private float maxVisualDistance = 20f;
    [SerializeField] private float damageAmplifier = 1f;
    [SerializeField] private float speedAmplifier = 1f;
    public float DamageAmplifier => damageAmplifier;
    public float SpeedAmplifier => speedAmplifier;

    public override void CoppyDataFrom(FireControl source)
    {
        OffenciveFireControll sourceData = (OffenciveFireControll)source;
        
        damageAmplifier = sourceData.damageAmplifier;
        maxVisualDistance = sourceData.maxVisualDistance;
        speedAmplifier = sourceData.speedAmplifier;
    }
    /// <summary>
    /// Chose the first enemy he sees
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

            if (TargetIsActive(hit.collider) && TargetIsNotTeamMate(go))
            {
                target = go;
                return;
            }
        }
    }

    public override void ChooseTarget(GameObject attacker) { }
}