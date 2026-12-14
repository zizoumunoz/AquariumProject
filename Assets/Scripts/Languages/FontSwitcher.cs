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
    private const string SaveKey = "FontIndex";
    private const string FolderPath = "Fonts/";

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
        Instance.currentIndex = PlayerPrefs.GetInt(SaveKey, 0);
        if (Instance.fonts == null || Instance.fonts.Length == 0)
        {
            Debug.LogWarning("FontSwitcher: No fonts assigned.");
            return;
        }

        Instance.currentIndex = Mathf.Clamp(Instance.currentIndex, 0, Instance.fonts.Length - 1);

        Instance.ApplyToAll();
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
        PlayerPrefs.SetInt(SaveKey, currentIndex);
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
        currentIndex = 0;

        SaveSelection();
        ApplyToAll();
    }
}