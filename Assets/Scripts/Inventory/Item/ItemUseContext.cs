using UnityEngine;

public class ItemUseContext
{
    public readonly ItemStack itemStack;
    public readonly Inventory inventory;
    public readonly int inventorySlotIndex;
    public readonly GridMap gridMap;
    public readonly Vector3 position;
    public readonly Cell cell;

    public ItemUseContext(ItemStack itemStack, Inventory inventory, int inventorySlotIndex, GridMap gridMap, Vector3 position, Cell cell)
    {
        this.itemStack = itemStack;
        this.inventory = inventory;
        this.inventorySlotIndex = inventorySlotIndex;
        this.gridMap = gridMap;
        this.position = position;
        this.cell = cell;

    }
}