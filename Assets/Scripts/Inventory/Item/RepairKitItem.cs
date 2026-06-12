
using UnityEngine;

[CreateAssetMenu(fileName = "RepairKitItem", menuName = "Inventory/Items/RepairKitItem")]
class RepairKitItem : DurabilityItem
{
    public int RepairSpeed;

    public override bool CanUse(ItemUseContext context)
    {
        if (context.cell == null || context.gridMap == null) return false;

        var building = context.gridMap.GetBuildingAtCell(context.cell);
        if (building == null || building.Health >= building.MaxHealth) return false;
        return true;
    }

    protected override bool UseItem(ItemUseContext context, float deltaTime)
    {
        if (context.cell == null || context.gridMap == null) return false;

        var building = context.gridMap.GetBuildingAtCell(context.cell);
        if (building == null || building.Health >= building.MaxHealth) return false;

        building.Health += RepairSpeed * deltaTime;
        return true;
    }
}