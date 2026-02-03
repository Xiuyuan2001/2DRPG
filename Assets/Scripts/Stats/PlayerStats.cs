using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : CharacterStats
{
    private Player player;
    private PlayerItemDrop playerDrop;

    protected override void Awake()
    {
        base.Awake();
    
        player = GetComponent<Player>();

        playerDrop = GetComponent<PlayerItemDrop>();
    }

    public override void TakeDamage(int _damage)
    {
        base.TakeDamage(_damage);
    }

    public override void Die()
    {
        base.Die();

        player.Die();

        playerDrop.GenerateDrop();      // 生成掉落物
    }

    public override void DecreaseHealthBy(int _damage)
    {
        base.DecreaseHealthBy(_damage);

        ItemData_Equipment currentArmor = Inventory.instance.GetEquipment(EquipmentType.Armor);
        
        if(currentArmor != null)
            currentArmor.ExecuteItemEffect(player.transform);     // 收到伤害时 - 执行护甲的效果
    }
}


