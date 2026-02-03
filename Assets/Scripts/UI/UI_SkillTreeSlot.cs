using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_SkillTreeSlot : MonoBehaviour , IPointerEnterHandler , IPointerExitHandler , ISaveManager
{
    private UI ui;
    private Image skillImage;

    [SerializeField] private string skillName;                  // 手动设置
    [TextArea]
    [SerializeField] private string skillDescription;           // 手动设置
    [SerializeField] private Color lockedSkillColor;

    public bool unlocked;

    // 每个单独的Slot 都需要自行设置 shouldBeUnlocked & shouldBeLocked - 完成技能解锁逻辑
    [SerializeField] private UI_SkillTreeSlot[] shouldBeUnlocked;           // 前置条件
    [SerializeField] private UI_SkillTreeSlot[] shouldBeLocked;             // 同位约束

    [Header("广播")]
    public SkillUnlockSO skillUnlockSO;

    private void OnValidate()
    {
        gameObject.name = "SkillTreeSlot_UI - " + skillName;
    }

    private void Start()
    {
        skillImage = GetComponent<Image>();
        ui = GetComponentInParent<UI>();

        skillImage.color = lockedSkillColor;

        // 测试代码 - 点击 进行 解锁技能逻辑
        GetComponent<Button>().onClick.AddListener(() => UnlockSkillSlot());

        // 根据存档状态 初始化 解锁状态
        if (unlocked)
            UnlockSkillSlot();


    }

    public void UnlockSkillSlot()
    { 
        // 不能解锁 逻辑
        for (int i = 0; i < shouldBeUnlocked.Length; i++)
        {
            if (shouldBeUnlocked[i].unlocked == false)
            {
                Debug.Log("Cannot unlock skill,because informer skill is unlocked!");
                return;
            }
        }

        for (int i = 0; i < shouldBeLocked.Length; i++)
        {
            if (shouldBeLocked[i].unlocked == true)
            {
                Debug.Log("Cannot unlock skill,because some other skill path is unlocked!");
                return;
            }
        }

        // 解锁逻辑
        unlocked = true;
        skillImage.color = Color.white;

        // 广播解锁事件
        skillUnlockSO.RaiseEvent();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ui.skillToolTip.ShowToolTip(skillDescription,skillName);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ui.skillToolTip.HideToolTip();
    }

    public void LoadData(GameData _data)
    {
        if (_data.skillTree.TryGetValue(skillName, out bool value))
        {
            unlocked = value;
        }
    }

    public void SaveData(ref GameData _data)
    {
        // 如果data中已经有这个技能（的解锁状态）了，就更新它（先删除，在重新保存技能状态），否则就添加它
        // 因为是写在skillTreeSlot上的，所以每个slot只会保存自己的状态，避免重写多次
        if (_data.skillTree.TryGetValue(skillName,out bool value))
        {
            _data.skillTree.Remove(skillName);
            _data.skillTree.Add(skillName, unlocked);
        }
        else
            _data.skillTree.Add(skillName, unlocked);
    }
}
