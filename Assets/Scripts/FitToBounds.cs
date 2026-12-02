using UnityEngine;

public class FitToBounds : MonoBehaviour
{
    [SerializeField] private SpriteRenderer bg;
    [SerializeField] private BoxCollider2D top;
    [SerializeField] private BoxCollider2D left;
    [SerializeField] private BoxCollider2D right;
    [SerializeField] private BoxCollider2D bottom;
    [SerializeField] private float wallThickness = 1f;

    private Camera cam;
    private int lastWidth;
    private int lastHeight;

    private void Awake()
    {
        cam = Camera.main;
    }

    private void LateUpdate()
    {
        if (Screen.width == lastWidth && Screen.height == lastHeight) return;

        lastWidth = Screen.width;
        lastHeight = Screen.height;
        Fit();
    }

    private void Fit()
    {
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        Vector2 center = cam.transform.position;

        FitBackground(halfW, halfH, center);

        float t = wallThickness;
        PlaceWall(top, new Vector2(center.x, center.y + halfH + t * 0.5f), new Vector2(halfW * 2f + t * 2f, t));
        PlaceWall(bottom, new Vector2(center.x, center.y - halfH - t * 0.5f), new Vector2(halfW * 2f + t * 2f, t));
        PlaceWall(left, new Vector2(center.x - halfW - t * 0.5f, center.y), new Vector2(t, halfH * 2f));
        PlaceWall(right, new Vector2(center.x + halfW + t * 0.5f, center.y), new Vector2(t, halfH * 2f));
    }

    private void FitBackground(float halfW, float halfH, Vector2 center)
    {
        Vector2 spriteSize = bg.sprite.bounds.size;
        float scale = Mathf.Max(halfW * 2f / spriteSize.x, halfH * 2f / spriteSize.y);

        bg.transform.localScale = new Vector3(scale, scale, 1f);
        bg.transform.position = new Vector3(center.x, center.y, bg.transform.position.z);
    }

    private void PlaceWall(BoxCollider2D wall, Vector2 position, Vector2 size)
    {
        wall.transform.position = new Vector3(position.x, position.y, wall.transform.position.z);
        wall.offset = Vector2.zero;
        wall.size = size;
    }
}
