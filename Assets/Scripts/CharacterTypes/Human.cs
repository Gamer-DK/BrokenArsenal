using UnityEngine;
public class Human : Character
{
    protected override void Awake()
    {
        base.Awake();
        Health = 100f;
    }
}
