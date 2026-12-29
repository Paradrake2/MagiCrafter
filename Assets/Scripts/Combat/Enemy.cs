using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float currentHealthStat;
    [SerializeField] private EnemyData enemyData;
    [SerializeField] private StatCollection floorStats = new StatCollection();


    public void Initialize(int floor)
    {
        floorStats = enemyData.GetFloorStats(floor);
        currentHealthStat = floorStats.GetStat("Health");
    }

    public void TakeDamage(float damage)
    {
        currentHealthStat -= damage;
        if (currentHealthStat < 0)
        {
            currentHealthStat = 0;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
