using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// 管理背包系统的类
public class Inventory : MonoBehaviour , ISaveManager
{
    public static Inventory instance;

    public List<ItemData> startItems;                           // 初始物品列表 - 在开始游戏时，加入到背包中

    public List<InventoryItem> equipment;                        // 装备列表
    public Dictionary<ItemData_Equipment, InventoryItem> equipmentDic;    

    public List<InventoryItem> inventory;                       // 物品背包 - 列表 - 保存了当前背包中普通物品的实例 - 方便在UI中遍历显示
    public Dictionary<ItemData, InventoryItem> inventoryDic;    // 字典 - 方便通过物品数据快速查找物品实例

    public List<InventoryItem> stash;                           // 材料背包
    public Dictionary<ItemData, InventoryItem> stashDic;  

    [Header("Inventory UI")]
    [SerializeField] private Transform itemsSlotParent;         // UI里所有物品槽的父物体
    [SerializeField] private Transform stashSlotParent;
    [SerializeField] private Transform equipmentSlotParent;
    [SerializeField] private Transform statSlotParent;

    [Header("Items Cooldown")]
    private float lastTimeUsedFlask;
    private float lastTimeUsedArmor;

    private UI_ItemSlot[] inventoryItemSlot;                    // UI展示 - 物品槽数组    
    private UI_ItemSlot[] stashItemSlot;
    private UI_EquipmentSlot[] equipmentSlot;
    private UI_StatSlot[] statSlot;                             // UI(Canvas) - CharacterMenu - Stats -> (Stat - XXX)

    [Header("Data Base")]
    [Tooltip("从File加载数据")]
    //private List<ItemData> itemDataBase;
    public List<InventoryItem> loadedItems;
    public List<ItemData_Equipment> loadedEquipment;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        inventory = new List<InventoryItem>();
        inventoryDic = new Dictionary<ItemData, InventoryItem>();       // itemData - 物品基础数据 ； InventoryItem - 仓库物品实例

        stash = new List<InventoryItem>();
        stashDic = new Dictionary<ItemData, InventoryItem>();

        equipment = new List<InventoryItem>();
        equipmentDic = new Dictionary<ItemData_Equipment, InventoryItem>();

        inventoryItemSlot = itemsSlotParent.GetComponentsInChildren<UI_ItemSlot>();
        stashItemSlot = stashSlotParent.GetComponentsInChildren<UI_ItemSlot>();
        equipmentSlot = equipmentSlotParent.GetComponentsInChildren<UI_EquipmentSlot>();
        statSlot = statSlotParent.GetComponentsInChildren<UI_StatSlot>();

