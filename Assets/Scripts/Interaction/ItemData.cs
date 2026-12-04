using UnityEngine;

[CreateAssetMenu(menuName ="Items/Item")]
public class ItemData : ScriptableObject
{
    public string itemName;
    public GameObject handPrefab;
    public GameObject worldPrefab;
}
