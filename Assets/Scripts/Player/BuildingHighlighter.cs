using System;
using UnityEngine;

public class BuildingHighlighter : MonoBehaviour
{
    [SerializeField] private Transform highlighter;
    [SerializeField] private Renderer renderer;

    void Awake()
    {
        renderer.enabled = false;
    }

    private void _UpdateHighlighterPosition()
    {
        var c = Player.Instance.Raycaster.TargetCell;
        var map = Player.Instance.Raycaster.TargetMap;
        if (c.HasValue && map.GetBuildingAtCell(c.Value) is Building building)
        {
            highlighter.localScale = new Vector3(building.size.x * map.cellSize.x, transform.localScale.y, building.size.y * map.cellSize.y);
            highlighter.position = building.transform.position;
            renderer.enabled = true;
        }
        else
        {
            renderer.enabled = false;
        }
    }

    void FixedUpdate()
    {
        _UpdateHighlighterPosition();
    }
}
