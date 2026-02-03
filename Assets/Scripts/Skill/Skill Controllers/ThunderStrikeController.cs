using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThunderStrikeController : MonoBehaviour
{
    [SerializeField] private CharacterStats targetStats;
    [SerializeField] private float speed;
    private int damage;

    private Animator anim;
    private bool triggered;

    private void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }

    public void SetUp(int _damage,CharacterStats _targetStats)
    {
        damage = _damage;
        targetStats = _targetStats;
    }

    private void Update()
    {
        if (!targetStats)
            return;

        if (triggered)
            return;

        transform.position = Vector2.MoveTowards(transform.position, targetStats.transform.position, speed * Time.deltaTime);
        transform.right = transform.position - targetStats.transform.position;

        if (Vector2.Distance(transform.position,targetStats.transform.position) < 0.1f)
        {
            anim.transform.localPosition = new Vector3(0, 0.5f);
            anim.transform.localRotation = Quaternion.identity;         // 重置旋转

            transform.localRotation = Quaternion.identity;
            transform.localScale = new Vector3(3,3);                    // 调整缩放

            Invoke("DamageAndDestroy", 0.2f);
            triggered = true;
            anim.SetTrigger("Hit");
        }
    }

    private void DamageAndDestroy()
    {
        targetStats.ApplyShock(true);           // 传递shock状态
        targetStats.TakeDamage(damage);
        Destroy(gameObject, 0.4f);
    }
}
