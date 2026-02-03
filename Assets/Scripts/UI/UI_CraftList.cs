using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// 挂载在 选择 craft 类型的 image 上 (SetUpCraftList - XXX) - 点击后 初始化 scroll view
public class UI_CraftList : MonoBehaviour , IPointerDownHandler
{
    [SerializeField] private Transform craftSlotParent;     // Scroll View - ViewPoint - CraftSlotParent - CraftSlot(Prefabs)
    [SerializeField] private GameObject craftSlotPrefab;    // 每一个单独的 slot prefab - 实例化的对象

    [SerializeField] private List<ItemData_Equipment> craftEquipment;   // 手动设置 能够制造的对象

    private void Start()
    {
        transform.parent.GetChild(0).gameObject.GetComponent<UI_CraftList>().SetUpCraftList();   // 初始化
        SetUpDefaultCraftWindow();
    }

    public void SetUpCraftList()
    {
        // 先初始化 - 删除所有UI
        for (int i = 0; i < craftSlotParent.childCount; i++)
        {
            Destroy(craftSlotParent.GetChild(i).gameObject);
        }

        // 再生成新的UI
        for (int i = 0; i < craftEquipment.Count; i++)
        {
            GameObject newSlot = Instantiate(craftSlotPrefab, craftSlotParent);         // 实例对象、实例的父级对象
            newSlot.GetComponent<UI_CraftSlot>().SetUpCraftSlot(craftEquipment[i]);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SetUpCraftList();
    }

    public void SetUpDefaultCraftWindow()
    {
        if (craftEquipment[0] != null)
            GetComponentInParent<UI>().craftWindow.SetUpCraftWindow(craftEquipment[0]);   // 默认打开第一个物品的制作界面
        
    }
}
