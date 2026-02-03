using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAirState : PlayerState
{
    public PlayerAirState(Player _player, PlayerStateMachine _stateMachine, string animBoolName) : base(_player, _stateMachine, animBoolName)
    { }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if(player.IsGroundDetected())
            stateMachine.ChangeState(player.idleState);

        if (player.IsWallDetected())
            stateMachine.ChangeState(player.wallSlideState);

        if (xInput != 0)
            player.SetVelocity(player.moveSpeed * 0.8f * xInput , rb.velocity.y);   // 确保在空中能移动 - xInput是必须的
    }
}
