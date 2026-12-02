using UnityEngine;
using UnityEngine.InputSystem;

// Debug only: left/right arrow cycles through the available languages.
public class LanguageDebugSwitcher : MonoBehaviour
{
    [SerializeField] private string[] languages = { "en-Canada", "pt-BR", "fr", "es" };

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.rightArrowKey.wasPressedThisFrame) Cycle(1);
        else if (keyboard.leftArrowKey.wasPressedThisFrame) Cycle(-1);
    }

    private void Cycle(int step)
    {
        int index = System.Array.IndexOf(languages, Localization.CurrentLanguage);
        index = (index + step + languages.Length) % languages.Length;

        Localization.SetLanguage(languages[index]);
        Debug.Log("[Language] " + languages[index]);
    }
}