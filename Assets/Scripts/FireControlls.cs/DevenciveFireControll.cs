using UnityEngine;
public class DevenciveFireControll : FireControl
{
    public override void ChooseTarget() => target = null;
    public override void ChooseTarget(GameObject attacker) => ChooseTarget();
    public override void CoppyDataFrom(FireControl source) { }
}