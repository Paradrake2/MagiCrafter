using UnityEngine;

public enum WeaponType
{
    Melee,
    Ranged,
    Magic
}


[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]
public class Weapon : Equipment
{
    public WeaponType Type { get; private set; }
    public Weapon(WeaponType type, StatCollection collection, Enchantment ench = null) : base(EquipmentType.Weapon, collection, ench)
    {
        Type = type;
    }
}
