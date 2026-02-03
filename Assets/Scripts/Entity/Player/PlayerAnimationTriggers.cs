using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 此项目中Animator是Player的子物体，所以需要此脚本 挂载在Animator上，来触发Player中的AnimationTrigger()方法；
public class PlayerAnimationTriggers : MonoBehaviour
{
    private Player player => GetComponentInParent<Player>();

    private void AnimationTrigger()
    {
        player.AnimaitonTrigger();
    }
    // PlayerAnimationTriggers/AnimationTrigger -> player.AnimationTrigger() -> stateMachine.currentState.AnimationFinishTrigger() ->
    // -> TriggerCalled = true -> (  PlayerPrimaryAttack || ... ) if(TriggerCalled) stateMachine.ChangeState(...);

    public virtual void AttackTrigger()         // 挂载在攻击动画关键帧上
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackCheckRadius);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>())
            {
                EnemyStats _target = hit.GetComponent<EnemyStats>();

                if(_target != null)
                    player.stats.DoDamage(_target);

                // 在hit处触发 - ( itemeffect - weapon effect ) --> inventory -> get weapon -> call item effect

                // 在 hit 处 - 获得玩家当前装备的武器，并调用其ItemEffect()方法 - 例如 雷击
                ItemData_Equipment weaponEquiped = Inventory.instance.GetEquipment(EquipmentType.Weapon);

                // weaponEquiped 可能为空 - 玩家可能没有装备武器 - 只有当 weaponEquiped 不为空时，才调用 ExecuteItemEffect()
                if (weaponEquiped != null)
                    weaponEquiped.ExecuteItemEffect(_target.transform);
            }
        }
    }

    private void ThrowSword()
    {
        SkillManager.instance.sword.CreateSword(); 
    }
}
