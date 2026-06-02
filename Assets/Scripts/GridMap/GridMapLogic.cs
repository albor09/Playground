using System;
using UnityEngine;

public class GridMapLogic
{
    public GridMapLogic(Cell size) => new GridMapLogic(size, new Vector2(1, 1), Vector2.zero);

    public GridMapLogic(Cell size, Vector2 cellSize) => new GridMapLogic(size, cellSize, Vector2.zero);

    public GridMapLogic(Cell size, Vector2 cellSize, Vector2 mapPosition)
    {
        Size = size;
        CellSize = cellSize;
        MapPosition = mapPosition;
    }


    private Cell _size;

    public Cell Size
    {
        get => _size;
        set
        {
            if (value.x <= 0 || value.y <= 0)
                throw new ArgumentException("Size must be positive");
            _size = value;
        }
    }

    private Vector2 _cellSize;
    public Vector2 CellSize
    {
        get => _cellSize;
        set
        {
            if (value.x <= 0 || value.y <= 0)
                throw new ArgumentException("Cell size must be positive");
            _cellSize = value;
        }
    }

    public Vector3 MapPosition { get; set; }

    public Vector3 TopLeft => new Vector3(MapPosition.x - CellSize.x * Size.x / 2, 0, MapPosition.y + CellSize.y * Size.y / 2);



    public Cell VectorToCellClamped(Vector3 cell)
    {
        float dx = (cell.x - TopLeft.x) / CellSize.x;
        float dz = (TopLeft.z - cell.z) / CellSize.y;
        int ix = Mathf.Clamp((int)dx, 0, Size.x - 1);
        int iy = Mathf.Clamp((int)dz, 0, Size.y - 1);
        return new Cell(ix, iy);
    }

    public Cell VectorToCell(Vector3 cell)
    {
        float dx = (cell.x - TopLeft.x) / CellSize.x;
        float dz = (TopLeft.z - cell.z) / CellSize.y;
        int ix = (int)dx;
        int iy = (int)dz;
        return new Cell(ix, iy);
    }

    public Vector3 CellToVectorClamped(Cell cell)
    {
        cell.x = Mathf.Clamp(cell.x, 0, Size.x - 1);
        cell.y = Mathf.Clamp(cell.y, 0, Size.y - 1);
        return new Vector3(TopLeft.x + CellSize.x * cell.x + CellSize.x / 2, 0, TopLeft.z - CellSize.y * cell.y - CellSize.y / 2);
    }

    public Vector3 CellToVector(Cell cell)
    {
        return new Vector3(TopLeft.x + CellSize.x * cell.x + CellSize.x / 2, 0, TopLeft.z - CellSize.y * cell.y - CellSize.y / 2);
    }

    public CellRect VectorToCellRect(Vector3 vector, Cell size)
    {
        Cell c = VectorToCell(vector);
        float dx = (vector.x - TopLeft.x) / CellSize.x;
        float dz = (TopLeft.z - vector.z) / CellSize.y;

        int startX = Mathf.RoundToInt(dx - size.x / 2f);
        int startY = Mathf.RoundToInt(dz - size.y / 2f);

        Cell start = new Cell(startX, startY);
        Cell end = new Cell(startX + size.x - 1, startY + size.y - 1);
        CellRect r = new CellRect(start, end);

        int shiftX = Math.Max(0, -start.x);
        shiftX += Math.Min(0, this.Size.x - end.x - 1);
        int shiftY = Math.Max(0, -start.y);
        shiftY += Math.Min(0, this.Size.y - end.y - 1);
        return r.Shift(new Cell(shiftX, shiftY));
    }

    public Vector3 CellRectToVector(CellRect rect)
    {
        var endV = CellToVector(rect.end);
        var startV = CellToVector(rect.start);
        return startV + (endV - startV) / 2;
    }
}

[Serializable]
public struct Cell
{
    public static Cell zero { get => _zero; }
    private static Cell _zero = new Cell(0, 0);

    public int x;
    public int y;

    public Cell(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public static Cell DirectionToCell(int direction)
    {
        switch (direction)
        {
            case 0: return new Cell(0, -1); // N
            case 1: return new Cell(1, 0); // E
            case 2: return new Cell(0, 1); // S
            case 3: return new Cell(-1, 0); // W
            default: throw new ArgumentException("Direction must be between 0 and 3");
        }
    }

    public static Cell operator +(Cell a, Cell b)
    {
        return new Cell(a.x + b.x, a.y + b.y);
    }

    public static Cell operator -(Cell a, Cell b)
    {
        return new Cell(a.x - b.x, a.y - b.y);
    }

    public static Cell operator /(Cell a, int b)
    {
        return new Cell(a.x / b, a.y / b);
    }

    public static Cell operator /(int a, Cell b)
    {
        return b / a;
    }

    public static Cell operator *(Cell a, Cell b)
    {
        return new Cell(a.x * b.x, a.y * b.y);
    }

    public static bool operator ==(Cell a, Cell b)
    {
        return a.x == b.x && a.y == b.y;
    }

    public static bool operator !=(Cell a, Cell b)
    {
        return !(a == b);
    }

    public override bool Equals(object obj)
    {
        return obj is Cell cell && this == cell;
    }

    public override int GetHashCode()
    {
        return (x, y).GetHashCode();
    }

    public override string ToString()
    {
        return $"({x}, {y})";
    }

    public static implicit operator Vector2(Cell cell)
    {
        return new Vector2(cell.x, cell.y);
    }

}

public struct CellRect
{
    public Cell start, end;

    public Cell TopLeft => start;
    public Cell TopRight => new Cell(end.x, start.y);
    public Cell BottomRight => end;
    public Cell BottomLeft => new Cell(start.x, end.y);
    public Cell Size => end - start + new Cell(1, 1);

    public CellRect(Cell start, Cell end)
    {
        this.start = start;
        this.end = end;
    }

    public CellRect Shift(Cell cell)
    {
        return new CellRect(start + cell, end + cell);
    }

    public override string ToString()
    {
        return $"(({start}), ({end}))";
    }

    public bool Overlaps(CellRect other)
    {
        return !(other.end.x < this.start.x || other.start.x > this.end.x || other.end.y < this.start.y || other.start.y > this.end.y);
    }
}