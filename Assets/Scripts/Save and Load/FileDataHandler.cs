using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;

// 数据处理类 - 负责将GameData存储到文件或从文件加载GameData
public class FileDataHandler
{
    private string dataDirPath = "";
    private string dataFileName = "";

    public FileDataHandler(string _dataDirPath, string _dataFileName)
    {
        dataDirPath = _dataDirPath;
        dataFileName = _dataFileName;
    }

    public void Save(GameData _data)
    {
        // 完整路径 = 目录路径 + 文件名
        string fullPath = Path.Combine(dataDirPath, dataFileName);

        try
        {
            // 创建(data存储)目录（如果不存在）
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

            // 将data转换为JSON格式
            string dataToStore = JsonUtility.ToJson(_data, true);

            // 使用文件流写入数据 - FileMode.Create表示如果文件不存在则创建，已存在则覆盖
            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                using (StreamWriter writer = new StreamWriter(stream))
                {
                    writer.Write(dataToStore);
                }
            }
;
        }
        catch(Exception e)
        {
            Debug.LogError("Error on trying to save data to file : " + fullPath + "\n" + e);
        }
    }

    public GameData Load()
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName);
        GameData loadData = null;

        if (File.Exists(fullPath))
        {
            try
            {
                string dataToLoad = "";

                using (FileStream stream = new FileStream(fullPath, FileMode.Open))     // FileMode.Open表示打开已存在的文件
                {
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        dataToLoad = reader.ReadToEnd();
                    }
                }

                // string -> GameData
                loadData = JsonUtility.FromJson<GameData>(dataToLoad);
                
            }
            catch (Exception e)
            {
                Debug.LogError("Error on trying to load data from file : " + fullPath + "\n" + e);
            }
        }
        return loadData;
    }

    public void DeleteFile()
    {
        string fullPath = Path.Combine(dataDirPath, dataFileName);

        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
}
