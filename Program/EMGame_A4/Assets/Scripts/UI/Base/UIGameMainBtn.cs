using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class UIGameMainBtn : MonoBehaviour
{
    public Color _kuangColor;
    public Color _bgColor;
    public Color _iconColor;

    public Color _selectKuangColor;
    public Color _selectBgColor;
    public Color _selectIconColor;

    public Image _bg;
    public Image _icon;
    public Image _kuang;
    public Text _text;

    public RectTransform _unread;

    protected bool _bSelected;

    void Awake()
    {
        EventTriggerListener.Get(this.gameObject).onEnter = OnEnter;
        EventTriggerListener.Get(this.gameObject).onExit = OnExit;
        Selected(false);
    }
    
    void OnEnable()
    {
        _icon.sprite = ResourceManager.FindSprite("UI/common", "icon_" + name);
        if(null == _icon.sprite)
            _icon.sprite = ResourceManager.FindSprite("UI/common2", "icon_" + name);
        _unread.gameObject.SetActive(false);
    }

    void OnEnter(GameObject obj)
    {
        if (!_bSelected)
            _icon.color = _selectIconColor;
    }

    void OnExit(GameObject obj)
    {
        if(!_bSelected)
            _icon.color = _iconColor;
    }

    public void Selected(bool value)
    {
        _bSelected = value;
        if (!_bSelected)
        {
            _bg.color = _bgColor;
            _kuang.color = _kuangColor;
            _icon.color = _iconColor;
        }
        else
        {
            _bg.color = _selectBgColor;
            _kuang.color = _selectKuangColor;
            _icon.color = _selectIconColor;
        }
    }

    public void ShowUnreadMail(int n)
    {
        if (n <= 0)
            _unread.gameObject.SetActive(false);
        else
        {
            _unread.GetChild(0).GetComponent<Text>().text = n.ToString();
            _unread.gameObject.SetActive(true);
        }
    }
}
