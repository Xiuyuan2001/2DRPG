using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// 用于 craft 面板的 item_slot
public class UI_CraftSlot : UI_ItemSlot
{
    protected override void Start()
    {
        base.Start();
    }

    //private void OnEnable()
    //{
    //    UpdateSlot(item);
    //}

    public void SetUpCraftSlot(ItemData_Equipment _data)
    {
        if (_data == null)
            return;

        item.data = _data;
        itemImage.sprite = _data.icon;
        itemText.text = _data.itemName;
    }

    // 点击 Scroll View 中的 具体 craftItemSlot 之后 - 根据 slot 的数据 初始化 craftWindow 界面
    public override void OnPointerDown(PointerEventData eventData)
    {
        ui.craftWindow.SetUpCraftWindow(item.data as ItemData_Equipment);
    }
}
