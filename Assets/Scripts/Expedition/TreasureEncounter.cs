using UnityEngine;

public enum TreasureRarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary
}

public enum TreasureType
{
    Gold,
    Equipment,
    Consumable
}

[System.Serializable]
public class TreasureRarityChance
{
    public TreasureRarity treasureRarity;
    public float chance;
}
[System.Serializable]
public class TreasureTypeChance
{
    public TreasureType treasureType;
    public float chance;
}


[CreateAssetMenu(fileName = "TreasureEncounter", menuName = "Encounters/TreasureEncounter")]
public class TreasureEncounter : Encounter
{
    // can give gold, generate equipment based on floor level and map and other factors
    // returns neutral outcome always
    public TreasureRarityChance[] treasureRarityChances;
    public TreasureTypeChance[] treasureTypeChances;
    private TreasureRarity GetRandomTreasureRarity()
    {
        float totalWeight = 0f;
        foreach (var rarityChance in treasureRarityChances)
        {
            totalWeight += rarityChance.chance;
        }
        float randomValue = UnityEngine.Random.value * totalWeight;
        float cumulativeWeight = 0f;
        foreach (var rarityChance in treasureRarityChances)
        {
            cumulativeWeight += rarityChance.chance;
            if (randomValue <= cumulativeWeight)
            {
                return rarityChance.treasureRarity;
            }
        }
        return TreasureRarity.Common; // fallback
    }

    private TreasureType GetRandomTreasureType()
    {
        float totalWeight = 0f;
        foreach (var typeChance in treasureTypeChances)
        {
            totalWeight += typeChance.chance;
        }
        float randomValue = UnityEngine.Random.value * totalWeight;
        float cumulativeWeight = 0f;
        foreach (var typeChance in treasureTypeChances)
        {
            cumulativeWeight += typeChance.chance;
            if (randomValue <= cumulativeWeight)
            {
                return typeChance.treasureType;
            }
        }
        return TreasureType.Gold; // fallback
    }
    public override void RunEncounter(Map map, int stage, int floor)
    {
        TreasureRarity rarity = GetRandomTreasureRarity();
        TreasureType type = GetRandomTreasureType();
        if (type == TreasureType.Equipment)
        {
            Equipment equipment = EquipmentGenerator.GenerateEquipmentFromEncounter(floor, rarity);
            // Handle the generated equipment (e.g., add it to the player's inventory)
        }
        else if (type == TreasureType.Gold)
        {
            // Handle gold reward (e.g., add it to the player's gold)
        }
        else if (type == TreasureType.Consumable)
        {
            // Handle consumable reward (e.g., add it to the player's inventory)
        }
    }
    
}
