using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public class UIHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {

    public RectTransform _target;
    public float _speed = 0.02f;
    public float _defalutScale = 1, _maxScale = 1.2f;
    private float _currentScale, _targetScale;

    void Awake()
    {
        _currentScale = _targetScale = _defalutScale;
    }

    void Update ()
    {
        _currentScale = Mathf.Lerp(_currentScale, _targetScale, _speed);
        _target.localScale = Vector3.one * _currentScale;
	}

    public void OnPointerEnter(PointerEventData eventData)
    {
        _targetScale = _maxScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _targetScale = _defalutScale;
    }
}
