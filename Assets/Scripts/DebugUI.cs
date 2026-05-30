using UnityEngine;
using TMPro;
using System;

public class DebugUI : MonoBehaviour
{
    [SerializeField] private TMP_Text targetCellValueText;

    void Awake()
    {
        Player.Instance.Raycaster.OnCellTargetChange += _UpdateTargetCellValueText;
    }

    private void _UpdateTargetCellValueText(Cell? cell)
    {
        targetCellValueText.text = cell.HasValue ? cell.Value.ToString() : "-";
    }
}
