using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCatchSwordState : PlayerState
{
    private Transform sword;
    public PlayerCatchSwordState(Player _player, PlayerStateMachine _stateMachine, string animBoolName) : base(_player, _stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        //sword = SkillManager.instance.sword.transform;      // 问题语句
        sword = player.sword.transform;      // 获取剑的Transform

        if (sword.position.x > player.transform.position.x && player.transform.localScale.x < 0)
            player.Flip();
        else if (sword.position.x < player.transform.position.x && player.transform.localScale.x > 0)
            player.Flip();


        rb.AddForce(new Vector2(player.catchSwordForce * -player.transform.localScale.x, 0), ForceMode2D.Impulse);
    }

    public override void Exit()
    {
        base.Exit();

        player.StartCoroutine("BusyFor", 0.1f);
    }

    public override void Update()
    {
        base.Update();

        if(TriggerCalled)
            stateMachine.ChangeState(player.idleState);
    }
}
