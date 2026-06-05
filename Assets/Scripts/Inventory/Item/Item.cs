using UnityEngine;

public abstract class Item : ScriptableObject
{
    public string ItemTag;
    public string ItemName;
    public string Description;
    [Range(1, 512)]
    public int StackSize;
    public Sprite Icon;
    public ItemType ItemType;

    public abstract ItemStack CreateItemStack(int quantity);
}

public enum ItemType
{
    None,
    Building,
    Resource,
    Tool
}
