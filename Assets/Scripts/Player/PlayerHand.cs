using System;
using UnityEngine;

public class PlayerHand : MonoBehaviour
{
    [SerializeField] private Inventory _inventory;
    [SerializeField] private InventoryUI inventoryUI;
    [SerializeField] private InventorySlotUI slot;

    [SerializeField] private Vector2 itemOffset;

    public Action<ItemStack> OnItemInHandChanged;

    private Inventory src;
    private RectTransform slotRectTransform;

    public ItemStack ItemInHand => _inventory.GetItemStacksAtSlot(0);
    public Inventory Inventory => _inventory;

    void Awake()
    {
        if (_inventory.MaxSlots > 1)
        {
            Debug.LogError("PlayerHand currently only supports 1 slot in the inventory.");
        }
        _inventory.OnInventoryChanged += _UpdateSlot;
        inventoryUI.OnInventorySlotCkicked += _OnInventorySlotClicked;

        slotRectTransform = slot.GetComponent<RectTransform>();
    }

    private void _OnInventorySlotClicked(int index, Inventory inventory)
    {
        var itemStack = inventory.GetItemStacksAtSlot(index);
        _RemoveItemInHand();
        if (itemStack != null)
        {
            Inventory.TransferItem(inventory, _inventory, itemStack);
            src = inventory;
            _UpdateSlot();
            OnItemInHandChanged?.Invoke(itemStack);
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
            OnItemInHandChanged?.Invoke(itemStack);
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
        var slot = _inventory.GetItemStacksAtSlot(0);
        if (slot != null)
        {
            var mousePos = Input.mousePosition;
            slotRectTransform.position = mousePos + new Vector3(itemOffset.x, itemOffset.y, 0);
        }
    }

}
