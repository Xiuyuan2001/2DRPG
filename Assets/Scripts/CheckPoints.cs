using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPoints : MonoBehaviour
{
    private Animator anim;

    // spectacular checkpoint ID
    public string checkpointID;
    public bool activated;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    // inspector右键菜单生成唯一ID - 利用GUID生成唯一ID字符串
    [ContextMenu("Generate checkpoint ID")]
    private void GenerateID()
    {
        checkpointID = System.Guid.NewGuid().ToString();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>() != null)
        {
            ActivateCheckpoint();
            SaveManager.instance.SaveGame();
        }
    }

    public void ActivateCheckpoint()
    {
        anim.SetBool("save", true);
        activated = true;
    }
}
