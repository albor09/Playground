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
    public abstract bool IsUnit { get; }


    public abstract bool Equals(ItemStack other);

    public abstract ItemStack Add(ItemStack other, int itemStackSizeOverride = -1);
    public abstract ItemStack Subtract(ItemStack other);

    public abstract ItemStack GetPortion(float portion);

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

    public override bool IsUnit => _quantity == 1;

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

    public override ItemStack Add(ItemStack other, int itemStackSizeOverride = -1)
    {
        int stackSize = itemStackSizeOverride != -1 ? itemStackSizeOverride : item.StackSize;
        if (!other.item.Equals(this.item))
            throw new ArgumentException("Cannot add ItemStacks of different items");

        int spaceLeft = stackSize - this.Quantity;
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

    public override ItemStack GetPortion(float portion)
    {
        return new RegularItemStack(item, (int)(_quantity * portion));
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

    override public ItemStack Add(ItemStack other, int itemStackSizeOverride)
    {
        int prevQuantity = this.Quantity;
        var addRemaining = base.Add(other, itemStackSizeOverride);
        int added = other.Quantity - addRemaining.Quantity;
        if (added > 0)
        {
            var otherHealthPercentage = (other as BuildingItemStack).buildingHealthPercentage;
            // If items were added, we can average the health percentages
            this.buildingHealthPercentage = (this.buildingHealthPercentage * prevQuantity + otherHealthPercentage * added) / this.Quantity;
        }
        return new BuildingItemStack(item as BuildingItem, addRemaining.Quantity, (other as BuildingItemStack).buildingHealthPercentage); // Return remaining quantity that couldn't be added with its health percentage
    }

    override public ItemStack Subtract(ItemStack other)
    {
        var r = base.Subtract(other);
        return new BuildingItemStack(item as BuildingItem, r.Quantity, this.buildingHealthPercentage);
    }

    public override ItemStack GetPortion(float portion)
    {
        var basePortion = base.GetPortion(portion);
        return new BuildingItemStack(item as BuildingItem, basePortion.Quantity, buildingHealthPercentage);
    }
}

class DurabilityItemStack : ItemStack
{
    public override int Quantity
    {
        get => Mathf.CeilToInt(_durability / _durabilityItem.MaxDurability);
        set => _durability = Mathf.Max(0, Mathf.Min(value * _durabilityItem.MaxDurability, _durabilityItem.MaxDurability * item.StackSize));
    }

    public override bool IsEmpty => _durability <= 0;

    public override bool IsFull => _durability >= _durabilityItem.MaxDurability * item.StackSize;

    public float Durability
    {
        get => _durability;
        set => _durability = Mathf.Max(0, Mathf.Min(value, _durabilityItem.MaxDurability * item.StackSize));
    }

    public float DurabilityOfCurrentItemPercentage => _durability % _durabilityItem.MaxDurability == 0 ? 1 : _durability % _durabilityItem.MaxDurability / _durabilityItem.MaxDurability;

    public override bool IsUnit => _durability <= _durabilityItem.MaxDurability;

    private float _durability;

    private DurabilityItem _durabilityItem;

    public DurabilityItemStack(DurabilityItem item, float durability) : base(item)
    {
        _durability = durability;
        _durabilityItem = item;
    }

    public override ItemStack Add(ItemStack other, int itemStackSizeOverride = -1)
    {
        int stackSize = itemStackSizeOverride != -1 ? itemStackSizeOverride : item.StackSize;
        if (!other.item.Equals(this.item))
            throw new ArgumentException("Cannot add ItemStacks of different items");

        float durabilityLeft = _durabilityItem.MaxDurability * stackSize - this._durability;
        float toAdd = Mathf.Min(durabilityLeft, (other as DurabilityItemStack)._durability);
        this._durability += toAdd;
        return new DurabilityItemStack(item as DurabilityItem, ((other as DurabilityItemStack)._durability - toAdd) / _durabilityItem.MaxDurability); // Return remaining quantity that couldn't be added
    }

    public override bool Equals(ItemStack other)
    {
        if (other != null && other.item.Equals(this.item) && other is DurabilityItemStack otherDurabilityStack)
        {
            return true;
        }
        return false;
    }

    public override ItemStack Subtract(ItemStack other)
    {
        if (!other.item.Equals(this.item))
            throw new ArgumentException("Cannot subtract ItemStacks of different items");

        float toRemove = Mathf.Min(this._durability, (other as DurabilityItemStack)._durability);
        this._durability -= toRemove;
        return new DurabilityItemStack(item as DurabilityItem, (other as DurabilityItemStack)._durability - toRemove); // Return the quantity that was removed
    }

    public override ItemStack GetPortion(float portion)
    {
        return new DurabilityItemStack(_durabilityItem, Durability * portion);
    }
}