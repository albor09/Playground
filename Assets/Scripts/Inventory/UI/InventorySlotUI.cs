using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private TMP_Text countText;
    [SerializeField] private Image iconImage;

    [SerializeField] private Image selectionHighlight;

    [SerializeField] private EventTrigger eventTrigger;

    public event System.Action<InventorySlotUI> OnClicked;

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

    void Awake()
    {
        var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
        entry.callback.AddListener((data) => { OnPointerClick((PointerEventData)data); });
        eventTrigger.triggers.Add(entry);
    }

    void _UpdateItemStack()
    {
        countText.text = _itemStack.Quantity > 1 ? _itemStack.Quantity.ToString() : "";
        if (_itemStack.item.Icon != null)
        {
            iconImage.sprite = _itemStack.item.Icon;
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

    public void OnPointerClick(PointerEventData eventData)
    {
        OnClicked?.Invoke(this);
    }
}
