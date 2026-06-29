using UnityEngine;
public class RetaliateFireControll : FireControl
{
    //ToDo:When the character attacks the opponent will never fight back
    /// <summary>
    /// Searches all team mates to check if they get attacked
    /// </summary>
    public override void ChooseTarget()
    {
        FireControl[] fireControlls = FindObjectsByType<FireControl>();
        foreach(FireControl fireControll in fireControlls)
        {
            if(fireControll.TeamId == TeamId)
                fireControll.gameObject.GetComponent<HealthSystem>().OnTakeDamage += ChooseTarget;
        }
    }
    public void ChooseTarget(BaseWeapon attackerWeapon)
    {
        target = attackerWeapon.gameObject;
        InvokeChosenTarget();
    }

    public override void CoppyDataFrom(FireControl source)
    {

    }
}