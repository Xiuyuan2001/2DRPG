using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class UI_ItemSlot : MonoBehaviour , IPointerDownHandler , IPointerEnterHandler , IPointerExitHandler
{
    [SerializeField] protected Image itemImage;               // 用于背包UI显示的物品图标
    [SerializeField] protected TextMeshProUGUI itemText;      // 用于显示物品的文本

    protected UI ui;
    public InventoryItem item;                              // item.data.icon -> image

    protected virtual void Start()
    {
        ui = GetComponentInParent<UI>();
    }

    // 传递物品实例，更新UI显示
    public void UpdateSlot(InventoryItem _newItem)
    {
        item = _newItem;
        itemImage.color = Color.white;                      // 设置图片可见

        if (item != null)
        {
            itemImage.sprite = item.data.icon;

            if (item.stackSize > 1)
            {
                itemText.text = item.stackSize.ToString();
            }
            else
            {
                itemText.text = "";
            }
        }
    }

    public void CleanUpSlot()
    {
        item = null;
        itemImage.sprite = null;
        itemImage.color = Color.clear;                      // 设置图片不可见
        itemText.text = "";
    }

    public virtual void OnPointerDown(PointerEventData eventData)
    {
        if (item == null)
            return;

        if (Input.GetKey(KeyCode.LeftControl))
        {
            Inventory.instance.RemoveItem(item.data);           // 按住左control 移除物品
            return;
        }

        if(item.data.itemType == ItemType.Equipment)
        {
            Inventory.instance.EquipItem(item.data);                // 实例
        }

        ui.itemToolTip.HideToolTip();                                   // 隐藏物品信息
    }

    // 鼠标悬停显示物品信息
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (item == null)
            return;

        // slot -> holder(eg:stash) -> canvas(UI.cs)
        ui.itemToolTip.ShowToolTip(item.data as ItemData_Equipment);      // 显示物品信息
    }

    // 鼠标移出隐藏物品信息
    public void OnPointerExit(PointerEventData eventData)
    {
        if (item == null)
            return;

        ui.itemToolTip.HideToolTip();                                   // 隐藏物品信息
    }
}
