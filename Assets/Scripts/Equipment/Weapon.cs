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
    [SerializeField] private WeaponType weaponType;
    public WeaponType Type => weaponType;
    public Weapon(WeaponType type, StatCollection collection, Enchantment ench = null) : base(EquipmentType.Weapon, collection, ench)
    {
        weaponType = type;
    }
    public void Attack(WeaponType type, Weapon weapon, Player player, Enemy target)
    {
        // Implement attack logic based on weapon type
        switch (type)
        {
            case WeaponType.Melee:
                PerformMeleeAttack(player, target);
                break;
            case WeaponType.Ranged:
                PerformRangedAttack(player, target);
                break;
            case WeaponType.Magic:
                PerformMagicAttack(player, target);
                break;
        }
    }
    private void PerformMeleeAttack(Player player, Enemy target)
    {
        // Implement melee attack logic
    }

    private void PerformRangedAttack(Player player, Enemy target)
    {
        // Implement ranged attack logic
    }

    private void PerformMagicAttack(Player player, Enemy target)
    {
        // Implement magic attack logic
    }
}
