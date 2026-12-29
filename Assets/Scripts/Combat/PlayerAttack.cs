using UnityEngine;

[RequireComponent(typeof(Player))]
public class PlayerAttack : MonoBehaviour
{
    public Weapon EquippedWeapon => GetComponent<Player>().EquipmentManager.EquippedWeapon;
    public void EquipWeapon(Weapon weapon) => GetComponent<Player>().EquipmentManager.EquipWeapon(weapon);

    // All weapon types use the same auto-attack until their distinct behaviors are designed.
    public float Attack(Enemy target)
    {
        if (target == null || target.IsDead) return 0;
        var player = GetComponent<Player>();
        float damage = DamageCalculator.CalculateDamage(player.GetStat("Damage"), target.GetStat("Defense"), player.AttackElement, target.Affinity);
        if (Random.value < Mathf.Clamp01(player.GetStat("Critical Chance")))
            damage *= Mathf.Max(1, player.GetStat("Critical Damage"));
        target.TakeDamage(damage);
        player.Heal(damage * Mathf.Max(0, player.GetStat("Lifesteal")));
        return damage;
    }
}
