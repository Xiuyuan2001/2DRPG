using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackholeSkill : Skill
{
    [SerializeField] private GameObject blackholePrefab;

    [SerializeField] private float maxSize;
    [SerializeField] private float growSpeed;
    [SerializeField] private float shrinkSpeed;
    [SerializeField] private int amountOfAttacks;
    [SerializeField] private float cloneAttackCooldown;

    [SerializeField] private float blackholeDuration;            // 黑洞持续时间

    BlackholeSkillController currentBlackhole;

    public override bool CanUseSkill()
    {
        return base.CanUseSkill();
    }

    public override void UseSkill()
    {
        base.UseSkill();

        GameObject blackhole = Instantiate(blackholePrefab, player.transform.position, Quaternion.identity);

        currentBlackhole = blackhole.GetComponent<BlackholeSkillController>();           // 得到创建的黑洞的脚本组件

        currentBlackhole.SetupBlackhole(maxSize, growSpeed, shrinkSpeed, amountOfAttacks, cloneAttackCooldown, blackholeDuration);
    }

    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();
    }

    public bool SkillCompleted()
    {
        if (currentBlackhole == null)
            return false; 
        
        if(currentBlackhole.playerCanExitState)
        {
            currentBlackhole = null;
            return true;
        }
     
        return false;
    }
}
