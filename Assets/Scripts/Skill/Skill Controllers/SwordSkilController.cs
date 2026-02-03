using System;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class SwordSkilController : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    private CircleCollider2D cd;
    private Player player;

    private bool canRotate = true;
    private bool isReturning;           // 是否正在回收剑
    private float returnSpeed = 18f;    // 回收剑的速度

    [Header("Bounce Info")]
    private bool isBouncing;
    private int countOfBounce;        // 反弹次数 - 用于控制剑的反弹次数
    private List<Transform> enemyTarget = new List<Transform>();
    private int targetIndex = 0;
    private float bounceSpeed;

    [Header("Pierce Info")]
    private int countOfPierce;          // 穿透敌人个数 - 用于控制剑的穿透次数
    private bool isPiercing;            // 是否为穿透状态 - 用于控制剑的穿透逻辑

    [Header("Spin Info")]
    [SerializeField] private float maxTravelDistance;         // 最大飞行距离
    [SerializeField] private float spinDuration;
    [SerializeField] private float spinTimer;
    [SerializeField] private bool wasStopped;
    private bool isSpinning;

    [Header("Hit Info")]
    private float hitTimer;                         
    [SerializeField] private float hitCoolDown = 0.15f;              // Spin的攻击时间间隔；
    [SerializeField] private float freezeTimeDuration;

    [Header("监听")]
    [SerializeField] private SkillUnlockSO timeStopUnlockEvent;
    public bool canTimeStop;

    private void Awake()
    {
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        cd = GetComponent<CircleCollider2D>();
    }

    private void OnEnable() => timeStopUnlockEvent.OnEventRaised += timeStopEvent;
    
    private void timeStopEvent() => canTimeStop = true;
    
    private void OnDisable() => timeStopUnlockEvent.OnEventRaised -= timeStopEvent;
    

    private void DestroyMe()
    {
        Destroy(gameObject);          // 销毁剑物体   
    }

    public void SetUpSword(Vector2 _dir, float _gravityScale, Player _player,float _freezeTimeDuration,float _returnSpeed)
    {
        rb.velocity = _dir;
        rb.gravityScale = _gravityScale;
        player = _player;                                  // （在技能处 - SwordPrefab）得到全局的玩家引用 - 目的是得到玩家位置 - 回收剑时使用
        returnSpeed = _returnSpeed;                       // 设置回收速度 - 用于回收剑时的移动速度

        freezeTimeDuration = _freezeTimeDuration;         // 设置冻结时间 - 用于击中敌人时的冻结效果

        anim.SetBool("Rotation", true);
    }

    public void SetUpBounce(bool _isBouncing,int _countOfBounces,float _bounceSpeed)
    {
        isBouncing = _isBouncing;                         // 设置是否为反弹状态
        countOfBounce = _countOfBounces;                  // 设置反弹次数
        bounceSpeed = _bounceSpeed;                       // 设置反弹速度
    }

    public void SetUpPierce(bool _isPiercing,int _countOfPierce)
    {
        isPiercing = _isPiercing;
        countOfPierce = _countOfPierce;                  // 设置穿透次数
    }

    public void SetUpSpin(bool _isSpinning, float _maxTravelDistance, float _spinDuration)
    {
        isSpinning = _isSpinning;
        maxTravelDistance = _maxTravelDistance;         
        spinDuration = _spinDuration;                   
    }

    public void ReturnSword()
    {
        isReturning = true;                                       // 设置为回收状态
        rb.isKinematic = false;                                   // 切换为非运动学模式，恢复物理模拟
        transform.parent = null;                                  // 取消剑物体的父物体关系，恢复独立状态
    }

    private void Update()
    {
        if (canRotate)
            transform.right = rb.velocity;

        if (isReturning)
        {
            transform.position = Vector2.MoveTowards(transform.position, player.transform.position, returnSpeed * Time.deltaTime);

            if (Vector2.Distance(transform.position, player.transform.position) < 1)
                player.ClearTheSword();          // 执行Destroy；

        }

        SpinLogic();

        BounceLogic();

        Invoke("DestroyMe", 7f);            // 设置一个延时销毁，防止剑物体在场景中存在过久
    }

    private void SpinLogic()
    {
        if (isSpinning)
        {
            if (Vector2.Distance(transform.position, player.transform.position) > maxTravelDistance && !wasStopped)
            {
                wasStopped = true;                                               // 如果剑飞行距离超过最大距离，设置为停止状态
                rb.constraints = RigidbodyConstraints2D.FreezePosition;          // 冻结位置
                spinTimer = spinDuration;
            }

            if (wasStopped)
            {
                spinTimer -= Time.deltaTime;                                  // 减少旋转计时器

                if (spinTimer <= 0)
                {
                    isSpinning = false;                                  // 停止旋转状态
                    isReturning = true;                                  // 开始回收剑
                }

                hitTimer -= Time.deltaTime;

                if (hitTimer < 0)
                {
                    hitTimer = hitCoolDown;                     // 重置计时器

                    Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 1f); // 检测sword周围的碰撞物体

                    foreach (var hit in colliders)
                    {
                        if (hit.GetComponent<Enemy>() != null)
                        {
                            SwordSkillDamage(hit.GetComponent<Enemy>());
                        }
                    }
                }
            }
        }
    }

    private void BounceLogic()
    {
        if (isBouncing && enemyTarget.Count > 0)
        {
            transform.position = Vector2.MoveTowards(transform.position, enemyTarget[targetIndex].position, bounceSpeed * Time.deltaTime);
            if (Vector2.Distance(transform.position, enemyTarget[targetIndex].position) < 0.1f)
            {
                SwordSkillDamage(enemyTarget[targetIndex].GetComponent<Enemy>());
                targetIndex++;
                countOfBounce--;

                if (countOfBounce <= 0)
                {
                    isBouncing = false;          // 反弹次数用完后，停止反弹
                    isReturning = true;          // 开始回收剑
                }

                if (targetIndex >= enemyTarget.Count)
                    targetIndex = 0;               // 重置目标索引 - 循环反弹
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Add enemy to list - Bounce Logic
        if (collision.GetComponent<Enemy>() != null)
        {
            if (isBouncing && enemyTarget.Count <= 0)
            {
                Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 10f);

                foreach(var hit in colliders)
                {
                    if(hit.GetComponent<Enemy>() != null)
                        enemyTarget.Add(hit.transform);
                }
            }
        }

        // freeze logic
        if (collision.GetComponent<Enemy>() != null)
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            
            SwordSkillDamage(enemy);
        }

        StuckIn(collision);

    }

    // Sword Damage Logic
    private void SwordSkillDamage(Enemy enemy)
    {
        //enemy.DamageVisualEffect();
        player.stats.DoDamage(enemy.GetComponent<CharacterStats>());

        // 技能树Sword 平行分支 - Time Stop
        if(canTimeStop)
            enemy.FreezeTimeFor(0.7f);
        //enemy.StartCoroutine("FreezeTimeCoroutine", 0.7f);            // 击中敌人后，冻结敌人0.7秒

        ItemData_Equipment equipedAmulet = Inventory.instance.GetEquipment(EquipmentType.Amulet);

        if (equipedAmulet != null)
            equipedAmulet.ExecuteItemEffect(enemy.transform);     // 执行护身符的效果             
    }

    private void StuckIn(Collider2D collision)
    {

        if (countOfPierce > 0 && collision.GetComponent<Enemy>() != null)
        {
            countOfPierce--;                                      // 减少穿透次数
            return;
        }

        if (isSpinning)
            return;

        // Sword Stuck States
        canRotate = false;
        cd.enabled = false;

        rb.isKinematic = true;                                  // 切换为运动学模式，停止物理模拟
        rb.constraints = RigidbodyConstraints2D.FreezeAll;      // 冻结所有运动，防止物体继续移动

        if (isBouncing && enemyTarget.Count > 1)
            return;                                             // 如果是反弹状态，直接返回 - 不执行后续逻辑

        anim.SetBool("Rotation", false);                        // 停止旋转动画
        transform.parent = collision.transform;                 // 将剑物体设置为碰撞物体的子物体，保持位置不变 - 粘在墙/敌人/地面上

    }
}
