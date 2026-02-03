using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 挂载在BlackHole上 - 
public class BlackholeSkillController : MonoBehaviour
{
    [SerializeField] private GameObject hotKeyPrefab;
    [SerializeField] private List<KeyCode> keyCodeList;

    public float maxSize;
    public float growSpeed;
    public bool canGrow = true;
    public bool canShrink;
    public float shrinkSpeed;
    private float blackholeTimer;                   // 黑洞技能持续时间

    private bool canCreateHotKey = true;
    private bool cloneAttackReleased;
    public int amountOfAttacks = 4;
    public float cloneAttackCooldown = 0.3f;
    public float cloneAttackTimer;                  // 克隆攻击冷却时间

    private bool playerCanDisappear;

    private List<Transform> targets = new List<Transform>();
    private List<GameObject> hotKeys = new List<GameObject>();              // 用于存储生成的热键提示

    public bool playerCanExitState;

    public void SetupBlackhole(float _maxSize, float _growSpeed,float _shrinkSpeed,int _amountOfAttacks,float _cloneAttackCooldown,float _blackholeDuration)
    {
        maxSize = _maxSize; 
        growSpeed = _growSpeed;
        shrinkSpeed = _shrinkSpeed;
        amountOfAttacks = _amountOfAttacks;
        cloneAttackCooldown = _cloneAttackCooldown;

        blackholeTimer = _blackholeDuration;           
    }

    private void Update()
    {
        cloneAttackTimer -= Time.deltaTime;
        blackholeTimer -= Time.deltaTime;

        if(blackholeTimer <= 0)
        {
            blackholeTimer = Mathf.Infinity;        // 黑洞技能持续时间结束后，设置为无限大，防止继续执行

            if (targets.Count > 0)                   // 黑洞技能结束时，已经按下qte
               ReleaseCloneAttack();
            else
               FinishBlackholeAbility();      
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            ReleaseCloneAttack();
        }

        if (cloneAttackTimer <= 0 && cloneAttackReleased && amountOfAttacks > 0)
        {
            cloneAttackTimer = cloneAttackCooldown;
        
            int radomIndex = Random.Range(0, targets.Count);                     // 从目标列表中随机选择一个敌人

            float xOffset;

            if (Random.Range(0, 100) > 50)                                      // 50%的概率选择正方向或负方向 - 左右生成克隆
                xOffset = 2;
            else
                xOffset = -2;

            SkillManager.instance.clone.CreateClone(targets[radomIndex],new Vector3(xOffset,0));        // 让技能管理器创建一个克隆，克隆位置为随机选择的敌人位置

            amountOfAttacks--;

            if (amountOfAttacks <= 0)
            {
                Invoke("FinishBlackholeAbility", 0.5f); // 延迟0.5秒后结束黑洞技能
            }
        }


        if (canGrow && !canShrink)
        {
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(maxSize, maxSize), growSpeed * Time.deltaTime);       //Vector2.Lerp(a,b,t)  在向量 a 与 b 之间按 t 进行线性插值
        }

        if(canShrink)
        {
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(-1, -1), shrinkSpeed * Time.deltaTime);  // 缩小到0

            if(transform.localScale.x < 0)
               Destroy(gameObject);  
        }
    }

    private void FinishBlackholeAbility()
    {
        DestroyHotKeys();                                               // 销毁所有热键提示
        playerCanExitState = true;                                          
        //PlayerManager.instance.player.ExitBlackHoleAbility();                 // 改变玩家状态为airState

        
        PlayerManager.instance.player.MakeTransparent(false);              // 让玩家变回不透明(出现效果)
    
        cloneAttackReleased = false;
        canShrink = true;
    }

    private void ReleaseCloneAttack()
    {
        if (targets.Count <= 0)
            return;

        //playerCanDisappear = true;

        canCreateHotKey = false;
        cloneAttackReleased = true;
        DestroyHotKeys();                                               // 按下R键后销毁所有热键提示

        if(playerCanDisappear)                                          // 修复多次按下R键导致玩家变透明的问题
        {
            playerCanDisappear = false;
            PlayerManager.instance.player.MakeTransparent(true);               // 让玩家变透明(消失效果)
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.GetComponent<Enemy>() != null)
        {
            collision.GetComponent<Enemy>().FreezeTime(true);               // 如果碰撞的物体是敌人，则冻结时间

            CreateHotKey(collision);

        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.GetComponent<Enemy>() != null)
        {
            collision.GetComponent<Enemy>().FreezeTime(false);              // 如果碰撞的物体是敌人，则解冻时间
        }
    }

    private void CreateHotKey(Collider2D collision)
    {
        if (keyCodeList.Count <= 0)
        {
            Debug.Log("Not enough hot keys in Keycode List");
            return;
        }

        if (cloneAttackReleased)          // 如果已经触发攻击，则不再创建新的热键提示
            return;

        if (!canCreateHotKey)
            return;

        GameObject newHotKey = Instantiate(hotKeyPrefab, collision.transform.position + new Vector3(0, 2), Quaternion.identity);  // 在敌人位置生成一个新的热键提示

        KeyCode chosenKey = keyCodeList[Random.Range(0, keyCodeList.Count)];

        BlackholeHotKeyController newHotKeyScript = newHotKey.GetComponent<BlackholeHotKeyController>();  // 获取新热键提示的脚本组件

        newHotKeyScript.SetMyHotKey(chosenKey, collision.transform, this);

        hotKeys.Add(newHotKey);  // 将新热键提示添加到热键列表中
    }

    public void AddEnemyToList(Transform myEnemy) => targets.Add(myEnemy);

    private void DestroyHotKeys()
    {
        if (hotKeys.Count <= 0)
            return;

        foreach (GameObject hotKey in hotKeys)
        {
            Destroy(hotKey);
        }
    }
}
