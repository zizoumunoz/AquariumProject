using UnityEngine;

public class Settings
{
    private static Settings instance;
    public static Settings Instance
    {
        get
        {
            instance ??= new Settings();
            return instance;
        }
    }
    public string folder;
    public float animationDuration;
    public int fishSize;
    public int decorationSize;
    public int algaeSize;
    private Settings()
    {

#if UNITY_WEBGL && !UNITY_EDITOR
        folder = "/idbfs/my_tank_game_saves";
#else
        folder = Application.persistentDataPath;
#endif

        animationDuration = 1.0f;
        fishSize = 10;
        decorationSize = 10;
        algaeSize = 10;
    }
}
