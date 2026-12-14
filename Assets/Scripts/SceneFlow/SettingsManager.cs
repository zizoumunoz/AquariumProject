using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public SliderValue animationDurationValue;
    public SliderValue fishSizeValue;
    public SliderValue decorationSizeValue;
    public SliderValue algaeSizeValue;
    public TMP_InputField pathInput;
    public TextMeshProUGUI languageText;
    public TextMeshProUGUI fontText;
    private void OnEnable()
    {
        animationDurationValue.Set(Settings.Instance.animationDuration, "s");
        fishSizeValue.Set(Settings.Instance.fishSize, "");
        decorationSizeValue.Set(Settings.Instance.decorationSize, "");
        algaeSizeValue.Set(Settings.Instance.algaeSize, "");
        pathInput.text = Settings.Instance.folder;
#if UNITY_WEBGL && !UNITY_EDITOR
        pathInput.interactable = false;
#endif
        languageText.text = Localization.CurrentLanguage;
        fontText.text = FontSwitcher.Instance.CurrentFont.name;
    }
    public void ChangedAnimationDuration()
    {
        if (animationDurationValue.slider.value != Settings.Instance.animationDuration)
        {
            Settings.Instance.animationDuration = animationDurationValue.slider.value;
            animationDurationValue.Set(Settings.Instance.animationDuration, "s");
            return;
        }
        else if (animationDurationValue.inputText.text.Trim().Length < 1)
        {
            return;
        }

        string newValue = animationDurationValue.inputText.text.Trim();
        if (newValue[^1] == 's' || newValue[^1] == 'S')
        {
            newValue = newValue[..^1].Trim();
        }

        float newValuefloat = animationDurationValue.slider.value;
        try
        {
            newValuefloat = float.Parse(newValue);
        }
        catch (Exception)
        {
        }

        newValuefloat = Mathf.Clamp(newValuefloat, animationDurationValue.slider.minValue, animationDurationValue.slider.maxValue);

        Settings.Instance.animationDuration = newValuefloat;
        animationDurationValue.Set(Settings.Instance.animationDuration, "s");
        SaveAndLoad.UpdateSettings();
    }
    public void ChangedFishSize()
    {
        if (fishSizeValue.slider.value != Settings.Instance.fishSize)
        {
            Settings.Instance.fishSize = (int)fishSizeValue.slider.value;
            fishSizeValue.Set(Settings.Instance.fishSize, "");
            return;
        }
        else if (fishSizeValue.inputText.text.Trim().Length < 1)
        {
            return;
        }

        string newValue = fishSizeValue.inputText.text.Trim();
        float newValuefloat = fishSizeValue.slider.value;
        try
        {
            newValuefloat = float.Parse(newValue);
        }
        catch (Exception)
        {
        }

        newValuefloat = Mathf.Clamp(newValuefloat, fishSizeValue.slider.minValue, fishSizeValue.slider.maxValue);

        Settings.Instance.fishSize = Mathf.FloorToInt(newValuefloat);
        fishSizeValue.Set(Settings.Instance.fishSize, "");
        SaveAndLoad.UpdateSettings();
    }
    public void ChangedDecorationSize()
    {
        if (decorationSizeValue.slider.value != Settings.Instance.decorationSize)
        {
            Settings.Instance.decorationSize = (int)decorationSizeValue.slider.value;
            decorationSizeValue.Set(Settings.Instance.decorationSize, "");
            return;
        }
        else if (decorationSizeValue.inputText.text.Trim().Length < 1)
        {
            return;
        }

        string newValue = decorationSizeValue.inputText.text.Trim();
        float newValuefloat = decorationSizeValue.slider.value;
        try
        {
            newValuefloat = float.Parse(newValue);
        }
        catch (Exception)
        {
        }

        newValuefloat = Mathf.Clamp(newValuefloat, decorationSizeValue.slider.minValue, decorationSizeValue.slider.maxValue);

        Settings.Instance.decorationSize = Mathf.FloorToInt(newValuefloat);
        decorationSizeValue.Set(Settings.Instance.decorationSize, "");
        SaveAndLoad.UpdateSettings();
    }
    public void ChangedAlgaeSize()
    {
        if (algaeSizeValue.slider.value != Settings.Instance.algaeSize)
        {
            Settings.Instance.algaeSize = (int)algaeSizeValue.slider.value;
            algaeSizeValue.Set(Settings.Instance.algaeSize, "");
            return;
        }
        else if (algaeSizeValue.inputText.text.Trim().Length < 1)
        {
            return;
        }

        string newValue = algaeSizeValue.inputText.text.Trim();
        float newValuefloat = algaeSizeValue.slider.value;
        try
        {
            newValuefloat = float.Parse(newValue);
        }
        catch (Exception)
        {
        }

        newValuefloat = Mathf.Clamp(newValuefloat, algaeSizeValue.slider.minValue, algaeSizeValue.slider.maxValue);

        Settings.Instance.algaeSize = Mathf.FloorToInt(newValuefloat);
        algaeSizeValue.Set(Settings.Instance.algaeSize, "");
        SaveAndLoad.UpdateSettings();
    }

    public void ChangedPath()
    {
        string newPath = pathInput.text;
        if (SaveAndLoad.TryToSave(newPath))
        {
            SaveAndLoad.Replace(newPath);
        }
        else
        {
            Debug.Log("Unable to change path to target path");
        }
        SaveAndLoad.UpdateSettings();
    }
    public void ChangedLanguage(int i)
    {
        Localization.Cycle(i);
        languageText.text = Localization.CurrentLanguage;
    }
    public void ChangedFont(int i)
    {
        FontSwitcher.Instance.Cycle(i);
        fontText.text = FontSwitcher.Instance.CurrentFont.name;
    }
    public void ResetSettings()
    {
        Settings.Instance.animationDuration = 1;
        animationDurationValue.Set(Settings.Instance.animationDuration, "s");

        Settings.Instance.fishSize = 10;
        fishSizeValue.Set(Settings.Instance.fishSize, "");

        Settings.Instance.algaeSize = 10;
        algaeSizeValue.Set(Settings.Instance.algaeSize, "");

        Settings.Instance.decorationSize = 10;
        decorationSizeValue.Set(Settings.Instance.decorationSize, "");

#if UNITY_WEBGL && !UNITY_EDITOR
        string newPath = "/idbfs/my_tank_game_saves";
#else
        string newPath = Application.persistentDataPath;
#endif
        if (SaveAndLoad.TryToSave(newPath))
        {
            SaveAndLoad.Replace(newPath);
        }
        else
        {
            Debug.Log("Unable to change path to target path");
        }

        pathInput.text = Settings.Instance.folder;
        SaveAndLoad.UpdateSettings();

        FontSwitcher.Instance.ResetFont();
    }
}

[Serializable]
public class SliderValue
{
    public TMP_InputField inputText;
    public TextMeshProUGUI placeholderText;
    public Slider slider;
    public void Set(float value, string additional)
    {
        slider.value = value;
        placeholderText.text = value.ToString("N1") + additional;
        if (inputText.text != "")
        {
            inputText.text = value.ToString("N1") + additional;
        }
        else
        {
            inputText.text = "";
        }
        SaveAndLoad.UpdateSettings();
    }
}
