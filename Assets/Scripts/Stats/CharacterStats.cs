using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
public enum StatType
{
    strength,
    agility,
    intelligence,
    vitality,
    damage,
    criticalChance,
    criticalPower,
    maxHealth,
    armor,
    evision,
    magicResistance,
    fireDamage,
    iceDamage,
    lightningDamage
}

public class CharacterStats : MonoBehaviour, ISaveManager
{
    public EntityFX fx;

    [Header("Major Stats")]
    public Stat strength;           // 力量
    public Stat agility;            // 敏捷
    public Stat intelligence;       // 智慧 
    public Stat vitality;           // 活力 

    [Header("Offensive Stats")]
    public Stat damage;
    public Stat criticalChance;
    public Stat criticalPower;

    [Header("Definsive Stats")]
    public Stat maxHealth;
    public Stat armor;
    public Stat evision;

    [Header("Magic Stats")]
    public Stat magicResistance;
    public Stat fireDamage;
    public Stat iceDamage;
    public Stat lightningDamage;

    public bool isIgnited;          // 燃烧状态
    public bool isChilled;          // 冻结状态
    public bool isShocked;          // 震慑状态

    private float ignitedTimer;          // ȼ��״̬����ʱ��
    private float chilledTimer;
    private float shockedTimer;

    private float ignitedDamageTimer = 0.3f;     // ȼ��״̬��ʱ�� - ÿ��ȼ��ʱ����
    private float ignitedDamageCoolDown = 0.3f;         // ȼ��״̬��ȴ
    private int ignitedDamage;                  // ȼ���˺�

    [SerializeField] private GameObject shockStrikePrefab;
    private int shockedDamage;                   // �����˺�

    private float chilledDamageTimer;
    private float chilledDamageCoolDown;

    private float lightningDamageTimer;
    private float lightningDamageCoolDown;

    public int currentHealth;

    public UnityAction onHealthChange;

    public string characterID;

    public bool isDead { get; private set; }

    private bool dataLoaded = false;  // 标记数据是否已从存档加载

    protected virtual void Awake()
    {
        criticalPower.SetDefaultValue(150);                         // default critical power 150%

        fx = GetComponent<EntityFX>();

    }


    private void Start()
    {
        // 只有在数据未从存档加载时，才初始化currentHealth
        if (!dataLoaded)
        {
            currentHealth = GetMaxHealth();
        }
        onHealthChange?.Invoke();

    }

    private void OnValidate()
    {
        if(characterID == string.Empty)
            characterID = System.Guid.NewGuid().ToString();
    }


    protected virtual void Update()
    {
        ignitedTimer -= Time.deltaTime;
        chilledTimer -= Time.deltaTime;
        shockedTimer -= Time.deltaTime;

        ignitedDamageTimer -= Time.deltaTime;

        if (ignitedTimer < 0)
            isIgnited = false;

        if (chilledTimer < 0)
            isChilled = false;

        if (shockedTimer < 0)
            isShocked = false;

        if (isIgnited)
            ApplyIgniteDamage();

    }

    public virtual void IncreaseStatBy(int _modifier, float _duration, Stat _statToModify)
    {
        StartCoroutine(StatModifyCoroutine(_modifier, _duration, _statToModify));
    }

    private IEnumerator StatModifyCoroutine(int _modifier, float _duration, Stat _statToModify)
    {
        _statToModify.AddModifier(_modifier);

        yield return new WaitForSeconds(_duration);

        _statToModify.RemoveModifier(_modifier);
    }


    private void ApplyIgniteDamage()
    {
        if (ignitedDamageTimer < 0)
        {
            Debug.Log("Take burn damage " + ignitedDamage);

            DecreaseHealthBy(ignitedDamage);

            if (currentHealth <= 0 && !isDead)
            {
                currentHealth = 0;
                isIgnited = false;
                Die();
            }

            ignitedDamageTimer = ignitedDamageCoolDown;

        }
    }

    private void SetIgnitedDamage(int _damage) => ignitedDamage = _damage;

    private void SetShockedDamage(int _damage) => shockedDamage = _damage;

