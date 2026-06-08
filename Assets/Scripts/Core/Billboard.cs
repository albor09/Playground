using UnityEngine;

public class Billboard : MonoBehaviour
{
    private Transform _cameraTransform;
    void FixedUpdate()
    {
        if (_cameraTransform == null)
        {
            _cameraTransform = Camera.main.transform;
        }
        transform.LookAt(transform.position + _cameraTransform.rotation * Vector3.forward, _cameraTransform.rotation * Vector3.up);
    }
}
