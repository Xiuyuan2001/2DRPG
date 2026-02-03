using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// FILEPATH : C:\Users\82364\AppData\LocalLow\DefaultCompany\2D RPG
[System.Serializable]
public class GameData
{
    // 货币
    public int currency;

    // （可序列化字典）仓库 Data - Inventory + stash - ID + Count
    public SerializableDictionary<string, int> inventory;
    // SkillTree - ID + Bool
    public SerializableDictionary<string, bool> skillTree;

    // Equipment Info Data - 装备 ID 列表 - 无需读取 stacksize ， 故使用 ID 列表存储
    public List<string> equipmentID;

    // Checkpoint Info
    public SerializableDictionary<string, bool> checkpoints;
    public string closetCheckpointID;

    public SerializableDictionary<string, Stat> characterStats;
    public SerializableDictionary<string, int> characterCurrentHP;

    public GameData()
    {
        this.currency = 0;
        this.inventory = new SerializableDictionary<string, int>();
        this.skillTree = new SerializableDictionary<string, bool>();
        this.equipmentID = new List<string>();

        this.closetCheckpointID = string.Empty;
        this.checkpoints = new SerializableDictionary<string, bool>();

        this.characterStats = new SerializableDictionary<string, Stat>();
        this.characterCurrentHP = new SerializableDictionary<string, int>();
    }
}
