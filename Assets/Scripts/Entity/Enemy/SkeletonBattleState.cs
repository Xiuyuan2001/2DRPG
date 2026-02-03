using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonBattleState : EnemyState
{
    private Transform player;
    EnemySkeleton enemy;

    public int moveDir;
    public SkeletonBattleState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, EnemySkeleton enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();

        //player = GameObject.Find("Player").transform;
        player = PlayerManager.instance.player.transform;

        stateTimer = enemy.battleTime;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (player.transform.position.x > enemy.transform.position.x)
            moveDir = 1;
        else if(player.transform.position.x < enemy.transform.position.x)
            moveDir = -1;

        enemy.SetVelocity(enemy.moveSpeed * moveDir, rb.velocity.y);


        if (enemy.IsPlayerDectected().distance < enemy.attackDistance && enemy.IsPlayerDectected().distance > 0.1f)
        {
            stateTimer = enemy.battleTime; //ÖØÖÃ
            if(CanAttack())
                stateMachine.ChangeState(enemy.attackState);
        }

        if (stateTimer < 0 || enemy.IsPlayerDectected().distance > 5)
            stateMachine.ChangeState(enemy.moveState);
    }

    public bool CanAttack()
    {
        if (Time.time > enemy.lastTimeAttacked + enemy.attackCooldown)
        {
            return true;
        }

        return false;
    }
}
