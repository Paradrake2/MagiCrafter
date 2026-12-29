using UnityEngine;
using System;

public class DamageInstance
{
    public ElementType attackerElement;
    public ElementType defenderElement;
    public StatCollection attackerStats = null;
    public StatCollection defenderStats = null;
}

public static class DamageCalculator
{
    
    
    public static float CalculateDamage(DamageInstance damageInstance)
    {
        return CalculateDamage(damageInstance.attackerStats?.GetStat("Damage") ?? 0, damageInstance.defenderStats?.GetStat("Defense") ?? 0, damageInstance.attackerElement, damageInstance.defenderElement);
    }
    public static float CalculateDamage(float damage, float defense, ElementType attackerElement, ElementType defenderElement)
    {
        // Apply elemental modifiers if applicable
        if (attackerElement != ElementType.None && defenderElement != ElementType.None)
        {
            // Fire deals half damage to Water
            if (attackerElement == ElementType.Fire && defenderElement == ElementType.Water)
            {
                damage *= 0.5f;
            }
            // Water deals double damage to Fire
            if (attackerElement == ElementType.Water && defenderElement == ElementType.Fire)
            {
                damage *= 2f;
            }
            // Fire deals double damage to Wind
            if (attackerElement == ElementType.Fire && defenderElement == ElementType.Wind)
            {
                damage *= 2f;
            }
            // Wind deals half damage to Fire
            if (attackerElement == ElementType.Wind && defenderElement == ElementType.Fire)
            {
                damage *= 0.5f;
            }
            // Wind deals double damage to Water
            if (attackerElement == ElementType.Wind && defenderElement == ElementType.Water)
            {
                damage *= 2f;
            }
            // Water deals half damage to Wind
            if (attackerElement == ElementType.Water && defenderElement == ElementType.Wind)
            {
                damage *= 0.5f;
            }
            // Light deals double damage to Dark
            if (attackerElement == ElementType.Light && defenderElement == ElementType.Dark)
            {
                damage *= 2f;
            }
            // Dark deals double damage to Light
            if (attackerElement == ElementType.Dark && defenderElement == ElementType.Light)
            {
                damage *= 2f;
            }
            // Attacker has element but defender does not
        } else if (attackerElement != ElementType.None && defenderElement == ElementType.None)
        {
            damage *= 1.5f;
        }
        damage -= defense;
        if (damage < 0) damage = 0;
        return damage;
    }
    public static float CalculateDamageWithCrit(DamageInstance damageInstance, float critMultiplier)
    {
        float damage = CalculateDamage(damageInstance);
        damage *= critMultiplier;
        return damage;
    }
}

// Donor encounter: bump an enemy, position both actors, then automatic attacks
// on independent attack-speed timers. MagiCrafter owns damage and equipment.
[RequireComponent(typeof(PlayerAttack))]
public class Combat : MonoBehaviour
{
    private Player player;
    private PlayerMovement movement;
    private PlayerAttack attack;
    private RoomGenerator room;
    private Enemy target;
    private float playerTimer, enemyTimer, fleeUntil;
    public bool IsFighting => target != null;
    public Enemy Target => target;
    public float LastPlayerDamage { get; private set; }
    public float LastEnemyDamage { get; private set; }
    public void Initialize(Player owner, RoomGenerator generator)
    {
        player = owner;
        movement = owner.GetComponent<PlayerMovement>();
        attack = owner.GetComponent<PlayerAttack>();
        room = generator;
    }
    public void StartCombat(Enemy enemy)
    {
        if (IsFighting || enemy == null || enemy.IsDead || player.IsDead || Time.time < fleeUntil) return;
        if (Mathf.Abs(enemy.Cell.x - movement.Cell.x) + Mathf.Abs(enemy.Cell.y - movement.Cell.y) != 1) return;
        target = enemy;
        Vector3 center = room.Center(enemy.Cell);
        player.transform.position = center + Vector3.left * 0.5f;
        enemy.transform.position = center + Vector3.right * 0.5f;
        playerTimer = 0;
        enemyTimer = Interval(enemy.GetStat("Attack Speed")) * 0.6f;
        LastPlayerDamage = LastEnemyDamage = 0;
        enemy.Play("AttackIdle");
    }
    private static float Interval(float attackSpeed) => 1f / Mathf.Max(0.1f, attackSpeed);
    private void Update()
    {
        if (!IsFighting) return;
        if (player.IsDead || target.IsDead) { EndCombat(); return; }
        playerTimer -= Time.deltaTime;
        enemyTimer -= Time.deltaTime;
        if (playerTimer <= 0)
        {
            movement.Play("PlayerAttack");
            LastPlayerDamage = attack.Attack(target);
            playerTimer += Interval(player.GetStat("Attack Speed"));
            if (target.IsDead) { EndCombat(); return; }
        }
        if (enemyTimer <= 0)
        {
            target.Play("AttackEnemy");
            LastEnemyDamage = DamageCalculator.CalculateDamage(target.GetStat("Damage"), player.GetStat("Defense"), target.Affinity, player.DefenseElement);
            player.TakeDamage(LastEnemyDamage);
            enemyTimer += Interval(target.GetStat("Attack Speed"));
            if (player.IsDead) EndCombat();
        }
        if (IsFighting && UnityEngine.InputSystem.Keyboard.current?.fKey.wasPressedThisFrame == true) FleeCombat();
    }
    public void FleeCombat()
    {
        fleeUntil = Time.time + 0.5f;
        EndCombat();
    }
    public void EndCombat()
    {
        if (target == null) return;
        var enemy = target;
        target = null;
        movement.Teleport(movement.Cell);
        if (enemy.IsDead)
        {
            room.RemoveEnemy(enemy.Cell);
            Destroy(enemy.gameObject);
        }
        else
        {
            enemy.transform.position = room.Center(enemy.Cell);
            enemy.Play("IdleEnemy");
        }
    }
}
