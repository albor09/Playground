using UnityEngine;

public class TurretRotator : MonoBehaviour
{
    [SerializeField] private Transform tower;
    [SerializeField] private float rotationSpeed;

    private float _currentRotation = 0f;
    private float _targetRotation = 0f;


    public bool IsRotating => Mathf.Abs(Mathf.DeltaAngle(_currentRotation, _targetRotation)) > 0.1f;
    public float CurrentRotation => _currentRotation;
    public float TargetRotation => _targetRotation;

    void Awake()
    {
        _currentRotation = tower.localEulerAngles.y;
        _targetRotation = _currentRotation;
    }

    public void RotateTo(float angle)
    {
        _targetRotation = angle;
    }


    void Update()
    {
        if (Mathf.Abs(Mathf.DeltaAngle(_currentRotation, _targetRotation)) > 0.1f)
        {
            _currentRotation = Mathf.MoveTowardsAngle(_currentRotation, _targetRotation, rotationSpeed * Time.deltaTime);
            tower.localEulerAngles = new Vector3(tower.localEulerAngles.x, _currentRotation, tower.localEulerAngles.z);
        }


        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            RotateTo(_targetRotation - 45f);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            RotateTo(_targetRotation + 45f);
        }
    }
}
