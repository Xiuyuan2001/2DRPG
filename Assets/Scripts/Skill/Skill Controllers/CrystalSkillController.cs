using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CrystalSkillController : MonoBehaviour
{
    private Animator anim => GetComponent<Animator>();
    private CircleCollider2D cc => GetComponent<CircleCollider2D>();

    private float crystalExistTimer;

    private bool canExplode;
    private bool canMove;
    private float moveSpeed;

    private bool canGrow;
    private float growSpeed = 5f;

    private Transform closetEnemy;
    private Player player;

    public void SetUpCrystal(float _crystalDuration, bool _canExplode, bool _canMove, float _moveSpeed,Transform _closetEnemy,Player _player)
    {
        crystalExistTimer = _crystalDuration;
        canExplode = _canExplode;
        canMove = _canMove;
        moveSpeed = _moveSpeed;
        closetEnemy = _closetEnemy;
        player = _player;
    }

    private void Update()
    {
        crystalExistTimer -= Time.deltaTime;

        if (crystalExistTimer <= 0)
        {
            FinishCrystal();
        }

        if (canGrow)
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(3, 3), growSpeed * Time.deltaTime);

        if (canMove) 
        {
            if (closetEnemy != null)
            {
                Vector3 direction = (closetEnemy.position - transform.position).normalized;
                transform.position += direction * moveSpeed * Time.deltaTime;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.GetComponent<Enemy>())
            FinishCrystal();
        
    }

    public void FinishCrystal()
    {
        if (canExplode)
        {
            canGrow = true;                 // 开始生长水晶
            anim.SetTrigger("Explode");  // 播放爆炸动画
        }
        else
        {
            DestroyCrystal();
        }
    }

    // explosion damage - do magic damage here
    public void AnimationExplodeEvent()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, cc.radius); // 检测范围内的敌人

        foreach(var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                player.stats.DoMagicDamage(hit.GetComponent<CharacterStats>());

                ItemData_Equipment equipedAmulet = Inventory.instance.GetEquipment(EquipmentType.Amulet);

                if (equipedAmulet != null)
                    equipedAmulet.ExecuteItemEffect(hit.transform);     // 执行护身符的效果                
            }
        }
    }

    public void DestroyCrystal() => Destroy(gameObject);                // 销毁水晶技能物体

}
