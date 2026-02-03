using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class HealthBar_UI : MonoBehaviour
{
    private Entity entity;
    private RectTransform uiTrans;

    private Slider slider;
    private CharacterStats myStats;

    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
        uiTrans = GetComponent<RectTransform>();
        slider = GetComponentInChildren<Slider>();
        myStats = GetComponentInParent<CharacterStats>();

        UpdateHealthUI();
    }
    private void OnEnable()
    {
        entity.onFlipped += FlipUI;
        myStats.onHealthChange += UpdateHealthUI;
    }

    private void Update()
    {
        //UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        slider.maxValue = myStats.GetMaxHealth();
        slider.value = myStats.currentHealth;
    }

    private void FlipUI()
    {
        uiTrans.transform.localScale = new Vector3(uiTrans.transform.localScale.x * -1, uiTrans.transform.localScale.y);
    }

    private void OnDisable()
    {
        entity.onFlipped -= FlipUI;
        myStats.onHealthChange -= UpdateHealthUI;
    }
}
