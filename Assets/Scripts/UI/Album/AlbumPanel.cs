using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AlbumPanel : MonoBehaviour, IPointerClickHandler
{

    [Header("FishSO")]
    [SerializeField] private Image _fishImage;
    [SerializeField] private TMP_Text _fishName;
    [SerializeField] private FishSO _fish;
    [SerializeField] private Sprite _undiscoveredSprite;
    [SerializeField] private bool _undiscovered;

    // Event so that when a panel is clicked, it sends a message to the LorePanelScreen
    // to display the fish's info.
    public event System.Action<FishSO> Clicked;

    // called when slot is clicked
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || _undiscovered)
        {
            return;
        }
        if (_fish != null)
        {
            Clicked?.Invoke(_fish);
        }
    }
    public void SetFish(FishSO fishData)
    {
        _undiscovered = false;
        _fish = fishData;
        _fishImage.color = Color.white;
        _fishImage.sprite = _fish.sprite;
        _fishImage.preserveAspect = true;
        _fishName.text = _fish.DisplayName;
    }

    public void SetUndiscovered()
    {
        _undiscovered = true;
        _fishImage.color = Color.black;
        _fishName.text = Localization.Get("ui.not_discovered");
    }
}
