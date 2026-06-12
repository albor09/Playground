using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GridMap : MonoBehaviour
{
    public int seed;

    public Cell size;
    public Vector2 cellSize;
    public GridMapHighlighter gridHighlighter;



    private float _groundPoint;
    private GridMapLogic _logic;

    private Building[,] _buildings;
    private ResourceCell[,] _resources;

    public Action<Building> OnBildingPlaced;
    public Action<Building> OnBildingRemoved;


    public void Awake()
    {
        if (seed == -1) seed = UnityEngine.Random.Range(0, 1024 * 1024);

        _buildings = new Building[size.y, size.x];
        _resources = new ResourceMapGenerator(seed).Generate(size.x, size.y);

        gridHighlighter.GridSize = size;
        transform.localScale = new Vector3(cellSize.x * size.x, 1, cellSize.y * size.y);
        _groundPoint = transform.position.y + transform.localScale.y / 2;

        _logic = new GridMapLogic(size, cellSize, new Vector2(transform.position.x, transform.position.z));

        // _SetupResourcesPatches();
    }

    public void PlaceBuilding(Building obj, CellRect cellRect)
    {
        if (!IsCellRectFree(cellRect))
            throw new GridObjectPlacementException();

        Vector3 pos = _logic.CellRectToVector(cellRect);
        obj.transform.position = new Vector3(pos.x, _groundPoint, pos.z);
        for (int x = cellRect.start.x; x < cellRect.start.x + cellRect.Size.x; x++)
        {
            for (int y = cellRect.start.y; y < cellRect.start.y + cellRect.Size.y; y++)
            {
                _buildings[y, x] = obj;
            }
        }
        obj.PlaceBuilding(this, cellRect);
        OnBildingPlaced?.Invoke(obj);
    }

    public bool IsCellRectFree(CellRect cellRect)
    {
        for (int x = cellRect.start.x; x < cellRect.start.x + cellRect.Size.x; x++)
        {
            for (int y = cellRect.start.y; y < cellRect.start.y + cellRect.Size.y; y++)
            {
                if (_buildings[y, x] != null)
                    return false;
            }
        }
        return true;
    }

    public void RemoveBuilding(Building obj)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                if (_buildings[x, y] == obj)
                    _buildings[x, y] = null;
            }
        }
        OnBildingRemoved?.Invoke(obj);
        obj.DestroyBuilding();
    }

    public Building GetBuildingAtCell(Cell cell)
    {
        if (cell.x < 0 || cell.x >= size.x || cell.y < 0 || cell.y >= size.y)
            return null;
        return _buildings[cell.y, cell.x];
    }

    public bool HasResource(Cell cell)
    {
        return _resources[cell.y, cell.x] != null;
    }

    public ResourceCell GetResource(Cell cell)
    {
        return _resources[cell.y, cell.x];
    }

    public void DecrementResource(Cell cell, float amount)
    {
        if (!HasResource(cell)) return;
        var rcell = _resources[cell.y, cell.x];
        rcell.amount -= amount;
        if (rcell.amount <= 0)
            _resources[cell.y, cell.x] = null;
    }

    public Cell VectorToCell(Vector3 cell) => _logic.VectorToCell(cell);
    public Cell VectorToCellClamped(Vector3 cell) => _logic.VectorToCellClamped(cell);
    public Vector3 CellToVector(Cell cell) => _logic.CellToVector(cell).WithY(_groundPoint);
    public Vector3 CellToVectorClamped(Cell cell) => _logic.CellToVectorClamped(cell).WithY(_groundPoint);
    public Vector3 CellRectToVector(CellRect cellRect) => _logic.CellRectToVector(cellRect).WithY(_groundPoint);
    public CellRect VectorToCellRect(Vector3 vector, Cell size) => _logic.VectorToCellRect(vector, size);

    private void _SetupResourcesPatches()
    {
        for (int x = 0; x < _resources.GetLength(1); x++)
        {
            for (int y = 0; y < _resources.GetLength(0); y++)
            {
                if (_resources[y, x] == null) continue;

                var pos = CellToVector(new Cell(x, y));
                var prefab = _resources[y, x].resource.RichnessVariants.Last();
                var resourcePercent = _resources[y, x].amount / _resources[y, x].resource.Richness;
                var variantCount = _resources[y, x].resource.RichnessVariants.Count();
                for (int i = 0; i < variantCount; i++)
                {
                    var varientPercent = 1 / variantCount + i / variantCount;
                    if (resourcePercent <= varientPercent)
                    {
                        prefab = _resources[y, x].resource.RichnessVariants[i];
                        break;
                    }
                }
                var resourceObj = Instantiate(prefab, CellToVector(new Cell(x, y)), Quaternion.Euler(new Vector3(0, UnityEngine.Random.Range(0, 360), 0)));
                resourceObj.transform.parent = transform;
            }
        }
    }
}

public class GridObjectPlacementException : Exception { }


public class ResourceCell
{
    public ResourceConfig resource;
    public float amount;

    public ResourceCell(ResourceConfig resource, float amount)
    {
        this.resource = resource;
        this.amount = amount;
    }
}