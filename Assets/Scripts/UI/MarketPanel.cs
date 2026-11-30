using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MarketPanel : MonoBehaviour
{
    [SerializeField] private MarketSlotUI[] slots;
    [SerializeField] public long refreshPrice;
    [SerializeField] private Button refreshButton;
    [SerializeField] private TextMeshProUGUI refreshPriceText;
    private void OnEnable()
    {
        MoneyManager.Instance.moneyChanged += UpdateUI;
        MoneyManager.Instance.UpdateUI();
    }
    private void Awake()
    {
        refreshPriceText.text = $"${refreshPrice:N0}";
    }
    public void SetOffers(List<int> offers)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].Set(offers[i], i);
        }
        MoneyManager.Instance.UpdateUI();
    }
    public void SetOffers(List<int> offers, List<int> timesBought)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].Set(offers[i], i, timesBought[i]);
        }
        MoneyManager.Instance.UpdateUI();
    }
    public void SetPrice(long price)
    {
        refreshPrice = price;
    }
    public void Refresh()
    {
        MoneyManager.Instance.SpendMoney(refreshPrice);
        refreshPrice += refreshPrice;
        MarketManager.instance.Refresh();
        MoneyManager.Instance.UpdateUI();
    }
    public void UpdateUI(long money)
    {
        refreshPriceText.text = $"${refreshPrice:N0}";
        refreshButton.interactable = money >= refreshPrice;
    }
}