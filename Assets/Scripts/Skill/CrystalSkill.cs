using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrystalSkill : Skill
{
    [SerializeField] private GameObject crystalPrefab;
    [SerializeField] private float crystalDuration;
    private GameObject currentCrystal;

    [Header("Crystal Mirage")]
    [SerializeField] private bool cloneInseadOfCrystal;            // 是否使用克隆技能代替水晶技能 - Skill Tree - Crystal Trace Back

    [Header("Explosive Crystal")]
    [SerializeField] private bool canExplode;           // Skill Tree - Crystal Explosion - Explosive Crystal

    [Header("Moving Crystal")]
    [SerializeField] private bool canMoveToEnemy;       // Skill Tree - Crystal Destruction - Auto Follow
    [SerializeField] private float moveSpeed;

    [Header("Multi stacking crystal")]
    [SerializeField] private bool canUseMultiStack;                     // 是否可以使用多重水晶技能分支 - Skill Tree - Multiple Crystals
    [SerializeField] private int amountOfStacks;                        // 多重水晶的数量
    [SerializeField] private float multiStackCooldown;                  // 多重水晶的冷却时间
    [SerializeField] private float useTimeWindow;                       // 使用多重水晶的时间窗口 - 使用第一个水晶后开始计时，超时后进入cd
    [SerializeField] private List<GameObject> crystalLeft = new List<GameObject>(); // 存储剩余多重水晶的列表

    [Header("监听")]
    [SerializeField] private SkillUnlockSO basicCrystalEvnet;           // unlock(bool) 控制水晶技能的基础解锁
    [SerializeField] private SkillUnlockSO traceBackUnlcokEvent;
    [SerializeField] private SkillUnlockSO explosiveCrystalUnlockEvent;
    [SerializeField] private SkillUnlockSO crystalDestructionUnlockEvent;
    [SerializeField] private SkillUnlockSO multiCrystalUnlockEvent;

    private void OnEnable()
    {
        basicCrystalEvnet.OnEventRaised += basicCrystalEvent;
        traceBackUnlcokEvent.OnEventRaised += traceBackEvnet;
        explosiveCrystalUnlockEvent.OnEventRaised += explosiveCrystalEvent;
        crystalDestructionUnlockEvent.OnEventRaised += crystalDestructionEvent;
        multiCrystalUnlockEvent.OnEventRaised += multiCrystalEvent;
    }

    private void basicCrystalEvent()
    {
        unlocked = true;
        canExplode= false;
        canMoveToEnemy = false;
        canUseMultiStack = false;
    }

    private void explosiveCrystalEvent()
    {
        canExplode = true;
        canMoveToEnemy = true;
        canUseMultiStack = false;
    }

    private void traceBackEvnet()
    {
        cloneInseadOfCrystal = true;
        canUseMultiStack = false;
        canExplode = false;
        canMoveToEnemy = false;
    }

    private void crystalDestructionEvent()
    {
        canMoveToEnemy = true;
        canExplode = true;
        canUseMultiStack = false;
        cloneInseadOfCrystal = false;
    }

    private void multiCrystalEvent()
    {
        canExplode = true;
        canUseMultiStack = true;
        canMoveToEnemy = true;
        cloneInseadOfCrystal = false;
    }


    private void OnDisable()
    {
        basicCrystalEvnet.OnEventRaised -= basicCrystalEvent;
        traceBackUnlcokEvent.OnEventRaised -= traceBackEvnet;
        explosiveCrystalUnlockEvent.OnEventRaised -= explosiveCrystalEvent;
        crystalDestructionUnlockEvent.OnEventRaised -= crystalDestructionEvent;
        multiCrystalUnlockEvent.OnEventRaised -= multiCrystalEvent;
    }

    public override void UseSkill()
    {
        base.UseSkill();

        if (CanUseMultiCrystal())
            return;

        if (currentCrystal == null)
        {
            currentCrystal = Instantiate(crystalPrefab, PlayerManager.instance.player.transform.position, Quaternion.identity);
            currentCrystal.SetActive(true);

            CrystalSkillController currentCrystalScrit = currentCrystal.GetComponent<CrystalSkillController>();

            // 传入参数，设置水晶属性
            currentCrystalScrit.SetUpCrystal(crystalDuration,canExplode, canMoveToEnemy, moveSpeed,FindClosetEnemy(currentCrystal.transform),player);
        }
        else
        {
            if (canMoveToEnemy)     // 如果水晶处于可移动技能分支，则禁用传送分支；
                return;

            Vector2 playerPos = player.transform.position;
            player.transform.position = currentCrystal.transform.position;                          // 如果水晶已经存在，则将玩家位置设置为水晶位置
            currentCrystal.transform.position = playerPos;                                          // 如果水晶已经存在，则将其位置设置为玩家位置 - 交换玩家和水晶的位置

            if (cloneInseadOfCrystal)
            {
                SkillManager.instance.clone.CreateClone(currentCrystal.transform, Vector3.zero);    // 使用克隆技能代替水晶技能
                Destroy(currentCrystal);
            }
            else
            {
                currentCrystal.GetComponent<CrystalSkillController>()?.FinishCrystal();
            }

        }
    }

    private bool CanUseMultiCrystal()
    { 
        if(canUseMultiStack)
        {
            //respawn crystal if there are no crystals left
            if (crystalLeft.Count > 0)
            { 
                if (crystalLeft.Count == amountOfStacks)
                    Invoke("ResetAbility", useTimeWindow);      //  使用第一个水晶后开始计时，超时后进入cd

                cooldown = 0;

                GameObject crystalToSpawn = crystalLeft[crystalLeft.Count - 1];
                GameObject newCrystal = Instantiate(crystalToSpawn, PlayerManager.instance.player.transform.position, Quaternion.identity);     // 选中最后一个水晶进行实例化

                crystalLeft.Remove(crystalToSpawn);

                newCrystal.GetComponent<CrystalSkillController>().SetUpCrystal(crystalDuration, canExplode, canMoveToEnemy, moveSpeed, FindClosetEnemy(newCrystal.transform),player);
            
                if(crystalLeft.Count <= 0)
                {
                    cooldown = multiStackCooldown;
                    RefillCrystal();
                }

                return true;
            }

        }

        return false;
    }

    private void RefillCrystal()
    {
        int amountToAdd = amountOfStacks - crystalLeft.Count;

        for (int i = 0; i < amountToAdd; i++)
        {
            crystalLeft.Add(crystalPrefab);
        }
    }

    private void ResetAbility()
    {
        if (cooldownTimer > 0)          // 不希望双倍重置
            return;

        cooldownTimer = multiStackCooldown;
        RefillCrystal();
    }
}