        AddStartItems();
    }

    private void AddStartItems()
    {
        foreach (ItemData_Equipment equipment in loadedEquipment)
        {
            EquipItem(equipment);
        }

        if (loadedItems.Count > 0)
        {
            foreach (InventoryItem item in loadedItems)
            {
                for (int i = 0; i < item.stackSize; i++)
                    AddItem(item.data);
            }

            return;
        }

        foreach (var item in startItems)            // 将初始物品加入到背包中
        {
            AddItem(item);
        }
    }

    public void EquipItem(ItemData _item)
    {
        ItemData_Equipment newEquipmnet = _item as ItemData_Equipment;          // ItemData_Equipment 继承于 ItemData ； 此处的前提是 - 只有在UI点击类型是可以被装备的物体时才会调用此方法 - 即 此处的_item 确实是 ItemData_Equipment 类型
        InventoryItem newItem = new InventoryItem(newEquipmnet);

        ItemData_Equipment itemToRemove = null;            // 记录要从已装备列表移除的装备

        foreach (KeyValuePair<ItemData_Equipment, InventoryItem> item in equipmentDic)          // OR : var item in equipmentDic - 遍历已经加入到装备列表的装备 
        {
            if (item.Key.equipmentType == newEquipmnet.equipmentType)        // 如果已经装备了同类型的装备
            {
                itemToRemove = item.Key;                                    // 记录要移除的装备
                break;
            }
        }

        if (itemToRemove != null)
        {
            UnequipItem(itemToRemove);
            AddItem(itemToRemove);                           // 将被替换下来的装备，重新加入到背包中
        }

        equipment.Add(newItem);
        equipmentDic.Add(newEquipmnet, newItem);             // 加入字典后，键值类型是 ItemData_Equipment ，包含 EquipmentType - 可以根据类型，限制只能装备一个同种类型的装备；
        newEquipmnet.AddModifiers();                         // 将该装备的属性加成，应用到玩家身上
        RemoveItem(_item);                                   // 从背包中移除该物品


        UpdateSlotUI();                             
    }

    public void UnequipItem(ItemData_Equipment itemToDelete)
    {
        if (equipmentDic.TryGetValue(itemToDelete, out InventoryItem value))
        {
            equipmentDic.Remove(itemToDelete);
            equipment.Remove(value);
            itemToDelete.RemoveModifiers();      // 移除该装备的属性加成  
        }
    }

    private void UpdateSlotUI()
    {
        for (int i = 0; i < equipmentSlot.Length; i++)
        {
            foreach (KeyValuePair<ItemData_Equipment, InventoryItem> item in equipmentDic)
            {
                if (item.Key.equipmentType == equipmentSlot[i].slotType)
                    equipmentSlot[i].UpdateSlot(item.Value);
            }
        }

        // 先清理UI - xxItemSlot.Length - 即对所有的UI物品槽进行清理
        for (int i = 0; i < inventoryItemSlot.Length; i++)
        {
            inventoryItemSlot[i].CleanUpSlot();
        }

        for (int i = 0; i < stashItemSlot.Length; i++)
        {
            stashItemSlot[i].CleanUpSlot();
        }

        // 再更新UI - 注意此时为inventory.Count - 因为ItemSlot的数量可能比仓库物品数量大，注意避免越界
        for (int i = 0; i < inventory.Count; i++)
        {
            inventoryItemSlot[i].UpdateSlot(inventory[i]);
        }

        for (int i = 0; i < stash.Count; i++)
        {
            stashItemSlot[i].UpdateSlot(stash[i]);
        }

        for (int i = 0; i < statSlot.Length; i++)
        {
            statSlot[i].UpdateStatValueUI();
        }

    }

    public void AddItem(ItemData _item)
    {
        if (_item.itemType == ItemType.Equipment && CanAddItem())
        {
            AddToInventory(_item);
        }
        else if (_item.itemType == ItemType.Material)
        {
            AddToStash(_item);
        }

        UpdateSlotUI();
    }

    private void AddToStash(ItemData _item)
    {
        if (stashDic.TryGetValue(_item, out InventoryItem value))
        {
            value.AddStack();
        }
        else
        {
            InventoryItem newItem = new InventoryItem(_item);   // 创建新的物品实例
            stash.Add(newItem);                                 // 将实例添加到列表中
            stashDic.Add(_item, newItem);                       // 将实例添加到字典中
        }
    }

    private void AddToInventory(ItemData _item)
    {
        if (inventoryDic.TryGetValue(_item, out InventoryItem value))
        {
            value.AddStack();
        }
        else
        {
            InventoryItem newItem = new InventoryItem(_item);   // 创建新的物品实例
            inventory.Add(newItem);                        // 将实例添加到列表中
            inventoryDic.Add(_item, newItem);                   // 将实例添加到字典中
        }
    }

    public void RemoveItem(ItemData _item)
    {
        if (inventoryDic.TryGetValue(_item, out InventoryItem value))
        {
            if (value.stackSize <= 1)
            {
                inventory.Remove(value);
                inventoryDic.Remove(_item);
            }
            else
            {
                value.MinusStack();
            }
        }

        if (stashDic.TryGetValue(_item, out InventoryItem stashValue))
        {
            if (stashValue.stackSize <= 1)
            {
                stash.Remove(stashValue);
                stashDic.Remove(_item);
            }
        }

        UpdateSlotUI();
    }

    public bool CanAddItem()
    { 
        if (inventory.Count >= inventoryItemSlot.Length)
        {
            Debug.Log("Inventory is full!");
            return false;
        }

        return true;
    }

    public bool CanCraft(ItemData_Equipment _itemToCraft, List<InventoryItem> _requiredMaterials)
    {
        List<InventoryItem> materialsToRemove = new List<InventoryItem>();

        if (!Inventory.instance.CanAddItem())
        {
            Debug.Log("Not enough space in inventory to craft item!");
            return false;
        }

        for (int i = 0; i < _requiredMaterials.Count; i++)
        {
            if (stashDic.TryGetValue(_requiredMaterials[i].data, out InventoryItem stashValue))
            {
                if (stashValue.stackSize < _requiredMaterials[i].stackSize)
                {
                    Debug.Log("not enough materials!");
                    return false;
                }
                else
                {
                    // 若材料足够，则将材料加入到materialsToRemove列表中；
                    materialsToRemove.Add(stashValue);
                }
            }
            else
            {
                Debug.Log("not enough materials!");
                return false;
            }
        }

        // 在仓库移除材料
        for (int i = 0; i < materialsToRemove.Count; i++)
        {
            RemoveItem(materialsToRemove[i].data);
        }

        AddItem(_itemToCraft);      // 制作成功后，将物品加入到背包中
        Debug.Log("Crafted " + _itemToCraft.itemName);

        return true;
    }

    public List<InventoryItem> GetEquipmentList()
    {
        return equipment;
    }

    public List<InventoryItem> GetStashList()
    {
        return stash;
    }

    // 获取已经装备的某类型的装备 - 传入想要找的装备类型
    public ItemData_Equipment GetEquipment(EquipmentType _type)
    {
        ItemData_Equipment equipedItem = null;

        foreach (KeyValuePair<ItemData_Equipment, InventoryItem> item in equipmentDic)          // OR : var item in equipmentDic - 遍历已经加入到装备列表的装备 
        {
            if (item.Key.equipmentType == _type)                            // 如果已经装备了想要找的类型的装备(例如weapon)
            {
                equipedItem = item.Key;                                 // 记录找到的装备
            }
        }

        return equipedItem;                                             // 返回找到的装备，若没有找到，则返回null
    }

    public void UseFlask()
    {
        ItemData_Equipment currentFlask = GetEquipment(EquipmentType.Flask);

        if (currentFlask == null)
            return;

        bool canUseFlask = Time.time > lastTimeUsedFlask + currentFlask.itemCooldown;
        // if can use flask
        if (canUseFlask)
        {
            currentFlask.ExecuteItemEffect(null);        // 使用药剂效果 - 目前只有回血效果 - 不需要传入敌人位置
            lastTimeUsedFlask = Time.time;
        }
        else 
        {
            Debug.Log("Flask is on cooldown!");
        }
    }

    public bool CanUseArmor()
    {
        ItemData_Equipment currentArmor = GetEquipment(EquipmentType.Armor);

        if (Time.time > lastTimeUsedArmor + currentArmor.itemCooldown)
        {
            lastTimeUsedArmor = Time.time;
            return true;
        }
        else
        {
            Debug.Log("Armor effect is on cooldown!");
            return false;
        }
    }

    public void LoadData(GameData _data)
    {
        // pair - SerializableDictionary<string, int> - ID , StarkSize
        foreach (var pair in _data.inventory)
        {
            foreach (var item in GetItemDataBase())
            {
                // 将从存档数据中读取的物品ID(pair.key)，与物品数据库中的ItemData进行匹配 - 将_data中的物品加载到loadedItems中
                if (item != null && item.itemID == pair.Key)
                {
                    InventoryItem itemToLoad = new InventoryItem(item);
                    itemToLoad.stackSize = pair.Value;

                    loadedItems.Add(itemToLoad);
                }
            }
        }

        foreach (var loadedEquipmentID in _data.equipmentID)
        {
            foreach (var item in GetItemDataBase())
            {
                if (item != null && loadedEquipmentID == item.itemID) 
                {
                    ItemData_Equipment equipmentToLoad = item as ItemData_Equipment;
                    loadedEquipment.Add(equipmentToLoad);
                }
            }
        }
    }

    public void SaveData(ref GameData _data)
    {
        _data.inventory.Clear();

        // 存储 inventoryDic && stashDic && equipmentDic 中的物品数据 - 利用写在 ItemData 基类中的 itemID 属性进行存储
        // var === pair<ItemData,InventoryItem>
        foreach (var item in inventoryDic)
        {
            _data.inventory.Add(item.Key.itemID,item.Value.stackSize);
        }

        foreach (var item in stashDic)
        {
            _data.inventory.Add(item.Key.itemID, item.Value.stackSize);
        }

        foreach (KeyValuePair<ItemData_Equipment, InventoryItem> pair in equipmentDic)
        {
            _data.equipmentID.Add(pair.Key.itemID);
        }
    }

    //  从指定文件夹（整个物品数据库）加载所有ItemData资源，生成物品数据库列表 - 返回的itemDataBase，存储的都是ItemData类型的资源
    public List<ItemData> GetItemDataBase()
    {
        List<ItemData> itemDataBase = new List<ItemData>();

        // 在Assets/Data/Items文件夹及其子文件夹中，查找所有类型为ItemData的资源 - 返回的是这些资源的GUID数组(ID)
        string[] assetNames = AssetDatabase.FindAssets("t:ItemData", new[] { "Assets/Data/Items" });

        // 遍历找到的所有ItemData资源 - 根据(GUID)ItemID来生成item列表 - 用于存档加载时匹配Item数据
        foreach (string SOName in assetNames)
        {
            // 将GUID转换为资源路径
            var SOpath = AssetDatabase.GUIDToAssetPath(SOName);
            // 根据路径加载ItemData资源 - 此时的类型是ItemData
            var itemData = AssetDatabase.LoadAssetAtPath<ItemData>(SOpath);
            // 添加到物品数据库列表中
            itemDataBase.Add(itemData);
        }

        return itemDataBase;
    }
}
  