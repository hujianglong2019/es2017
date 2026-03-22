using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.EventSystems;

public class UIScrollRectScaler : ScrollRect
{
    private float normal = 0.5f;
    private float max = 1, min = 0.4f;

    public override void OnScroll(PointerEventData data)
    {
        if (!IsActive())
            return;

        Vector2 delta = data.scrollDelta;

        content.localScale += Vector3.one * delta.y * scrollSensitivity;

        if (content.localScale.x > max)
            content.localScale = Vector3.one * max;

        if(content.localScale.x < min)
            content.localScale = Vector3.one * min;
    }

    public void ResetContent()
    {
        content.localScale = Vector3.one * normal;
    }
}
