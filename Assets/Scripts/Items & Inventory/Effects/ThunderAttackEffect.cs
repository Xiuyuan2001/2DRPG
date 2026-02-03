using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Thunder Attack Effect", menuName = "Data/Item Effect/Thunder Attack")]
public class ThunderAttackEffect : ItemEffect
{

    [SerializeField] private GameObject thunderAttackPrefab;

    public override void ExecuteEffect(Transform _enemyPosition)
    {
        // 注意thunderAttackPrefab预制体的transform位置要在中心点，否则生成位置会有偏差
        GameObject newThunder = Instantiate(thunderAttackPrefab,_enemyPosition.position,Quaternion.identity);     // 在敌人位置生成雷击预制体

        Destroy(newThunder, 1f);
       
    }
}
