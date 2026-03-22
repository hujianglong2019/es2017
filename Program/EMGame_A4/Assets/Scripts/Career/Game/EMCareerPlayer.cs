using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EMCareerPlayer : EMCareerRole
{
    public const int GAMEABILITY_PERLEVEL = 3; //每级获得的能力值
    public static readonly int MONEY_TRAIN = 0; //英雄训练奖金
    public static readonly int MONEY_PRACTICE_WIN = 100; //赢得练习赛奖金
    public static readonly int MONEY_PRACTICE_LOSE = 0; //输掉练习赛奖金
    public static readonly int MONEY_MATCH = 500; //比赛奖金
    public static readonly float EXP_COEF_TRAIN = 0.04f; //训练经验系数
    public static readonly float EXP_A_MATCH_WIN = 5f; //赢得比赛经验系数a
    public static readonly float EXP_A_MATCH_LOSE = 2f; //输掉比赛经验系数a
    public static readonly float EXP_B_MATCH_WIN = 1.1f; //赢得比赛经验系数b
    public static readonly float EXP_B_MATCH_LOSE = 1.1f; //输掉比赛经验系数b
    public static readonly float EXP_C_MATCH_WIN = 0; //赢得比赛经验系数c
    public static readonly float EXP_C_MATCH_LOSE = 0f; //输掉比赛经验系数c
    public static readonly float EXP_A_PRACTICE_WIN = 5f; //赢得练习赛经验系数a
    public static readonly float EXP_A_PRACTICE_LOSE = 2f; //输掉练习赛经验系数a
    public static readonly float EXP_B_PRACTICE_WIN = 1.1f; //赢得练习赛经验系数b
    public static readonly float EXP_B_PRACTICE_LOSE = 1.1f; //输掉练习赛经验系数b
    public static readonly float EXP_C_PRACTICE_WIN = 0f; //赢得练习赛经验系数c
    public static readonly float EXP_C_PRACTICE_LOSE = 0f; //输掉练习赛经验系数c
    //public static readonly float EXP_COEF_LADDER_PERENEMY = 0.04f; //天梯每个敌人经验系数
    //public static readonly float EXP_COEF_LADDER_TEAMMATE = 1f; //天梯队友经验系数
    public static readonly int[,] UNDERSTAND_OUTPUT = new int[7, 8]
    {
        //<=等级,训练单体,训练通用,天梯输,天梯赢,比赛输单体 ,比赛赢单体,比赛通用
        {  5,  2,  1,  0,  1,  0,  1,  0},
        { 15,  6,  1,  0,  1,  0,  1,  0},
        { 25, 10,  1,  0,  1,  0, 1,  0},
        { 35, 15,  2,  0,  1,  0, 1,  0},
        { 45, 20,  2,  0,  1,  0, 1,  0},
        { 55, 25,  3,  0,  1, 0, 1,  0},
        { 65, 30,  3,  0,  1, 0, 1,  0},
    };
    public static readonly float[,] LADDER_MATE_FIX = new float[6, 9] //天梯相关配置
    {
        // >=积分, 我方等级min, max(基于玩家),敌方等级min, max, 经验产出(胜), 经验产出(负), 理解产出(胜), 理解产出(负)
        { 0 ,      0.9f,       1.1f,        2,          3,   1,            0,           1,           0},
        { 3001,    0.9f,       1.1f,        4,          10,   2,            0,           1,           0},
        { 4001,    0.9f,       1.1f,        14,          20,   4,            0,           1,           0},
        { 5001,    0.9f,       1.1f,        24,          30,   8,            0,           1,           0},
        { 6001,    0.9f,       1.1f,        34,          40,   16,           0,           1,           0},
        { 7001,    0.9f,       1.1f,        44,          50,   32,           0,           1,           0},
    };

    public int[] _characterAbility; //品格能力
    protected int _characterPoints;
    public int characterPoints { get { return _characterPoints; } }
    protected float _characterExp;
    protected int _gamerPoints;
    public int gamerPoints { get { return _gamerPoints; } }

    public int _staminaCurrent;
    public int _staminaLimit;

    protected Dictionary<uint, float> _relations;
    protected Dictionary<uint, int> _relationLevels;
    protected Dictionary<string, int> _heroUnderstands;
    //英雄技巧合成效果
    public List<uint> _activedSkillEffect;
    public int _skillLimit; //技巧池上限

    public string _playerName;
    public string _teamName;
    public string _teamIconName;
    public uint _cocahID;

    [NonSerialized]
    public Sprite _teamIcon;

    [NonSerialized]
    public static Action OnFansChange;
    [NonSerialized]
    public static Action OnStaminaChange;

    //选手工资
    private int _salary;
    public int Salary
    {
        get { return _salary; }
        set { _salary = value; }
    }
 
    protected int _money;
    public int Money
    {
        get
        {
            return _money;
        }
    }

    public int _ladderScore //天梯积分
    {
        private set;
        get;
    }
    public List<int> _ladderAvaliableGoalScores = new List<int>();
    public List<int> _ladderRewardedGoalScores = new List<int>(); //已经奖励过的天梯目标分
    public bool _ladderPass, _ladderTeamControl;
    public int _ladderBattleType; //天梯战斗类型
    public int _ladderBattleIndex;
    public float _ladderBattleExp;
    public int _ladderBattleUnderstand;
    public int _ladderBattleScore;

    protected uint _roleID;

    [NonSerialized]
    protected CfgCareerRole _roleData;
    public CfgCareerRole roleData
    {
        get
        {
            if (_roleData == null)
                _roleData = GameManager.Instance._careerGame._roleManager.GetRole(_roleID);
            return _roleData;
        }
    }

    public void InitTest()
    {
        _gamerAbility = new float[] { 25, 25, 25, 25, 25 };
        _characterAbility = new int[] { 1, 1, 1, 1, 1 };

        _skills = new List<EMTeamMember.MemberSkill>();
        _talents = new List<uint>();
        _relations = new Dictionary<uint, float>();
        _relationLevels = new Dictionary<uint, int>();
    }

    public void Init(ModPlayerManager playerData)
    {
        base.Init(playerData._abilityTop);

        _roleID = playerData._abilityTop.ID;
        _roleData = playerData._abilityTop;

        _nickName = XL.Game.Language.Language.Instance.GetText(playerData._abilityTop._nickName);
        _name = XL.Game.Language.Language.Instance.GetText(playerData._abilityTop._name);
        _characterAbility = new int[5];

        _salary = playerData._initSalary;
        _staminaCurrent = _staminaLimit = playerData._initStaminaLimit;

        //For Test
        //for (int i = 0; i < _characterAbility.Length; i++)
        //{
        //    _characterAbility[i] = UnityEngine.Random.Range(0, 250);
        //}

        _teamName = playerData._teamName;
        _teamIcon = playerData._teamIcon;
        _cocahID = playerData._initCoach.ID;

        //for (int i = 0; i < _characterAbility.Length; i++)
        //{
        //    _characterAbility[i] = createData._characterAbility[i] + createData._characterAbilityAdd[i];
        //}
        //_gamerAbility = Utility.Clone(playerData._role._baseAbility);
        //for (int i = 0; i < _gamerAbility.Length; i++)
        //{
        //    _gamerAbility[i] = createData._gamerAbility[i] + createData._gamerAbilityAdd[i];
        //}

        //_characterPoints = createData._characterPoints;
        //_gamerPoints = createData._gamerPoints;

        //_skills = new List<EMTeamMember.MemberSkill>();
        //_talents = new List<uint>();
        _relations = new Dictionary<uint, float>();
        _relationLevels = new Dictionary<uint, int>();
        _heroUnderstands = new Dictionary<string, int>();
        _activedSkillEffect = new List<uint>();

        _banList = new List<uint>();
        _pickList = new List<uint>();
        _ladderRewardedGoalScores = new List<int>();
        _ladderAvaliableGoalScores = new List<int>();

        if (null != GameManager.Instance._careerGame)
        {
            _skillLimit = GameManager.Instance._careerGame._playerManager._initSkillLimit;
            //foreach (var e in GameManager.Instance._careerGame._championManager.Champions)
            //{
            //    if (e != null)
            //    {
            //        ChangeHeorUnderstand(e.ID.ToString(), 100);
            //    }
            //}

            foreach (var e in GameManager.Instance._careerGame._playerManager._skillEffect)
            {
                if(e!=null)
                    _activedSkillEffect.Add(e.ID);
            }

            foreach (var item in GameManager.Instance._careerGame._playerManager._ladderGoals)
            {
                _ladderAvaliableGoalScores.Add(item._scoreRequire);
            }
        }
    }

    protected override void ResetSkills(CfgCareerRoleHeroSkill[] skills)
    {
        base.ResetSkills(skills);

        foreach (var skill in _skills)
        {
            if(skill.type == EMMobaSkillType.Common)
            {
                foreach(var cfg in GameManager.Instance._careerGame._talentSkillManager._values)
                {
                    if(cfg._talnet != null && cfg._talnet.ID == skill.attack)
                    {
                        skill.type = cfg._type;
                        break;
                    }
                }
            }
        }
    }

    public override EMTeamMember GetTeamMember()
    {
        EMTeamMember member =  base.GetTeamMember();
        return member;
    }

    public override uint GetGameID()
    {
        return 0;
    }


    /// <summary>
    /// 资源
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public int GetResoruce(EMCareerGoodsCostType type)
    {
        if (type == EMCareerGoodsCostType.Fans)
        {
            return Fans;
        }
        else if (type == EMCareerGoodsCostType.Money)
        {
            return Money;
        }
        return 0;
    }

    public void AddResoruce(EMCareerGoodsCostType type, int change)
    {
        if (type == EMCareerGoodsCostType.Fans)
        {
            Fans += change;
        }
        else if (type == EMCareerGoodsCostType.Money)
        {
            _money += change;
        }
    }

    /// <summary>
    /// 资金变动
    /// </summary>
    /// <param name="change"></param>
    public void MoneyChange(int change)
    {
        _money += change;
    }

    /// <summary>
    /// 粉丝变化
    /// </summary>
    /// <param name="change"></param>
    public override void FansChange(int change)
    {
        int levelPre = SNSLevel;

        Fans += change;
        if (Fans < 0)
            Fans = 0;

        int levelAfter = SNSLevel;
        if (levelPre != levelAfter)
        {
            GameManager.Instance._careerGame.AddSNSNoticeLevel(levelAfter, levelAfter > levelPre);
        }

        if (null != OnFansChange)
            OnFansChange();
    }

    /// <summary>
    /// 获得薪水
    /// </summary>
    public void GetSalary()
    {
        MoneyChange(Salary + SNS_LEVEL_SALARY[SNSLevel - 1]);
    }

    /// <summary>
    /// 天梯积分变动
    /// </summary>
    /// <param name="change"></param>
    public void LadderScoreChange(int change)
    {
        _ladderScore += change;
        if (_ladderScore < 0) _ladderScore = 0;
    }

    public void ResetLadderBattleData()
    {
        _ladderBattleIndex = 0;
        _ladderBattleExp = 0;
        _ladderBattleScore = 0;
        _ladderBattleUnderstand = 0;
    }

    public void StaminaChange(int change)
    {
        _staminaCurrent += change;
        if (_staminaCurrent < 0) _staminaCurrent = 0;
        if (_staminaCurrent > _staminaLimit) _staminaCurrent = _staminaLimit;

        if (null != OnStaminaChange)
            OnStaminaChange();
    }

    /// <summary>
    /// 比赛能力点数变动
    /// </summary>
    /// <param name="point"></param>
    public void ChangeGamePoint(int point)
    {
        _gamerPoints += point;
    }

    /// <summary>
    /// 获得比赛能力数值
    /// </summary>
    /// <param name="ability"></param>
    /// <param name="point"></param>
    public void AddGameAbility(EMGameAblilityMoba ability, int point)
    {
        _gamerAbility[(int)ability - 1] += point;
        if (_gamerAbility[(int)ability - 1] < 0) _gamerAbility[(int)ability - 1] = 0;
    }

    /// <summary>
    /// 增加比赛经验
    /// </summary>
    /// <param name="exp"></param>
    /// <returns></returns>
    public override bool AddGameExp(float exp)
    {
        bool levelup = base.AddGameExp(exp);
        return levelup;
    }

    /// <summary>
    /// 比赛能力升级
    /// </summary>
    public override void LevelUp()
    {
        base.LevelUp();
        ChangeGamePoint(GAMEABILITY_PERLEVEL);
    }

    public bool IsSkillAvaliable(int skillLevel)
    {
        if (skillLevel <= 0 || skillLevel - 1 >= SKILL_LEVEL_REQUIRE.Length)
            return true;

        return _level >= SKILL_LEVEL_REQUIRE[skillLevel - 1];
    }

    /// <summary>
    /// 品格能力点数变动
    /// </summary>
    /// <param name="point"></param>
    public void ChangeCharacterPoint(EMCareerCharacter ability, int point)
    {
        _characterAbility[(int)ability] += point;

        if (_characterAbility[(int)ability] < 0)
            _characterAbility[(int)ability] = 0;
        else
        {
            int level = GetCharacterAbilityLevel(ability);
            int maxLevel = GetCharacterAbilityMaxLevel(ability);
            if (level > maxLevel || (level == maxLevel && _characterAbility[(int)ability] > CHARACTER_ABILITY_KEY[maxLevel]))
            {
                _characterAbility[(int)ability] = CHARACTER_ABILITY_KEY[maxLevel];
            }
        }
    }

    /// <summary>
    /// 增加品格经验
    /// </summary>
    /// <param name="exp"></param>
    public void AddCharacterExp(float exp)
    {
        _characterExp += exp;
        if (_characterExp >= 100)
        {
            //ChangeCharacterPoint((int)(_characterExp / 100));
            _characterExp = _characterExp % 100;
            Debug.Log("TODO show character level up");
        }
    }

    public int GetAvaliableCharacterAbility(EMCareerCharacter ability)
    {
        int value = _characterAbility[(int)ability];
        int maxLevel = GetCharacterAbilityMaxLevel(ability);
        for (int i = maxLevel - 1; i >= 0;  i--)
        {
            if (value >= CHARACTER_ABILITY_KEY[i])
            {
                value -= CHARACTER_ABILITY_KEY[i];
                break;
            }
        }

        return value;
    }

    public int GetCurrentMaxCharacterAbility(EMCareerCharacter ability)
    {
        int min = 0;
        int max = CHARACTER_ABILITY_KEY[0];
        int value = _characterAbility[(int)ability];
        int maxLevel = GetCharacterAbilityMaxLevel(ability);
        for (int i = maxLevel - 1; i >= 0; i--)
        {
            if (value >= CHARACTER_ABILITY_KEY[i])
            {
                min = CHARACTER_ABILITY_KEY[i];
                if (i < CHARACTER_ABILITY_KEY.Length - 1)
                    max = CHARACTER_ABILITY_KEY[i + 1];
                break;
            }
        }

        return max - min;
    }

    public int GetCharacterAbilityLevel(EMCareerCharacter ability)
    {
        int level = 0;
        int value = _characterAbility[(int)ability];
        for (int i = CHARACTER_ABILITY_KEY.Length - 2; i >= 0; i--)
        {
            if (value >= CHARACTER_ABILITY_KEY[i])
            {
                level = i + 1;
                break;
            }
        }

        if (level > GetCharacterAbilityMaxLevel(ability))
            level = GetCharacterAbilityMaxLevel(ability);
        return level;
    }

    public int GetCharacterAbilityMaxLevel(EMCareerCharacter ability)
    {
        return CHARACTER_ABILITY_MAX_LEVEL[(int)ability];
    }

    /// <summary>
    /// 英雄理解数量变化
    /// </summary>
    /// <param name="hero"></param>
    /// <param name="value"></param>
    public void ChangeHeorUnderstand(string hero, int value)
    {
        if (_heroUnderstands.ContainsKey(hero))
        {
            _heroUnderstands[hero] += value;
        }
        else
            _heroUnderstands.Add(hero, value);

        if (_heroUnderstands[hero] < 0)
            _heroUnderstands[hero] = 0;
    }

    /// <summary>
    /// 指定英雄的理解数量
    /// </summary>
    /// <param name="hero"></param>
    /// <returns></returns>
    public override int GetHeroUnderstand(string hero)
    {
        if (_heroUnderstands.ContainsKey(hero))
            return _heroUnderstands[hero];

        return 0;
    }

    /// <summary>
    /// 增加指定npc的关系等级
    /// </summary>
    /// <param name="npc"></param>
    public void AddRelationLevel(uint npc)
    {
        if(!_relationLevels.ContainsKey(npc))
            _relationLevels.Add(npc, 0);

        if (_relations.ContainsKey(npc))
        {
            _relations[npc] = 0;
        }

        _relationLevels[npc]++;

        CfgCareerNPC cfgNpc = GameManager.Instance._careerGame._npcManager.GetNpc(npc);
        if(cfgNpc!=null)
            UnityAnalytics.AnalyticsReport(AnalyticsType.Story1_Behavior, "RelationLevelUp_"+LanguageManager.Instance.GetText(cfgNpc._roleData._nickName), _relationLevels[npc]);
    }

    /// <summary>
    /// 增加指定npc的关系值
    /// </summary>
    /// <param name="npc"></param>
    /// <param name="relationValue"></param>
    public void AddRelation(uint npc, float relationValue)
    {
        if (_relations.ContainsKey(npc))
        {
            _relations[npc] += relationValue;
        }
        else
        {
            _relations.Add(npc, relationValue);
        }

        if (_relations[npc] < 0)
            _relations[npc] = 0;

        if (_relations[npc] > EMCareerNPC.LEVELUP_RELATION_VALUE)
            _relations[npc] = EMCareerNPC.LEVELUP_RELATION_VALUE;
    }

    /// <summary>
    /// 指定npc的关系值
    /// </summary>
    /// <param name="npc"></param>
    /// <returns></returns>
    public float GetRelationValue(uint npc)
    {
        if (_relations.ContainsKey(npc))
            return _relations[npc];

        return 0;
    }

    /// <summary>
    /// 指定npc的关系等级
    /// </summary>
    /// <param name="npc"></param>
    /// <returns></returns>
    public int GetRelationLevel(uint npc)
    {
        if (_relationLevels.ContainsKey(npc))
            return _relationLevels[npc];

        return 0;
    }

    /// <summary>
    /// 获得英雄技巧合成效果
    /// </summary>
    /// <param name="ID"></param>
    public void AddSkillEffect(uint ID)
    {
       CfgCareerTalentSkillEffect effect =  GameManager.Instance._careerGame._talentSkillEffectManager.GetSkillEffect(ID);
        if (effect == null)
            return;

        if(!_activedSkillEffect.Contains(ID))
            _activedSkillEffect.Add(ID);
    }

    public void RemoveSkill(int index)
    {
        _skills.RemoveAt(index);
    }

    public void AddSkill(EMTeamMember.MemberSkill newSkill)
    {
        if (_skills.Count == 0)
            newSkill.index = 1;
        else
            newSkill.index = _skills[_skills.Count - 1].index + 1;
        _skills.Add(newSkill);
    }

    #region Base Info
    public override Sprite GetRoleHalfImage()
    {
        return roleData._imageHalf;
    }

    public override Sprite GetRoleHeadImage()
    {
        return roleData._imageHead;
    }

    public Sprite GetTeamLogo()
    {
        if(_teamIcon!=null)
        {
            return _teamIcon;
        }

        foreach(var s in GameManager.Instance._careerGame._playerManager._selectTeamIcon)
        {
            if(s.name == _teamIconName)
            {
                _teamIcon = s;
                return _teamIcon;
            }
        }

        return null;
    }

    #endregion

    #region static method

    public enum OutputType
    {
        Match,
        Train,
        Ladder,
    }

    /// <summary>
    /// 训练和比赛产出
    /// </summary>
    /// <param name="type"></param>
    /// <param name="win"></param>
    /// <param name="level"></param>
    /// <param name="specific"></param>
    /// <param name="common"></param>
    public static void GetUnderstandOutput(OutputType type, bool win, int level, out int specific, out int common)
    {
        specific = 0;
        common = 0;

        if (level > UNDERSTAND_OUTPUT[UNDERSTAND_OUTPUT.GetLength(0) - 1, 0])
            level = UNDERSTAND_OUTPUT[UNDERSTAND_OUTPUT.GetLength(0) - 1, 0];
        for (int i = 0; i < UNDERSTAND_OUTPUT.GetLength(0); i++)
        {
            if(level <= UNDERSTAND_OUTPUT[UNDERSTAND_OUTPUT.GetLength(0) - 1, 0])
            {
                if(type == OutputType.Train)
                {
                    specific = UNDERSTAND_OUTPUT[i, 1];
                    common = UNDERSTAND_OUTPUT[i, 2];
                }
                else if(type == OutputType.Ladder)
                {
                    specific = UNDERSTAND_OUTPUT[i, win ? 4 : 3];
                    common = 0;
                }
                else
                {
                    specific = UNDERSTAND_OUTPUT[i, win ? 6 : 5];
                    common = UNDERSTAND_OUTPUT[i, 7];
                }

                break;
            }
        }
    }

    /// <summary>
    /// 天梯战斗中队友或对手的等级
    /// </summary>
    /// <param name="isOp"></param>
    /// <returns></returns>
    public static int GetLadderMateLevel(bool isOp)
    {
        int score = GameManager.Instance._careerGame._player._ladderScore;
        for (int i = LADDER_MATE_FIX.GetLength(0) - 1; i >= 0; i--)
        {
            if(score >= LADDER_MATE_FIX[i, 0])
            {
                if (isOp)
                    return Utility.Random(GameManager.Instance._random, (int)LADDER_MATE_FIX[i, 3], (int)LADDER_MATE_FIX[i, 4] + 1);
                else
                {
                    int min = (int)(GameManager.Instance._careerGame._player._level * LADDER_MATE_FIX[i, 1]);
                    if (min < 1) min = 1;
                    int max = (int)(GameManager.Instance._careerGame._player._level * LADDER_MATE_FIX[i, 2]);
                    if (max < 1) max = 1;
                    return Utility.Random(GameManager.Instance._random, min, max + 1);
                }
            }
        }

        return 1;
    }

    /// <summary>
    /// 天梯产出
    /// </summary>
    /// <param name="win"></param>
    /// <param name="exp"></param>
    /// <param name="understand"></param>
    public static void GetLadderOutput(bool win, out float exp, out int understand)
    {
        exp = 0;
        understand = 0;

        int score = GameManager.Instance._careerGame._player._ladderScore;
        for (int i = LADDER_MATE_FIX.GetLength(0) - 1; i >= 0; i--)
        {
            if (score >= LADDER_MATE_FIX[i, 0])
            {
                exp = LADDER_MATE_FIX[i, win ? 5 : 6];
                understand = (int)LADDER_MATE_FIX[i, win ? 7 : 8];
            }
        }
    }

    #endregion
}

//public class EMCareerPlayerCreate
//{
//    public string _nickName;
//    public string _firstName;
//    public string _lastName;

//    public int[] _characterAbility; //管理能力
//    public float[] _gamerAbility;   //比赛能力

//    public int[] _characterAbilityAdd;
//    public int[] _gamerAbilityAdd;

//    public int _characterPoints;
//    public int _gamerPoints;
//}