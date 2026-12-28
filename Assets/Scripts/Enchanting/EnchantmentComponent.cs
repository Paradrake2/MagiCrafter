using UnityEngine;
using System.Collections.Generic;



public class EnchantmentComponent : ScriptableObject
{
    [SerializeField] private string componentName;
    [SerializeField] private Sprite icon;
    [SerializeField] private string description;
    // grid position in the enchantment grid
    [SerializeField] private int x;
    [SerializeField] private int y;
    [SerializeField] private List<EnchantmentComponent> adjacentComponents;
    [SerializeField] private float size = 1;
    [SerializeField] private float cost;
    [SerializeField] private EnchantmentCost enchantmentCost;
    public int X => x;
    public int Y => y;
    public string ComponentName => componentName;
    public Sprite Icon => icon;
    public string Description => description;
    public List<EnchantmentComponent> AdjacentComponents => adjacentComponents;
    public float Size => size;
    public float Cost => cost;
    public EnchantmentCost EnchantmentCost => enchantmentCost;
}
