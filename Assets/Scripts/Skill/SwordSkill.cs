using System;
using UnityEngine;

public enum SwordType 
{
    Regular,        // 普通剑
    Bounce,
    Pierce,
    Spin
}


public class SwordSkill : Skill
{
    public SwordType swordType = SwordType.Regular;

    [Header("Unlock Info")]
    public bool regular;
    public bool bounce;
    public bool pierce;
    public bool spin;

    [Header("Bounce Info")]
    [SerializeField] private int countOfBounce;          // 反弹次数 - 用于控制剑的反弹次数
    [SerializeField] private float bounceGravity;
    [SerializeField] private float bounceSpeed = 20f;          // 反弹速度 - 用于控制剑的反弹速度

    [Header("Pierce Info")]
    [SerializeField] private float pierceGravity;
    [SerializeField] private int countOfPierce;          // 穿透敌人个数 - 用于控制剑的穿透次数

    [Header("Spin Info")]
    [SerializeField] private float spinGravity = 1f;            // 旋转剑的重力
    [SerializeField] private float maxTravelDistance = 7f;      // 最大飞行距离
    [SerializeField] private float spinDuration = 4f;           // 旋转持续时间

    [Header("Skill Info")]
    [SerializeField] private GameObject swordPrefab;
    [SerializeField] private Vector2 launchForce;
    [SerializeField] private float swordGravity;
    [SerializeField] private float returnSpeed = 18f;

    [Header("Aim Dots")]
    [SerializeField] private int numberOfDots;
    [SerializeField] private float spaceBetweenDots;
    [SerializeField] private GameObject dotPrefab;
    [SerializeField] private Transform dotParent;       // 描点的父物体，用于组织层级和位置 - 所有描点都将作为这个物体的子物体

    [Header("Hit Info")]
    [SerializeField] private float freezeTimeDuration;

    [Header("监听")]
    [SerializeField] private SkillUnlockSO regularSwordUnlockEvent;
    [SerializeField] private SkillUnlockSO bounceSwordUnlockEvent;
    [SerializeField] private SkillUnlockSO pierceSwordUnlockEvent;
    [SerializeField] private SkillUnlockSO spinSwordUnlockEvent;

    private GameObject[] dots;                          // 储存描点的数组

    private Vector2 finalDir;

    protected override void Start()
    {
        base.Start();

        GenerateDots();

        SetUpGravity();
    }

    private void OnEnable()
    {
        regularSwordUnlockEvent.OnEventRaised += regularUnlockEvent;
        bounceSwordUnlockEvent.OnEventRaised += bounceUnlockEvent;
        pierceSwordUnlockEvent.OnEventRaised += pierceUnlockEvent;
        spinSwordUnlockEvent.OnEventRaised += spinUnlockEvent;
    }

    private void regularUnlockEvent()
    {
        unlocked = true;        // 解锁基础
        swordType = SwordType.Regular;
        regular = true;
        bounce = false;
        spin = false;
    }

    private void bounceUnlockEvent()
    {
        swordType = SwordType.Bounce;
        bounce = true;
        spin = false;
        regular = false;
    }


    private void spinUnlockEvent()
    {
        swordType = SwordType.Spin;
        spin = true;
        regular = false;
        bounce = false;
    }

    private void pierceUnlockEvent()
    { 
        swordType = SwordType.Pierce;
        pierce = true;
        spin = false;
        regular = false;
    }

    private void OnDisable()
    {
        regularSwordUnlockEvent.OnEventRaised -= regularUnlockEvent;
        bounceSwordUnlockEvent.OnEventRaised -= bounceUnlockEvent;
        pierceSwordUnlockEvent.OnEventRaised -= pierceUnlockEvent;
        spinSwordUnlockEvent.OnEventRaised -= spinUnlockEvent;
    }


    private void SetUpGravity()
    {
        if (swordType == SwordType.Bounce)
            swordGravity = bounceGravity;                             // 如果是反弹剑，设置重力为反弹重力
        else if (swordType == SwordType.Pierce)
            swordGravity = pierceGravity;                             // 如果是穿透剑，设置重力为穿透重力
        else if (swordType == SwordType.Spin)
            swordGravity = spinGravity;                               // 如果是旋转剑，设置重力为旋转重力

    }

    // 在Skill.cs中Create - 在Controller.cs中SetUp;
    public void CreateSword()
    {
        GameObject newSword = Instantiate(swordPrefab, player.transform.position, player.transform.rotation);    // 实例化一个新的剑物体
        SwordSkilController newSwordScript = newSword.GetComponent<SwordSkilController>();

        if(swordType == SwordType.Bounce && bounce)
            newSwordScript.SetUpBounce(true, countOfBounce,bounceSpeed);          // 设置为反弹状态，反弹次数为3次

        if (swordType == SwordType.Pierce && pierce)
            newSwordScript.SetUpPierce(true, countOfPierce);

        if (swordType == SwordType.Spin && spin) 
            newSwordScript.SetUpSpin(true,maxTravelDistance, spinDuration);  

        newSwordScript.SetUpSword(finalDir, swordGravity, player, freezeTimeDuration,returnSpeed);          // 传递 -> velocity , gravityScale;

        player.AssignNewSword(newSword);                              // 将新剑分配给玩家的sword变量 - 目的是让玩家只能扔出一把剑；

        DotActive(false);                                             // 已经创建了sword后 ，可以让描点消失
    }

    protected override void Update()
    {
        base.Update();
        finalDir = new Vector2(AimDirection().x * launchForce.x, AimDirection().y * launchForce.y);

        if (Input.GetKey(KeyCode.Mouse1))
        {
            for (int i = 0; i < dots.Length; i++)
            {
                dots[i].transform.position = DotsPostition(i * spaceBetweenDots);   // 先实例化所有的dots -> 都处于player.transform.position位置，再调整每个点的位置；
            }
        }
    }


    #region Aim Region
    public Vector2 AimDirection()
    {
        Vector2 playerPosition = player.transform.position;
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);    // 获取鼠标的世界坐标
        Vector2 direction = mousePosition - playerPosition;

        return direction.normalized;
    }

    public void DotActive(bool _isActive)
    {
        foreach (var dot in dots)
        {
            dot.SetActive(_isActive);
        }
    }

    private void GenerateDots()
    {
        dots = new GameObject[numberOfDots];

        for (int i = 0; i < numberOfDots; i++)
        {
            // Quaternion.identity 表示没有旋转;dotParent 是描点的父物体 - 所有描点都将作为这个物体的子物体
            dots[i] = Instantiate(dotPrefab, player.transform.position, Quaternion.identity, dotParent);
            dots[i].SetActive(false);
        }
    }

    private Vector2 DotsPostition(float t)          // t -> time -> actually is interval between dots
    {
        // 抛物线位置计算 -> (x + Vx * t , y + Vy * t + 0.5 * g * t^2 )
        Vector2 position = (Vector2)player.transform.position + new Vector2(
            AimDirection().x * launchForce.x,
            AimDirection().y * launchForce.y) * t + 0.5f * (Physics2D.gravity * swordGravity) * (t * t);

        return position;
    }

    #endregion
}
