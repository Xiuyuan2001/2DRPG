using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloneSkill : Skill
{
    [Header("Clone Info")]
    [SerializeField] private float cloneDuration;                   // 克隆持续时间
    [SerializeField] private GameObject clonePrefab;
    [SerializeField] private bool canAttack;                        // 可以联系技能树 - 学习之后 true 否则为 false - 实现clone攻击功能；

    [SerializeField] private bool createCloneOnDashStart;           // 是否在冲刺开始时创建克隆
    [SerializeField] private bool createCloneOnDashEnd;             // 是否在冲刺结束时创建克隆

    [SerializeField] private bool canCreateCloneOnCounterAttack;    // 是否能在反击时创建克隆
    [SerializeField] private bool canDuplicateClone;                // 是否可以克隆克隆 - 有概率复制克隆；      

    [Header("监听")]
    public SkillUnlockSO cloneOnStartUnlockEvent;
    public SkillUnlockSO cloneOnEndUnlockEvent;
    public SkillUnlockSO cloneOnCounterAttackUnlockEvent;

    private void OnEnable()
    {
        cloneOnStartUnlockEvent.OnEventRaised += canCloneOnStartEvent;
        cloneOnEndUnlockEvent.OnEventRaised += canCloneOnEndEvent;
        cloneOnCounterAttackUnlockEvent.OnEventRaised += canCloneOnCounterAttackEvent;
    }

    private void canCloneOnCounterAttackEvent() => canCreateCloneOnCounterAttack = true;

    private void canCloneOnEndEvent() => createCloneOnDashEnd = true;

    private void canCloneOnStartEvent() => createCloneOnDashStart = true;


    private void OnDisable()
    {
        cloneOnStartUnlockEvent.OnEventRaised -= canCloneOnStartEvent;
        cloneOnEndUnlockEvent.OnEventRaised -= canCloneOnEndEvent;
        cloneOnCounterAttackUnlockEvent.OnEventRaised -= canCloneOnCounterAttackEvent;
    }


    public void CreateClone(Transform _clonePosition,Vector3 _offset)
    {
        GameObject newClone = Instantiate(clonePrefab);                           // 利用prefab实例化一个克隆

        newClone.GetComponent<CloneSkillController>().SetUpClone(_clonePosition,cloneDuration,canAttack,_offset,FindClosetEnemy(_clonePosition),canDuplicateClone,player); // 设置新克隆的位置
    }

    public void CreateCloneOnStart()
    {
        if (createCloneOnDashStart)
            CreateClone(player.transform, Vector3.zero);
    }

    public void CreateCloneOnEnd()
    {
        if (createCloneOnDashEnd)
            CreateClone(player.transform, Vector3.zero);
    }

    public void CreateCloneOnCounterAttack(Transform _attackTarget)
    {
        if (canCreateCloneOnCounterAttack)
            StartCoroutine(CreateCloneWithDelay(_attackTarget, new Vector3(2 * player.transform.localScale.x, 0)));
    }

    public IEnumerator CreateCloneWithDelay(Transform _attackTarget,Vector3 _offset)
    {
        yield return new WaitForSeconds(0.4f);
            CreateClone(_attackTarget, _offset);  // 反击时产生一个克隆进行攻击；
    }
}
