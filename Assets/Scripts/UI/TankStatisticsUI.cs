using UnityEngine;
using UnityEngine.UI;

public class TankStatisticsUI : MonoBehaviour
{
    public Slider oxigen;
    public Slider temperature;
    public Slider algaeLevel;
    public Slider pHLevel;
    public Slider salinity;
    public Slider light;
    void Update()
    {
        oxigen.value = TankDatabase.instance.activeTank.currentAttibutes.oxigen;
        temperature.value = TankDatabase.instance.activeTank.currentAttibutes.temperature;
        algaeLevel.value = TankDatabase.instance.activeTank.currentAttibutes.algaeLevel;
        pHLevel.value = TankDatabase.instance.activeTank.currentAttibutes.pHLevel;
        salinity.value = TankDatabase.instance.activeTank.currentAttibutes.salinity;
        light.value = TankDatabase.instance.activeTank.currentAttibutes.light;
    }
}
