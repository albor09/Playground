using UnityEngine;

public class MouseDrag : MonoBehaviour
{
    [SerializeField] private LayerMask dragLayer;
    [SerializeField] private float speed = 10f;

    Vector3? target;
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, dragLayer))
            {
                target = hit.point;
            }
        }
        else
        {
            target = null;
        }

        if (target.HasValue)
        {
            transform.position = Vector3.Lerp(transform.position, target.Value, Time.deltaTime * 10f);
        }
    }
}
