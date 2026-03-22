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

public enum CareerActionType
{
    GetItem         = 0,        //获得物品
    ChangeScene     = 1,        //切换场景
    StartDialog     = 2,        //开始对话
    PlayMatch       = 3,        //打比赛
    Train           = 4,        //训练
    PreMatchResearch= 5,        //战前研究
    NextTime        = 6,        //跳到下一时间点
    NextDay         = 7,        //跳到下一天
    PracticeMatch   = 8,        //训练赛
    TeamGetItem     = 9,        //全队队员获得物品
    NPCGetItem      = 10,       //指定NPC获得物品
    LoadLastSave    = 11,       //载入最近存档
    RestartGame     = 12,       //重新开始游戏
    QuitGame        = 13,       //退出游戏

    AddPracticeTeam = 20,       //添加新训练战队
    AddLadderGoal = 21,         //添加新天梯积分目标

    PaySalary          = 30,       //发薪水
    StartQuestion   =31,           //问答
    EndQuestion = 32,           //结束问答

    BlackScreenStart = 100,      //开始黑屏效果
    BlackScreenEnd  = 101,      //结束黑屏效果

    OpenStore       = 200,      //打开商店
    OpenUISell      = 201,      //打开卖出
    OpenUIRelation  = 202,      //打开关系UI
    OpenUIResearch  = 203,      //打开技巧研究UI
    OpenUIAllocatePoints = 204, //打开加点UI
    OpenUISkillManage = 205,    //打开技巧管理UI
    OpenUISave = 206,//打开存档保存UI
    OpenUICreatePlayer = 207,//打开选手创建
    OpenUICreateTeam = 208,//打开战队创建
    OpenUIBag = 209,//打开背包
    OpenUITeamMember = 210,//打开选手信息
    OpenUIPhone = 211,//打开手机信息
    CloseUIPhone = 212,//关闭手机信息
    OpenMap = 213,//打开地图
    OpenLadder = 214, //打开天梯
    OpenSNSPhone = 215, //打开社交
    CloseSNSPhone = 216, //关闭社交

    TutorialSkillResearch = 500,  //开始技巧研究引导

    CustomEvent     =1000,
}

public enum CareerItemType
{
    Relation        = 0,    //关系值
    RelationLevel   = 1,    //关系等级
    Fans            = 10,   //粉丝数 
    Exp_Battle      = 11,   //战斗经验
    //Exp_Character   = 12,   //人格经验
    Exp_Battle_BaseOnLevel = 12, //基于当前等级升级所需经验的百分比
    Ability_Battle  = 13,   //战斗能力值
    Ability_Character = 14, //人格能力值
    Skill           = 20,   //英雄技巧
    SkillEffect     = 21,   //英雄技巧-效果
    SkillUpperLimit = 22,   //技巧上限
    Unlock_SkillLevel      = 23,   //解锁熟练度
    HeroUnderstand  = 30,   //英雄理解
    Talent          = 40,   //天赋
    Item            = 50,   //道具
    Money           = 60,   //金钱
    Stress          = 70,   //压力值
    StressLimit     = 71,   //压力上限
    Spirit          = 80,   //精神值
    SpiritLimit     = 81,   //精神上限
    Buff            = 90,   //buff
    PracticeTeam    = 100,  //训练队伍
    TrainPlan       = 110,  //训练计划
    Stamina         = 120,  //行动值
    StaminaLimit    = 121,  //行动值上限
    Salary          = 130,  //薪水
}

public enum CareerItemRelationEffect
{
    None,
    Small,
    Middle,
    Big
}

