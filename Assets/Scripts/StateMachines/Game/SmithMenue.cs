using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
public class SmithMenue : GameStateMachine
{
    /*string[] UIElements = new string[] { "UpButton", "DownButton" };
    InventoryManager inventoryManager;
    protected override async Task StartState()
    {
        await base.StartState();
        inventoryManager = objectResolver.Resolve<InventoryManager>();
        if (inventoryManager is not InventoryManager)
            CreateNewInventoryManager();
        LoadScrollButtons();
        await objectResolver.Resolve<LoadScreen>()?.CloseLoadScreen();
    }
    private void CreateNewInventoryManager()
    {
        inventoryManager = new GameObject("InventoryManager").AddComponent<InventoryManager>();
        objectResolver.Register(inventoryManager);
    }
    private void LoadScrollButtons()
    {
        foreach (string UIElement in UIElements)
        {
            GameObject element = Instantiate(Resources.Load<GameObject>($"/Prefabs/UI/{UIElement}"));
            gameObjects.Add(element);
            //element.GetComponent<ScrollComponent>().Initionalize(objectResolver.Resolve<ScreenInfo>(), inventoryManager);
        }
    }*/

}