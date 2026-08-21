using System.Threading.Tasks;
using UnityEngine;
public class GameMenue : GameStateMachine
{
    private static readonly string[] uiElements = { "BlackSmith", "Library", "GuildHeadquaters", "Tavern", "GateHouse" };

    protected override async Task StartState()
    {
        await base.StartState();
        InstantiateMenue();
    }

    private void InstantiateMenue()
    {
        foreach (string uiElement in uiElements)
        {
            GameObject elementPrefab = Resources.Load<GameObject>($"Prefabs/{uiElement}");
            if (elementPrefab == null)
            {
                Debug.LogError($"Missing menu prefab: Prefabs/{uiElement}");
                continue;
            }

            GameObject element = Instantiate(elementPrefab);
            gameObjects.Add(element);
        }
    }
}
