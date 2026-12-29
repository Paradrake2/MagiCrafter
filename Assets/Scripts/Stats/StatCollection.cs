using UnityEngine;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "StatCollection", menuName = "Stats/StatCollection")]
public class StatCollection : ScriptableObject
{
    [SerializeField] private List<Stat> stats = new List<Stat>();

    public List<Stat> Stats => stats;
    public Stat GetStatByName(string name)
    {
        return stats.Find(stat => stat.StatName == name);
    }
    public void AddStat(Stat stat)
    {
        // Different instances can represent the same stat, so match by name.
        Stat existingStat = GetStatByName(stat.StatName);
        if (existingStat != null)
        {
            existingStat.AddToStatValue(stat.StatValue);
        }
        else
        {
            stats.Add(stat);
        }
    }
    public void RemoveStat(Stat stat)
    {
        if (stats.Contains(stat))
        {
            stats.Remove(stat);
        }
    }
    public void Add(StatCollection other)
    {
        foreach (Stat stat in other.Stats)
        {
            AddStat(stat);
        }
    }
    public void SetStat(string name, float value)
    {
        Stat existingStat = GetStatByName(name);
        if (existingStat != null)
        {
            existingStat.SetStatValue(value);
        }
        else
        {
            stats.Add(new Stat(name, value));
        }
    }
    public float GetStat(string name)
    {
        Stat stat = GetStatByName(name);
        return stat != null ? stat.StatValue : 0f;
    }
    public Stat GetStat(Stat stat)
    {
        return stats.Find(s => s.StatName == stat.StatName);
    }
}
