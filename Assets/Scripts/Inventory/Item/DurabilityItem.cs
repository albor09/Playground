using UnityEngine;

abstract class DurabilityItem : OverTimeUseItem
{
    public int MaxDurability;

    protected abstract bool UseItem(ItemUseContext context, float deltaTime);

    public override ItemStack CreateItemStack(int quantity) => new DurabilityItemStack(this, quantity * MaxDurability);

    public override bool Use(ItemUseContext context, float deltaTime)
    {
        DurabilityItemStack durabilityStack = context.itemStack as DurabilityItemStack;
        float canUseDurability = Mathf.Min(deltaTime, durabilityStack.Durability);
        if (UseItem(context, canUseDurability))
        {
            var stackToRemove = context.itemStack.item.CreateItemStack(0) as DurabilityItemStack;
            stackToRemove.Durability = canUseDurability;
            context.inventory.RemoveItemAtIndex(stackToRemove, context.inventorySlotIndex);

            return true;
        }
        return false;
    }
}