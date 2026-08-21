using UnityEngine;

public class RetaliateFireControll : FireControl
{
    /// <summary>
    /// Searches all team mates to check if they get attacked
    /// </summary>
    public override void ChooseTarget()
    {
        print("ChooseTarget RetaliateFireControll");

        FireControl[] fireControlls = FindObjectsByType<FireControl>();
        foreach (FireControl fireControll in fireControlls)
        {
            if (fireControll.TeamId == TeamId)
                fireControll.gameObject.GetComponent<HealthSystem>().OnTakeDamage += HandleDamageTaken;
        }
    }

    public void HandleDamageTaken(Character target, float amplifier)
    {
        this.target = target;
        InvokeChosenTarget();
    }

    public override void CoppyDataFrom(FireControl source)
    {
        RetaliateFireControll sourceData = (RetaliateFireControll)source;
        
        maxViewDistance = sourceData.maxViewDistance;
    }
}
