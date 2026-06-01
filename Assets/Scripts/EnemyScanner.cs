using UnityEngine;

public class EnemyScanner : MonoBehaviour
{
    [SerializeField] private float range;
    [SerializeField] private LayerMask targetLayer;

    public Transform GetNearestTarget()
    {
        var targets = GetTargets();
        Transform nearestTarget = null;
        float nearestDistance = Mathf.Infinity;
        foreach (var target in targets)
        {
            float distance = Vector3.Distance(transform.position, target.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestTarget = target;
            }
        }
        return nearestTarget;
    }

    public Transform[] GetTargets()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, range, targetLayer);
        Transform[] targets = new Transform[hits.Length];
        for (int i = 0; i < hits.Length; i++)
        {
            targets[i] = hits[i].transform;
        }
        return targets;
    }
}
