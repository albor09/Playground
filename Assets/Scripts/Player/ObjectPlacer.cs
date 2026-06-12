using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ObjectPlacer : MonoBehaviour
{

    [SerializeField] private PlayerHand playerHand;

    [SerializeField] private ParticleSystem buildingPlaceEffect;

    private _GhostBuildingComposition _currentGhost;

    void Awake()
    {
        playerHand.OnItemInHandChanged += _OnItemInHandChanged;
        Player.Instance.Raycaster.OnCellTargetChange += _OnTargetCellChanged;
    }

    private void _OnTargetCellChanged(Cell? c)
    {
        if (c is not Cell cell) return;

        _MoveGhost();
        _UpdateGhostColor();
    }

    private void _OnItemInHandChanged(ItemStack stack)
    {
        if (stack == null)
        {
            if (_currentGhost != null) _DestroyGhost();
            return;
        }

        if (stack.item is BuildingItem item)
        {
            if (_currentGhost != null) _DestroyGhost();

            if (item.ghostPrefab == null)
            {
                Debug.LogError($"The item {item.name} does not have a ghost prefab.");
            }
            else
            {
                var ghost = Instantiate(item.ghostPrefab, new Vector3(0, -10, 0), Quaternion.identity);
                _currentGhost = new _GhostBuildingComposition(ghost, ghost.GetComponent<BuildingGhost>());
                _UpdateGhostColor();
            }
        }
    }

    void Update()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;
        _CheckDestruction();
    }

    void FixedUpdate()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return;
        _CheckPlacement();
    }

    void _CheckPlacement()
    {
        var itemStack = playerHand.ItemInHand;
        if (itemStack == null) return;
        bool isHeld = Input.GetMouseButton(0);
        if (!isHeld) return;

        var raycaster = Player.Instance.Raycaster;
        var cell = raycaster.TargetCell;
        var map = raycaster.TargetMap;
        var point = raycaster.TargetPoint;
        if (point == null || cell == null || map == null || raycaster.TargetPoint == null) return;

        var iteUseContext = new ItemUseContext(itemStack, playerHand.Inventory, 0, map, raycaster.TargetPoint.Value, cell.Value);
        if (itemStack.item is SingleUseItem item)
        {
            if (!item.CanUse(iteUseContext)) return;
            bool success = item.Use(iteUseContext);
        }

        if (itemStack.item is OverTimeUseItem overTimeUseItem)
        {
            if (!overTimeUseItem.CanUse(iteUseContext)) return;
            overTimeUseItem.Use(iteUseContext, Time.deltaTime);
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
            var obj = map.GetBuildingAtCell(cell.Value);
            if (obj == null) return;

            var item = obj.item;
            Debug.LogWarning($"No Item associated with the object {obj.name}");
            if (item == null) return;

            var stack = item.CreateItemStack(1) as BuildingItemStack;
            stack.buildingHealthPercentage = obj.HealthPercentage;

            map.RemoveBuilding(obj);
            Destroy(obj.gameObject);
            // TODO: Move from manual merge check and all cases handling
            if (playerHand.ItemInHand != null && playerHand.ItemInHand.Equals(stack))
            {
                var remaining = playerHand.Inventory.AddItem(stack);
            }
            else
            {
                Player.Instance.Inventory.AddItem(stack);
            }
        }
    }

    void _MoveGhost()
    {
        if (_currentGhost == null) return;

        var raycaster = Player.Instance.Raycaster;
        var cell = raycaster.TargetCell;
        var point = raycaster.TargetPoint;
        var map = raycaster.TargetMap;
        if (cell == null || map == null || point == null) return;

        _currentGhost.transform.position = map.CellRectToVector(map.VectorToCellRect(raycaster.TargetPoint.Value, _currentGhost.Building.size));
    }

    void _UpdateGhostColor()
    {
        var itemStack = playerHand.ItemInHand;
        if (itemStack == null || itemStack.item is not BuildingItem item) return;

        var raycaster = Player.Instance.Raycaster;
        var cell = raycaster.TargetCell;
        var point = raycaster.TargetPoint;
        var map = raycaster.TargetMap;
        if (cell == null || map == null || point == null) return;

        var itemUseContext = new ItemUseContext(itemStack, playerHand.Inventory, 0, map, raycaster.TargetPoint.Value, cell.Value);
        _currentGhost.Ghost.CanPePlaced = item.CanUse(itemUseContext);

    }

    void _DestroyGhost()
    {
        Destroy(_currentGhost.gameObject);
        _currentGhost = null;
    }
}

class _GhostBuildingComposition
{
    public readonly Building Building;
    public readonly BuildingGhost Ghost;

    public Transform transform => Building.transform;
    public GameObject gameObject => Building.gameObject;

    public _GhostBuildingComposition(Building building, BuildingGhost ghost)
    {
        Building = building;
        Ghost = ghost;
    }
}
