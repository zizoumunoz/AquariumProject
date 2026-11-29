using UnityEngine;

public class Coral : MonoBehaviour
{
    public int addToMax;
    private static int count = 0;
    private void OnEnable()
    {
        count++;
        TankManager.activeTank.maxFish = TankManager.instance.database.tankSOs[(int)TankManager.activeTank.type].maxFish + count * addToMax;
    }
    private void OnDisable()
    {
        count--;
        TankManager.activeTank.maxFish = TankManager.instance.database.tanks[(int)TankManager.activeTank.type].maxFish + count * addToMax;
    }
}
