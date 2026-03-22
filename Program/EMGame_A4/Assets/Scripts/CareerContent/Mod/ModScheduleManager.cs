using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModScheduleManager.asset", menuName = "Config/Create ModScheduleManager")]
public class ModScheduleManager : ScriptableObject
{
    public const int SheduleCountsPerDay = 3;

    [HideInInspector]
    public int _startYear = 2017;
    [HideInInspector]
    public int _startMonth = 3;
    [HideInInspector]
    public int _startDay = 25;

    [HideInInspector]
    public int _endYear = 2017;
    [HideInInspector]
    public int _endMonth = 12;
    [HideInInspector]
    public int _endDay = 26;

    [HideInInspector]
    public int _currYear = 2017;
    [HideInInspector]
    public int _currMonth = 3;
    [HideInInspector]
    public int _currDay = 25;

    [HideInInspector]
    public List<CfgCareerScheduleDay> _schedules;

    public DateTime StartDay
    {
        get
        {
            return new DateTime(_startYear, _startMonth, _startDay);
        }
    }

    public DateTime EndDay
    {
        get
        {
            return new DateTime(_endYear, _endMonth, _endDay);
        }
    }

    public int GetGetScheduleIndexOfTheDay(DateTime time)
    {
        return (time - new DateTime(_startYear, _startMonth, _startDay)).Days;
    }

    public CfgCareerScheduleDay GetScheduleOfTheDay(DateTime time)
    {
        if (time < new DateTime(_startYear, _startMonth, _startDay))
            return null;

        int index = GetGetScheduleIndexOfTheDay(time);

        if (index < _schedules.Count)
            return _schedules[index];
        else
            return null;
    }
}
