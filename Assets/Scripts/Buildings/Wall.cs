using System;
using UnityEngine;

public class Wall : MonoBehaviour, IBuildingInitialize
{
    [SerializeField] private Transform wallSingle;
    [SerializeField] private Transform wallStraight;
    [SerializeField] private Transform wallCorner;
    [SerializeField] private Transform wallT;
    [SerializeField] private Transform wallCross;


    [SerializeField] private WallType wallType;

    // 0 = 0, 1 = 90, 2 = 180, 3 = 270
    [SerializeField] int rotation;

    private GridObject _gridObject;


    public void InitializeBuilding()
    {
        _gridObject = GetComponent<GridObject>();
        _gridObject.OnBuildingPlaced += _OnBuildingPlaced;
        _gridObject.OnBuildingDestroyed += _OnBuildingDestroyed;
    }

    private void _OnBuildingDestroyed()
    {
        for (int i = 0; i < 4; i++)
        {
            Cell neighborCell = _gridObject.CellRect.start + Cell.DirectionToCell(i);
            GridObject neighborObj = _gridObject.Map.GetObjectAtCell(neighborCell);
            if (neighborObj != null && neighborObj.TryGetComponent(out Wall neighborWall))
            {
                neighborWall.UpdateWall();
            }
        }
    }

    public void UpdateWall()
    {
        int[] neighbors = new int[4]; // N, E, S,
        for (int i = 0; i < 4; i++)
        {
            Cell neighborCell = _gridObject.CellRect.start + Cell.DirectionToCell(i);
            GridObject neighborObj = _gridObject.Map.GetObjectAtCell(neighborCell);
            if (neighborObj != null && neighborObj.TryGetComponent<Wall>(out _))
            {
                neighbors[i] = 1;
            }
        }
        int sum = neighbors[0] + neighbors[1] + neighbors[2] + neighbors[3];
        if (sum == 0)
        {
            wallType = WallType.Single;
            rotation = 0;
        }
        else if (sum == 1)
        {
            wallType = WallType.Straight;
            rotation = neighbors[0] == 1 || neighbors[2] == 1 ? 0 : 1;
        }
        else if (sum == 2)
        {
            if (neighbors[0] == 1 && neighbors[2] == 1)
            {
                wallType = WallType.Straight;
                rotation = 0;
            }
            else if (neighbors[1] == 1 && neighbors[3] == 1)
            {
                wallType = WallType.Straight;
                rotation = 1;
            }
            else
            {
                wallType = WallType.Corner;
                if (neighbors[0] == 1 && neighbors[1] == 1)
                    rotation = 0;
                else if (neighbors[1] == 1 && neighbors[2] == 1)
                    rotation = 1;
                else if (neighbors[2] == 1 && neighbors[3] == 1)
                    rotation = 2;
                else
                    rotation = 3;
            }
        }
        else if (sum == 3)
        {
            wallType = WallType.T;
            rotation = neighbors[0] == 0 ? 2 : neighbors[1] == 0 ? 3 : neighbors[2] == 0 ? 0 : 1;
        }
        else
        {
            wallType = WallType.Cross;
            rotation = 0;
        }
        _UpdateWallMesh();
    }

    private void _UpdateWallMesh()
    {
        wallSingle.gameObject.SetActive(wallType == WallType.Single);
        wallStraight.gameObject.SetActive(wallType == WallType.Straight);
        wallCorner.gameObject.SetActive(wallType == WallType.Corner);
        wallT.gameObject.SetActive(wallType == WallType.T);
        wallCross.gameObject.SetActive(wallType == WallType.Cross);

        transform.rotation = Quaternion.Euler(0, rotation * 90, 0);
    }

    private void _OnBuildingPlaced()
    {
        UpdateWall();
        // Update neighbors
        for (int i = 0; i < 4; i++)
        {
            Cell neighborCell = _gridObject.CellRect.start + Cell.DirectionToCell(i);
            GridObject neighborObj = _gridObject.Map.GetObjectAtCell(neighborCell);
            if (neighborObj != null && neighborObj.TryGetComponent(out Wall neighborWall))
            {
                neighborWall.UpdateWall();
            }
        }
    }

    public enum WallType
    {
        Single,
        Straight,
        Corner,
        T,
        Cross
    }
}