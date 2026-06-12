using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Resource", menuName = "Content/Resource")]
public class ResourceConfig : ScriptableObject
{
    public string ResourceName;
    public string ResourceTag;
    public int Richness;
    public int patchAverageSize;
    public Item Item;
    public List<GameObject> RichnessVariants;
}