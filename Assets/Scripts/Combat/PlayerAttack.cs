using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private void Awake()
    {
        Player = GetComponent<Player>();
    }
    public Player Player { get; private set; }
    
    public void Attack(Enemy enemy)
    {
        DamageInstance damageInstance = new DamageInstance(
            Player.Element, 
            enemy.EnemyData.Element, 
            Player.Stats, 
            enemy.Stats
        );
        float damage = DamageCalculator.CalculateDamage(damageInstance);
        if (EquipmentManager.EquippedWeapon == null)
        {
            Debug.Log("no weapon attack");
            enemy.TakeDamage(damage); // enemy takes damage with no special weapon effects
            return;
        }

        // Implement attack logic based on EquippedWeapon.Type
        switch (EquipmentManager.EquippedWeapon.Type)
        {
            case WeaponType.Melee:
                MeleeAttack(enemy);
                break;
            case WeaponType.Ranged:
                RangedAttack(enemy);
                break;
            case WeaponType.Magic:
                MagicAttack(enemy);
                break;
        }
    }
    public void EquipWeapon(Weapon weapon)
    {
        EquipmentManager.EquippedWeapon = weapon;
    }
    private void MeleeAttack(Enemy enemy)
    {
        DamageInstance damageInstance = new DamageInstance(
            Player.Element, 
            enemy.EnemyData.Element, 
            Player.Stats, 
            enemy.Stats
        );
        Debug.Log("melee attack");
        float damage = DamageCalculator.CalculateDamage(damageInstance);
        enemy.TakeDamage(damage);
    }
    private void RangedAttack(Enemy enemy)
    {
        DamageInstance damageInstance = new DamageInstance(
            Player.Element, 
            enemy.EnemyData.Element, 
            Player.Stats, 
            enemy.Stats
        );
        Debug.Log("ranged attack");
        float damage = DamageCalculator.CalculateDamage(damageInstance);
        enemy.TakeDamage(damage);
    }
    private void MagicAttack(Enemy enemy)
    {
        DamageInstance damageInstance = new DamageInstance(
            Player.Element, 
            enemy.EnemyData.Element, 
            Player.Stats, 
            enemy.Stats
        );
        Debug.Log("magic attack");
        float damage = DamageCalculator.CalculateDamage(damageInstance, EquipmentManager.EquippedWeapon?.DmgMultiplier ?? 2f);
        enemy.TakeDamage(damage);
    }
    
}
