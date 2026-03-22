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
public class CfgChampionBuff
{
    //public uint ID;

#if UNITY_EDITOR
    [LabelText("自定义备注")]
#endif
    public string _summary = "---";

    public CfgCareerTalent.CfgCareerTalentEffect _effect;

    public CfgChampionBuff Clone()
    {
        return (CfgChampionBuff)MemberwiseClone();
    }
}

[Serializable]
public class CfgChampionBuffCondition
{
    public CfgChampionBuffConditionType _type;
    public CompareType _compare;
    public float _value;

    public override string ToString()
    {
        string des = "";
        if(_type == CfgChampionBuffConditionType.SelfLevel)
        {
            des += "英雄等级";
        }
        else if (_type == CfgChampionBuffConditionType.TargetLevel)
        {
            des += "目标英雄等级";
        }

        if(_compare== CompareType.Equal)
        {
            des += "等于";
        }
        else if (_compare == CompareType.NotEqual)
        {
            des += "不等于";
        }
        else if (_compare == CompareType.MoreThan)
        {
            des += "大于";
        }
        else if (_compare == CompareType.MoreOrEqual)
        {
            des += "大于等于";
        }
        else if (_compare == CompareType.LessThan)
        {
            des += "小于";
        }
        else if (_compare == CompareType.LessOrEqual)
        {
            des += "小于等于";
        }

        des += _value.ToString();

        return des;
    }
}


public enum CfgChampionBuffConditionType
{
    SelfLevel,
    TargetLevel,
}