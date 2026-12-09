using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Button that switches every TextMeshPro text in the scene between the fonts in the list.
/// The choice is saved, so it is applied again the next time the game opens
/// (in any scene that contains a FontSwitcher).
/// Put this on its own empty object, not on the button itself.
/// </summary>
public class FontSwitcher : MonoBehaviour
{
    private const string SaveKey = "FontIndex";

    [SerializeField] private Button switchButton;
    [Tooltip("The fonts to switch between, in order. Use TextMeshPro Font Assets.")]
    [SerializeField] private TMP_FontAsset[] fonts = new TMP_FontAsset[2];
    [Tooltip("Optional: a text on the button that shows which font is active.")]
    [SerializeField] private TMP_Text buttonLabel;
    [Tooltip("Also change texts that appear later (leaderboard rows, popups, spawned UI).")]
    [SerializeField] private bool applyToNewTexts = true;

    private int currentIndex;
    private float timer;

    private TMP_FontAsset CurrentFont
    {
        get
        {
            if (fonts == null || fonts.Length == 0) return null;
            return fonts[Mathf.Clamp(currentIndex, 0, fonts.Length - 1)];
        }
    }

    private void Awake()
    {
        currentIndex = PlayerPrefs.GetInt(SaveKey, 0);
        if (switchButton != null) switchButton.onClick.AddListener(NextFont);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        if (fonts == null || fonts.Length == 0)
        {
            Debug.LogWarning("FontSwitcher: no fonts assigned.", this);
            return;
        }

        currentIndex = Mathf.Clamp(currentIndex, 0, fonts.Length - 1);
        ApplyToAll();
        UpdateLabel();
    }

    private void Update()
    {
        if (!applyToNewTexts) return;

        timer -= Time.unscaledDeltaTime;
        if (timer > 0f) return;
        timer = 1f;

        ApplyToAll();
    }

    /// <summary>
    /// Switches to the next font in the list (and back to the first after the last).
    /// </summary>
    public void NextFont()
    {
        if (fonts == null || fonts.Length == 0) return;

        currentIndex = (currentIndex + 1) % fonts.Length;
        PlayerPrefs.SetInt(SaveKey, currentIndex);
        PlayerPrefs.Save();

        ApplyToAll();
        UpdateLabel();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyToAll();
    }

    private void ApplyToAll()
    {
        TMP_FontAsset font = CurrentFont;
        if (font == null) return;

        TMP_Text[] texts = FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (TMP_Text text in texts)
        {
            if (text.font != font) text.font = font;
        }
    }

    private void UpdateLabel()
    {
        if (buttonLabel == null) return;
        buttonLabel.text = "Font " + (currentIndex + 1);
    }
}