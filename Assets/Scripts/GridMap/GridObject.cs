using UnityEngine;

public class GridObject : MonoBehaviour
{
    public Cell size;
    public float Health { get => _health; set => _health = Mathf.Clamp(value, 0, _maxHealth); }
    [SerializeField] private float _health;
    public float MaxHealth => _maxHealth;
    [SerializeField] private float _maxHealth;
    public Item item;


    public float HealthPercentage => _health / _maxHealth;


    public System.Action OnBuildingPlaced;
    public System.Action OnBuildingDestroyed;
    public System.Action<int, int> OnDamageTaken;  // oldHealth, newHealth

    private GridMap _map;
    public GridMap Map => _map;
    private CellRect _cellRect;
    public CellRect CellRect => _cellRect;

    public void PlaceBuilding(GridMap map, CellRect cellRect)
    {
        _map = map;
        _cellRect = cellRect;
        OnBuildingPlaced?.Invoke();
    }

    public void DestroyBuilding()
    {
        OnBuildingDestroyed?.Invoke();
    }


    public void TakeDamage(int damage)
    {
        // Implementation for taking damage
    }
}

public interface IBuildingInitialize
{
    void InitializeBuilding();
}
