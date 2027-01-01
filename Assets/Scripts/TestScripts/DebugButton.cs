using UnityEngine;

public class DebugButton : MonoBehaviour
{
    // this is changed to whatever i need to debug
    public Equipment EquipmentToEquip;
    public void OnClick()
    {
        TestExpedition();
    }
    private void TestExpedition()
    {
        Debug.Log("Testing map functionality.");
        Expedition.Instance.StartExpedition();
    }
    public void EquipItem()
    {
        if (EquipmentToEquip != null)
        {
            EquipmentManager.Equip(EquipmentToEquip);
        }
    }
    public void GenerateEquipment()
    {
        Equipment equipment = EquipmentGenerator.GenerateEquipmentFromEncounter(10, TreasureRarity.Legendary);
        Inventory.instance.AddEquipment(equipment);
        Debug.Log("Generated equipment: " + equipment.name);
    }
    public void GenerateEquipmentFromType()
    {
        Equipment equipment = EquipmentGenerator.GenerateEquipmentFromType(10, EquipmentType.Weapon, TreasureRarity.Legendary);
        Inventory.instance.AddEquipment(equipment);
        Debug.Log("Generated equipment: " + equipment.name);
    }
}
