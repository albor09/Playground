using System;
using UnityEngine;

public abstract class ItemStack : IEquatable<ItemStack>, ICloneable
{
    public readonly Item item;
    public abstract int Quantity { get; set; }

    public ItemStack(Item item)
    {
        this.item = item;
    }

    public abstract bool IsEmpty { get; }
    public abstract bool IsFull { get; }

    public abstract bool Equals(ItemStack other);

    public abstract ItemStack Add(ItemStack other);
    public abstract ItemStack Subtract(ItemStack other);

    public object Clone()
    {
        return this.MemberwiseClone();
    }
}

public class RegularItemStack : ItemStack
{
    private int _quantity;
    public override int Quantity
    {
        get => _quantity;
        set => _quantity = Mathf.Max(0, Mathf.Min(value, item.StackSize));
    }

    public override bool IsEmpty => _quantity <= 0;
    public override bool IsFull => _quantity >= item.StackSize;

    public RegularItemStack(Item item, int quantity) : base(item)
    {
        _quantity = Mathf.Max(0, Mathf.Min(quantity, item.StackSize));
    }


    public override bool Equals(ItemStack other)
    {
        if (other != null && other.item.Equals(this.item))
        {
            return true;
        }
        return false;
    }

    public override ItemStack Add(ItemStack other)
    {
        if (!other.item.Equals(this.item))
            throw new ArgumentException("Cannot add ItemStacks of different items");

        int spaceLeft = item.StackSize - this.Quantity;
        int toAdd = Mathf.Min(spaceLeft, other.Quantity);
        this.Quantity += toAdd;
        return new RegularItemStack(item, other.Quantity - toAdd); // Return remaining quantity that couldn't be added

    }

    public override ItemStack Subtract(ItemStack other)
    {
        if (!other.item.Equals(this.item))
            throw new ArgumentException("Cannot subtract ItemStacks of different items");

        int toRemove = Mathf.Min(this.Quantity, other.Quantity);
        this.Quantity -= toRemove;
        return new RegularItemStack(item, other.Quantity - toRemove); // Return remaining quantity that couldn't be removed
    }

}

public class BuildingItemStack : RegularItemStack
{
    public float buildingHealthPercentage;

    public BuildingItemStack(BuildingItem item, int quantity, float buildingHealthPercentage) : base(item, quantity)
    {
        this.buildingHealthPercentage = buildingHealthPercentage;
    }

    public override bool Equals(ItemStack other)
    {
        return
        base.Equals(other)
        && other is BuildingItemStack otherBuildingStack
        && ((this.buildingHealthPercentage != 1 && otherBuildingStack.buildingHealthPercentage != 1)
            || (this.buildingHealthPercentage == 1 && otherBuildingStack.buildingHealthPercentage == 1));
    }

    override public ItemStack Add(ItemStack other)
    {
        int prevQuantity = this.Quantity;
        var addRemaining = base.Add(other);
        int added = other.Quantity - addRemaining.Quantity;
        if (added > 0)
        {
            var otherHealthPercentage = (other as BuildingItemStack).buildingHealthPercentage;
            // If items were added, we can average the health percentages
            this.buildingHealthPercentage = (this.buildingHealthPercentage * prevQuantity + otherHealthPercentage * added) / this.Quantity;
        }
        return addRemaining;
    }
}

