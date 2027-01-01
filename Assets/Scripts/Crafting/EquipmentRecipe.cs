using UnityEngine;

[CreateAssetMenu(fileName = "EquipmentRecipe", menuName = "CraftingEquipmentRecipe")]
public class EquipmentRecipe : ScriptableObject
{
    [SerializeField] private Equipment baseEquipment;
}
