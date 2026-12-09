using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Switches every TextMeshPro text in the scene between fonts.
/// Assign your existing left/right arrow buttons in the Inspector
/// using PreviousFont() and NextFont().
/// </summary>
public class FontSwitcher : MonoBehaviour
{
    private const string SaveKey = "FontIndex";

    [Header("Fonts")]
    [SerializeField] private TMP_FontAsset[] fonts;

    [Header("Optional UI Label")]
    [SerializeField] private TMP_Text fontLabel;

    [SerializeField] private string[] fontNames;

    [Header("Options")]
    [SerializeField] private bool applyToNewTexts = true;

    private int currentIndex;
    private float timer;

    private TMP_FontAsset CurrentFont
    {
        get
        {
            if (fonts == null || fonts.Length == 0)
                return null;

            return fonts[currentIndex];
        }
    }

    private void Awake()
    {
        currentIndex = PlayerPrefs.GetInt(SaveKey, 0);
    }

    private void Start()
    {
        if (fonts == null || fonts.Length == 0)
        {
            Debug.LogWarning("FontSwitcher: No fonts assigned.");
            return;
        }

        currentIndex = Mathf.Clamp(currentIndex, 0, fonts.Length - 1);

        ApplyToAll();
        UpdateLabel();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
        if (!applyToNewTexts)
            return;

        timer -= Time.unscaledDeltaTime;

        if (timer > 0f)
            return;

        timer = 1f;

        ApplyToAll();
    }

    public void NextFont()
    {
        if (fonts == null || fonts.Length == 0)
            return;

        currentIndex = (currentIndex + 1) % fonts.Length;

        SaveSelection();
        ApplyToAll();
        UpdateLabel();
    }

    public void PreviousFont()
    {
        if (fonts == null || fonts.Length == 0)
            return;

        currentIndex--;

        if (currentIndex < 0)
            currentIndex = fonts.Length - 1;

        SaveSelection();
        ApplyToAll();
        UpdateLabel();
    }

    private void SaveSelection()
    {
        PlayerPrefs.SetInt(SaveKey, currentIndex);
        PlayerPrefs.Save();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyToAll();
        UpdateLabel();
    }

    private void ApplyToAll()
    {
        TMP_FontAsset font = CurrentFont;

        if (font == null)
            return;

        TMP_Text[] texts = FindObjectsByType<TMP_Text>(
            FindObjectsInactive.Include);

        foreach (TMP_Text text in texts)
        {
            text.font = font;
        }
    }

    private void UpdateLabel()
    {
        if (fontLabel == null)
            return;

        if (fontNames != null &&
            currentIndex >= 0 &&
            currentIndex < fontNames.Length)
        {
            fontLabel.text = fontNames[currentIndex];
        }
        else if (CurrentFont != null)
        {
            fontLabel.text = CurrentFont.name;
        }
    }
}