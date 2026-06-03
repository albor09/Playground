using System;
using System.Linq;
using UnityEngine;

public abstract class Item : ICloneable, IEquatable<Item>
{
    public readonly ItemPrototype prototype;

    public ItemTargetType targetType;
    public Item(ItemPrototype prototype, ItemTargetType targetType)
    {
        this.prototype = prototype;
        this.targetType = targetType;
    }

    public abstract object Clone();
    public abstract bool Equals(Item other);
}

public abstract class SingleUseItem : Item
{
    public SingleUseItem(ItemPrototype prototype, ItemTargetType targetType) : base(prototype, targetType)
    {
    }

    abstract public bool CanUse(GridMap map, Vector3 point, Cell cell);

    abstract public void Use(GridMap map, Vector3 point, Cell cell);

}

public abstract class OverTimeUseItem : Item
{
    public OverTimeUseItem(ItemPrototype prototype, ItemTargetType targetType) : base(prototype, targetType)
    {
    }

    abstract public bool CanUse(GridMap map, Vector3 point, Cell cell);

    abstract public void Use(GridMap map, Vector3 point, Cell cell, float deltaTime);
}

public class SpawnOnlyItem : SingleUseItem
{
    private float buildingHealth;

    private GameObject _prefab;
    private GridObject _building;

    public SpawnOnlyItem(SpawnOnlyItemPrototype prototype, float buildingHealth) : base(prototype, ItemTargetType.Map)
    {
        this.buildingHealth = buildingHealth;

        _prefab = prototype.prefab;
        _building = _prefab.GetComponent<GridObject>();
    }

    public override bool CanUse(GridMap map, Vector3 point, Cell cell)
    {
        var targetCellRect = map.VectorToCellRect(point, _building.size);
        return map.IsCellRectFree(targetCellRect);
    }

    public override object Clone()
    {
        return new SpawnOnlyItem((SpawnOnlyItemPrototype)prototype, buildingHealth);
    }


    public override bool Equals(Item other)
    {
        if (other is SpawnOnlyItem soi)
        {
            return prototype.itemTag == soi.prototype.itemTag && buildingHealth == soi.buildingHealth;
        }
        return false;
    }

    public override void Use(GridMap map, Vector3 point, Cell cell)
    {
        var targetCellRect = map.VectorToCellRect(point, _building.size);
        var building = GameObject.Instantiate(_prefab, map.CellRectToVector(targetCellRect), Quaternion.identity).GetComponent<GridObject>();
        building.GetComponents<IBuildingInitialize>().ToList().ForEach(c => c.InitializeBuilding());
        try
        {
            map.PlaceObject(building, targetCellRect);
        }
        catch (GridObjectPlacementException)
        {
            GameObject.Destroy(building.gameObject);
        }
    }
}

public enum ItemTargetType
{
    Map,
    Building,
}