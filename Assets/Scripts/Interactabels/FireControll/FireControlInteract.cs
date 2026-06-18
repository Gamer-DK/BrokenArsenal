using System.Collections.Generic;
using UnityEngine;
public class FireControlInteract : MonoBehaviour
{
    [SerializeField] private List<GameObject> fireControlObjects;
    private void Awake()
    {
        GameObject character = transform.parent.GetComponentInChildren<Character>()?.gameObject;
        if (character == null)
        {
            gameObject.SetActive(false);
            return;
        }
        foreach(GameObject obj in fireControlObjects)
            obj.GetComponent<SelectFireControlInteract>().Initionalize(character);
    }
    public void ActivateFireControllMenue()
    {
        foreach (GameObject obj in fireControlObjects)
            obj.SetActive(true);
    }
    public void CloseFireControllMenue()
    {
        foreach (GameObject obj in fireControlObjects)
            obj.SetActive(false);
    }
}