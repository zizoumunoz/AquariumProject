using UnityEngine;
using System.Collections.Generic;

public class FishSpawner : MonoBehaviour
{
    public static FishSpawner instance;
    [SerializeField] private FishController fishPrefab;
    [SerializeField] public Transform fishRoot;
    [SerializeField] private TraitRules traitRules;

    private void Awake()
    {
        instance = this;
    }
    public void Spawn(FishSO so)
    {
        FishController fish = Instantiate(fishPrefab, Vector2.zero, Quaternion.identity, fishRoot);
        fish.Init(so, traitRules.RollPurchase(MarketManager.instance.database));
    }
    public void Spawn(FishSO so, List<TraitSO> traits, float growTimer)
    {
        FishController fish = Instantiate(fishPrefab, Vector2.zero, Quaternion.identity, fishRoot);
        fish.Init(so, traits, growTimer);
    }
    public bool SpawnChild(FishSO so, List<TraitSO> parentATraits, List<TraitSO> parentBTraits, Vector2 pos)
    {
        FishController fish = Instantiate(fishPrefab, pos, Quaternion.identity, fishRoot);
        fish.Init(so, traitRules.RollChild(parentATraits, parentBTraits, MarketManager.instance.database));
        return true;
    }
}