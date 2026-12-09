using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FishPanel : MonoBehaviour
{
    public static FishPanel instance;
    public FishController fish;
    [SerializeField] private PanelAnimator panel;
    [SerializeField] private TMP_InputField fishNameInput;
    [SerializeField] private TextMeshProUGUI fishName;
    [SerializeField] private TextMeshProUGUI fishStats;
    [SerializeField] private TextMeshProUGUI fishStatsValues;
    [SerializeField] private TextMeshProUGUI fishDiet;
    [SerializeField] private TextMeshProUGUI fishPrice;
    [SerializeField] private Slider fishHappiness;
    [SerializeField] private Slider fishHunger;
    [SerializeField] private Camera fishCam;
    [SerializeField] private Transform fishTraitsRoot;
    [SerializeField] private Transform fishTraitsPrefab;
    public void SetUp(FishController newFish)
    {
        fish = newFish;

        if (!panel.gameObject.activeSelf)
        {
            ScreenManager.instance.OpenScreen(panel);
        }

        fishNameInput.text = fish.mName;
        fishName.text = fish.data.DisplayName;
        fishStats.text =
            $"{Localization.Get("ui.size")}:\n\n" +
            $"{Localization.Get("ui.speed")}:\n\n" +
            $"{Localization.Get("ui.age")}:\n\n" +
            $"{Localization.Get("ui.is_hungry")}:\n\n";
        fishStatsValues.text =
            $"\n{fish.Size}\n" +
            $"\n{fish.CurrentSpeed}\n" +
            $"\n{fish.CurrentAge}\n" +
            $"\n{fish.IsHungry}\n";
        fishDiet.text = fish.data.DisplayDiet;
        fishPrice.text = fish.Price.ToString();

        for (int i = 0; i < fish.traits.Count; i++)
        {
            Transform trait = fishTraitsRoot;
            if (fishTraitsRoot.childCount > i)
            {
                trait = fishTraitsRoot.GetChild(i);
            }
            else
            {
                trait = Instantiate(fishTraitsPrefab, fishTraitsRoot);
            }
            trait.gameObject.SetActive(true);
            Color c = fish.traits[i].traitColor;
            trait.GetComponent<Image>().color = c;
            TextMeshProUGUI text = trait.GetChild(0).GetComponent<TextMeshProUGUI>();
            text.text = fish.traits[i].DisplayName;
            text.color = ((c.r * 0.299f + c.g * 0.587f + c.b * 0.114f) > 0.5f) ? Color.black : Color.white;
        }

        for (int i = fish.traits.Count; i < fishTraitsRoot.childCount; i++)
        {
            fishTraitsRoot.GetChild(i).gameObject.SetActive(false);
        }
    }
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        fishCam = InputManager.Instance.transform.GetChild(0).GetComponent<Camera>();
    }
    private void Update()
    {
        if (fish == null)
        {
            if (panel.gameObject.activeSelf)
            {
                ScreenManager.instance.EmptyStack();
            }
            return;
        }
        fishCam.transform.position = fish.transform.position + Vector3.back * 1;
        fishCam.orthographicSize = fish.Size;
        fishHappiness.value = fish.Happiness;
        fishHunger.value = fish.Fullness;
        fishStats.text =
            $"{Localization.Get("ui.size")}:\n\n" +
            $"{Localization.Get("ui.speed")}:\n\n" +
            $"{Localization.Get("ui.age")}:\n\n" +
            $"{Localization.Get("ui.is_hungry")}:\n\n";
        fishStatsValues.text =
            $"\n{fish.Size}\n" +
            $"\n{fish.CurrentSpeed}\n" +
            $"\n{fish.CurrentAge}\n" +
            $"\n{fish.IsHungry}\n";
    }
    public void SellFish()
    {
        Destroy(fish.gameObject);
        MoneyManager.Instance.AddMoney(fish.Price);
    }
    public void RenameFish()
    {
        fish.mName = fishNameInput.textComponent.text;
    }
}