[Serializable]
public class CfgCareerAction
{

#if UNITY_EDITOR
    [LabelText("执行操作")]
#endif
    public CareerActionType _type;

#if UNITY_EDITOR
    [LabelText("描述")]
    [ReadOnly]
    [CustomValueDrawer("DrawValueDesc")]
#endif
    public string _summary;

#if UNITY_EDITOR
    [LabelText("在游戏中使用后显示文字结果")]
    [ShowIf("_type", CareerActionType.GetItem)]
#endif
    public bool _showDialog;

#if UNITY_EDITOR
    [LabelText("问答编号")]
    [ShowIf("_type", CareerActionType.StartQuestion)]
#endif
    public int _indexQuestion;

#if UNITY_EDITOR
    [LabelText("在游戏中使用后显示文字结果")]
    [ShowIf("_type", CareerActionType.NPCGetItem)]
#endif
    public bool _showNPCDialog;

#if UNITY_EDITOR
    [LabelText("在游戏中使用后显示文字结果")]
    [ShowIf("_type", CareerActionType.TeamGetItem)]
#endif
    public bool _showTeamDialog;

#if UNITY_EDITOR
    [LabelText("获得物品")]
    [ShowIf("_type", CareerActionType.GetItem)]
#endif
    public CfgCareerItem _item;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.OpenMap)]
    [LabelText("选择场景")]
    [SelectScene]
#endif
    public uint _openSceneID;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.NPCGetItem)]
    [LabelText("获得物品的NPC")]
    [SelectNPC]
#endif
    public uint _npcGetItem;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.NPCGetItem)]
    [LabelText("NPC获得物品")]
#endif
    public CfgCareerItem _npcItem;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.TeamGetItem)]
    [LabelText("获得物品")]
#endif
    public CfgCareerItem _teamItem;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.ChangeScene)]
    [LabelText("选择场景")]
    [SelectScene]
#endif
    public uint _scene;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.ChangeScene)]
    [LabelText("播放缩圈特效")]
#endif
    public bool _sceneEffect;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.StartDialog)]
    [LabelText("选择对话树（文件引用）")]
    //[SelectDialog]
#endif
    public NodeCanvas.DialogueTrees.DialogueTree _dialog;


#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.OpenUIPhone)]
    [LabelText("发来信息的NPC")]
    [SelectNPC]
#endif
    public uint _phoneNpcID;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.OpenUIPhone)]
    [LabelText("发来信息内容-对话树（文件引用）")]
#endif
    public NodeCanvas.DialogueTrees.DialogueTree _phoneDialog;


#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.Train)]
    [LabelText("训练前执行对话（文件引用）")]
#endif
    public NodeCanvas.DialogueTrees.DialogueTree _trainDialog;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.Train)]
    [LabelText("训练后强制增加熟练度（暂时无效）")]
#endif
    public int _trainAddHeroUnderstand;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.PlayMatch)]
    [LabelText("选择比赛对手")]
    //[SelectTeam]
#endif
    public CfgCareerTeam _team;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.OpenUITeamMember)]
    [LabelText("选择战队")]
#endif
    public CfgCareerTeam _showTeam;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.AddPracticeTeam)]
    [LabelText("选择增加的训练对手（文件引用）")]
#endif
    public CfgCareerTeam _practiceTeam;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.PlayMatch)]
    [LabelText("正式比赛-失败对话（文件引用）")]
#endif
    public NodeCanvas.DialogueTrees.DialogueTree _loseEndDialogue;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.PlayMatch)]
    [LabelText("正式比赛-赛制")]
#endif
    public EMCupCompetitionSystem _bo = EMCupCompetitionSystem.BO3;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.PracticeMatch)]
    [LabelText("是否只打一场（会自动切换到下一个时间段）")]
#endif
    public bool _practiceOnce;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.OpenStore)]
    [LabelText("选择开启的商店")]
    [SelectStore]
#endif
    public string _store;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.OpenStore)]
    [LabelText("是否强制刷新商品")]
#endif
    public bool _forceRefresh;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.OpenUIRelation)]
    [SelectNPC]
#endif
    public uint _npcRelation;

