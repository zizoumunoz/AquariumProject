using UnityEngine;

// One-use item: cleans all algae in the active tank, then removes itself.
public class Scrapper : MonoBehaviour
{
    public void Start()
    {
        // AlgaeVisuals keeps the number of algae spots matched to algaeLevel every frame,
        // so setting it to 0 removes every spot in the tank.
        TankDatabase.instance.activeTank.currentAttibutes.algaeLevel = 0f;

        Destroy(gameObject);
    }
}
