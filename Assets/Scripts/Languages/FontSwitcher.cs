using TMPro;
using UnityEngine;

public class FontSwitcher
{
    private static FontSwitcher instance;
    public static FontSwitcher Instance
    {
        get
        {
            return instance ??= new();
        }
    }
    private const string SaveKey = "FontName";
    private const string LegacySaveKey = "FontIndex";
    private const string FolderPath = "Fonts/";
    private const string DefaultFontName = "Coiny-Regular SDF";

    private TMP_FontAsset[] fonts;

    private int currentIndex;

    public TMP_FontAsset CurrentFont
    {
        get
        {
            if (fonts == null || fonts.Length == 0)
                return null;

            return fonts[currentIndex];
        }
    }

    [RuntimeInitializeOnLoadMethod]
    private static void Start()
    {
        Instance.fonts = Resources.LoadAll<TMP_FontAsset>(FolderPath);
        if (Instance.fonts == null || Instance.fonts.Length == 0)
        {
            Debug.LogWarning("FontSwitcher: No fonts assigned.");
            return;
        }

        // The old index-based setting broke whenever fonts were added or removed, so it is dropped.
        PlayerPrefs.DeleteKey(LegacySaveKey);

        string savedName = PlayerPrefs.GetString(SaveKey, DefaultFontName);
        Instance.currentIndex = Instance.IndexOf(savedName);
        if (Instance.currentIndex < 0) Instance.currentIndex = Instance.DefaultIndex();

        Instance.ApplyToAll();
    }

    private int IndexOf(string fontName)
    {
        return System.Array.FindIndex(fonts, f => f.name == fontName);
    }

    private int DefaultIndex()
    {
        int index = IndexOf(DefaultFontName);
        if (index < 0)
        {
            Debug.LogWarning($"FontSwitcher: Default font '{DefaultFontName}' not found in Resources/{FolderPath}, using '{fonts[0].name}'.");
            return 0;
        }
        return index;
    }

    public void Cycle(int cycle)
    {
        if (fonts == null || fonts.Length == 0)
            return;

        currentIndex += cycle + fonts.Length;

        currentIndex %= fonts.Length;

        SaveSelection();
        ApplyToAll();
    }

    private void SaveSelection()
    {
        PlayerPrefs.SetString(SaveKey, CurrentFont.name);
        PlayerPrefs.Save();
    }

    private void ApplyToAll()
    {
        TMP_FontAsset font = CurrentFont;

        if (font == null)
            return;

        TMP_Text[] texts = GameObject.FindObjectsByType<TMP_Text>(
            FindObjectsInactive.Include);

        foreach (TMP_Text text in texts)
        {
            text.font = font;
        }
    }
    public void ResetFont()
    {
        if (fonts == null || fonts.Length == 0)
            return;

        currentIndex = DefaultIndex();

        SaveSelection();
        ApplyToAll();
    }
}