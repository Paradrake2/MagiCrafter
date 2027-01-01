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
}
