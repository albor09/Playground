using UnityEngine;

[CreateAssetMenu(fileName = "Theme", menuName = "Scriptable Objects/Config/GhostTheme")]
public class GhostConfig : ScriptableObject
{
    [Header("Building ghost")]
    public Color ghostCanBePlacedColor;
    public Color ghostCannotBePlacedColor;
}
