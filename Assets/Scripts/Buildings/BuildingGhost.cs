using System.Collections.Generic;
using UnityEngine;

public class BuildingGhost : MonoBehaviour
{
    [SerializeField] private List<Renderer> renderers;

    private bool _canbePlaced = true;

    public bool CanPePlaced { get => _canbePlaced; set { _SetGhostColor(value); } }

    private Theme theme;

    private void _SetGhostColor(bool canBePlaced)
    {
        if (_canbePlaced == canBePlaced) return;

        _canbePlaced = canBePlaced;
        if (theme == null)
        {
            theme = Dependencies.Instance.Theme;
        }
        renderers.ForEach((r) => r.material.color = _canbePlaced ? theme.ghostCanBePlacedColor : theme.ghostCannotBePlacedColor);

    }


}


