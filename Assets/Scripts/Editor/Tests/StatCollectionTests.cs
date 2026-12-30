using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

public class StatCollectionTests
{
    /**
    private readonly List<Object> createdObjects = new List<Object>();
    private Stat health;

    [SetUp]
    public void SetUp()
    {
        health = Create<Stat>();
        SetField(health, "statName", "Health");
    }

    [TearDown]
    public void TearDown()
    {
        for (int i = createdObjects.Count - 1; i >= 0; i--)
        {
            if (createdObjects[i] != null)
            {
                Object.DestroyImmediate(createdObjects[i]);
            }
        }
        createdObjects.Clear();
    }

    [Test]
    public void InspectorEntriesStoreIndependentValuesAndSerializeInline()
    {
        var first = Create<StatCollection>();
        var second = Create<StatCollection>();
        SetInspectorEntry(first, health, 100f);
        SetInspectorEntry(second, health, 25f);

        var restored = Create<StatCollection>();
        EditorJsonUtility.FromJsonOverwrite(EditorJsonUtility.ToJson(first), restored);

        Assert.That(first.GetStat(health), Is.EqualTo(100f));
        Assert.That(second.GetStat(health), Is.EqualTo(25f));
        Assert.That(restored.GetStat(health), Is.EqualTo(100f));
        Assert.That(restored.Stats[0].Stat, Is.SameAs(health));
    }

    [Test]
    public void CopiesAndSnapshotsOwnTheirEntries()
    {
        var source = Collection(100f);
        var copy = Create<StatCollection>();
        copy.CopyFrom(source);
        var snapshot = source.GetAllStats();

        Assert.That(copy.Stats[0], Is.Not.SameAs(source.Stats[0]));
        Assert.That(snapshot[0], Is.Not.SameAs(source.Stats[0]));
        SetInspectorEntry(source, health, 200f);

        Assert.That(copy.GetStat(health), Is.EqualTo(100f));
        Assert.That(snapshot[0].Value, Is.EqualTo(100f));
        copy.IncreaseStat(health, 10f);
        Assert.That(source.GetStat(health), Is.EqualTo(200f));
        Assert.That(copy.GetStat(health), Is.EqualTo(110f));
    }

    [Test]
    public void RepeatedEquipmentTotalsDoNotModifyEquipmentOrPreviousTotals()
    {
        var equipmentObject = new GameObject("Stat collection equipment test");
        createdObjects.Add(equipmentObject);
        var manager = equipmentObject.AddComponent<EquipmentManager>();
        var helmet = Create<Equipment>();
        var gloves = Create<Equipment>();
        helmet.SetStatCollection(Collection(10f));
        gloves.SetStatCollection(Collection(20f));
        manager.EquipHelmet(helmet);
        manager.EquipGloves(gloves);

        var first = manager.GetTotalStats();
        createdObjects.Add(first);
        var second = manager.GetTotalStats();
        createdObjects.Add(second);

        Assert.That(first.GetStat(health), Is.EqualTo(30f));
        Assert.That(second.GetStat(health), Is.EqualTo(30f));
        Assert.That(helmet.StatCollection.GetStat(health), Is.EqualTo(10f));
        Assert.That(gloves.StatCollection.GetStat(health), Is.EqualTo(20f));
        second.IncreaseStat(health, 5f);
        Assert.That(first.GetStat(health), Is.EqualTo(30f));
        Assert.That(helmet.StatCollection.GetStat(health), Is.EqualTo(10f));
    }

    [Test]
    public void PlayerUpdatesPreserveStartingStatsAndExpeditionSnapshot()
    {
        var playerObject = new GameObject("Stat collection player test");
        createdObjects.Add(playerObject);
        var manager = playerObject.AddComponent<EquipmentManager>();
        var player = playerObject.AddComponent<Player>();
        var startingStats = Collection(100f);
        SetField(player, "startingStats", startingStats);
        typeof(Player).GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic)
            .Invoke(player, null);
        createdObjects.Add(player.Stats);
        var helmet = Create<Equipment>();
        helmet.SetStatCollection(Collection(10f));
        manager.EquipHelmet(helmet);

        player.UpdateStats();
        player.SetExpeditionStats();
        var expeditionStats = (StatCollection)typeof(Player)
            .GetField("expeditionStats", BindingFlags.Instance | BindingFlags.NonPublic)
            .GetValue(player);
        createdObjects.Add(expeditionStats);
        player.UpdateStats();

        Assert.That(player.Stats.GetStat(health), Is.EqualTo(110f));
        Assert.That(startingStats.GetStat(health), Is.EqualTo(100f));
        player.Stats.IncreaseStat(health, 5f);
        Assert.That(expeditionStats.GetStat(health), Is.EqualTo(110f));
    }

    [Test]
    public void EnchantmentsAggregateSharedDefinitionsWithoutChangingEarlierResults()
    {
        var core = Place<CoreComponent>(0, 0);
        SetField(core, "capacityValue", 10);
        SetField(core, "maxCost", 100f);
        var firstStat = Place<StatComponent>(1, 0);
        var secondStat = Place<StatComponent>(0, 1);
        firstStat.stat = health;
        secondStat.stat = health;
        var firstValue = Place<ValueComponent>(2, 0);
        var secondValue = Place<ValueComponent>(0, 2);
        firstValue.Value = 10f;
        secondValue.Value = 20f;
        var components = new List<EnchantmentComponent>
        {
            core, firstStat, secondStat, firstValue, secondValue
        };
        string definitionBefore = EditorJsonUtility.ToJson(health);

        bool firstSuccess = EnchantmentCreator.GenerateFromComponents(components, out var first);
        Track(first);
        firstValue.Value = 5f;
        bool secondSuccess = EnchantmentCreator.GenerateFromComponents(components, out var second);
        Track(second);

        Assert.That(firstSuccess, Is.True);
        Assert.That(secondSuccess, Is.True);
        Assert.That(first.StatCollection.GetStat(health), Is.EqualTo(30f));
        Assert.That(second.StatCollection.GetStat(health), Is.EqualTo(25f));
        Assert.That(first.StatCollection.Stats.Count, Is.EqualTo(1));
        Assert.That(firstStat.stat, Is.SameAs(health));
        Assert.That(EditorJsonUtility.ToJson(health), Is.EqualTo(definitionBefore));
    }

    [Test]
    public void EnemyFloorStatsAreIndependentOfDefinitionsAndOtherEnemies()
    {
        var data = Create<EnemyData>();
        createdObjects.Add(data.baseStats);
        createdObjects.Add(data.floorMultiplier);
        data.baseStats.SetStat(health, 100f);
        data.floorMultiplier.SetStat(health, 2f);
        var first = data.GetFloorStats(3);
        var second = data.GetFloorStats(3);
        createdObjects.Add(first);
        createdObjects.Add(second);
        first.SetStat(health, 1f);

        Assert.That(second.GetStat(health), Is.EqualTo(600f));
        Assert.That(data.baseStats.GetStat(health), Is.EqualTo(100f));
        Assert.That(data.floorMultiplier.GetStat(health), Is.EqualTo(2f));
    }

    [Test]
    public void SelfCopyAndSelfAddKeepEntriesValid()
    {
        var collection = Collection(100f);
        collection.CopyFrom(collection);
        Assert.That(collection.GetStat(health), Is.EqualTo(100f));
        collection.Add(collection);
        Assert.That(collection.GetStat(health), Is.EqualTo(200f));
        Assert.That(collection.Stats.Count, Is.EqualTo(1));
    }

    [Test]
    public void MissingOrUnassignedStatsContributeZero()
    {
        var collection = Create<StatCollection>();
        SetInspectorEntry(collection, null, 100f);
        var total = Create<StatCollection>();
        total.Add(collection);

        Assert.That(collection.GetStat(health), Is.Zero);
        Assert.That(collection.GetStat("Health"), Is.Zero);
        Assert.That(total.Stats.Count, Is.Zero);
        total.SetStat(health, 10f);
        Assert.That(total.GetStat("Health"), Is.EqualTo(10f));
        total.RemoveStat(health);
        Assert.That(total.GetStat(health), Is.Zero);
    }

    private T Create<T>() where T : ScriptableObject
    {
        var instance = ScriptableObject.CreateInstance<T>();
        createdObjects.Add(instance);
        return instance;
    }

    private StatCollection Collection(float value)
    {
        var collection = Create<StatCollection>();
        collection.SetStat(health, value);
        return collection;
    }

    private T Place<T>(int x, int y) where T : EnchantmentComponent
    {
        var component = Create<T>();
        SetField(component, "x", x);
        SetField(component, "y", y);
        SetField(component, "adjacentComponents", new List<EnchantmentComponent>());
        return component;
    }

    private void Track(Enchantment enchantment)
    {
        if (enchantment != null)
        {
            createdObjects.Add(enchantment);
            createdObjects.Add(enchantment.StatCollection);
        }
    }

    private static void SetInspectorEntry(StatCollection collection, Stat stat, float value)
    {
        var serialized = new SerializedObject(collection);
        var entries = serialized.FindProperty("stats");
        entries.arraySize = 1;
        var entry = entries.GetArrayElementAtIndex(0);
        entry.FindPropertyRelative("stat").objectReferenceValue = stat;
        entry.FindPropertyRelative("value").floatValue = value;
        serialized.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetField(object target, string name, object value)
    {
        for (var type = target.GetType(); type != null; type = type.BaseType)
        {
            var field = type.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic |
                BindingFlags.Public | BindingFlags.DeclaredOnly);
            if (field != null)
            {
                field.SetValue(target, value);
                return;
            }
        }
        Assert.Fail("Missing field: " + name);
    }
    **/
}
