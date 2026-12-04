using UnityEngine;

public class Inventory : MonoBehaviour
{
    public ItemData currentItem;

    public bool IsEmpty()
    {
        return currentItem == null;
    }

    public void AddItem(ItemData item)
    {
        Debug.Log("Adding to inventory: " + item.name);
        currentItem = item;
    }

    public void RemoveItem()
    {
        Debug.Log("Removing: " + currentItem.name);
        currentItem = null;
    }
}
