using UnityEngine;

[CreateAssetMenu(fileName = "Theme", menuName = "Scriptable Objects/Theme")]
public class Theme : ScriptableObject
{
    [Header("Building ghost")]
    public Color ghostCanBePlacedColor;
    public Color ghostCannotBePlacedColor;
}
