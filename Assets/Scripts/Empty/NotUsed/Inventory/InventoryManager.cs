using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    ScreenInfo screenInfo;
    GameObject inventoryObj;
    List<Character> inventory = new List<Character>();
    List<Character> filteredInventory = new List<Character>();
    Character[,] displayInventory = new Character[1,7];
    int scrollIndex;
    const int Down = -1;
    const int Up = 1;
    public void Initionalize(ObjectResolver objectResolver)
    {
        screenInfo = objectResolver.Resolve<ScreenInfo>();
        MakeNewInventory();
    }
    private void MakeNewInventory()
    {
        inventoryObj = GameObject.CreatePrimitive(PrimitiveType.Quad);
        inventoryObj.transform.position = transform.position;
        // Quad is 1x1 units by default; scale to desired world dimensions
        inventoryObj.transform.localScale = new Vector3(screenInfo.Width, screenInfo.Height/2, 1f);
    }
    public void Scroll(int scrollDirection)
    {
        scrollDirection = Mathf.Clamp(scrollDirection, Down, Up);
        scrollIndex = Mathf.Clamp(scrollIndex + scrollDirection, 0, inventory.Count);

    }
    public void FilterInventory<Filter>() where Filter : IFilter
    {
        filteredInventory = new();
        foreach(Character card in inventory)
        {
            if(card is Filter)
                filteredInventory.Add(card);
        }
    }
}
