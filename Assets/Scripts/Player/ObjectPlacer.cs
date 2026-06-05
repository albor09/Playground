using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPlacer : MonoBehaviour
{

    [SerializeField] private PlayerHand playerHand;

    void Awake()
    {
        playerHand.OnItemInHandChanged += _OnItemInHandChanged;
    }

    private void _OnItemInHandChanged(ItemStack stack)
    {

    }

    void Update()
    {
        _CheckPlacement();
        _CheckDestruction();
    }

    void _CheckPlacement()
    {
        var itemStack = playerHand.ItemInHand;
        if (itemStack == null) return;
        bool isHeld = Input.GetMouseButton(0);
        bool isClicked = Input.GetMouseButtonDown(0);
        if (!isClicked && !isHeld) return;

        var raycaster = Player.Instance.Raycaster;
        var cell = raycaster.TargetCell;
        var map = raycaster.TargetMap;
        if (cell == null || map == null || raycaster.TargetPoint == null) return;

        var iteUseContext = new ItemUseContext(itemStack, playerHand.Inventory, 0, map, raycaster.TargetPoint.Value, cell.Value);
        if (itemStack.item is SingleUseItem item && isClicked)
        {
            if (!item.CanUse(iteUseContext)) return;
            item.Use(iteUseContext);
        }
    }

    void _CheckDestruction()
    {
        var raycaster = Player.Instance.Raycaster;
        var cell = raycaster.TargetCell;
        var map = raycaster.TargetMap;
        if (cell == null || map == null) return;

        if (Input.GetMouseButtonDown(1))
        {
            var obj = map.GetObjectAtCell(cell.Value);
            if (obj == null) return;

            var item = obj.item;
            Debug.LogWarning($"No Item associated with the object {obj.name}");
            if (item == null) return;

            var stack = item.CreateItemStack(1) as BuildingItemStack;
            stack.buildingHealthPercentage = obj.HealthPercentage;

            map.RemoveObject(obj);
            Destroy(obj.gameObject);
            if (playerHand.ItemInHand != null && playerHand.ItemInHand.Equals(stack))
            {
                playerHand.Inventory.AddItem(stack);
            }
            else
            {
                Player.Instance.Inventory.AddItem(stack);
            }
        }
    }
}
