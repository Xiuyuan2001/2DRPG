using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DashSkill : Skill
{
    [Header("¼àÌý")]
    public SkillUnlockSO dashUnlockEvent;

    private void OnEnable()
    {
        dashUnlockEvent.OnEventRaised += UnlockDashSkillEvent;
    }

    private void UnlockDashSkillEvent()
    {
        unlocked = true;
        Debug.Log("Dash Skill Unlocked!");
    }

    private void OnDisable()
    {
        dashUnlockEvent.OnEventRaised -= UnlockDashSkillEvent;
    }

    public override void UseSkill()
    {
        base.UseSkill();

        //Debug.Log("Created Clone Behind!");
    }

    protected override void Update()
    {
        base.Update();
    }
}
