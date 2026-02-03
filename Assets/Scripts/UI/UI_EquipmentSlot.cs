using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_EquipmentSlot : UI_ItemSlot
{
    public EquipmentType slotType;

    private void OnValidate()
    {
        gameObject.name = "Equipment slot - " + slotType.ToString(); 
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (item == null || item.data == null)                             // item -> InventoryItem  item.data -> ItemData
            return;

        Inventory.instance.UnequipItem(item.data as ItemData_Equipment);   // ItemData as ItemData_Equipment  - 向下转换
        Inventory.instance.AddItem(item.data as ItemData_Equipment);

        ui.itemToolTip.HideToolTip();                                   // 隐藏物品信息

        CleanUpSlot();
    }
}
