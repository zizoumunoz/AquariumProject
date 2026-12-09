using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishLorePanel : MonoBehaviour
{
    [SerializeField] private Image _fishImage;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _descriptionText;
    [SerializeField] private TMP_Text _statsText;

    private void OnEnable()
    {
        Clear();
    }

    public void Show(FishSO fish)
    {
        _fishImage.enabled = true;
        _fishImage.sprite = fish.sprite;
        _fishImage.preserveAspect = true;
        _nameText.text = fish.DisplayName;
        _descriptionText.text = fish.DisplayDescription;
        _statsText.text =
        $"{Localization.Get("ui.rarity")}: {fish.DisplayRarity}\n" +
        $"{Localization.Get("ui.diet")}: {fish.DisplayDiet}\n" +
        $"{Localization.Get("ui.price")}: {fish.price}\n" +
        $"{Localization.Get("ui.speed")}: {fish.fishStatus.fishSpeed}\n" +
        $"{Localization.Get("ui.size")}: {fish.fishStatus.baseSize}\n";
    }

    public void Clear()
    {
        _fishImage.enabled = false;
        _nameText.text = Localization.Get("ui.select_fish");
        _descriptionText.text = "";
        _statsText.text = "";
    }
}
