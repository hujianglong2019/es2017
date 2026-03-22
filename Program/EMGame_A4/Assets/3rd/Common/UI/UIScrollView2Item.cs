using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIScrollView2Item : MonoBehaviour
{
    public Image _bg;
    protected bool _selected;
    public Color _normalColor;
    public Color _selectedColor;

    public UnityEngine.Events.UnityAction OnSelected;

    public UnityEngine.Events.UnityEvent SelectEvent;
    public UnityEngine.Events.UnityEvent UnSelectEvent;

    public virtual void Selected(bool value)
    {
        _selected = value;

        if (_selected)
        {
            _bg.color = _selectedColor;

            if (OnSelected != null)
                OnSelected();

            if (null != SelectEvent)
                SelectEvent.Invoke();
        }
        else
        {
            _bg.color = _normalColor;
            if (null != UnSelectEvent)
                UnSelectEvent.Invoke();
        }
    }

}
