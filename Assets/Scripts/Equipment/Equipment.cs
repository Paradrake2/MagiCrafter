using UnityEngine;

public enum EquipmentType
{
    Helmet,
    Chestplate,
    Leggings,
    Gloves,
    Boots,
    Weapon
}

[CreateAssetMenu(fileName = "Equipment", menuName = "Equipment/Equipment")]
public class Equipment : ScriptableObject
{
    [SerializeField] private EquipmentType equipmentType;
    [SerializeField] private StatCollection statCollection;
    [SerializeField] private Enchantment enchantment;

    public EquipmentType EquipmentType => this is Weapon ? EquipmentType.Weapon : equipmentType;
    public StatCollection StatCollection => statCollection;
    public Enchantment Enchantment => enchantment;
    public void SetEnchantment(Enchantment ench)
    {
        enchantment = ench;
    }
    public void SetStatCollection(StatCollection collection)
    {
        statCollection = collection;
    }
    public void SetEquipmentType(EquipmentType type)
    {
        equipmentType = type;
    }
    public Equipment(EquipmentType type, StatCollection collection, Enchantment ench = null)
    {
        equipmentType = type;
        statCollection = collection;
        enchantment = ench;
    }
}
