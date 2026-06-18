using UnityEngine;
public class ScrollArrow : MonoBehaviour
{
    [Range(-1,1)][SerializeField] private int direction;
    private InventoryManager inventory;
    public void Initionalize(InventoryManager inventoryManager)
    {
        inventory = inventoryManager;
    }
    public void Scroll()
    {
        inventory.Scroll(direction);
    }
}