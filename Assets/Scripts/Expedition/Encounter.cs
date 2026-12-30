using UnityEngine;
using System;

public enum EncounterType
{
    Enemy,
    Environment,
    Treasure,
    Special,
    Boss
}
[Serializable]
public enum EncounterOutcome
{
    Success,
    Failure,
    Neutral
}

public class Encounter : ScriptableObject
{
    public EncounterType encounterType;
    public virtual void RunEncounter(Map map, int stage, int floor){}
    public virtual EncounterOutcome FinishEncounter(){ return EncounterOutcome.Neutral; }
    
}
