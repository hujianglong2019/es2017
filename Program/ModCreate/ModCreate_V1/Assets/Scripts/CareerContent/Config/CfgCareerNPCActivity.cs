using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
#endif

[Serializable]
public class CfgCareerNPCActivity
{
    public string _summery;
    public List<CfgCareerCondition> _conditions;
//#if UNITY_EDITOR
//    [SelectDialog]
//#endif
    public NodeCanvas.DialogueTrees.DialogueTree _dialog;
#if UNITY_EDITOR
    [ListDrawerSettings(IsReadOnly = true, ShowIndexLabels = true )]
#endif
    public CfgCareerNPCActivityDay[] _repeatList = new CfgCareerNPCActivityDay[7];
}

[Serializable]
public class CfgCareerNPCActivityDay
{
#if UNITY_EDITOR
    [ListDrawerSettings(ShowIndexLabels = false, IsReadOnly = true)]
#endif
    public CfgCareerNPCActivityDetail[] _details;

    public CfgCareerNPCActivityDay()
    {
        _details = new CfgCareerNPCActivityDetail[ModScheduleManager.SheduleCountsPerDay];
    }
}

[Serializable]
public class CfgCareerNPCActivityDetail
{
#if UNITY_EDITOR
    [SelectScene]
#endif
    public uint _scene;
    [HideInInspector]
    public Position2Float _position;
}