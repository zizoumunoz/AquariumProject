using System;
using System.Collections.Generic;
using UnityEngine;

public class FishCollection
{
    public static List<List<bool>> discovered { get; private set; } = new();
    public static event Action FishDiscovered;
    private static bool InRange(TankType type, int index)
    {
        return index >= 0 && (int)type < discovered.Count && index < discovered[(int)type].Count;
    }

    public static bool IsDiscovered(TankType type, int index)
    {
        return InRange(type, index) && discovered[(int)type][index];
    }

    public static void Discover(TankType type, int index)
    {   
        if (!InRange(type, index) || IsDiscovered(type, index))
        {
            return;
        }
        discovered[(int)type][index] = true;
        FishDiscovered?.Invoke();
    }

    // Reset progress for a new game, keeping one list per tank so the album and Discover keep working
    public static void Clear()
    {
        foreach (List<bool> tank in discovered)
        {
            for (int i = 0; i < tank.Count; i++)
            {
                tank[i] = false;
            }
        }
    }

    // Reset list when game starts
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        discovered.Clear();
        for (int i = 0; i < TankDatabase.instance.tankSOs.Count; i++)
        {
            discovered.Add(new(new bool[TankDatabase.instance.tankSOs[i].fishes.Count]));
        }
    }

    public static void LoadSave()
    {
        for (int i = 0; i < discovered.Count; i++)
        {
            if (SaveAndLoad.save.discovered.Count <= i)
            {
                break;
            }
            for (int j = 0; j < discovered[i].Count; j++)
            {
                if (SaveAndLoad.save.discovered[i].discovered.Count <= j)
                {
                    break;
                }
                discovered[i][j] = SaveAndLoad.save.discovered[i].discovered[j];
            }
        }
    }
}
