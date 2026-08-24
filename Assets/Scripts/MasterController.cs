using UnityEngine;
//Bedoeling is dat dit script alle scripten zou aansturen.
public class MasterController : MonoBehaviour
{
    private ObjectResolver objectResolver = new ObjectResolver();
    private GameObject game;
    private void Start()
    {
        DeclearScreenInfo();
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
}
