using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRaycaster : MonoBehaviour
{
    [SerializeField] private LayerMask gridMapLayerMask;
    [SerializeField] private LayerMask gridObjectLayerMask;

    private Cell? _targetCell;
    public Cell? TargetCell
    {
        get => _targetCell; private set
        {
            if (value != _targetCell)
            {
                _targetCell = value;
                OnCellTargetChange?.Invoke(value);
            }
        }
    }

    private Vector3? _targetPoint;
    public Vector3? TargetPoint
    {
        get => _targetPoint; private set
        {
            if (value != _targetPoint)
            {
                _targetPoint = value;
                OnPointTargetChange?.Invoke(value);
            }
        }
    }
    private GridMap? _targetMap;
    public GridMap? TargetMap
    {
        get => _targetMap; private set
        {
            if (value != _targetMap)
            {
                _targetMap = value;
                OnMapTargetChange?.Invoke(value);
            }
        }
    }
    private GridObject _targetGridObject;
    public GridObject TargetGridObject
    {
        get => _targetGridObject; private set
        {
            if (value != _targetGridObject)
            {
                _targetGridObject = value;
                OnGridObjectTargetChange?.Invoke(value);
            }
        }
    }

    public Action<Cell?> OnCellTargetChange;
    public Action<GridObject> OnGridObjectTargetChange;
    public Action<Vector3?> OnPointTargetChange;
    public Action<GridMap> OnMapTargetChange;

    private Camera _camera;
    private GameObject _currentObject;

    private InputAction _mousePositionAction;

    void Awake()
    {
        _camera = Camera.main;

        _mousePositionAction = InputSystem.actions.FindAction("Mouse");

        OnMapTargetChange += (value) => { Debug.Log("NEW MAP:" + value?.ToString()); };
        // OnPointTargetChange += (value) => { Debug.Log("NEW POINT:" + value.ToString()); };
    }

    void Update()
    {
        Ray ray = _camera.ScreenPointToRay(_mousePositionAction.ReadValue<Vector2>());
        if (Physics.Raycast(ray, out RaycastHit hit, 100, gridMapLayerMask))
        {
            var map = TargetMap?.gameObject == hit.collider.gameObject ? TargetMap : hit.collider.GetComponent<GridMap>();
            if (map == null)
            {
                TargetCell = null;
                TargetMap = null;
                TargetGridObject = null;
                TargetPoint = null;
                return;
            }

            TargetMap = map;
            TargetPoint = hit.point;
            TargetCell = map.VectorToCell(hit.point);

            if (Physics.Raycast(ray, out hit, 100, gridObjectLayerMask))
            {
                var gridObject = hit.collider.GetComponent<GridObject>();
                TargetGridObject = gridObject;
            }
            else
            {
                TargetGridObject = null;
            }

        }
        else
        {

            TargetCell = null;
            TargetMap = null;
            TargetGridObject = null;
            TargetPoint = null;
        }
    }
}
