using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] private float scanRate;
    [SerializeField] private float aimErrorAngle;
    [SerializeField] private float sleepModeDelay;

    [SerializeField] private TurretElevator turretElevator;
    [SerializeField] private TurretRotator turretRotator;
    [SerializeField] private EnemyScanner enemyScanner;


    private float _nextScanTime = 0f;
    private float _lastTargetTime = 0f;
    private Transform _currentTarget;

    void Update()
    {
        if (Time.time >= _nextScanTime)
        {
            _currentTarget = enemyScanner.GetNearestTarget();
            _nextScanTime = Time.time + scanRate;
        }

        if (_currentTarget != null)
        {
            _lastTargetTime = Time.time;
            turretElevator.RaiseTower();
            if (!turretElevator.IsInArmedMode) return;
            Vector3 directionToTarget = _currentTarget.position - transform.position;
            float targetAngle = Mathf.Atan2(directionToTarget.x, directionToTarget.z) * Mathf.Rad2Deg;
            turretRotator.RotateTo(targetAngle);
            if (Mathf.DeltaAngle(turretRotator.CurrentRotation, turretRotator.TargetRotation) > aimErrorAngle) return;
        }
        else
        {
            turretRotator.RotateTo(turretRotator.CurrentRotation);
            if (Time.time - _lastTargetTime > sleepModeDelay)
            {
                turretRotator.RotateTo(0f);
                if (turretRotator.IsRotating) return;
                turretElevator.LowerTower();
            }
        }

    }
}








