using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XL.Game.Language;

public class UICareerNext : UICareerBase
{
    public Animator _anim;
    public GameObject _dayPanel, _timePanel;

    public Image _timeBg;
    public List<Color> _timeColors;
    public RectTransform _timeRect;
    public List<Vector2> _timePositions;
    public Text _time, _timeText;

    public Text _dayPanelMonth;
    public List<UICareerNextDayItem> _dayItems;

    public delegate void OnNextComplete();
    protected OnNextComplete _onComplete;

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (argument.Length > 0)
            _onComplete = (OnNextComplete)argument[0];
        else
            _onComplete = null;

        DateTime time = GameManager.Instance._careerGame.CurrentDate;
        int timeIndex = GameManager.Instance._careerGame.DayScheduleIndex;

        _timeBg.color = _timeColors[timeIndex];
        _timeRect.anchoredPosition = _timePositions[timeIndex];
        _time.text = GameConst.CurrentTimeFormatCareer(time);
        _timeText.text = Language.Instance.GetText("STRINGS.UI.CAREERUI.COMMON.TIME" + timeIndex);

        CfgCareerScheduleDay day = GameManager.Instance._careerGame._scheduleManager.GetScheduleOfTheDay(time);
        CfgCareerSchedule[] schedules = new CfgCareerSchedule[ModScheduleManager.SheduleCountsPerDay];
        if (day != null)
        {
            schedules = day._schedules;
        }
           
        if (schedules[timeIndex] == null || schedules[timeIndex]._type == EMCareerScheduleType.None)
        {
            CloseFromAnim();
            return;
        }

        if (timeIndex == 0)
        {
            _dayPanelMonth.text = Language.Instance.GetText("STRINGS.UI.CALENDAR.MONTH" + time.Month);

            int index = -4;
            for (int i = 0; i < _dayItems.Count; i++)
            {
                _dayItems[i]._rect.anchoredPosition = new Vector2(200 * (index + 1), 0);
                _dayItems[i].Show(time.AddDays(index));
                index++;
            }

            _dayPanel.SetActive(true);
            _timePanel.SetActive(false);
            _anim.Play("NextDay");
            AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_Date, false, 0);
        }
        else
        {
            OnAnimDayEnd();
        }
    }

    public void OnAnimDayEnd()
    {
        _dayPanel.SetActive(false);
        _timePanel.SetActive(true);
        _anim.Play("NextTime");
        AudioManager.Instance.StopAllMusic(true);
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_TimeIn, false, 0);
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_UI_TimeOut, false, 1.5f);
    }

    public void CloseFromAnim()
    {
        UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerNext, UIManager.CanvasType.top);
        if (null != _onComplete)
            _onComplete();
    }

    protected override void ShowBottomBar()
    {
    }

    protected override void HideBottomBar()
    {
    }
}
