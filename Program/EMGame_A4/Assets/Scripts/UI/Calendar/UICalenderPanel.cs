using UnityEngine;
using System;
using System.Collections.Generic;

public class UICalenderPanel : MonoBehaviour
{
    public RectTransform _monthPanel;
    public UICalenderDay _dayUI;

    [HideInInspector]
    public List<UICalenderDay> _monthDaysUI = new List<UICalenderDay>();

    void OnEnable()
    {
        foreach (var d in _monthDaysUI)
        {
            d._cupRedBg.SetActive(false);
        }
    }


    public void CreateDayPanel()
    {
        _monthDaysUI = new List<UICalenderDay>();

        float panelWidth = _monthPanel.rect.width;
        float panelHeight = _monthPanel.rect.height;

        for (int i = 0; i < 6; i++)
        {
            for (int j = 0; j < 7; j++)
            {
                GameObject day = Instantiate(_dayUI.gameObject);

                RectTransform dayUI = day.GetComponent<RectTransform>();
                dayUI.SetParent(_monthPanel, false);
                dayUI.localScale = Vector3.one;
                dayUI.pivot = new Vector2(0, 1);
                dayUI.sizeDelta = new Vector2(panelWidth / 7 - 2, panelHeight / 6 - 2);
                dayUI.anchoredPosition = new Vector2(j * panelWidth / 7, -i * panelHeight / 6);
                _monthDaysUI.Add(day.GetComponent<UICalenderDay>());
            }
        }

        _dayUI.gameObject.SetActive(false);

    }

    public void ShowMonthDay(Dictionary<int, List<EMMatch>> _mySchedule, DateTime _dateTime, Action _callback)
    {
        //得到队伍的日程安排 方法1.查询   2.序列化写入

        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        _mySchedule = team.GetMonthSchedule(_dateTime);

        DateTime curDateTime = new DateTime(_dateTime.Year, _dateTime.Month, 1);

        int month = curDateTime.Month;

        DayOfWeek dayOfWeak = curDateTime.DayOfWeek;


        for (int i = 0; i < Convert.ToInt32(dayOfWeak); i++)
        {
            DateTime lastMonthDay = curDateTime.AddDays(i - Convert.ToInt32(dayOfWeak));
            _monthDaysUI[i].ShowDayInfo(lastMonthDay, false);
        }


        DateTime nowTime = curDateTime;
        for (int i = Convert.ToInt32(dayOfWeak); i < _monthDaysUI.Count; i++)
        {
            _monthDaysUI[i].ShowDayInfo(nowTime, true);

            int day = nowTime.DayOfYear;

            if (month != nowTime.Month)
            {
                _monthDaysUI[i].ShowDayInfo(nowTime, false);
            }

            if (_mySchedule.ContainsKey(day) && nowTime.Year == _mySchedule[day][0]._date.Year)
            {
                _monthDaysUI[i].ShowMatch(_mySchedule[day][0]);
            }

            nowTime = nowTime.AddDays(1);
        }

        if(null != _callback)
            _callback();
    }

    public void ShowMatch(List<EMMatch> matchs, Dictionary<int, List<EMMatch>> _mySchedule, DateTime _dateTime, Action _callback)
    {
        ShowMonthDay(_mySchedule, _dateTime, _callback);

        if (matchs == null || matchs.Count == 0)
            return;

        _dateTime = new DateTime(_dateTime.Year, _dateTime.Month, 1);
        DayOfWeek dayOfWeak = _dateTime.DayOfWeek;

        DateTime nowTime = _dateTime;
        for (int i = Convert.ToInt32(dayOfWeak); i < _monthDaysUI.Count; i++)
        {
            int day = nowTime.DayOfYear;

            foreach (var match in matchs)
            {
                if (day == match._date.DayOfYear)
                {
                    _monthDaysUI[i].ShowMatch(match, true);
                    break;
                }
            }

            nowTime = nowTime.AddDays(1);
        }
    }

    public void ShowRedCupSchedule(EMCup cup)
    {
        foreach (var day in _monthDaysUI)
        {
            day.ShowRedCupSchedule(cup);
        }
    }

    public void ShowAdditionalCupShedule(EMCup cup)
    {
        foreach (var day in _monthDaysUI)
        {
            day.ShowAdditionalCupShedule(cup);
        }
    }

    public void RemoveAdditionalCupShedule(EMCup cup)
    {
        foreach (var day in _monthDaysUI)
        {
            day.RemoveAdditionalCupShedule(cup);
        }
    }
}
