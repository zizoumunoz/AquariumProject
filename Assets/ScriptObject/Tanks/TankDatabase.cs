using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[FilePath("Assets", FilePathAttribute.Location.ProjectFolder)]
public class TankDatabase : ScriptableObject
{
    private static TankDatabase Instance;
    public static TankDatabase instance
    {
        get
        {
            if (Instance == null)
            {
                Instance = Resources.Load<TankDatabase>("Database/TankDatabase");
                Debug.Log(Instance);
            }
            return Instance;
        }
    }
    public List<TankSO> tankSOs;
    public List<Tank> tanks;
    public Tank activeTank;

    private void OnValidate()
    {
        tankSOs.Sort((x, y) => x.type - y.type);
    }
}