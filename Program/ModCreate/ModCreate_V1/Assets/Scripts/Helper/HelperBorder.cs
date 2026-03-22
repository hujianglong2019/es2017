using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelperBorder : MonoBehaviour
{
    public Transform _top, _bottom, _left, _right;

    public void Show(float top, float bottom, float left, float right)
    {
        float width = right - left;
        float height = top - bottom;
        transform.position = new Vector3(left + width / 2, bottom + height / 2);

        _top.localScale = _bottom.localScale = new Vector3(width, 0.1f, 1);
        _right.localScale = _left.localScale = new Vector3(0.1f, height, 1);

        _top.localPosition = new Vector3(0, height / 2);
        _bottom.localPosition = new Vector3(0, -height / 2);
        _left.localPosition = new Vector3(-width / 2, 0);
        _right.localPosition = new Vector3(width / 2, 0);
    }
	
}
