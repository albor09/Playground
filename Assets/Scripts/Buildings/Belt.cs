using System;
using System.Collections.Generic;
using UnityEngine;

public class Belt : MonoBehaviour
{
    [SerializeField] private float speed;

    [SerializeField] private Inventory _inventory;

    private Dictionary<int, float> _itemsTransportationProgress = new Dictionary<int, float>();

    void Awake()
    {
        _inventory.OnInventoryChanged += _OnInventoryChanged;
    }

    // TODO: Add details to inventory changed delegate
    private void _OnInventoryChanged()
    {
        for (int i = 0; i < _inventory.MaxSlots; i++)
        {
            var stack = _inventory.GetItemStacksAtSlot(i);
            if (stack == null)
            {
                _itemsTransportationProgress.Remove(i);
                continue;
            }

            if (!_itemsTransportationProgress.ContainsKey(i))
            {
                _itemsTransportationProgress[i] = 0;
            }
        }
    }

    public void BeltUpdate(float deltaTime)
    {
        foreach (var entry in _itemsTransportationProgress)
        {
            _itemsTransportationProgress[entry.Key] += speed * deltaTime;
            if (_itemsTransportationProgress[entry.Key] >= 1)
            {
                _itemsTransportationProgress[entry.Key] = 1;
            }
        }
    }
}
