using System.Collections;
using System.Collections.Generic;
using Cinemachine.Utility;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour , ISaveManager
{
    private static GameManager instance;
    public static GameManager Instance
    {
        get 
        {
            if(instance == null)
                instance = new GameManager();
            return instance;
        }
    }

    [SerializeField] private CheckPoints[] checkPoints;

    private void Awake()
    {
        // Find all check points in the scene - 在Awake中查找，确保在LoadData之前执行
        checkPoints = FindObjectsByType<CheckPoints>(FindObjectsSortMode.None);
    }

    private void Start()
    {
        // 如果在Awake中没有找到checkpoints，在Start中再试一次
        if (checkPoints == null || checkPoints.Length == 0)
        {
            checkPoints = FindObjectsByType<CheckPoints>(FindObjectsSortMode.None);
        }
    }

    public void ReStartScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

    public void LoadData(GameData _data)
    {
        // 确保checkPoints数组不为空
        if (checkPoints == null || checkPoints.Length == 0)
        {
            checkPoints = FindObjectsByType<CheckPoints>(FindObjectsSortMode.None);
            if (checkPoints == null || checkPoints.Length == 0)
            {
                Debug.LogWarning("No checkpoints found in the scene!");
                return;
            }
        }

        // Load all checkpoints state
        foreach (var checkpoint in checkPoints)
        {
            if (checkpoint == null) continue;

            foreach (KeyValuePair<string, bool> pair in _data.checkpoints)
            {
                if (pair.Key != null && pair.Key == checkpoint.checkpointID)
                {
                    if (pair.Value == true)
                        checkpoint.ActivateCheckpoint();
                }
            }
        }

        // find closet and change player position
        if (!string.IsNullOrEmpty(_data.closetCheckpointID))
        {
            foreach (var checkpoint in checkPoints)
            {
                if (checkpoint != null && _data.closetCheckpointID == checkpoint.checkpointID)
                {
                    if (PlayerManager.instance != null)
                    {
                        PlayerManager.instance.player.transform.position = checkpoint.transform.position;
                        Debug.Log("Player respawn at " + PlayerManager.instance.transform.position);
                    }
                    break;
                }
            }
        }
    }

    public void SaveData(ref GameData _data)
    {
        // 确保checkPoints数组不为空
        if (checkPoints == null || checkPoints.Length == 0)
        {
            checkPoints = FindObjectsByType<CheckPoints>(FindObjectsSortMode.None);
            if (checkPoints == null || checkPoints.Length == 0)
            {
                Debug.LogWarning("No checkpoints found in the scene!");
                return;
            }
        }

        // 先保存最近的checkpoint ID - 用于load时定位玩家位置
        CheckPoints nearestCheckPoint = FindNearestCheckPoint();
        if (nearestCheckPoint != null)
        {
            _data.closetCheckpointID = nearestCheckPoint.checkpointID;
        }
        else
        {
            _data.closetCheckpointID = string.Empty;
        }

        _data.checkpoints.Clear();

        foreach (var checkpoint in checkPoints)
        {
            if (checkpoint != null && !string.IsNullOrEmpty(checkpoint.checkpointID))
            {
                _data.checkpoints.Add(checkpoint.checkpointID, checkpoint.activated);
            }
        }
    }

    private CheckPoints FindNearestCheckPoint()
    {
        float closetDistance = Mathf.Infinity;
        CheckPoints closetCheckPoint = null;

        // 确保PlayerManager.instance存在
        if (PlayerManager.instance == null)
        {
            Debug.LogWarning("PlayerManager.instance is null!");
            return null;
        }

        foreach (var checkpoint in checkPoints)
        {
            // 只考虑已激活的checkpoint
            if (checkpoint != null && checkpoint.activated)
            {
                float distance = Vector2.Distance(PlayerManager.instance.transform.position, checkpoint.transform.position);

                if (distance < closetDistance)
                {
                    closetDistance = distance;
                    closetCheckPoint = checkpoint;
                }
            }
        }

        return closetCheckPoint;
    }
}
