using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private ObjectPlacer objectPlacer;

    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private Transform slotsParent;

    public event Action<int> OnSelectedSlotChange;
    public event EventHandler<InventorySlotClickEventArgs> OnInventorySlotCkicked;

    private List<InventorySlotUI> _slots;
    private int _selectedSlotInd = -1;

    private void Awake()
    {
        inventory.OnInventoryChanged += UpdateInventortSlotsUI;
    }

    private void _UpdateSelectedSlot(int index)
    {
        if (_selectedSlotInd >= 0 && _selectedSlotInd < _slots.Count)
        {
            _slots[_selectedSlotInd].IsSelected = false;
        }
        _selectedSlotInd = index;
        if (_selectedSlotInd >= 0 && _selectedSlotInd < _slots.Count)
        {
            _slots[_selectedSlotInd].IsSelected = true;
        }
    }

    private void OnDestroy()
    {
        inventory.OnInventoryChanged -= UpdateInventortSlotsUI;
    }

    private void UpdateInventortSlotsUI()
    {
        if (_slots == null)
        {
            SpawnSlots();
        }

        for (int i = 0; i < _slots.Count; i++)
        {
            var itemStack = inventory.GetItemStacksAtSlot(i);
            if (itemStack != null)
            {
                _slots[i].ItemStack = itemStack;
            }
            else
            {
                _slots[i].ItemStack = null;
            }
        }


        void SpawnSlots()
        {
            var slotsParentRect = slotsParent.GetComponent<RectTransform>().rect;
            var slotRect = slotPrefab.GetComponent<RectTransform>().rect;
            int slotsCanBeShown = slotsParentRect.width > 0 ? Mathf.FloorToInt(slotsParentRect.width / (slotRect.width + 8)) : 0;
            int slotsToSpawn = Mathf.Min(inventory.MaxSlots, slotsCanBeShown);

            _slots = new List<InventorySlotUI>();
            for (int i = 0; i < slotsToSpawn; i++)
            {
                var slotObj = Instantiate(slotPrefab, slotsParent);
                var slotUI = slotObj.GetComponent<InventorySlotUI>();
                var li = i; // Local copy for the lambda
                slotObj.GetComponent<InventorySlotUI>().OnClicked += (eventData) =>
               {

                   OnInventorySlotCkicked?.Invoke(this, new InventorySlotClickEventArgs(inventory, li, eventData));
               };
                _slots.Add(slotUI);
            }
        }
    }
}

public class InventorySlotClickEventArgs : EventArgs
{
    public readonly Inventory Inventory;
    public readonly int Index;
    public readonly PointerEventData EventData;

    public InventorySlotClickEventArgs(Inventory inventory, int index, PointerEventData eventData)
    {
        Inventory = inventory;
        Index = index;
        EventData = eventData;
    }

}

