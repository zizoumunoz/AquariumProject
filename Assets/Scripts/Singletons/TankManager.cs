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
        TankSO tankSO = TankDatabase.instance.tankSOs[(int)tank.type];

        // Saves store fish/traits by list index; skip entries that no longer exist
        // (e.g. after fish were removed from the tank's list) instead of crashing.
        tank.fishes.RemoveAll(saveFish =>
        {
            if (saveFish.baseFish >= 0 && saveFish.baseFish < tankSO.fishes.Count) return false;
            Debug.LogWarning($"TankManager: Dropped saved fish '{saveFish.name}' (index {saveFish.baseFish}) from {tank.type} tank; it no longer exists in the fish list.");
            return true;
        });

        foreach (SaveFish saveFish in tank.fishes)
        {
            FishController newFish = Instantiate(fishPrefab, fishRoot);
            List<TraitSO> traits = new();
            for (int i = 0; i < saveFish.traits.Count; i++)
            {
                int traitIndex = saveFish.traits[i];
                if (traitIndex < 0 || traitIndex >= tankSO.traits.Count)
                {
                    Debug.LogWarning($"TankManager: Skipped missing trait index {traitIndex} on saved fish '{saveFish.name}'.");
                    continue;
                }
                traits.Add(tankSO.traits[traitIndex]);
            }
            newFish.Init(tankSO.fishes[saveFish.baseFish], traits, saveFish.growTimer);
            newFish.mName = saveFish.name;
        }
        foreach (SaveDecoration saveDecoration in tank.decorations)
        {
            DecorationSpawner.instance.Spawn(decoDatabase.decorations[saveDecoration.baseDecoration], saveDecoration.pos);
        }

        MarketManager.instance.database = tankSO;

        // Saved shop offers are list indexes too; re-roll them if any point past the current list.
        bool rollInvalid = tank.marketRoll == null || tank.marketRoll.Count == 0
            || tank.marketRoll.Exists(i => i < 0 || i >= tankSO.fishes.Count);
        if (rollInvalid)
        {
            Debug.LogWarning($"TankManager: Saved market offers for {tank.type} tank were out of date; re-rolled them.");
            tank.marketRoll = MarketManager.instance.PickOffers(tankSO);
        }
        if (rollInvalid || tank.timesBought == null || tank.timesBought.Count < tank.marketRoll.Count)
        {
            tank.timesBought = new();
            for (int i = 0; i < tank.marketRoll.Count; i++) tank.timesBought.Add(0);
        }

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
