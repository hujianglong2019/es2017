using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;   
using BehaviorDesigner.Runtime;
using XL.Game.Language;

public class MobaCorePlayerStatistics
{
    public int kill;
    public int dead;
    public int assist;
    public int killCreep;

    public float Rating
    {
        get
        {
            return (kill + assist) / (float)(dead + 1);
        }
    }
}

public class MobaCorePlayer : MobaCoreActor
{
    /// <summary>
    /// 所在Game
    /// </summary>
    public MobaCoreGame _game;


    /// <summary>
    /// 所在队伍
    /// </summary>
    public MobaCoreTeam Team
    {
        get
        {
           return _game._teams[_side];
        }
    }

    /// <summary>
    /// 选手
    /// </summary>
    public EMTeamMember _teamMember;


    /// <summary>
    /// 玩家移动
    /// </summary>
    public MobaCorePlayerMove _move;

    /// <summary>
    /// 团战最低血线
    /// </summary>
    public float MinCombatHP
    {
        private set;
        get;
    }

    /// <summary>
    /// 玩家位置
    /// </summary>
    public MobaPlayerPosition _playerPosition;

    /// <summary>
    /// 玩家位置,字符
    /// </summary>
    public string _playerPositionStr;

    /// <summary>
    /// 玩家英雄
    /// </summary>
    public MobaCorePlayerChampion _mobaPlayerChampion;

    /// <summary>
    /// 玩家英雄New
    /// </summary>
    public MobaCorePlayerChampionNew _mobaPlayerChampionNew;

    /// <summary>
    /// 玩家属性
    /// </summary>
    public List<float> _playerAttributes;

    /// <summary>
    /// 玩家统计
    /// </summary>
    public MobaCorePlayerStatistics _playerStatistics;

    public List<MobaCorePlayer> _killedList;//死前杀人数
    public int _multiKillTime;//死前一段时间内杀人数,计时器
    public List<MobaCorePlayer> _multiKilledList;//死前一段时间内杀人数

    public MobaCorePlayer _lastAttacker
    {
        protected set;
        get;
    }

    public System.Random _random;

    public float GoldHave
    {
        get
        {
            if(ChessMode)
            {
                return _mobaPlayerChampionNew.GoldHave;
            }
            else
            {
                return _mobaPlayerChampion.GoldHave;
            }
        }
    }

    /// <summary>
    /// 野怪buffer
    /// </summary>
    private Dictionary<MobaCoreMonsterType, List<MobaCoreMonsterBuffer>> _monsterBuffer;


    /// <summary>
    /// 当一个敌方化身出现在视野中，再从视野中消失。我方能获得该单位3个tick的准确位置信息
    /// </summary>
    public int _delayInVision;

    /// <summary>
    /// 复活倒计时
    /// </summary>
    public int _deadNeedTickCount;

    /// <summary>
    /// 作战时的战斗力
    /// </summary>
    public float BattlePower
    {
        get
        {
            return GetATK() * CurrentHp;
        }
    }

    /// <summary>
    /// 玩家行为树
    /// </summary>
    public BehaviorTree _bhTree;

    /// <summary>
    /// 玩家任务
    /// </summary>
    public bool HaveTask
    {
        get { if (CurrentTask == null) return false; return true; }
    }
    private MobaTask _currentTask;
    public MobaTask CurrentTask
    {
        get
        {
            if (null != TempTask)
                return TempTask;
            return _currentTask;
        }
    }

    //不考虑临时任务
    public MobaTask CurrentRealTask
    {
        get
        {
            return _currentTask;
        }
    }

    /// <summary>
    /// 临时Task
    /// </summary>
    public MobaTask TempTask
    {
        private set;
        get;
    }
    private int _tempTaskTicks; //临时Task持续时长

    public void ClearTask()
    {
        _currentTask = null;
    }

    public void AssignTask(MobaTask task)
    {
        _currentTask = task;
    }

    public void ClearTempTask()
    {
        TempTask = null;
        _tempTaskTicks = 0;
    }

    public void AssignTempTask(MobaTask task, int ticks)
    {
        TempTask = task;
        _tempTaskTicks = ticks;
    }

    /// <summary>
    /// 玩家 战斗状态
    /// </summary>
    private bool _bCombat;
    public bool bCombat
    {
        get { return _bCombat; }
        set { _bCombat = value; }
    }

    /// <summary>
    /// 玩家 回城状态
    /// </summary>
    private bool _bBackbase;
    public bool bBackbase
    {
        get { return _bBackbase; }
        set { _bBackbase = value; }
    }

    /// <summary>
    /// 玩家 战场位置
    /// </summary>
    private Vector2 _combatPosition;
    public Vector2 CombatPosition
    {
        get { return _combatPosition; }
    }

    /// <summary>
    /// 团战事件 
    /// </summary>
    private MobaCoreGame.TeamFightEvent _combatEvent;
    public MobaCoreGame.TeamFightEvent CombatEvent
    {
        get { return _combatEvent; }
    }

    private MobaCorePlayer _consumeTarget;


    /// <summary>
    /// 保护塔
    /// </summary>
    private bool _bProtectTower;
    public bool bProtectTower
    {
        get { return _bProtectTower; }
    }
    public MobaCoreTower _protectTower;
    public MobaCoreLane _protectLane;
    public List<MobaCorePlayer> _protectTowerExcutor;

    /// <summary>
    /// 触发回城的血线
    /// </summary>
    public float backBaseHpPercent
    {
        private set;
        get;
    }

    /// <summary>
    /// 事件
    /// </summary>
    public MobaEvent mobaEvent
    {
        get
        {
            return _mobaEvent;
        }
        set
        {
            _mobaEvent = value;

            if (_mobaEvent == null)
            {
                //ClearTask();
                //_game._teams[_side].RebuildPlayerTask(this);

                _eventReady = false;
            }
        }
    }
    private MobaEvent _mobaEvent;

    /// <summary>
    /// 事件就绪
    /// </summary>
    public bool _eventReady;

    /// <summary>
    /// 战略防御
    /// </summary>
    public bool _strategyDefence;

    /// <summary>
    /// 团战buff，影响推线推塔
    /// </summary>
    public float _combatBuff = 1;

    /// <summary>
    /// 集合推线
    /// </summary>
    public bool _combatTogether;
    public bool _eventTogether;

    /// <summary>
    /// 精神
    /// </summary>
    public float _spirit { private set; get; }
    public float _spiritLimit { private set; get; }
    /// <summary>
    /// 压力
    /// </summary>
    public float _stress { private set; get; }
    public float _stressLimit { private set; get; }

    public int _roleLevel;

    /// <summary>
    /// 保底精神值（AI技能释放阀值）
    /// </summary>
    public float _spiritRetain = 0;

    /// <summary>
    /// 职责
    /// </summary>
    protected EMGameMobaWarChessPosition _duty;

    public EMGameMobaWarChessPosition warChessPosition
    {
        private set;
        get;
    }

    /// <summary>
    /// 装备的赛场天赋
    /// </summary>
    public List<uint> _talents;

    public List<int> GetDutyValue
    {
        get
        {
            List<int> value = LuaManager.Instance.GetHeroDistributionValue((int)_mobaPlayerChampionNew._champion.ID);
            if (_duty != EMGameMobaWarChessPosition.None)
            {
                //for (int i = 0; i < value.Count; i++)
                //{
                //    if (i != (int)_duty)
                //        value[i] = 0;
                //    else
                //        value[i] = 100;
                //}
                value[(int)_duty] += 100;
            }
            return value;
        }
    }

    public bool ChessMode
    {
        private set;
        get;
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <returns></returns>
    public void InitChessMode(System.Random random ,int teamSide,EMTeamMember member, MobaPlayerPosition position, int level)
    {
        this._random = random;

        OnKillPlayer = null;

        ChessMode = true;

        _teamMember = member;
        _side = teamSide;
        _playerPosition = position;
        _playerPositionStr = Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + _playerPosition.ToString());

        if (member._spiritLimit <= 0)
        {
            _spirit = 100;
            _spiritLimit = 100;
        }
        else
        {
            _spirit = _spiritLimit = member._spiritLimit;
        }

        if (member._stressLimit <= 0)
        {
            _stress = 10;
            _stressLimit = 100;
        }
        else
        {
            _stress = 0;
            _stressLimit = member._stressLimit;
        }

        _move = new MobaCorePlayerMove();
        _move.Init(this);

        _playerStatistics = new MobaCorePlayerStatistics();
        _monsterBuffer = new Dictionary<MobaCoreMonsterType, List<MobaCoreMonsterBuffer>>();
        _killedList = new List<MobaCorePlayer>();

        if (!ChessMode)
        {
            List<LuaManager.CfgChampions> recordHeroData = null;
            if (teamSide == 0)
                recordHeroData = MobaGame.Instance._recordData._teamHero1;
            else
                recordHeroData = MobaGame.Instance._recordData._teamHero2;

            if (!_game._inReplay || recordHeroData == null || recordHeroData.Count <= (int)position)
            {
                if (member != null && LuaManager.Instance._champions.ContainsKey(member.mobaGameUseHero))
                {
                    LuaManager.CfgChampions champ = LuaManager.Instance._champions[member.mobaGameUseHero];
                    int skillID = member.mobaGameUseHeroSkill;
                    int skillStarLevel = member.GetHeroSkillLevel(member.mobaGameUseHero);
                    _mobaPlayerChampion = new MobaCorePlayerChampion(champ, this);
                    _mobaPlayerChampion._skillID = member.moraleState == MoraleState.Bad ? 0 : skillID;
                    _mobaPlayerChampion._skillIndex = member.mobaGameUseHeroSkillIndex;
                    _mobaPlayerChampion._skillStarLevel = skillStarLevel + (member.moraleState == MoraleState.Poor ? -1 : 0);
                    if (_mobaPlayerChampion._skillStarLevel < 0)
                        _mobaPlayerChampion._skillStarLevel = 0;
                }
                else
                {
                    List<int> mcIDList = new List<int>(LuaManager.Instance._champions.Keys);
                    int id = mcIDList[UnityEngine.Random.Range(0, mcIDList.Count)];
                    //LuaManager.CfgChampions champ = LuaManager.Instance._champions[_side*5+(int)_playerPosition+1];
                    LuaManager.CfgChampions champ = LuaManager.Instance._champions[id];
                    _mobaPlayerChampion = new MobaCorePlayerChampion(champ, this);

                    _mobaPlayerChampion._skillID = 1;
                    _mobaPlayerChampion._skillStarLevel = 1;
                }
            }
            else
            {
                if (member != null)
                {
                    int skillID = member.mobaGameUseHeroSkill;
                    int skillStarLevel = member.GetHeroSkillLevel(member.mobaGameUseHero);
                    _mobaPlayerChampion = new MobaCorePlayerChampion(recordHeroData[(int)position], this);
                    _mobaPlayerChampion._skillID = member.moraleState == MoraleState.Bad ? 0 : skillID;
                    _mobaPlayerChampion._skillIndex = member.mobaGameUseHeroSkillIndex;
                    _mobaPlayerChampion._skillStarLevel = skillStarLevel + (member.moraleState == MoraleState.Poor ? -1 : 0);
                    if (_mobaPlayerChampion._skillStarLevel < 0)
                        _mobaPlayerChampion._skillStarLevel = 0;
                }
                else
                {
                    List<int> mcIDList = new List<int>(LuaManager.Instance._champions.Keys);
                    int id = mcIDList[UnityEngine.Random.Range(0, mcIDList.Count)];
                    //LuaManager.CfgChampions champ = LuaManager.Instance._champions[_side*5+(int)_playerPosition+1];
                    LuaManager.CfgChampions champ = LuaManager.Instance._champions[1];
                    _mobaPlayerChampion = new MobaCorePlayerChampion(champ, this);

                    _mobaPlayerChampion._skillID = 1;
                    _mobaPlayerChampion._skillStarLevel = 1;
                }
            }

            _mobaPlayerChampion.InitSkill();
            _mobaPlayerChampion.InitCharacterBuff();
        }
        else
        {
            int skillID = member.mobaGameUseHeroSkill;
            int skillStarLevel = member.GetHeroSkillLevel(member.mobaGameUseHero);

            EMCareerGame careerGame = null;
            if (GameManager.Exists)
               careerGame = GameManager.Instance._careerGame;
            if (careerGame == null)
                careerGame = EMMobaWarChessManager.Instance._careerGame;

            _mobaPlayerChampionNew = new MobaCorePlayerChampionNew(careerGame._championManager.GetChampion((uint)member.mobaGameUseHero), this);

            _mobaPlayerChampionNew._skillID = skillID;
            _mobaPlayerChampionNew._skillIndex = member.mobaGameUseHeroSkillIndex;
            _mobaPlayerChampionNew._skillStarLevel = skillStarLevel;

            EMTeamMember.MemberSkill skill = member.GetSkill(member.mobaGameUseHeroSkillIndex);
            if(skill!=null)
            {
                _mobaPlayerChampionNew._skillType = skill.type;
                _mobaPlayerChampionNew._skillAttack = skill.attack;
                _mobaPlayerChampionNew._skillEffectID = skill.effect;
            }
            else
            {
                _mobaPlayerChampionNew._skillType = EMMobaSkillType.Common;
                List<CfgCareerTalentSkill> commonSkills = GameManager.Instance._careerGame._talentSkillManager.GetTargetTypeSkills(EMMobaSkillType.Common);
                if (commonSkills.Count > 0)
                {
                    CfgCareerTalentSkill commonSkill = commonSkills[Utility.Random(_random, 0, commonSkills.Count)];
                    _mobaPlayerChampionNew._skillAttack = commonSkill._talnet.ID;
                }
                else
                {
                    EMLogManager.Instance.Log("Cannot find common skill !!!");
                }
            }

            if (_mobaPlayerChampionNew._skillStarLevel < 0)
                _mobaPlayerChampionNew._skillStarLevel = 0;

            _mobaPlayerChampionNew.InitSkill();
        }

        LevelUp(level);

        _playerAttributes = new List<float>();

        if (member != null)
        {
            float positionDebuff = (position.ToString() != _teamMember._data.position[0].ToLower()) ? LuaManager.Instance.GetPositionDebuffer() : 1;
            for (int i = 0; i < member._data.abilityNew.Length; i++)
            {
                _playerAttributes.Add(member.GetAblilityMoba(i) * positionDebuff);
            }
        }

        ResetHp();

        MinCombatHP = Utility.Random(this._random, 0.7f, 0.8f);
        backBaseHpPercent = 0.5f;
        //if (position == MobaPlayerPosition.top)
        //{
        //    backBaseHpPercent = LuaManager.Instance.GetMobaBackBaseHpPercentByAttitude(Team._team._data.Attitude_Top);
        //}
        //else if (position == MobaPlayerPosition.mid)
        //{
        //    backBaseHpPercent = LuaManager.Instance.GetMobaBackBaseHpPercentByAttitude(Team._team._data.Attitude_Mid);
        //}
        //else if (position == MobaPlayerPosition.adc || position == MobaPlayerPosition.support)
        //{
        //    backBaseHpPercent = LuaManager.Instance.GetMobaBackBaseHpPercentByAttitude(Team._team._data.Attitude_Bot);
        //}

        if (ChessMode)
        {
            //通过备战设置选手赛场定位
            SetWarChessPosition(member.mobaWarchessPosition);

            _talents = new List<uint>();
            if (null != _teamMember._activedTalents)
            {
                _talents.AddRange(_teamMember._activedTalents);
            }

            InitActSpeed();

            if (null != member._role)
                _roleLevel = member._role._level;
        }
    }

