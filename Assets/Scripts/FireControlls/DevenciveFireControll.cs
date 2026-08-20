using UnityEngine;
public class DevenciveFireControll : FireControl
{
    public override void ChooseTarget() => target = null;
    public override void ChooseTarget(Character attacker) => target = null;
    public override void CoppyDataFrom(FireControl source) { }
}