#if UNITY_EDITOR
    [ShowIf("_type", CareerActionType.AddLadderGoal)]
    [LabelText("天梯目标奖励（文件引用）")]
#endif
    public CfgCareerLadderGoal _ladderGoal;

    [HideInInspector]
    public Action _customEvent;


#if UNITY_EDITOR
    string DrawValueDesc(string value, GUIContent label)
    {
        string str = LocalizationWindow.GetString("STRINGS.CAREER.EDITORTIP.ACTION_TYPE." + _type.ToString().ToUpper());

        if(_type == CareerActionType.GetItem)
        {
            str += "\n";
            str += LocalizationWindow.GetString("STRINGS.CAREER.EDITORTIP.ITEM_TYPE." + _item._type.ToString().ToUpper());
        }
        else if (_type == CareerActionType.NPCGetItem)
        {
            str += "\n";
            str += LocalizationWindow.GetString("STRINGS.CAREER.EDITORTIP.ITEM_TYPE." + _npcItem._type.ToString().ToUpper());
        }
        else if (_type == CareerActionType.TeamGetItem)
        {
            str += "\n";
            str += LocalizationWindow.GetString("STRINGS.CAREER.EDITORTIP.ITEM_TYPE." + _teamItem._type.ToString().ToUpper());
        }

        if (!string.IsNullOrEmpty(str))
        {
            SirenixEditorGUI.BeginIndentedHorizontal();

            var hideLabel = label == null;
            if (hideLabel == false)
            {
                GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 4).ExpandWidth(false));
            }
            else
            {
                GUILayout.Space(5);
            }

            GUILayout.TextArea(str);

            SirenixEditorGUI.EndIndentedHorizontal();
        }

        return "";
    }
#endif
}

[Serializable]
public class CfgCareerItem
{
#if UNITY_EDITOR
    [LabelText("类型")]
#endif
    public CareerItemType _type;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.Relation)]
    [LabelText("关系值增加对象")]
    [SelectNPC]
#endif
    public uint _npc;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.Relation)]
    [LabelText("关系值增加播放特效类型")]
#endif
    public CareerItemRelationEffect _relationEffect;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.RelationLevel)]
    [LabelText("关系等级增加对象")]
    [SelectNPC]
#endif
    public uint _npcRelationLevel;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.Item)]
    [LabelText("道具")]
    [SelectGoods]
#endif
    public int _item;
    
#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.Skill)]
    [LabelText("英雄技巧")]
#endif
    public CfgCareerRoleHeroSkill _skill;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.SkillEffect)]
    [LabelText("英雄技巧效果（文件引用）")]
#endif
    public CfgCareerTalentSkillEffect _effect;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.Unlock_SkillLevel)]
    [LabelText("英雄定位")]
#endif
    public EMCharacter _skillType = EMCharacter.Assassin;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.Unlock_SkillLevel)]
    [LabelText("通用")]
#endif
    public bool _skillCommon = false;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.Unlock_SkillLevel)]
    [LabelText("熟练度等级")]
    [CustomValueDrawer("DrawLevel")]
#endif
    public int _skillLevel = 2;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.HeroUnderstand)]
    [LabelText("英雄理解")]
#endif
    public CfgCareerRoleHeroUnderstand _understand;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.Talent)]
    [LabelText("选手天赋（文件引用）")]
#endif
    public CfgCareerTalent _talent;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.Ability_Battle)]
    [LabelText("比赛能力")]
#endif
    public EMGameAblilityMoba _battleAbility;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.Ability_Character)]
    [LabelText("社会属性")]
#endif
    public EMCareerCharacter _characterAbility;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.Buff)]
    [LabelText("Buff")]
#endif
    public CfgCareerItemBuff _buff;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.PracticeTeam)]
    [LabelText("训练队伍(文件引用)")]
#endif
    public CfgCareerTeam _practiceTeam;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.TrainPlan)]
    [LabelText("训练计划(文件引用)")]
