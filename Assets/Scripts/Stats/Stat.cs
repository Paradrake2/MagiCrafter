using System;
using UnityEngine;

[Serializable]
public enum ElementType
{
    None,
    Fire,
    Water,
    Wind,
    Light,
    Dark
}
[CreateAssetMenu(fileName = "Stat", menuName = "Stats/Stat")]
public class Stat : ScriptableObject
{
    [SerializeField] private string statName;

    public string StatName => statName;
}

[Serializable]
public class StatValue
{
    [SerializeField] private Stat stat;
    [SerializeField] private float value;

    public Stat Stat => stat;
    public string StatName => stat != null ? stat.StatName : string.Empty;
    public float Value => value;

    public StatValue(Stat stat, float value)
    {
        this.stat = stat;
        this.value = value;
    }
}
