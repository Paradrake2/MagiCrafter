using UnityEngine;

[CreateAssetMenu(fileName = "ModifierComponent", menuName = "Enchantment/ModifierComponent")]
public class ModifierComponent : EnchantmentComponent
{
    public float ModifierValue;
    public float ModifyValue(float value)
    {
        return value * ModifierValue;
    }
}
