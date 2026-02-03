using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UI_StatSlot : MonoBehaviour
{
    [SerializeField] private string statName;
    [SerializeField] private StatType statType;

    [SerializeField] private TextMeshProUGUI statNameText;
    [SerializeField] private TextMeshProUGUI statValueText;

    private void OnValidate()
    {
        gameObject.name = "Stat - " + statType.ToString();

        if (statNameText != null)
        {
            statNameText.text = statType.ToString();
        }
    }

    private void Start()
    {
        UpdateStatValueUI();
    }

    public void UpdateStatValueUI()
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        if (playerStats != null)
        {
            statValueText.text = playerStats.GetStatToModify(statType).GetValue().ToString();

            // 用于 有增益的 数值更新
            if (statType == StatType.maxHealth)
                statValueText.text = playerStats.GetMaxHealth().ToString();

            if(statType == StatType.damage)
                statValueText.text = (playerStats.damage.GetValue() + playerStats.strength.GetValue()).ToString();

            if (statType == StatType.criticalPower)
                statValueText.text = ((playerStats.criticalPower.GetValue() + playerStats.strength.GetValue())).ToString();

            if (statType == StatType.criticalChance)
                statValueText.text = (playerStats.criticalChance.GetValue() + playerStats.agility.GetValue()).ToString();
            
            if(statType == StatType.evision)
                statValueText.text = (playerStats.evision.GetValue() + playerStats.agility.GetValue()).ToString();

            if (statType == StatType.magicResistance)
                statValueText.text = (playerStats.magicResistance.GetValue() + playerStats.intelligence.GetValue() * 3).ToString();
        
        }
    }
}
