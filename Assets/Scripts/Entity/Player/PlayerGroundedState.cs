using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundedState : PlayerState
{
    public PlayerGroundedState(Player _player, PlayerStateMachine _stateMachine, string animBoolName) : base(_player, _stateMachine, animBoolName)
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

        // after Dashing -> Falling --> airState instead idleState
        if (!player.IsGroundDetected())
            stateMachine.ChangeState(player.airState);

        if (Input.GetKeyDown(KeyCode.Space) && player.IsGroundDetected())
            stateMachine.ChangeState(player.jumpState);

        if (Input.GetKeyDown(KeyCode.Mouse0))
            stateMachine.ChangeState(player.primaryAttack);

        if (Input.GetKeyDown(KeyCode.Q) && player.canCounterAttack) 
            stateMachine.ChangeState(player.counterAttackState);

        if(Input.GetKeyDown(KeyCode.Mouse1) && CanSwordLogic())            // 点击时执行判断（回收也在此执行）
            stateMachine.ChangeState(player.aimSwordState);

        if(Input.GetKeyDown(KeyCode.F))
            stateMachine.ChangeState(player.blackholeState);
    }

    private bool CanSwordLogic()
    {
        if (!SkillManager.instance.sword.unlocked)
            return false;
        
        // 当前没有（扔出）剑且可以使用剑技能（技能树已经学习）
        if (player.sword == null && SkillManager.instance.sword.unlocked) 
            return true;

        player.sword.GetComponent<SwordSkilController>().ReturnSword(); // 回收剑

        return false;
    }
}
