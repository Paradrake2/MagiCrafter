using UnityEngine;

public static class EquipmentGenerator
{
    private static float damagePerFloor = 2f;
    private static float defensePerFloor = 2f;
    private static float healthPerFloor = 25;
    private static float attackSpeedPerFloor = 0.05f;
    private static float criticalChancePerFloor = 0.01f;
    private static float critDamagePerFloor = 0.1f;
    private static float manaPerFloor = 10f;
    private static float healthRegenPerFloor = 15f;
    private static float manaRegenPerFloor = 10f;
    private static float lifestealPerFloor = 0.01f; // %, 1 = 100%
    private static float xpGainPerFloor = 0.05f;
    private static float goldMultiplierPerFloor = 0.05f;




    // definitely a way to consolidate the equipment generation logic to avoid repetition

    
    public static Equipment GenerateEquipmentFromType(int floor, EquipmentType type, TreasureRarity rarity)
    {
        Equipment equipment = DetermineType(type);
        equipment.SetEquipmentType(type);
        if (equipment is Weapon weapon)
        {
            // determine type
            weapon.Type = GetRandomWeaponType();
            weapon.SetMultiplier(weapon.DetermineMultiplier(weapon.Type));
        }
        equipment.SetStatCollection(new StatCollection());
        AddRandomStatsToEquipment(equipment, floor, rarity);
        equipment.SetElement(GetRandomElementType());
        return equipment;
    }
    public static Equipment GenerateEquipmentFromEncounter(int floor, TreasureRarity rarity)
    {
        EquipmentType equipmentType = GetRandomEquipmentType();
        return GenerateEquipmentFromType(floor, equipmentType, rarity);
    }
    private static void AddRandomStatsToEquipment(Equipment equipment, int floor, TreasureRarity rarity)
    {
        int statCount = Mathf.Clamp((int)rarity, 1, 5);
        for (int i = 0; i < statCount * 2; i++)
        {
            Stat stat = GetRandomStat();
            float value = GetStatValueForFloor(stat, floor);
            if (equipment.StatCollection.HasStat(stat))
            {
                equipment.StatCollection.IncreaseStat(stat, value);
            }
            else
            {
                equipment.StatCollection.AddStat(stat, value);
            }
        }
    }
    private static Stat GetRandomStat()
    {
        int statIndex = Random.Range(0, 12);
        switch (statIndex)
        {
            case 0: return StatDatabase.Instance.Damage; // damage
            case 1: return StatDatabase.Instance.Defense; // defense
            case 2: return StatDatabase.Instance.Health; // health
            case 3: return StatDatabase.Instance.AttackSpeed; // attack speed
            case 4: return StatDatabase.Instance.CriticalChance; // critical chance
            case 5: return StatDatabase.Instance.CriticalDamage; // critical damage
            case 6: return StatDatabase.Instance.Mana; // mana
            case 7: return StatDatabase.Instance.HealthRegen; // health regen
            case 8: return StatDatabase.Instance.ManaRegen; // mana regen
            case 9: return StatDatabase.Instance.Lifesteal; // lifesteal
            case 10: return StatDatabase.Instance.XpGain; // xp gain
            case 11: return StatDatabase.Instance.GoldMultiplier; // gold multiplier
            default: return StatDatabase.Instance.Damage;
        }
    }
    private static float GetStatValuePerFloor(Stat stat)
    {
        if (stat == StatDatabase.Instance.Damage) return damagePerFloor;
        if (stat == StatDatabase.Instance.Defense) return defensePerFloor;
        if (stat == StatDatabase.Instance.Health) return healthPerFloor;
        if (stat == StatDatabase.Instance.AttackSpeed) return attackSpeedPerFloor;
        if (stat == StatDatabase.Instance.CriticalChance) return criticalChancePerFloor;
        if (stat == StatDatabase.Instance.CriticalDamage) return critDamagePerFloor;
        if (stat == StatDatabase.Instance.Mana) return manaPerFloor;
        if (stat == StatDatabase.Instance.HealthRegen) return healthRegenPerFloor;
        if (stat == StatDatabase.Instance.ManaRegen) return manaRegenPerFloor;
        if (stat == StatDatabase.Instance.Lifesteal) return lifestealPerFloor;
        if (stat == StatDatabase.Instance.XpGain) return xpGainPerFloor;
        if (stat == StatDatabase.Instance.GoldMultiplier) return goldMultiplierPerFloor;
        return 0f;
    }
    private static float GetStatValueForFloor(Stat stat, int floor)
    {
        return GetStatValuePerFloor(stat) * floor;
    }
    private static ElementType GetRandomElementType()
    {
        int elementIndex = Random.Range(0, 6);
        switch (elementIndex)
        {
            case 0: return ElementType.None;
            case 1: return ElementType.Fire;
            case 2: return ElementType.Water;
            case 3: return ElementType.Wind;
            case 4: return ElementType.Dark;
            case 5: return ElementType.Light;
            default: return ElementType.None;
        }
    }
    private static EquipmentType GetRandomEquipmentType()
    {
        int typeIndex = Random.Range(0, 6);
        switch (typeIndex)
        {
            case 0: return EquipmentType.Helmet;
            case 1: return EquipmentType.Chestplate;
            case 2: return EquipmentType.Leggings;
            case 3: return EquipmentType.Gloves;
            case 4: return EquipmentType.Boots;
            case 5: return EquipmentType.Weapon;
            default: return EquipmentType.Helmet;
        }
    }
    private static Equipment DetermineType(EquipmentType type)
    {
        if (type == EquipmentType.Helmet) return ScriptableObject.CreateInstance<Equipment>();
        if (type == EquipmentType.Chestplate) return ScriptableObject.CreateInstance<Equipment>();
        if (type == EquipmentType.Leggings) return ScriptableObject.CreateInstance<Equipment>();
        if (type == EquipmentType.Gloves) return ScriptableObject.CreateInstance<Equipment>();
        if (type == EquipmentType.Boots) return ScriptableObject.CreateInstance<Equipment>();
        if (type == EquipmentType.Weapon)
        {
            // generate weapon type
            return ScriptableObject.CreateInstance<Weapon>();
        } 
            
        return ScriptableObject.CreateInstance<Equipment>();
    }
    private static WeaponType GetRandomWeaponType()
    {
        int weaponIndex = Random.Range(0, 3);
        switch (weaponIndex)
        {
            case 0: return WeaponType.Melee;
            case 1: return WeaponType.Ranged;
            case 2: return WeaponType.Magic;
            default: return WeaponType.Melee;
        }
    }
}
