using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStats : CharacterStats
{
    Enemy enemy;

    private ItemDrop itemDropSystem;

    [Header("Level Details")]
    [SerializeField] private int level = 1;

    [Range(0f,1f)]
    [SerializeField] private float percentageModifiers = 0.4f;          

    protected override void Awake()
    {
        ApplyLevelModifiers();

        base.Awake();

        enemy = GetComponent<Enemy>();
        itemDropSystem = GetComponent<ItemDrop>();
    }

    private void ApplyLevelModifiers()
    {
        Modify(strength);
        Modify(agility);
        Modify(intelligence);
        Modify(vitality);

        Modify(damage);
        Modify(criticalChance);
        Modify(criticalPower);

        Modify(maxHealth);
        Modify(armor);
        Modify(evision);
        Modify(magicResistance);
    
        Modify(fireDamage);
        Modify(iceDamage);
        Modify(lightningDamage);
    }

    private void Modify(Stat _stat)
    {
        // 用于敌人属性的成长 - 每升一级（for循环），属性按百分比增长
        for (int i = 1;i < level;i++)
        {
            float modifiers = _stat.GetValue() * percentageModifiers;

            _stat.AddModifier(Mathf.RoundToInt(modifiers));
        }
    }

    public override void TakeDamage(int _damage)
    {
        base.TakeDamage(_damage);
    }

    public override void Die()
    {
        base.Die();

        enemy.Die();                    // -> Entity -> Enemy -> EnemySkeleton

        itemDropSystem.GenerateDrop();   // 生成掉落物品
    }
}
