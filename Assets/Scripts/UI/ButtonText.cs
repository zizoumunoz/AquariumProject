using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
/// <summary>
/// Script to move text along with button
/// </summary>
public class ButtonText : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Button _button;
    [SerializeField] private float _pressOffset = 4f;
    private bool _isHeld;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left || !_button.interactable)
        {
            return;
        }
        _isHeld = true;
        Refresh();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }
        _isHeld = false;
        Refresh();
    }
    private void OnDisable()
    {
        _isHeld = false;
    }

    private void Refresh()
    {
        if (_isHeld && _button.interactable)
        {
            SetPressed();
        }
        else if(!_isHeld && _button.interactable)
        {
            SetReleased();
        }
    }

    private void SetPressed()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).GetComponent<RectTransform>().anchoredPosition =
                transform.GetChild(i).GetComponent<RectTransform>().anchoredPosition + Vector2.down * _pressOffset;
        }
    }

    private void SetReleased()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).GetComponent<RectTransform>().anchoredPosition =
                transform.GetChild(i).GetComponent<RectTransform>().anchoredPosition + Vector2.up * _pressOffset;
        }
    }
}
