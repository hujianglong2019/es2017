using UnityEngine;
using System.Collections;

public class UIKeepSizeWithTarget : MonoBehaviour
{

    public RectTransform _target;

    public Vector2 _deltaSize;

    private RectTransform _self;

    void Awake()
    {
        _self = GetComponent<RectTransform>();
    }

    void Update()
    {
        _self.sizeDelta = _target.sizeDelta + _deltaSize;
    }
}
