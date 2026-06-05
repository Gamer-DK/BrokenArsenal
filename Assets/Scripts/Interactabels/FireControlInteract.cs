using System.Collections.Generic;
using UnityEngine;
public class FireControlInteract : MonoBehaviour
{
    [SerializeField] private List<GameObject> fireControlObjects;
    public void ActivateFireControllMenue()
    {
        foreach (var obj in fireControlObjects)
            obj.SetActive(true);
    }
    public void CloseFireControllMenue()
    {
        foreach (var obj in fireControlObjects)
            obj.SetActive(false);
    }
}