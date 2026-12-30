using UnityEngine;

public class Player : MonoBehaviour
{
    public EquipmentManager EquipmentManager { get; private set; }
    [SerializeField] private StatCollection startingStats;
    public StatCollection Stats { get; private set; }
    public ElementType Element; // used for determining player's element type in combat
    // Expedition stats
    [SerializeField] private StatCollection expeditionStats;
    [SerializeField] private float currentHealth;

    void Start()
    {
        EquipmentManager = GetComponent<EquipmentManager>();
        Stats = new StatCollection();
        Stats.CopyFrom(startingStats);
    }
    public float GetAttackInterval()
    {
        return 1 / Stats.GetStat(StatDatabase.Instance.AttackSpeed);
    }
    private void ClearStats()
    {
        Stats.CopyFrom(startingStats);
    }
    public void UpdateStats()
    {
        ClearStats();
        // Implementation for updating player stats goes here
        if (EquipmentManager != null)
        {
            StatCollection eStats = EquipmentManager.GetTotalStats();
            Stats.Add(eStats);
        }
    }
    public void SetExpeditionStats()
    {
        expeditionStats = new StatCollection();
        expeditionStats.CopyFrom(Stats);
        currentHealth = expeditionStats.GetStat("Health");
    }
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log("Player took damage: " + damage + ", current health: " + currentHealth);
        if (currentHealth < 0)
        {
            currentHealth = 0;
            Debug.Log("Player defeated.");
            Die();
        }
    }
    public void Heal(float amount)
    {
        currentHealth += amount;
        float maxHealth = expeditionStats.GetStat("Health");
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }
    private void Die()
    {
        Expedition.Instance.EndExpedition();
        Debug.Log("Player has died.");
    }
    public void Attack(Enemy enemy)
    {
        DamageInstance damageInstance = new DamageInstance(
            Element, 
            enemy.EnemyData.Element, 
            Stats, 
            enemy.Stats
        );
        float damage = DamageCalculator.CalculateDamage(damageInstance);
        enemy.TakeDamage(damage);
    }
    public void SetElement(ElementType element)
    {
        Element = element;
    }
    public bool IsAlive()
    {
        return currentHealth > 0;
    }
}
