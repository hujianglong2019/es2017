using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;


public class UICalender : UIBase
{
    private DateTime _dateTime;

    Dictionary<int, List<EMMatch>> _mySchedule = new Dictionary<int, List<EMMatch>>();

    public UICalenderPanel _calenderPanel;

    public UITutorialSequence _tutorialSequence;

    protected UICenter _center;

    protected override void Awake()
    {
        base.Awake();

        _dateTime = new DateTime(2000, 1, 1);

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._lastMonth.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, LastMonth);
        _center._nextMonth.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, NextMonth);
        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.CALENDAR.CALENDAR");
        _center._time.text = _dateTime.ToString();
        _center.ShowTime(true);

        _calenderPanel.CreateDayPanel();

    }


    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.Calendar, UIManager.CanvasType.normal);
    }

    void NextMonth()
    {
        _dateTime = _dateTime.AddMonths(1);
        _calenderPanel.ShowMonthDay(_mySchedule, _dateTime, ShowMonthCallBack);
    }

    void LastMonth()
    {
        _dateTime = _dateTime.AddMonths(-1);
        _calenderPanel.ShowMonthDay(_mySchedule, _dateTime, ShowMonthCallBack);
    }

 

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (argument == null || argument.Length == 0)
            _dateTime = GameManager.Instance._game.CurrentDate;
        else _dateTime = (DateTime)argument[0];

        _calenderPanel.ShowMonthDay(_mySchedule, _dateTime, ShowMonthCallBack);

        if (_tutorialSequence == null)
        {
            Transform tutorial = this.transform.Find("Tutorial");
            if (tutorial != null)
            {
                _tutorialSequence = tutorial.GetComponent<UITutorialSequence>();
            }
        }

        if (_tutorialSequence != null)
        {
            _tutorialSequence.StartTutorial(this.gameObject, UIManager.CanvasType.normal);
        }
    }

    public override void Reopen()
    {
        base.Reopen();
        _dateTime = GameManager.Instance._game.CurrentDate;
        _calenderPanel.ShowMonthDay(_mySchedule, _dateTime, ShowMonthCallBack);
    }

    public void ShowMatch(List<EMMatch> matchs)
    {
        _calenderPanel.ShowMatch(matchs, _mySchedule, _dateTime, ShowMonthCallBack);
    }

    void ShowMonthCallBack()
    {
        _center._time.text = _dateTime.Month.ToString() + "/" + _dateTime.Year.ToString();
        _center._lastMonth.interactable = true;
        _center._nextMonth.interactable = true;
        if (_dateTime.Year <= GameManager.Instance._game._startDate.Year && _dateTime.Month <= GameManager.Instance._game._startDate.Month)
            _center._lastMonth.interactable = false;
    }

}
