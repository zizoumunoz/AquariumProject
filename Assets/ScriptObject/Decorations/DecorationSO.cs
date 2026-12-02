using System;
using UnityEngine;

[CreateAssetMenu(fileName = "DecorationSO", menuName = "Scriptable Objects/DecorationSO")]
public class DecorationSO : ScriptableObject
{
    public GameObject prefab;
    public Sprite sprite;
    public TankAttribute currentAttibutes = new();
    public string description;
    public int price = 100;
    public bool restrictPlacement = false;

    [Header("Localization")]
    public string id;
    public string DisplayName => Localization.Get("deco." + id + ".name");
    public string DisplayDescription => Localization.Get("deco." + id + ".desc");
}
