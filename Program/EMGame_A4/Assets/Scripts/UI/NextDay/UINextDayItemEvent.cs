using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UINextDayItemEvent : MonoBehaviour
{
    public UICupIcon _cup;
    public UINextDayItemMessage _msg;
    public UINextDayItemMatch _match;

    private List<UICupIcon> _cups = new List<UICupIcon>();
    private List<UINextDayItemMessage> _msges = new List<UINextDayItemMessage>();
    private List<UINextDayItemMatch> _matches = new List<UINextDayItemMatch>();
    
    private DateTime _date;
    private float _gap = 3f;

    void Awake()
    {
        _cup.gameObject.SetActive(false);
        _msg.gameObject.SetActive(false);
        _match.gameObject.SetActive(false);
    }

    public void Show(DateTime date)
    {
        _date = date;

        foreach (var c in _cups)
        {
            c.gameObject.SetActive(false);
        }

        foreach(var e in _msges)
        {
            e.gameObject.SetActive(false);
        }

        foreach (var m in _matches)
        {
            m.gameObject.SetActive(false);
        }

        //0.杯赛
        foreach (var c in GameManager.Instance._game._cup)
        {
            if(c.playerJoin && c.isUnderWay(date))
            {
                UICupIcon _cupIcon = null;
                for (int i = 0; i < _cups.Count; i++)
                {
                    if (!_cups[i].gameObject.activeSelf)
                    {
                        _cupIcon = _cups[i];
                        break;
                    }
                }

                if(null == _cupIcon)
                {
                    _cupIcon = Instantiate(_cup);
                    _cupIcon.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>());
                    _cupIcon.GetComponent<RectTransform>().localScale = Vector3.one;
                    _cupIcon.GetComponent<RectTransform>().localPosition = Vector3.one;
                    _cups.Add(_cupIcon);
                }

                _cupIcon.Show(c.cupID);
            }
        }

        //1.比赛
        List<int> teams = GameManager.Instance._game.GetPlayerTeams();
        foreach(var t in teams)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(t);
            EMMatch matchData =  team.GetTodayMatch(date);

            if(matchData!=null)
            {
                UINextDayItemMatch matchItem = null;
                for (int i =0;i < _matches.Count;i++)
                {
                    if(!_matches[i].gameObject.activeSelf)
                    {
                        matchItem = _matches[i];
                    }
                }

                if(matchItem==null)
                {
                    UINextDayItemMatch m = GameObject.Instantiate(_match);
                    m.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>());
                    m.GetComponent<RectTransform>().localScale = Vector3.one;
                    m.GetComponent<RectTransform>().localPosition = Vector3.one;
                    m.gameObject.SetActive(true);
                    _matches.Add(m);
                    matchItem = m;
                }

                matchItem.ShowMatch(matchData);
                matchItem.gameObject.SetActive(true);
            }
        }

        //2.邮件
        List<EmailData> emails = GameManager.Instance._game._emailManager.GetEmail(_date);
        if (emails.Count> 0)
        {
            for(int i=0;i< emails.Count;i++)
            {
                UINextDayItemMessage msgItem = null;
                for (int j = 0; j < _msges.Count; j++)
                {
                    if (!_msges[j].gameObject.activeSelf)
                    {
                        msgItem = _msges[j];
                    }
                }

                if(msgItem==null)
                {
                    UINextDayItemMessage m = GameObject.Instantiate(_msg);
                    m.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>());
                    m.GetComponent<RectTransform>().localScale = Vector3.one;
                    m.GetComponent<RectTransform>().localPosition = Vector3.one;
                    m.gameObject.SetActive(true);
                    msgItem = m;
                    _msges.Add(m);
                }

                msgItem.gameObject.SetActive(true);
                msgItem.ShowMessage(emails[i].GetTitle(), UINextDayItemMessage.NextDayItemMessageType.email);

            }
        }

        UpdatePosition();
    }

    void UpdatePosition()
    {
        float posY = 0;

        for (int i = 0; i < _cups.Count; i++)
        {
            if(_cups[i].gameObject.activeSelf)
            {
                _cups[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -posY);
                posY += _cups[i].GetComponent<RectTransform>().sizeDelta.y + _gap;
            }
        }

        for (int i = 0; i < _matches.Count; i++)
        {
            if (_matches[i].gameObject.activeSelf)
            {
                _matches[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -posY);
                posY += _matches[i].GetComponent<RectTransform>().sizeDelta.y + _gap;
            }
        }

        for (int i = 0; i < _msges.Count; i++)
        {
            if (_msges[i].gameObject.activeSelf)
            {
                _msges[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -posY);
                posY += _msges[i].GetComponent<RectTransform>().sizeDelta.y + _gap;
            }
        }
    }
}
