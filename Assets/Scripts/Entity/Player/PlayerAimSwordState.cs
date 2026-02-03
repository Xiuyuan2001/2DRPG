using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAimSwordState : PlayerState
{
    public PlayerAimSwordState(Player _player, PlayerStateMachine _stateMachine, string animBoolName) : base(_player, _stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();


        SkillManager.instance.sword.DotActive(true);    // ¼¤»îÃèµã
    }

    public override void Exit()
    {
        base.Exit();

        player.StartCoroutine("BusyFor", 0.2f);
    }

    public override void Update()
    {
        base.Update();

        rb.velocity = Vector2.zero; // Í£Ö¹ÒÆ¶¯

        if (Input.GetKeyUp(KeyCode.Mouse1))
            stateMachine.ChangeState(player.idleState);

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (mousePos.x > player.transform.position.x && player.transform.localScale.x < 0)
            player.Flip();
        else if(mousePos.x < player.transform.position.x && player.transform.localScale.x > 0)
            player.Flip();
    }
}
