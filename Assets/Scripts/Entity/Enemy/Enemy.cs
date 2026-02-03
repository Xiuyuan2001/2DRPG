using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Entity
{
    [SerializeField] protected LayerMask playerLayer;
    
    [Header("Move Info")]
    public float moveSpeed = 0.2f;
    public float idleTime = 1;                  // Flip后静止时间
    public float battleTime;                    // 处于战斗的时间
    public float defultSpeed;

    [Header("Attack Info")]
    public Transform sightCheck;
    public float attackDistance;
    public float attackCooldown;
    [HideInInspector] public float lastTimeAttacked;

    [Header("Stunned Info")]
    public float stunnedDuration;
    public Vector2 stunnedDir;
    protected bool canBeStunned;                            // 运用动画事件的方式 - 从某frame开始可以被击晕 到 某frame结束不能被击晕
    [SerializeField] protected GameObject counterImage;     // 提示可反击的图标

    public EnemyStateMachine stateMachine { get; private set; }

    public string lastAnimBoolName {  get; private set; }

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new EnemyStateMachine();

        defultSpeed = moveSpeed;                            // 记录初始速度 - 用于恢复速度

    }


    protected override void Update()
    {
        base.Update();
        stateMachine.currentState.Update();

    }

    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        base.SlowEntityBy(_slowPercentage, _slowDuration);

        moveSpeed *= (1 - _slowPercentage);
        anim.speed *= (1 - _slowPercentage);

        Invoke("ReturnDefaultSpeed", _slowDuration);
    }

    public override void ReturnDefaultSpeed()
    {
        base.ReturnDefaultSpeed();

        moveSpeed = defultSpeed;
    }

    // Enemy死亡时获得上一个正在进行的动画名称 - 停止
    public virtual void AssignLastAnimBoolName(string _animBoolName)
    {
        lastAnimBoolName = _animBoolName;
    }

    public virtual void FreezeTime(bool _isFreeze)
    {
        if (_isFreeze)
        {
            moveSpeed = 0f;
            anim.speed = 0f;
        }
        else
        {
            moveSpeed = defultSpeed;
            anim.speed = 1f;
        }
    }

    public virtual void FreezeTimeFor(float _seconds) => StartCoroutine(FreezeTimeCoroutine(_seconds));

    protected virtual IEnumerator FreezeTimeCoroutine(float _seconds)
    {
        FreezeTime(true);

        yield return new WaitForSeconds(_seconds);

        FreezeTime(false);
    }


    public virtual void AnimaitonTrigger() => stateMachine.currentState.AnimationFinishTrigger();
    public virtual RaycastHit2D IsPlayerDectected() => Physics2D.Raycast(wallCheck.position, Vector2.right * transform.localScale.x, 50, playerLayer);

    public virtual void OpenCounterAttackWindow()      // Frame - Start
    {
        canBeStunned = true;
        counterImage.SetActive(true);
    }
    
    public virtual void CloseCounterAttackWindow()      // Frame - End
    {
        canBeStunned = false;
        counterImage.SetActive(false);
    }

    public virtual bool CanBeStunned()      // 实际触发位置在 PlayerCounterAttackState 中 - 只有Player处于反击状态时才会调用此方法；
    { 
        if (canBeStunned)
        {
            CloseCounterAttackWindow();
            return true;
        }

        return false;
    }

    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();

        Gizmos.color = Color.red;

        Gizmos.DrawSphere(new Vector3(sightCheck.position.x + attackDistance * transform.localScale.x, sightCheck.position.y), 0.1f);
    }
}
