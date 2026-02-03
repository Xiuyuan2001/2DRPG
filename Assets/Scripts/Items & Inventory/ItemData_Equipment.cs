using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EquipmentType 
{
    Weapon,    // 武器
    Armor,     // 盔甲
    Amulet,    // 护身符
    Flask      // 药剂
}

[CreateAssetMenu(fileName = "New Equipment Data",menuName = "Data/Equipment")]
public class ItemData_Equipment : ItemData
{
    public EquipmentType equipmentType;         // 装备类型

    public float itemCooldown;
    public ItemEffect[] itemEffects;            

    [Header("Major Stats")]
    public int strength;           // 力量 1点提升 1攻击力 & 加1%暴击伤害
    public int agility;            // 敏捷 1点提升 1%闪避 & 1%暴击率
    public int intelligence;       // 智力 1点提升 1%魔法伤害 & 3%魔法抵抗 
    public int vitality;           // 活力 1点提升 5生命值 

    [Header("Offensive Stats")]
    public int damage;
    public int criticalChance;
    public int criticalPower;

    [Header("Definsive Stats")]
    public int health;
    public int armor;
    public int evision;

    [Header("Magic Stats")]
    public int magicResistance;
    public int fireDamage;
    public int iceDamage;
    public int lightningDamage;

    [Header("Craft Requirements")]
    public List<InventoryItem> craftingMaterials;    // 设置制作此物品需要的材料 

    private int descriptionLength;                   // 最小描述长度 - 用于UI显示

    public void ExecuteItemEffect(Transform _enemyPosition)
    {
        foreach (var item in itemEffects)       // 一个物品可能有多个效果（增益），逐个执行 - 类似于词条
        {
            item.ExecuteEffect(_enemyPosition);           
        }
    }

    public void AddModifiers()
    {
        // 通过单例获得玩家的PlayerStats组件 - 将装备的属性加成应用到玩家身上 - playerStats里的属性都是Stat类型 - 调用Stat里的AddModifier方法
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        playerStats.strength.AddModifier(strength);
        playerStats.agility.AddModifier(agility);
        playerStats.intelligence.AddModifier(intelligence);
        playerStats.vitality.AddModifier(vitality);

        playerStats.damage.AddModifier(damage);
        playerStats.criticalChance.AddModifier(criticalChance);
        playerStats.criticalPower.AddModifier(criticalPower);

        playerStats.maxHealth.AddModifier(health);
        playerStats.armor.AddModifier(armor);
        playerStats.evision.AddModifier(evision);

        playerStats.magicResistance.AddModifier(magicResistance);
        playerStats.fireDamage.AddModifier(fireDamage);
        playerStats.iceDamage.AddModifier(iceDamage);
        playerStats.lightningDamage.AddModifier(lightningDamage);

    }

    public void RemoveModifiers()
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        playerStats.strength.RemoveModifier(strength);
        playerStats.agility.RemoveModifier(agility);
        playerStats.intelligence.RemoveModifier(intelligence);
        playerStats.vitality.RemoveModifier(vitality);

        playerStats.damage.RemoveModifier(damage);
        playerStats.criticalChance.RemoveModifier(criticalChance);
        playerStats.criticalPower.RemoveModifier(criticalPower);

        playerStats.maxHealth.RemoveModifier(health);
        playerStats.armor.RemoveModifier(armor);
        playerStats.evision.RemoveModifier(evision);

        playerStats.magicResistance.RemoveModifier(magicResistance);
        playerStats.fireDamage.RemoveModifier(fireDamage);
        playerStats.iceDamage.RemoveModifier(iceDamage);
        playerStats.lightningDamage.RemoveModifier(lightningDamage);

    }

    public override string GetDescription()
    {
        sb.Length = 0;              // 清空StringBuilder
        descriptionLength = 0;

        AddItemDescription(strength, "Strength");
        AddItemDescription(agility, "Agility");
        AddItemDescription(intelligence, "Intelligence");
        AddItemDescription(vitality, "Vitality");

        AddItemDescription(health, "Health");
        AddItemDescription(armor, "Armor");
        AddItemDescription(evision, "Evision");
        AddItemDescription(magicResistance, "Magic Resistance");

        AddItemDescription(criticalPower, "Critical Power");
        AddItemDescription(criticalChance, "Critical Chance");
        AddItemDescription(damage, "Damage");
        AddItemDescription(fireDamage, "Fire Damage");
        AddItemDescription(iceDamage, "Ice Damage");
        AddItemDescription(lightningDamage, "Lightning Damage");

        // 描述长度不足5行时，补齐空行
        if (descriptionLength < 5)
        {
            for (int i = 0; i < 5 - descriptionLength; i++)
            {
                sb.AppendLine();
                sb.Append("");
            }
        }

        return sb.ToString();
    }

    private void AddItemDescription(int _value, string _name)
    {
        if (_value != 0)
        {
            if (sb.Length > 0)
                sb.AppendLine();                    // 换行

            if (_value > 0)                         // 只把大于0的属性添加到描述里
                sb.Append(_name + ": " + _value);   // 添加描述 - 属性名称 + 属性值

            descriptionLength++;                   // 描述长度+1
        }
    }
}
