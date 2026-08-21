using UnityEngine;
public class MasterController : MonoBehaviour
{
    private ObjectResolver objectResolver;
    private GameObject game;
    private void Start()
    {
        objectResolver = new();
        DeclearScreenInfo();
        InstantiateLoadScreen();
        InstantiateGame();
        StopLoadScreen();
    }
    private void DeclearScreenInfo()
    {
        Vector3 screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
        ScreenInfo screenInfo = new()
        {
            Width = screenBounds.x,
            Height = screenBounds.y
        };
        objectResolver.Register(screenInfo);
    }
    private void InstantiateLoadScreen()
    {
        GameObject screenObject = new GameObject("LoadScreen");
        screenObject.transform.localPosition = new Vector3(0, 0, -9);
        objectResolver.Register(screenObject.AddComponent<LoadScreen>());
    }
    private void InstantiateGame()
    {
        game = new GameObject("Game");
        game.AddComponent<GameMenue>().Initionalize(objectResolver);
    }
    private void StopLoadScreen()
    {
        
    }

}
