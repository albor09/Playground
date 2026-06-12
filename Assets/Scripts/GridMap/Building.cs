using UnityEngine;

public class Building : MonoBehaviour
{
    public Cell size;
    public float Health
    {
        get => _health; set
        {
            _health = Mathf.Clamp(value, 0, _maxHealth);
            if (_healthBarController != null)
                _healthBarController.Health = HealthPercentage;
        }
    }
    [SerializeField] private float _health;
    public float MaxHealth => _maxHealth;
    [SerializeField] private float _maxHealth;
    public Item item;

    [SerializeField] private HealthBarController _healthBarController;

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
        if (_healthBarController != null)
            _healthBarController.Health = HealthPercentage;
        OnBuildingPlaced?.Invoke();
    }

    public void DestroyBuilding()
    {
        OnBuildingDestroyed?.Invoke();
    }
}

public interface IBuildingInitialize
{
    void InitializeBuilding();
}
