using System.Drawing;
using UnityEngine;

public class FishResizer : MonoBehaviour
{
    private FishController fc;
    private int lastScale;

    private void Awake()
    {
        fc = GetComponent<FishController>();
        lastScale = 0;
    }
    public void Update()
    {
        if (lastScale != Settings.Instance.fishSize)
        {
            lastScale = Settings.Instance.fishSize;
            transform.localScale = 0.1f * fc.Size * lastScale * Vector3.one;
        }
    }

}
