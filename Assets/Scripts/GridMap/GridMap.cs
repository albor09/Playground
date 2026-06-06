using System;
using System.Collections.Generic;
using UnityEngine;

public class GridMap : MonoBehaviour
{
    public Cell size;
    public Vector2 cellSize;
    public GridMapHighlighter gridHighlighter;

    private GridObject[,] _objects;
    private float _groundPoint;
    private GridMapLogic _logic;


    public void Awake()
    {
        _objects = new GridObject[size.y, size.x];

        gridHighlighter.GridSize = size;
        transform.localScale = new Vector3(cellSize.x * size.x, 1, cellSize.y * size.y);
        _groundPoint = transform.position.y + transform.localScale.y / 2;

        _logic = new GridMapLogic(size, cellSize, new Vector2(transform.position.x, transform.position.z));
    }

    public void PlaceObject(GridObject obj, CellRect cellRect)
    {
        if (!IsCellRectFree(cellRect))
            throw new GridObjectPlacementException();

        Vector3 pos = _logic.CellRectToVector(cellRect);
        obj.transform.position = new Vector3(pos.x, _groundPoint, pos.z);
        for (int x = cellRect.start.x; x < cellRect.start.x + cellRect.Size.x; x++)
        {
            for (int y = cellRect.start.y; y < cellRect.start.y + cellRect.Size.y; y++)
            {
                _objects[y, x] = obj;
            }
        }
        obj.PlaceBuilding(this, cellRect);
    }

    public bool IsCellRectFree(CellRect cellRect)
    {
        for (int x = cellRect.start.x; x < cellRect.start.x + cellRect.Size.x; x++)
        {
            for (int y = cellRect.start.y; y < cellRect.start.y + cellRect.Size.y; y++)
            {
                if (_objects[y, x] != null)
                    return false;
            }
        }
        return true;
    }

    public void RemoveObject(GridObject obj)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                if (_objects[x, y] == obj)
                    _objects[x, y] = null;
            }
        }
        obj.DestroyBuilding();
    }

    public GridObject GetObjectAtCell(Cell cell)
    {
        if (cell.x < 0 || cell.x >= size.x || cell.y < 0 || cell.y >= size.y)
            return null;
        return _objects[cell.y, cell.x];
    }



    public Cell VectorToCell(Vector3 cell) => _logic.VectorToCell(cell);
    public Cell VectorToCellClamped(Vector3 cell) => _logic.VectorToCellClamped(cell);
    public Vector3 CellToVector(Cell cell) => _logic.CellToVector(cell).WithY(_groundPoint);
    public Vector3 CellToVectorClamped(Cell cell) => _logic.CellToVectorClamped(cell).WithY(_groundPoint);
    public Vector3 CellRectToVector(CellRect cellRect) => _logic.CellRectToVector(cellRect).WithY(_groundPoint);
    public CellRect VectorToCellRect(Vector3 vector, Cell size) => _logic.VectorToCellRect(vector, size);
}

public class GridObjectPlacementException : Exception { }

