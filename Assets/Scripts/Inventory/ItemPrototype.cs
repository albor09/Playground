using UnityEngine;

public class ItemPrototype : ScriptableObject
{
    public string itemTag;
    public string itemName;
    public string description;
    public int stackSize;
    public Sprite icon;
    public ItemType itemType;
}


public enum ItemType
{
    None,
    Building,
    Resource,
    Tool
}
