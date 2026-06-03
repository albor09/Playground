using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private TMP_Text countText;
    [SerializeField] private Image iconImage;

    [SerializeField] private Image selectionHighlight;

    private ItemStack _itemStack;

    public ItemStack ItemStack
    {
        get => _itemStack;
        set
        {
            _itemStack = value;
            if (_itemStack != null)
            {
                _UpdateItemStack();
            }
            else
            {
                _Clear();
            }
        }
    }
    private bool _isSelected;
    public bool IsSelected { get => _isSelected; set { _isSelected = value; _UpdateSelected(); } }
    void _UpdateItemStack()
    {
        countText.text = _itemStack.quantity > 1 ? _itemStack.quantity.ToString() : "";
        if (_itemStack.item.prototype.icon != null)
        {
            iconImage.sprite = _itemStack.item.prototype.icon;
            iconImage.enabled = true;
        }
    }

    public void _Clear()
    {
        countText.text = "";
        iconImage.sprite = null;
        iconImage.enabled = false;
    }

    private void _UpdateSelected()
    {
        selectionHighlight.enabled = _isSelected;
    }
}
