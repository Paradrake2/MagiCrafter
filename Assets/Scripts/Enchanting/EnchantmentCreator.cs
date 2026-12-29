using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public static class EnchantmentCreator
{
    public static bool GenerateFromComponents(List<EnchantmentComponent> components, out Enchantment enchantment)
    {
        enchantment = null;

        if (components == null || components.Count == 0)
            return false;

        EstablishConnections(components);

        if (!CheckForValidity(components) ||
            !CheckForSize(components, DetermineMaxSize(components)))
        {
            return false;
        }

        enchantment = ScriptableObject.CreateInstance<Enchantment>();

        enchantment.SetAffinity(DetermineAffinity(components));
        enchantment.SetStatCollection(DetermineStatCollection(components));
        // cost check
        float cost = DetermineTotalCost(components);
        if (cost > DetermineMaxCost(components))
            return false;

        // enchantment resource cost // to be implemented later, is separate from the size and total cost checks
        return true;
    }
    private static void EstablishConnections(List<EnchantmentComponent> components)
    {
        foreach (var component in components)
        {
            component.AdjacentComponents.Clear();

            foreach (var potentialAdjacent in components)
            {
                if (component != potentialAdjacent &&
                    Mathf.Abs(component.X - potentialAdjacent.X) +
                    Mathf.Abs(component.Y - potentialAdjacent.Y) == 1)
                {
                    component.AdjacentComponents.Add(potentialAdjacent);
                }
            }
        }
    }
    private static bool CheckForValidity(List<EnchantmentComponent> components)
    {
        // check that there is only one type of element component
        ElementType? foundElement = null;
        foreach (var component in components)
        {
            if (component is ElementComponent elementComponent)
            {
                if (foundElement == null)
                {
                    foundElement = elementComponent.Element;
                }
                else if (foundElement.HasValue && foundElement.Value != elementComponent.Element)
                {
                    return false;
                }
            }
        }
        // check for exactly one core component
        int coreCount = 0;
        foreach (var component in components)
        {
            if (component is CoreComponent)
            {
                coreCount++;
                if (coreCount > 1)
                {
                    return false;
                }
            }
        }
        if (coreCount != 1)
        {
            return false;
        }
        // is every component properly connected to at least one other component?
        foreach (var component in components)
        {
            if (component.AdjacentComponents.Count == 0)
            {
                return false;
            }
        }
        // For now, assume all configurations are valid
        return true;
    }
    private static bool CheckForSize(List<EnchantmentComponent> components, float maxSize)
    {
        float currentSize = 0;
        foreach (var component in components)
        {
            currentSize += component.Size;
            if (currentSize > maxSize)
            {
                return false;
            }
        }
        
        return true;
    }
    public static float DetermineMaxSize(List<EnchantmentComponent> components)
    {
        // determined by core capacity
        foreach (var component in components)
        {
            if (component is CoreComponent core)
            {
                return core.CapacityValue;
            }
        }
        return 0f; // no core component found, default to 0
    }
    // max cost is determined by core componenet
    private static float DetermineMaxCost(List<EnchantmentComponent> components)
    {
        foreach (var component in components)
        {
            if (component is CoreComponent core)
            {
                return core.MaxCost;
            }
        }
        return 0f; // no core component found, default to 0
    }
    private static float DetermineCost(List<EnchantmentComponent> components)
    {
        float totalCost = 0f;
        foreach (var component in components)
        {
            totalCost += component.Cost;
        }
        return totalCost;
    }
    private static float DetermineTotalCost(List<EnchantmentComponent> components)
    {
        float totalCost = DetermineCost(components);
        foreach (var component in components)
        {
            if (component is CostReductionComponent costReduction && IsCostReductionNextToCore(components))
            {
                totalCost -= costReduction.CostReduction;
            }
        }
        return totalCost;
    }
    private static bool HasCostReductionComponent(List<EnchantmentComponent> components)
    {
        foreach (var component in components)
        {
            if (component is CostReductionComponent)
            {
                return true;
            }
        }
        return false;
    }
    private static bool IsCostReductionNextToCore(List<EnchantmentComponent> components)
    {
        // only check this if there is actually a cost reduction component present
        bool hasCostReduction = HasCostReductionComponent(components);
        if (!hasCostReduction)
        {
            return true;
        }
        
        foreach (var component in components)
        {
            if (component is CoreComponent)
            {
                foreach (var adj in component.AdjacentComponents)
                {
                    if (adj is CostReductionComponent)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }
    private static bool BelowMaxCost(List<EnchantmentComponent> components, float maxCost)
    {
        float totalCost = DetermineCost(components);
        return totalCost <= maxCost;
    }
    private static ElementType DetermineAffinity(List<EnchantmentComponent> components)
    {
        foreach (var component in components)
        {
            if (component is ElementComponent affinityComponent)
            {
                return affinityComponent.Element;
            }
        }
        return ElementType.None; // or throw an exception if no element component is found, depending on your design
    }
    private static StatCollection DetermineStatCollection(List<EnchantmentComponent> components)
    {
        StatCollection stats = ScriptableObject.CreateInstance<StatCollection>();
        // Logic to determine the stat collection based on components goes here
        foreach (var component in components)
        {
            if (component is StatComponent statComponent)
            {
                // check for adjacent value components, if found, modify stat value
                float val = 0;
                foreach (var adj in statComponent.AdjacentComponents)
                {
                    val += CalculateModifiedValue(adj, adj.AdjacentComponents);
                }
                if (statComponent.stat != null)
                    stats.SetStat(statComponent.stat.StatName, stats.GetStat(statComponent.stat.StatName) + val);
            }
        }
        return stats; // return an empty StatCollection if no stat components are found
    }
    private static float CalculateModifiedValue(EnchantmentComponent component, List<EnchantmentComponent> adjacentComponents)
    {
        float modifiedValue = 0f;
        if (component is ValueComponent valueComponent)
        {
            modifiedValue = valueComponent.Value;
            foreach (var adj in adjacentComponents)
            {
                if (adj is ModifierComponent modifier)
                {
                    modifiedValue = modifier.ModifyValue(modifiedValue);
                }
            }
        }
        return modifiedValue;
    }
}
