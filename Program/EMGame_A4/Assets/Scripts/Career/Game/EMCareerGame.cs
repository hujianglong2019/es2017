using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class EMCareerGame
{
    public bool _bUseMod;
    public string _modName;
    public const int SNSNOTICE_UPPERLIMIT = 10; //SNS消息上限

    public BPStepType _bpStep = BPStepType.FullAuto;

    [NonSerialized]
    public static Action CurrentDateChangeDelegte;
    public DateTime _currentDate;
    public DateTime CurrentDate
    {
        get
        {
            return _currentDate;
        }
        protected set
        {
            _currentDate = value;
        }
    }
    protected int _dayIndex;
    public int DayIndex
    {
        get
        {
            return _dayIndex;
        }
        protected set
        {
            _dayIndex = value;
        }
    }

    public int _dayScheduleIndex;   //当天的日程序号
    public int DayScheduleIndex
    {
        get
        {
            return _dayScheduleIndex;
        }
        protected set
        {
            _dayScheduleIndex = value;
            if (CurrentDateChangeDelegte != null)
                CurrentDateChangeDelegte();
        }
    }  
    
    //当次日程的事件序号
    protected int _dayScheduleEventIndex;

    [NonSerialized]
    protected CfgCareerSchedule _currentSchedule;

    public EMCareerPlayer _player;

    [NonSerialized]
    public List<uint> _sceneHaveNpcs = new List<uint>();

    public string _playerTeamName = "Team";
    public string _playerTeamTitle = "";
    public List<uint> _playerTeamMembers;

    public Dictionary<uint, EMCareerRole> _npcs;

    protected List<uint> _npcAppointmentWait;  //待处理的npc邀约
    protected Dictionary<uint, int> _npcAppointments;  //npc邀约

    public Dictionary<int, int> _bagItems;//背包物品

    protected List<EMCareerSNSNotice> _SNSNotices; //社交信息

    public int[] _teamInstruction;

    public int _practiceTime;
    public List<uint> _practiceTeams;       //可练习队伍
    public List<uint> _rewardedTeams;       //已经拿到奖励的队伍

    public List<uint> _trainPlans;          //可用训练计划

    public Dictionary<EMCharacter, List<int>> _skillLevelSpecific;  //特定英雄的可用熟练度技巧
    public Dictionary<EMCharacter, List<int>> _skillLevelCommon;    //通用英雄的可用熟练度技巧
    public List<bool> _questionAnswer;
    public List<int> _questionID;

    protected uint _sceneID;

    public EMTutorialManager _tutorialManager;

    [NonSerialized]
    public uint _currentTrainPlan;
    [NonSerialized]
    public EMMatch _match;
    [NonSerialized]
    public Dictionary<int, EMClub> _clubs;
    [NonSerialized]
    public Dictionary<int, EMTeam> _teams;
    [NonSerialized]
    public Dictionary<int, EMTeamMember> _teammembers; //0 Player >0 Opponent <0 npc
    [NonSerialized]
    public Action<uint> _onSceneChanged;

    public void Init(bool useAssetBundle)
    {
        LoadConfig(useAssetBundle);

        CurrentDate = new DateTime(_scheduleManager._startYear, _scheduleManager._startMonth, _scheduleManager._startDay);
        _bagItems = new Dictionary<int, int>();

        _playerTeamTitle = "STRINGS.UI.CAREERUI.TEAM.TEAMTITLE0";

        _player = new EMCareerPlayer();
        _player.Init(_playerManager);


        //_player.MoneyChange(100000);

        _player.MoneyChange(2000);


        _player.LadderScoreChange(_playerManager._ladderInitScore);

        _playerTeamMembers = new List<uint>();
        for (int i = 0; i < _playerManager._initTeamMembers.Count; i++)
            _playerTeamMembers.Add(_playerManager._initTeamMembers[i].ID);
        _playerTeamMembers.Add(0);

        _practiceTeams = new List<uint>();
        for(int i=0;i< _playerManager._initPracticeTeams.Count;i++)
            _practiceTeams.Add(_playerManager._initPracticeTeams[i].ID);
        _rewardedTeams = new List<uint>();

        _skillLevelSpecific = new Dictionary<EMCharacter, List<int>>();
        //初始所有的level1专用技巧熟练度开启
        for (int i = 1; i <= 6; i++)
        {
            _skillLevelSpecific.Add((EMCharacter)i, new List<int>() { 1 });
        }
        _skillLevelCommon = new Dictionary<EMCharacter, List<int>>();

        _teamInstruction = new int[9];

        InitNPC();

        _clubs = new Dictionary<int, EMClub>();
        _teams = new Dictionary<int, EMTeam>();
        _teammembers = new Dictionary<int, EMTeamMember>();

        CurrentDate = CurrentDate.AddDays(-1);
        DayScheduleIndex = ModScheduleManager.SheduleCountsPerDay;

        _tutorialManager = new EMTutorialManager();

        Continue();
    }

    public void InitWarChessTest(bool useAssetBundle)
    {
        LoadConfig(useAssetBundle);

        CurrentDate = new DateTime(_scheduleManager._startYear, _scheduleManager._startMonth, _scheduleManager._startDay);

        _player = new EMCareerPlayer();
        _player.Init(_playerManager);

        _playerTeamMembers = new List<uint>();
        for (int i = 0; i < _playerManager._initTeamMembers.Count; i++)
            _playerTeamMembers.Add(_playerManager._initTeamMembers[i].ID);
        _playerTeamMembers.Add(0);

        _practiceTeams = new List<uint>();
        for (int i = 0; i < _playerManager._initPracticeTeams.Count; i++)
            _practiceTeams.Add(_playerManager._initPracticeTeams[i].ID);

        _teamInstruction = new int[9];

        InitNPC();

        _clubs = new Dictionary<int, EMClub>();
        _teams = new Dictionary<int, EMTeam>();
        _teammembers = new Dictionary<int, EMTeamMember>();
    }

    public void Reload(bool useAssetBundle)
    {
        LoadConfig(useAssetBundle);

        if(_player._staminaLimit == _player._staminaCurrent && _player._staminaLimit == 0)
        {
            _player._staminaLimit = _player._staminaCurrent = _playerManager._initStaminaLimit;
        }

        _clubs = new Dictionary<int, EMClub>();
        _teams = new Dictionary<int, EMTeam>();
        _teammembers = new Dictionary<int, EMTeamMember>();
        EnterScene(_sceneID, true,true);
    }

    public EMTeamMember GetTeamMember(int id)
    {
        EMTeamMember member = null;
        _teammembers.TryGetValue(id, out member);

        return member;
    }

    public EMClub GetClub(int id)
    {
        EMClub club = null;
        _clubs.TryGetValue(id, out club);

        return club;
    }

    public EMTeam GetTeam(int id)
    {
        EMTeam team = null;
        _teams.TryGetValue(id, out team);

        return team;
    }

    public EMCareerNPC GetNPC(uint id)
    {
        EMCareerRole npc = null;
        _npcs.TryGetValue(id, out npc);
        return (EMCareerNPC)npc;
    }

    public void Continue()
    {
        if (GameManager.Instance._closeNextTimeCareer)
            return;

        if(UIManager.Instance.UIExists(UIModelName.CareerDialogueCustom))
        {
            UICareerDialogueCustom dialogueCustom = (UICareerDialogueCustom)UIManager.Instance.GetUI(UIModelName.CareerDialogueCustom);
            if(dialogueCustom._activcedDialogues.Count > 0)
            {
                for (int i = dialogueCustom._activcedDialogues.Count - 1; i >= 0; i--)
                {
                    dialogueCustom._activcedDialogues[i].Stop();
                }
            }
        }

        _dayScheduleEventIndex = 0;
        ProceedAllPlayersBuff(CfgCareerItemBuff.TimeType.TimeSlot);
        if (DayScheduleIndex + 1 >= ModScheduleManager.SheduleCountsPerDay)
        {
            if(!_bUseMod)
                UnityAnalytics.AnalyticsReport(AnalyticsType.Story1_Behavior, "DayIndex", DayIndex);

            CurrentDate = CurrentDate.AddDays(1);
            DayScheduleIndex = 0;
            _dayIndex++;
            _practiceTime = 1;
            ProceedAllPlayersBuff(CfgCareerItemBuff.TimeType.Day);
            UpdateStore();
            _player.StaminaChange(_player._staminaLimit);
        }
        else
            DayScheduleIndex++;

        UIManager.Instance.HideBlackScreen();

        EMCareerGameRender.Instance.Refresh();

        //ProceedDay();

        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerNext, UIManager.CanvasType.top, new UICareerNext.OnNextComplete(()=> { ProceedDay(); }));
    }

    void ProceedDay()
    {
        CfgCareerScheduleDay day = _scheduleManager.GetScheduleOfTheDay(CurrentDate);
        CfgCareerSchedule[] schedules;
        if (day != null)
            schedules = day._schedules;
        else
        {
            schedules = new CfgCareerSchedule[ModScheduleManager.SheduleCountsPerDay];
            for (int i = 0; i < ModScheduleManager.SheduleCountsPerDay; i++)
            {
                schedules[i] = new CfgCareerSchedule();
                schedules[i]._events = new List<CfgCareerAction>();
            }
        }

        if (schedules.Length > DayScheduleIndex)
        {
            _currentSchedule = schedules[DayScheduleIndex];
            if (_currentSchedule == null)
            {
                _currentSchedule = new CfgCareerSchedule();
                _currentSchedule._events = new List<CfgCareerAction>();
            }
            ProceedSchedule();
        }
    }

    void ProceedSchedule()
    {
#if UNITY_EDITOR
        Debug.Log(_currentSchedule._type);
#endif

        switch (_currentSchedule._type)
        {
            case EMCareerScheduleType.Free:  //Free activity
                NPCAppointmentCheck();
                ProceedAppointment();
                break;
            case EMCareerScheduleType.Event:  //Event
                if (_currentSchedule._events != null && _currentSchedule._events.Count > 0)
                {
                    ProceedEvent();
                }
                break;
            case EMCareerScheduleType.None:  //Pass
                Continue();
                break;
        }
    }

    public void ProceedAllPlayersBuff(CfgCareerItemBuff.TimeType timeType)
    {
        foreach (var player in _playerTeamMembers)
        {
            if (player == 0)
                _player.ProceedBuff(timeType);
            else
            {
                GetNPC(player).ProceedBuff(timeType);
            }
        }
    }

    #region Event

    void ProceedEvent()
    {
        if(_dayScheduleEventIndex >= _currentSchedule._events.Count)
        {
            if(_currentSchedule._endScheduleAfterEvent)
                Continue();
            else
            {
                NPCAppointmentCheck();
                ProceedAppointment();
            }

            return;
        }

        //TODO proceed event
        //foreach (var e in _currentSchedule._events)
        EMCareerActionManager.TakeAction(_currentSchedule._events[_dayScheduleEventIndex], OnEventEnd);
    }

    public void OnEventEnd()
    {
        _dayScheduleEventIndex++;

        ProceedEvent();
    }

    public void OnEventReturn()
    {
        _dayScheduleEventIndex--;

        //ProceedEvent();
    }

    #endregion

    #region config

    [NonSerialized]
    public ModNPCManager _npcManager;
    //[NonSerialized]
    //public ModTeamOpponentManager _teamOpponentManager;
    //[NonSerialized]
    //public ModDialogManager _dialogManager;
    [NonSerialized]
    public ModTeamManager _teamManager;
    [NonSerialized]
    public ModScheduleManager _scheduleManager;
    [NonSerialized]
    public ModChampionManager _championManager;
    [NonSerialized]
    public ModPlayerManager _playerManager;
    [NonSerialized]
    public ModRoleManager _roleManager;
    [NonSerialized]
    public ModSceneManager _sceneManager;
    [NonSerialized]
    public ModTalentManager _talentManager;
    [NonSerialized]
    public ModTalentSkillManager _talentSkillManager;
    [NonSerialized]
    public ModTalentSkillEffectManager _talentSkillEffectManager;
    [NonSerialized]
    public ModGoodsManager _goodsManager;
    [NonSerialized]
    public ModStoreManager _storeManager;
    [NonSerialized]
    public ModLadderGoalManager _ladderGoalManager;
    [NonSerialized]
    public ModTrainPlanManager _trainPlanManager;

    public void LoadConfig(bool useAssetBundle)
    {
        GameManager.Instance.SetHandleLog(true);

        List<ModFileInfo> modFile = new List<ModFileInfo>();
        _bUseMod = false;
        if (SteamManager.Initialized)
        {
            modFile = SteamManager.Instance.ModManager.ModLoader.GetCareerFiles(out GameManager.Instance._careerGame._modName);
        }
        else if (WeGameManager.Initialized)
        {
            modFile = WeGameManager.Instance.ModManager.ModLoader.GetCareerFiles(out GameManager.Instance._careerGame._modName);
        }

        if (modFile !=null && modFile.Count>0)
        {
            ModFileInfo career_data = null;
            ModFileInfo career_data_champion = null;
            _bUseMod = true;
            for (int i = 0; i < modFile.Count; i++)
            {
                if (modFile[i].FileInfo.Name == "career_data")
                {
                    career_data = modFile[i];
                }
                else if (modFile[i].FileInfo.Name == "career_data_champion")
                {
                    career_data_champion = modFile[i];
                }
            }

            if(career_data!=null)
            {
                string potPath = career_data.FileInfo.FullName.Replace("career_data", "strings.pot");
                if (File.Exists(potPath))
                    LanguageManager.Instance.InitCareerMod(potPath);
            }
            else if (career_data_champion != null)
            {
                string potPath = career_data_champion.FileInfo.FullName.Replace("career_data_champion", "strings.pot");
                if (File.Exists(potPath))
                    LanguageManager.Instance.InitCareerMod(potPath);
            }

            if (career_data != null)
            {
                _npcManager = career_data.GetAsset<ModNPCManager>("ModNPCManager");
                _teamManager = career_data.GetAsset<ModTeamManager>("ModTeamManager");
                _scheduleManager = career_data.GetAsset<ModScheduleManager>("ModScheduleManager");
                _playerManager = career_data.GetAsset<ModPlayerManager>("ModPlayerManager");
                _roleManager = career_data.GetAsset<ModRoleManager>("ModRoleManager");
                _sceneManager = career_data.GetAsset<ModSceneManager>("ModSceneManager");
                _talentManager = career_data.GetAsset<ModTalentManager>("ModTalentManager");
                _talentSkillManager = career_data.GetAsset<ModTalentSkillManager>("ModTalentSkillManager");
                _talentSkillEffectManager = career_data.GetAsset<ModTalentSkillEffectManager>("ModTalentSkillEffectManager");
                _goodsManager = career_data.GetAsset<ModGoodsManager>("ModGoodsManager");
                _storeManager = career_data.GetAsset<ModStoreManager>("ModStoreManager");
                _ladderGoalManager = career_data.GetAsset<ModLadderGoalManager>("ModLadderGoalManager");
                _trainPlanManager = career_data.GetAsset<ModTrainPlanManager>("ModTrainPlanManager");
                ModChampionDistributionManager.LoadAssetBundle(career_data.GetAsset< ModChampionDistributionManager >("ModChampionDistributionManager"));
                ModChampionObstacleManager.LoadAssetBundle(career_data.GetAsset<ModChampionObstacleManager>("ModChampionObstacleManager"));
            }

            if (career_data_champion != null)
            {
                _championManager = career_data_champion.GetAsset<ModChampionManager>("ModChampionManager");
            }

        }
        else if (useAssetBundle)
        {
            string savepath = Application.streamingAssetsPath + "/AssetBundles/Windows/career_data";
            AssetBundle ab = AssetBundle.LoadFromFile(savepath);

            string savepath_champion = Application.streamingAssetsPath + "/AssetBundles/Windows/career_data_champion";
            AssetBundle ab_champion = AssetBundle.LoadFromFile(savepath_champion);

            string potPath = savepath_champion.Replace("career_data_champion", "strings.pot");
            if (File.Exists(potPath))
                LanguageManager.Instance.InitCareerMod(potPath);

            if (ab != null && ab_champion!=null)
            {
                _npcManager = ab.LoadAsset<ModNPCManager>("ModNPCManager");
                _teamManager = ab.LoadAsset<ModTeamManager>("ModTeamManager");
                _scheduleManager = ab.LoadAsset<ModScheduleManager>("ModScheduleManager");
                _championManager = ab_champion.LoadAsset<ModChampionManager>("ModChampionManager");
                _playerManager = ab.LoadAsset<ModPlayerManager>("ModPlayerManager");
                _roleManager = ab.LoadAsset<ModRoleManager>("ModRoleManager");
                _sceneManager = ab.LoadAsset<ModSceneManager>("ModSceneManager");
                _talentManager = ab.LoadAsset<ModTalentManager>("ModTalentManager");
                _talentSkillManager = ab.LoadAsset<ModTalentSkillManager>("ModTalentSkillManager");
                _talentSkillEffectManager = ab.LoadAsset<ModTalentSkillEffectManager>("ModTalentSkillEffectManager");
                _goodsManager = ab.LoadAsset<ModGoodsManager>("ModGoodsManager");
                _storeManager = ab.LoadAsset<ModStoreManager>("ModStoreManager");
                _ladderGoalManager = ab.LoadAsset<ModLadderGoalManager>("ModLadderGoalManager");
                _trainPlanManager = ab.LoadAsset<ModTrainPlanManager>("ModTrainPlanManager");
                ModChampionDistributionManager.LoadAssetBundle(ab.LoadAsset<ModChampionDistributionManager>("ModChampionDistributionManager"));
                ModChampionObstacleManager.LoadAssetBundle(ab.LoadAsset<ModChampionObstacleManager>("ModChampionObstacleManager"));
                ab.Unload(false);
                ab_champion.Unload(false);
            }
            else
            {
                Debug.LogError("NO Career AssetBundle" + savepath);
            }
        }
        else
        {
            _npcManager = Resources.Load<ModNPCManager>("Config/ModNPCManager");
            _teamManager = Resources.Load<ModTeamManager>("Config/ModTeamManager");
            _scheduleManager = Resources.Load<ModScheduleManager>("Config/ModScheduleManager");
            _championManager = Resources.Load<ModChampionManager>("Config/ModChampionManager");
            _playerManager = Resources.Load<ModPlayerManager>("Config/ModPlayerManager");
            _roleManager = Resources.Load<ModRoleManager>("Config/ModRoleManager");
            _sceneManager = Resources.Load<ModSceneManager>("Config/ModSceneManager");
            _talentManager = Resources.Load<ModTalentManager>("Config/ModTalentManager");
            _talentSkillManager = Resources.Load<ModTalentSkillManager>("Config/ModTalentSkillManager");
            _talentSkillEffectManager = Resources.Load<ModTalentSkillEffectManager>("Config/ModTalentSkillEffectManager");
            _goodsManager = Resources.Load<ModGoodsManager>("Config/ModGoodsManager");
            _storeManager = Resources.Load<ModStoreManager>("Config/ModStoreManager");
            _ladderGoalManager = Resources.Load<ModLadderGoalManager>("Config/ModLadderGoalManager");
            _trainPlanManager = Resources.Load<ModTrainPlanManager>("Config/ModTrainPlanManager");
            ModChampionDistributionManager.LoadAssetBundle(Resources.Load<ModChampionDistributionManager>("Config/ModChampionDistributionManager"));
            ModChampionObstacleManager.LoadAssetBundle(Resources.Load<ModChampionObstacleManager>("Config/ModChampionObstacleManager"));
        }
       
        _npcManager.ResetDic();
        _teamManager.ResetDic();
        _championManager.ResetDic();
        _talentManager.ResetDic();
        _talentSkillManager.ResetDic();
        _talentSkillEffectManager.ResetDic();
        _roleManager.ResetDic();
    }

    public void UnloadConfig()
    {
        _npcManager = null;
        //_teamOpponentManager = null;
        _teamManager = null;
        //_dialogManager = null;
        _scheduleManager = null;
        _championManager = null;
        _playerManager = null;
        _roleManager = null;
        _sceneManager = null;
        _talentManager = null;
        _talentSkillManager = null;
        _talentSkillEffectManager = null;
        _goodsManager  = null;
        _storeManager  = null;
        _ladderGoalManager  = null;
        _trainPlanManager  = null;
        LanguageManager.Instance._stringsDic_CareerMod = new Dictionary<string, string>();
    }

    /// <summary>
    /// 获取某位置的全部可用练习对手（用于扮演天梯路人）
    /// </summary>
    /// <param name="position"></param>
    /// <returns></returns>
    public List<CfgCareerRole> GetAvaliableOpPlayers(int position)
    {
        List<CfgCareerRole> players = new List<CfgCareerRole>();

        foreach (var team in _practiceTeams)
        {
            CfgCareerTeam cfgTeam = _teamManager.GetTeam(team);
            if(null != cfgTeam)
            {
                if(position < cfgTeam._members.Length)
                {
                    players.Add(cfgTeam._members[position]);
                    break;
                }
            }
        }

        return players;
    }

    /// <summary>
    /// 下一个天梯目标
    /// </summary>
    /// <returns></returns>
    public CfgCareerLadderGoal GetNextLadderGoal()
    {
        if(_player._ladderAvaliableGoalScores.Count > 0)
        {
            _player._ladderAvaliableGoalScores.Sort();
            return _ladderGoalManager.GetLadderGoal(_player._ladderAvaliableGoalScores[0]);
        }

        return null;
    }

    /// <summary>
    /// 给定分数已达成的天梯目标
    /// </summary>
    /// <param name="score"></param>
    /// <returns></returns>
    public List<int> GetArrivedLadderGoal(int score)
    {
        List<int> result = new List<int>();
        foreach (var item in _player._ladderAvaliableGoalScores)
        {
            if (item <= score)
                result.Add(item);
        }

        return result;
    }

    #endregion

    #region NPC

    void InitNPC()
    {
        _npcs = new Dictionary<uint, EMCareerRole>();
        foreach (var npc in _npcManager.NPCs)
        {
            EMCareerNPC cn = new EMCareerNPC();
            cn.Init(npc);
            _npcs.Add(npc.ID, cn);
        }

        _npcAppointments = new Dictionary<uint, int>();
        _npcAppointmentWait = new List<uint>();
    }

    public CfgCareerNPCActivity GetNPCActivity(uint npcID)
    {
        CfgCareerNPC cfgNPC = _npcManager.GetNpc(npcID);
        if (null == cfgNPC)
            return null;

        foreach (var act in cfgNPC._activities)
        {
            bool active = true;

            if(!GameManager.Instance._closeNpcCheckCondition)
            {
                foreach (var condition in act._conditions)
                {
                    if (!EMCareerUtility.CheckCondition(condition))
                    {
                        active = false;
                        break;
                    }
                }
            }

            if (active)
            {
                return act;
            }
        }

        return null;
    }

    public NodeCanvas.DialogueTrees.DialogueTree GetCareerNPCDialogue(uint npcID)
    {
        CfgCareerNPCActivity act = GetNPCActivity(npcID);
        if(null != act)
        {
            return act._dialog;
        }

        return null;
    }

    public CfgCareerNPCActivityDetail GetNPCDaySchedule(uint npcID)
    {
        CfgCareerNPCActivity act = GetNPCActivity(npcID);
        if(null != act)
        {
            if (act._repeatList.Length <= 0)
                return null;

            int index = (int)CurrentDate.DayOfWeek;
            if (act._repeatList.Length <= index)
                index = act._repeatList.Length - 1;

            CfgCareerNPCActivityDay day = act._repeatList[index];
            if (null == day)
                return null;

            //if(act._repeatList[_dayIndex % act._repeatList.Length]._details.Length <= DayScheduleIndex)
            if (day._details.Length <= DayScheduleIndex)
            {
                Debug.LogError("NPC日程数量错误 : " + npcID);
                return null;
            }

            return day._details[DayScheduleIndex];
        }

        return null;
    }

    void NPCAppointmentCheck()
    {
        _npcAppointmentWait.Clear();
        foreach (var npc in _npcs)
        {
            if (_npcManager.GetNpc(npc.Key)._appointmentDialog!=null)
            {
                if (_player.GetRelationLevel(npc.Key) >= GetNPCAppointment(npc.Key) && _player.GetRelationValue(npc.Key) >= 100)
                {
                    CfgCareerNPCActivityDetail npcAct = GameManager.Instance._careerGame.GetNPCDaySchedule(npc.Key);
                    if (npcAct == null || npcAct._scene == 0)
                        continue;

                    _npcAppointmentWait.Add(npc.Key);
                }
            }
        }
    }

    public void ProceedAppointment()
    {
        if (_npcAppointmentWait.Count > 0)
        {
            uint npc = _npcAppointmentWait[_npcAppointmentWait.Count - 1];
            CfgCareerNPC cfgNpc = _npcManager.GetNpc(npc);
            //UICareerDialogueCustom.ShowWithPhone(npc);

            List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();
            UICareerDialogueCustom.DialogData dataItem = new UICareerDialogueCustom.DialogData();
            dataItem._type = UICareerDialogueCustom.DialogDataType.StartDialog;
            dataItem._dialog = cfgNpc._appointmentDialog;
            data.Add(dataItem);
            UICareerDialogueCustom.ShowTop(data, null);

            FinishNPCAppointment(npc);
            _npcAppointmentWait.RemoveAt(_npcAppointmentWait.Count - 1);
        }
    }

    int GetNPCAppointment(uint npc)
    {
        if (!_npcAppointments.ContainsKey(npc))
            _npcAppointments.Add(npc, 0);

        return _npcAppointments[npc];
    }

    void FinishNPCAppointment(uint npc)
    {
        if (!_npcAppointments.ContainsKey(npc))
            _npcAppointments.Add(npc, 0);

        _npcAppointments[npc] = _player.GetRelationLevel(npc) + 1;
    }

    #endregion

    #region Scene

    [NonSerialized]
    private CfgCareerScene _currentScene;
    [NonSerialized]
    public static Action<CfgCareerScene> OnEnterScene;

    public CfgCareerScene CurrentScene
    {
        get
        {
            return _currentScene;
        }
        set
        {
            _currentScene = value;
            if (OnEnterScene != null)
                OnEnterScene(value);
        }
    }

    public void EnterScene(uint id, bool playEffect, bool fromMap = false, Action callback = null)
    {
        //if (_sceneID == id)
        //    return;

        if (null != _onSceneChanged)
            _onSceneChanged(id);

        if(!playEffect)
        {
            CurrentScene = _sceneManager.GetScene(id);

            //Refresh Scene Render
            if (EMCareerGameRender.Exists)
                EMCareerGameRender.Instance.EnterScene(fromMap ? 0 : _sceneID, id);

            _sceneID = id;

            return;
        }

        if(fromMap || _sceneID == 0)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerScreeEffect, UIManager.CanvasType.normal, UICareerScreenEffect.EffectType.In, new UICareerScreenEffect.OnEffectEnd(()=> { if (null != callback) callback(); }));

            CurrentScene = _sceneManager.GetScene(id);

            //Refresh Scene Render
            if (EMCareerGameRender.Exists)
                EMCareerGameRender.Instance.EnterScene(fromMap ? 0 : _sceneID, id);

            _sceneID = id;
        }
        else
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerScreeEffect, UIManager.CanvasType.normal, UICareerScreenEffect.EffectType.Out, new UICareerScreenEffect.OnEffectEnd(
                ()=>
                {
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerScreeEffect, UIManager.CanvasType.normal, UICareerScreenEffect.EffectType.In, new UICareerScreenEffect.OnEffectEnd(() => { if (null != callback) callback(); }));

                    CurrentScene = _sceneManager.GetScene(id);

                    //Refresh Scene Render
                    if (EMCareerGameRender.Exists)
                        EMCareerGameRender.Instance.EnterScene(fromMap ? 0 : _sceneID, id);

                    _sceneID = id;
                }));
        }
    }

    #endregion

    #region Date

    /// <summary>
    /// 当前是第几周(以周一为一周的开始)
    /// </summary>
    /// <returns></returns>
    public int GetWeekIndex()
    {
        int days = (CurrentDate - new DateTime(_scheduleManager._startYear, _scheduleManager._startMonth, _scheduleManager._startDay)).Days;
        int start = 7 - (int)CurrentDate.DayOfWeek + 1;
        if (start == 8) start = 1;
        if (days <= start)
            return 0;

        return (days - start) / 7 + 1;
    }

    #endregion

    #region Store

    public Dictionary<string, Dictionary<int,int>> _stores;
    protected List<int> _comsumedGoods;

    public void UpdateStore()
    {
        if (_stores == null)
            _stores = new Dictionary<string, Dictionary<int, int>>();

        foreach(var s in _stores)
        {
            CfgCareerStore cfgStore = GameManager.Instance._careerGame._storeManager.GetStore(s.Key);
            if(cfgStore._refreshDay == (int)CurrentDate.DayOfWeek)
            {
                RefreshStore(s.Key);
            }
        }
    }

    public void RefreshStore(string storeName)
    {
        CfgCareerStore cfgStore = GameManager.Instance._careerGame._storeManager.GetStore(storeName);
        if(cfgStore!=null)
        {
            if (_stores == null)
                _stores = new Dictionary<string, Dictionary<int, int>>();

            if(!_stores.ContainsKey(storeName))
            {
                _stores.Add(storeName, new Dictionary<int, int>());
            }

            foreach(var item in cfgStore._goods)
            {
                if(!_stores[storeName].ContainsKey(item._good._id))
                {
                    _stores[storeName].Add(item._good._id, item._maxCount);
                }
                else
                {
                    _stores[storeName][item._good._id] = item._maxCount;
                }
            }
        }
    }

    public Dictionary<int, int> GetStoreGood(string storeName)
    {
        if (_stores == null)
            _stores = new Dictionary<string, Dictionary<int, int>>();

        if(!_stores.ContainsKey(storeName))
        {
            RefreshStore(storeName);
        }
        Dictionary<int, int> good = new Dictionary<int, int>();
        foreach(var g in _stores[storeName])
        {
            if(g.Value>0)
            {
                good.Add(g.Key, g.Value);
            }
        }
        _stores[storeName] = good;
        return _stores[storeName];
    }

    public int GetStoreGoodCount(string storeName,int goodID)
    {
        Dictionary<int, int> good = GetStoreGood(storeName);
        if (good.ContainsKey(goodID))
            return good[goodID];
        return 0;
    }

    public void ReduceStoreGoodCount(string storeName, int goodID,int count)
    {
        if (!_stores.ContainsKey(storeName))
            return;
        if (_stores[storeName].ContainsKey(goodID))
        {
            _stores[storeName][goodID] -= count;
            if (_stores[storeName][goodID] < 0)
                _stores[storeName][goodID] = 0;
        }
    }

    public int GetGoodsCount(int goods)
    {
        if (_bagItems.ContainsKey(goods))
        {
            return _bagItems[goods];
        }

        return 0;
    }

    public void AddGoods(int goods,int count)
    {
        if(_bagItems.ContainsKey(goods))
        {
            _bagItems[goods] += count;
        }
        else
        {
            if (count < 0)
                count = 0;
            _bagItems.Add(goods,count);
        }
    }


    /// <summary>
    /// 添加商品到已消耗列表
    /// </summary>
    /// <param name="goods"></param>
    public void AddComsumedGoods(int goods)
    {
        if (null == _comsumedGoods)
            _comsumedGoods = new List<int>();

        _comsumedGoods.Add(goods);
    }

    /// <summary>
    /// 检查商品是否已消耗过
    /// </summary>
    /// <param name="goods"></param>
    /// <returns></returns>
    public bool CheckComsumedGoods(int goods)
    {
        if (null != _comsumedGoods)
            return _comsumedGoods.Contains(goods);

        return false;
    }

    #endregion

    #region Skill

    /// <summary>
    /// 解锁技巧可用英雄熟练度
    /// </summary>
    public void AddAvaliableSkillLevel(bool isCommon, EMCharacter character, int level)
    {
        if (null == _skillLevelCommon)
            _skillLevelCommon = new Dictionary<EMCharacter, List<int>>();
        if (null == _skillLevelSpecific)
            _skillLevelSpecific = new Dictionary<EMCharacter, List<int>>();

        if(isCommon)
        {
            if (!_skillLevelCommon.ContainsKey(character))
                _skillLevelCommon.Add(character, new List<int>());
            _skillLevelCommon[character].Add(level);
        }
        else
        {
            if (!_skillLevelSpecific.ContainsKey(character))
                _skillLevelSpecific.Add(character, new List<int>());
            _skillLevelSpecific[character].Add(level);
        }
    }


    #endregion

    #region Train

    /// <summary>
    /// 添加新的可用训练计划
    /// </summary>
    /// <param name="trainPlan"></param>
    public void AddAvaliableTrainPlan(uint trainPlan)
    {
        if(null == _trainPlans)
        {
            _trainPlans = new List<uint>();
            foreach (var item in _playerManager._initTrainPlans)
            {
                _trainPlans.Add(item.ID);
            }
        }

        if (!_trainPlans.Contains(trainPlan))
            _trainPlans.Add(trainPlan);
    }

    public List<uint> GetAvaliableTrainPlans()
    {
        if (null == _trainPlans)
        {
            _trainPlans = new List<uint>();
            foreach (var item in _playerManager._initTrainPlans)
            {
                _trainPlans.Add(item.ID);
            }
        }

        return _trainPlans;
    }

    #endregion

    #region SNS

    private DateTime GetSNSTime()
    {
        DateTime time = CurrentDate;
        if (_dayScheduleIndex == 0) //白天
        {
            time = time.AddSeconds(Utility.Random(GameManager.Instance._random, 8 * 60 * 60, 15 * 60 * 60));
        }
        else if (_dayScheduleIndex == 1) //下午
        {
            time = time.AddSeconds(Utility.Random(GameManager.Instance._random, 15 * 60 * 60, 19 * 60 * 60));
        }
        else //晚上
        {
            time = time.AddSeconds(Utility.Random(GameManager.Instance._random, 19 * 60 * 60, 23 * 60 * 60));
        }

        if (_SNSNotices.Count > 0 && _SNSNotices[_SNSNotices.Count - 1]._date.DayOfYear == time.DayOfYear)
        {
            if (_SNSNotices[_SNSNotices.Count - 1]._date > time)
                time = _SNSNotices[_SNSNotices.Count - 1]._date.AddSeconds(Utility.Random(GameManager.Instance._random, 60, 120));
        }

        return time;
    }

    public void AddSNSNotice(string content, int fans)
    {
        if (null == _SNSNotices)
            _SNSNotices = new List<EMCareerSNSNotice>();

        if(_SNSNotices.Count >= SNSNOTICE_UPPERLIMIT)
        {
            _SNSNotices.RemoveAt(0);
        }

        DateTime time = GetSNSTime();

        _SNSNotices.Add(new EMCareerSNSNotice()
        {
            _type = EMCareerSNSNotice.Type.Notice,
            _content = content,
            _fansChange = fans,
            _date = time
        });
    }

    public void AddSNSNoticeLevel(int level, bool up)
    {
        if (null == _SNSNotices)
            _SNSNotices = new List<EMCareerSNSNotice>();

        if (_SNSNotices.Count >= SNSNOTICE_UPPERLIMIT)
        {
            _SNSNotices.RemoveAt(0);
        }

        DateTime time = GetSNSTime();

        _SNSNotices.Add(new EMCareerSNSNotice()
        {
            _type = up ? EMCareerSNSNotice.Type.LevelUp : EMCareerSNSNotice.Type.LevelDown,
            _level = level,
            _date = time
        });
    }

    public List<EMCareerSNSNotice> GetSNSNotices()
    {
        List<EMCareerSNSNotice> result = new List<EMCareerSNSNotice>();

        if(null != _SNSNotices)
        {
            for (int i = _SNSNotices.Count - 1; i >= 0; i--)
            {
                result.Add(_SNSNotices[i]);
            }
        }

        return result;
    }

    #endregion

    #region Team

    public void ChangeTeamTitle(string title)
    {
        if (!string.IsNullOrEmpty(title))
            _playerTeamTitle = title;
    }

    public void AddPracticeTeam(uint team)
    {
        if (null == _practiceTeams)
            _practiceTeams = new List<uint>();

        if (!_practiceTeams.Contains(team) && _teamManager.GetTeam(team) != null)
            _practiceTeams.Add(team);
    }

    #endregion

}
