using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBlackholeState : PlayerState
{
    private float flyTime = 0.4f;
    private bool skillUsed;
    private float defaultGravity;
    public PlayerBlackholeState(Player _player, PlayerStateMachine _stateMachine, string animBoolName) : base(_player, _stateMachine, animBoolName)
    {
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
    }

    public override void Enter()
    {
        base.Enter();

        defaultGravity = rb.gravityScale;
        skillUsed = false;
        stateTimer = flyTime;
        rb.gravityScale = 0f;
    }

    public override void Exit()
    {
        base.Exit();

        player.rb.gravityScale = defaultGravity;
    }

    public override void Update()
    {
        base.Update();

        if(stateTimer > 0)
            rb.velocity = new Vector2(0, 15f);
        
        if(stateTimer < 0)
        {
            rb.velocity = new Vector2(0, -0.1f);

            if(!skillUsed)
            {
                if(SkillManager.instance.blackhole.CanUseSkill())
                    skillUsed = true;
            }
        }

        if(SkillManager.instance.blackhole.SkillCompleted())
            stateMachine.ChangeState(player.airState);              // 如果黑洞技能完成，则切换到空中状态
    }
}
