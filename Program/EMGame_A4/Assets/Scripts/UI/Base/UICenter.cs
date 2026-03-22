using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using XL.Game.Language;

public class UICenter : MonoBehaviour
{
    public RectTransform _titleRect;
    public Text _title;
    public Button _close;
    public Button _nextMonth;
    public Button _lastMonth;
    public RectTransform _timeBg;
    public Text _time;  

    public Image _tabsBg;
    public Image _tabSelected;

    public string[] _tabsName;
    public List<Button> _tabs;
    public RectTransform[] _tabsView;

    protected int _btnSelectedIndex;

    void OnEnter(GameObject obj)
    {

    }

    void OnExit(GameObject obj)
    {

    }

    void OnClick(GameObject obj)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        int btnIndex = int.Parse(obj.name);
        ShowView(btnIndex);
    }

    public void ShowTime(bool value)
    {
        _timeBg.gameObject.SetActive(value);

        if (!value)
        {
            if (_tabsName.Length == 0)
            {
                _tabsBg.gameObject.SetActive(false);
                _tabSelected.gameObject.SetActive(false);
            }
            else
            {
                _tabsBg.gameObject.SetActive(true);
                _tabSelected.gameObject.SetActive(true);
            }

            for (int i = 0; i < _tabs.Count; i++)
            {
                Utility.SetActive( _tabs[i].gameObject,(i < _tabsName.Length));
            }

            for (int i = 0; i < _tabsName.Length; i++)
            {
                Button btn = _tabs[i];
                btn.onClick.RemoveAllListeners();
                btn.name = i.ToString();
                Utility.SetActive(btn.gameObject,true);
                btn.transform.GetChild(0).GetComponent<Text>().ShowText(_tabsName[i]);

                EventTriggerListener.Get(btn.gameObject).onEnter = OnEnter;
                EventTriggerListener.Get(btn.gameObject).onExit = OnExit;
                EventTriggerListener.Get(btn.gameObject).onClick = OnClick;
            }
        }
        else
        {
            _timeBg.gameObject.SetActive(true);
            _tabsBg.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        Button bt = _tabs[_btnSelectedIndex];
        _tabSelected.GetComponent<RectTransform>().anchoredPosition = bt.GetComponent<RectTransform>().anchoredPosition;
        _tabSelected.GetComponent<RectTransform>().sizeDelta = bt.GetComponent<RectTransform>().sizeDelta;
    }

    public void ShowView(int btnIndex)
    {
        _btnSelectedIndex = btnIndex;
        Button bt = _tabs[_btnSelectedIndex];
        _tabSelected.GetComponent<RectTransform>().anchoredPosition = bt.GetComponent<RectTransform>().anchoredPosition;
        _tabSelected.GetComponent<RectTransform>().sizeDelta = bt.GetComponent<RectTransform>().sizeDelta;

        foreach (var v in _tabsView)
        {
            v.gameObject.SetActive(false);
        }
        _tabsView[btnIndex].gameObject.SetActive(true);
    }

    public void ResizeTab(int count)
    {
        if(count <= _tabs.Count)
        {
            for (int i = 0; i < _tabs.Count; i++)
            {
                _tabs[i].gameObject.SetActive(i < count);
            }
        }
    }
}
