using System.Threading.Tasks;
using UnityEngine;
public class MainMenue : GameStateMachine
{
    LoadScreen loadScreen;
    GameObject mainMenue;
    protected override async Task StartState()
    {
        await base.StartState();
        await InstantiateLoadScreen();
        await InstantiateMainMenue();
    }
    private async Task InstantiateLoadScreen()
    {
        var screenObject = new GameObject("LoadScreen");

        screenObject.transform.localPosition = new Vector3(0, 0, -9);
        loadScreen = screenObject.AddComponent<LoadScreen>();
        objectResolver.Register(loadScreen);
        await loadScreen.StartLoadScreen();
    }
    private async Task InstantiateMainMenue()
    {
        mainMenue = Instantiate(Resources.Load<GameObject>("/prefabs/MainMenue"));
        gameObjects.Add(mainMenue);
        objectResolver.Register(mainMenue.GetComponentInChildren<StartGame>());
    }
}