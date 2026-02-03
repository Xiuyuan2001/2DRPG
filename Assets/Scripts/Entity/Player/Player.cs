using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player : Entity
{
    [Header("Attack Details")]
    public Vector2[] attackMovememt;              // float数组变量 存储每次攻击的细节
    public float counterAttackDuration;           // 维持反击状态持续时间
    public bool isBusy {  get; private set; }     // 外部可读取，但只能在类内部修改

    [Header("Move Info")]
    public float moveSpeed;
    public float jumpForce;
    public float catchSwordForce;
    private float defaultMoveSpeed;
    private float defaultJumpForce;
    private float defaultDashSpeed;

    [Header("Counter Attack Info")]
    public bool canCounterAttack;
    public bool canHealAfterCounterAttack;
    public int healAmountAfterCounterAttack;
    [Tooltip("监听")] public SkillUnlockSO counterAttackUnlockEvent;
    [Tooltip("监听")] public SkillUnlockSO healAfterCounterAttackUnlockEvent;

    [Header("Dash Info")]
    public float dashSpeed;
    public float dashDuration;              // dash 持续时间
    public float dashDir {  get; private set; }

    public GameObject sword;

    #region States
    public PlayerStateMachine stateMachine { get; private set; }
    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }
    public PlayerAirState airState { get; private set; }
    public PlayerJumpState jumpState { get;private set; }
    public PlayerWallSlideState wallSlideState { get; private set; }
    public PlayerWallJumpState wallJumpState { get; private set; }
    public PlayerDashState dashState { get; private set; }
    public PlayerCounterAttackState counterAttackState { get; private set; }
    public PlayerPrimaryAttackState primaryAttack { get; private set; }
    public PlayerAimSwordState aimSwordState { get; private set; }
    public PlayerCatchSwordState catchSwordState { get; private set; }
    public PlayerBlackholeState blackholeState { get; private set; }
    public PlayerDeadState deadState { get; private set; }
    #endregion

    protected override void Awake()
    {
        base.Awake();

        stateMachine = new PlayerStateMachine();

        idleState = new PlayerIdleState(this, stateMachine, "Idle");
        moveState = new PlayerMoveState(this, stateMachine, "Move");
        jumpState = new PlayerJumpState(this, stateMachine, "Jump");
        airState  = new PlayerAirState(this, stateMachine, "Jump");
        dashState = new PlayerDashState(this, stateMachine, "Dash");
        wallSlideState = new PlayerWallSlideState(this, stateMachine, "WallSlide");
        wallJumpState = new PlayerWallJumpState(this, stateMachine, "Jump");

        primaryAttack = new PlayerPrimaryAttackState(this, stateMachine, "Attack");
        counterAttackState = new PlayerCounterAttackState(this, stateMachine, "CounterAttack");

        aimSwordState = new PlayerAimSwordState(this, stateMachine, "AimSword");
        catchSwordState = new PlayerCatchSwordState(this, stateMachine, "CatchSword");
        blackholeState = new PlayerBlackholeState(this, stateMachine, "Jump");

        deadState = new PlayerDeadState(this, stateMachine, "Die");
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);

        defaultMoveSpeed = moveSpeed;
        defaultJumpForce = jumpForce;
        defaultDashSpeed = dashSpeed;

        healAmountAfterCounterAttack = 5;
    }

    private void OnEnable()
    {
        counterAttackUnlockEvent.OnEventRaised += UnlockCounterAttackEvent;
        healAfterCounterAttackUnlockEvent.OnEventRaised += UnlockHealAfterCAEvent;
    }



    private void OnDisable()
    {
        counterAttackUnlockEvent.OnEventRaised -= UnlockCounterAttackEvent;
        healAfterCounterAttackUnlockEvent.OnEventRaised += UnlockHealAfterCAEvent;
    }

    private void UnlockHealAfterCAEvent() => canHealAfterCounterAttack = true;

    private void UnlockCounterAttackEvent() => canCounterAttack = true;

    protected override void Update()
    {
        base.Update();

        stateMachine.currentState.Update();

        CheckForDashInput();

        if (Input.GetKeyDown(KeyCode.E) && SkillManager.instance.crystal.unlocked) 
        {
            SkillManager.instance.crystal.CanUseSkill();           // crystal Trigger
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Inventory.instance.UseFlask();                          // Flask Trigger
        }
    }

    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        base.SlowEntityBy(_slowPercentage, _slowDuration);

        moveSpeed *= (1 - _slowPercentage);
        jumpForce *= (1 - _slowPercentage);
        dashSpeed *= (1 - _slowPercentage);

        // 在 _slowDuration 后还原
        Invoke("ReturnDefaultSpeed", _slowDuration);
    }

    public override void ReturnDefaultSpeed()
    {
        base.ReturnDefaultSpeed();

        moveSpeed = defaultMoveSpeed;
        jumpForce = defaultJumpForce;
        dashSpeed = defaultDashSpeed;
    }

    public void AssignNewSword(GameObject _newSword)
    { 
        sword = _newSword;              // 分配剑物体给sword变量 - 目的是让玩家只能扔出一把剑；
    }

    public void ClearTheSword()         // catch
    { 
        if(sword != null)
        {
            stateMachine.ChangeState(catchSwordState);
            Destroy(sword);
        }
    }

    public void ExitBlackHoleAbility()
    {
        stateMachine.ChangeState(airState);
    }

    public IEnumerator BusyFor(float _seconds)
    {
        isBusy = true;

        yield return new WaitForSeconds(_seconds);         // 用于动作完成后的小段cd

        isBusy = false;
    }

    public void AnimaitonTrigger() => stateMachine.currentState.AnimationFinishTrigger();  // TriggerCalled = true; In Attack1 Animation 结尾 触发事件

    private void CheckForDashInput()
    {

        if (Input.GetKeyDown(KeyCode.LeftShift) && SkillManager.instance.dash.CanUseSkill())        // 仅执行了DashSkill的计时器部分
        {
            dashDir = Input.GetAxisRaw("Horizontal");

            if (dashDir == 0)
                dashDir = transform.localScale.x;

            stateMachine.ChangeState(dashState);
        }
    }

    public override void Die()
    {
        base.Die();

        stateMachine.ChangeState(deadState);
    }
}
