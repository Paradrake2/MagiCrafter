using UnityEngine;

[System.Serializable]
public class Enemy
{
    public bool IsDefeated => currentHealthStat <= 0;
    public EnemyData EnemyData => enemyData;
    [SerializeField] private float currentHealthStat;
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private StatCollection floorStats; // stats used in combat for the current floor

    public StatCollection Stats => floorStats;
    public Enemy(EnemyData enemyData, int floor)
    {
        this.enemyData = enemyData;
        Initialize(floor);
    }

    public void Initialize(int floor)
    {
        floorStats = enemyData.GetFloorStats(floor);
        currentHealthStat = floorStats.GetStat("Health");
        Debug.Log("Enemy initialized with health: " + currentHealthStat);
    }
    public bool IsAlive()
    {
        return currentHealthStat > 0;
    }
    public void TakeDamage(float damage)
    {
        currentHealthStat -= damage;
        Debug.Log("Enemy took damage: " + damage + ", current health: " + currentHealthStat);
        if (currentHealthStat < 0)
        {
            currentHealthStat = 0;
            Combat.Instance.EnemyDefeated(this);
            Debug.Log("Enemy defeated.");
        }
    }
    public void Attack(Player player)
    {
        DamageInstance damageInstance = new DamageInstance(
            enemyData.Element,
            DetermineTargetElement.GetTargetElement(enemyData.Element),
            floorStats,
            player.Stats
        );
        float damage = DamageCalculator.CalculateDamage(damageInstance);
        player.TakeDamage(damage);
    }
    public float GetAttackInterval()
    {
        // if none found, default to 1
        float attackSpeed = 1 / enemyData.attackSpeed;
        return attackSpeed > 0 ? attackSpeed : 1;
    }
}
