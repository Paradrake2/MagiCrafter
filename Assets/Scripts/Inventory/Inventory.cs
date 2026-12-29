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
    public List<ItemAmount> items;

    private void Awake()
    {
        if (items == null)
        {
            items = new List<ItemAmount>();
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
        }
        else
        {
            items.Add(new ItemAmount { item = item, amount = amount });
        }
    }
    public void RemoveItem(Item item, int amount)
    {
        ItemAmount existingItem = items.Find(i => i.item == item);
        if (existingItem != null)
        {
            existingItem.amount -= amount;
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

    void Start()
    {
        
    }

}
