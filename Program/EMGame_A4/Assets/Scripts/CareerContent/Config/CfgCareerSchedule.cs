using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

[Serializable]
public class CfgCareerSchedule
{
    public string _summary;

    public EMCareerScheduleType _type;

#if UNITY_EDITOR
    [ShowIf("_type", EMCareerScheduleType.Event)]
#endif
    public bool _endScheduleAfterEvent = true;

#if UNITY_EDITOR
    [ShowIf("_type", EMCareerScheduleType.Event)]
#endif
    public List<CfgCareerAction> _events;

    //public CfgCareerSchedule _schedule;

    public CfgCareerSchedule Clone()
    {
        return (CfgCareerSchedule)this.MemberwiseClone();
    }
}
