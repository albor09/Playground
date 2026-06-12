using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class Item : ScriptableObject
{
    public string ItemTag;
    public string ItemName;
    public string Description;
    [Range(1, 512)]
    public int StackSize;
    public Sprite Icon;
    public ItemType ItemType;

    public virtual ItemStack CreateItemStack(int quantity) => new RegularItemStack(this, quantity);
}

public enum ItemType
{
    None,
    Building,
    Resource,
    Tool
}
