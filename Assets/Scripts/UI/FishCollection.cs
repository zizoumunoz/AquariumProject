using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class FishCollection
{
    private static TankDatabase database;
    private static readonly List<List<bool>> discovered = new();
    public static event Action FishDiscovered;
    public static bool IsDiscovered(TankType type, int index)
    {
        return discovered[(int)type][index];
    }

    public static void Discover(TankType type, int index)
    {
        if (TankManager.instance.database.tankSOs[(int)type].fishes.Count <= index || IsDiscovered(type, index))
        {
            return;
        }
        discovered[(int)type][index] = true;
        FishDiscovered?.Invoke();
    }

    public static void Clear()
    {
        discovered.Clear();
    }

    // Reset list when game starts
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        if (database == null)
        {
            database = (TankDatabase)AssetDatabase.LoadAssetAtPath(
                AssetDatabase.GUIDToAssetPath(
                    AssetDatabase.FindAssets("t:" + typeof(TankDatabase).Name)[0]), typeof(TankDatabase)
                    );
        }
        discovered.Clear();
        for (int i = 0; i < database.tankSOs.Count; i++)
        {
            discovered.Add(new(new bool[database.tankSOs[i].fishes.Count]));
        }
    }
}