    /// <summary>
    /// 初始化
    /// </summary>
    /// <returns></returns>
    public void Init(MobaCoreGame game,EMTeamMember member, int teamSide, MobaPlayerPosition position)
    {
        this._random = game._random;
        OnKillPlayer = null;

        if (GameManager.Exists)
            ChessMode = GameManager.Instance._gameMode == GameMode.Career;
        else
            ChessMode = false;
      
        _teamMember = member;
        _side = teamSide;
        _game = game;
        _playerPosition = position;
        _playerPositionStr = Language.Instance.GetText("STRINGS.CONFIG.POSITION_MOBA." + _playerPosition.ToString());

        _spirit = member._spirit;
        _spiritLimit = member._spiritLimit;
        _stress = member._stress;
        _stressLimit = member._stressLimit;

        _move = new MobaCorePlayerMove();
        _move.Init(this);

        _playerStatistics = new MobaCorePlayerStatistics();
        _monsterBuffer = new Dictionary<MobaCoreMonsterType, List<MobaCoreMonsterBuffer>>();

        GameObject obj = new GameObject(teamSide.ToString() + position.ToString() + "Behavior_PlayerAI");
        _bhTree = obj.AddComponent<BehaviorTree>();
        _bhTree.ExternalBehavior = Resources.Load<ExternalBehavior>("BehaviorTree/Behavior_PlayerAI");
        _bhTree.StartWhenEnabled = false;

        SharedInt team = (SharedInt)_bhTree.GetVariable("_team");
        team.Value = _side;
        SharedInt teamMemberPosition = (SharedInt)_bhTree.GetVariable("_position");
        teamMemberPosition.Value = (int)_playerPosition;

        BehaviorManager.instance.DisableBehavior(_bhTree);
        BehaviorManager.instance.EnableBehavior(_bhTree);

        if (!ChessMode)
        {
            List<LuaManager.CfgChampions> recordHeroData = null;
            if (teamSide == 0)
                recordHeroData = MobaGame.Instance._recordData._teamHero1;
            else
                recordHeroData = MobaGame.Instance._recordData._teamHero2;

            if (!_game._inReplay || recordHeroData == null || recordHeroData.Count <= (int)position)
            {
                if (member != null && LuaManager.Instance._champions.ContainsKey(member.mobaGameUseHero))
                {
                    LuaManager.CfgChampions champ = LuaManager.Instance._champions[member.mobaGameUseHero];
                    int skillID = member.mobaGameUseHeroSkill;
                    int skillStarLevel = member.GetHeroSkillLevel(member.mobaGameUseHero);
                    _mobaPlayerChampion = new MobaCorePlayerChampion(champ, this);
                    _mobaPlayerChampion._skillID = member.moraleState == MoraleState.Bad ? 0 : skillID;
                    _mobaPlayerChampion._skillIndex = member.mobaGameUseHeroSkillIndex;
                    _mobaPlayerChampion._skillStarLevel = skillStarLevel + (member.moraleState == MoraleState.Poor ? -1 : 0);
                    if (_mobaPlayerChampion._skillStarLevel < 0)
                        _mobaPlayerChampion._skillStarLevel = 0;
                }
                else
                {
                    List<int> mcIDList = new List<int>(LuaManager.Instance._champions.Keys);
                    int id = mcIDList[UnityEngine.Random.Range(0, mcIDList.Count)];
                    //LuaManager.CfgChampions champ = LuaManager.Instance._champions[_side*5+(int)_playerPosition+1];
                    LuaManager.CfgChampions champ = LuaManager.Instance._champions[id];
                    _mobaPlayerChampion = new MobaCorePlayerChampion(champ, this);

                    _mobaPlayerChampion._skillID = 1;
                    _mobaPlayerChampion._skillStarLevel = 1;
                }
            }
            else
            {
                if (member != null)
                {
                    int skillID = member.mobaGameUseHeroSkill;
                    int skillStarLevel = member.GetHeroSkillLevel(member.mobaGameUseHero);
                    _mobaPlayerChampion = new MobaCorePlayerChampion(recordHeroData[(int)position], this);
                    _mobaPlayerChampion._skillID = member.moraleState == MoraleState.Bad ? 0 : skillID;
                    _mobaPlayerChampion._skillIndex = member.mobaGameUseHeroSkillIndex;
                    _mobaPlayerChampion._skillStarLevel = skillStarLevel + (member.moraleState == MoraleState.Poor ? -1 : 0);
                    if (_mobaPlayerChampion._skillStarLevel < 0)
                        _mobaPlayerChampion._skillStarLevel = 0;
                }
                else
                {
                    List<int> mcIDList = new List<int>(LuaManager.Instance._champions.Keys);
                    int id = mcIDList[UnityEngine.Random.Range(0, mcIDList.Count)];
                    //LuaManager.CfgChampions champ = LuaManager.Instance._champions[_side*5+(int)_playerPosition+1];
                    LuaManager.CfgChampions champ = LuaManager.Instance._champions[1];
                    _mobaPlayerChampion = new MobaCorePlayerChampion(champ, this);

                    _mobaPlayerChampion._skillID = 1;
                    _mobaPlayerChampion._skillStarLevel = 1;
                }
            }

            _mobaPlayerChampion.InitSkill();
            _mobaPlayerChampion.InitCharacterBuff();
        }
        else
        {
            int skillID = member.mobaGameUseHeroSkill;
            int skillStarLevel = member.GetHeroSkillLevel(member.mobaGameUseHero);

            if (GameManager.Exists)
                _mobaPlayerChampionNew = new MobaCorePlayerChampionNew(GameManager.Instance._careerGame._championManager.GetChampion((uint)member.mobaGameUseHero), this);
            else
                _mobaPlayerChampionNew = new MobaCorePlayerChampionNew(new CfgChampionNew() { ID = 1, _hp = new IncrementalValue() { _base = 100, _add = 100} , _keyECO = new List<CfgChampionNew.KeyValueBuff>(), _keyLevel = new List<CfgChampionNew.KeyValueBuff>()}, this);

            _mobaPlayerChampionNew._skillID = skillID;
            _mobaPlayerChampionNew._skillIndex = member.mobaGameUseHeroSkillIndex;
            _mobaPlayerChampionNew._skillStarLevel = skillStarLevel;
            if (_mobaPlayerChampionNew._skillStarLevel < 0)
                _mobaPlayerChampionNew._skillStarLevel = 0;

            EMTeamMember.MemberSkill skill = member.GetSkill(member.mobaGameUseHeroSkillIndex);
            if (null != skill)
            {
                _mobaPlayerChampionNew._skillType = skill.type;
                _mobaPlayerChampionNew._skillAttack = skill.attack;
                _mobaPlayerChampionNew._skillEffectID = skill.effect;
            }
            else
            {
                _mobaPlayerChampionNew._skillType = EMMobaSkillType.Common;
                List<CfgCareerTalentSkill> commonSkills = GameManager.Instance._careerGame._talentSkillManager.GetTargetTypeSkills(EMMobaSkillType.Common);
                if(commonSkills.Count > 0)
                {
                    CfgCareerTalentSkill commonSkill = commonSkills[Utility.Random(_random, 0, commonSkills.Count)];
                    _mobaPlayerChampionNew._skillAttack = commonSkill._talnet.ID;
                }
                else
                {
                    EMLogManager.Instance.Log("Cannot find common skill !!!");
                }
            }

            _mobaPlayerChampionNew.InitSkill();
        }

        _playerAttributes = new List<float>();

        if (member != null)
        {
            float positionDebuff = (position.ToString() != _teamMember._data.position[0].ToLower()) ? LuaManager.Instance.GetPositionDebuffer() : 1;
            for (int i = 0; i < member._data.abilityNew.Length; i++)
            {
                _playerAttributes.Add(member.GetAblilityMoba(i) * positionDebuff);
            }
        }

        Respawn();

        MinCombatHP = Utility.Random(_game._random, 0.7f, 0.8f);
        backBaseHpPercent = 0.5f;
        if(position == MobaPlayerPosition.top)
        {
            backBaseHpPercent = LuaManager.Instance.GetMobaBackBaseHpPercentByAttitude(Team._team._data.Attitude_Top);
        }
        else if(position == MobaPlayerPosition.mid)
        {
            backBaseHpPercent = LuaManager.Instance.GetMobaBackBaseHpPercentByAttitude(Team._team._data.Attitude_Mid);
        }
        else if(position == MobaPlayerPosition.adc || position == MobaPlayerPosition.support)
        {
            backBaseHpPercent = LuaManager.Instance.GetMobaBackBaseHpPercentByAttitude(Team._team._data.Attitude_Bot);
        }

        if (ChessMode)
        {
            //通过备战设置选手赛场定位
            SetWarChessPosition(member.mobaWarchessPosition);
            //选手使用的赛场天赋
            _talents = new List<uint>();
            if (null != _teamMember._activedTalents)
            {
                _talents.AddRange(_teamMember._activedTalents);
            }

            InitActSpeed();

            if (null != member._role)
                _roleLevel = member._role._level;
        }
    }

