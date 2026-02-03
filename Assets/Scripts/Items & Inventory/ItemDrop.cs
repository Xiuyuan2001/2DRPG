using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 挂载到敌人身上，敌人死亡时调用GenerateDrop()生成掉落物品
public class ItemDrop : MonoBehaviour
{
    [SerializeField] private ItemData[] possibleDrops;              // 可能掉落的物品列表
    //private List<ItemData> dropList;

    [SerializeField] private GameObject dropPrefab;

    public virtual void GenerateDrop()
    {
        for (int i = 0; i < possibleDrops.Length; i++)
        {
            if (Random.Range(0, 100) < possibleDrops[i].dropChance)
            {
                DropItem(possibleDrops[i]);
            }
        }
    }

    protected void DropItem(ItemData _itemData)
    {
        // 关键在于 dropPrefab - 实际是ItemObject，挂载了ItemObject脚本 - 包含ItemData
        GameObject newDrop = Instantiate(dropPrefab, transform.position, Quaternion.identity);

        // 随机drop方向
        Vector2 randomVelocity = new Vector2(Random.Range(-5, 5), Random.Range(12, 15));

        newDrop.GetComponent<ItemObject>().SetUpItem(_itemData, randomVelocity);

    }
}
