using UnityEngine;
public class CardInteractions : MonoBehaviour
{
    Transform parent;
    void Awake() => parent = FindAnyObjectByType<Cursor>().transform;
    public void PickUp() => transform.SetParent(parent);

    public void PutDown() => transform.parent = null;
}