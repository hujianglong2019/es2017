using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
#endif

using NodeCanvas.DialogueTrees;

[CreateAssetMenu(fileName = "NPC.asset", menuName = "Config/Create NPC")]
[Serializable]
public class CfgCareerNPC : ScriptableObject
{
#if UNITY_EDITOR
    [LabelText("ID")]
#endif
    public uint ID;

#if UNITY_EDITOR
    [LabelText("备注")]
#endif
    public string _summary;

#if UNITY_EDITOR
    [LabelText("人物数据")]
#endif
    public CfgCareerRole _roleData;

#if UNITY_EDITOR
    [LabelText("隐藏人物-不出现在场景互动中")]
#endif
    public bool _hideInScene;

#if UNITY_EDITOR
    [SelectLocalization]
    [LabelText("关系标签")]
#endif
    public string _relationTag;

#if UNITY_EDITOR
    [LabelText("最高关系等级")]
#endif
    public uint _relationMax = 10;

#if UNITY_EDITOR
    [LabelText("解锁关系等级 奖励")]
    [CfgNPCRelationTalent]
#endif
    public List<CfgCareerNPCRelationTalent> _relationTalent;


#if UNITY_EDITOR
    [LabelText("解锁关系等级 邀请")]
#endif
    public NodeCanvas.DialogueTrees.DialogueTree _appointmentDialog;

#if UNITY_EDITOR
    [LabelText("日常活动")]
    [CfgNPCActivity]
#endif
    public List<CfgCareerNPCActivity> _activities; //日常活动

    public CfgCareerNPC Clone()
    {
        return (CfgCareerNPC)MemberwiseClone();
    }
}


[Serializable]
public class CfgCareerNPCAppointment
{
    public string _summary;

    public List<CfgCareerCondition> _conditions;

    public CfgCareerDialog _dialog;
}

[Serializable]
public class CfgCareerNPCRelationTalent
{
#if UNITY_EDITOR
    [LabelText("解锁等级")]
#endif
    public int _level;


#if UNITY_EDITOR
    [LabelText("获得 天赋 或者 技巧效果")]
#endif
    public CfgCareerTalent _talent;

#if UNITY_EDITOR
    [LabelText("获得 其他")]
#endif
    public CfgCareerAction _item;
}