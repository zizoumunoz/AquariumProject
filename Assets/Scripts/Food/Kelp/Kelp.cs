using System;
using UnityEngine;

[RequireComponent(typeof(FoodSource))]
public class Kelp : MonoBehaviour
{
    [SerializeField] private KelpSO data;

    private FoodSource source;
    private float reloadTimer;
    private bool reloading;

    public event Action Depleted;
    public event Action Refilled;

    public int MaxBites { get { return data.bitesBeforeReload; } }
    public int BitesLeft { get { return source.bitesLeft; } }

    private void Awake()
    {
        source = GetComponent<FoodSource>();

        source.fullnessRestore = data.fullnessPerBite;
        source.bitesLeft = data.bitesBeforeReload;
    }

    private void Update()
    {
        if (!reloading)
        {
            if (source.bitesLeft <= 0) StartReload();
            return;
        }

        reloadTimer -= Time.deltaTime;
        if (reloadTimer <= 0f) Refresh();
    }

    // While reloading bitesLeft stays at 0, so FoodSource.IsAvailable() is false and fish ignore the kelp.
    private void StartReload()
    {
        reloading = true;
        reloadTimer = data.reloadTime;
        Depleted?.Invoke();
    }

    private void Refresh()
    {
        reloading = false;
        source.bitesLeft = data.bitesBeforeReload;
        Refilled?.Invoke();
    }
}
