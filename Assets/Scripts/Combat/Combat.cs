using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

public class DamageInstance
{
    public DamageInstance(ElementType attackerElement, ElementType defenderElement, StatCollection attackerStats, StatCollection defenderStats)
    {
        this.attackerElement = attackerElement;
        this.defenderElement = defenderElement;
        this.attackerStats = attackerStats;
        this.defenderStats = defenderStats;
    }
    public ElementType attackerElement;
    public ElementType defenderElement;
    public StatCollection attackerStats;
    public StatCollection defenderStats;
}
public static class DetermineTargetElement
{
    public static ElementType GetTargetElement(ElementType attackerElement)
    {
        switch (attackerElement)
        {
            case ElementType.Fire:
                return ElementType.Wind;
            case ElementType.Water:
                return ElementType.Fire;
            case ElementType.Wind:
                return ElementType.Water;
            case ElementType.Light:
                return ElementType.Dark;
            case ElementType.Dark:
                return ElementType.Light;
            default:
                return ElementType.None;
        }
    }
}
public static class DamageCalculator
{
    public static Stat damage = StatDatabase.Instance.Damage;
    public static Stat defense = StatDatabase.Instance.Defense;
    // in this method, multiplier is mainly to adjust elemental damage modifiers
    public static float CalculateDamage(DamageInstance damageInstance, float multiplier = 1f)
    {
        float damage = damageInstance.attackerStats.GetStat(DamageCalculator.damage);
        // Apply elemental modifiers if applicable
        if (damageInstance.attackerElement != ElementType.None && damageInstance.defenderElement != ElementType.None)
        {
            // Fire deals half damage to Water
            if (damageInstance.attackerElement == ElementType.Fire && damageInstance.defenderElement == ElementType.Water)
            {
                damage *= 0.5f / multiplier;
            }
            // Water deals double damage to Fire
            if (damageInstance.attackerElement == ElementType.Water && damageInstance.defenderElement == ElementType.Fire)
            {
                damage *= 2f * multiplier;
            }
            // Fire deals double damage to Wind
            if (damageInstance.attackerElement == ElementType.Fire && damageInstance.defenderElement == ElementType.Wind)
            {
                damage *= 2f * multiplier;
            }
            // Wind deals half damage to Fire
            if (damageInstance.attackerElement == ElementType.Wind && damageInstance.defenderElement == ElementType.Fire)
            {
                damage *= 0.5f / multiplier;
            }
            // Wind deals double damage to Water
            if (damageInstance.attackerElement == ElementType.Wind && damageInstance.defenderElement == ElementType.Water)
            {
                damage *= 2f * multiplier;
            }
            // Water deals half damage to Wind
            if (damageInstance.attackerElement == ElementType.Water && damageInstance.defenderElement == ElementType.Wind)
            {
                damage *= 0.5f / multiplier;
            }
            // Light deals double damage to Dark
            if (damageInstance.attackerElement == ElementType.Light && damageInstance.defenderElement == ElementType.Dark)
            {
                damage *= 2f * multiplier;
            }
            // Dark deals double damage to Light
            if (damageInstance.attackerElement == ElementType.Dark && damageInstance.defenderElement == ElementType.Light)
            {
                damage *= 2f * multiplier;
            }
            // for both light and dark elements, if defender has fire, wind, or water element, 1x mult * (multiplier / 2)
            if ((damageInstance.attackerElement == ElementType.Dark 
                || damageInstance.attackerElement == ElementType.Light) 
                && (damageInstance.defenderElement == ElementType.Fire 
                || damageInstance.defenderElement == ElementType.Wind 
                || damageInstance.defenderElement == ElementType.Water))
            {
                damage *= 1f * multiplier;
            }
            
            if (damageInstance.attackerElement == damageInstance.defenderElement)
            {
                damage *= 1f * multiplier;
            }
            // Attacker has element but defender does not
        } else if (damageInstance.attackerElement != ElementType.None && damageInstance.defenderElement == ElementType.None)
        {
            damage *= 1.5f * multiplier;
        }
        damage -= damageInstance.defenderStats.GetStat(StatDatabase.Instance.Defense);
        if (damage < 1) damage = 1; // minimum of 1 damage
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
    public event Action<EncounterOutcome> OnEncounterFinished;
    public event Action<Enemy> OnEnemyDefeated;
    public event Action OnCombatStarted;
    public event Action OnCombatEnded;

    public static Combat Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    [SerializeField] private List<Enemy> currentEnemies = new List<Enemy>();
    [SerializeField] private Player player;
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private EnemyEncounter currentEnemyEncounter;
    public void SetCurrentEnemyEncounter(EnemyEncounter enemyEncounter)
    {
        currentEnemyEncounter = enemyEncounter;
    }
    private void ResetEnemies()
    {
        currentEnemies.Clear();
    }
    public void StartCombat(Enemy[] enemies, EnemyEncounter enemyEncounter)
    {
        Debug.Log("Starting combat with " + enemies.Length + " enemies.");
        ResetEnemies();
        // Implementation for starting combat goes here
        // determine enemy 
        currentEnemies = enemies.ToList();
        currentEnemyEncounter = enemyEncounter;
        Debug.Log("Enemies set for combat: " + currentEnemies.Count);
        StartCoroutine(StartCombatCoroutine(enemies, enemyEncounter));
    }
    public IEnumerator StartCombatCoroutine(Enemy[] enemies, EnemyEncounter enemyEncounter)
    {
        Debug.Log("Starting combat with " + enemies.Length + " enemies.");
        Debug.Log("Combat loop iteration.");
        // enemies and player attack at intervals based on attack speed stat
        // Start player attack coroutine
        StartCoroutine(PlayerAttackCoroutine(player.GetAttackInterval()));
        // Start enemy attack coroutines
        foreach (var enemy in currentEnemies)
        {
            StartCoroutine(EnemyAttackCoroutine(enemy, enemy.GetAttackInterval()));
        }
        yield return null;
    }
    private IEnumerator PlayerAttackCoroutine(float attackInterval)
    {
        while (true)
        {
            if (!player.IsAlive())
            {
                EndCombat();
                yield break;
            }
            // Implementation for player attack goes here
            // if no more enemies, break out of the loop
            if (currentEnemies.Count == 0)
            {
                yield break;
            }
            //player.Attack(currentEnemies[UnityEngine.Random.Range(0, currentEnemies.Count)]); // Attack random enemy from the list
            playerAttack.Attack(currentEnemies[UnityEngine.Random.Range(0, currentEnemies.Count)]);
            yield return new WaitForSeconds(attackInterval);
        }
    }
    private IEnumerator EnemyAttackCoroutine(Enemy enemy, float attackInterval)
    {
        while (true)
        {
            if (!enemy.IsAlive())
            {
                yield break;
            }
            enemy.Attack(player);
            if (!player.IsAlive())
            {
                yield break;
            }
            yield return new WaitForSeconds(attackInterval);
        }
    }
    public void EnemyDefeated(Enemy enemy)
    {
        OnEnemyDefeated?.Invoke(enemy);
        currentEnemies = currentEnemies.Where(e => e != enemy).ToList();
        if (currentEnemies.Count == 0 && currentEnemyEncounter != null)
        {
            EndCombat();
        }
    }
    public void EndCombat()
    {
        StopCoroutine(PlayerAttackCoroutine(player.GetAttackInterval()));
        foreach (var enemy in currentEnemies)
        {
            StopCoroutine(EnemyAttackCoroutine(enemy, enemy.GetAttackInterval()));
        }
        currentEnemyEncounter.FinishEncounter(DetermineEncounterOutcome());
    }
    public EncounterOutcome DetermineEncounterOutcome()
    {
        EncounterOutcome outcome;
        if (currentEnemies == null || currentEnemies.Count == 0)
        {
            outcome = EncounterOutcome.Success;
        }
        else if (!player.IsAlive())
        {
            outcome = EncounterOutcome.Failure;
        }
        else
        {
            outcome = EncounterOutcome.Neutral;
        }
        OnEncounterFinished?.Invoke(outcome);
        return outcome;
    }
}
