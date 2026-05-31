using System;
using System.Collections.Generic;
using UnityEngine;

public class GridMap : MonoBehaviour
{
    public Cell size;
    public Vector2 cellSize;
    public GridMapHighlighter gridHighlighter;

    private List<GridObject> _objects = new List<GridObject>();
    private float _groundPoint;
    private GridMapLogic _logic;


    public void Awake()
    {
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
        _objects.Add(obj);
    }

    public bool IsCellRectFree(CellRect cellRect)
    {
        foreach (var obj in _objects)
        {
            CellRect objRect = new CellRect(new Cell(0, 0), obj.size);
            if (cellRect.Overlaps(objRect))
                return false;
        }
        return true;
    }

    public void RemoveObject(GridObject obj)
    {
        _objects.Remove(obj);
    }

    public Cell VectorToCell(Vector3 cell) => _logic.VectorToCell(cell);
    public Cell VectorToCellClamped(Vector3 cell) => _logic.VectorToCellClamped(cell);
    public Vector3 CellToVector(Cell cell) => _logic.CellToVector(cell);
    public Vector3 CellToVectorClamped(Cell cell) => _logic.CellToVectorClamped(cell);
    public Vector3 CellRectToVector(CellRect cellRect) => _logic.CellRectToVector(cellRect);
}

public class GridObjectPlacementException : Exception { }

