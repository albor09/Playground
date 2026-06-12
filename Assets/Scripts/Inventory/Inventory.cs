using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] private int maxSlots = 20;
    [SerializeField] private int stackSizeOverride = -1;
    public int MaxSlots => maxSlots;

    private ItemStack[] _itemStacks;

    public event System.Action OnInventoryChanged;

    private void Awake()
    {
        _itemStacks = new ItemStack[maxSlots];
    }

    public ItemStack AddItem(ItemStack itemStack)
    {
        ItemStack remaining = itemStack.Clone() as ItemStack;
        for (int i = 0; i < _itemStacks.Length; i++)
        {
            if (_itemStacks[i] == null)
            {
                _itemStacks[i] = remaining.Clone() as ItemStack;
                _itemStacks[i].Quantity = 0;
                remaining = _itemStacks[i].Add(remaining, stackSizeOverride);
                if (remaining.IsEmpty)
                {
                    OnInventoryChanged?.Invoke();
                    return null; // All items added
                }
            }
            else if (_itemStacks[i].Equals(remaining) && !_IsStackFull(_itemStacks[i]))
            {
                remaining = _itemStacks[i].Add(remaining);
                if (remaining.IsEmpty)
                {
                    OnInventoryChanged?.Invoke();
                    return null; // All items added
                }
            }
        }
        OnInventoryChanged?.Invoke();
        return remaining; // Not enough space to add all items
    }

    public ItemStack AddItemAtIndex(ItemStack itemStack, int index)
    {
        ItemStack remaining = itemStack.Clone() as ItemStack;
        if (index < 0 || index >= _itemStacks.Length)
            return remaining; // Invalid index

        if (_itemStacks[index] == null)
        {
            _itemStacks[index] = remaining.Clone() as ItemStack;
            _itemStacks[index].Quantity = 0;
            remaining = _itemStacks[index].Add(remaining, stackSizeOverride);
            OnInventoryChanged?.Invoke();
            if (remaining.IsEmpty)
            {
                return null; // All items added
            }
            else
            {
                return remaining;
            }
        }
        else if (_itemStacks[index].Equals(itemStack) && !_IsStackFull(_itemStacks[index]))
        {
            remaining = _itemStacks[index].Add(remaining, stackSizeOverride);
            if (remaining.IsEmpty)
            {
                OnInventoryChanged?.Invoke();
                return null; // All items added
            }
            else
            {
                OnInventoryChanged?.Invoke();
                return remaining; // Not enough space to add all items
            }
        }
        return itemStack; // Slot occupied by a different item
    }

    public ItemStack RemoveItem(ItemStack itemStack)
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
                    return null; // All items removed
                }
            }
        }
        OnInventoryChanged?.Invoke();
        return remaining; // Not enough items to remove
    }

    public ItemStack RemoveItemAtIndex(ItemStack itemStack, int index)
    {
        if (index < 0 || index >= _itemStacks.Length || _itemStacks[index] == null || !_itemStacks[index].Equals(itemStack))
            return itemStack; // Invalid index or empty slot or different item

        ItemStack remaining = _itemStacks[index].Subtract(itemStack);
        if (_itemStacks[index].IsEmpty)
            _itemStacks[index] = null; // Clear the slot

        OnInventoryChanged?.Invoke();
        return remaining; // Return remaining quantity that couldn't be removed
    }




    public ItemStack GetItemStacksAtSlot(int slot)
    {
        if (slot < 0 || slot >= _itemStacks.Length || _itemStacks[slot] == null)
            return null;
        return _itemStacks[slot].Clone() as ItemStack;
    }

    public static void TransferItem(Inventory from, Inventory to, ItemStack itemStack, int fromIndex = -1, int toIndex = -1)
    {
        var stack = itemStack.Clone() as ItemStack;
        ItemStack removalRemaining = fromIndex != -1 ? from.RemoveItemAtIndex(stack, fromIndex) : from.RemoveItem(stack);
        ItemStack toAdd = stack;
        if (removalRemaining != null && !removalRemaining.IsEmpty)
        {
            toAdd.Subtract(removalRemaining);
        }
        if (!toAdd.IsEmpty)
        {
            ItemStack addRemaining = toIndex != -1 ? to.AddItemAtIndex(stack, toIndex) : to.AddItem(stack);
            if (addRemaining != null)
            {
                from.AddItem(addRemaining);
            }
        }
    }

    public static void SwapItems(Inventory inv1, Inventory inv2, int index1, int index2)
    {
        var stack1 = inv1.GetItemStacksAtSlot(index1);
        var stack2 = inv2.GetItemStacksAtSlot(index2);

        if (stack1 != null)
            inv1.RemoveItemAtIndex(stack1, index1);
        if (stack2 != null)
            inv2.RemoveItemAtIndex(stack2, index2);

        if (stack1 != null)
            inv2.AddItemAtIndex(stack1, index2);
        if (stack2 != null)
            inv1.AddItemAtIndex(stack2, index1);
    }

    private bool _IsStackFull(ItemStack stack)
    {
        if (stackSizeOverride != -1 && stack.Quantity >= stackSizeOverride) return true;
        return stack.IsFull;
    }
}



