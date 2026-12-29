using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Enemy/EnemyData")]
public class EnemyData : ScriptableObject
{
    public StatCollection baseStats;
    public StatCollection floorMultiplier; // Multiplier applied to enemy stats based on the floor level
    // rewards for defeating the enemy, implemented later
    public StatCollection GetFloorStats(int floor)
    {
        StatCollection floorStats = new StatCollection();
        foreach (var stat in baseStats.Stats)
        {
            floorStats.SetStat(stat.StatName, stat.StatValue * floorMultiplier.GetStat(stat.StatName) * floor);
        }
        return floorStats;
    }
}
