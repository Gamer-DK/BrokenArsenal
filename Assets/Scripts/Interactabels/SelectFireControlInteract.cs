using System.Collections.Generic;
using UnityEngine;
public class SelectFireControlInteract : MonoBehaviour
{
    [SerializeField] private FireControl fireControl;
    GameObject parentObject;
    FireControl currentFireControl;
    private void Awake() => parentObject = transform.parent.GetComponentInParent<Character>()?.gameObject;

    public void ApplyNewFireControll()
    {
        if(parentObject == null)
        {
            Debug.LogWarning("no parent found with Character Component");
            return;
        }
        currentFireControl = parentObject.GetComponent<FireControl>();
        if (currentFireControl != null)
            Destroy(currentFireControl);
        else
            Debug.LogWarning($"No existing FireControl found on {parentObject.name}, adding new one.");
        parentObject.AddComponent(fireControl.GetType());
    }
}