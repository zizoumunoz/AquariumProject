using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyTankButton : MonoBehaviour
{
    [SerializeField] private Button buyButton;
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;
    [SerializeField] private TextMeshProUGUI tankName;
    [SerializeField] private TextMeshProUGUI tankPrice;
    [SerializeField] private Image tankSprite;
    private int index = 0;

    private void Start()
    {
        SetTank();
    }

    public void Left()
    {
        index--;
        if (index < 0)
        {
            index = TankDatabase.instance.tankSOs.Count - 1;
        }
        SetTank();
    }
    public void Right()
    {
        index++;
        if (index >= TankDatabase.instance.tankSOs.Count)
        {
            index = 0;
        }
        SetTank();
    }
    public void SetTank()
    {
        tankName.text = TankDatabase.instance.tankSOs[index].DisplayName;
        tankPrice.text = "$" + TankDatabase.instance.tankSOs[index].price;
        if (TankDatabase.instance.tankSOs[index].price <= MoneyManager.Instance.money)
        {
            tankPrice.color = Color.black;
            buyButton.interactable = true;
        }
        else
        {
            tankPrice.color = Color.red;
            buyButton.interactable = false;
        }
        tankSprite.sprite = TankDatabase.instance.tankSOs[index].sprite;
    }
    public void BuyTank()
    {
        MoneyManager.Instance.SpendMoney(TankDatabase.instance.tankSOs[index].price);
        TankManager.instance.CreateTank(TankDatabase.instance.tankSOs[index]);
    }
    private void OnEnable()
    {
        MoneyManager.Instance.moneyChanged += UpdateUI;
        Localization.OnLanguageChanged += SetTank;
        SetTank();
    }
    private void OnDisable()
    {
        MoneyManager.Instance.moneyChanged -= UpdateUI;
        Localization.OnLanguageChanged -= SetTank;
    }

    public void UpdateUI(long money)
    {
        SetTank();
    }
}
