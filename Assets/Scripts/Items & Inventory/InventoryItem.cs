using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// InventoryItem类用于表示背包中的物品实例，包含物品数据和堆叠数量
[System.Serializable]
public class InventoryItem
{
    public ItemData data;       // 具体物品
    public int stackSize;       // 物品堆叠数量

    public InventoryItem(ItemData _newItemData)
    {
        data = _newItemData;
        AddStack();             // 初始化时堆叠数量为1
    }

    // 实现物品堆叠
    public void AddStack() => stackSize++;
    public void MinusStack() => stackSize--;
}
