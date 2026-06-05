using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "New Building Item", menuName = "Inventory/Building Item")]
public class BuildingItem : SingleUseItem
{
    public GridObject buildingPrefab;
    public GridObject ghostPrefab;

    public override bool CanUse(ItemUseContext context)
    {
        var cellRect = context.gridMap.VectorToCellRect(context.position, buildingPrefab.size);
        return context.gridMap.IsCellRectFree(cellRect);
    }

    public override ItemStack CreateItemStack(int quantity) => new BuildingItemStack(this, quantity, 1);

    public override bool Use(ItemUseContext context)
    {
        var cellRect = context.gridMap.VectorToCellRect(context.position, buildingPrefab.size);
        if (!context.gridMap.IsCellRectFree(cellRect)) return false;

        var building = GameObject.Instantiate(buildingPrefab);
        building.Health = building.MaxHealth * (context.itemStack as BuildingItemStack).buildingHealthPercentage;
        building.GetComponents<IBuildingInitialize>().ToList().ForEach(i => i.InitializeBuilding());
        try
        {
            context.gridMap.PlaceObject(building, cellRect);
            var stack = context.itemStack.Clone() as ItemStack;
            stack.Quantity = 1;
            context.inventory.RemoveItemAtIndex(stack, context.inventorySlotIndex);
        }
        catch (GridObjectPlacementException)
        {
            GameObject.Destroy(building);
            return false;
        }
        return true;
    }
}