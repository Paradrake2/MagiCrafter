using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Enemy/EnemyData")]
public class EnemyData : ScriptableObject
{
    public StatCollection baseStats;
    public float attackSpeed;
    public float floorMultiplier;
    public ElementType Element;
    private void OnEnable()
    {
        // Unity objects must be created after construction/deserialization.
        if (baseStats == null)
        {
            baseStats = new StatCollection();
        }
    }

    // rewards for defeating the enemy, implemented later
    public StatCollection GetFloorStats(int floor)
    {
        StatCollection floorStats = new StatCollection();
        foreach (var stat in baseStats.GetAllStats())
        {
            floorStats.SetStat(stat.Stat, stat.Value * floorMultiplier * floor);
            Debug.Log("Floor stat for " + stat.Stat + ": " + floorStats.GetStat(stat.Stat));
        }
        return floorStats;
    }
}
