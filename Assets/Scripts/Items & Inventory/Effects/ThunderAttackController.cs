using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 挂载到 雷击 特效预制体上
public class ThunderAttackController : MonoBehaviour
{
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Enemy>() != null)
        {
            PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();
            EnemyStats enemyStats = collision.GetComponent<EnemyStats>();
            playerStats.DoMagicDamage(enemyStats);
        }
    }
}