    // AttackAnimation Event
    public virtual void DoDamage(CharacterStats _targetStats)       // A DO DAMAGE TO B
    {
        // DO EVASION
        if (CanAvoidAttack(_targetStats))
            return;

        int totoalDamage = damage.GetValue() + strength.GetValue();

        totoalDamage = CheckTargetArmor(_targetStats, totoalDamage);

        if (CanCriticalDamage())
        {
            totoalDamage = calculateCriticalDamage(totoalDamage);
            Debug.Log("Critical Hit!");
        }


        _targetStats.TakeDamage(totoalDamage);      // calculate physical damage

        DoMagicDamage(_targetStats);                // calculate magic damage
    }

    private static int CheckTargetArmor(CharacterStats _targetStats, int totoalDamage)
    {
        if (_targetStats.isChilled)
            totoalDamage -= (int)(_targetStats.armor.GetValue() * 0.8 * 0.5);
        else
            totoalDamage -= (int)(_targetStats.armor.GetValue() * 0.5);

        if (totoalDamage < 0)
            totoalDamage = 0;

        return totoalDamage;
    }

    public void DoMagicDamage(CharacterStats _targetStats)
    {
        int _fireDamage = fireDamage.GetValue();
        int _iceDamage = iceDamage.GetValue();
        int _lightningDamage = lightningDamage.GetValue();

        int totoalMagicDamage = _fireDamage + _iceDamage + _lightningDamage + intelligence.GetValue();

        totoalMagicDamage -= _targetStats.magicResistance.GetValue() + (_targetStats.intelligence.GetValue()) * 3;
        totoalMagicDamage = Mathf.Clamp(totoalMagicDamage, 0, int.MaxValue);

        _targetStats.TakeDamage(totoalMagicDamage);

        if (Mathf.Max(_fireDamage, _iceDamage, _lightningDamage) <= 0)
            return;

        // �Ƚ��˺� - ˭��Ӧ��˭
        AttemptToApplyAiments(_targetStats, _fireDamage, _iceDamage, _lightningDamage);

    }

    private bool AttemptToApplyAiments(CharacterStats _targetStats, int _fireDamage, int _iceDamage, int _lightningDamage)
    {
        bool canApplyIgnite = _fireDamage > _iceDamage && _fireDamage > _lightningDamage;
        bool canApplyChill = _iceDamage > _lightningDamage && _iceDamage > _fireDamage;
        bool canApplyShock = _lightningDamage > _fireDamage && _lightningDamage > _iceDamage;

        while (!canApplyIgnite && !canApplyChill && !canApplyShock)
        {
            int randomMagic = UnityEngine.Random.Range(0, 3);

            switch (randomMagic)
            {
                case 0:
                    canApplyIgnite = true;
                    _targetStats.ApplyMagicStats(canApplyIgnite, canApplyChill, canApplyShock);
                    Debug.Log("Apply Fire!");
                    return false;
                case 1:
                    canApplyChill = true;
                    _targetStats.ApplyMagicStats(canApplyIgnite, canApplyChill, canApplyShock);
                    Debug.Log("Apply Ice!");
                    return false;
                case 2:
                    canApplyShock = true;
                    _targetStats.ApplyMagicStats(canApplyIgnite, canApplyChill, canApplyShock);
                    Debug.Log("Apply Lightning!");
                    return false;
            }

        }

        if (canApplyIgnite)
            _targetStats.SetIgnitedDamage(Mathf.RoundToInt(_fireDamage * 0.2f));   // ����0.2����fireDamageΪȼ���˺� - ����4�� - ���0.3��

        if (canApplyShock)
            _targetStats.SetShockedDamage(Mathf.RoundToInt(_lightningDamage * 0.2f)); // ����0.2����lightningDamageΪ�����˺� - ���ݸ���һ��Ŀ��

        _targetStats.ApplyMagicStats(canApplyIgnite, canApplyChill, canApplyShock);
        return true;
    }

    private bool CanAvoidAttack(CharacterStats _targetStats)
    {
        int totalEvision = _targetStats.evision.GetValue() + _targetStats.agility.GetValue();

        // �����ǰĿ�걻���� ����������Ŀ���evasion��20�� 
        if (isShocked)
            totalEvision += 20;

        if (UnityEngine.Random.Range(0, 100) < totalEvision)
        {
            Debug.Log("ATTACK MISSED");
            return true;
        }

        return false;
    }

    public virtual void TakeDamage(int _damage)
    {
        DecreaseHealthBy(_damage);

        GetComponent<Entity>().DamageVisualEffect();      // Visual Effect
        fx.StartCoroutine("FlashFX");                     // Flash Effect With Delay

        if (currentHealth <= 0)
            Die();

    }

