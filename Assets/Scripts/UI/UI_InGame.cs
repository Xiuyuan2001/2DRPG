using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_InGame : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;       // 用于获取HP
    [SerializeField] private Slider slider;                 // 血条Slider组件

    [SerializeField] private Image dashImage;
    [SerializeField] private float dashCoolDown;
    [SerializeField] private Image swordImage;
    [SerializeField] private float swordCoolDown;

    [Header("监听")]
    public SkillUnlockSO dashUnlockEvent;
    public SkillUnlockSO swordUnlockEvent;

    private SkillManager skillManager;

    private void Awake()
    {
        skillManager = SkillManager.instance;
    }

    private void Start()
    {
        if(playerStats != null)
            playerStats.onHealthChange += UpdateHealthUI;           // 向characterStats的血量变化事件注册UI更新函数，在血量变化时更新UI - 注意 和 HealthBar_UI.cs 当中的区别，虽然名称相同，实则是两个事件；

        dashImage.fillAmount = 1;
        dashCoolDown = skillManager.dash.cooldown;

        swordImage.fillAmount = 1;
        swordCoolDown = skillManager.sword.cooldown;

        // 初始化UI状态 - 主要用于存档加载后UI状态的正确显示
        InitializeUI();
    }

    private void InitializeUI()
    {
        // 加载完后立刻更新血量UI
        UpdateHealthUI();

        UpdateSkillIcons();
    }

    private void UpdateSkillIcons()
    {
        if (skillManager.dash.unlocked)
            EnableDashUI();
        else
        {
            dashImage.fillAmount = 1;
        }

        if (skillManager.sword.unlocked)
            EnableSwordUI();
        else
        {
            swordImage.fillAmount = 0;
        }
    }

    private void OnEnable()
    {
        dashUnlockEvent.OnEventRaised += EnableDashUI;
        swordUnlockEvent.OnEventRaised += EnableSwordUI;
    }

    private void EnableDashUI() => dashImage.fillAmount = 0;

    private void EnableSwordUI() => swordImage.fillAmount = 0;

    private void OnDisable()
    {
        dashUnlockEvent.OnEventRaised -= EnableDashUI;
        swordUnlockEvent.OnEventRaised -= EnableSwordUI;
    }

    private void Update()
    {
        DashIconLoadLogic();
        SwordIconLoadLogic();

    }

    private void SwordIconLoadLogic()
    {
        if (Input.GetMouseButtonUp(1) && skillManager.sword.unlocked)
            SetCoolDownof(swordImage);

        if (skillManager.sword.unlocked)
            CheckCoolDownof(swordImage, swordCoolDown);
    }

    private void DashIconLoadLogic()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && skillManager.dash.unlocked)
            SetCoolDownof(dashImage);

        if (skillManager.dash.unlocked)
            CheckCoolDownof(dashImage, dashCoolDown);
    }

    private void UpdateHealthUI()
    {
        slider.maxValue = playerStats.GetMaxHealth();
        slider.value = playerStats.currentHealth;
    }

    private void SetCoolDownof(Image _image)
    {
        if (_image.fillAmount <= 0)
            _image.fillAmount = 1;
    }

    private void CheckCoolDownof(Image _image, float _coolDown)
    {
        if (_image.fillAmount > 0)
        {
            _image.fillAmount -= 1 / _coolDown * Time.deltaTime;
        }
    }
}
