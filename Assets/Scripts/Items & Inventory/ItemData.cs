using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

public enum ItemType 
{
    Material,   // 材料
    Equipment   // 装备
}

[CreateAssetMenu(fileName = "New Item Data",menuName = "Data/Item")]
public class ItemData : ScriptableObject
{
    public ItemType itemType;   // 物品类型
    public string itemName;     // 物品名称
    public Sprite icon;         // 物品图标
    public string itemID;       // 物品ID - 用于存档和区分物品唯一性

    [Range(0,100)]
    public float dropChance;      // 掉落概率

    protected StringBuilder sb = new StringBuilder(); // 用于生成物品描述

    // ScriptableObejct在编辑器中被修改时调用
    private void OnValidate()
    {
        // 只在Unity编辑器中生成唯一ID
#if UNITY_EDITOR
        // 获取当前ScriptableObejct资源在项目中的路径
        string path = AssetDatabase.GetAssetPath(this);
        // 通过路径获取GUID，作为唯一ID - 128位字符
        itemID = AssetDatabase.AssetPathToGUID(path);
#endif
    }

    public virtual string GetDescription()
    {
        return "";
    }
}
