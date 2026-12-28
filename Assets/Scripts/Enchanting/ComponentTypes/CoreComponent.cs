using UnityEngine;

[CreateAssetMenu(fileName = "CoreComponent", menuName = "Enchantment/CoreComponent")]
public class CoreComponent : EnchantmentComponent
{
    [SerializeField] private int capacityValue;    // how many enchantment components this core can support
    [SerializeField] private float modifierValue;    // inherent modifier value of this core component
    [SerializeField] private ElementType affinity;    // elemental affinity of this core component
    [SerializeField] private float maxCost;    // maximum cost this core component can support

    public ElementType Affinity => affinity;
    public int CapacityValue => capacityValue;
    public float ModifierValue => modifierValue;
    public float MaxCost => maxCost;

}
