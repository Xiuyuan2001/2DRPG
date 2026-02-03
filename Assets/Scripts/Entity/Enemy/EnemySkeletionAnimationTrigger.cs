using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySkeletionAnimationTrigger : MonoBehaviour
{
    private EnemySkeleton enemy;

    private void Awake()
    {
        enemy = GetComponentInParent<EnemySkeleton>();
    }

    public void AnimationTrigger()
    {
        enemy.AnimaitonTrigger();
    }

    public void AttackTrigger()         // 挂载在攻击动画关键帧上
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(enemy.attackCheck.position, enemy.attackCheckRadius);
        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Player>())
            {
                PlayerStats _target = hit.GetComponent<PlayerStats>();
                enemy.stats.DoDamage(_target);
            }
        }
    }

    private void OpenCounterWindow() => enemy.OpenCounterAttackWindow();

    private void CloseCounterWindow() => enemy.CloseCounterAttackWindow();
}
