using System.Drawing;
using UnityEngine;

public class FishResizer : MonoBehaviour
{
    private FishController fc;
    private int lastScale;
    private Vector3 lastSize;

    private void Awake()
    {
        fc = GetComponent<FishController>();
        lastScale = 0;
    }
    public void Update()
    {
        if (lastScale != Settings.Instance.fishSize || lastSize != transform.localScale)
        {
            lastScale = Settings.Instance.fishSize;
            lastSize = 0.1f * fc.VisualSize * lastScale * Vector3.one;
            transform.localScale = lastSize;
        }
    }

}
