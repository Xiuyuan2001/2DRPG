using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDashState : PlayerState
{
    public PlayerDashState(Player _player, PlayerStateMachine _stateMachine, string animBoolName) : base(_player, _stateMachine, animBoolName)
    { }

    public override void Enter()
    {
        base.Enter();

        //SkillManager.instance.clone.CreateClone(player.transform,Vector2.zero);
        SkillManager.instance.clone.CreateCloneOnStart();

        stateTimer = player.dashDuration;
    }

    public override void Exit()
    {
        base.Exit();

        SkillManager.instance.clone.CreateCloneOnEnd(); // destroy clone when dash ends

        player.SetVelocity(0, rb.velocity.y);
    }

    public override void Update()
    {
        base.Update();

        if (!player.IsGroundDetected() && player.IsWallDetected())          // shift --> wall 
            stateMachine.ChangeState(player.wallSlideState);

        player.SetVelocity(player.dashSpeed * player.dashDir, 0);

        if (stateTimer < 0)
            stateMachine.ChangeState(player.idleState);

    }
}
