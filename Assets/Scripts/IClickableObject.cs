using UnityEngine;

public interface IClickableObject
{
    public SpriteRenderer highlight { get; }
    public void HoverStart()
    {
        if (highlight != null)
        {
            highlight.color = new(1, 1, 1, 0.25f);
        }
    }
    public void HoverEnd()
    {
        if (highlight != null)
        {
            highlight.color = new(1, 1, 1, 0);
        }
    }
    public void Click();
}
