using System;
using System.Collections;
using UnityEngine;

public class TurretElevator : MonoBehaviour
{
    [SerializeField] private Transform tower;

    [SerializeField] private float getupTime;
    [SerializeField] private float sleepModeYPoint;
    [SerializeField] private float armedModeYPoint;
    [SerializeField] private AnimationCurve movementCurve;


    private bool _isMovingUp = false;
    private bool _isMovingDown = false;
    private bool _isInSleepMode = true;

    private Coroutine _currentCoroutine;

    public bool IsMoving => _isMovingUp || _isMovingDown;
    public bool IsInSleepMode => _isInSleepMode;
    public bool IsInArmedMode => !_isInSleepMode;


    public void RaiseTower()
    {
        if (_isMovingUp) return;
        _MoveTower(armedModeYPoint,
        () => { _isMovingDown = false; _isMovingUp = true; },
         () => { _isMovingUp = false; _isInSleepMode = false; });
    }

    public void LowerTower()
    {
        if (_isMovingDown) return;
        _MoveTower(sleepModeYPoint, () => { _isMovingUp = false; _isMovingDown = true; }, () => { _isMovingDown = false; _isInSleepMode = true; });
    }

    private void _MoveTower(float yPoint, Action onStartMoving = null, Action onStopMoving = null)
    {
        if (Math.Abs(tower.localPosition.y - yPoint) < 0.01f) return;
        if (_currentCoroutine != null)
        {
            StopCoroutine(_currentCoroutine);
            Debug.Log("Stopped current tower movement");
        }
        _currentCoroutine = StartCoroutine(MoveTowerCoroutine(yPoint, onStartMoving, onStopMoving));
        Debug.Log($"Started moving tower to Y={yPoint}");
    }

    private IEnumerator MoveTowerCoroutine(float targetY, Action onStartMoving = null, Action onStopMoving = null)
    {
        float elapsedTime = 0f;
        Vector3 startPosition = tower.localPosition;
        Vector3 targetPosition = new Vector3(startPosition.x, targetY, startPosition.z);

        onStartMoving?.Invoke();
        while (elapsedTime < getupTime)
        {
            tower.localPosition = Vector3.Lerp(startPosition, targetPosition, movementCurve.Evaluate(elapsedTime / getupTime));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        onStopMoving?.Invoke();
        tower.localPosition = targetPosition;
    }


    void Update()
    {
        // Debug controls for testing
        if (Input.GetKeyDown(KeyCode.W))
        {
            RaiseTower();
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            LowerTower();
        }
    }
}

