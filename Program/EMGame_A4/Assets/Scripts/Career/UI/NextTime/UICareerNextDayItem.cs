using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICareerNextDayItem : MonoBehaviour
{
    public RectTransform _rect;
    public Text _day, _week;
    public Image _icon;

    public void Show(DateTime date)
    {
        _day.text = date.Day.ToString();
        _week.text = XL.Game.Language.Language.Instance.GetText("STRINGS.UI.CALENDAR." + date.DayOfWeek.ToString());

        CfgCareerScheduleDay cfg = GameManager.Instance._careerGame._scheduleManager.GetScheduleOfTheDay(date);
        if(null != cfg)
        {
            bool isEvent = false;
            foreach (var item in cfg._schedules)
            {
                if(item._type == EMCareerScheduleType.Event)
                {
                    foreach (var e in item._events)
                    {
                        if(e._type == CareerActionType.PlayMatch)
                        {
                            isEvent = true;
                            _icon.sprite = ResourceManager.FindSprite("UI/CareerUI2", "icon_match");
                            break;
                        }

                        if (e._type == CareerActionType.Train)
                        {
                            isEvent = true;
                            _icon.sprite = ResourceManager.FindSprite("UI/CareerUI2", "icon_training");
                            break;
                        }
                    }
                }

                if (isEvent)
                    break;
            }

            _icon.gameObject.SetActive(isEvent);
        }
        else
        {
            _icon.gameObject.SetActive(false);
        }
    }
}
