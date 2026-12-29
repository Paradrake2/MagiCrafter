using UnityEngine;

public class EquipmentManager : MonoBehaviour
{
    public Weapon EquippedWeapon { get; private set; }
    public Equipment Helmet { get; private set; }
    public Equipment Chestplate { get; private set; }
    public Equipment Leggings { get; private set; }
    public Equipment Gloves { get; private set; }
    public Equipment Boots { get; private set; }
    #region Equip Methods
    public void EquipWeapon(Weapon weapon)
    {
        EquippedWeapon = weapon;
    }
    public void EquipHelmet(Equipment helmet)
    {
        Helmet = helmet;
    }
    public void EquipChestplate(Equipment chestplate)
    {
        Chestplate = chestplate;
    }
    public void EquipLeggings(Equipment leggings)
    {
        Leggings = leggings;
    }
    public void EquipGloves(Equipment gloves)
    {
        Gloves = gloves;
    }
    public void EquipBoots(Equipment boots)
    {
        Boots = boots;
    }
    public void UnequipGloves()
    {
        Gloves = null;
    }
    public void UnequipBoots()
    {
        Boots = null;
    }
    
    public void UnequipWeapon()
    {
        EquippedWeapon = null;
    }
    public void UnequipHelmet()
    {
        Helmet = null;
    }
    public void UnequipChestplate()
    {
        Chestplate = null;
    }
    public void UnequipLeggings()
    {
        Leggings = null;
    }
    #endregion
    #region Unequip Methods
    public void UnequipAll()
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
    public void EquipAll(Weapon weapon, Equipment helmet, Equipment chestplate, Equipment leggings, Equipment gloves, Equipment boots)
    {
        EquipWeapon(weapon);
        EquipHelmet(helmet);
        EquipChestplate(chestplate);
        EquipLeggings(leggings);
        EquipGloves(gloves);
        EquipBoots(boots);
    }
    #endregion
    
    public void Equip(Equipment equipment)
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


    private Equipment[] AllEquipment() => new Equipment[] { EquippedWeapon, Helmet, Chestplate, Leggings, Gloves, Boots };
    public float GetStat(string name)
    {
        float result = 0;
        foreach (var equipment in AllEquipment())
        {
            if (equipment == null) continue;
            result += equipment.StatCollection?.GetStat(name) ?? 0;
            result += equipment.Enchantment?.StatCollection?.GetStat(name) ?? 0;
        }
        return result;
    }
    public StatCollection GetTotalStats()
    {
        var total = ScriptableObject.CreateInstance<StatCollection>();
        foreach (var equipment in AllEquipment())
        {
            if (equipment == null) continue;
            total.Add(equipment.StatCollection);
            total.Add(equipment.Enchantment?.StatCollection);
        }
        return total;
    }
}
