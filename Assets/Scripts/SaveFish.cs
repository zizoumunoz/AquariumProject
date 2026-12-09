using System;
using System.Collections.Generic;

[Serializable]
public class SaveFish
{
    public string name = "";
    public int baseFish = 0;
    public TankType tank = TankType.Fresh;
    public List<int> traits = new();
    public float growTimer = 0f;
}