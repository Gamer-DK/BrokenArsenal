using System.Threading.Tasks;
using UnityEngine;
public class GameMenue : GameStateMachine
{
    string[] UIElements = new string[] { "BlackSmith", "Library", "GuildHeadquaters", "Tavern", "GateHouse" };
    protected override async Task StartState()
    {
        await base.StartState();
        InstantiateMenue();
        await objectResolver.Resolve<LoadScreen>()?.CloseLoadScreen();
    }

    private void InstantiateMenue()
    {
        foreach (string UIElement in UIElements)
        {
            var element = Instantiate(Resources.Load<GameObject>($"/Prefabs/UI/{UIElement}"));
            gameObjects.Add(element);
            objectResolver.Register(element.GetComponent<IUIElement>());
        }

    }
}