using System;
using System.Collections.Generic;
using UnityEngine;

public class TankManager : MonoBehaviour
{
    public SpriteRenderer sr;
    public Transform fishRoot;
    public Transform decoRoot;
    public Transform foodRoot;
    public Transform restRoot;
    public static TankManager instance;
    public DecorationsDatabaseSO decoDatabase;
    [SerializeField] private UITankController tankUIPrefab;
    [SerializeField] private Transform tankPanel;
    [SerializeField] private FishController fishPrefab;
    private void Awake()
    {
        instance = this;
        TankDatabase.instance.tanks.Clear();
    }
    private void Start()
    {
        if (SaveAndLoad.save != null)
        {
            TankDatabase.instance.tanks = SaveAndLoad.save.tankList;
            for (int i = 0; i < TankDatabase.instance.tanks.Count; i++)
            {
                TankDatabase.instance.tanks[i].lastRefresh = 0;
            }
            LoadNewTank(TankDatabase.instance.tanks[^1]);
        }
        else
        {
            CreateTank(TankDatabase.instance.tankSOs[0]);
        }
        MarketManager.instance.rolled += AssignTankRoll;
    }
    public void LoadNewTank(Tank tank)
    {
        sr.sprite = TankDatabase.instance.tankSOs[(int)tank.type].sprite;

        SaveTankData();

        foreach (Transform fish in fishRoot)
        {
            Destroy(fish.gameObject);
        }
        foreach (Transform deco in decoRoot)
        {
            Destroy(deco.gameObject);
        }
        foreach (Transform food in foodRoot)
        {
            Destroy(food.gameObject);
        }
        foreach (Transform rest in restRoot)
        {
            Destroy(rest.gameObject);
        }

        TankDatabase.instance.activeTank = tank;

        foreach (SaveFish saveFish in tank.fishes)
        {
            FishController newFish = Instantiate(fishPrefab, fishRoot);
            List<TraitSO> traits = new();
            for (int i = 0; i < saveFish.traits.Count; i++)
            {
                traits.Add(TankDatabase.instance.tankSOs[(int)tank.type].traits[saveFish.traits[i]]);
            }
            newFish.Init(TankDatabase.instance.tankSOs[(int)tank.type].fishes[saveFish.baseFish],
                traits, saveFish.growTimer);
            newFish.mName = saveFish.name;
        }
        foreach (SaveDecoration saveDecoration in tank.decorations)
        {
            DecorationSpawner.instance.Spawn(decoDatabase.decorations[saveDecoration.baseDecoration], saveDecoration.pos);
        }

        MarketManager.instance.database = TankDatabase.instance.tankSOs[(int)tank.type];
        MarketManager.instance.Refresh(tank.marketRoll, tank.lastRefresh, tank.timesBought, tank.refreshPrice);
        ScreenManager.instance.EmptyStack();
        MoneyManager.Instance.UpdateUI();
    }
    public void UpdateUI()
    {
        SaveTankData();
        int maxTanksUIIndex = tankPanel.childCount;
        for (int i = 0; i < TankDatabase.instance.tanks.Count; i++)
        {
            UITankController tankController;
            if (i < maxTanksUIIndex - 1)
            {
                tankController = tankPanel.GetChild(i).GetComponent<UITankController>();
            }
            else
            {
                tankController = Instantiate(tankUIPrefab, tankPanel);
            }
            tankController.UpdateTank(TankDatabase.instance.tanks[i]);
        }
        Transform shopButton = tankPanel.GetChild(maxTanksUIIndex - 1);
        shopButton.SetAsLastSibling();
    }
    public void SaveTankData()
    {
        TankDatabase.instance.activeTank.fishes.Clear();
        foreach (Transform fish in fishRoot)
        {
            FishController controller = fish.GetComponent<FishController>();
            List<int> saveTraits = new();
            for (int i = 0; i < controller.traits.Count; i++)
            {
                saveTraits.Add(TankDatabase.instance.tankSOs[(int)TankDatabase.instance.activeTank.type].traits.IndexOf(controller.traits[i]));
            }
            SaveFish saveFish = new()
            {
                name = controller.mName,
                baseFish = TankDatabase.instance.tankSOs[(int)TankDatabase.instance.activeTank.type].fishes.IndexOf(controller.data),
                tank = TankDatabase.instance.activeTank.type,
                traits = saveTraits,
                growTimer = controller.GrowTimer,
            };
            TankDatabase.instance.activeTank.fishes.Add(saveFish);
        }
        TankDatabase.instance.activeTank.decorations.Clear();
        foreach (Transform deco in decoRoot)
        {
            DecorationSOHolder holder = deco.GetComponent<DecorationSOHolder>();
            SaveDecoration saveDeco = new()
            {
                baseDecoration = decoDatabase.decorations.IndexOf(holder.so),
                pos = deco.position
            };
            TankDatabase.instance.activeTank.decorations.Add(saveDeco);
        }
    }
    public void CreateTank(TankSO tank)
    {
        TankDatabase.instance.tanks.Add(new Tank
        {
            currentAttibutes = new(tank.startAttributes),
            type = tank.type,
            marketRoll = MarketManager.instance.PickOffers(tank),
            lastRefresh = Time.time,
            timesBought = { 0, 0, 0, 0, 0, 0 }
        });
        ScreenManager.instance.EmptyStack();
        LoadNewTank(TankDatabase.instance.tanks[^1]);
    }
    public void AssignTankRoll(List<int> rolledFishes)
    {
        TankDatabase.instance.activeTank.marketRoll = rolledFishes;
        TankDatabase.instance.activeTank.lastRefresh = Time.time;
        TankDatabase.instance.activeTank.timesBought = new();
        for (int i = 0; i < rolledFishes.Count; i++)
        {
            TankDatabase.instance.activeTank.timesBought.Add(0);
        }
        TankDatabase.instance.activeTank.refreshPrice = MarketManager.instance.panel.refreshPrice;
    }
}
