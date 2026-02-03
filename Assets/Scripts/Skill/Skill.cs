using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skill : MonoBehaviour
{
    public float cooldown;
    protected float cooldownTimer;

    public Player player;

    [Header("Unlock State")]
    public bool unlocked;

    protected virtual void Start()
    {
        player = PlayerManager.instance.player;   
    }

    protected virtual void Update()
    {
        cooldownTimer -= Time.deltaTime;
    }

    public virtual bool CanUseSkill()
    { 
        if(cooldownTimer <= 0 && unlocked == true)
        {
            UseSkill();
            cooldownTimer = cooldown;
            return true;
        }

        //Debug.Log("Skill is on cooldown");
        return false;
    }

    public virtual void UseSkill()
    {
        //Specific skill here;
    }

    public virtual Transform FindClosetEnemy(Transform _checkTransform)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(_checkTransform.position, 25);

        float closestDistance = Mathf.Infinity;
        Transform closetEnemy = null;

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                float distance = Vector2.Distance(_checkTransform.position, hit.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closetEnemy = hit.transform;
                }
            }
        }

        if (closetEnemy == null)
            return player.transform;

        return closetEnemy;
    }
}
