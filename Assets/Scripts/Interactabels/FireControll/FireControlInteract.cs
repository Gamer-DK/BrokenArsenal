using System.Collections.Generic;
using UnityEngine;
public class FireControlInteract : MonoBehaviour
{
    [SerializeField] private List<GameObject> fireControlObjects;
    private void Awake()
    {
        Character character = transform.parent.GetComponentInChildren<Character>();
        if (character == null)
        {
            gameObject.SetActive(false);
            return;
        }

        foreach (GameObject obj in fireControlObjects)
        {
            SelectFireControlInteract fireControlInteract = obj.GetComponent<SelectFireControlInteract>();
            fireControlInteract.Initionalize(character);
            
            if(fireControlInteract.FireControl.GetType() == typeof(StandaardFireControll))
                fireControlInteract.ApplyNewFireControll();
        }
    }
    // public void ActivateFireControllMenue()
    // {
    //     foreach (GameObject obj in fireControlObjects)
    //         obj.SetActive(true);
    // }
    // public void CloseFireControllMenue()
    // {
    //     foreach (GameObject obj in fireControlObjects)
    //         obj.SetActive(false);
    // }
}