    public virtual void DecreaseHealthBy(int _damage)
    {
        currentHealth -= _damage;

        onHealthChange?.Invoke();       // UI Trigger
    }

    public virtual void IncreaseHealthBy(int _health)
    {
        currentHealth += _health;

        if (currentHealth >= GetMaxHealth())
            currentHealth = GetMaxHealth();

        onHealthChange?.Invoke();
    }

    public virtual void Die()
    {
        isDead = true;
    }

    public bool CanCriticalDamage()
    {
        int totoalCriticalChance = criticalChance.GetValue() + agility.GetValue(); // ������ + ���ݼӳ�

        if (UnityEngine.Random.Range(0, 100) < totoalCriticalChance)
        {
            return true;
        }

        return false;
    }

    public int calculateCriticalDamage(int _damage)
    {
        // �����ܱ��� - ����ֵת��Ϊ���� - ��ֵ/100
        float totoalCriticalPower = (criticalPower.GetValue() + strength.GetValue()) * 0.1f;

        float criticalDamage = _damage * totoalCriticalPower;

        return Mathf.RoundToInt(criticalDamage);
    }


    public void ApplyMagicStats(bool _ignite, bool _chill, bool _shocked)
    {
        bool canApplyIgnite = !_chill && !_shocked && _ignite;
        bool canApplyChill = !_ignite && !_shocked && _chill;
        bool canApplyShock = !_ignite && !_chill;

        if (_ignite && canApplyIgnite)
        {
            isIgnited = _ignite;
            ignitedTimer = 2f;          // ȼ��״̬����2s
            fx.IgniteColorFor(2f);
        }

        if (_chill && canApplyChill)
        {
            isChilled = _chill;
            chilledTimer = 2f;
            fx.ChillColorFor(2f);

            float _slowPercentage = 0.2f;

            GetComponent<Entity>().SlowEntityBy(_slowPercentage, 2f);
        }

        if (_shocked && canApplyShock)
        {
            if (!isShocked)
            {
                // Apply shock strike
                ApplyShock(_shocked);
            }
            else
            {
                if (GetComponent<Player>() != null)
                    return;

                HitNearestTargetWithShockStrike();
            }
        }

    }

    public void ApplyShock(bool _shocked)
    {
        if (isShocked)
            return;

        isShocked = _shocked;
        shockedTimer = 2f;
        fx.ShockColorFor(2f);
    }

    private void HitNearestTargetWithShockStrike()
    {
        // find closet target and pass the thunder strike to it
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 25);      // �ڼ��λ�ã��԰뾶25��Χ�ڼ��������ײ��

        float closestDistance = Mathf.Infinity;
        Transform closetEnemy = null;

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                float distance = Vector2.Distance(transform.position, hit.transform.position);

