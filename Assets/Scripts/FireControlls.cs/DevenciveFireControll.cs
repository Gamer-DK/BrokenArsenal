using UnityEngine;
public class DevenciveFireControll : FireControl
{
    //ToDo:Make character wanting to take the incomming attacks
    //ToDo:Make the character supper slow
    //ToDo:The character will never initionalize attacks
    public override void ChooseTarget() => target = null;
    public override void ChooseTarget(GameObject attacker)
    {
        throw new System.NotImplementedException();
    }
}