    void InitActSpeed()
    {
        ActSpeed = 30 + GetPlayerAttribute(EMGameAblilityMoba.judgement) / 5;
    }

    public void SetWarChessPosition(int uiPositionIndex)
    {
        EMGameMobaWarChessPosition duty = EMGameMobaWarChessPosition.None;
        switch(uiPositionIndex)
        {
            case 0:
                duty = EMGameMobaWarChessPosition.Strike;
                break;
            case 1:
                duty = EMGameMobaWarChessPosition.Disturb;
                break;
            case 2:
                duty = EMGameMobaWarChessPosition.Front;
                break;
            case 3:
                duty = EMGameMobaWarChessPosition.Back;
                break;
            case 4:
                duty = EMGameMobaWarChessPosition.Support;
                break;
        }

        SetWarChessPosition(duty);
    }

    public void SetWarChessPosition(EMGameMobaWarChessPosition duty)
    {
        _duty = duty;
        if(_duty == EMGameMobaWarChessPosition.None)
        {
            List<int> dutyValue = GetDutyValue;
            int index = 0;
            int maxValue = int.MinValue;
            for (int i = 0; i < dutyValue.Count; i++)
            {
                if(dutyValue[i] >= maxValue)
                {
                    index = i;
                    maxValue = dutyValue[i];
                }
            }

            warChessPosition = (EMGameMobaWarChessPosition)index;
        }
        else
        {
            warChessPosition = _duty;
        }
    }

    /// <summary>
    /// 选手更新
    /// </summary>
    /// <returns></returns>
    public void Tick(int tickCount)
    {
        if(_tempTaskTicks > 0)
        {
            _tempTaskTicks--;

            if(_tempTaskTicks <= 0 || IsDead())
            {
                ClearTempTask();
            }
        }

        _move.TickMove();
        BehaviorManager.instance.Tick(_bhTree);
        
        foreach(var buffer in _monsterBuffer)
        {
            for(int i= buffer.Value.Count-1; i >= 0;i--)
            {
                buffer.Value[i]._bufferCoolDown--;

                if(buffer.Value[i]._bufferCoolDown<=0)
                {
                    buffer.Value.RemoveAt(i);
                }
            }
        }

        AddGoldHave(2 * _game._perTickTime);

        if(!ChessMode)
            _mobaPlayerChampion.TickSkill();

    }


    /// <summary>
    /// buffer
    /// </summary>
    /// <returns></returns>
    public void AddBuffer(MobaCoreMonsterType monsterType, MobaCoreMonsterBuffer buffer)
    {
        if (buffer == null)
            return;

        if(! _monsterBuffer.ContainsKey(monsterType))
        {
            _monsterBuffer.Add(monsterType, new List<MobaCoreMonsterBuffer>());
        }
        MobaCoreMonsterBuffer b = new MobaCoreMonsterBuffer(buffer._bufferaddHPLevel, buffer._bufferAddAtk, buffer._bufferTime);
        _monsterBuffer[monsterType].Add(b);
    }

    #region Escape

    /// <summary>
    /// 是否打算逃跑
    /// </summary>
    /// <returns></returns>
    public bool WantToEscape()
    {
        if (_combatEvent.IsTeamFight())
            return false;

        //根据回城血量态度，计算自己（2距离内所有同阵营）被攻击者（2距离内所有同阵营）之间的DPS比 非常激进0.1 激进0.2 平常0.3 保守0.4 非常保守0.5
        float eV = this._game._map.GetAroundPlayersDPS(this.Position, 1, this._sideD);
        float mV = this._game._map.GetAroundPlayersDPS(this.Position, 1, this._side);

        if (this._game._teams[_side].CurTaskChunk == null)
            return false;

        MOBATaskExecuteMannerType mannaerType = this._game._teams[_side].CurTaskChunk.GetMobaPlayerBackBaseMannerType((int)this._playerPosition);
        float param =0.5f - ((int)mannaerType) * 0.1f;

        if (mV < eV * param)
            return true;

        return false;
    }

    /// <summary>
    /// 尝试逃跑
    /// </summary>
    /// <returns></returns>
    public bool TryToEscape()
    {
        //能否跑掉几率 = （要跑的“走位”属性 - 攻击的“走位”属性）*15% * 英雄类型对应逃跑走位系数 + 20%
        float enemyPositioning = 0;
        foreach (var p in this._game._map.GetAroundPlayers(this.Position, 1, this._side))
        {
            float positioning = p.GetPlayerAttribute(EMGameAblilityMoba.consciousness);
            if (positioning > enemyPositioning)
            {
                enemyPositioning = positioning;
            }
        }

        float heroEscapePositionParam = _mobaPlayerChampion.GetHeroEscapePositionParam();

        float minEscapeValue = 0.5f;
        float attributeEscapeValue = (GetPlayerAttribute(EMGameAblilityMoba.consciousness) >= enemyPositioning) ? 0.15f : 0.01f;
        float chance = (GetPlayerAttribute(EMGameAblilityMoba.consciousness) - enemyPositioning) * attributeEscapeValue * heroEscapePositionParam + minEscapeValue;

        bool isEscape = Utility.RandomValid(this._game._random, 0f, 1f, chance);

        if (isEscape)
        {
            //#region Escape Log
            //MobaLogData logData = new MobaLogData();
            //logData.logType = MobaLogData.LogType.Escape;
            //logData.time = MobaGame.Instance.GetTimeString(0);
            //logData.p1.Add(this);
            //logData.parameter.Add(isEscape.ToString());
            //logData.parameter.Add(chance.ToString());
            //MobaGame.Instance.AddLogger(logData);
            //#endregion
        }

        //#if UNITY_EDITOR
        //        isEscape = true;
        //        DebugManager.LogMobaBattle(_sideD + " - " + _playerIndex + " <color=#808000ff>TryEscape</color> " + isEscape + " chance: " + chance);
        //#endif

        return isEscape;
    }

    /// <summary>
    /// 闪现脱离战斗
    /// </summary>
    public bool EscapeFlash()
    {
        //闪现
        Vector2 home = _game._map._fountains[_side].Position;
        AStarNode startNode = _game._map._aStarUtils[_side].GetNode((int)Position.x, (int)Position.y);
        AStarNode endNode = _game._map._aStarUtils[_side].GetNode((int)home.x, (int)home.y);
        IList<AStarNode> path = _game._map._aStarUtils[_side].FindPath(startNode, endNode);

        if (path == null)
        {
            Utility.LogError("路径不可达：" + Position.ToString("0F") + "====>" + home.ToString("0F"));
            return false;
        }

        Vector2 targetPosition;
        if (path.Count <= 2)
        {
            targetPosition = home;
        }
        else
        {
            targetPosition = new Vector2(path[path.Count-2].nodeX, path[path.Count - 2].nodeY);
        }

        this._posX = (int)targetPosition.x;
        this._posY = (int)targetPosition.y;
        this._move._position = targetPosition;
        this._move._nextPosition = targetPosition;
        this._move.TargetPosition = targetPosition;

        bCombat = false;
        _consumeTarget = null;

        return true;
        
    }

    #endregion

    #region Combat Damage Attack Protect Limit Consume AttackTower

    public Action OnRespawn;

    /// <summary>
    /// 泉水复活
    /// </summary>
    /// <returns></returns>
    public void Respawn()
    {
        Backbase();
        _killedList = new List<MobaCorePlayer>();

        if (OnRespawn!=null)
            OnRespawn();
    }

    public Action OnBackbase;

    /// <summary>
    /// 泉水回城
    /// </summary>
    /// <returns></returns>
    public void Backbase()
    {
        ResetHp();
        bCombat = false;
        _bBackbase = false;
        waitToBack = false;
        _consumeTarget = null;
        _delayInVision = 0;
        this._posX = _game._map._fountains[this._side]._posX;
        this._posY = _game._map._fountains[this._side]._posY;
        _move._position = Position;
        _move._nextPosition = Position;
        _move.TargetPosition = Position;


        if (OnRespawn != null)
            OnRespawn();
    }


    public bool waitToBack
    {
        private set;
        get;
    }

    /// <summary>
    /// 保持安全距离TP回城
    /// </summary>
    public void SafeBackbase()
    {
        if (_move.TargetPosition != _game._map._fountains[_side].Position || MobaCoreMap.Distance(Position, _move.TargetPosition) > 2)
        {
            _move.TargetPosition = _game._map._fountains[_side].Position;
            bBackbase = true;
        }
        else
        {
            Backbase();
        }
    }

    /// <summary>
    /// 保护塔设置 
    /// </summary>
    /// <returns></returns>
    public void ProtectTower(MobaCoreTower target,MobaCoreLane targetlane, List<MobaCorePlayer> excutors)
    {
        if(target==null)
        {
            this._protectTower = null;
            this._protectTowerExcutor = null;
            this._bProtectTower = false;
            this._protectLane = MobaCoreLane.None;
        }
        else
        {
            this._protectTower = target;
            this._protectTowerExcutor = excutors;
            this._bProtectTower = true;
            this._protectLane = targetlane;
        }
        
    }

    /// <summary>
    /// 回血
    /// </summary>
    /// <param name="value"></param>
    public float Recover(float value)
    {
        CurrentHp += value;
        if(CurrentHp > _hp)
        {
            CurrentHp = _hp;
        }
        return value;
    }

