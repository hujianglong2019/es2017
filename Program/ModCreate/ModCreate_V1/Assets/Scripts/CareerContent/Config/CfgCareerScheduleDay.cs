using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

[CreateAssetMenu(fileName = "ScheduleDay.asset", menuName = "Config/Create Schedule of Day")]
[Serializable]
public class CfgCareerScheduleDay : ScriptableObject
{
#if UNITY_EDITOR
    [ListDrawerSettings(IsReadOnly = true)]
#endif
    public CfgCareerSchedule[] _schedules = new CfgCareerSchedule[3]; 
}
