using System;
using UnityEngine;
using System.Collections.Generic;

[Serializable]
public class EconomyListing
{
    public EconomyResource resource;
    public int amount;
}



public class EconomyDatabase : MonoBehaviour
{
    #region Singleton
    // singleton instance
    public static EconomyDatabase instance { get; private set; }
    private void Awake()
    {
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
    #endregion
    public EconomyListing gold;
    public EconomyListing souls;

    public EconomyListing GetListing(EconomyResource resource)
    {
        if (resource == gold.resource) return gold;
        if (resource == souls.resource) return souls;
        return null;
    }
    public void AddResource(EconomyResource resource, int amount)
    {
        EconomyListing listing = GetListing(resource);
        if (listing != null)
        {
            listing.amount += amount;
        }
    }
    public bool HasResource(EconomyResource resource, int amount)
    {
        EconomyListing listing = GetListing(resource);
        if (listing != null)
        {
            return listing.amount >= amount;
        }
        return false;
    }
    public bool SpendResource(EconomyResource resource, int amount)
    {
        if (HasResource(resource, amount))
        {
            AddResource(resource, -amount);
            return true;
        }
        return false;
    }
    
}
