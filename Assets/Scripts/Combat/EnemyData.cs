using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Enemy/EnemyData")]
public class EnemyData : ScriptableObject
{
    public StatCollection baseStats;
    public StatCollection floorMultiplier;
    public ElementType affinity = ElementType.None;
    public RuntimeAnimatorController animatorController;
    public Sprite sprite;
    public StatCollection GetFloorStats(int floor)
    {
        var result = CreateInstance<StatCollection>();
        if (baseStats != null)
        {
            foreach (var stat in baseStats.Stats)
            {
                if (stat == null) continue;
                float multiplier = floorMultiplier != null && floorMultiplier.GetStatByName(stat.StatName) != null
                    ? floorMultiplier.GetStat(stat.StatName) : 1f;
                result.SetStat(stat.StatName, stat.StatValue * multiplier * Mathf.Max(1, floor));
            }
        }
        else
        {
            result.SetStat("Health", 24 + 8 * Mathf.Max(1, floor));
            result.SetStat("Damage", 4 + 2 * Mathf.Max(1, floor));
            result.SetStat("Defense", 1);
            result.SetStat("Attack Speed", 0.8f);
        }
        return result;
    }
}
