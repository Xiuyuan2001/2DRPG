using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance;
    
    public GameData gameData;

    // 所有实现ISaveManager接口的类的列表 - 所有需要保存和加载数据的类
    public List<ISaveManager> saveManagers;

    // 处理数据存储和加载的类 - 用于处理整个存档文件的读写
    // dataHandler.Load() - 读取存档文件并返回GameData对象
    // dataHandler.Save(gameData) - 将gameData对象保存到存档文件中
    private FileDataHandler dataHandler;

    // - 2DRPGSAVEFILE - C:\Users\82364\AppData\LocalLow\DefaultCompany\2D RPG
    [SerializeField] private string FileName;

    // 上下文菜单 - 在编辑器中右键点击组件时显示该选项 - 删除存档文件
    [ContextMenu("Delete Save File")]
    public void DeleteDataFile()
    {
        // Application.persistentDataPath - 持久化数据路径 - C:\Users\82364\AppData\LocalLow\DefaultCompany
        dataHandler = new FileDataHandler(Application.persistentDataPath, FileName);
        dataHandler.DeleteFile();
    }


    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
    }


    private void Start()
    {
        saveManagers = FindAllSaveManagers();
        
        dataHandler = new FileDataHandler(Application.persistentDataPath, FileName);       

        LoadGame();
    }

    
    public void NewGame()
    {
        gameData = new GameData();
    }


    public void LoadGame()
    {

        gameData = dataHandler.Load();

        // no data to load logic
        if (this.gameData == null)
        {
            Debug.Log("No gamedata to load!");
            NewGame();
        }
        
        // load logic
        foreach (var saveManager in saveManagers)
        {
            saveManager.LoadData(gameData);
        }

        Debug.Log("Loaded currency " + gameData.currency);
    }

    public void SaveGame()
    {
        // 对所有实现ISaveManager接口的类调用SaveData方法，将它们的数据保存到gameData中
        foreach (var saveManager in saveManagers)
        {
            saveManager.SaveData(ref gameData);
        }

        dataHandler.Save(gameData);
        //Debug.Log("Saved currency " + gameData.currency);
    }

    public void OnApplicationQuit()
    {
        //SaveGame();
    }

    private List<ISaveManager> FindAllSaveManagers()
    {
        // 搜索所有实现ISaveManager接口的对象 - 包括未激活的对象
        // FindObjectsInactive.Include - 包含未激活的GameObject上的组件
        // .OfType<T>()是Linq方法，过滤出一个指定类型的集合IEnumerable<T>
        IEnumerable<ISaveManager> saveManagers = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include,
                                    FindObjectsSortMode.None).OfType<ISaveManager>().ToList();

        return new List<ISaveManager>(saveManagers);
    }

    public bool HaveSaveData()
    {
        if (dataHandler.Load() != null)
            return true;
        else
            return false;
    }
}
