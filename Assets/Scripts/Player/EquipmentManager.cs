using System.Collections.Generic;
using UnityEngine;

public static class EquipmentManager
{
    public static event System.Action OnEquipmentChanged;
    public static Weapon EquippedWeapon;
    public static Equipment Helmet;
    public static Equipment Chestplate;
    public static Equipment Leggings;
    public static Equipment Gloves;
    public static Equipment Boots;
    #region Equip Methods
    public static void EquipWeapon(Weapon weapon)
    {
        EquippedWeapon = weapon;
        OnEquipmentChanged?.Invoke();
    }
    public static void EquipHelmet(Equipment helmet)
    {
        Helmet = helmet;
        OnEquipmentChanged?.Invoke();
    }
    public static void EquipChestplate(Equipment chestplate)
    {
        Chestplate = chestplate;
        OnEquipmentChanged?.Invoke();
    }
    public static void EquipLeggings(Equipment leggings)
    {
        Leggings = leggings;
        OnEquipmentChanged?.Invoke();
    }
    public static void EquipGloves(Equipment gloves)
    {
        Gloves = gloves;
        OnEquipmentChanged?.Invoke();
    }
    public static void EquipBoots(Equipment boots)
    {
        Boots = boots;
        OnEquipmentChanged?.Invoke();
    }
    public static void UnequipGloves()
    {
        Gloves = null;
        OnEquipmentChanged?.Invoke();
    }
    public static void UnequipBoots()
    {
        Boots = null;
        OnEquipmentChanged?.Invoke();
    }
    
    public static void UnequipWeapon()
    {
        EquippedWeapon = null;
        OnEquipmentChanged?.Invoke();
    }
    public static void UnequipHelmet()
    {
        Helmet = null;
        OnEquipmentChanged?.Invoke();
    }
    public static void UnequipChestplate()
    {
        Chestplate = null;
        OnEquipmentChanged?.Invoke();
    }
    public static void UnequipLeggings()
    {
        Leggings = null;
        OnEquipmentChanged?.Invoke();
    }
    #endregion
    #region Unequip Methods
    public static void UnequipAll()
    {
        UnequipWeapon();
        UnequipHelmet();
        UnequipChestplate();
        UnequipLeggings();
        UnequipGloves();
        UnequipBoots();
    }
    #endregion
    #region Equip All Method
    public static void EquipAll(Weapon weapon, Equipment helmet, Equipment chestplate, Equipment leggings, Equipment gloves, Equipment boots)
    {
        EquipWeapon(weapon);
        EquipHelmet(helmet);
        EquipChestplate(chestplate);
        EquipLeggings(leggings);
        EquipGloves(gloves);
        EquipBoots(boots);
    }
    #endregion
    public static void Equip(Equipment equipment)
    {
        switch (equipment.EquipmentType)
        {
            case EquipmentType.Helmet:
                EquipHelmet(equipment);
                break;
            case EquipmentType.Chestplate:
                EquipChestplate(equipment);
                break;
            case EquipmentType.Leggings:
                EquipLeggings(equipment);
                break;
            case EquipmentType.Gloves:
                EquipGloves(equipment);
                break;
            case EquipmentType.Boots:
                EquipBoots(equipment);
                break;
            case EquipmentType.Weapon:
                EquipWeapon((Weapon)equipment);
                break;
        }
    }

    public static StatCollection GetTotalStats()
    {
        StatCollection totalStats = new StatCollection();
        if (EquippedWeapon != null)
            totalStats.Add(EquippedWeapon.StatCollection);
        if (Helmet != null)
            totalStats.Add(Helmet.StatCollection);
        if (Chestplate != null)
            totalStats.Add(Chestplate.StatCollection);
        if (Leggings != null)
            totalStats.Add(Leggings.StatCollection);
        if (Gloves != null)
            totalStats.Add(Gloves.StatCollection);
        if (Boots != null)
            totalStats.Add(Boots.StatCollection);
        return totalStats;
    }
    
    public static ElementType GetPlayerElement()
    {
        // default to none, add up elements from all equipped items, whichever element appears most frequently will be the player's element.
        ElementType playerElement = ElementType.None;
        Dictionary<ElementType, int> elementCount = new Dictionary<ElementType, int>();
        Equipment[] allEquipment = { EquippedWeapon, Helmet, Chestplate, Leggings, Gloves, Boots };
        foreach (var equip in allEquipment)
        {
            if (equip != null && equip.Element != ElementType.None)
            {
                if (!elementCount.ContainsKey(equip.Element))
                    elementCount[equip.Element] = 0;
                elementCount[equip.Element]++;
            }
        }
        int maxCount = 0;
        foreach (var kvp in elementCount)
        {
            if (kvp.Value > maxCount)
            {
                maxCount = kvp.Value;
                playerElement = kvp.Key;
            }
        }
        Debug.Log("Player Element: " + playerElement);
        return playerElement;
    }
}
