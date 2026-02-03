using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerState
{
    protected PlayerStateMachine stateMachine;
    protected Player player;
    protected Rigidbody2D rb;

    protected float xInput;
    protected float yInput;

    private string animBoolName;

    protected float facingRight;
    protected float stateTimer;
    protected bool TriggerCalled;

    public PlayerState(Player _player,PlayerStateMachine _stateMachine, string animBoolName)
    {
        this.player = _player;                          // 以获得挂载在Player身上的其他组件
        this.stateMachine = _stateMachine;
        this.animBoolName = animBoolName;
    }

    public virtual void Enter()
    {
        player.anim.SetBool(animBoolName, true);
        rb = player.rb;

        TriggerCalled = false;
    }

    public virtual void Update() 
    {
        xInput = Input.GetAxisRaw("Horizontal");
        yInput = Input.GetAxisRaw("Vertical");

        player.anim.SetFloat("yVelocity", rb.velocity.y);

        stateTimer -= Time.deltaTime;
    }

    public virtual void AnimationFinishTrigger()
    {
        TriggerCalled = true;
    }

    public virtual void Exit()
    {
        player.anim.SetBool(animBoolName, false);
    }


}
