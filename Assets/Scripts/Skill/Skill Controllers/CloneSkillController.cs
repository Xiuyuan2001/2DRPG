using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloneSkillController : MonoBehaviour
{
    private SpriteRenderer sr;
    private Animator anim;
    private Player player;

    [SerializeField] private float colorLosingSpeed; // 每秒减少的透明度

    private float cloneTimer;
    private float cloneDuration;

    [SerializeField] private Transform attackCheck;
    [SerializeField] private float attackCheckRadius = 0.8f; // 攻击范围半径

    private Transform closetEnemy;
    private bool canDuplicate;

    private int facingDir = 1;

    private void Awake()
    {
        sr= GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        cloneTimer = cloneDuration;
    }

    private void Update()
    {
        cloneTimer -= Time.deltaTime;

        if(cloneTimer < 0)
        {
            sr.color = new Color(1, 1, 1, sr.color.a - (Time.deltaTime * colorLosingSpeed));
        }

        if(sr.color.a <= 0)
            Destroy(gameObject);        // 克隆消失后销毁
    }

    public void SetUpClone(Transform _newTransform, float _cloneDuration, bool _canAttack, Vector3 _offset, Transform _closetEnemy, bool _canDuplicate,Player _player)
    {
        if (_canAttack)
            anim.SetInteger("AttackNumber", Random.Range(1, 4));
        
        closetEnemy = _closetEnemy;               // 传入寻找到的最近的敌人
        transform.position = _newTransform.position + _offset;
        FaceClosestTarget();
        cloneDuration = _cloneDuration;
        canDuplicate = _canDuplicate;
        player = _player;
    }

    private void AnimationTrigger()
    {
        cloneTimer = -1f;      // 此AnimationEvent在攻击动画结束时触发 - 直接设置为-1 -> 触发 if(cloneTimer < 0) 使克隆开始消失；
    }
 
    public virtual void AttackTrigger()         // 挂载在攻击动画关键帧上 - 每一个克隆攻击动画的关键帧都调用这个函数
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(attackCheck.position, attackCheckRadius);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>())
            {
                //hit.GetComponent<Enemy>().DamageVisualEffect();
                player.stats.DoDamage(hit.GetComponent<CharacterStats>());

                if(canDuplicate)
                {
                    if (Random.Range(0, 100) < 35)
                    {
                        SkillManager.instance.clone.CreateClone(hit.transform,new Vector3(2f * facingDir,0));       // 35%概率再次产生一个克隆 - 套娃
                    }
                }
            }
        }
    }

    private void FaceClosestTarget()
    {
        //Collider2D[] colliders = Physics2D.OverlapCircleAll(attackCheck.position, 25);

        //float closestDistance = Mathf.Infinity;

        //foreach (var hit in colliders)
        //{
        //    if (hit.GetComponent<Enemy>() != null)
        //    {
        //        float distance = Vector2.Distance(transform.position, hit.transform.position);
        //        if (distance < closestDistance)
        //        {
        //            closestDistance = distance;
        //        }
        //    }
        //}

        int direction = closetEnemy.transform.position.x - transform.position.x >= 0 ? 1 : -1;
        facingDir *= direction; // 反转方向
        transform.localScale = new Vector3(transform.localScale.x * direction, transform.localScale.y); // 根据方向翻转克隆
    }
   

}
