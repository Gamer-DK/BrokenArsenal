using UnityEngine;
public class CardInteractions : MonoBehaviour
{
    public void PickUp(Transform parent) => transform.SetParent(parent);

    public void PutDown() => transform.parent = null;
}