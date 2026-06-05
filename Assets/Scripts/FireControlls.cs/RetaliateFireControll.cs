using UnityEngine;
public class RetaliateFireControll : FireControl
{
    //ToDO:Make the character not initiate attacks
    //ToDO:Make the character attack the character that attacked first
    //ToDo:When the character attacks the opponent will never fight back
    public override void ChooseTarget()
    {
        throw new System.NotImplementedException();
    }
    public override void ChooseTarget(GameObject attacker)
    {
        target = attacker;
        InvokeChosenTarget();
    }
}