using UnityEngine;

public class MouseDrag : MonoBehaviour
{
    [SerializeField] private LayerMask dragLayer;
    [SerializeField] private float speed = 10f;

    Vector3? target;
    bool isDragging = false;
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    target = hit.point;
                    isDragging = true;
                }
            }
        }

        if (Input.GetMouseButton(0))
        {
            if (!isDragging) return;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, dragLayer))
            {
                target = hit.point;
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            target = null;
        }


        if (target.HasValue)
        {
            transform.position = Vector3.Lerp(transform.position, target.Value, Time.deltaTime * 10f);
        }
    }
}
