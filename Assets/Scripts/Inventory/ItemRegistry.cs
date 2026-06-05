using System.Collections.Generic;
using UnityEngine;

class ItemRegistry : MonoBehaviour
{
    public static ItemRegistry Instance { get; private set; }

    [SerializeField] private List<Item> items;
    private Dictionary<string, Item> _itemsByTag = new Dictionary<string, Item>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        _LoadItems();
    }

    public Item GetItemByTag(string tag)
    {
        if (_itemsByTag.TryGetValue(tag, out var item))
        {
            return item;
        }
        Debug.LogError($"Item with tag {tag} not found in registry");
        return null;
    }

    private void _LoadItems()
    {
        foreach (var item in items)
        {
            if (_itemsByTag.ContainsKey(item.ItemTag))
            {
                Debug.LogError($"Duplicate item tag {item.ItemTag} found in registry. Skipping item {item.name}");
                continue;
            }
            _itemsByTag[item.ItemTag] = item;
        }
    }
}