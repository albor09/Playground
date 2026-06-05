using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private int maxSlots = 20;
    public int MaxSlots => maxSlots;

    private ItemStack[] _itemStacks;

    public event System.Action OnInventoryChanged;

    private void Awake()
    {
        _itemStacks = new ItemStack[maxSlots];
    }

    public int AddItem(ItemStack itemStack)
    {
        ItemStack remaining = itemStack.Clone() as ItemStack;
        for (int i = 0; i < _itemStacks.Length; i++)
        {
            if (_itemStacks[i] == null)
            {
                _itemStacks[i] = itemStack;
                OnInventoryChanged?.Invoke();
                return 0; // All items added
            }
            else if (_itemStacks[i].Equals(itemStack) && !_itemStacks[i].IsFull)
            {
                remaining = _itemStacks[i].Add(remaining);
                if (remaining.IsEmpty)
                {
                    OnInventoryChanged?.Invoke();
                    return 0; // All items added
                }
            }
        }
        OnInventoryChanged?.Invoke();
        return remaining.Quantity; // Not enough space to add all items
    }

    public int RemoveItem(ItemStack itemStack)
    {
        ItemStack remaining = itemStack.Clone() as ItemStack;
        for (int i = 0; i < _itemStacks.Length; i++)
        {
            if (_itemStacks[i] != null && _itemStacks[i].Equals(itemStack))
            {
                remaining = _itemStacks[i].Subtract(remaining);
                if (_itemStacks[i].IsEmpty)
                    _itemStacks[i] = null; // Clear the slot    
                if (remaining.IsEmpty)
                {
                    OnInventoryChanged?.Invoke();
                    return 0; // All items removed
                }
            }
        }
        OnInventoryChanged?.Invoke();
        return remaining.Quantity; // Not enough items to remove
    }

    public int RemoveItemAtIndex(ItemStack itemStack, int index)
    {
        if (index < 0 || index >= _itemStacks.Length || _itemStacks[index] == null || !_itemStacks[index].Equals(itemStack))
            return itemStack.Quantity; // Invalid index or empty slot or different item

        ItemStack remaining = _itemStacks[index].Subtract(itemStack);
        if (_itemStacks[index].IsEmpty)
            _itemStacks[index] = null; // Clear the slot

        OnInventoryChanged?.Invoke();
        return remaining.Quantity; // Return remaining quantity that couldn't be removed
    }




    public ItemStack GetItemStacksAtSlot(int slot)
    {
        if (slot < 0 || slot >= _itemStacks.Length)
            return null;
        return _itemStacks[slot];
    }

    public static void TransferItem(Inventory from, Inventory to, ItemStack itemStack)
    {
        var stack = itemStack.Clone() as ItemStack;
        int RemovalRemaining = from.RemoveItem(stack);
        int toAdd = stack.Quantity - RemovalRemaining;
        if (toAdd > 0)
        {
            stack.Quantity = toAdd;
            int addRemaining = to.AddItem(stack);
            if (addRemaining > 0)
            {
                stack.Quantity = addRemaining;
                from.AddItem(stack);
            }
        }
    }
}



