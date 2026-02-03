using UnityEngine;

public class PlayerCounterAttackState : PlayerState

{
    public PlayerCounterAttackState(Player _player, PlayerStateMachine _stateMachine, string animBoolName) : base(_player, _stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        stateTimer = player.counterAttackDuration;

    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        Collider2D[] collider = Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackCheckRadius);

        foreach (var hit in collider)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                if (hit.GetComponent<Enemy>().CanBeStunned())   // 此时 CanBeStunned - return true -> Enemy.stateMachine.ChangeState(enemy.stunnedState);
                {
                    stateTimer = 10;                            // 任意大于1的值 - 目的在于让状态持续一段时间
                    player.anim.SetBool("SuccessfulCounterAttack", true);

                    SkillManager.instance.clone.CreateCloneOnCounterAttack(hit.transform);

                    // canHealAfterCounterAttack - 就算有clone，也只执行一次回血
                    if (player.canHealAfterCounterAttack)
                        player.GetComponent<PlayerStats>().IncreaseHealthBy(player.healAmountAfterCounterAttack);
                }
            }
        }

        if (stateTimer < 0 || TriggerCalled)                    // 在Animation Finish -> Trigger Called后，或者计时器结束后，切换到Idle状态
        {
            stateMachine.ChangeState(player.idleState);
            player.anim.SetBool("SuccessfulCounterAttack", false);
        }
    }
}
