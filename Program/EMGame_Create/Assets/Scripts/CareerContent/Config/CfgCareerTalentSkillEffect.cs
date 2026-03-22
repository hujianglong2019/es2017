using System;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities;
using Sirenix.Utilities.Editor;
#endif

[CreateAssetMenu(fileName = "SkillEffect.asset", menuName = "Config/Create Skill Effect")]
[Serializable]
public class CfgCareerTalentSkillEffect : CfgCareerTalent
{
#if UNITY_EDITOR
    [LabelText("可搭配的英雄技巧类别")]
#endif
    public List<EMMobaSkillType> _skillTypeRequired = new List<EMMobaSkillType>();


#if UNITY_EDITOR
    [TitleGroup("技巧效果-生效条件")]
    [LabelText("生效时间(全局模拟中,本回合,行动后,行动前)")]
#endif
    public EffectType _type = EffectType.Round;

#if UNITY_EDITOR
    [LabelText("描述是否显示生效时间")]
#endif
    public bool _showTypeDesc = false;


#if UNITY_EDITOR
    [LabelText("条件类型")]
#endif
    public ConditionType _condition = ConditionType.None;

#if UNITY_EDITOR
    [ShowIf("_condition", ConditionType.PlayerAbility)]
#endif
    public EMGameAblilityMoba _playerAbility = EMGameAblilityMoba.consciousness;

#if UNITY_EDITOR
    [ShowIf("_condition", ConditionType.PlayerCountInArea)]
#endif
    public CfgCareerTalent.TalentTarget _playerType = CfgCareerTalent.TalentTarget.Enemy;

#if UNITY_EDITOR
    [ShowIf("_condition", ConditionType.PlayerCountInArea)]
#endif
    public float _playerCountRange = 1;

#if UNITY_EDITOR
    [ShowIf("_condition", ConditionType.TargetAbilityDiffValue)]
#endif
    public EMGameAblilityMoba _abilityDiffPlayer = EMGameAblilityMoba.consciousness;

#if UNITY_EDITOR
    [ShowIf("_condition", ConditionType.TargetAbilityDiffValue)]
#endif
    public EMGameAblilityMoba _abilityDiffEnemy = EMGameAblilityMoba.consciousness;

#if UNITY_EDITOR
    [ShowIf("_condition", ConditionType.TargetSkillType)]
#endif
    public EMMobaSkillType _targetSkillType = EMMobaSkillType.MeleeAttack;

#if UNITY_EDITOR
    [HideIf("_condition", ConditionType.None)]
    [HideIf("_condition", ConditionType.TargetDieAfterAttack)]
    [HideIf("_condition", ConditionType.TargetSkillType)]
#endif
    public CompareType _conditionCompare = CompareType.MoreThan;

#if UNITY_EDITOR
    [HideIf("_condition", ConditionType.None)]
    [HideIf("_condition", ConditionType.TargetDieAfterAttack)]
    [HideIf("_condition", ConditionType.TargetSkillType)]
#endif
    public float _conditionValue;



//#if UNITY_EDITOR
//    //[SelectTalent]
//#endif
//    public CfgCareerTalent _talnet;

    public enum EffectType
    {
        Sim,
        Round,
        AfterAction,
        PreAction
    }

    public enum ConditionType
    {
        None = 0,
        ChampionLevel = 1,

        PlayerAbility = 10,     //选手能力
        ChampionHPValue = 11,   //英雄当前生命值
        ChampionHPPercent = 12, //英雄当前生命百分比
        PlayerCountInArea = 13,  //范围内选手数量
        TargetActValue = 15,    //目标行动值
        TargetAbilityDiffValue = 16,  //自身选手A属性与目标选手B属性的差值
        TargetDieAfterAttack = 17, //攻击后目标死亡
        TargetSkillType = 18 ,  //目标技巧类型
        TargetDistance = 19,    //目标距离
        TargetChampionHPPercent = 20, //目标英雄当前生命百分比
    }
}
