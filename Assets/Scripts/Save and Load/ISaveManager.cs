using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISaveManager
{
    // 从传入的_data加载数据
    void LoadData(GameData _data);

    // 保存数据到传入的_data引用中
    void SaveData(ref GameData _data);
}
