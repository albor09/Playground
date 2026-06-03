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

    public int AddItem(Item item, int quantity)
    {
        int remainingQuantity = quantity;
        for (int i = 0; i < _itemStacks.Length; i++)
        {
            if (_itemStacks[i] != null
                && _itemStacks[i].item.Equals(item)
                    && _itemStacks[i].quantity < item.prototype.stackSize)
            {
                int spaceLeft = item.prototype.stackSize - _itemStacks[i].quantity;
                int toAdd = Mathf.Min(spaceLeft, remainingQuantity);
                _itemStacks[i].quantity += toAdd;
                remainingQuantity -= toAdd;
                if (remainingQuantity <= 0)
                {
                    OnInventoryChanged?.Invoke();
                    return 0;
                }
            }

        }
        for (int i = 0; i < _itemStacks.Length; i++)
        {
            if (_itemStacks[i] == null)
            {
                int toAdd = Mathf.Min(item.prototype.stackSize, remainingQuantity);
                _itemStacks[i] = new ItemStack(item, toAdd);
                remainingQuantity -= toAdd;
                if (remainingQuantity <= 0)
                {
                    OnInventoryChanged?.Invoke();
                    return 0; // All items added
                }
            }


        }
        return remainingQuantity; // Not enough space, return remaining quantity

    }

    public int RemoveItem(Item item, int quantity)
    {
        int remainingQuantity = quantity;
        for (int i = 0; i < _itemStacks.Length; i++)
        {
            if (_itemStacks[i] != null && _itemStacks[i].item.Equals(item))
            {
                int toRemove = Mathf.Min(_itemStacks[i].quantity, remainingQuantity);
                _itemStacks[i].quantity -= toRemove;
                remainingQuantity -= toRemove;
                if (_itemStacks[i].quantity <= 0)
                    _itemStacks[i] = null; // Clear the slot    
                if (remainingQuantity <= 0)
                {
                    OnInventoryChanged?.Invoke();
                    return 0; // All items removed
                }
            }
        }
        OnInventoryChanged?.Invoke();
        return remainingQuantity; // Not enough items to remove
    }

    public int RemoveItemAtIndex(int index, int quantity)
    {
        if (index < 0 || index >= _itemStacks.Length || _itemStacks[index] == null)
            return quantity; // Invalid index or empty slot

        int toRemove = Mathf.Min(_itemStacks[index].quantity, quantity);
        _itemStacks[index].quantity -= toRemove;
        if (_itemStacks[index].quantity <= 0)
            _itemStacks[index] = null; // Clear the slot

        OnInventoryChanged?.Invoke();
        return quantity - toRemove; // Return remaining quantity that couldn't be removed
    }


    public ItemStack GetItemStacksAtSlot(int slot)
    {
        if (slot < 0 || slot >= _itemStacks.Length)
            return null;
        return _itemStacks[slot];
    }
}

public class ItemStack
{
    public readonly Item item;
    public int quantity;


    public ItemStack(Item item, int quantity)
    {
        this.item = item;
        this.quantity = quantity;
    }
}
