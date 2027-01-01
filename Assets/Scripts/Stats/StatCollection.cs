using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class StatCollection
{
    [SerializeField] private List<StatValue> stats = new List<StatValue>();

    public IReadOnlyList<StatValue> Stats => stats;

    public StatValue GetStatByName(string name)
    {
        return stats.Find(entry => entry != null && entry.Stat != null && entry.StatName == name);
    }

    public void AddStat(StatValue statValue)
    {
        if (statValue == null)
        {
            throw new ArgumentNullException(nameof(statValue));
        }
        AddStat(statValue.Stat, statValue.Value);
    }

    public void AddStat(Stat stat, float value)
    {
        IncreaseStat(stat, value);
    }

    public void RemoveStat(Stat stat)
    {
        stats.RemoveAll(entry => entry != null && entry.Stat == stat);
    }

    public void Add(StatCollection other)
    {
        if (other == null)
        {
            return;
        }
        // Snapshot entries so adding a collection to itself is also safe.
        foreach (StatValue entry in other.GetAllStats())
        {
            AddStat(entry);
        }
    }

    public void SetStat(Stat stat, float value)
    {
        if (stat == null)
        {
            throw new ArgumentNullException(nameof(stat));
        }

        int index = stats.FindIndex(entry => entry != null && entry.Stat == stat);
        // Replace the entry rather than exposing a mutable value to callers.
        StatValue entryValue = new StatValue(stat, value);
        if (index >= 0)
        {
            stats[index] = entryValue;
        }
        else
        {
            stats.Add(entryValue);
        }
    }

    public float GetStat(string name)
    {
        StatValue entry = GetStatByName(name);
        return entry != null ? entry.Value : 0f;
    }

    public float GetStat(Stat stat)
    {
        if (stat == null)
        {
            return 0f;
        }
        StatValue entry = stats.Find(value => value != null && value.Stat == stat);
        return entry != null ? entry.Value : 0f;
    }

    public List<StatValue> GetAllStats()
    {
        var copy = new List<StatValue>(stats.Count);
        foreach (StatValue entry in stats)
        {
            // An unassigned Inspector entry does not contribute to totals.
            if (entry != null && entry.Stat != null)
            {
                copy.Add(new StatValue(entry.Stat, entry.Value));
            }
        }
        return copy;
    }

    public void CopyFrom(StatCollection other)
    {
        if (other == this)
        {
            return;
        }

        stats.Clear();
        if (other != null)
        {
            stats.AddRange(other.GetAllStats());
        }
    }

    public void IncreaseStat(Stat stat, float value)
    {
        SetStat(stat, GetStat(stat) + value);
    }
    public bool HasStat(Stat stat)
    {
        return stats.Exists(entry => entry != null && entry.Stat == stat);
    }
}
