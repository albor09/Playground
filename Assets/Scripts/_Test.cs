using UnityEngine;

public class _Test : MonoBehaviour
{
    [SerializeField] GridObject dummy;
    [SerializeField] GridMap map;

    void Awake()
    {
        Invoke("_T", 3);
    }

    public void _T()
    {
        map.PlaceObject(dummy, new CellRect(new Cell(0, 0), new Cell(0, 0)));
    }
}