    /// <summary>
    /// 战棋模式用伤害计算
    /// </summary>
    public float DamageInWarChess(MobaCorePlayer attackActor, float value, EMMobaChampionAbility damageType, bool checkRestrain = false, bool expectDamage = false)
    {
        //实际伤害 = 攻击方技能伤害值 *选手属性系数X2*伤害系数X1*选手等级系数X3*技巧类型克制关系X3*技巧等级X5

        float X1 = 1;
        //伤害系数(物攻.魔攻) = 100 / (100 + 目标物抗*(1-攻击方物穿)) 攻击方物穿<=1
        if (damageType == EMMobaChampionAbility.AD)
        {
            float def = GetRole().GetChampionAbility(EMMobaChampionAbility.DEF);
            float attackActorAdp = attackActor.GetRole().GetChampionAbility(EMMobaChampionAbility.ADP);
            X1 = 100 / (100 + def * (1 - attackActorAdp));
        }
        else
        {
            float res = GetRole().GetChampionAbility(EMMobaChampionAbility.RES);
            float attackActorApp = attackActor.GetRole().GetChampionAbility(EMMobaChampionAbility.APP);
            X1 = 100 / (100 + res * (1 - attackActorApp));
        }

        //选手属性系数X2
        float X2 = 1;
        if (EMMobaWarChessManager.Instance.MobaEvent._type == MobaEventController.EventType.Combat)
        {
            X2 = (1 + attackActor.GetRole().GetPlayerAbility(EMGameAblilityMoba.teamfight) / 100 * 0.3f);
        }
        else
        {
            X2 = (1 + attackActor.GetRole().GetPlayerAbility(EMGameAblilityMoba.solo) / 100 * 0.3f);
        }

        //克制检查X3 0.65F 1.35F
        float X3 = 1;
        if (checkRestrain)
        {
            X3 = _mobaPlayerChampionNew.BeRestrainCoef(attackActor);
        }

        //选手等级系数X4
        float X4 = 1;
        if (null != attackActor._teamMember && null != attackActor._teamMember._role && null != _teamMember && null != _teamMember._role)
        {
            X4 = attackActor._roleLevel - _roleLevel;
            if (X4 > 0)
                X4 = 1 + Mathf.Pow(X4, 1.4f) * 0.025f;
            else
                X4 = 1 - Mathf.Pow(-X4, 1.4f) * 0.025f;
            X4 = Mathf.Clamp(X4, 0.55f, 2);
        }

        //技巧熟练度系数X5 每低一级降低A伤害。A=10%
        float X5 = 1;
        if (attackActor._mobaPlayerChampionNew._skillStarLevel < _mobaPlayerChampionNew._skillStarLevel)
            X5 += (attackActor._mobaPlayerChampionNew._skillStarLevel - _mobaPlayerChampionNew._skillStarLevel) * 0.1f;

        float damage = value * X1 * X2 *X3 * X4* X5;

        if(expectDamage)
        {
            return damage;
        }

        //护盾抵消
        if(null != _role)
        {
            damage = _role.GetDamageWithShield(damage, damageType);
        }

        EMMobaWarChessRole chessRole = GetRole();
        if (chessRole != null && EMMobaWarChessManager.Exists)
        {
            EMMobaWarChessRoleRender roleRender = EMMobaWarChessManager.Instance._render.GetRoleByData(chessRole);
            if (null != roleRender)
            {
                if (damageType == EMMobaChampionAbility.AD)
                {
                    AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_Battle_Hit1, false, 0);
                    EMMobaWarChessEffectManager.Instance.ShowEffect("Hit", Vector3.zero, roleRender._effectPoint);
                }
                else if (damageType == EMMobaChampionAbility.AP)
                {
                    AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_Battle_Hit2, false, 0);
                    EMMobaWarChessEffectManager.Instance.ShowEffect("Hit", Vector3.zero, roleRender._effectPoint);
                }
            }
        }

        _lastAttacker = attackActor;

        Damage(attackActor, damage);

        if (_role.OnDamage != null)
            _role.OnDamage(damage);

        _role.Hurt();

        if (IsDead())
        {
            EMMobaWarChessManager.Instance.RoleDie(_role);
        }

        return damage;
    }

    public float DamageInWarChess(float value, EMMobaChampionAbility damageType)
    {
        //实际伤害 = 伤害值 * 伤害系数,  伤害系数= 100 / (100 + 目标抗*(1-攻击方穿))
        float coef = damageType == EMMobaChampionAbility.AD ? 100 / (100 + GetRole().GetChampionAbility(EMMobaChampionAbility.DEF)) : 100 / (100 + GetRole().GetChampionAbility(EMMobaChampionAbility.RES));

        float damage = value * coef;

        //护盾抵消
        if (null != _role)
        {
            damage = _role.GetDamageWithShield(damage, damageType);
        }

        EMMobaWarChessRole chessRole = GetRole();
        if (chessRole != null && EMMobaWarChessManager.Exists)
        {
            EMMobaWarChessRoleRender roleRender = EMMobaWarChessManager.Instance._render.GetRoleByData(chessRole);
            if (null != roleRender)
            {
                if (damageType == EMMobaChampionAbility.AD)
                    EMMobaWarChessEffectManager.Instance.ShowEffect("Hit", Vector3.zero, roleRender._effectPoint);
                else if (damageType == EMMobaChampionAbility.AP)
                    EMMobaWarChessEffectManager.Instance.ShowEffect("Hit", Vector3.zero, roleRender._effectPoint);

                AudioManager.Instance.PlayAudioEffect(AudioNameEnum.Career_Battle_TowerHit, false, 0);
            }
        }

        Damage(null, damage);

        if (_role.OnDamage != null)
            _role.OnDamage(damage);

        _role.Hurt();

        if (IsDead())
        {
            EMMobaWarChessManager.Instance.RoleDie(_role);
        }

        return damage;
    }

    public override float Damage(MobaCoreActor attackActor, float value)
    {
        if (CurrentHp <= 0)
        {
            return 0;
        }

        //非事件/事件准备中时 不会被击杀
        if(mobaEvent == null || mobaEvent._state != MobaEvent.State.Ready)
        {
            if (value >= CurrentHp)
                value = CurrentHp - 1;
            if (value < 0)
                value = 0;

            //后期非团战时保不低于持最低血线
            if (MobaGame.Exists && null != MobaGame.Instance.EventController && MobaGame.Instance.EventController.InLate)
            {
                if(CurrentHp - value < _hp * MinCombatHP)
                {
                    CurrentHp = _hp * MinCombatHP + value;
                }
            }
        }

        base.Damage(attackActor, value);

        if (CurrentHp <= 0)
        {
            //新的击杀判定方式-人头算给输出最多的 by zjq
            MobaCorePlayer killer = null;
            if (null != attackActor && attackActor is MobaCorePlayer)
                killer = (MobaCorePlayer)attackActor;
            //float mostDamage = float.MinValue;
            //foreach (var attacker in _attacksDamage)
            //{
            //    if (attacker.Value > mostDamage && attacker.Key is MobaCorePlayer)
            //    {
            //        killer = attacker.Key as MobaCorePlayer;
            //        mostDamage = attacker.Value;
            //    }
            //}

            if (null != _game && null != killer)
            {
                killer.KillPlayer(this);
                foreach (var attacker in _attacksDamage)
                {
                    if (attacker.Key is MobaCorePlayer && attacker.Key != killer)
                    {
                        ((MobaCorePlayer)(attacker.Key)).AssitKillPlayer(this);
                    }
                }
                _game._teams[killer._side]._statistics._kills += 1;
            }

            this._playerStatistics.dead++;
        }

        return value;
    }

    /// <summary>
    /// Deprecated.
    /// </summary>
    public float Damage(MobaCorePlayer attackActor, float value, List<MobaCorePlayer> allies)
    {
        //step 1 ,是否有role免伤buff
        //float roleAvoidDamage = _mobaPlayerChampion.GetAvoidDamageBuffAndDeBuffWithChampionRole(this, attackerMates);
        //英雄熟练度
        bool isBeRestraint = false;
        if (ChessMode)
        {
            if (_game._bSkillEffect)
            {
                //熟练度被压制
                if (_mobaPlayerChampionNew._skillStarLevel < attackActor._mobaPlayerChampionNew._skillStarLevel)
                {
                    isBeRestraint = true;
                }
                //被对手克制
                LuaManager.CfgMobaSkillRestrain beRestrain = _mobaPlayerChampionNew.BeRestrain(attackActor);
                if (beRestrain != null)
                {
                    isBeRestraint = true;
                }
            }

            float roleAvoidDamage = 0;
            float lvDamageFactor = 100.0f / (100 + (_mobaPlayerChampionNew.Level - 1) * 4.5f);

            if (true == isBeRestraint)
            {
                roleAvoidDamage = 0f;
            }
            value *= (1 - roleAvoidDamage) * lvDamageFactor;
        }
        else
        {
            if (_game._bSkillEffect)
            {
                //熟练度被压制
                if (_mobaPlayerChampion._skillStarLevel < attackActor._mobaPlayerChampion._skillStarLevel)
                {
                    isBeRestraint = true;
                }
                //被对手克制
                LuaManager.CfgMobaSkillRestrain beRestrain = _mobaPlayerChampion.BeRestrain(attackActor);
                if (beRestrain != null)
                {
                    isBeRestraint = true;
                }
            }

            float roleAvoidDamage = GetChampionProtectBuff(allies);
            float lvDamageFactor = 100.0f / (100 + (_mobaPlayerChampion.Level - 1) * 4.5f);

            if (true == isBeRestraint)
            {
                roleAvoidDamage = 0f;
            }
            value *= (1 - roleAvoidDamage) * lvDamageFactor;
        }
        value = (value > 10f) ? value : 10f; //最低伤害是10
        return Damage(attackActor, value);
    }

    /// <summary>
    /// Deprecated.
    /// </summary>
    public void Attack()
    {
        List<MobaCorePlayer> enemys = _game._map.GetAroundPlayers(this.Position, 0, this._sideD);
        List<MobaCorePlayer> allies = _game._map.GetAroundPlayers(this.Position, 0, this._side);

        MobaCorePlayer damageTarget;
        float finalDamage;
        Attack(enemys, allies, out damageTarget, out finalDamage);
    }

    /// <summary>
    /// Deprecated.
    /// </summary>
    public void Attack(List<MobaCorePlayer> enemys, List<MobaCorePlayer> allies, out MobaCorePlayer damageTarget, out float finalDamage, MobaEventController.EventType combatType = MobaEventController.EventType.None)
    {
        damageTarget = null;
        finalDamage = 0;

        if (enemys.Count <= 0)
        {
            //持续输出tick统计
            _mobaPlayerChampion._continuousDoDamageTickCount = 0;
            return;
        }

        //step 1 ,获得攻击目标（主要受role影响）
        damageTarget = _mobaPlayerChampion.GetDamageTarget(enemys);

        /**deprecated
        //step 2 ,是否有role伤害buff和debuff
        float roleEffect = 0, roleOPTimeEffect = 0,
            roleGoldNeedEffect = 0, cooperateEffect = 0,
            counterEffect = 0, keyLvDamageEffect = 0,
            keyLvAvoidDamageEffect = 0, atkValueEffect = 0, defValueEffect = 0;

        if (_game._bChampionEffect)
        {
            //step 2 ,是否有role伤害buff和debuff
            roleEffect = _mobaPlayerChampion.GetDamageBuffAndDeBuffWithChampionRole(this, enemys, damageTarget);
            //step 3 ,是否有 强势期 伤害buff和debuff
            roleOPTimeEffect = _mobaPlayerChampion.GetDamageBuffWithChampionOPTime();
            //step 4 ,是否有 经济依赖（装备） 伤害buff和debuff
            roleGoldNeedEffect = _mobaPlayerChampion.GetDamageBuffAndDeBuffWithChampionGoldNeed();
            //step 5 ,是否有 英雄配合（搭配和克制） 伤害buff和debuff
            cooperateEffect = _mobaPlayerChampion.GetDamageBuffWithChampionCooperate(allies);
            counterEffect = _mobaPlayerChampion.GetDamageBuffWithChampionCounter(enemys);
            //step 6 ,是否有 英雄 key等级 伤害buff和debuff
            keyLvDamageEffect = _mobaPlayerChampion.GetDamageEffectWithKeyLv();
            keyLvAvoidDamageEffect = _mobaPlayerChampion.GetAvoidDamageEffectWithKeyLv(damageTarget);
            //setp 7 , 生存能力 输出能力 对伤害的buff和debuff
            atkValueEffect = _mobaPlayerChampion.GetDamageEffectWithDesPower();
            defValueEffect = _mobaPlayerChampion.GetAvoidDamageEffectWithDesPower(damageTarget);
        }

        //英雄伤害值
        float heroDamage = GetATK() *
            (1 + roleEffect + roleOPTimeEffect + roleGoldNeedEffect + cooperateEffect + counterEffect
            + keyLvDamageEffect - keyLvAvoidDamageEffect
            + atkValueEffect - defValueEffect) * MobaDataConfig._championDamageEffectWithLevel[GetLevel() - 1];

        float skillDamage = 0;
        float beRestrainAttrbution = 0;
        float restrainTargetAttrbution = 0;

        float beRestrainHeroAttrbution = 0;
        float restrainHeroTargetAttrbution = 0;

        #region SkillEffect
        if (_game._bSkillEffect)
        {
            //熟练度大于对手 ，不被克制
            if (_mobaPlayerChampion._skillStarLevel > damageTarget._mobaPlayerChampion._skillStarLevel)
            {
                ////克制对手
                LuaManager.CfgMobaSkillRestrain restrain = _mobaPlayerChampion.Restrain(damageTarget);
                if (restrain != null)
                {
                    foreach (var e in restrain.restrainEffects)
                    {
                        restrainTargetAttrbution += e.GetRestrainAttrbution();
                        restrainHeroTargetAttrbution += e.GetHeroAttrbution();
                    }
                }
                skillDamage = GetATK() * _mobaPlayerChampion.GetSkillDamage();
            }
            else if (_mobaPlayerChampion._skillStarLevel == damageTarget._mobaPlayerChampion._skillStarLevel)
            {
                ////克制对手
                LuaManager.CfgMobaSkillRestrain restrain = _mobaPlayerChampion.Restrain(damageTarget);
                if (restrain != null)
                {
                    foreach (var e in restrain.restrainEffects)
                    {
                        restrainTargetAttrbution += e.GetRestrainAttrbution();
                        restrainHeroTargetAttrbution += e.GetHeroAttrbution();
                    }
                }

                skillDamage = GetATK() * _mobaPlayerChampion.GetSkillDamage();


                //被对手克制
                LuaManager.CfgMobaSkillRestrain beRestrain = _mobaPlayerChampion.BeRestrain(damageTarget);
                if (beRestrain != null)
                {
                    foreach (var e in beRestrain.restrainEffects)
                    {
                        beRestrainAttrbution += e.GetRestrainAttrbution();
                        beRestrainHeroAttrbution += e.GetHeroAttrbution();
                    }
                    skillDamage = 0;
                }

            }
            else //熟练度小于对手 ，则技巧无效
            {
                //被对手克制
                LuaManager.CfgMobaSkillRestrain beRestrain = _mobaPlayerChampion.BeRestrain(damageTarget);
                if (beRestrain != null)
                {
                    foreach (var e in beRestrain.restrainEffects)
                    {
                        beRestrainAttrbution += e.GetRestrainAttrbution();
                        beRestrainHeroAttrbution += e.GetHeroAttrbution();
                    }
                    skillDamage = 0;
                }
            }
        }
        #endregion

        heroDamage *= (1 + beRestrainHeroAttrbution);
        heroDamage += skillDamage;

        float offenseFactor = 0, towerFactor = 0, teamFightFactor = 0;
        if (_game._bPlayerAttrbutionEffect)
        {
            #region Attack Factor
            //实际系数
            offenseFactor = (this.GetPlayerAttribute(EMGameAblilityMoba.offensemoba) * (1 + beRestrainAttrbution) - damageTarget.GetPlayerAttribute(EMGameAblilityMoba.laneresistmoba) * (1 + restrainTargetAttrbution)) * 0.04f;
            //伤害系数
            offenseFactor = Mathf.Clamp(offenseFactor, -0.99f, 99f);
            #endregion

            #region Tower Attack Add
            towerFactor = 0;
            if (true == _game._map.IsUnderTower(_side, _posX, _posY))
            {
                //守塔
                towerFactor = (this.GetPlayerAttribute(EMGameAblilityMoba.towerdefencemoba) * (1 + beRestrainAttrbution) - damageTarget.GetPlayerAttribute(EMGameAblilityMoba.towerpushingmoba) * (1 + restrainTargetAttrbution)) * 0.1f;
                towerFactor = Mathf.Clamp(towerFactor, 0, towerFactor);
            }
            else if (true == _game._map.IsUnderTower(damageTarget._side, _posX, _posY))
            {
                //推塔
                towerFactor = (this.GetPlayerAttribute(EMGameAblilityMoba.towerpushingmoba) * (1 + beRestrainAttrbution) - damageTarget.GetPlayerAttribute(EMGameAblilityMoba.towerdefencemoba) * (1 + restrainTargetAttrbution)) * 0.1f;
                towerFactor = Mathf.Clamp(towerFactor, 0, towerFactor);
            }
            #endregion

            #region teamfight Damage Add
            //多人战斗，团战 的伤害加成
            teamFightFactor = 0f;
            if (1 < allies.Count && 1 < enemys.Count)
            {
                teamFightFactor = (this.GetPlayerAttribute(EMGameAblilityMoba.teamfightmoba) * (1 + beRestrainAttrbution) - damageTarget.GetPlayerAttribute(EMGameAblilityMoba.teamfightmoba) * (1 + restrainTargetAttrbution)) * 0.1f;
            }
            teamFightFactor = Mathf.Clamp(teamFightFactor, 0, teamFightFactor);
            #endregion
        }


        //属性伤害值
        float attrbutionDamage = GetATK() * (offenseFactor + towerFactor + teamFightFactor);

        finalDamage = heroDamage + attrbutionDamage; **/

        //step 2 统计buff:英雄熟练度、英雄技巧、选手属性、英雄角色、经济加成、其它
        #region Buff

        float damageFactor = 1;

        //选手属性
        damageFactor += GetPlayerAttributeBuff(allies, enemys, combatType);

        //英雄角色 
        damageFactor += GetChampionDamageBuff(damageTarget, _mobaPlayerChampion._continuousDoDamageTickCount + 1);

        //经济加成
        //装备需求
        damageFactor += GetEconomicBuff();

        //强势期
        damageFactor += GetChampionStrongPeriodBuff();

        //其他
        damageFactor += GetChampionCoordinationBuff(allies, enemys); //英雄搭配

        float championRestraint = 1;
        //英雄熟练度
        if (_game._bSkillEffect)
        {
            //熟练度被压制
            if (_mobaPlayerChampion._skillStarLevel < damageTarget._mobaPlayerChampion._skillStarLevel)
            {
                championRestraint += GetChampionSkillLevelBuff(damageTarget);
            }
            //被对手克制
            LuaManager.CfgMobaSkillRestrain beRestrain = _mobaPlayerChampion.BeRestrain(damageTarget);
            if (beRestrain != null)
            {
                championRestraint += GetChampionSkillRestraintBuff(damageTarget);
            }
        }

        #endregion Buff

        //输出伤害=英雄最终ATK *（系数A+选手属性加成+强势期加成+经济需求加成+英雄克制加成+英雄搭配加成+英雄角色加成+特定等级加成）*（1-英雄熟练度和技巧克制）*random（0.9，1.1）
        finalDamage = GetATK() * ((combatType == MobaEventController.EventType.Gank ? MobaDataConfig._gankDamageCoef : MobaDataConfig._attackDamageCoef) + damageFactor) * championRestraint * Utility.Random(_game._random, 0.9f, 1.1f);

        if (finalDamage < 10)
            finalDamage = 10;

        //伤害
        damageTarget.Damage(this, finalDamage, allies);

        //持续输出tick统计
        _mobaPlayerChampion._continuousDoDamageTickCount += 1;
    }

    public void Combat(Vector2 targetPos,MobaCoreGame.TeamFightEvent fightEvent)
    {
        this.bCombat = true;
        this._combatPosition = targetPos;
        this._combatEvent = fightEvent;
        this._move._bMove = false;
    }

    public bool Consume()
    {
        List<MobaCorePlayer> enemys = _game._map.GetAroundPlayers(this.Position, 1, this._sideD);
        List<MobaCorePlayer> allies = _game._map.GetAroundPlayers(this.Position, 1, this._side);

        if (enemys.Count <= 0)
            return false;

        //step 1 ,获得攻击目标（主要受role影响）
        _consumeTarget = ChessMode ? _mobaPlayerChampionNew.GetDamageTarget(enemys) : _mobaPlayerChampion.GetDamageTarget(enemys);

        if (_consumeTarget.mobaEvent != null)
            return false;

        float damage = 0;
        float skillDamage = 0;
        float beRestrainAttrbution = 0;
        float restrainTargetAttrbution = 0;

        float beRestrainHeroAttrbution = 0;
        float restrainHeroTargetAttrbution = 0;

        #region SkillEffect
        if (_game._bSkillEffect)
        {
            if (ChessMode)
            {
                //熟练度大于对手 ，不被克制
                if (_mobaPlayerChampionNew._skillStarLevel > _consumeTarget._mobaPlayerChampionNew._skillStarLevel)
                {
                    ////克制对手
                    LuaManager.CfgMobaSkillRestrain restrain = _mobaPlayerChampionNew.Restrain(_consumeTarget);
                    if (restrain != null)
                    {
                        foreach (var e in restrain.restrainEffects)
                        {
                            restrainTargetAttrbution += e.GetRestrainAttrbution();
                            restrainHeroTargetAttrbution += e.GetHeroAttrbution();
                        }
                    }
                    skillDamage = GetATK() * MobaDataConfig._consumeDamageCoef * _mobaPlayerChampionNew.GetSkillDamage();
                }
                else if (_mobaPlayerChampionNew._skillStarLevel == _consumeTarget._mobaPlayerChampionNew._skillStarLevel)
                {
                    ////克制对手
                    LuaManager.CfgMobaSkillRestrain restrain = _mobaPlayerChampionNew.Restrain(_consumeTarget);
                    if (restrain != null)
                    {
                        foreach (var e in restrain.restrainEffects)
                        {
                            restrainTargetAttrbution += e.GetRestrainAttrbution();
                            restrainHeroTargetAttrbution += e.GetHeroAttrbution();
                        }
                    }

                    skillDamage = GetATK() * MobaDataConfig._consumeDamageCoef * _mobaPlayerChampionNew.GetSkillDamage();


                    //被对手克制
                    LuaManager.CfgMobaSkillRestrain beRestrain = _mobaPlayerChampionNew.BeRestrain(_consumeTarget);
                    if (beRestrain != null)
                    {
                        foreach (var e in beRestrain.restrainEffects)
                        {
                            beRestrainAttrbution += e.GetRestrainAttrbution();
                            beRestrainHeroAttrbution += e.GetHeroAttrbution();
                        }
                        skillDamage = 0;
                    }

                }
                else //熟练度小于对手 ，则技巧无效
                {
                    //被对手克制
                    LuaManager.CfgMobaSkillRestrain beRestrain = _mobaPlayerChampionNew.BeRestrain(_consumeTarget);
                    if (beRestrain != null)
                    {
                        foreach (var e in beRestrain.restrainEffects)
                        {
                            beRestrainAttrbution += e.GetRestrainAttrbution();
                            beRestrainHeroAttrbution += e.GetHeroAttrbution();
                        }
                        skillDamage = 0;
                    }
                }
            }
            else
            {
                //熟练度大于对手 ，不被克制
                if (_mobaPlayerChampion._skillStarLevel > _consumeTarget._mobaPlayerChampion._skillStarLevel)
                {
                    ////克制对手
                    LuaManager.CfgMobaSkillRestrain restrain = _mobaPlayerChampion.Restrain(_consumeTarget);
                    if (restrain != null)
                    {
                        foreach (var e in restrain.restrainEffects)
                        {
                            restrainTargetAttrbution += e.GetRestrainAttrbution();
                            restrainHeroTargetAttrbution += e.GetHeroAttrbution();
                        }
                    }
                    skillDamage = GetATK() * MobaDataConfig._consumeDamageCoef * _mobaPlayerChampion.GetSkillDamage();
                }
                else if (_mobaPlayerChampion._skillStarLevel == _consumeTarget._mobaPlayerChampion._skillStarLevel)
                {
                    ////克制对手
                    LuaManager.CfgMobaSkillRestrain restrain = _mobaPlayerChampion.Restrain(_consumeTarget);
                    if (restrain != null)
                    {
                        foreach (var e in restrain.restrainEffects)
                        {
                            restrainTargetAttrbution += e.GetRestrainAttrbution();
                            restrainHeroTargetAttrbution += e.GetHeroAttrbution();
                        }
                    }

                    skillDamage = GetATK() * MobaDataConfig._consumeDamageCoef * _mobaPlayerChampion.GetSkillDamage();


                    //被对手克制
                    LuaManager.CfgMobaSkillRestrain beRestrain = _mobaPlayerChampion.BeRestrain(_consumeTarget);
                    if (beRestrain != null)
                    {
                        foreach (var e in beRestrain.restrainEffects)
                        {
                            beRestrainAttrbution += e.GetRestrainAttrbution();
                            beRestrainHeroAttrbution += e.GetHeroAttrbution();
                        }
                        skillDamage = 0;
                    }

                }
                else //熟练度小于对手 ，则技巧无效
                {
                    //被对手克制
                    LuaManager.CfgMobaSkillRestrain beRestrain = _mobaPlayerChampion.BeRestrain(_consumeTarget);
                    if (beRestrain != null)
                    {
                        foreach (var e in beRestrain.restrainEffects)
                        {
                            beRestrainAttrbution += e.GetRestrainAttrbution();
                            beRestrainHeroAttrbution += e.GetHeroAttrbution();
                        }
                        skillDamage = 0;
                    }
                }
            }
        }
        #endregion

        //消耗伤害=英雄最终ATK*系数A*消耗buff*1-英雄熟练度和技巧克制）*Random(0.9, 1.1)
        damage = GetATK() * MobaDataConfig._consumeDamageCoef * MobaDataConfig._consumDamagePeriodCoef[MobaGame.Instance.EventController.PeriodIndex] * (1 + beRestrainHeroAttrbution) * Utility.Random(_game._random, 0.9f, 1.1f) + skillDamage;

        float costDamage = _consumeTarget.Damage(this, damage, allies);

        if (_consumeTarget.IsDead() || _consumeTarget.Position != this.Position)
            _consumeTarget = null;

        if(costDamage > 0)
            return true;
        else
            return false;
    }

    public void AttackTower(MobaCoreTower tower, float atkFactor = 1)
    {
        float atk = GetATK() * MobaDataConfig._championDamageEffectWithLevel[GetLevel() - 1] * _combatBuff * atkFactor;
        tower.Damage(this, atk);
    }

    public void AttackCreepWave(MobaCoreCreepWave creepWave,float atkFactor)
    {
        float factor = MobaDataConfig._championCreepDamageEffectWithLevel[this.GetLevel()-1] * _combatBuff * MobaGame.Instance.EventController.GetPlayerEarlyLateCreepAttackBuff(this);
        float atk = GetATK() * factor * atkFactor;

        if (ChessMode) atk *= (1 + _mobaPlayerChampionNew.BonusCreepDamage);

        creepWave.Damage(this, atk);
    }

    public Action<MobaCorePlayer, MobaCorePlayer> OnKillPlayer;

    public void KillPlayer(MobaCorePlayer killedPlayer)
    {
        //this.AddExprience(800);
        //float finalGold = MobaDataConfig._goldHaveKill;
        //this.AddGoldHave(finalGold);

        this._playerStatistics.kill++;

        //加血
        //CurrentHp *= (1 + 0.05f);
        //if (CurrentHp >= MaxHp())
        //    CurrentHp = MaxHp();

        _killedList.Add(killedPlayer);
        if (_game._tickCount > _multiKillTime + 10)
        {
            _multiKilledList = new List<MobaCorePlayer>();
        }
        _multiKillTime = _game._tickCount;
        _multiKilledList.Add(this);

        if (OnKillPlayer != null)
            OnKillPlayer(this, killedPlayer);

    }

    public void AssitKillPlayer(MobaCorePlayer killedPlayer)
    {
        //this.AddExprience(400);
        //float finalGold = MobaDataConfig._goldHaveAssist;
        //this.AddGoldHave(finalGold);

        this._playerStatistics.assist++;

        //加血
        //CurrentHp *= (1 + 0.02f);
        //if (CurrentHp >= MaxHp())
        //    CurrentHp = MaxHp();
    }

    #endregion

    #region Level HP ATK DPS

    public void AddExprienceCreep(float value,float singleCreepExp)
    {
        float lostCreep = 0;

        #region SkillEffect
        if (_game._bSkillEffect)
        {
            if (ChessMode)
            {
                //无熟练度效果
            }
            else
            {
                List<MobaCorePlayer> enemys = _game._map.GetAroundPlayers(this.Position, 1, this._sideD);
                foreach (var target in enemys)
                {
                    //熟练度大于对手 ，不被克制
                    if (_mobaPlayerChampion._skillStarLevel > target._mobaPlayerChampion._skillStarLevel)
                    {

                    }
                    else if (_mobaPlayerChampion._skillStarLevel == target._mobaPlayerChampion._skillStarLevel)
                    {
                        //被对手克制
                        LuaManager.CfgMobaSkillRestrain beRestrain = _mobaPlayerChampion.BeRestrain(target);
                        if (beRestrain != null)
                        {
                            foreach (var e in target._mobaPlayerChampion.SkillEffects)
                            {
                                lostCreep += e.GetLostCreepExpMoney(_game._random);
                                lostCreep += e.GetLostCreepExp(_game._random);
                            }

                        }

                    }
                    else //熟练度小于对手 ，则技巧无效
                    {
                        //被对手克制
                        LuaManager.CfgMobaSkillRestrain beRestrain = _mobaPlayerChampion.BeRestrain(target);
                        if (beRestrain != null)
                        {
                            foreach (var e in target._mobaPlayerChampion.SkillEffects)
                            {
                                lostCreep += e.GetLostCreepExpMoney(_game._random);
                                lostCreep += e.GetLostCreepExp(_game._random);
                            }
                        }
                    }
                }
            }
        }
        #endregion

        float coef = 1;
        switch(MobaGame.Instance.EventController.period)
        {
            case MobaEventController.Period.Early:
                coef = MobaDataConfig._creepExpCoef[0];
                break;
            case MobaEventController.Period.Middle:
                coef = MobaDataConfig._creepExpCoef[1];
                break;
            default:
                coef = MobaDataConfig._creepExpCoef[2];
                break;
        }

        AddExprience((value - singleCreepExp* lostCreep) * coef);
    }

    public void AddExprience(float value)
    {
        if (ChessMode)
        {
            _mobaPlayerChampionNew.Experience += value;

            if (CurrentHp < 0)
                return;

            if (_mobaPlayerChampionNew.Level < 18)
            {
                for (int i = 0; i < MobaDataConfig._levelUpExperience.Length; i++)
                {
                    float exp = MobaDataConfig._levelUpExperience[i];

                    if (_mobaPlayerChampionNew.Experience > exp && _mobaPlayerChampionNew.Level < i + 1)
                    {
                        LevelUp(i + 1);
                    }
                }
            }
        }
        else
        {
            _mobaPlayerChampion.Experience += value;

            if (CurrentHp < 0)
                return;

            if (_mobaPlayerChampion.Level < 18)
            {
                for (int i = 0; i < MobaDataConfig._levelUpExperience.Length; i++)
                {
                    float exp = MobaDataConfig._levelUpExperience[i];

                    if (_mobaPlayerChampion.Experience > exp && _mobaPlayerChampion.Level < i + 1)
                    {
                        LevelUp(i + 1);
                    }
                }
            }
        }
    }

    public void AddGoldHaveCreep(List<MobaCoreCreep> creeps)
    {
        float lostCreep = 0;

        #region SkillEffect
        if (_game._bSkillEffect)
        {
            List<MobaCorePlayer> enemys = _game._map.GetAroundPlayers(this.Position, 1, this._sideD);

            if (ChessMode)
            {
                //无熟练度效果
            }
            else
            {
                foreach (var target in enemys)
                {
                    //熟练度大于对手 ，不被克制
                    if (_mobaPlayerChampion._skillStarLevel > target._mobaPlayerChampion._skillStarLevel)
                    {

                    }
                    else if (_mobaPlayerChampion._skillStarLevel == target._mobaPlayerChampion._skillStarLevel)
                    {
                        //被对手克制
                        LuaManager.CfgMobaSkillRestrain beRestrain = _mobaPlayerChampion.BeRestrain(target);
                        if (beRestrain != null)
                        {
                            foreach (var e in target._mobaPlayerChampion.SkillEffects)
                            {
                                lostCreep += e.GetLostCreepExpMoney(_game._random);
                                lostCreep += e.GetLostCreepMoney(_game._random);
                            }

                        }

                    }
                    else //熟练度小于对手 ，则技巧无效
                    {
                        //被对手克制
                        LuaManager.CfgMobaSkillRestrain beRestrain = _mobaPlayerChampion.BeRestrain(target);
                        if (beRestrain != null)
                        {
                            foreach (var e in target._mobaPlayerChampion.SkillEffects)
                            {
                                lostCreep += e.GetLostCreepExpMoney(_game._random);
                                lostCreep += e.GetLostCreepMoney(_game._random);
                            }
                        }
                    }
                }

                if ((int)lostCreep > creeps.Count)
                {
                    lostCreep = creeps.Count;
                }
            }
        }
        #endregion

        this._playerStatistics.killCreep += creeps.Count -(int)lostCreep;

        for (int i = 0; i < creeps.Count - (int)lostCreep; i++)
        {
            //补兵增加的钱享受farm加成
            AddGoldHave(creeps[i]._glod * (1 + GetFarmAdd(_game._map.GetAroundPlayers(this.Position, 1, this._side))) * (1 + (ChessMode ? _mobaPlayerChampionNew.BonusCreepMoney : 0)));
        }
    }

    public void AddGoldHave(float addGold)
    {
        if(ChessMode)
        {
            _mobaPlayerChampionNew.GoldHave += addGold;
        }
        else
            _mobaPlayerChampion.GoldHave += addGold;
    }

    public Action OnLevelUp;

    void LevelUp(int level)
    {
        if (ChessMode)
            _mobaPlayerChampionNew.Level = level;
        else
            _mobaPlayerChampion.Level = level;

        //recover hp
        float hp = GetBaseHP() + GetMoneyHp() + GetMonsterHp();
        CurrentHp *= hp / MaxHp();
        _hp = hp;

        if (OnLevelUp != null)
            OnLevelUp();
    }

    public int GetLevel()
    {
        return ChessMode ? _mobaPlayerChampionNew.Level : _mobaPlayerChampion.Level;
    }

    public float GetBaseHP()
    {
        //等级基础效果
        float hp = 0;
        if(ChessMode)
            hp = _mobaPlayerChampionNew.GetBaseAbility(EMMobaChampionAbility.HP);
        else
            hp = _mobaPlayerChampion._champion.initHP + (GetLevel() - 1) * _mobaPlayerChampion._champion.addHPLevel;
        return hp;
    }

    public float GetMoneyHp()
    {
        //个人经济和英雄生存能力带来的影响
        float hp = ChessMode ? _mobaPlayerChampionNew.GetGoldHaveEffectHP() : _mobaPlayerChampion.GetGoldHaveEffectHP();
        return hp;
    }

    public float GetMonsterHp()
    {
        float hp = GetBaseHP() + GetMoneyHp();
        float hpAdd = 0;
        foreach (var buffers in _monsterBuffer)
        {
            foreach (var buffer in buffers.Value)
            {
                if (buffer._bufferTime > 0)
                {
                    hpAdd += buffer._bufferaddHPLevel;
                }
            }
        }

        float hpBuffer = hp * hpAdd;
        return hpBuffer;
    }

    public override void ResetHp()
    {
        _hp = GetBaseHP() + GetMoneyHp() + GetMonsterHp();
        waitToBack = false;
        base.ResetHp();
    }

    public float GetBaseATK()
    {
        //等级基础效果
        float atk = 0;
        if (ChessMode)
            atk = _mobaPlayerChampionNew.GetSimATK();
        else
            atk = _mobaPlayerChampion._champion.initATK + (GetLevel() - 1) * _mobaPlayerChampion._champion.addATKLevel;
        return atk;
    }

    public float GetMoneyATK()
    {
        //个人经济和英雄输出能力带来的影响
        float atk = ChessMode ? _mobaPlayerChampionNew.GetGoldHaveEffectATK() : _mobaPlayerChampion.GetGoldHaveEffectATK();
        return atk;
    }

    public float GetMonsterBuffer()
    {
        float atk = GetBaseATK() + GetMoneyATK();
        float atkAdd = 0;
        foreach (var buffers in _monsterBuffer)
        {
            foreach (var buffer in buffers.Value)
            {
                if (buffer._bufferTime > 0)
                {
                    atkAdd += buffer._bufferAddAtk;
                }
            }
        }

        float atkBuffer = atk * atkAdd;
        return atkBuffer;
    }

    public override float GetATK()
    {
        float atk = GetBaseATK() + GetMoneyATK() + GetMonsterBuffer();
        return atk;
    }

    #endregion

    #region Utlity

    /// <summary>
    /// 是否在水晶
    /// </summary>
    /// <returns></returns>
    public bool IsAtNexus()
    {
        return (_posX == 2 && _posY == 2) || (_posX == 15 && _posY == 15);
    }

    /// <summary>
    /// 是否需要等待一下盟友
    /// </summary>
    /// <returns></returns>
    public bool NeedWaitAllies(List<MobaCorePlayer> excutors, Vector2 targetPos)
    {
        if (excutors.Count <= 1)
            return true;

        //执行队列中行动者 最大和最小距离
        int maxDis = int.MinValue;
        int minDis = int.MaxValue;
        foreach (var p in excutors)
        {
            Vector2 pos = p.Position;
            if (p.IsDead())
            {
                //pos = _game._map._fountains[this._side].Position;
                continue;
            }

            int d = MobaCoreMap.Distance(pos, targetPos);
            if (d > maxDis)
                maxDis = d;
            if (d < minDis)
                minDis = d;
        }

        int dis = MobaCoreMap.Distance(this.Position, targetPos);

        //only the minDis can't move or dis > 3
        if (dis > minDis || dis > 3)
        {
            return true;
        }

        //if same distance, move together
        if (minDis == maxDis)
        {
            return true;
        }

        return false;
    }


    /// <summary>
    /// AI的Action有先后顺序，每个更新中，会计算选手“判断”，判断 * Random(0.9, 1.1) ,根据结果排序，数值高的先执行Action
    /// </summary>
    /// <returns></returns>
    public float GetAgility()
    {
        return this.GetPlayerAttribute(EMGameAblilityMoba.judgement) * _game.Random(0.9f, 1.1f);
    }

    /// <summary>
    /// 选手的属性值
    /// </summary>
    /// <returns></returns>
    public float GetPlayerAttribute(EMGameAblilityMoba attributeType)
    {
        float value = _playerAttributes[(int)attributeType - 1];

        if (_stressLimit == 0) _stressLimit = 100;

        //压力会影响选手能力 0-25 100%  25-50 90% 50-75 75% 75-100 60% 100 45%
        if (_stress / _stressLimit >= 1)
            value *= 0.45f;
        else if (_stress / _stressLimit >= 0.75)
            value *= 0.6f;
        else if (_stress / _stressLimit >= 0.50)
            value *= 0.75f;
        else if (_stress / _stressLimit >= 0.25)
            value *= 0.9f;

        return value;
    }


    public string GetPlayerNameWithPosition()
    {
        return _teamMember._data.nickName + "(" + _playerPositionStr + ")";
    }

    public string GetPlayerName()
    {
        return _teamMember._data.nickName;
    }

    public bool IsTeamFight()
    {
        //List<MobaCorePlayer> mates = new List<MobaCorePlayer>();
        //foreach (var p in _game._teams[_side]._players)
        //{
        //    if (p.Position == this.Position && p.bCombat && p.CurrentHp > 0)
        //    {
        //        mates.Add(p);
        //    }
        //}

        //List<MobaCorePlayer> enemys = new List<MobaCorePlayer>();
        //foreach (var p in _game._teams[_sideD]._players)
        //{
        //    if (p.Position == this.Position && p.bCombat && p.CurrentHp > 0)
        //    {
        //        enemys.Add(p);
        //    }
        //}

        //if (enemys.Count > 1 && mates.Count > 1)
        //    return true;
        return false;
    }

    public bool IsConsume()
    {
       if(_consumeTarget!=null && ( _consumeTarget.IsDead() || MobaCoreMap.Distance(this.Position, this._consumeTarget.Position)>1))
            this._consumeTarget = null;

        if (!this.bCombat && this._consumeTarget != null)
            return true;

        return false;
    }

    public bool IsAttackTower()
    {
        MobaCoreTower tower = _game._map.GetTower(this._posX, this._posY);
        if (tower != null && tower._side == this._sideD && !tower.IsDead())
            return true;

        return false;
    }

    public bool IsDefenseTower()
    {
        MobaCoreTower tower = _game._map.GetTower(this._posX, this._posY);
        if (tower != null && tower._side == _side && !tower.IsDead())
            return true;

        return false;
    }

    public bool CanTeleportBase()
    {
        //int allisCount = this._game._map.GetAroundPlayers(Position, 1, this._side).Count;
        //int enemyCount = this._game._map.GetAroundPlayers(Position, 1, this._sideD).Count;
        //if (enemyCount > 0 && allisCount > 1)
        //{
        //    return false;
        //}

        if (!this.bCombat && this.CurrentHp > 0)
        {
            return true;
        }
        return false;
    }

    #endregion

    #region Buff(Farm)

    public float GetFarmAdd(List<MobaCorePlayer> nearbyTeammates)
    {
        //Farm加成 = -（100 - farm属性）/ A * 100%， A = 135， Farm加成取值[-75%, 0%]
        float farm = GetPlayerAttribute(EMGameAblilityMoba.farm) + GetTeammateAttributeBuff(nearbyTeammates)[EMGameAblilityMoba.farm];
        return -1 * (100 - farm) / 135;
    }

    #endregion

    #region Buff(Damage/系数)

    /// <summary>
    /// 英雄熟练度压制buff
    /// </summary>
    /// <param name="target"></param>
    /// <returns></returns>
    public float GetChampionSkillLevelBuff(MobaCorePlayer target)
    {
        if(_mobaPlayerChampion._skillStarLevel < target._mobaPlayerChampion._skillStarLevel)
        {
            LuaManager.CfgMobaSkillRestrain Restrain = _mobaPlayerChampion.BeRestrain(target);
            if (null != Restrain)
            {
                foreach (var effect in Restrain.restrainEffects)
                {
                    if (effect.effect == EMMobaSkillEffect.HeroAttributeAdd)
                        return effect.GetHeroAttrbution();
                }
            }
        }

        return 0;
    }

    /// <summary>
    /// 英雄技巧克制buff
    /// </summary>
    /// <param name="target"></param>
    /// <returns></returns>
    public float GetChampionSkillRestraintBuff(MobaCorePlayer target)
    {
        if (_mobaPlayerChampion._skillStarLevel == target._mobaPlayerChampion._skillStarLevel)
        {
            LuaManager.CfgMobaSkillRestrain Restrain = _mobaPlayerChampion.BeRestrain(target);
            if (null != Restrain)
            {
                foreach (var effect in Restrain.restrainEffects)
                {
                    if (effect.effect == EMMobaSkillEffect.HeroAttributeAdd)
                        return effect.GetHeroAttrbution();
                }
            }
        }

        return 0;
    }

    /// <summary>
    /// 获取队友属性buff
    /// </summary>
    /// <param name="teammates"></param>
    /// <returns></returns>
    public Dictionary<EMGameAblilityMoba, float> GetTeammateAttributeBuff(List<MobaCorePlayer> teammates)
    {
        Dictionary<EMGameAblilityMoba, float> buff = new Dictionary<EMGameAblilityMoba, float>();
        buff.Add(EMGameAblilityMoba.solo, 0);
        buff.Add(EMGameAblilityMoba.teamfight, 0);
        buff.Add(EMGameAblilityMoba.farm, 0);
        buff.Add(EMGameAblilityMoba.consciousness, 0);
        buff.Add(EMGameAblilityMoba.judgement, 0);

        switch (_playerPosition)
        {
            //ADC的其它属性加成 = SUP的其它属性 * SUP的判断 / 100 / A
            case MobaPlayerPosition.adc:
                
                foreach (var member in teammates)
                {
                    if (!member.IsDead())
                    {
                        if (member._playerPosition == MobaPlayerPosition.support)
                        {
                            buff[EMGameAblilityMoba.solo] += member.GetPlayerAttribute(EMGameAblilityMoba.solo) * member.GetPlayerAttribute(EMGameAblilityMoba.judgement) / 100 / 4;
                            buff[EMGameAblilityMoba.teamfight] += member.GetPlayerAttribute(EMGameAblilityMoba.teamfight) * member.GetPlayerAttribute(EMGameAblilityMoba.judgement) / 100 / 4;
                            buff[EMGameAblilityMoba.farm] += member.GetPlayerAttribute(EMGameAblilityMoba.farm) * member.GetPlayerAttribute(EMGameAblilityMoba.judgement) / 100 / 4;
                            buff[EMGameAblilityMoba.consciousness] += member.GetPlayerAttribute(EMGameAblilityMoba.consciousness) * member.GetPlayerAttribute(EMGameAblilityMoba.judgement) / 100 / 4;
                            break;
                        }
                    }
                }
                
                break;

            //SUP减对应的属性(转移给ADC)
            case MobaPlayerPosition.support:

                foreach (var member in teammates)
                {
                    if (!member.IsDead())
                    {
                        if (member._playerPosition == MobaPlayerPosition.adc)
                        {
                            buff[EMGameAblilityMoba.solo] += -GetPlayerAttribute(EMGameAblilityMoba.solo) * GetPlayerAttribute(EMGameAblilityMoba.judgement) / 100 / 4;
                            buff[EMGameAblilityMoba.teamfight] += -GetPlayerAttribute(EMGameAblilityMoba.teamfight) * GetPlayerAttribute(EMGameAblilityMoba.judgement) / 100 / 4;
                            buff[EMGameAblilityMoba.farm] += -GetPlayerAttribute(EMGameAblilityMoba.farm) * GetPlayerAttribute(EMGameAblilityMoba.judgement) / 100 / 4;
                            buff[EMGameAblilityMoba.consciousness] += -GetPlayerAttribute(EMGameAblilityMoba.consciousness) * GetPlayerAttribute(EMGameAblilityMoba.judgement) / 100 / 4;
                            break;
                        }
                    }
                }

                break;
        }
        return buff;
    }

    /// <summary>
    /// 选手属性buff
    /// </summary>
    /// <returns></returns>
    public float GetPlayerAttributeBuff(List<MobaCorePlayer> selfPlayers, List<MobaCorePlayer> opPlayers, MobaEventController.EventType combatType)
    {
        if(combatType == MobaEventController.EventType.Gank)
        {
            //	gank加成 = 意识属性 / A / 100 * 100 %， A = 0.4， 单杀加成取值[0, 250 %]
            return (GetPlayerAttribute(EMGameAblilityMoba.consciousness) + GetTeammateAttributeBuff(selfPlayers)[EMGameAblilityMoba.consciousness]) / 0.4f / 100;
        }

        if(combatType == MobaEventController.EventType.Kill) //单杀属性加成
        {
            //	单杀加成 =单杀属性/ A / 100 * 100%， A = 0.4， 单杀加成取值[0, 250%]
            return (GetPlayerAttribute(EMGameAblilityMoba.solo) + GetTeammateAttributeBuff(selfPlayers)[EMGameAblilityMoba.solo]) / 0.4f / 100;
        }

        if (combatType == MobaEventController.EventType.Combat) //团战属性加成
        {
            //	团战加成 =团战属性/ A / 100 * 100%， A = 0.4， 团战加成取值[0, 250%]
            return (GetPlayerAttribute(EMGameAblilityMoba.teamfight) + GetTeammateAttributeBuff(selfPlayers)[EMGameAblilityMoba.teamfight]) / 0.4f / 100;
        }

        return 0;
    }

    /// <summary>
    /// 受英雄角色影响的伤害buff
    /// </summary>
    /// <param name="selfPlayers"></param>
    /// <param name="opPlayers"></param>
    /// <returns></returns>
    public float GetChampionDamageBuff(MobaCorePlayer target, int tickCount)
    {
        float value = 0;

        //自身buff
        foreach (var bs in _mobaPlayerChampion.buffs)
        {
            foreach (var buff in bs)
            {
                switch (buff.buff)
                {
                    case EMCombatBuffType.AddDamage:
                        value += buff.values[0];
                        break;
                    case EMCombatBuffType.AddDamageByTick:
                        value += buff.values[0] * (tickCount - 1); //从开战后第2Tick开始加
                        if (value > 0.5f)                          //上限50%
                            value = 0.5f;
                        break;
                    case EMCombatBuffType.AddDamageToPosition:
                        if (buff.TargetCheck(new List<MobaCorePlayer>() { target }))
                        {
                            value += buff.values[0];
                        }
                        break;
                    case EMCombatBuffType.OddEvenDamage:
                        value += tickCount % 2 == 1 ? buff.values[0] : buff.values[1];
                        break;
                }
            }
        }

        //option buff
        if(null != optionBuffs)
        {
            foreach (var ob in optionBuffs)
            {
                MobaCombatBuff buff = ob.buff;
                switch (buff.buff)
                {
                    case EMCombatBuffType.AddDamage:
                        value += buff.values[0];
                        break;
                    case EMCombatBuffType.AddDamageByTick:
                        value += buff.values[0] * (tickCount - 1); //从开战后第2Tick开始加
                        if (value > 0.5f)                          //上限50%
                            value = 0.5f;
                        break;
                    case EMCombatBuffType.AddDamageToPosition:
                        if (buff.TargetCheck(new List<MobaCorePlayer>() { target }))
                        {
                            value += buff.values[0];
                        }
                        break;
                    case EMCombatBuffType.OddEvenDamage:
                        value += tickCount % 2 == 1 ? buff.values[0] : buff.values[1];
                        break;
                }
            }
        }

        return value;
    }

    /// <summary>
    /// 经济加成
    /// </summary>
    /// <returns></returns>
    public float GetEconomicBuff()
    {
        return _mobaPlayerChampion.GetDamageBuffAndDeBuffWithChampionGoldNeed();
    }

    /// <summary>
    /// 强势期buff
    /// </summary>
    /// <returns></returns>
    public float GetChampionStrongPeriodBuff()
    {
        return _mobaPlayerChampion.GetDamageBuffWithChampionOPTime();
    }

    /// <summary>
    /// 英雄搭配buff
    /// </summary>
    /// <returns></returns>
    public float GetChampionCoordinationBuff(List<MobaCorePlayer> self, List<MobaCorePlayer> op)
    {
        return _mobaPlayerChampion.GetDamageBuffWithChampionCooperate(self) - _mobaPlayerChampion.GetDamageBuffWithChampionCounter(op);
    }

    #endregion Buff

    #region Buff(Protect)

    public float GetChampionProtectBuff(List<MobaCorePlayer> self)
    {
        float value = 0;

        //自身减伤
        foreach (var bs in _mobaPlayerChampion.buffs)
        {
            foreach (var buff in bs)
            {
                if (buff.buff == EMCombatBuffType.Protect)
                {
                    value += buff.values[0];
                }
            }
        }

        //队友保护
        foreach (var player in self)
        {
            if (!player.IsDead())
            {
                foreach (var bs in player._mobaPlayerChampion.buffs)
                {
                    foreach (var buff in bs)
                    {
                        if (buff.buff == EMCombatBuffType.ProtectPosition)
                        {
                            if (buff.TargetCheck(new List<MobaCorePlayer>() { this }))
                            {
                                value += buff.values[0];
                            }
                        }
                    }
                }
            }
        }

        //option buff
        foreach (var b in optionBuffs)
        {
            if(b.buff.buff == EMCombatBuffType.Protect)
            {
                value += b.buff.values[0];
            }
        }

        //减伤上限60%
        if (value > 0.6f)
            value = 0.6f;

        return value;
    }

    #endregion

    #region Buff(Attract)

    /// <summary>
    /// 对敌吸引概率
    /// </summary>
    /// <returns></returns>
    public float GetChampionAttractChance()
    {
        float chance = 0;

        //基础
        //来自英雄role
        foreach (var bs in _mobaPlayerChampion.buffs)
        {
            foreach (var b in bs)
            {
                if (b.buff == EMCombatBuffType.AttractDamage)
                {
                    chance += b.values[0];
                }
            }
        }
        //上限75%
        if (chance > 0.75f) chance = 0.75f;

        //额外
        //来自option buff
        if(null != optionBuffs)
        {
            foreach (var b in optionBuffs)
            {
                if(b.buff.buff == EMCombatBuffType.AttractDamage)
                {
                    chance += b.buff.values[0];
                }
            }
        }

        return chance;
    }

    /// <summary>
    /// 无视吸引概率
    /// </summary>
    /// <returns></returns>
    public float[] GetChampionIgnoreAttractChance()
    {
        float[] value = new float[5];

        //基础
        //来自于英雄
        foreach (var bs in _mobaPlayerChampion.buffs)
        {
            foreach (var b in bs)
            {
                if (b.buff == EMCombatBuffType.IgnoreAttractToPosition)
                {
                    foreach (var target in b.targets)
                    {
                        value[(int)target] += b.values[0];
                    }
                }
            }
        }

        //最高75%
        for (int i = 0; i < 5; i++)
        {
            if (value[i] > 0.75f)
                value[i] = 0.75f;
        }

        //额外
        //来自option buff
        foreach (var b in optionBuffs)
        {
            if(b.buff.buff == EMCombatBuffType.IgnoreAttractToPosition)
            {
                foreach (var target in b.buff.targets)
                {
                    value[(int)target] += b.buff.values[0];
                }
            }
        }

        return value;
    }

    #endregion

    #region Buff(Option)

    protected List<OptionBuff> _optionBuffs;
    protected List<OptionBuff> optionBuffs
    {
        get
        {
            if (null == _optionBuffs)
                _optionBuffs = new List<OptionBuff>();

            return _optionBuffs;
        }
        set
        {
            _optionBuffs = value;
        }
    }

    public class OptionBuff
    {
        public EMMobaBattleOptionEffect source;
        public MobaCombatBuff buff;
        public int rounds;
    }

    public void InitOptionBuffs()
    {
        if(null == optionBuffs)
        {
            optionBuffs = new List<OptionBuff>();
        }

        if(optionBuffs.Count > 0)
        {
            optionBuffs.Clear();
        }
    }

    public void AddOptionBuff(EMMobaBattleOptionEffect source, MobaCombatBuff buff, int rounds)
    {
        if (null == optionBuffs)
            optionBuffs = new List<OptionBuff>();

        OptionBuff optionBuff = new OptionBuff() { source = source, buff = buff, rounds = rounds};
        optionBuffs.Add(optionBuff);
    }

    public void RefreshOptionBuffPerRound()
    {
        if (null == optionBuffs || optionBuffs.Count <= 0)
            return;

        for (int i = optionBuffs.Count - 1; i >= 0; i--)
        {
            if (optionBuffs[i].rounds > 0)
            {
                optionBuffs[i].rounds--;
                if (optionBuffs[i].rounds <= 0)
                    optionBuffs.RemoveAt(i);
            }
        }
    }

    #endregion

    #region WarChess

    protected EMMobaWarChessRole _role;

    protected float _actSpeedScale = 1;
    protected float _actSpeed;
    public float ActSpeed
    {
        private set
        {
            _actSpeed = value;
        }

        get
        {
            float speed = _actSpeed * _actSpeedScale;
            if (speed < 1) speed = 1;
            return speed;
        }
    }

    public void ChangeActSpeed(float change)
    {
        ActSpeed += change;
    }

    public void ChangeActSpeedScale(float change)
    {
        _actSpeedScale += change;
    }

    public void SetRole(EMMobaWarChessRole role)
    {
        _role = role;
    }

    public EMMobaWarChessRole GetRole()
    {
        return _role;
    }


    #endregion

    public void ChangeSpirit(float change)
    {
        _spirit += change;
        if (_spirit < 0)
            _spirit = 0;
        if (_spirit > _spiritLimit)
            _spirit = _spiritLimit;
    }

    public void ChangeStress(float change)
    {
        _stress += change;
        if (_stress < 0)
            _stress = 0;
        if (_stress > _stressLimit)
            _stress = _stressLimit;
    }
}

