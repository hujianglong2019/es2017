using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIScrollViewLayoutGroupItem : MonoBehaviour
{
    public Image _bg;
    protected bool _selected;
    public Color _normalColor;
    public Color _selectedColor;

    public GameObject _selectGO;
    public GameObject _unSelectGO;

    public virtual void Selected(bool value)
    {
        _selected = value;

        if(_bg != null)
        {
            if (_selected)
            {
                _bg.color = _selectedColor;
            }
            else
            {
                _bg.color = _normalColor;
            }
        }

        if(null != _selectGO)
        {
            Utility.SetActive(_selectGO, value);
        }

        if(null != _unSelectGO)
        {
            Utility.SetActive(_unSelectGO, !value);
        }
    }

}
