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
        _inventory.OnInventoryChanged += _OnHandInventoryChanged;
        inventoryUI.OnInventorySlotCkicked += _OnInventorySlotClicked;

        slotRectTransform = slot.GetComponent<RectTransform>();
    }

    private void _OnInventorySlotClicked(object sender, InventorySlotClickEventArgs e)
    {
        var index = e.Index;
        var inventory = e.Inventory;

        var itemStack = inventory.GetItemStacksAtSlot(index);
        if (ItemInHand != null)
        {
            if (itemStack != null)
            {
                if (ItemInHand.Equals(itemStack))
                {
                    Inventory.TransferItem(_inventory, inventory, ItemInHand, 0, index);
                }
                else
                {
                    Inventory.SwapItems(inventory, _inventory, index, 0);
                }
            }
            else
            {
                Inventory.TransferItem(_inventory, inventory, ItemInHand, 0, index);
            }
            src = inventory;
        }
        else
        {
            if (itemStack != null)
            {
                float portion = e.EventData.button == UnityEngine.EventSystems.PointerEventData.InputButton.Left ? 1 : 0.5f;
                if (itemStack.IsUnit) portion = 1;
                Inventory.TransferItem(inventory, _inventory, itemStack.GetPortion(portion), index, 0);
                src = inventory;
            }
        }

    }

    void _OnHandInventoryChanged()
    {
        OnItemInHandChanged?.Invoke(ItemInHand);
        _UpdateSlot();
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
            OnItemInHandChanged?.Invoke(null);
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
