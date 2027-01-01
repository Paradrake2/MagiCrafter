using UnityEngine;
using System.Collections.Generic;
using System;
[Serializable]
public class ItemAmount
{
    public Item item;
    public int amount;
}

public class Inventory : MonoBehaviour
{
    public static Inventory instance { get; private set; }
    public event Action<ItemAmount> OnItemAdded;
    public event Action<ItemAmount> OnItemRemoved;
    public event Action<Equipment> OnEquipmentAdded;
    public event Action<Equipment> OnEquipmentRemoved;
    public List<ItemAmount> items;
    public List<Equipment> equipment;
    private void Awake()
    {
        if (items == null)
        {
            items = new List<ItemAmount>();
        }
        if (equipment == null)
        {
            equipment = new List<Equipment>();
        }
        // singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void AddItem(Item item, int amount)
    {
        ItemAmount existingItem = items.Find(i => i.item == item);
        if (existingItem != null)
        {
            existingItem.amount += amount;
            OnItemAdded?.Invoke(existingItem);
        }
        else
        {
            ItemAmount newItem = new ItemAmount { item = item, amount = amount };
            items.Add(newItem);
            OnItemAdded?.Invoke(newItem);
        }
    }
    public void RemoveItem(Item item, int amount)
    {
        ItemAmount existingItem = items.Find(i => i.item == item);
        if (existingItem != null)
        {
            existingItem.amount -= amount;
            OnItemRemoved?.Invoke(existingItem);
            if (existingItem.amount <= 0)
            {
                items.Remove(existingItem);
            }
        }
    }
    public int GetItemAmount(Item item)
    {
        ItemAmount existingItem = items.Find(i => i.item == item);
        return existingItem != null ? existingItem.amount : 0;
    }
    public bool HasItem(Item item)
    {
        return GetItemAmount(item) > 0;
    }
    public void AddEquipment(Equipment newEquipment)
    {
        if (equipment == null)
        {
            equipment = new List<Equipment>();
        }
        equipment.Add(newEquipment);
        OnEquipmentAdded?.Invoke(newEquipment);
    }
    public void RemoveEquipment(Equipment existingEquipment)
    {
        if (equipment != null && equipment.Contains(existingEquipment))
        {
            equipment.Remove(existingEquipment);
            OnEquipmentRemoved?.Invoke(existingEquipment);
        }
    }
}
