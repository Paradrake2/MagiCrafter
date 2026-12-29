using UnityEngine;

[CreateAssetMenu(fileName = "RoomData", menuName = "Dungeon/Room Data")]
public class RoomData : ScriptableObject
{
    public RoomEnvironment roomEnv;
    [Min(1)] public int iterations = 30;
    [Min(1)] public int walkLength = 100;
    public bool startRandomlyEachIteration = true;
    [Min(0)] public int emptyWeight = 20;
    [Min(0)] public int enemyWeight = 1;
    [Min(0)] public int maxEnemies = 16;
    [Min(0)] public int safeSpawnDistance = 3;
    public EnemyData[] potentialEnemies;
}
