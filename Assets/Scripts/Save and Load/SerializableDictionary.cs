using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 可序列化字典 - 继承自 Dictionary 并实现 ISerializationCallbackReceiver 接口 - 方便存档显示
// 序列化后，字典可以在编辑器界面中直接显示和编辑
// 若希望将游戏运行时字典中的数据（如玩家库存、任务进度）保存到本地存档，字典必须是可序列化的。通过实现序列化逻辑，字典的状态才能被正确写入存档文件，并在加载时恢复
[System.Serializable]
public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
{
    [SerializeField] private List<TKey> keys = new List<TKey>();
    [SerializeField] private List<TValue> values = new List<TValue>();

    // 在序列化之前调用 - 将字典数据换为两个列表，并将内容存储到列表中
    public void OnBeforeSerialize()
    {
        keys.Clear();
        values.Clear();

        // this 是指当前实例化的字典对象本身
        foreach (KeyValuePair<TKey, TValue> pair in this)
        {
            keys.Add(pair.Key);
            values.Add(pair.Value);
        }
    }

    // 在反序列化之后调用 - 将两个列表的数据重新加载到字典中
    public void OnAfterDeserialize()
    {
        this.Clear();

        if (keys.Count != values.Count)
        {
            Debug.Log("Keys count is not equal to value count");
        }

        for (int i = 0; i < keys.Count; i++)
        {
            this.Add(keys[i], values[i]);
        }
    }

}
