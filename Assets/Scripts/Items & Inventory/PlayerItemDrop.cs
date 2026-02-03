using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItemDrop : ItemDrop
{
    [Header("Player's Drop")]
    [SerializeField] private float chanceToLoseItem;
    [SerializeField] private float chanceToLoseMaterial;

    public override void GenerateDrop()
    {
        Inventory inventory = Inventory.instance;

        List<InventoryItem> currentEquipment = inventory.GetEquipmentList();
        List<InventoryItem> currentStash = inventory.GetStashList();

        List<InventoryItem> itemToLose = new List<InventoryItem>();
        List<InventoryItem> materialToLose = new List<InventoryItem>();

        foreach (InventoryItem item in currentEquipment)
        {
            if (Random.Range(0, 100) < chanceToLoseItem)
            {
                DropItem(item.data);
                itemToLose.Add(item);                                       // 记录要掉落的装备
                //inventory.UnequipItem(item.data as ItemData_Equipment);      // 从玩家身上移除该装备 - 直接移除，不放入背包 - 放入背包的逻辑在UI_Equipment里进行处理
            }

            for (int i = 0; i < itemToLose.Count; i++)
            {
                inventory.UnequipItem(itemToLose[i].data as ItemData_Equipment);      // 从玩家身上移除该装备 - 直接移除，不放入背包 - 放入背包的逻辑在UI_Equipment里进行处理
            }
        }

        foreach (InventoryItem material in currentStash)
        {
            if (Random.Range(0, 100) < chanceToLoseMaterial)
            {
                DropItem(material.data);
                materialToLose.Add(material);                               // 记录要掉落的材料
            }
        }

        for (int i = 0; i < materialToLose.Count; i++)
        {
            inventory.RemoveItem(materialToLose[i].data);                  // 从背包中移除该材料
        }
    }
}
