using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class SaveAndLoad
{
    public static SaveFile save { get; private set; } = null;
    [Serializable]
    public class SaveDiscoved
    {
        public SaveDiscoved(List<bool> discovered)
        {
            this.discovered = discovered;
        }
        public List<bool> discovered = new();
    }
    [Serializable]
    public class SaveFile
    {
        public List<Tank> tankList = new();
        public long money;
        public List<SaveDiscoved> discovered = new();
        public long poopIncome = 1;
    }
    public static int slot = 0;
    private static string basePath = Settings.Instance.folder;
    private static string path
    {
        get
        {
            string folder = Settings.Instance.folder;

            // Make sure the directory exists
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            return folder;
        }
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Init()
    {
        string settingsPath = Path.Combine(basePath, $"Settings.txt");
        if (!File.Exists(settingsPath))
        {
            string settings = JsonUtility.ToJson(Settings.Instance);
            File.WriteAllText(settingsPath, settings);
        }
        else
        {
            Settings settings = JsonUtility.FromJson<Settings>(File.ReadAllText(settingsPath));
            Settings.Instance.animationDuration = settings.animationDuration;
            Settings.Instance.fishSize = settings.fishSize;
            Settings.Instance.decorationSize = settings.decorationSize;
            Settings.Instance.algaeSize = settings.algaeSize;
            Settings.Instance.folder = settings.folder;
        }
    }
    public static void UpdateSettings()
    {
        string settingsPath = Path.Combine(basePath, $"Settings.txt");
        string settings = JsonUtility.ToJson(Settings.Instance);
        File.WriteAllText(settingsPath, settings);
    }
    public static void SaveData()
    {
        string fullPath = Path.Combine(path, $"Save{slot}.txt");

        SaveFile save = new()
        {
            tankList = TankDatabase.instance.tanks,
            money = MoneyManager.Instance.money,
            discovered = FishCollection.discovered.Select(x => new SaveDiscoved(x)).ToList(),
            poopIncome = MoneyManager.Instance.poopIncome
        };
        string dataToSave = JsonUtility.ToJson(save);

        File.WriteAllText(fullPath, dataToSave);

        string settingsPath = Path.Combine(basePath, $"Settings.txt");
        string settings = JsonUtility.ToJson(Settings.Instance);
        File.WriteAllText(settingsPath, settings);
    }
    public static void LoadData(int slot)
    {
        string fullPath = Path.Combine(path, $"Save{slot}.txt");

        if (!File.Exists(fullPath))
        {
            save = null;
            return;
        }
        try
        {
            save = JsonUtility.FromJson<SaveFile>(File.ReadAllText(fullPath));
        }
        catch (Exception)
        {
            File.Delete(fullPath);
        }
    }
    public static bool ExistSlot(int slot)
    {
        string fullPath = Path.Combine(path, $"Save{slot}.txt");

        return File.Exists(fullPath);
    }
    public static void NewData()
    {
        save = null;
    }
    public static void DeleteData(int slot)
    {
        string fullPath = Path.Combine(path, $"Save{slot}.txt");
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }
    public static bool TryToSave(string newPath)
    {
        string fullPath = Path.Combine(newPath, $"Save{slot}.txt");
        Debug.Log(fullPath);

        if (File.Exists(fullPath))
        {
            return false;
        }

        SaveFile save = new()
        {
            tankList = new(),
            money = 0,
        };
        string dataToSave = JsonUtility.ToJson(save);

        try
        {
            File.WriteAllText(fullPath, dataToSave);
        }
        catch (Exception)
        {
            return false;
        }
        return true;
    }
    public static void Replace(string newPath)
    {
        for (int i = 0; i < 3; i++)
        {
            string fullOldPath = Path.Combine(path, $"Save{slot}.txt");
            string fullNewPath = Path.Combine(newPath, $"Save{slot}.txt");

            if (!File.Exists(fullOldPath))
            {
                continue;
            }

            File.WriteAllText(fullNewPath, File.ReadAllText(fullOldPath));
            File.Delete(fullOldPath);
        }
        Settings.Instance.folder = newPath;
    }
}