#endif
    public CfgCareerTrainPlan _trainPlan;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.Fans)]
    [LabelText("粉丝随机增长")]
#endif
    public bool _fansRandom;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.Fans)]
    [LabelText("发微博")]
#endif
    public bool _addSNSNotice;

#if UNITY_EDITOR
    [ShowIf("_type", CareerItemType.Fans)]
    [ShowIf("_addSNSNotice")]
    [LabelText("微博内容")]
    [SelectLocalization]
#endif
    public string _SNSNoticeText;

#if UNITY_EDITOR
    [HideIf("_type", CareerItemType.Buff)]
    [HideIf("_type", CareerItemType.Skill)]
    [HideIf("_type", CareerItemType.SkillEffect)]
    [HideIf("_type", CareerItemType.Unlock_SkillLevel)]
    [HideIf("_type", CareerItemType.PracticeTeam)]
    [HideIf("_type", CareerItemType.TrainPlan)]
    [LabelText("是否使用对话树中的本地变量")]
#endif
    public bool _useLocalVariable;

#if UNITY_EDITOR
    [ShowIf("_useLocalVariable")]
    [LabelText("对话树中的本地变量名")]
#endif
    public string _localVariable;

#if UNITY_EDITOR
    [HideIf("_type", CareerItemType.Buff)]
    [HideIf("_type", CareerItemType.Skill)]
    [HideIf("_type", CareerItemType.SkillEffect)]
    [HideIf("_type", CareerItemType.Unlock_SkillLevel)]
    [HideIf("_type", CareerItemType.PracticeTeam)]
    [HideIf("_type", CareerItemType.TrainPlan)]
    [LabelText("值")]
#endif
    public float _itemCount = 1;

#if UNITY_EDITOR
    int DrawLevel(int value, GUIContent label)
    {
        SirenixEditorGUI.BeginIndentedHorizontal();

        var hideLabel = label == null;
        if (hideLabel == false)
        {
            GUILayout.Label(label, GUILayoutOptions.Width(EditorGUIUtility.labelWidth - 4).ExpandWidth(false));
        }
        else
        {
            GUILayout.Space(5);
        }

        int[] indexs;
        string[] names;

        if (_skillCommon)
        {
            indexs = new int[3] { 1, 2, 3 };
            names = new string[3] { "普通职业", "职业高手", "职业顶级" };
        }
        else
        {
            indexs = new int[5] { 1, 2, 3, 4, 5 };
            names = new string[5] { "普通职业", "职业高手", "职业顶级", "王者级", "传奇级" };
        }

        int index = 0;
        for (int i = 0; i < indexs.Length; i++)
        {
            if (indexs[i] == (int)value)
            {
                index = i;
                break;
            }
        }

        index = EditorGUILayout.Popup(index, names);

        SirenixEditorGUI.EndIndentedHorizontal();

        return indexs[index];
    }
#endif
}

[Serializable]
public class CfgCareerItemBuff
{
    public enum Type
    {
        AbilityValue    = 0,    //能力值增加
        AbilityPercent  = 1,    //能力百分比增幅
        ExpValue        = 2,
        ExpPercent      = 3,    
        UnderstandValue = 4,
        UnderstandPercent = 5,

    }

    public enum TimeType    //buff时效类型
    {
        Day,        //日计
        TimeSlot,   //时间段计
        Match,      //场（比赛）计
        BO,         //局(BO)计
    }

    public TimeType _timeType = TimeType.Day;
    public int _time = 1;
    public Type _type;

#if UNITY_EDITOR
    [HideIf("_type", Type.ExpValue)]
    [HideIf("_type", Type.ExpPercent)]
    [HideIf("_type", Type.UnderstandValue)]
    [HideIf("_type", Type.UnderstandPercent)]
#endif
    public EMGameAblilityMoba _ability = EMGameAblilityMoba.consciousness;

    public float _param;
}