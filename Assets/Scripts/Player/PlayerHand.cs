using System;
using UnityEngine;

public class PlayerHand : MonoBehaviour
{
    [SerializeField] private Inventory _inventory;
    [SerializeField] private InventoryUI inventoryUI;
    [SerializeField] private InventorySlotUI slot;

    private Inventory src;

    void Awake()
    {
        if (_inventory.MaxSlots > 1)
        {
            Debug.LogError("PlayerHand currently only supports 1 slot in the inventory.");
        }
        _inventory.OnInventoryChanged += _UpdateSlot;
        inventoryUI.OnInventorySlotCkicked += _OnInventorySlotClicked;
    }

    private void _OnInventorySlotClicked(int index, Inventory inventory)
    {
        var itemStack = inventory.GetItemStacksAtSlot(index);
        _RemoveItemInHand();
        if (itemStack != null)
        {
            Inventory.TransferItem(inventory, _inventory, itemStack);
        }
    }

    private void _UpdateSlot()
    {
        var itemStack = _inventory.GetItemStacksAtSlot(0);
        slot.ItemStack = itemStack;
        slot.gameObject.SetActive(itemStack != null);
    }

    private void _RemoveItemInHand()
    {
        var itemStack = _inventory.GetItemStacksAtSlot(0);
        if (itemStack != null)
        {
            Inventory.TransferItem(_inventory, src, itemStack);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (_inventory.GetItemStacksAtSlot(0) != null)
            {
                _RemoveItemInHand();
            }
        }
    }
}
