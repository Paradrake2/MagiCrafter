using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class MapEncounter
{
    public EncounterType encounterType;
    public List<Encounter> encounters;
    public float encounterWeight;
}



[CreateAssetMenu(fileName = "Map", menuName = "Map")]
public class Map : ScriptableObject
{
    public List<MapEncounter> mapEncounters;
    public int floorInterval = 0; // how many stages must be completed before progressing to the next floor
    public Encounter GetRandomEncounter()
    {
        float totalWeight = 0f;
        foreach (var mapEncounter in mapEncounters)
        {
            totalWeight += mapEncounter.encounterWeight;
        }
        float randomValue = UnityEngine.Random.value * totalWeight;
        float cumulativeWeight = 0f;
        foreach (var mapEncounter in mapEncounters)
        {
            cumulativeWeight += mapEncounter.encounterWeight;
            if (randomValue <= cumulativeWeight)
            {
                return mapEncounter.encounters[UnityEngine.Random.Range(0, mapEncounter.encounters.Count)];
            }
        }
        return null;
    }
    public bool ShouldProgressFloor(int currentStage)
    {
        return currentStage >= floorInterval;
    }
}
