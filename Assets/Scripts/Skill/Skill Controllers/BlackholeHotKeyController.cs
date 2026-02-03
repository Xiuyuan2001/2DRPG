using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


// 挂载在BlackHoleHotKey上 - TextMeshPro
public class BlackholeHotKeyController : MonoBehaviour
{
    private SpriteRenderer sr;
    private KeyCode myHotKey;
    private TextMeshProUGUI myText;

    private Transform myEnemy;
    private BlackholeSkillController blackhole;
    public void SetMyHotKey(KeyCode _myHotKey,Transform _myEnemy,BlackholeSkillController _blackhole)
    {
        sr = GetComponent<SpriteRenderer>();
        myText = GetComponentInChildren<TextMeshProUGUI>();
        myEnemy = _myEnemy;
        blackhole = _blackhole;

        myHotKey = _myHotKey;
        myText.text = myHotKey.ToString();
    }

    private void Update()
    {
        if (Input.GetKeyDown(myHotKey))
        {
            blackhole.AddEnemyToList(myEnemy);                 // 将敌人添加到黑洞技能控制器的目标列表中

            sr.color = Color.clear;                         
            myText.color = Color.clear;                     // 按下热键后将文本颜色设置为透明(消失效果)
        }
    }
}
     
