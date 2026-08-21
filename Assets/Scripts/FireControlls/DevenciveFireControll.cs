using UnityEngine;
public class DevenciveFireControll : FireControl
{
    public override void ChooseTarget()
    {
        print("ChooseTarget DevenciveFireControll");
        target = null;
    }
    public override void CoppyDataFrom(FireControl source) { }
}