                // �����жϣ����ǵ�ǰ�������壨������������
                if (distance < closestDistance && hit.transform != this.transform)
                {
                    closestDistance = distance;
                    closetEnemy = hit.transform;
                }
            }
        }

        if (closetEnemy != null)
        {
            GameObject newShockStrike = Instantiate(shockStrikePrefab, transform.position, Quaternion.identity);

            newShockStrike.GetComponent<ThunderStrikeController>().SetUp(shockedDamage, closetEnemy.GetComponent<CharacterStats>());
        }
    }

    public int GetMaxHealth()
    {
        //Debug.Log("Get Max Health!");
        return (maxHealth.GetValue() + vitality.GetValue() * 5);
    }

    public Stat GetStatToModify(StatType _statType)
    {
        if (_statType == StatType.strength)
            return strength;
        else if (_statType == StatType.agility)
            return agility;
        else if (_statType == StatType.intelligence)
            return intelligence;
        else if (_statType == StatType.vitality)
            return vitality;
        else if (_statType == StatType.damage)
            return damage;
        else if (_statType == StatType.criticalChance)
            return criticalChance;
        else if (_statType == StatType.criticalPower)
            return criticalPower;
        else if (_statType == StatType.maxHealth)
            return maxHealth;
        else if (_statType == StatType.armor)
            return armor;
        else if (_statType == StatType.evision)
            return evision;
        else if (_statType == StatType.magicResistance)
            return magicResistance;
        else if (_statType == StatType.fireDamage)
            return fireDamage;
        else if (_statType == StatType.iceDamage)
            return iceDamage;
        else if (_statType == StatType.lightningDamage)
            return lightningDamage;
        else return null;
    }

    public void LoadData(GameData _data)
    {
        if (_data.characterStats.ContainsKey(this.characterID + "strength"))
        {
            strength = _data.characterStats[characterID + "strength"];
            agility = _data.characterStats[characterID + "agility"];
            intelligence = _data.characterStats[characterID + "intelligence"];
            vitality = _data.characterStats[characterID + "vitality"];
            damage = _data.characterStats[characterID + "damage"];
            criticalChance = _data.characterStats[characterID + "criticalChance"];
            criticalPower = _data.characterStats[characterID + "criticalPower"];
            maxHealth = _data.characterStats[characterID + "maxHealth"];
            armor = _data.characterStats[characterID + "armor"];
            evision = _data.characterStats[characterID + "evision"];
            magicResistance = _data.characterStats[characterID + "magicResistance"];
            fireDamage = _data.characterStats[characterID + "fireDamage"];
            iceDamage = _data.characterStats[characterID + "iceDamage"];
            lightningDamage = _data.characterStats[characterID + "lightningDamage"];
            Debug.Log("Base stats have loaded!");

            // 检查currentHealth的键是否存在
            string healthKey = characterID + " " + gameObject.name;
            if (_data.characterCurrentHP.ContainsKey(healthKey))
            {
                currentHealth = _data.characterCurrentHP[healthKey];
                Debug.Log($"Loaded health for {gameObject.name}: {currentHealth}");
            }
            else
            {
                // 如果键不存在，设置为最大生命值
                currentHealth = GetMaxHealth();
                Debug.Log($"No saved health for {gameObject.name}, set to max: {currentHealth}");
            }

            // 标记数据已加载
            dataLoaded = true;
        }
    }

    public void SaveData(ref GameData _data)
    {
        // 若与CharacterStats相关的键已存在，则更新值；否则添加新键值对
        if (_data.characterStats.ContainsKey(this.characterID + "strength"))
        {
            _data.characterStats[characterID + "strength"] = strength;
            _data.characterStats[characterID + "agility"] = agility;
            _data.characterStats[characterID + "intelligence"] = intelligence;
            _data.characterStats[characterID + "vitality"] = vitality;
            _data.characterStats[characterID + "damage"] = damage;
            _data.characterStats[characterID + "criticalChance"] = criticalChance;
            _data.characterStats[characterID + "criticalPower"] = criticalPower;
            _data.characterStats[characterID + "maxHealth"] = maxHealth;
            _data.characterStats[characterID + "armor"] = armor;
            _data.characterStats[characterID + "evision"] = evision;
            _data.characterStats[characterID + "magicResistance"] = magicResistance;
            _data.characterStats[characterID + "fireDamage"] = fireDamage;
            _data.characterStats[characterID + "iceDamage"] = iceDamage;
            _data.characterStats[characterID + "lightningDamage"] = lightningDamage;

            // currentHealth不是Stat类型，int类型单独保存
            string healthKey = characterID + " " + gameObject.name;
            _data.characterCurrentHP[healthKey] = currentHealth;
            Debug.Log($"Saving health for {gameObject.name}: {currentHealth}/{GetMaxHealth()}");
        }
        else
        {
            _data.characterStats.Add(characterID + "strength", strength);
            _data.characterStats.Add(characterID + "agility", agility);
            _data.characterStats.Add(characterID + "intelligence", intelligence);
            _data.characterStats.Add(characterID + "vitality", vitality);
            _data.characterStats.Add(characterID + "damage", damage);
            _data.characterStats.Add(characterID + "criticalChance", criticalChance);
            _data.characterStats.Add(characterID + "criticalPower", criticalPower);
            _data.characterStats.Add(characterID + "maxHealth", maxHealth);
            _data.characterStats.Add(characterID + "armor", armor);
            _data.characterStats.Add(characterID + "evision", evision);
            _data.characterStats.Add(characterID + "magicResistance", magicResistance);
            _data.characterStats.Add(characterID + "fireDamage", fireDamage);
            _data.characterStats.Add(characterID + "iceDamage", iceDamage);
            _data.characterStats.Add(characterID + "lightningDamage", lightningDamage);

            string healthKey = characterID + " " + gameObject.name;
            _data.characterCurrentHP.Add(healthKey, currentHealth);
            Debug.Log($"Saving health for {gameObject.name}: {currentHealth}/{GetMaxHealth()} (first time)");
        }
    }
}
