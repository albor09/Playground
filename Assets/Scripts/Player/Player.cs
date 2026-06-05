using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }


    [SerializeField] private PlayerRaycaster raycaster;
    public PlayerRaycaster Raycaster => raycaster;
    [SerializeField] private Inventory inventory;
    public Inventory Inventory => inventory;


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnGUI()
    {
        if (GUI.Button(new Rect(10, 10, 100, 30), "Add 10 walls"))
        {
            var stack = ItemRegistry.Instance.GetItemByTag("wall").CreateItemStack(10) as BuildingItemStack;
            Inventory.AddItem(stack);
        }
        if (GUI.Button(new Rect(10, 40, 100, 30), "Add 10 walls with half hp"))
        {
            var stack = ItemRegistry.Instance.GetItemByTag("wall").CreateItemStack(10) as BuildingItemStack;
            stack.buildingHealthPercentage = 0.5f;
            Inventory.AddItem(stack);
        }
        if (GUI.Button(new Rect(10, 70, 100, 30), "Add 10 walls with 1/4 hp"))
        {
            var stack = ItemRegistry.Instance.GetItemByTag("wall").CreateItemStack(10) as BuildingItemStack;
            stack.buildingHealthPercentage = 0.25f;
            Inventory.AddItem(stack);
        }
    }
}
