using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Heal Effect", menuName = "Data/Item Effect/Heal Effect")]
public class HealEffect : ItemEffect
{
    [Range(0,1f)]
    [SerializeField] private float healPercentage;

    public override void ExecuteEffect(Transform _enemeyPosition)
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        int healAmount = Mathf.RoundToInt(playerStats.GetMaxHealth() * healPercentage);

        playerStats.IncreaseHealthBy(healAmount);
    }
}
