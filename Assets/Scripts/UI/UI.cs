using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// UI管理器 - 挂载在Canvas上
public class UI : MonoBehaviour
{
    [SerializeField] private GameObject characterUI;
    [SerializeField] private GameObject skillTreeUI;
    [SerializeField] private GameObject craftUI;
    [SerializeField] private GameObject optionsUI;
    [SerializeField] private GameObject inGameUI;

    public UI_ItemToolTip itemToolTip;
    public UI_CraftWindow craftWindow;

    public UI_SkillToolTip skillToolTip;

    private void Start()
    {
        itemToolTip = GetComponentInChildren<UI_ItemToolTip>(true);

        //SwitchTo(null);                                 // 默认关闭所有UI   
        SwitchTo(inGameUI);
        itemToolTip.gameObject.SetActive(false);        // 默认关闭提示框
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
            SwitchWithKeyTo(characterUI);
        
        if (Input.GetKeyDown(KeyCode.B))
            SwitchWithKeyTo(craftUI);

        if (Input.GetKeyDown(KeyCode.K))
            SwitchWithKeyTo(skillTreeUI);

        if (Input.GetKeyDown(KeyCode.Escape))
            SwitchWithKeyTo(optionsUI);

    }

    // 转换界面 - Button -> OnClick()调用
    public void SwitchTo(GameObject _menu)
    {
        // 遍历UI的所有子物体 - Character Menu 、 SkillTree Menu 、 Craft Menu 、 Options Menu
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).gameObject.SetActive(false);        // 先全部关闭
            //Debug.Log("Close All!");
        }

        if (_menu != null)
        {
            _menu.SetActive(true);                                    // 再打开指定的菜单
            //Debug.Log("Switching UI to: " + _menu.name);
        }
    }

    // 键盘输入切换界面
    private void SwitchWithKeyTo(GameObject _menu)
    {
        if (_menu != null && _menu.activeSelf)
        {
            _menu.SetActive(false);
            CheckForInGameUI();
            return;
        }

        SwitchTo(_menu);
    }

    // 保证其他UI关闭时，显示In-Game UI
    private void CheckForInGameUI()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).gameObject.activeSelf)
                return;
        }

        inGameUI.SetActive(true);
    }
}
