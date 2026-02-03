using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 废案
[CreateAssetMenu(fileName = "Freeze Enemies Effect", menuName = "Data/Item Effect/Freeze Enemies Effect")]
public class FreezeEnemyEffect : ItemEffect
{
    [SerializeField] private float freezeDuration;

    public override void ExecuteEffect(Transform _transform)
    {
        if(!Inventory.instance.CanUseArmor())
            return;

        PlayerStats playerStats = PlayerManager.instance.GetComponent<PlayerStats>();

        if (playerStats.currentHealth > playerStats.GetMaxHealth() * 0.1)                   // 只有当玩家生命值低于10%时才触发
            return;

        Collider2D[] colliders = Physics2D.OverlapCircleAll(_transform.position, 2);       // 检测_transform - player周围2个单位内的敌人

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                hit.GetComponent<Enemy>()?.FreezeTimeFor(freezeDuration);          
            }
        }
    }
}
