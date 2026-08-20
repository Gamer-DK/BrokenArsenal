using UnityEngine;

public class RetaliateFireControll : FireControl
{
    /// <summary>
    /// Searches all team mates to check if they get attacked
    /// </summary>
    public override void ChooseTarget()
    {
        FireControl[] fireControlls = FindObjectsByType<FireControl>();
        foreach (FireControl fireControll in fireControlls)
        {
            if (fireControll.TeamId == TeamId)
                fireControll.gameObject.GetComponent<HealthSystem>().OnTakeDamage += ChooseTarget;
        }
    }

    public void ChooseTarget(Character target, float amplifier)
    {
        this.target = target;
        InvokeChosenTarget();
    }

    public override void CoppyDataFrom(FireControl source)
    {
    }
}
