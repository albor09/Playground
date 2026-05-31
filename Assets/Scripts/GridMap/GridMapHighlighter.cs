using UnityEngine;

public class GridMapHighlighter : MonoBehaviour
{
    private Cell _gridSize;
    public Cell GridSize
    {
        get => _gridSize;
        set
        {
            _gridSize = value;
            _SetGridSize();
        }
    }

    private Material _gridMaterial;

    void Awake()
    {
        _gridMaterial = GetComponent<Renderer>().material;
        _SetGridSize();
    }

    void _SetGridSize()
    {
        if (_gridMaterial != null)
        {
            _gridMaterial.SetVector("_Size", new Vector2(GridSize.x, GridSize.y));
        }
    }
}