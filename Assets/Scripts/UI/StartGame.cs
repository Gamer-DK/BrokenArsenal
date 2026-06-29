using System;
using UnityEngine;
public class StartGame:MonoBehaviour
{
    private event Action OnStartGame;
    public void Initionalize(ObjectResolver resolver)
    {
        OnStartGame += () => resolver.Resolve<GameStateMachine>().SwitchState<GameMenue>();
    }
    public void OnStart() => OnStartGame?.Invoke();
}