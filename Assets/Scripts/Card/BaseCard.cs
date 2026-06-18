using System;

using UnityEngine;
public class BaseCard : MonoBehaviour
{
    private GameObject collidedObject;
    public void GetReleased()
    {
        IAmInventory inventoryObject = collidedObject.GetComponent<IAmInventory>();
        gameObject.transform.parent = null;
        if (inventoryObject != null)
        {
            inventoryObject.Add(this);
            if (inventoryObject is CharacterBuilder)
            {
                IDeepCoppy<object>[] deepCoppies = GetComponents<IDeepCoppy<object>>();
                foreach (IDeepCoppy<object> deepCoppy in deepCoppies)
                {
                    IDeepCoppy<object> coppiedComponend = (IDeepCoppy<object>)collidedObject.AddComponent(deepCoppy.GetType());
                    coppiedComponend.CoppyDataFrom(deepCoppy);
                }
            }

        }
        else
            throw new NotImplementedException();
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        collidedObject = collision.gameObject;
    }
}