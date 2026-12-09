using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [SerializeField] private string key;

    private TMP_Text label;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        Localization.OnLanguageChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        Localization.OnLanguageChanged -= Refresh;
    }

    private void Refresh()
    {
        label.text = Localization.Get(key);
    }

}
