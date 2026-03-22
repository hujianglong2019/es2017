using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class UIScalePanel : MonoBehaviour {

    public RectTransform _arrow;
    public RectTransform _target;
    public List<RectTransform> _targetContents;

    public int _heightStart;
    public int _heightShow;
    public bool _show;
    [HideInInspector]
    public int _currentHeight;

    void Awake()
    {
        if (_show)
        {
            _currentHeight = _heightShow;
            _arrow.localEulerAngles = new Vector3(0, 0, 270);
        }
        else
        {
            _currentHeight = _heightStart;
            _arrow.localEulerAngles = new Vector3(0, 0, 0);
        }
    }

    void OnEnable()
    {
        Vector2 startSize = _target.sizeDelta;
        _target.sizeDelta = new Vector2(startSize.x, _currentHeight);
    }

    public void OnSelected()
    {
        _show = !_show;

        if (_show)
        {
            _currentHeight = _heightShow;
            _arrow.localEulerAngles = new Vector3(0, 0, 270);
        }
        else
        {
            _currentHeight = _heightStart;
            _arrow.localEulerAngles = new Vector3(0, 0, 0);
        }
    }

    public void ReSetPanel(bool hide = false)
    { 
        _show = hide;
    
        OnSelected();
        Vector2 startSize = _target.sizeDelta;
        _target.sizeDelta = new Vector2(startSize.x, _currentHeight);
    }

    void Update()
    {
        if (_targetContents != null && _targetContents.Count > 0)
        {
            float height = 0;
            for (int i = 0; i < _targetContents.Count; i++)
            {
                height += _targetContents[i].sizeDelta.y;
            }

            if(_heightShow!= (int)height)
            {
                _heightShow = (int)height;
                ReSetPanel(!_show);
            }
        }

        Vector2 startSize = _target.sizeDelta;
        Vector2 newSize = Vector2.MoveTowards(startSize, new Vector2(startSize.x,_currentHeight),50f);
        _target.sizeDelta = newSize;
    }
}
