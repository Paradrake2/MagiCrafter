using UnityEngine;

[RequireComponent(typeof(EquipmentManager))]
public class Player : MonoBehaviour
{
    [SerializeField] private StatCollection startingStats;
    public EquipmentManager EquipmentManager { get; private set; }
    public StatCollection BaseStats { get; private set; }
    public float CurrentHealth { get; private set; }
    public float MaxHealth => Mathf.Max(1, GetStat("Health"));
    public bool IsDead => CurrentHealth <= 0;
    private void Awake()
    {
        EquipmentManager = GetComponent<EquipmentManager>();
        BaseStats = ScriptableObject.CreateInstance<StatCollection>();
        if (startingStats != null) BaseStats.Add(startingStats);
        else
        {
            BaseStats.SetStat("Health", 100);
            BaseStats.SetStat("Damage", 12);
            BaseStats.SetStat("Defense", 2);
            BaseStats.SetStat("Move Speed", 1);
            BaseStats.SetStat("Attack Speed", 1.2f);
            BaseStats.SetStat("Critical Damage", 1.5f);
        }
        RestoreHealth();
    }
    private void OnDestroy() { if (BaseStats != null) BaseStats.DestroyRuntimeCollection(); }
    public float GetStat(string name) => BaseStats.GetStat(name) + EquipmentManager.GetStat(name);
    public ElementType AttackElement => EquipmentManager.EquippedWeapon?.Enchantment?.Affinity ?? ElementType.None;
    public ElementType DefenseElement => EquipmentManager.Chestplate?.Enchantment?.Affinity ?? ElementType.None;
    public void RestoreHealth() => CurrentHealth = MaxHealth;
    public void TakeDamage(float damage) => CurrentHealth = Mathf.Clamp(CurrentHealth - Mathf.Max(0, damage), 0, MaxHealth);
    public void Heal(float amount) => CurrentHealth = Mathf.Clamp(CurrentHealth + Mathf.Max(0, amount), 0, MaxHealth);
}
