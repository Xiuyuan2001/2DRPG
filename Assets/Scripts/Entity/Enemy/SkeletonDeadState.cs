using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonDeadState : EnemyState
{
    Enemy enemy;
    public SkeletonDeadState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();

        enemy.anim.SetBool(enemy.lastAnimBoolName, true);           // 进入死亡状态后，保持上一个状态，在进行死亡逻辑；
        enemy.anim.speed = 0;
        enemy.cc.enabled = false;

        stateTimer = 0.1f;
        // 延迟销毁Skeleton对象
        enemy.StartCoroutine(DestroyAfterDelay(1.5f));
    }

    private IEnumerator DestroyAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        GameObject.Destroy(enemy.gameObject);
    }
    public override void Update()
    {
        base.Update();

        if (stateTimer > 0)
            rb.velocity = new Vector2(0, 5);           //   向上飞起 - 死亡后enemy向上飞起然后摔落 - Mario
    }
}
