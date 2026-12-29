using UnityEngine;

public enum ElementType
{
    Fire,
    Water,
    Wind,
    Light,
    Dark,
    None
}

[CreateAssetMenu(fileName = "Stat", menuName = "Stats/Stat")]
public class Stat : ScriptableObject
{
    [SerializeField] private string statName;
    [SerializeField] private float statValue;

    public string StatName => statName;
    public float StatValue => statValue;
    public void SetStatValue(float value)
    {
        statValue = value;
    }
    public void AddToStatValue(float value)
    {
        statValue += value;
    }
    public void Initialize(string name, float value)
    {
        statName = name;
        statValue = value;
    }
    public Stat(string name, float value)
    {
        statName = name;
        statValue = value;
    }
}
