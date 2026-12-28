using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public Weapon EquippedWeapon { get; private set; }
    
    
    public void Attack()
    {
        if (EquippedWeapon == null)
            return;

        // Implement attack logic based on EquippedWeapon.Type
        switch (EquippedWeapon.Type)
        {
            case WeaponType.Melee:
                MeleeAttack();
                break;
            case WeaponType.Ranged:
                RangedAttack();
                break;
            case WeaponType.Magic:
                MagicAttack();
                break;
        }
    }
    
    public void EquipWeapon(Weapon weapon)
    {
        EquippedWeapon = weapon;
    }
    private void MeleeAttack()
    {
        // Implement melee attack logic here
    }
    private void RangedAttack()
    {
        // Implement ranged attack logic here
    }
    private void MagicAttack()
    {
        // Implement magic attack logic here
    }
}
