using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

[ExecuteInEditMode]
public class UIContentResize : MonoBehaviour
{
    public bool _horizontal = false;

    private List<RectTransform> _views;
    public float[] _posX = new float[] { };
    public RectTransform _container;

    public int gap;

    void Awake()
    {
        Init();
    }

#if UNITY_EDITOR
    [ContextMenu("Init")]
#endif
    public void Init()
    {
        _views = new List<RectTransform>();
        for (int i = 0; i < this.transform.childCount; i++)
        {
            _views.Add(this.transform.GetChild(i).GetComponent<RectTransform>());
        }

        LateUpdate();
    }

    void LateUpdate()
    {
        if (!_horizontal)
        {
            for (int i = 0; i < _views.Count; i++)
            {
                float y = 0;
                for (int j = 0; j < i; j++)
                {
                    if (_views[j].gameObject.activeSelf)
                        y += _views[j].sizeDelta.y + gap;
                }

                if (null != _posX && _posX.Length > i)
                    _views[i].anchoredPosition = new Vector2(_posX[i], -y);
                else
                    _views[i].anchoredPosition = new Vector2(0, -y);
            }


            if (_container != null)
            {
                float y = 0;
                for (int i = 0; i < _views.Count; i++)
                {
                    if (_views[i].gameObject.activeSelf)
                        y += _views[i].sizeDelta.y + gap;
                }
                _container.sizeDelta = new Vector2(_container.sizeDelta.x, y - gap);
            }
        }
        else
        {
            for (int i = 0; i < _views.Count; i++)
            {
                float x = 0;
                for (int j = 0; j < i; j++)
                {
                    if (_views[j].gameObject.activeSelf)
                        x += _views[j].sizeDelta.x + gap;
                }

                if (null != _posX && _posX.Length > i)
                    _views[i].anchoredPosition = new Vector2(x, _posX[i]);
                else
                    _views[i].anchoredPosition = new Vector2(x, 0);
            }


            if (_container != null)
            {
                float x = 0;
                for (int i = 0; i < _views.Count; i++)
                {
                    if (_views[i].gameObject.activeSelf)
                        x += _views[i].sizeDelta.x + gap;
                }
                _container.sizeDelta = new Vector2(x - gap, _container.sizeDelta.y);
            }
        }
    }
}
