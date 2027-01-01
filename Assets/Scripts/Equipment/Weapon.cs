using UnityEngine;

// weapon type determines combat style and attack behavior
// melee weapons are all around average, no weaknesses or strengths
// ranged is high damage but lower defense
// magic is stronger with elemental matchups but weaker otherwise
[System.Serializable]
public enum WeaponType
{
    Melee,
    Ranged,
    Magic
}


[CreateAssetMenu(fileName = "Weapon", menuName = "Equipment/Weapon")]
public class Weapon : Equipment
{
    public WeaponType Type;
    [SerializeField] private float dmgMultiplier;
    public Weapon(WeaponType type, StatCollection collection, Enchantment ench = null) : base(EquipmentType.Weapon, collection, ench)
    {
        Type = type;
        dmgMultiplier = DetermineMultiplier(type);

    }
    private float DetermineMultiplier(WeaponType type)
    {
        float multiplier = dmgMultiplier;
        if (type == WeaponType.Magic)
        {
            multiplier *= 1.5f;
        }
        return multiplier;
    }
    public float DmgMultiplier => dmgMultiplier;
}
