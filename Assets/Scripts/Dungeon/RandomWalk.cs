using System;
using System.Collections.Generic;
using UnityEngine;

// Adapted from the donor's RandomWalk.GenerateRoomBase/RunRandomWalk.
// A new path always starts on existing floor, keeping the room connected.
public static class RandomWalk
{
    public static HashSet<Vector2Int> GenerateRoomBase(int iterations, int walkLength, bool randomStart, System.Random random)
    {
        var floor = new HashSet<Vector2Int> { Vector2Int.zero };
        var positions = new List<Vector2Int> { Vector2Int.zero };
        var directions = new[] { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };
        var current = Vector2Int.zero;
        for (int i = 0; i < Mathf.Max(1, iterations); i++)
        {
            for (int j = 0; j < Mathf.Max(1, walkLength); j++)
            {
                current += directions[random.Next(directions.Length)];
                if (floor.Add(current)) positions.Add(current);
            }
            current = randomStart ? positions[random.Next(positions.Count)] : Vector2Int.zero;
        }
        return floor;
    }

    public static HashSet<Vector2Int> FindWallsInDirections(HashSet<Vector2Int> floor)
    {
        var walls = new HashSet<Vector2Int>();
        foreach (var pos in floor)
            for (int x = -1; x <= 1; x++)
                for (int y = -1; y <= 1; y++)
                {
                    var neighbor = pos + new Vector2Int(x, y);
                    if (!floor.Contains(neighbor)) walls.Add(neighbor);
                }
        return walls;
    }
}
