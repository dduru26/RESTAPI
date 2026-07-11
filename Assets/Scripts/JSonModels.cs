using System;
using System.Collections.Generic;


[Serializable]
public class BinResponse
{
    public PlayerData record;
    public BinMetadata metadata;
}


[Serializable]
public class PlayerData
{
    public string playerName;
    public int level;
    public float health;
    public Vector3Data position;
    public List<InventoryItem> inventory;
}


[Serializable]
public class Vector3Data
{
    public float x;
    public float y;
    public float z;

    
    public UnityEngine.Vector3 ToVector3() => new UnityEngine.Vector3(x, y, z);
}


[Serializable]
public class InventoryItem
{
    public string itemName;
    public int quantity;
    public float weight;

    
    public float TotalWeight => weight * quantity;
}


[Serializable]
public class BinMetadata
{
    public string id;
    public string createdAt;
    public string name;
}