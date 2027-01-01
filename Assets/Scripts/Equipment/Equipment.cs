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

[System.Serializable]
[CreateAssetMenu(fileName = "Equipment", menuName = "Equipment/Equipment")]
public class Equipment : ScriptableObject
{
    [SerializeField] protected EquipmentType equipmentType;
    [SerializeField] protected StatCollection statCollection;
    [SerializeField] protected Enchantment enchantment;
    [SerializeField] protected ElementType element;
    public EquipmentType EquipmentType => equipmentType;
    public StatCollection StatCollection => statCollection;
    public Enchantment Enchantment => enchantment;
    public ElementType Element => element;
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
    public Equipment(EquipmentType type, StatCollection collection, Enchantment ench = null, ElementType elementType = ElementType.None)
    {
        equipmentType = type;
        statCollection = collection;
        enchantment = ench;
        element = elementType;
    }
}
