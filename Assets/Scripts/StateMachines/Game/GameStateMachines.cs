using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
public class GameStateMachine : MonoBehaviour
{
    protected List<GameObject> gameObjects;
    protected ObjectResolver objectResolver;

    public virtual void Initionalize(ObjectResolver objectResolver)
    {
        this.objectResolver = objectResolver;
        StartState();
    }

    protected virtual async Task StartState()
    {
        //await objectResolver.Resolve<LoadScreen>().StartLoadScreen();
        gameObjects = new();
    }
    public void SwitchState<State>() where State : GameStateMachine
    {
        gameObject.AddComponent<State>();
        Destroy(this);
    }
}