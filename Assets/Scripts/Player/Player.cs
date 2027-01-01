using UnityEngine;

public class Player : MonoBehaviour
{
    void OnEnable()
    {
        EquipmentManager.OnEquipmentChanged += UpdateStats;
        EquipmentManager.OnEquipmentChanged += SetPlayerElementFromEquipment;
    }
    void OnDisable()
    {
        EquipmentManager.OnEquipmentChanged -= UpdateStats;
        EquipmentManager.OnEquipmentChanged -= SetPlayerElementFromEquipment;
    }
    [SerializeField] private StatCollection startingStats;
    public StatCollection Stats;
    public ElementType Element; // used for determining player's element type in combat
    public PlayerAttack playerAttack;
    // Expedition stats
    [SerializeField] private StatCollection expeditionStats;
    [SerializeField] private float currentHealth;

    void Start()
    {
        playerAttack = GetComponent<PlayerAttack>();
        Stats = new StatCollection();
        //Stats.CopyFrom(startingStats);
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

        StatCollection eStats = EquipmentManager.GetTotalStats();
        Stats.Add(eStats);
    
    }
    public void SetExpeditionStats()
    {
        expeditionStats = new StatCollection();
        UpdateStats();
        expeditionStats.CopyFrom(Stats);
        currentHealth = expeditionStats.GetStat("Health");
    }
    public void TakeDamage(float damage)
    {
        // if weapon is ranged, increase damage taken by 50%
        if (EquipmentManager.EquippedWeapon != null && EquipmentManager.EquippedWeapon.Type == WeaponType.Ranged)
        {
            damage *= 1.5f;
        }
        // if weapon is magic, increase damage taken by 25%
        if (EquipmentManager.EquippedWeapon != null && EquipmentManager.EquippedWeapon.Type == WeaponType.Magic)
        {
            damage *= 1.25f;
        }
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
    private void SetPlayerElementFromEquipment()
    {
        Element = GetPlayerElement();
    }
    public void SetElement(ElementType element)
    {
        Element = element;
    }
    public bool IsAlive()
    {
        return currentHealth > 0;
    }
    public ElementType GetPlayerElement()
    {
        return EquipmentManager.GetPlayerElement();
    }
}
