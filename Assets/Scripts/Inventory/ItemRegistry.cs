using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

class Registry : MonoBehaviour
{
    public static Registry Instance { get; private set; }

    [SerializeField] private List<Item> items;
    private Dictionary<string, Item> _itemsByTag = new Dictionary<string, Item>();
    [SerializeField] private List<ResourceConfig> resources;
    private Dictionary<string, ResourceConfig> _resourcesByTag = new Dictionary<string, ResourceConfig>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        _LoadItems();
        _LoadResources();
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

    public List<ResourceConfig> GetAllResources()
    {
        return new List<ResourceConfig>(resources);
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

    private void _LoadResources()
    {
        foreach (var resource in resources)
        {
            if (_resourcesByTag.ContainsKey(resource.ResourceTag))
            {
                Debug.LogError($"Duplicate resource tag {resource.ResourceTag} found in registry. Skipping...");
                continue;
            }
            _resourcesByTag[resource.ResourceTag] = resource;
        }
    }
}