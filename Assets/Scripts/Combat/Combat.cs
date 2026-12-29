using UnityEngine;
using System;

public class DamageInstance
{
    public ElementType attackerElement;
    public ElementType defenderElement;
    public StatCollection attackerStats = new StatCollection();
    public StatCollection defenderStats = new StatCollection();
}

public static class DamageCalculator
{
    public static Stat damage = StatDatabase.Instance.Damage;
    public static Stat defense = StatDatabase.Instance.Defense;
    public static float CalculateDamage(DamageInstance damageInstance)
    {
        float damage = damageInstance.attackerStats.GetStat(DamageCalculator.damage).StatValue;
        // Apply elemental modifiers if applicable
        if (damageInstance.attackerElement != ElementType.None && damageInstance.defenderElement != ElementType.None)
        {
            // Fire deals half damage to Water
            if (damageInstance.attackerElement == ElementType.Fire && damageInstance.defenderElement == ElementType.Water)
            {
                damage *= 0.5f;
            }
            // Water deals double damage to Fire
            if (damageInstance.attackerElement == ElementType.Water && damageInstance.defenderElement == ElementType.Fire)
            {
                damage *= 2f;
            }
            // Fire deals double damage to Wind
            if (damageInstance.attackerElement == ElementType.Fire && damageInstance.defenderElement == ElementType.Wind)
            {
                damage *= 2f;
            }
            // Wind deals half damage to Fire
            if (damageInstance.attackerElement == ElementType.Wind && damageInstance.defenderElement == ElementType.Fire)
            {
                damage *= 0.5f;
            }
            // Wind deals double damage to Water
            if (damageInstance.attackerElement == ElementType.Wind && damageInstance.defenderElement == ElementType.Water)
            {
                damage *= 2f;
            }
            // Water deals half damage to Wind
            if (damageInstance.attackerElement == ElementType.Water && damageInstance.defenderElement == ElementType.Wind)
            {
                damage *= 0.5f;
            }
            // Light deals double damage to Dark
            if (damageInstance.attackerElement == ElementType.Light && damageInstance.defenderElement == ElementType.Dark)
            {
                damage *= 2f;
            }
            // Dark deals double damage to Light
            if (damageInstance.attackerElement == ElementType.Dark && damageInstance.defenderElement == ElementType.Light)
            {
                damage *= 2f;
            }
            // Attacker has element but defender does not
        } else if (damageInstance.attackerElement != ElementType.None && damageInstance.defenderElement == ElementType.None)
        {
            damage *= 1.5f;
        }
        damage -= damageInstance.defenderStats.GetStat(DamageCalculator.defense).StatValue;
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
public class Combat : MonoBehaviour
{
    public void StartCombat()
    {
        // Implementation for starting combat goes here
        // move into position, 
    }
}
