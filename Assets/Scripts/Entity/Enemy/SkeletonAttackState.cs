using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonAttackState : EnemyState
{
    EnemySkeleton enemy;
    public SkeletonAttackState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, EnemySkeleton enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();

        
    }

    public override void Exit()
    {
        base.Exit();

        enemy.lastTimeAttacked = Time.time;
    }

    public override void Update()
    {
        base.Update();

        if(!enemy.isKnocked)
            enemy.SetVelocity(0, 0);

        if (TriggerCalled)                                      // Attack Animaiton Finished -> battelState -> patrol
            stateMachine.ChangeState(enemy.battleState);        // Exit() - Attack = false --> battleState - Move = true;
    }
}
