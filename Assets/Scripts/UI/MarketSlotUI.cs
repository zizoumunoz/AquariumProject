using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MarketSlotUI : MonoBehaviour
{
    [SerializeField] private Image fishImage;
    [SerializeField] private TMP_Text nameLabel;
    [SerializeField] private TMP_Text priceLabel;
    [SerializeField] private Button buyButton;
    [SerializeField] private FishSO fish;
    [SerializeField] private int SOindex;
    [SerializeField] private Transform starHolder;
    private int shopIndex = 0;
    [HideInInspector] public int timesBought = 0;

    private void Awake()
    {
        MoneyManager.Instance.moneyChanged += UpdateUI;
    }

    private void Start()
    {
        UpdateUI(MoneyManager.Instance.money);
    }
    private void OnDestroy()
    {
        MoneyManager.Instance.moneyChanged -= UpdateUI;
    }
    private void OnEnable()
    {
        Localization.OnLanguageChanged += RefreshName;
    }

    private void OnDisable()
    {
        Localization.OnLanguageChanged -= RefreshName;
    }

    private void RefreshName()
    {
        if (fish != null) nameLabel.text = fish.DisplayName;
    }

    public void Set(int so, int shopIndex, int timesBought = 0)
    {
        SOindex = so;
        fish = TankManager.instance.database.tankSOs[(int)TankManager.activeTank.type].fishes[so];
        this.shopIndex = shopIndex;
        this.timesBought = timesBought;
        fishImage.sprite = fish.sprite;
        fishImage.preserveAspect = true;
        nameLabel.text = fish.DisplayName;
        priceLabel.text = "$" + fish.price;
        foreach (Transform star in starHolder)
        {
            star.gameObject.SetActive(false);
        }
        for (int i = 0; i <= (int)fish.rarity; i++)
        {
            starHolder.GetChild(i).gameObject.SetActive(true);
        }
    }

    public void OnBuyClicked()
    {
        if (MarketManager.instance.TryBuy(fish))
        {
            timesBought++;
        }
        TankManager.activeTank.timesBought[shopIndex] = timesBought;
        MoneyManager.Instance.UpdateUI();
    }

    public void UpdateUI(long money)
    {
        if (money < fish.price)
        {
            buyButton.interactable = false;
            priceLabel.color = Color.red;
        }
        else if (FishSpawner.instance.fishRoot.childCount == TankManager.activeTank.maxFish || timesBought == 2)
        {
            buyButton.interactable = false;
            priceLabel.color = Color.black;
        }
        else
        {
            buyButton.interactable = true;
            priceLabel.color = Color.black;
        }
    }
}