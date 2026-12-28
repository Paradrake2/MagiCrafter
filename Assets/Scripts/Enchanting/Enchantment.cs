using UnityEngine;

[CreateAssetMenu(fileName = "Enchantment", menuName = "Enchantment/Enchantment")]
public class Enchantment : ScriptableObject
{
    [SerializeField] private StatCollection statCollection;
    [SerializeField] private ElementType affinity;
    public StatCollection StatCollection => statCollection;
    public ElementType Affinity => affinity;
    public void SetStatCollection(StatCollection collection)
    {
        statCollection = collection;
    }
    public void SetAffinity(ElementType element)
    {
        affinity = element;
    }
    public Enchantment(StatCollection collection, ElementType element)
    {
        statCollection = collection;
        affinity = element;
    }
}
