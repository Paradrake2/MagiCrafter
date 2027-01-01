using System.Collections.Generic;
using UnityEngine;

public class EquipmentDebugViewer : MonoBehaviour
{
    [SerializeField] private Weapon weapon;
    [SerializeField] private Equipment helmet;
    [SerializeField] private Equipment chestplate;
    [SerializeField] private Equipment leggings;
    [SerializeField] private Equipment gloves;
    [SerializeField] private Equipment boots;
    private void OnEnable()
    {
        EquipmentManager.OnEquipmentChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        EquipmentManager.OnEquipmentChanged -= Refresh;
    }

    private void Refresh()
    {
        weapon = EquipmentManager.EquippedWeapon;
        helmet = EquipmentManager.Helmet;
        chestplate = EquipmentManager.Chestplate;
        leggings = EquipmentManager.Leggings;
        gloves = EquipmentManager.Gloves;
        boots = EquipmentManager.Boots;
        
    }
}