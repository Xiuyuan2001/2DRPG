using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool
{
    private static ObjectPool instance;

    public static ObjectPool Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new ObjectPool();
            }
            return instance;
        }
    }

    // 所有池对象的父物体
    public GameObject pool;

    private Dictionary<string, Queue<GameObject>> objectPool = new Dictionary<string, Queue<GameObject>>();
    
    // 从池中取 - Instantiate       
    public void GetObject(GameObject _prefab)
    {
        GameObject _object;

        // 池中没有该对象，或者该对象池为空
        if (!objectPool.ContainsKey(_prefab.name) || (objectPool.ContainsKey(_prefab.name) && objectPool[_prefab.name].Count == 0))
        {
            _object = GameObject.Instantiate(_prefab);
            PushObject(_prefab);
        }

        // 如果全局没有池对象父物体，则创建一个
        if (pool == null)
            pool = new GameObject("ObejctPool");
        
        // 创建子池
        GameObject _childPool = GameObject.Find(_prefab.name);

        if (_childPool == null)
        {
            _childPool = new GameObject(_prefab.name);
            _childPool.transform.parent = pool.transform;
        }

        _object = objectPool[_prefab.name].Dequeue();
        _object.SetActive(true);
    }

    // 放入池中 - Destroy   
    public void PushObject(GameObject _prefab)
    {
        string _name = _prefab.name.Replace("(Clone)", string.Empty);

        if (!objectPool.ContainsKey(_prefab.name))
            objectPool.Add(_prefab.name, new Queue<GameObject>());

        objectPool[_prefab.name].Enqueue(_prefab);
        _prefab.SetActive(false);
    }

}
