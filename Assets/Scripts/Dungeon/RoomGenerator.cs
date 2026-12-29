using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class RoomGenerator : MonoBehaviour
{
    public Tilemap floorMap, wallMap;
    public RoomData Room { get; private set; }
    public IReadOnlyCollection<Vector2Int> Floor => floor;
    private HashSet<Vector2Int> floor = new HashSet<Vector2Int>();
    private readonly Dictionary<Vector2Int, Enemy> enemies = new Dictionary<Vector2Int, Enemy>();
    public int EnemyCount => enemies.Count;
    public Vector3 Center(Vector2Int cell) => floorMap.GetCellCenterWorld((Vector3Int)cell);
    public bool IsWalkable(Vector2Int cell) => floor.Contains(cell);
    public Enemy EnemyAt(Vector2Int cell) => enemies.TryGetValue(cell, out var enemy) && enemy != null && !enemy.IsDead ? enemy : null;
    public void RemoveEnemy(Vector2Int cell) => enemies.Remove(cell);

    public void Generate(RoomData room, int seed, System.Func<Vector2Int, EnemyData, Enemy> spawn)
    {
        Room = room;
        foreach (var enemy in enemies.Values) if (enemy != null) Destroy(enemy.gameObject);
        enemies.Clear();
        floorMap.ClearAllTiles();
        wallMap.ClearAllTiles();
        var random = new System.Random(seed);
        floor = RandomWalk.GenerateRoomBase(room.iterations, room.walkLength, room.startRandomlyEachIteration, random);
        var env = room.roomEnv;
        foreach (var cell in floor.OrderBy(p => p.x).ThenBy(p => p.y))
            floorMap.SetTile((Vector3Int)cell, env.floorTile[random.Next(env.floorTile.Length)]);
        foreach (var cell in RandomWalk.FindWallsInDirections(floor))
        {
            floorMap.SetTile((Vector3Int)cell, env.floorTile[0]);
            wallMap.SetTile((Vector3Int)cell, env.wallTile.ruleTile);
        }
        // Original weighted per-cell content generation, with a reserved player spawn.
        var cells = floor.Where(p => Mathf.Abs(p.x) + Mathf.Abs(p.y) > room.safeSpawnDistance)
            .OrderBy(p => p.x).ThenBy(p => p.y).ToList();
        for (int i = cells.Count - 1; i > 0; i--)
        {
            int index = random.Next(i + 1);
            (cells[i], cells[index]) = (cells[index], cells[i]);
        }
        int total = Mathf.Max(0, room.emptyWeight) + Mathf.Max(0, room.enemyWeight);
        if (total == 0 || room.enemyWeight <= 0) return;
        foreach (var cell in cells)
        {
            if (enemies.Count >= room.maxEnemies) break;
            if (random.Next(total) >= room.enemyWeight) continue;
            EnemyData data = room.potentialEnemies != null && room.potentialEnemies.Length > 0
                ? room.potentialEnemies[random.Next(room.potentialEnemies.Length)] : null;
            var enemy = spawn(cell, data);
            if (enemy != null) enemies.Add(cell, enemy);
        }
    }
}
