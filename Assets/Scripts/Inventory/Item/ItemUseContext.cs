using UnityEngine;

public class ItemUseContext
{
    public readonly ItemStack itemStack;
    public readonly int inventorySlotIndex;
    public readonly GridMap gridMap;
    public readonly Vector3 position;
    public readonly Cell cell;

    public ItemUseContext(ItemStack itemStack, int inventorySlotIndex, GridMap gridMap, Vector3 position, Cell cell)
    {
        this.itemStack = itemStack;
        this.inventorySlotIndex = inventorySlotIndex;
        this.gridMap = gridMap;
        this.position = position;
        this.cell = cell;

    }
}