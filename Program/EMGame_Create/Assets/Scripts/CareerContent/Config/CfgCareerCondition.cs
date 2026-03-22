using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
#endif

public enum CareerConditionType
{
    Null = 0,
    RelationLevel = 1,
    RelationValue = 2,
    GameLevel = 3,
    GameAbility = 4,
    CharacterAbilityLevel = 5,
    CharacterAbilityValue = 6,
    Spirit = 7,
    Stress = 8,
    Stamina = 9,
    Fans = 10,
    SNSLevel = 11,
    Item = 12,

    MoneyCheck = 50,        //金钱要求
    QuestionCheck = 51,     //问答检查
    QuestionResult = 52,    //问答成绩
    TimeRequire = 101,      //时段要求
    DateRequire = 102,      //日期要求
    WeedDayRequire = 103,   //星期要求
    InDayIndex = 104,//第几天
    HaveNpc = 105,//npc在场

    HaveTrainPlan = 200,
    SkillCheck = 201, //检查玩家有没有指定类型的英雄技巧

    WeedDayRequireList = 1000,   //星期要求List
}

[Serializable]
public class CfgCareerCondition
{
    public CareerConditionType _type;

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.QuestionCheck)]
    [InfoBox("问答编号")]
#endif
    public uint _indexQuestion;
 

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.RelationLevel)]
    [InfoBox("和NPC关系达到等级")]
    [SelectNPC]
#endif
    public uint _relationNPC;

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.RelationValue)]
    [InfoBox("和NPC关系值大于（0-100）")]
    [SelectNPC]
#endif
    public uint _relationValueNPC;

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.Item)]
    [InfoBox("物品数量不小于")]
#endif
    public CfgCareerGoods _item;

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.TimeRequire)]
    [InfoBox("时段要求")]
#endif
    public List<EMCareerTimeSlot> _requiredTime;

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.DateRequire)]
    [InfoBox("日期要求")]
#endif
    public EMCareerDateTime _requiredDate = new EMCareerDateTime();

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.WeedDayRequire)]
    [InfoBox("星期几要求")]
#endif
    public DayOfWeek _requiredWeekday = DayOfWeek.Monday;

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.WeedDayRequireList)]
    [InfoBox("星期几要求，多选")]
#endif
    public List<DayOfWeek> _requiredWeekdayList;

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.InDayIndex)]
    [InfoBox("第几天，从游戏开始")]
#endif
    public uint _requiredInDayIndex = 1;

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.HaveNpc)]
    [InfoBox("NPC存在")]
    [SelectNPC]
#endif
    public uint _requiredNpcID = 1;

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.GameAbility)]
    [InfoBox("比赛能力要求")]
#endif
    public EMGameAblilityMoba _gameAbility = EMGameAblilityMoba.farm;

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.CharacterAbilityLevel)]
    [InfoBox("社会属性 等级要求")]
#endif
    public EMCareerCharacter _characterAbilityLevel;

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.CharacterAbilityValue)]
    [InfoBox("社会属性 值要求")]
#endif
    public EMCareerCharacter _characterAbilityValue;

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.MoneyCheck)]
    [InfoBox("金钱要求")]
#endif
    public bool _moenyShortageDialog;

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.HaveTrainPlan)]
    [InfoBox("是否拥有指定训练计划")]
#endif
    public CfgCareerTrainPlan _trainPlan;

#if UNITY_EDITOR
    [ShowIf("_type", CareerConditionType.SkillCheck)]
    [InfoBox("检查玩家有没有指定类型的英雄技巧")]
#endif
    public CfgCareerConditionSkill _skillCheck;

#if UNITY_EDITOR
    [HideIf("_type", CareerConditionType.TimeRequire)]
    [HideIf("_type", CareerConditionType.DateRequire)]
    [HideIf("_type", CareerConditionType.WeedDayRequire)]
    [HideIf("_type", CareerConditionType.WeedDayRequireList)]
    [HideIf("_type", CareerConditionType.InDayIndex)]
    [HideIf("_type", CareerConditionType.HaveNpc)]
    [HideIf("_type", CareerConditionType.HaveTrainPlan)]
#endif
    public float _quantity;

    [Serializable]
    public class CfgCareerConditionSkill
    {
#if UNITY_EDITOR
        [InfoBox("技巧等级")]
#endif
        public int _level = 1;

#if UNITY_EDITOR
        [InfoBox("是否全部类型")]
#endif
        public bool _allType = false;

#if UNITY_EDITOR
        [HideIf("_allType")]
        [InfoBox("技巧类型")]
#endif
        public EMCharacter _character = EMCharacter.Assassin;

#if UNITY_EDITOR
        [InfoBox("是否通用技巧")]
#endif
        public bool _common = false;
    }
}


