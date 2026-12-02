using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public static class Localization
{
    private const string FolderPath = "Localization/";
    private const string FallbackLanguage = "en-Canada";
    private const string PrefsKey = "language";

    private static Dictionary<string, string> current;
    private static Dictionary<string, string> fallback;
    private static string currentLanguage;

    public static event Action OnLanguageChanged;

    public static string CurrentLanguage
    {
        get
        {
            EnsureLoaded();
            return currentLanguage;
        }
    }

    public static string Get(string key)
    {
        EnsureLoaded();

        string value;
        if (current.TryGetValue(key, out value)) return value;
        if (fallback.TryGetValue(key, out value)) return value;

        Debug.LogWarning("Missing translation key: " + key);
        return key;
    }

    public static string Get(string key, params object[] args)
    {
        return string.Format(Get(key), args);
    }

    public static void SetLanguage(string code)
    {
        EnsureLoaded();
        Load(code);
        PlayerPrefs.SetString(PrefsKey, code);
        OnLanguageChanged?.Invoke();
    }

    private static void EnsureLoaded()
    {
        if (current != null) return;

        fallback = Read(FallbackLanguage);
        Load(PlayerPrefs.GetString(PrefsKey, FallbackLanguage));
    }

    private static void Load(string code)
    {
        currentLanguage = code;
        current = code == FallbackLanguage ? fallback : Read(code);
    }

    private static Dictionary<string, string> Read(string code)
    {
        TextAsset file = Resources.Load<TextAsset>(FolderPath + code);
        if (file == null)
        {
            Debug.LogError("Language file not found: " + code);
            return new Dictionary<string, string>();
        }
        return JsonConvert.DeserializeObject<Dictionary<string, string>>(file.text);
    }


}
