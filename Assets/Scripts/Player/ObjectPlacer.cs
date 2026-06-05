using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPlacer : MonoBehaviour
{

    public int SelectedInd => _selectedInd;
    private int _selectedInd;

    private Inventory _inventory;

    public event System.Action<int> OnSelectedIndChange;

    void Awake()
    {
        _inventory = GetComponent<Inventory>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var raycaster = Player.Instance.Raycaster;
            var cell = raycaster.TargetCell;
            var map = raycaster.TargetMap;
            if (cell != null && map != null && raycaster.TargetPoint != null)
            {
                var itemStack = _inventory.GetItemStacksAtSlot(_selectedInd);
                if (itemStack != null && itemStack.Quantity > 0)
                {
                    if (itemStack.item is SingleUseItem item)
                    {
                        if (!item.CanUse(new ItemUseContext(itemStack, _selectedInd, map, raycaster.TargetPoint.Value, cell.Value))) return;
                        var result = item.Use(new ItemUseContext(itemStack, _selectedInd, map, raycaster.TargetPoint.Value, cell.Value));
                        if (result)
                            _inventory.RemoveItemAtIndex(item.CreateItemStack(1), _selectedInd);
                    }
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            _selectedInd = (_selectedInd - 1 + _inventory.MaxSlots) % _inventory.MaxSlots;
            OnSelectedIndChange?.Invoke(_selectedInd);
        }
        else if (Input.GetKeyDown(KeyCode.E))
        {
            _selectedInd = (_selectedInd + 1) % _inventory.MaxSlots;
            OnSelectedIndChange?.Invoke(_selectedInd);
        }
    }
}
