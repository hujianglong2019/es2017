using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Sirenix.OdinInspector;
#endif

//[CreateAssetMenu(fileName = "ModPlayerManager.asset", menuName = "Config/Create ModPlayerManager")]
public class ModPlayerManager : ScriptableObject
{
#if UNITY_EDITOR
    [FoldoutGroup("1.基本信息")]
    [LabelText("战队名")]
    [SelectLocalization]
#endif
    public string _teamName;

#if UNITY_EDITOR
    [FoldoutGroup("1.基本信息")]
    [LabelText("战队LOGO")]
#endif
    public Sprite _teamIcon;

#if UNITY_EDITOR
    [FoldoutGroup("1.基本信息")]
    [LabelText("教练")]
#endif
    public CfgCareerNPC _initCoach;

#if UNITY_EDITOR
    [FoldoutGroup("1.基本信息")]
    [LabelText("可选战队LOGO")]
#endif
    public List<Sprite> _selectTeamIcon;

#if UNITY_EDITOR
    [FoldoutGroup("1.基本信息")]
    [LabelText("队友 Top,Jungle,Mid,Adc,Support")]
#endif
    public List<CfgCareerNPC> _initTeamMembers;

#if UNITY_EDITOR
    [FoldoutGroup("2.初始能力")]
    [LabelText("Top")]
#endif
    public CfgCareerRole _abilityTop;
#if UNITY_EDITOR
    [FoldoutGroup("2.初始能力")]
    [LabelText("Jungle")]
#endif
    public CfgCareerRole _abilityJungle;
#if UNITY_EDITOR
    [FoldoutGroup("2.初始能力")]
    [LabelText("Mid")]
#endif
    public CfgCareerRole _abilityMid;
#if UNITY_EDITOR
    [FoldoutGroup("2.初始能力")]
    [LabelText("Adc")]
#endif
    public CfgCareerRole _abilityAdc;
#if UNITY_EDITOR
    [FoldoutGroup("2.初始能力")]
    [LabelText("Support")]
#endif
    public CfgCareerRole _abilitySupport;


#if UNITY_EDITOR
    [FoldoutGroup("2.初始能力")]
    [LabelText("初始行动值上限")]
#endif
    public int _initStaminaLimit = 50;

#if UNITY_EDITOR
    [FoldoutGroup("2.初始能力")]
    [LabelText("初始技巧池上限")]
#endif
    public int _initSkillLimit = 10;

#if UNITY_EDITOR
    [FoldoutGroup("3.初始配置")]
    [LabelText("初始工资")]
#endif
    public int _initSalary = 2000;

#if UNITY_EDITOR
    [FoldoutGroup("3.初始配置")]
    [LabelText("初始的英雄技能合成效果")]
#endif
    public List<CfgCareerTalentSkillEffect> _skillEffect;


#if UNITY_EDITOR
    [FoldoutGroup("3.初始配置")]
    [LabelText("初始训练计划")]
#endif
    public List<CfgCareerTrainPlan> _initTrainPlans;



#if UNITY_EDITOR
    [FoldoutGroup("3.初始配置")]
    [LabelText("初始训练赛的对手")]
#endif
    public List<CfgCareerTeam> _initPracticeTeams;



#if UNITY_EDITOR
    [FoldoutGroup("4.天梯")]
    [LabelText("天梯初始积分")]
#endif
    public int _ladderInitScore = 1000;

#if UNITY_EDITOR
    [FoldoutGroup("天梯")]
    [LabelText("每次天梯练习的战斗数量")]
#endif
    public int _ladderBattleCount = 3;

#if UNITY_EDITOR
    [FoldoutGroup("天梯")]
    [LabelText("每次天梯练习增加的压力")]
#endif
    public float _ladderBattleStress = 5;

#if UNITY_EDITOR
    [FoldoutGroup("天梯")]
    [LabelText("每次天梯练习消耗的行动值")]
#endif
    public int _ladderBattleStamina = 5;

#if UNITY_EDITOR
    [FoldoutGroup("天梯")]
    [LabelText("天梯单局获胜积分(范围随机)")]
    [ListDrawerSettings(IsReadOnly = true)]
#endif
    public int[] _ladderWinPoint = new int[2] { 50, 100};

#if UNITY_EDITOR
    [FoldoutGroup("天梯")]
    [LabelText("天梯单局失败积分(范围随机)")]
    [ListDrawerSettings(IsReadOnly = true)]
#endif
    public int[] _ladderLosePoint = new int[2] { -50, -20 };

#if UNITY_EDITOR
    [FoldoutGroup("天梯")]
    [LabelText("天梯目标及奖励")]
#endif
    public List<CfgCareerLadderGoal> _ladderGoals;

    public ModPlayerManager Clone()
    {
        return (ModPlayerManager)this.MemberwiseClone();
    }

}

 