using System.Collections;
using UnityEngine;

public class ObjectPlacer : MonoBehaviour
{
    [SerializeField] private GridObject objectPrefab;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var raycaster = Player.Instance.Raycaster;
            var cell = raycaster.TargetCell;
            var map = raycaster.TargetMap;
            if (cell != null && map != null && raycaster.TargetPoint != null)
            {
                CellRect cellRect = map.VectorToCellRect(raycaster.TargetPoint.Value, objectPrefab.size);
                StartCoroutine(DelayedPlace(objectPrefab, map, cellRect));
            }
        }
    }

    IEnumerator DelayedPlace(GridObject obj, GridMap map, CellRect cellRect)
    {
        var building = Instantiate(obj).GetComponent<GridObject>();
        yield return new WaitForSeconds(0.1f); // Wait one frame to ensure the object is initialized
        try
        {
            map.PlaceObject(building, cellRect);
            building.gameObject.SetActive(true);
        }
        catch (GridObjectPlacementException)
        {
            Destroy(building.gameObject);
            yield break;
        }
    }
}
