using UnityEngine;

// Shows the kelp's layers based on how many bites are left:
//   more than half left -> back + mid + front
//   some left           -> back + mid
//   empty (regrowing)   -> back only
// The back layer is the root SpriteRenderer and is always visible.
[RequireComponent(typeof(Kelp), typeof(FoodSource))]
public class KelpVisuals : MonoBehaviour
{
    [SerializeField] private SpriteRenderer front;
    [SerializeField] private SpriteRenderer mid;

    private Kelp kelp;
    private FoodSource source;

    private void Awake()
    {
        kelp = GetComponent<Kelp>();
        source = GetComponent<FoodSource>();
    }

    private void OnEnable()
    {
        source.Eaten += OnEaten;
        kelp.Depleted += UpdateLayers;
        kelp.Refilled += UpdateLayers;
    }

    private void OnDisable()
    {
        source.Eaten -= OnEaten;
        kelp.Depleted -= UpdateLayers;
        kelp.Refilled -= UpdateLayers;
    }

    private void Start()
    {
        UpdateLayers();
    }

    private void OnEaten(FoodSource _)
    {
        UpdateLayers();
    }

    private void UpdateLayers()
    {
        int bites = kelp.BitesLeft;
        if (front != null) front.enabled = bites > kelp.MaxBites / 2f;
        if (mid != null) mid.enabled = bites > 0;
    }
}
