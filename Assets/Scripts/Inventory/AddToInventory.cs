using System.Collections.Generic;
using UnityEngine;

public class AddToInventory : MonoBehaviour
{
    [SerializeField] public List<Pair> itemsToAdd;

    void Awake()
    {
        var inventory = GetComponent<Inventory>();

        foreach (var kvp in itemsToAdd)
        {
            inventory.AddItem(ItemRegistry.Instance.GetItemByTag(kvp.key).CreateItemStack(kvp.value));
            Debug.Log($"Added {kvp.value} {kvp.key} items to inventory");
        }
    }
}

[System.Serializable]
public class Pair
{
    public string key;
    public int value;

    public Pair(string key, int value)
    {
        this.key = key;
        this.value = value;
    }
}