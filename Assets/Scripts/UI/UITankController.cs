using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UITankController : MonoBehaviour
{
    [SerializeField] private Image tankBG;
    [SerializeField] private TextMeshProUGUI tankFishCount;
    [SerializeField] private TextMeshProUGUI tankDecorationCount;
    [SerializeField] private Button tankLoaderButton;
    private Tank myTank;
    public void UpdateTank(Tank newTank)
    {
        myTank = newTank;
        tankBG.sprite = TankDatabase.instance.tankSOs[(int)newTank.type].sprite;
        tankFishCount.text = newTank.fishes.Count.ToString();
        tankDecorationCount.text = newTank.decorations.Count.ToString();
        tankLoaderButton.interactable = newTank != TankDatabase.instance.activeTank;
    }
    public void LoadNewTank()
    {
        TankManager.instance.LoadNewTank(myTank);
    }
}
