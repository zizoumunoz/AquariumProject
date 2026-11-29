using UnityEngine;

public class DecorationResizer : MonoBehaviour
{
    private Vector3 normalSize;
    private int lastScale;
    private void Awake()
    {
        normalSize = transform.localScale;
        lastScale = Settings.Instance.decorationSize;
        transform.localScale = 0.1f * lastScale * normalSize;
    }
    private void Update()
    {
        if (lastScale != Settings.Instance.decorationSize)
        {
            lastScale = Settings.Instance.decorationSize;
            transform.localScale = 0.1f * lastScale * normalSize;
        }
    }
}
