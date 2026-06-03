using System.Collections.Generic;
using UnityEngine;

class ItemRegistry
{
    public Item WALL => _itemsByTag["wall"];
    private Dictionary<string, Item> _itemsByTag;

    private static ItemRegistry _instance;
    public static ItemRegistry Instance => _instance ??= new ItemRegistry();

    public ItemRegistry()
    {
        _itemsByTag = new Dictionary<string, Item>();

        _RegisterItem("wall");
        _RegisterItem("turret");
    }

    void _RegisterItem(string tag)
    {
        var prototype = Resources.Load<SpawnOnlyItemPrototype>($"Items/{tag}");

        _itemsByTag[tag] = new SpawnOnlyItem(prototype, prototype.prefab.GetComponent<GridObject>().Health);
    }

    public Item GetItemByTag(string tag)
    {
        return _itemsByTag[tag].Clone() as Item;
    }
}