using System.Collections.Generic;
using UnityEditor;

[FilePath("TankDatabase.asset", FilePathAttribute.Location.ProjectFolder)]
public class TankDatabase : ScriptableSingleton<TankDatabase>
{
    public List<TankSO> tankSOs;
    public List<Tank> tanks;
    public Tank activeTank;

    private void OnValidate()
    {
        tankSOs.Sort((x, y) => x.type - y.type);
    }
}