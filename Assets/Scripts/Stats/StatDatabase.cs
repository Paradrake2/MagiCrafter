using UnityEngine;

public class StatDatabase : MonoBehaviour
{
    #region Singleton
    public static StatDatabase Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion
    [SerializeField] private Stat healthStat;
    [SerializeField] private Stat defenseStat;
    [SerializeField] private Stat damageStat;
    [SerializeField] private Stat manaStat;
    [SerializeField] private Stat moveSpeedStat;
    [SerializeField] private Stat attackSpeedStat;
    [SerializeField] private Stat xpGainStat;
    [SerializeField] private Stat goldMultiplierStat;
    [SerializeField] private Stat criticalChanceStat;
    [SerializeField] private Stat criticalDamageStat;
    [SerializeField] private Stat lifestealStat; // %, 1 = 100%
    [SerializeField] private Stat healthRegenStat;
    [SerializeField] private Stat manaRegenStat;

    public Stat Health => healthStat;
    public Stat Defense => defenseStat;
    public Stat Damage => damageStat;
    public Stat Mana => manaStat;
    public Stat MoveSpeed => moveSpeedStat;
    public Stat AttackSpeed => attackSpeedStat;
    public Stat XpGain => xpGainStat;
    public Stat GoldMultiplier => goldMultiplierStat;
    public Stat CriticalChance => criticalChanceStat;
    public Stat CriticalDamage => criticalDamageStat;
    public Stat Lifesteal => lifestealStat;
    public Stat HealthRegen => healthRegenStat;
    public Stat ManaRegen => manaRegenStat;
}
