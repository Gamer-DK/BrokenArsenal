using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
public class GameStateMachine : MonoBehaviour
{
    protected ObjectResolver objectResolver;
    protected List<GameObject> gameObjects;
    protected Vector2 screenBounds;
    protected void Start()
    {
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
        StartState();
    }
    protected virtual async Task StartState()
    {
        gameObjects = new();
    }
}