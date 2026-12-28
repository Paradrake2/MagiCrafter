using UnityEngine;

public class Player : MonoBehaviour
{
    public EquipmentManager EquipmentManager { get; private set; }
    public StatCollection BaseStats { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EquipmentManager = GetComponent<EquipmentManager>();
        BaseStats = new StatCollection();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
