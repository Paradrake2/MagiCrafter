using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class DungeonMigrationChecks
{
    [MenuItem("Tools/MagiCrafter/Run Dungeon Migration Checks")]
    public static void Run()
    {
        var directions = new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        for (int seed = 0; seed < 20; seed++)
        {
            var floor = RandomWalk.GenerateRoomBase(30, 100, true, new System.Random(seed));
            var same = RandomWalk.GenerateRoomBase(30, 100, true, new System.Random(seed));
            Require(floor.SetEquals(same), "Seed reproducibility");
            var visited = new HashSet<Vector2Int> { Vector2Int.zero };
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(Vector2Int.zero);
            while (queue.Count > 0)
            {
                var pos = queue.Dequeue();
                foreach (var direction in directions)
                    if (floor.Contains(pos + direction) && visited.Add(pos + direction))
                        queue.Enqueue(pos + direction);
            }
            Require(visited.Count == floor.Count, "Connected room");
            Require(!RandomWalk.FindWallsInDirections(floor).Overlaps(floor), "Walls do not overlap floor");
        }
        Require(DamageCalculator.CalculateDamage(10, 3, ElementType.None, ElementType.None) == 7, "Defense");
        Require(DamageCalculator.CalculateDamage(10, 3, ElementType.Fire, ElementType.Wind) == 17, "Element");
        Require(DamageCalculator.CalculateDamage(1, 3, ElementType.None, ElementType.None) == 0, "Zero damage floor");
        var source = ScriptableObject.CreateInstance<StatCollection>();
        var total = ScriptableObject.CreateInstance<StatCollection>();
        var weapon = ScriptableObject.CreateInstance<Weapon>();
        var enchantment = ScriptableObject.CreateInstance<Enchantment>();
        var obj = new GameObject("Equipment check");
        try
        {
            source.SetStat("Damage", 5);
            total.Add(source);
            total.Add(source);
            Require(total.GetStat("Damage") == 10 && source.GetStat("Damage") == 5, "Stats are copied, not mutated");
            weapon.SetStatCollection(source);
            enchantment.SetStatCollection(total);
            weapon.SetEnchantment(enchantment);
            var manager = obj.AddComponent<EquipmentManager>();
            manager.Equip(weapon);
            Require(manager.GetStat("Damage") == 15, "Enchantment and equipment aggregation");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(obj);
            UnityEngine.Object.DestroyImmediate(weapon);
            UnityEngine.Object.DestroyImmediate(enchantment);
            foreach (var stat in source.Stats.Concat(total.Stats)) UnityEngine.Object.DestroyImmediate(stat);
            UnityEngine.Object.DestroyImmediate(source);
            UnityEngine.Object.DestroyImmediate(total);
        }
        Debug.Log("Dungeon migration checks passed.");
    }
    private static void Require(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException("Dungeon migration check failed: " + name);
    }
}
