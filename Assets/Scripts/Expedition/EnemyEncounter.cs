using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EnemyWeight
{
    public EnemyData enemy;
    public float weight;
}

[CreateAssetMenu(fileName = "EnemyEncounter", menuName = "Encounters/EnemyEncounter")]
public class EnemyEncounter : Encounter
{
    public List<EnemyWeight> enemies;
    public int minEncounterSize;
    public int maxEncounterSize;
    private Enemy[] currentEnemies;
    private Enemy[] GetEnemiesForEncounter(int encounterSize, int floor)
    {
        Enemy[] encounterEnemies = new Enemy[encounterSize];
        for (int i = 0; i < encounterSize; i++)
        {
            float totalWeight = 0f;
            foreach (var enemyWeight in enemies)
            {
                totalWeight += enemyWeight.weight;
            }
            float randomValue = UnityEngine.Random.value * totalWeight;
            float cumulativeWeight = 0f;
            foreach (var enemyWeight in enemies)
            {
                cumulativeWeight += enemyWeight.weight;
                if (randomValue <= cumulativeWeight)
                {
                    encounterEnemies[i] = new Enemy(enemyWeight.enemy, floor);
                    break;
                }
            }
        }
        return encounterEnemies;
    }
    public override void RunEncounter(Map map, int stage, int floor)
    {
        Debug.Log("Running Enemy Encounter on Floor: " + floor + ", Stage: " + stage + ", Map: " + map.name);
        currentEnemies = GetEnemiesForEncounter(UnityEngine.Random.Range(minEncounterSize, maxEncounterSize + 1), floor); // Example encounter size
        // start combat
        Combat.Instance.StartCombat(currentEnemies, this);
    }
    public override void FinishEncounter(EncounterOutcome outcome)
    {
        Debug.Log("Enemy Encounter finished with outcome: " + outcome);
        // give rewards
        if (outcome == EncounterOutcome.Success)
        {
            // Example reward logic
            Debug.Log("Player receives rewards for defeating enemies.");
        }
    }
}
