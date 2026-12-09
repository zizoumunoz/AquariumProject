using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TankSO", menuName = "Scriptable Objects/TankSO")]
public class TankSO : ScriptableObject
{
    public TankType type;
    public Sprite sprite;
    public TankAttribute startAttributes = new();
    public int price = 1;
    public List<FishSO> fishes = new();
    public List<TraitSO> traits = new();
    public string DisplayName => Localization.Get("tank." + type.ToString().ToLower());


    private void OnValidate()
    {
        fishes.Sort((x, y) => x.rarity - y.rarity);
    }
}

[Serializable]
public class Tank
{
    public List<SaveFish> fishes = new();
    public List<SaveDecoration> decorations = new();
    public TankType type = TankType.Fresh;
    public TankAttribute currentAttibutes = new();
    public List<int> marketRoll = new();
    public List<int> timesBought = new();
    public float lastRefresh = 0;
    public long refreshPrice = 1;
}

public enum TankType
{
    Fresh,
    Salty,
    Giant,
    Candy
}

[Serializable]
public class TankAttribute
{
    public TankAttribute()
    {

    }
    public TankAttribute(TankAttribute other)
    {
        oxigen = other.oxigen;
        temperature = other.temperature;
        algaeLevel = other.algaeLevel;
        pHLevel = other.pHLevel;
        salinity = other.salinity;
        light = other.light;
    }
    public float oxigen = 50;
    public float temperature = 50;
    public float algaeLevel = 0;
    public float pHLevel = 7;
    public float salinity = 50;
    public float light = 50;
}