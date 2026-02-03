using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Ice And Fire Effect", menuName = "Data/Item Effect/Ice And Fire Attack")]
public class IceAndFireEffect : ItemEffect
{
    [SerializeField] private GameObject iceAndFirePrefab;
    [SerializeField] private Vector2 velocity;

    public override void ExecuteEffect(Transform _enemeyPosition)
    {
        Transform playerTrans = PlayerManager.instance.player.transform;

        bool thirdAttack = playerTrans.GetComponent<Player>().primaryAttack.comboCounter == 2;

        if (thirdAttack)
        {
            GameObject newIceAndFire = Instantiate(iceAndFirePrefab,_enemeyPosition.position,playerTrans.rotation);
            newIceAndFire.GetComponent<Rigidbody2D>().velocity = new Vector2(velocity.x * playerTrans.localScale.x, velocity.y);          // 根据玩家朝向设置速度朝向

            Destroy(newIceAndFire, 6f);
        }
    }
}