public class MobaCorePlayerMove
{
    public Vector2 _position;
    private Vector2 _targetPosition;
    public Vector2 TargetPosition
    {
        get
        {
            return _targetPosition;
        }

        set
        {
            _targetPosition = value;
        }
    }

    public Vector2 _nextPosition;
    public bool _bMove;
    protected IList<AStarNode> _path;

    protected MobaCorePlayer _player;
    protected bool _backBaseFrist;
    protected int _needTickCount;

    public void TickMove()
    {
        if (_player.CurrentHp <= 0 || _bMove == false)
            return;

        if (_position == _player._game._map._fountains[_player._side].Position)
            _player.ResetHp();

        _position = _nextPosition;
        _player._posX = (int)_position.x;
        _player._posY = (int)_position.y;

        if (_position != _targetPosition)
        {
            AStarNode startNode = _player._game._map._aStarUtils[_player._side].GetNode((int)_position.x, (int)_position.y);
            AStarNode endNode = _player._game._map._aStarUtils[_player._side].GetNode((int)_targetPosition.x, (int)_targetPosition.y);
            _path = _player._game._map._aStarUtils[_player._side].FindPath(startNode, endNode);

            int count1 = _path == null ? int.MaxValue : _path.Count;
            int count2 = 0;
            startNode = _player._game._map._aStarUtils[_player._side].GetNode(_player._game._map._fountains[_player._side]._posX, _player._game._map._fountains[_player._side]._posY);
            endNode = _player._game._map._aStarUtils[_player._side].GetNode((int)_targetPosition.x, (int)_targetPosition.y);
            _path = _player._game._map._aStarUtils[_player._side].FindPath(startNode, endNode);
            count2 = _path.Count + 1;

            //附近2有敌人时无法传送
            if (_player._game._map.GetAroundPlayers(_player.Position,2,_player._sideD).Count>0) 
            {
                count2 = int.MaxValue;
            }

            // AI移动会有两种方式：1.直接向着目标移动，2.回城后再向着目标移动。AI会计算两个要花的tick数，选择tick最少的方式移动。
            if (count2 < count1)
            {
                _player.bBackbase = true;
            }
            else
            {
                if(!BuildPath())
                {
                    _player.bBackbase = true;
                }
            }
        }
    }

    public void Init(MobaCorePlayer player)
    {
        _player = player;
        _backBaseFrist = false;
        _position = _player.Position;
        _targetPosition = _player.Position;
        _nextPosition = _player.Position;
        _bMove = true;
    }

    public bool IsOnPosition()
    {
        return _position == _targetPosition;
    }

    bool BuildPath()
    {
        Vector3 tmpTargetPostion = _targetPosition;

        AStarNode startNode = _player._game._map._aStarUtils[_player._side].GetNode((int)_position.x, (int)_position.y);
        AStarNode endNode = _player._game._map._aStarUtils[_player._side].GetNode((int)tmpTargetPostion.x, (int)tmpTargetPostion.y);
        _path = _player._game._map._aStarUtils[_player._side].FindPath(startNode, endNode);

        if (_path == null)
        {
            Debug.LogError("路径不可达：" + _position.ToString("0F") + "====>" + tmpTargetPostion.ToString("0F"));
            return false;
        }

        if (_path.Count <= 2)
        {
            _nextPosition = tmpTargetPostion;
        }
        else
        {
            _nextPosition = new Vector2(_path[_path.Count - 2].nodeX, _path[_path.Count - 2].nodeY);
        }
        return true;
    }
}
 
 