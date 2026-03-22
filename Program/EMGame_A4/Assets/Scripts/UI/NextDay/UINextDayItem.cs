using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UINextDayItem : MonoBehaviour
{
    public Text _day;
    public Text _yearMonth;
    public Text _weekday;
    public DateTime _date;

    public Image _process;
    public RectTransform _wait;

    private bool _bRuning;
    private UINextDay _UINextDay;

    public UINextDayItemEvent _event;

    void OnEnable()
    {
        EMEmail.EmailChangeDelegte = (Action)Delegate.Remove(EMEmail.EmailChangeDelegte, new Action(this.NewEmail));
        EMEmail.EmailChangeDelegte = (Action)Delegate.Combine(EMEmail.EmailChangeDelegte, new Action(this.NewEmail));
    }

    void OnDisable()
    {
        EMEmail.EmailChangeDelegte = (Action)Delegate.Remove(EMEmail.EmailChangeDelegte, new Action(this.NewEmail));
    }

    public void Show(UINextDay ui,DateTime date)
    {
        DateTime curDate = GameManager.Instance._game.CurrentDate;

        _day.text = date.Day.ToString();
        if (curDate == date)
        {
            _weekday.ShowText("STRINGS.UI.NEXTDAY.TODAY");
            _yearMonth.text = Language.Instance.GetText("STRINGS.UI.NEXTDAY." + date.DayOfWeek.ToString().ToUpper()) + " " + date.Year + "-" + date.Month;
        }
        else
        {
            _weekday.ShowText("STRINGS.UI.NEXTDAY." + date.DayOfWeek.ToString().ToUpper());
            _yearMonth.text = date.Year + "-" + date.Month;
        }
        _UINextDay = ui;
        _date = date;

        TimeSpan dt = curDate.Subtract(date);
        if (dt.Days == 0 && !_bRuning)
        {
            Run();
        }
        else if(dt.Days != 0)
        {
            _bRuning = false;
            _process.GetComponent<RectTransform>().localScale = new Vector3(0, 1, 1);
            _wait.gameObject.SetActive(false);
        }

        _event.Show(_date);
    }

    void NewEmail()
    {
        _event.Show(_date);
    }

    public void Run()
    {
        _bRuning = true;
        _process.GetComponent<RectTransform>().localScale = new Vector3(0, 1, 1);
        this.gameObject.SetActive(true);
        _wait.gameObject.SetActive(true);
    }

    void Update()
    {
        if(_bRuning)
        {
            _wait.Rotate(new Vector3(0, 0, 1), -5);
            _process.GetComponent<RectTransform>().localScale = Vector3.MoveTowards(_process.GetComponent<RectTransform>().localScale, new Vector3((float)_UINextDay._currentStep / _UINextDay._totalStep, 1, 1), 10);
        }
    }
}
