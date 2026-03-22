using UnityEngine;
using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using LuaInterface;
using System.Linq;
using XL.Game.Language;

[Serializable]
public class NewGameData
{
    public string clubName;
    public string nickName;
    public string clubIconFigure;
    public string continent;
    public EMNation nation;
    public string region;

    //游戏类别
    public EMGameType gameType;
    //财政
    public int financeLevel ;
    //联赛等级
    public int leagueLevel ;

    public bool cloud;

    public bool tutorial;

    public EMDivision division
    {
        get
        {
            if(gameType== EMGameType.FPS)
            {
                string division = LuaManager.Instance.GetTable("CfgNation." + nation.ToString())["divisionFps"].ToString();
                return (EMDivision)Enum.Parse(typeof(EMDivision),division);
      
            }
            else
            {
                string division = LuaManager.Instance.GetTable("CfgNation." + nation.ToString())["divisionMoba"].ToString();
                return (EMDivision)Enum.Parse(typeof(EMDivision), division);
            }
        }
    }
}

[Serializable]
public class EMGame
{
    public EMGameType gameType { get { return _newData.gameType; } }

    public bool _tutorial;
    public NewGameData _newData;
    public DateTime _startDate;
    public DateTime _currentData;
    public int _playerClubId;
    private int _currentTeam;
    public string _gameDataName;
    public int IdIndex;
    public int _sendAttriDay;
    public bool _firstSeason = true;
    public BPStepType _bpStep = BPStepType.Hand;
    public Dictionary<int, EMClub> _club = new Dictionary<int, EMClub>();
    public Dictionary<int, EMCompetition> _competition = new Dictionary<int, EMCompetition>();
    public Dictionary<int, EMCompetition> _competitionCup = new Dictionary<int, EMCompetition>();
    public Dictionary<EMGameType, List<EMMatch>> _friendlyMatch = new Dictionary<EMGameType, List<EMMatch>>();
    public List<EMCup> _cup;
    private Dictionary<int, int> _cupSponsorScore; //杯赛赞助积分 key 年份*100 + 月份 value 当月积分

    public Dictionary<int, EMTeam> _team = new Dictionary<int, EMTeam>();
    public Dictionary<int, EMTeamMember> _teamMember = new Dictionary<int, EMTeamMember>();
    public Dictionary<int, EMTeamMember> _retiredMember = new Dictionary<int, EMTeamMember>();
    public Dictionary<int, EMStaff> _staff = new Dictionary<int, EMStaff>();

    public EMFinance _finance;
    public EMSponsorManager _sponsorManager = new EMSponsorManager();
    public EMPeripheralProductManager _peripheralProductManager = new EMPeripheralProductManager();
    public EMMediaPublicityManager _mediaPublicityManager = new EMMediaPublicityManager();
    public EMTrainingManager _trainingManager = new EMTrainingManager();
    public EMTransferManager _transferManager = new EMTransferManager();
    public EMEmail _emailManager = new EMEmail();
    public EMDialogEventManager _dialogEventManager = new EMDialogEventManager();
    private EMGameSetting _gameSetting = new EMGameSetting();
    public EMGameSetting GameSetting
    {
        get
        {
            if (_gameSetting == null)
                _gameSetting = new EMGameSetting();
            return _gameSetting;
        }
    }

    public List<EMSeason> _last3CompetionData = new List<EMSeason>();//最�??3个赛季的信息
    public Dictionary<int, SeasonFinance> _recordSeasonID = new Dictionary<int, SeasonFinance>();//每个赛季新开始，存储赛季ID的index�??
                                                                                                 //public List<List<int>> _registerMembers; //本赛季已注册队员 0-FPS 1-Moba

    #region FPS
    [NonSerialized]
    public Dictionary<int, UIFpsMapEditorSelect.CfgFpsMap> _fpsMapDatas;

    public Dictionary<int, UIFpsMapEditorSelect.CfgFpsMap> FpsMapDatas
    {
        get
        {
            if (_fpsMapDatas == null || _fpsMapDatas.Count == 0)
            {
                UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "Error", "FPS MAP DATA NOT LAODED!!!", UIDialogBtnStat.ok, null);
            }

            return _fpsMapDatas;
        }
    }

    [NonSerialized]
    private List<UIFpsMapEditorSelect.CfgFpsMap> _fpsMapDatasList;
    public List<UIFpsMapEditorSelect.CfgFpsMap> FpsMapDatasList
    {
        get
        {
            if (_fpsMapDatasList == null)
            {
                _fpsMapDatasList = new List<UIFpsMapEditorSelect.CfgFpsMap>();
                foreach (var m in GameManager.Instance._game.FpsMapDatas)
                {
                    _fpsMapDatasList.Add(m.Value);
                }
                _fpsMapDatasList.Sort((x, y) => x.mapID.CompareTo(y.mapID));
            }

            return _fpsMapDatasList;
        }
    }


    private EMFPSTacticDevelopManager _fpsTacticDevelopManager;
    public EMFPSTacticDevelopManager FpsTacticDevelopManager
    {
        get
        {
            if (_fpsTacticDevelopManager == null)
                _fpsTacticDevelopManager = new EMFPSTacticDevelopManager();
            return _fpsTacticDevelopManager;
        }
    }
    
    #endregion

    private EMGameAdvise _gameAdvise;
    public EMGameAdvise GameAdvise
    {
        get
        {
            if (_gameAdvise == null)
                _gameAdvise = new EMGameAdvise();
            return _gameAdvise;
        }
    }

    #region Facility

    public int _facilityLevel;
    public Dictionary<int, int> _roomLevel;

    public int _roomBuilding; //建设中的房间 0home >0建筑 -1无建�??
    public int _roomBuildingDays; //建设剩余天数

    public int GetRoomLevel(int type) { return _roomLevel[type]; }
    public int GetRoomLevel(EMRoomType type) { return _roomLevel[(int)type]; }

    [NonSerialized]
    protected Dictionary<EMRoomAddType, LuaManager.CfgRoomFuncData> _roomFuncData;

    #endregion

    [NonSerialized]
    public static Action teamChangeDelegte;

    [NonSerialized]
    public EMRegenManager _regenManager;

    public EMAchivementManager _achivementManager;
    public EMTutorialManager _tutorialManager;
    public HeroManager _heroManager;
    public EMTacticManager _tacticManager;
    public EMEventManager _worldEventManager;
    public EMStaffManager _staffManager;

    private EMResearchManager __researchManager;
    public EMResearchManager _researchManager
    {
        get
        {
            if (null == __researchManager)
                __researchManager = new EMResearchManager();
            return __researchManager;
        }
    }

    public int communicationTimes { get; private set; }

    private int _teamMemberCount;
    public int TeamMemberCount
    {
        get
        {
            if (_teamMemberCount == 0)
            {
                foreach (var mem in _teamMember)
                {
                    if (mem.Key > _teamMemberCount)
                        _teamMemberCount = mem.Key;
                }
            }

            return _teamMemberCount;
        }
        set
        {
            if (_teamMemberCount == 0)
            {
                foreach (var mem in _teamMember)
                {
                    if (mem.Key > _teamMemberCount)
                        _teamMemberCount = mem.Key;
                }
            }

            _teamMemberCount++;
        }
    }

    public bool _isCloud;

    public int CurrentTeam
    {
        get { return _currentTeam; }
        set
        {
            _currentTeam = value;
        }
    }

    [NonSerialized]
    public static Action CurrentDateChangeDelegte;
    public DateTime CurrentDate
    {
        get { return _currentData; }

        protected set
        {
            _currentData = value;
            if (CurrentDateChangeDelegte != null)
                CurrentDateChangeDelegte();
        }
    }

    public bool IsNewGameFile
    {
        get
        {
            return CurrentDate.Year == 2017 && CurrentDate.DayOfYear <= 20;
        }
    }

    public EMMatch _currentMatch;
    public EMMatch CurrentMatch
    {
        get
        {
            return _currentMatch;
        }

        set
        {
            _currentMatch = value;
        }
    }

    private EMStaff _secretary;
    public EMStaff Secretary
    {
        get
        {
            if(null == _secretary)
            {
                _secretary = new EMStaff();
                _secretary._data = new StaffData();
                _secretary._data.type = EMStaffType.Secretary;
                _secretary._data.head = "secretary_1.png";
                _secretary._data.name = "STRINGS.UI.STAFF.CLUBSECRETARY";
            }
            return _secretary;
        }
    }

    private EMCommunication _communication;
    public EMCommunication Communication
    {
        get
        {
            if(null == _communication)
            {
                _communication = new EMCommunication();
            }

            return _communication;
        }
    }

    #region 创建

    public EMGame(NewGameData newData)
    {
        _newData = newData;
        _isCloud = newData.cloud;
        _tutorial = newData.tutorial;
    }

    ~EMGame()
    {
        Debug.Log("Destory EMGame");
    }

    public void InitGame(NewGameData newData)
    {
        _startDate = new DateTime(2017, 1, 19);
        CurrentDate = new DateTime(2017, 1, 19);
        _playerClubId = 0;
        _currentTeam = 0;
        _facilityLevel = 1;

        _roomLevel = new Dictionary<int, int>();
        _roomLevel.Add((int)EMRoomType.Home, 1);
        for (int i = 0; i < LuaManager.Instance._cfgFacilityData[0].room.Length; i++)
        {
            _roomLevel.Add((int)Enum.Parse(typeof(EMRoomType), LuaManager.Instance._cfgFacilityData[0].room[i]), LuaManager.Instance._cfgFacilityData[0].roomLevel[i]);
        }
        foreach (var room in LuaManager.Instance._cfgRoomData)
        {
            if (!_roomLevel.ContainsKey(room.Key))
            {
                _roomLevel.Add(room.Key, 0);
            }
        }

        _roomBuilding = 0;
        _roomBuildingDays = 0;

        _finance = new EMFinance(newData.financeLevel);

        _tutorialManager = new EMTutorialManager();
        _tutorialManager.Init();

        _cup = EMCup.GenerateCup(newData.gameType);

        _club = new Dictionary<int, EMClub>();
        _competition = new Dictionary<int, EMCompetition>();
        _team = new Dictionary<int, EMTeam>();
        _teamMember = new Dictionary<int, EMTeamMember>();
        _staff = new Dictionary<int, EMStaff>();
 
        _gameDataName = DateTime.Now.ToString("yyyy-MM-dd") + " (" + newData.clubName + ")";

        Debug.Log("time:" + Time.realtimeSinceStartup.ToString());

        _regenManager = new EMRegenManager();
        _regenManager.Start();

        _achivementManager = new EMAchivementManager();
        _achivementManager.Init();

        _heroManager = new HeroManager();
        _heroManager.Init();
    }

    public IEnumerator InitGameData(NewGameData newData)
    {
        _transferManager.NewGame(newData.gameType);

        #region  战队，队员和俱乐�?? 固定配置�??

        _club = CreateClub();
        CreateFixedStaff();
        //_teamMember = CreateTeamMember(newData.gameType);

        yield return new WaitForSeconds(0.2f);
        GameManager.Instance._newGameProcess = 20;
        foreach (var t in _teamMember)
        {
            TeamMemberRandomTemplate memberTemplate = _regenManager._teamMemberTemplate[t.Value._data.dataRandomId];
            //t.Value._data.InitData(memberTemplate);
            t.Value._contractStatus = ContractStatus.Retired;
        }

        #endregion

        #region 赛事

        _competition = CreateCompetition(newData.gameType);

        //5根据赛事补充不在配置文件中的战队，队员和俱乐部生成游戏的初始数据
        int process = 0;
        foreach (var competition in _competition)
        {
            GameManager.Instance._newGameProcess = 20 + process++;
            yield return new WaitForSeconds(0.5f);

            CfgCompetition _const = competition.Value.Const;

            for (int i = 0; i < _const.teamCount; i++)
            {
                int index = i;
                int teamTemplateId = 0;
                if (index < _const.randomTeams.Length)
                    teamTemplateId = _const.randomTeams[index];
                else teamTemplateId = _const.randomTeams[_const.randomTeams.Length - 1];

                EMTeam team = _regenManager.CreateTeam(_const.game, teamTemplateId);
                _team.Add(team._data.id, team);
                _const.teams[i] = team._data.id;

                EMClub club = GetClub(_const.fixedClubs[index]);
                team._data.clubId = club._data.id;

                foreach (var t in club._data.teams)
                {
                    if (GetTeam(t)._data.game == team._data.game)
                    {
                        Utility.LogError("联赛配置表错�?? club already has the team.");
                    }
                }
                club._data.teams.Add(team._data.id);
            }

            //Debug.Log("time1:" + Time.realtimeSinceStartup.ToString());
            //Init All Team
            for (int teamIndex=0; teamIndex < _const.teamCount; teamIndex++)
            {
                int teamid = _const.teams[teamIndex];
                EMTeam t = _team[teamid];

                //创建随机队员
                if (t._data.fixedMembers != null)
                {
                    for (int ti = 0; ti < t._data.fixedMembers.Length; ti++)
                    {
                        if (ti < t._data.members.Count)
                        {
                            EMTeamMember member = GetTeamMember(t._data.fixedMembers[ti]);
                            if (member._data.teamId == 0)
                            {
                                t._data.members[ti] = t._data.fixedMembers[ti];
                            }
                            else
                            {
                                Utility.LogError("member already has team.");
                            }
                        }

                        else break;
                    }
                }

                int beginIndex = 0;
                if (t._data.fixedMembers != null)
                {
                    beginIndex = t._data.fixedMembers.Length;
                }

                for (int ti = beginIndex; ti < t._data.members.Count; ti++)
                {
                    int index = ti - beginIndex;

                    int teamMemberTemplateId = 0;
                    if (index < t._data.randomMembers.Length)
                        teamMemberTemplateId = t._data.randomMembers[index];
                    else teamMemberTemplateId = t._data.randomMembers[t._data.randomMembers.Length - 1];

                    EMTeamMember member = _regenManager.CreateTeamMember(_const.game, _const.division, teamMemberTemplateId);
                    t._data.members[ti] = member._data.id;
                }

                foreach (var memberId in t._data.members)
                {
                    EMTeamMember m = GetTeamMember(memberId);
                    m._data.teamId = t._data.id;
                    m.NewContractPlayer();
                }

                if (newData.gameType == EMGameType.MOBA)
                {
                    //俱乐部商谈资�?
                    t.GetClub().InitCommunication(_const.clubCommunication[teamIndex], _const.level);
                }
            }

            if (newData.gameType == EMGameType.MOBA)
                ResetAIClubCamp(competition.Value);
            //Debug.Log("time2:" + Time.realtimeSinceStartup.ToString());
        }

        #endregion

        #region 初始化俱乐部

        foreach (var c in _club)
        {
            if (c.Value._data.teams == null)
                continue;

            foreach(var teamid in c.Value._data.teams)
            {
                if (!_team.ContainsKey(teamid))
                    continue;

                EMTeam team = _team[teamid];

                foreach(var memeberId in team._data.members)
                {
                    if (!_teamMember.ContainsKey(memeberId))
                        continue;

                    EMTeamMember member = _teamMember[memeberId];
                    member.InitNation(c.Value._data.nation);
                }
            }
        }

        #endregion

        /* SponsorManager.Instance.Continue();
         _transferManager.Continue();
         PeripheralProductManager.Instance.SendPeripheralProduct();*/

        #region 游戏自定义的选手

        foreach (var p in LuaManager.Instance._customPlayers)
        {
            EMClub club = GetClub(p.clubID);
            if (club != null)
            {
                EMTeam team = club.mainTeam;
                if (team == null)
                    continue;

                team.UpdateFirstLineup();
                List<EMTeamMember> members = team.GetAllTeamMember();
                for (int i = 0; i < members.Count; i++)
                {
                    if (team._data.game == p.game && members[i]._data.position[0] == p.position)
                    {
                        members[i].InitCustomPlayer(p);
                        break;
                    }
                }
            }
        }

        #endregion

        #region 联赛MOD

        if (SteamManager.Initialized)
        {
            SteamManager.Instance.ModManager.ModLoader.GetTeamAndMemberModData();
        }
        else if (WeGameManager.Initialized)
        {
            WeGameManager.Instance.ModManager.ModLoader.GetTeamAndMemberModData();
        }

        #endregion

       
    }

    public void InitGameMapData(EMGameType gameType)
    {
        if(gameType == EMGameType.FPS)
        {

            string dataPath = GameConst.GameFpsMapDataFilePath;
            string dataPathDir = GameConst.GameFpsMapDataFilePath;
            dataPath = Path.Combine(dataPath, "CfgFpsMap.lua").Replace('/'
                   , Path.DirectorySeparatorChar);


            FileInfo fpsMapLuaFile = null;
            if (SteamManager.Initialized)
            {
                fpsMapLuaFile = SteamManager.Instance.ModManager.ModLoader.GetMapLuaFile( ModMapFileInfo.MapType.FpsMap);
                if(fpsMapLuaFile!=null)
                {
                    dataPath = fpsMapLuaFile.FullName;
                    dataPathDir = fpsMapLuaFile.DirectoryName;
                }
            }

            string str = null;
            if (File.Exists(dataPath))
            {
                str = File.ReadAllText(dataPath);
            }

            LuaManager.Instance.DoString(str);

            LuaTable cfgfpsmap = LuaManager.Instance.GetTable("CfgFpsMap");
            _fpsMapDatas = new Dictionary<int, UIFpsMapEditorSelect.CfgFpsMap>();
            if (cfgfpsmap != null)
            {
                for (int id = 1; id <= cfgfpsmap.Length; id++)
                {
                    LuaTable mapcfg = (LuaTable)cfgfpsmap[id];
                    if (mapcfg == null)
                        continue;

                    UIFpsMapEditorSelect.CfgFpsMap data = new UIFpsMapEditorSelect.CfgFpsMap();
                    data.LoadCfg(mapcfg);

                    data.mapData = new CSMap(data.xUnit, data.yUnit);

                    string mapDataPath = Path.Combine(dataPathDir, data.mapDataName).Replace('/'
                    , Path.DirectorySeparatorChar);

                    if (File.Exists(mapDataPath))
                    {
                        CSMap mapdata = CSMap.LoadMapData(dataPathDir, data.mapDataName);
                        mapdata.Init();

                        if (mapdata._xUnit == data.xUnit && mapdata._yUnit == data.yUnit)
                        {
                            data.mapData = mapdata;
                        }
                    }

                    _fpsMapDatas.Add(data.mapID, data);

                    string path = Path.Combine(dataPathDir, data.mapImageName).Replace('/'
                           , Path.DirectorySeparatorChar);
                    string fileName = "file://" + path;

                    WWW www = new WWW(fileName);
                    while (!www.isDone)
                    {

                    }

                    if (www.error == null && null != www.texture)
                    {
                        Sprite sp = Sprite.Create(www.texture, new Rect(0, 0, www.texture.width - 1, www.texture.height - 1), Vector2.zero);
                        data.mapSprite = sp;
                    }
                }

                cfgfpsmap.Dispose(true);
            }
        }

    }

    public void InitEarlyPlayerData()
    {
        //foreach (var competition in _competition)
        //{
        //    competition.Value.Continue(CurrentDate);
        //}

        ////赛季生成�?? 刷新选手的赛季信�??
        //foreach (var member in _teamMember)
        //{
        //    member.Value.TeamChanged();
        //}

        _staffManager = new EMStaffManager();
        _staffManager.Init();
    }

    public void InitPlayerData(int leagueLevel)
    {
        if (null != _AIMembersID)
        {
            foreach (var item in _AIMembersID)
            {
                //GetTeamMember(item).Retire(false, false);
                _teamMember.Remove(item);
            }
        }

        foreach (var competition in _competition)
        {
            competition.Value.Continue(CurrentDate);
        }

        //赛季生成�?? 刷新选手的赛季信�??
        foreach (var member in _teamMember)
        {
            member.Value.TeamChanged();
        }

        EMTeam team = GetPlayerTeam();
        for (int j = 0; j < team._data.members.Count; j++)
        {
            EMTeamMember member = GetTeamMember(team._data.members[j]);

            //削弱玩家战队的实�??
            //for (int k = 0; k < member._data.ability.Length; k++)
            //{
            //    member._data.ability[k] *= 0.9f;
            //}

            //修正队内关系(选手相�?)
            if (j != 0)
            {
                float personality = GetTeamMember(team._data.members[0])._data.personality;
                member._data.personality = personality + Utility.Random(GameManager.Instance._random, -18f, 18f);
                if (member._data.personality > 150) member._data.personality -= 150;
                if (member._data.personality < 0) member._data.personality += 150;
            }

            //刷新队内选手关系�??
            foreach (var m in team._data.members)
            {
                if (m != member._data.id)
                {
                    EMTeamMember teammate = GetTeamMember(m);
                    teammate.ResetRelationValue(member);
                    member.ResetRelationValue(teammate);
                }
            }

            //修正(或删�??)初始选手不合理队伍要�??
            List<int> newTeamClaim = new List<int>();
            for (int k = 0; k < member._data.teamClaim.Length; k++)
            {
                if (LuaManager.Instance.GetTeamMemberClaim(member._data.teamClaim[k]).type != EMTeamMemberClaimType.TeamMember) //剔除队友类要�??
                {
                    newTeamClaim.Add(member._data.teamClaim[k]);
                }
            }
            member._data.teamClaim = newTeamClaim.ToArray();
        }

        #region 玩家数据生成
        //重置商谈资源
        if (gameType != EMGameType.FPS)
            GetPlayerClub().ResetCommunication();

        #endregion

        _tacticManager = new EMTacticManager();
        _tacticManager.Init();

        //开始新赛季后刷新转会期交易名单
        _transferManager.NewSeason(19, true);

        _trainingManager.NewGame();
        _sponsorManager.NewGame(_newData);

        _peripheralProductManager.NewGame();
        _mediaPublicityManager.NewGame();

        //生成自由选手市场
        InitFreeMembers(_newData.gameType, leagueLevel);
        
        if(modSecretary!=null)
        {
            if(!string.IsNullOrEmpty(modSecretary.name))
                Secretary._data.name = modSecretary.name;
            Secretary._data.nation = modSecretary.nation;
            if (!string.IsNullOrEmpty(modSecretary.head))
                Secretary._data.head = modSecretary.head;
        }

        communicationTimes = LuaManager.Instance.tradeTimesLimitPerWeek;

        #region 联赛MOD

        if (SteamManager.Initialized)
        {
            SteamManager.Instance.ModManager.ModLoader.GetTeamAndMemberModData(_newData);
        }
        else if (WeGameManager.Initialized)
        {
            WeGameManager.Instance.ModManager.ModLoader.GetTeamAndMemberModData(_newData);
        }

        #endregion

        DisposeClubMod();
    }

    [NonSerialized]
    private EMClub _oldClub = null, _newClub = null;
    [NonSerialized]
    private int _teamID;
    [NonSerialized]
    private List<int> _playerMembersID, _AIMembersID;
    [NonSerialized]
    ClubData modClubData = null;
    [NonSerialized]
    List<ModDataTeamMember> modTeammembers = null;
    [NonSerialized]
    public StaffData modCoach = null;
    [NonSerialized]
    public StaffData modObserver = null;
    [NonSerialized]
    StaffData modSecretary = null;

    void DisposeClubMod()
    {
        modClubData = null;
        modTeammembers = null;
        modCoach = null;
        modObserver = null;
        modSecretary = null;
    }

    public bool IsModCreateTeammember()
    {
        if (modTeammembers != null && modTeammembers.Count > 0)
            return true;
        return false;
    }

    public void SelectClubMod(ClubData clubData, List<ModDataTeamMember> membersData, StaffData coachData, StaffData observerData, StaffData secretaryData)
    {
        modClubData = clubData;
        modTeammembers = membersData;
        modCoach = coachData;
        modObserver = observerData;
        modSecretary = secretaryData;
    }

    public void ResetPlayerCompetitionData()
    {
        if (null != _oldClub) //还原
        {
            if(!_oldClub._data.teams.Contains(_teamID))
                _oldClub._data.teams.Add(_teamID);
            EMTeam team = GetTeam(_teamID);
            team._data.clubId = _oldClub._data.id;
            team._data.members = Utility.Clone(_AIMembersID);
        }
    }

    public void InitPlayerCompetitionData(EMDivision division, int level)
    {
        ResetPlayerCompetitionData();

        _newData.leagueLevel = level;

        EMCompetition cp = GetCompetition(level, _newData.gameType, division);

        //插入到这个联赛中替换一只队�??,但是不能随意替换
        _oldClub = GetClub(cp.Const.fixedClubs[LuaManager.Instance.GetInitialClubPool()[level - 1] - 1]);
        if (null == _newClub)
        {
            _newClub = _oldClub.Clone() as EMClub;
            _newClub._data.id = int.MaxValue;
            _club.Add(int.MaxValue, _newClub);
            _playerClubId = int.MaxValue;
        }

        if(null != modClubData)
        {
            if(!string.IsNullOrEmpty(modClubData.name))
                _newClub._data.name = modClubData.name;
            else
                _newClub._data.name = _newData.clubName;
            if(!string.IsNullOrEmpty(modClubData.founded))
                _newClub._data.founded = modClubData.founded;
            _newClub._data.nation = modClubData.nation;
            if(!string.IsNullOrEmpty(modClubData.region))
                _newClub._data.region = modClubData.region;
            else
                _newClub._data.region = _newData.region;
            if (!string.IsNullOrEmpty(modClubData.figure))
                _newClub._data.figure = modClubData.figure;
            else
                _newClub._data.figure = _newData.clubIconFigure;
        }
        else
        {
            _newClub._data.name = _newData.clubName;
            _newClub._data.figure = _newData.clubIconFigure;
            _newClub._data.nation = _newData.nation;
            _newClub._data.region = _newData.region;
        }

        for (int i = _oldClub._data.teams.Count - 1; i >= 0; i--)
        {
            EMTeam team = _team[_oldClub._data.teams[i]];

            if (team._data.game == _newData.gameType)
            {
                _teamID = team._data.id;
                _AIMembersID = Utility.Clone(team._data.members);
                _oldClub._data.teams.RemoveAt(i);
                team._data.clubId = _newClub._data.id;

                if (null == _playerMembersID)
                {
                    _playerMembersID = new List<int>();

                    int startTeammemberCount = 5;
                    if (modTeammembers != null)
                    {
                        if (modTeammembers.Count > 5)
                        {
                            startTeammemberCount = modTeammembers.Count;
                        }
                    }

                    for (int j = 0; j < startTeammemberCount; j++)
                    {
                        if (j >= _AIMembersID.Count)
                            break;

                        EMTeamMember member = _regenManager.CreateTeamMember(_newData.gameType, _newData.division, GetTeamMember(_AIMembersID[j])._data.dataRandomId);

                        if (null != modTeammembers && j < modTeammembers.Count)
                        {
                            member._data.nation = modTeammembers[j].nation;
                            member._data.firstName = modTeammembers[j].firstName;
                            member._data.lastName = modTeammembers[j].lastName;
                            member._data.nickName = modTeammembers[j].nickName;
                            member._data.birth = modTeammembers[j].birth;
                            member._data.region = modTeammembers[j].region;
                            member._data.customfigure = modTeammembers[j].customfigure;

                            //position
                            if (j >= 5)
                            {
                                if (member._data.game == EMGameType.MOBA)
                                {
                                    if (modTeammembers[j].position != null && Enum.IsDefined(typeof(EMGamePositionMoba), modTeammembers[j].position))
                                    {
                                        member._data.position = new string[1] { modTeammembers[j].position };
                                    }
                                    else if (modTeammembers[j].position != null && !Enum.IsDefined(typeof(EMGamePositionMoba), modTeammembers[j].position))
                                    {
                                        member._data.position = new string[1] { ((EMGamePositionMoba)(j % 5)).ToString() };
                                    }
                                }
                                else if (member._data.game == EMGameType.FPS)
                                {
                                    if (modTeammembers[j].position != null && Enum.IsDefined(typeof(EMGamePositionFPS), modTeammembers[j].position))
                                    {
                                        member._data.position = new string[1] { modTeammembers[j].position };
                                    }
                                    else if (modTeammembers[j].position != null && !Enum.IsDefined(typeof(EMGamePositionFPS), modTeammembers[j].position))
                                    {
                                        member._data.position = new string[1] { ((EMGamePositionFPS)(j % 5)).ToString() };
                                    }
                                }
                            }
                            else
                            {
                                if (member._data.game == EMGameType.MOBA)
                                {
                                    member._data.position = new string[1] { ((EMGamePositionMoba)(j % 5)).ToString() };
                                }
                                else if (member._data.game == EMGameType.FPS)
                                {
                                    member._data.position = new string[1] { ((EMGamePositionFPS)(j % 5)).ToString() };
                                }
                            }
                               
                            member._data.SetName(modTeammembers[j].firstName, modTeammembers[j].lastName, modTeammembers[j].nickName);

                            //ability
                            if (modTeammembers[j].ability!=null)
                            {
                                for (int aindex = 0; aindex < modTeammembers[j].ability.Length; aindex++)
                                {
                                    if (aindex < member._data.abilityNew.Length)
                                        member._data.abilityNew[aindex] = (float)modTeammembers[j].ability[aindex];
                                }
                            }

                            //potential
                            if (modTeammembers[j].potential != 0)
                            {
                                member._data.potential = modTeammembers[j].potential * member._data.abilityNew.Length;
                                EMRegenManager.PotentialClaimReset(_regenManager._teamMemberTemplate[member._data.dataRandomId], ref member._data);
                            }

                            //skillLimit
                            if (modTeammembers[j].skillLimit != 0)
                                member._data.skillLimit = modTeammembers[j].skillLimit;
                          
                            //skill
                            if (member._data.game == EMGameType.MOBA && modTeammembers[j].heroID != null && modTeammembers[j].heroLevel!=null)
                            {
                                member.skills.Clear();

                                for (int heroIndex = 0; heroIndex < modTeammembers[j].heroID.Length; heroIndex++)
                                {
                                    if (heroIndex >= modTeammembers[j].heroLevel.Length)
                                        break;

                                    int skillLevel = modTeammembers[j].heroLevel[heroIndex];
                                    int heroID = modTeammembers[j].heroID[heroIndex];

                                    LuaManager.CfgChampions champions = LuaManager.Instance._cfgGetHeroData(heroID);

                                    if (champions == null)
                                        continue;

                                    EMCharacter character = (EMCharacter)Enum.Parse(typeof(EMCharacter), champions.role[0]);
                                    System.Random random = new System.Random();
                                    List<EMMobaSkillType> skillTypes = LuaManager.Instance.GetMobaMobaSkillTypeByHeroCharacter(character.ToString());
                                    if (skillTypes.Count > 0)
                                    {
                                        EMMobaSkillType skillType = skillTypes[Utility.Random(random, 0, skillTypes.Count)];
                                        List<int> skillEffects = LuaManager.Instance.GetAvaliableSkillEffectBySkillType(skillType);
                                        member.AddSkill(skillType, skillLevel, skillEffects[Utility.Random(random, 0, skillEffects.Count)], heroID, character);
                                    }
                                }
                            }

                        }
                        else
                        {
                            member.InitNation(_newData.nation);
                        }

                        member.AddExperience(-member.experienceCurrent + 5);

                        _playerMembersID.Add(member._data.id);
                    }
                }

                team._data.members = Utility.Clone(_playerMembersID);
            }
        }

        _newClub._data.teams = new List<int>();
        _newClub._data.teams.Add(_teamID);

        foreach (var m in _playerMembersID)
        {
            EMTeamMember member = GetTeamMember(m);
            //.TransferToTeam(_teamID, 2);
            member._data.teamId = _teamID;
            member._contracts.Clear();
            member.NewContractPlayer(2);
        }
    }

    public void ClearGameData()
    {
        //删除没用的俱乐部
        List<int> deleteId = new List<int>();
        foreach (var c in _club)
        {
            if (c.Value._data.teams.Count == 0)
            {
                deleteId.Add(c.Key);
            }
        }

        foreach (var dc in deleteId)
        {
            _club.Remove(dc);
        }

    }

    public void LoadGame()
    {
        /*LuaManager.Instance.DoFile("CfgTeamMember.lua");

          foreach (var competition in _competition)
          {
              competition.Value.Const.BuildRegularGameSchedule();
          }

          foreach (var competition in _competition)
          {
              competition.Value.Const.BuildRelegationGameSchedule();
          }

          foreach (var competition in _competition)
          {
              competition.Value.Const.LoadMatches();
          }*/
    }

    #endregion 

    #region Load Lua Config

    Dictionary<int, EMCompetition> CreateCompetition(EMGameType type)
    {
        Dictionary<int, EMCompetition> cps = new Dictionary<int, EMCompetition>();
        foreach (var competition in LuaManager.Instance._cfgEMSeason)
        {
            if (competition.Value.game != type)            //只生成同game类型联赛
                continue;

            EMCompetition cp = new EMCompetition();
            cp.competitionId = competition.Key;
            cps.Add(cp.competitionId, cp);
        }
        return cps;
    }

    Dictionary<int , DLeague> CreateLeague()
    {
        Dictionary<int, DLeague> leagues = new Dictionary<int, DLeague>();
        foreach (var competition in LuaManager.Instance._cfgEMSeason)
        {
            DLeague l = new DLeague();
            l.competitionId = competition.Key;
            leagues.Add(l.competitionId, l);
        }
        return leagues;
    }

    Dictionary<int, EMClub> CreateClub()
    {
        LuaManager.Instance.DoFile("CfgClub.lua");

        LuaDictTable clubs = LuaManager.Instance.GetTable("CfgClub").ToDictTable();
        Dictionary<int, EMClub> c = new Dictionary<int, EMClub>();
        foreach (var club in clubs)
        {
            LuaTable clubTable = club.Value as LuaTable;

            int clubKey = Convert.ToInt32(clubTable["id"]);

            if (_club.ContainsKey(clubKey))
            {
                Utility.LogError("LoadClubCfg => _club has the same key.");
                continue;
            }

            EMClub b = new EMClub();
            b.LoadCfg(clubTable);
            c.Add(clubKey, b);
        }

        return c;
    }

    Dictionary<int, EMTeamMember> CreateTeamMember(EMGameType type)
    {
        Dictionary<int, EMTeamMember> m = new Dictionary<int, EMTeamMember>();
        LuaDictTable members = LuaManager.Instance.GetTable("CfgTeamMember").ToDictTable();

        foreach (var member in members)
        {
            LuaTable memberTable = (LuaTable)member.Value;
            int memberId = Convert.ToInt32(memberTable["id"]);

            if(_teamMember.ContainsKey(memberId))
            {
                DebugManager.DebugError("LoadTeamMemberCfg => _teamMember has the same key.");
                continue;
            }

            EMTeamMember tm = new EMTeamMember();
            tm.freeAgentRecyleTime = UnityEngine.Random.Range(30, 90);//选手生成时随机一个回收时长�?
            tm._data.LoadCfg(memberTable);
            if(tm._data.game == type)
                m.Add(memberId, tm);
        }

        return m;
    }

    public void CreateFixedStaff()
    {
        EMGameType type = _newData.gameType;
        LuaDictTable staffs = LuaManager.Instance.GetTable("CfgStaff").ToDictTable();
        foreach (var s in staffs)
        {
            LuaTable staffTable = (LuaTable)s.Value;
            if (staffTable["game"].Equals(type.ToString()))
            {
                EMStaff newStaff = _regenManager.CreateStaff(type, (int)((double)staffTable["dataRandomId"]));
                _staff.Remove(newStaff._data.id);
                newStaff._data.id = int.Parse(staffTable["id"].ToString());
                _staff.Add(newStaff._data.id, newStaff);
                if (!string.IsNullOrEmpty(staffTable["name"].ToString()))
                    newStaff._data.name = staffTable["name"].ToString();
                if (!string.IsNullOrEmpty(staffTable["birth"].ToString()))
                {
                    newStaff._data.birth = staffTable["birth"].ToString();
                }
                if (!string.IsNullOrEmpty(staffTable["nation"].ToString()))
                    newStaff._data.nation = (EMNation)Enum.Parse(typeof(EMNation), staffTable["nation"].ToString());
                if (!string.IsNullOrEmpty(staffTable["region"].ToString()))
                    newStaff._data.region = staffTable["region"].ToString();
                if (!string.IsNullOrEmpty(staffTable["headIcon"].ToString()))
                    newStaff._data.head = staffTable["headIcon"].ToString();
            }
        }
    }

    public void RefreshFixedStaff()
    {
        EMGameType type = _newData.gameType;
        LuaDictTable staffs = LuaManager.Instance.GetTable("CfgStaff").ToDictTable();
        foreach (var s in staffs)
        {
            LuaTable staffTable = (LuaTable)s.Value;
            if (staffTable["game"].Equals(type.ToString()))
            {
                int id = int.Parse(staffTable["id"].ToString());
                if (!_staff.ContainsKey(id))
                {
                    EMStaff newStaff = _regenManager.CreateStaff(type, (int)((double)staffTable["dataRandomId"]));
                    _staff.Remove(newStaff._data.id);
                    newStaff._data.id = id;
                    _staff.Add(newStaff._data.id, newStaff);
                    if (!string.IsNullOrEmpty(staffTable["name"].ToString()))
                        newStaff._data.name = staffTable["name"].ToString();
                    if (!string.IsNullOrEmpty(staffTable["birth"].ToString()))
                    {
                        newStaff._data.birth = staffTable["birth"].ToString();
                    }
                    if (!string.IsNullOrEmpty(staffTable["nation"].ToString()))
                        newStaff._data.nation = (EMNation)Enum.Parse(typeof(EMNation), staffTable["nation"].ToString());
                    if (!string.IsNullOrEmpty(staffTable["region"].ToString()))
                        newStaff._data.region = staffTable["region"].ToString();
                    if (!string.IsNullOrEmpty(staffTable["headIcon"].ToString()))
                        newStaff._data.head = staffTable["headIcon"].ToString();
                }
            }
        }
    }

    public void InitFreeMembers(EMGameType type, int level)
    {
        //for (int i = 1; i <= 4; i++) //4级联�??
        //{
        //    for (int j = 0; j < 10; j++) //每级联赛生成10个自由选手
        //    {
        //        CreateFreeMember(type, i);
        //    }
        //}

        for (int j = 0; j < 5; j++) //乙级联赛生成5个自由选手
        {
            EMTeamMember m = CreateFreeMember(type, level, true);
            m.AddKnowledge(1, 1);
            m._bySeeked = true;
        }
    }

    /// <summary>
    /// 生成自由选手
    /// </summary>
    /// <param name="type"></param>
    /// <param name="level"></param>
    /// <param name="special">是否是特价的</param>
    /// <returns></returns>
    public EMTeamMember CreateFreeMember(EMGameType type, int level, bool special = false)
    {
        List<EMDivision> div = new List<EMDivision>();
        if(type == EMGameType.FPS)
        {
            div.Add(EMDivision.AFME);
            div.Add(EMDivision.NASA);
            div.Add(EMDivision.AS);
            div.Add(EMDivision.EU);
        }
        else if(type == EMGameType.MOBA)
        {
            div.Add(EMDivision.WC);
            div.Add(EMDivision.EU);
            div.Add(EMDivision.NA);
        }

        //string[] divisionTypes = Enum.GetNames(typeof(EMDivision));
        EMDivision division = div[Utility.Random(GameManager.Instance._random, 0, div.Count)]; //随机赛区

        List<LuaManager.CfgFreeMemberRandom> cfgFreeMemberRandoms;
        if (!special) //正常自由选手
            cfgFreeMemberRandoms = LuaManager.Instance.GetFreeCfgTeamMember(type, level);
        else //免费自由选手
            cfgFreeMemberRandoms = LuaManager.Instance.GetFreeCfgTeamMember(type, 0);

        float totalWeight = 0;
        for(int i=0;i< cfgFreeMemberRandoms.Count;i++)
        {
            totalWeight += cfgFreeMemberRandoms[i].weight;
        }

        float r = Utility.Random(GameManager.Instance._random, 0, totalWeight);

        totalWeight = 0;
        int templateId = cfgFreeMemberRandoms[0].dataRandomId;
        for (int i = 0; i < cfgFreeMemberRandoms.Count; i++)
        {
            totalWeight += cfgFreeMemberRandoms[i].weight;
            if (r < totalWeight)
            {
                templateId = cfgFreeMemberRandoms[i].dataRandomId;
                break;
            }
        }

        //int templateId = cfgFreeMemberRandoms[Utility.Random(GameManager.Instance._random, 0, cfgFreeMemberRandoms.Count)].dataRandomId; //随机模板

        EMTeamMember member = _regenManager.CreateTeamMember(type, division, templateId);
        member.leagueLevel = level;
        member._contractStatus = ContractStatus.FreeAgent;
        return member;
    }

    #endregion

    #region  模拟

    public void Continue()
    {
#if UNITY_EDITOR
        //_emailManager.SendMoralission(null, true, null, null);
        //_emailManager.SendCharacterMission(null, 1);
        //_emailManager.SendMoodMission(null, true, null, null);

        //_emailManager.SendContractTomorrowOver(GetPlayerTeam().GetAllTeamMember()[0]);
        //_emailManager.SendContractOver(GetPlayerTeam().GetAllTeamMember()[0]);
        //_emailManager.SendContractEndRemind(GetPlayerTeam().GetAllTeamMember()[0]);

        //_emailManager.SendBreakUP();
        //_emailManager.SendGameOver();
        //_emailManager.SendMonthReport();
        //_emailManager.SendMonthMaintenanceFee();


        ////_emailManager.OnSeasonEndSponsorPrizes(1, 1);
        ////_emailManager.SendLeagueSponsorMoney();

        //foreach (var s in _staff)
        //{
        //    _emailManager.SendStaffJoined(s.Value);

        //    List<EMTeamMember> members = GetPlayerTeam().GetAllTeamMember();
        //    List<int> mID = new List<int>();
        //    foreach (var m in members)
        //        mID.Add(m._data.id);

        //    //_emailManager.SendFindFreeMemberList(s.Value, mID);
        //    //_emailManager.SendTransferWindowOpen();
        //    //_emailManager.SendRecentTransfers(mID);
        //    //_emailManager.SendStaffRecruitResult(new List<int>() { s.Value._data.id });
        //    int seasonID = GameManager.Instance._game._last3CompetionData[GameManager.Instance._game._last3CompetionData.Count - 1].EMSeasonId;
        //    TransferHistoryData transferData = new TransferHistoryData(seasonID, GameManager.Instance._game.CurrentDate, members[0]._data.id, members[0].GetTeam()._data.id, members[0].GetTeam()._data.id, 10000);
        //    List<TransferHistoryData> datas = new List<TransferHistoryData>();
        //    datas.Add(transferData);

        //    _emailManager.SendPlayerSale(datas);
        //    _emailManager.SendMemberJoined(members[0]);

        //    break;
        //}

#endif

        bool canNextDay = true;

        if (GameManager.Instance._game._dialogEventManager._dialogEvents.Count > 0)
        {
            UIManager.Instance.ClearStackUI();
            UIManager.Instance.Command(UIOperation.Show, UIModelName.GameAdvise, UIManager.CanvasType.normal);

            UIGameAdvise gameAdivse = (UIManager.Instance.GetUI(UIModelName.GameAdvise) as UIGameAdvise);
            if (gameAdivse != null)
            {
                for (int i = 0; i < gameAdivse._playerAdvises.Count; i++)
                {
                    if (!gameAdivse._playerAdvises[i].gameObject.activeSelf)
                        continue;

                    if (gameAdivse._playerAdvises[i].Advise._adviseType == EMGameAdvise.AdviseType.PlayerDialog &&
                        gameAdivse._playerAdvises[i].Member._data.id == GameManager.Instance._game._dialogEventManager._dialogEvents[0].senderID)
                    {
                        gameAdivse._playerAdvises[i].ShowWarning();
                        break;
                    }
                }
                return;
            }
        }

        // 0.邮件处理 
        if (_emailManager.GetEmailUnreadCount() > 0)
        {
            (UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal) as UIGameMain).OpenEmail();
            return;
        }

        //模拟暂定 1.有必须回复的邮件
        if (GameManager.Instance._game._emailManager.GetEmaiUnRespondCount() > 0)
        {
            (UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal) as UIGameMain).OpenEmail();
            return;
        }

        if (GameManager.Instance._game.GetPlayerTeam()._data.members.Count < 5) //队伍人数不足五人 无法继续
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Transfer, UIManager.CanvasType.normal);
            //UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"word.warning", "word.teammembernotenough", UIDialogBtnStat.ok, null);
            UIManager.Instance.ShowHint("STRINGS.UI.GAMEMAIN.TEAMMEMBERNOTENOUGH",  (UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal) as UIGameMain)._btnContinue.gameObject);
            return;
        }

        //模拟暂定 2.今天比赛
        if (GameManager.Instance._simPlayMatch)
        {
            DateTime CurrentDate = GameManager.Instance._game.CurrentDate;
            EMMatch match = GameManager.Instance._game.GetPlayerTeamMatch(CurrentDate);
            if (match != null)
            {
                UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.PerGame, UIManager.CanvasType.normal, match,true);
                return;
            }
        }

        //1.到明�??
        if (canNextDay)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.NextDay, UIManager.CanvasType.top);
        }

    }

    public bool SimSponsor()
    {
       _sponsorManager.Continue();
        return true;
    }

    public bool SimFalicity()
    {
        DateTime date = GameManager.Instance._game.CurrentDate;

        if (GameManager.Instance._game._roomBuilding > 0) //建造完�??
        {
            GameManager.Instance._game._roomBuildingDays--;
            if(GameManager.Instance._game._roomBuildingDays <= 0)
            {
                int id = GameManager.Instance._game._roomBuilding;

                if (id == (int)EMRoomType.Home) GameManager.Instance._game._facilityLevel++;

                GameManager.Instance._game._roomLevel[id]++;

                RefreshRoomFuncData();

                GameManager.Instance._game._roomBuilding = 0;
                GameManager.Instance._game._roomBuildingDays = 0;

                //发邮�??
                string title = GameManager.Instance._game._roomLevel[id] == 1 ? "STRINGS.UI.EMAIL.FACILITY.BUILDCOMPLETE" : "STRINGS.UI.EMAIL.FACILITY.UPGRADECOMPLETE";
                GameManager.Instance._game._emailManager.SendFacilityBuildComplete(title, new List<int> { id, GameManager.Instance._game._roomLevel[id] });

                //刷新场景
                FacilityManager3D.Instance.ShowBuild(id);

                bool allRoomFinish = true;
                foreach (var item in _roomLevel)
                {
                    if (item.Key == (int)EMRoomType.Home)
                    {
                        if (item.Value < UIFacility.MaxHomeLevel)
                        {
                            allRoomFinish = false;
                            break;
                        }
                    }
                    else
                    {
                        if (item.Value < UIFacility.MaxLevel)
                        {
                            allRoomFinish = false;
                            break;
                        }
                    }
                }

                if (allRoomFinish)
                {
                    GameManager.Instance._game._achivementManager.UnlockAchievement("achivement005"); //建筑满级
                    GameManager.Instance._achivementManager_Wegame.MakeAchievement("achivement005");//建筑满级
                }
                    
            }
        }

        //每月15号支出设施维护费
        if(date.Day == 15)
        {
            _emailManager.SendMonthMaintenanceFee();
        }

        if(GameManager.Instance._build3D)
        {
            FacilityManager3D.Instance.Continue();
        }

        return true;
    }

    public  bool SimFinance()
    {
        _finance.Continue();
        return true;
    }

    public bool SimPeripheralProduct()
    {
        _peripheralProductManager.Continue();
        return true;
    }

    public bool SimMediaPublicity()
    {
        _mediaPublicityManager.Continue();
        return true;
    }

    public bool SimTraining()
    {
        _trainingManager.Continue();
        return true;
    }

    public bool SimTransfer()
    {
        _transferManager.Continue();
        return true;
    }

    public bool SimTeam()
    {
        foreach (var t in _team)
        {
            t.Value.Continue();
        }
        return true;
    }

    public bool SimTeamMember()
    {
        foreach (var t in _teamMember)
        {
            t.Value.Continue();
        }

        //新队员产�??(自由选手)
        if (_retiredMember.Count > 0)
        {
            int newCount = _retiredMember.Count / 365 + 1;
            while (newCount > 0)
            {
                int retiredKey = 0;
                foreach (var item in _retiredMember)
                {
                    retiredKey = item.Key;
                    break;
                }

                if (retiredKey != 0)
                {
                    //EMTeamMember newMember = GameManager.Instance._game._regenManager.CreateTeamMember(_retiredMember[retiredKey]);
                    //_teamMember.Add(newMember._data.id, newMember);
                    //newMember._contractStatus = ContractStatus.FreeAgent;
                    _retiredMember.Remove(retiredKey);
                }

                newCount--;
            }
        }

        return true;
    }

    public bool SimCompetition()
    {
        foreach (var cp in this._competition)
        {
            cp.Value.Continue(CurrentDate);

            //Sim Communication... Only the club in players competition will continue.
            if(cp.Value.GetCurrentSeason().IsPlayerCompetition())
            {
                foreach (var team in cp.Value.GetCurrentSeason()._teams)
                {
                    if (!IsPlayerTeam(team))
                    {
                        EMClub club = GetTeam(team).GetClub();
                        club.Continue();
                    }
                }
            }
        }

        if (GameManager.Instance._simCup)
        {
            //年初重置杯赛信息 旧存档的杯赛信息会在新一年更�??
            if (CurrentDate.DayOfYear == 1)
            {
                _cup = EMCup.GenerateCup(GetPlayerTeam()._data.game);
            }

            //月初初始化杯�??(第一阶段)并发送报名邮�??
            if (CurrentDate.Day == 1)
            {
                //Initialize Cup
                List<LuaManager.CfgCup> cfgCup = LuaManager.Instance.GetCupsForMonth(CurrentDate);
                List<EMCup> cups = new List<EMCup>();
                for (int i = cfgCup.Count - 1; i >= 0; i--)
                {
                    foreach (var cup in _cup)
                    {
                        if (cup.cupID == cfgCup[i].id)
                        {
                            cup.GenerateCfgData();
                            cup.BuildTeams();
                            if (cup.mustJoin)  //强制参赛的比赛显示报�??
                            {
                                cup.playerJoin = true;
                                cups.Add(cup);
                            }
                            else
                            {
                                //for (int j = 0; j < cfgCup[i].phase[0].Length; j++)
                                //{
                                //    LuaManager.CfgCupPhase cfgPhase = cup.PhaseConst(cfgCup[i].phase[0][j]);
                                //    if (!string.IsNullOrEmpty(cfgPhase.replace)) //可选参赛的比赛显示报名
                                //    {
                                        cups.Add(cup);
                                //        break;
                                //    }
                                //}
                            }
                        }
                    }
                }

                foreach (var cp in this._competition)
                {
                    if (cp.Value.GetCurrentSeason().IsPlayerCompetition())
                    {
                        foreach (var team in cp.Value.GetCurrentSeason()._teams)
                        {
                            if (!IsPlayerTeam(team))
                            {
                                EMClub club = GetTeam(team).GetClub();
                                club.RandomToJoinCup(cups);
                            }
                        }
                    }
                }

                if (cups.Count > 0)
                {
                    GameManager.Instance._game._emailManager.SendCupSingup(cups);
                }
            }


            foreach (var cup in _cup)
            {
                //1.模拟今天的杯�??
                if (cup.isUnderWay(CurrentDate) && cup.inited)
                {
                    //循环�??
                    List<EMMatch> matches = cup.GetTodayMatches(CurrentDate);
                    for (int i = 0; i < matches.Count; i++)
                    {
                        if (matches[i]._cupType == EMCupCompetitionType.RoundRobin || matches[i]._cupType == EMCupCompetitionType.RoundRobinBO2)
                        {
                            if (!GameManager.Instance._simPlayMatch || !GameManager.Instance._game.IsPlayerMatch(matches[i]))
                                matches[i].SimMatch();
                        }
                    }

                    //淘汰�??
                    LuaManager.CfgCup cfgCup = cup.Const;
                    bool createNewPhase = false;
                    int phaseIndex = cup.GetPhaseIndex(CurrentDate, out createNewPhase);
                    if (phaseIndex < cup.phases.Count)
                    {
                        for (int i = 0; i < cup.phases[phaseIndex]._group.Count; i++) //全部�??
                        {
                            if (phaseIndex >= cfgCup.phase.Count)
                                continue;

                            if (i >= cfgCup.phase[phaseIndex].Length)
                                continue;

                            //一轮一轮进�?? 
                            LuaManager.CfgCupPhase cfgPhase = cup.PhaseConst(cfgCup.phase[phaseIndex][i]);
                            if (cfgPhase.type != EMCupCompetitionType.RoundRobin && cfgPhase.type != EMCupCompetitionType.RoundRobinBO2)
                            {
                                for (int j = 0; j < cup.phases[phaseIndex]._group[i]._match.Count; j++)
                                {
                                    for (int k = 0; k < cup.phases[phaseIndex]._group[i]._match[j].Count; k++)
                                    {
                                        EMMatch match = cup.phases[phaseIndex]._group[i]._match[j][k];
                                        if (!match.IsEnd && match._cupType != EMCupCompetitionType.RoundRobin && match._cupType != EMCupCompetitionType.RoundRobinBO2 && match._date.DayOfYear == CurrentDate.DayOfYear)
                                        {
                                            if (null != match._team1CupIndex && match._team1CupIndex.Count > 0)
                                            {
                                                EMMatch target = cup.GetMatchByID(match._team1CupIndex[0]);
                                                if (!target.IsEnd)
                                                    continue;
                                                int teamWin, teamLose;
                                                if (target.Result.scroe[0] > target.Result.scroe[1])
                                                {
                                                    teamWin = target.Team1Id;
                                                    teamLose = target.Team2Id;
                                                }
                                                else
                                                {
                                                    teamWin = target.Team2Id;
                                                    teamLose = target.Team1Id;
                                                }
                                                if (match._team1CupIndex[1] == 0) //win
                                                {
                                                    match._team1IdIndex = teamWin;
                                                }
                                                else
                                                {
                                                    match._team1IdIndex = teamLose;
                                                }
                                            }
                                            if (null != match._team2CupIndex && match._team2CupIndex.Count > 0)
                                            {
                                                EMMatch target = cup.GetMatchByID(match._team2CupIndex[0]);
                                                if (!target.IsEnd)
                                                    continue;
                                                int teamWin, teamLose;
                                                if (target.Result.scroe[0] > target.Result.scroe[1])
                                                {
                                                    teamWin = target.Team1Id;
                                                    teamLose = target.Team2Id;
                                                }
                                                else
                                                {
                                                    teamWin = target.Team2Id;
                                                    teamLose = target.Team1Id;
                                                }
                                                if (match._team2CupIndex[1] == 0) //win
                                                {
                                                    match._team2IdIndex = teamWin;
                                                }
                                                else
                                                {
                                                    match._team2IdIndex = teamLose;
                                                }
                                            }

                                            if (!GameManager.Instance._simPlayMatch || !GameManager.Instance._game.IsPlayerMatch(match))
                                                cup.phases[phaseIndex]._group[i]._match[j][k].SimMatch();
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        Utility.LogError("Cup phase index in out of range! Cup ID :" + cup.Const.id + " phaseIndex : " + phaseIndex);
                    }
                }

                //预告明天的比�??
                if (cup.isFirstDay(CurrentDate.AddDays(1)) && cup.inited)
                {
                    EMCupType type = cup.Const.type;

                    //世界级杯赛开始时AI战队选手士气变为高昂
                    if (type == EMCupType.WORLD)
                    {
                        foreach (var group in cup.phases[0]._group)
                        {
                            foreach (var team in group._team)
                            {
                                EMTeam t = GameManager.Instance._game.GetTeam(team._teamId);
                                if (!t.IsPlayerTeam())
                                {
                                    for (int i = 0; i < 5; i++)
                                    {
                                        if (i < t._data.members.Count)
                                        {
                                            EMTeamMember member = GameManager.Instance._game.GetTeamMember(t._data.members[i]);
                                            if (null != member)
                                                member.AddBaseMorale(10, "");
                                        }
                                    }
                                }
                            }
                        }
                    }

                    //预告洲际级和世界级杯�??
                    if (type == EMCupType.IC || type == EMCupType.WORLD)
                    {
                        //发送大型杯赛预告邮�??
                        _emailManager.SendBigCupStart(cup);
                    }

                    //预告玩家参与的杯�??
                    if (cup.playerJoin)
                    {
                        //发送玩家参加的杯赛预告邮件
                        if (type != EMCupType.IC && type != EMCupType.WORLD)
                            _emailManager.SendBigCupStart(cup);
                        _emailManager.SendSecretaryCupStart(cup);
                    }
                }

                //大型杯赛结束邮件
                if (cup.isLastDay(CurrentDate.AddDays(-1)) && cup.inited)
                {
                    EMCupType type = cup.Const.type;
                    if (type == EMCupType.IC || type == EMCupType.WORLD)
                    {
                        _emailManager.SendBigCupEnd(cup);
                    }

                    if (cup.playerJoin)
                    {
                        if (type != EMCupType.IC && type != EMCupType.WORLD)
                            _emailManager.SendBigCupEnd(cup);
                        _emailManager.SendCupPersonalEnd(cup);


                        ///杯赛冠军检测是否可以获得 额外潜力奖励
                        if (cup.GetMyCupRank() == 1)
                        {
                            List<EmailData.PlayerExtraPotential> emailDatas = new List<EmailData.PlayerExtraPotential>();
                            List<EMTeamMember> members =  GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember();
                            for(int i=0;i< members.Count;i++ )
                            {
                                if (i >= 5)
                                    break;

                                float morale = 0;
                                LuaManager.CfgTeamMemberExtraPotential extraPotential = LuaManager.Instance.GetPlayerExtraPotential(cup.Const.type, members[i].OverallStar, out morale);

                                if (extraPotential != null && (members[i].PotentialIsFull && (members[i].upgradeData.state == MemberUpgradeState.Failed || members[i].upgradeData.level >= members[i]._data.upgradeClaim.Length)))
                                {
                                    EmailData.PlayerExtraPotential p = new EmailData.PlayerExtraPotential();
                                    p.cupID = cup.cupID;
                                    p.memberID = members[i]._data.id;
                                    p.addPotential = extraPotential.potentialAdd;
                                    //p.cost = extraPotential.cost;
                                    emailDatas.Add(p);
                                }
                                else
                                {
                                    EmailData.PlayerExtraPotential p = new EmailData.PlayerExtraPotential();
                                    p.cupID = cup.cupID;
                                    p.memberID = members[i]._data.id;
                                    p.addPotential = 0;
                                    //p.cost = extraPotential.cost;
                                    p.morale = morale;
                                    emailDatas.Add(p);
                                }
                            }

                            if(emailDatas.Count>0)
                            {
                                GameManager.Instance._game._emailManager.SendPlayerExtraPotential(emailDatas);
                            }
                        }
                    }
                }
            }
        }
        return true;
    }

    //杯赛的淘汰赛模拟在nextday中进行
    public void SimCupKnockOut(Action<EMMatch> callback)
    {
        //模拟杯赛比赛 淘汰赛
        DateTime cupSimDate = GameManager.Instance._game.CurrentDate;
        foreach (var cup in GameManager.Instance._game._cup)
        {
            if (cup.isUnderWay(cupSimDate) && cup.inited) //只模拟淘汰赛,循环赛在 EMGame 中进行
            {
                LuaManager.CfgCup cfgCup = LuaManager.Instance.GetCup(cup.cupID);
                bool createNewPhase = false;
                int phaseIndex = cup.GetPhaseIndex(cupSimDate, out createNewPhase);
                for (int i = 0; i < cup.phases[phaseIndex]._group.Count; i++) //全部组
                {
                    if (phaseIndex >= cfgCup.phase.Count)
                        continue;

                    if (i >= cfgCup.phase[phaseIndex].Length)
                        continue;

                    //一轮一轮进行 
                    LuaManager.CfgCupPhase cfgPhase = LuaManager.Instance.GetCupPhase(cfgCup.phase[phaseIndex][i]);
                    if (cfgPhase.type != EMCupCompetitionType.RoundRobin && cfgPhase.type != EMCupCompetitionType.RoundRobinBO2)
                    {
                        for (int j = 0; j < cup.phases[phaseIndex]._group[i]._match.Count; j++)
                        {
                            for (int k = 0; k < cup.phases[phaseIndex]._group[i]._match[j].Count; k++)
                            {
                                EMMatch match = cup.phases[phaseIndex]._group[i]._match[j][k];
                                if (!match.IsEnd && match._cupType != EMCupCompetitionType.RoundRobin && match._cupType != EMCupCompetitionType.RoundRobinBO2 && match._date.DayOfYear == cupSimDate.DayOfYear)
                                {
                                    if (null != match._team1CupIndex && match._team1CupIndex.Count > 0)
                                    {
                                        EMMatch target = cup.GetMatchByID(match._team1CupIndex[0]);
                                        int teamWin, teamLose;
                                        if (target.Result.scroe[0] > target.Result.scroe[1])
                                        {
                                            teamWin = target.Team1Id;
                                            teamLose = target.Team2Id;
                                        }
                                        else
                                        {
                                            teamWin = target.Team2Id;
                                            teamLose = target.Team1Id;
                                        }
                                        if (match._team1CupIndex[1] == 0) //win
                                        {
                                            match._team1IdIndex = teamWin;
                                        }
                                        else
                                        {
                                            match._team1IdIndex = teamLose;
                                        }
                                    }
                                    if (null != match._team2CupIndex && match._team2CupIndex.Count > 0)
                                    {
                                        EMMatch target = cup.GetMatchByID(match._team2CupIndex[0]);
                                        int teamWin, teamLose;
                                        if (target.Result.scroe[0] > target.Result.scroe[1])
                                        {
                                            teamWin = target.Team1Id;
                                            teamLose = target.Team2Id;
                                        }
                                        else
                                        {
                                            teamWin = target.Team2Id;
                                            teamLose = target.Team1Id;
                                        }
                                        if (match._team2CupIndex[1] == 0) //win
                                        {
                                            match._team2IdIndex = teamWin;
                                        }
                                        else
                                        {
                                            match._team2IdIndex = teamLose;
                                        }
                                    }

                                    if (!GameManager.Instance._simPlayMatch || !GameManager.Instance._game.IsPlayerMatch(match))
                                        cup.phases[phaseIndex]._group[i]._match[j][k].SimMatch();
                                    else
                                    {
                                        if (match._team2IdIndex < 0) //轮空
                                        {
                                            match.EndAIMatch();
                                        }
                                        else
                                        {
                                            if(null != callback)
                                                callback(match);
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                if (createNewPhase && cup.PhaseFinished(phaseIndex) && phaseIndex + 1 == cup.phases.Count)
                {
                    cup.BuildTeams(++phaseIndex);
                    cup.BuildMatches(phaseIndex);
                }
            }
        }
    }

    public bool SimEvent()
    {
        if (null == _worldEventManager)
            _worldEventManager = new EMEventManager();

        _worldEventManager.Continue(EMEventType.World);
        return true;
    }

    public bool SimStaff()
    {
        _staffManager.Continue();
        return true;
    }

    public bool SimResearch()
    {
        _researchManager.Continue();
        return true;
    }

    public bool SimFpsTacticDevelop()
    {
        FpsTacticDevelopManager.Continue();
        return true;
    }

    public void SimCommunication()
    {
        if(gameType == EMGameType.MOBA)
            Communication.Continue();
    }

    public bool SimTutorial()
    {
        if(GameConst.TutorialAvaliable())
            _tutorialManager.Continue();
        return true;
    }

    public bool SimAddDay()
    {
        CurrentDate = CurrentDate.AddDays(1);

        if(CurrentDate.Day == 1)
        {
            _emailManager.SendMonthClubRemind();
        }

        if(CurrentDate.DayOfWeek == DayOfWeek.Monday)
        {
            communicationTimes = LuaManager.Instance.tradeTimesLimitPerWeek;
        }

        return true;
    }

    #endregion

    #region facility function
    public void BuildRoom(int room)
    {
        if (_roomBuilding > 0) return;
        _roomBuilding = room;
        _roomBuildingDays = LuaManager.Instance.GetFacilityRoomData(room, _roomLevel[room] >= UIFacility.MaxLevel ? UIFacility.MaxLevel : _roomLevel[room] + 1).cost1;
    }


    public LuaManager.CfgRoomFuncData GetRoomFuncValue(EMRoomAddType type)
    {
        if (null == _roomFuncData || _roomFuncData.Count == 0)
        {
            RefreshRoomFuncData();
        }

        if (_roomFuncData.ContainsKey(type))
            return _roomFuncData[type];

        return null;
    }

    private void RefreshRoomFuncData()
    {
        _roomFuncData = new Dictionary<EMRoomAddType, LuaManager.CfgRoomFuncData>();
        foreach (var item in _roomLevel)
        {
            if (item.Value > 0 && item.Key != (int)EMRoomType.Home && item.Key != (int)EMRoomType.TrainingRoom)
            {
                LuaManager.CfgRoomFuncData data = LuaManager.Instance.GetFacilityRoomFuncData(item.Key, item.Value);
                if (null != data)
                {
                    if (_roomFuncData.ContainsKey(data.func))
                    {
                        _roomFuncData[data.func].chance += data.chance;
                        _roomFuncData[data.func].value += data.value;
                        }
                        else
                    {
                        _roomFuncData.Add(data.func, data);

                    }
                }
            }
        }
    }
    #endregion

    #region public function


    public UIFpsMapEditorSelect.CfgFpsMap GetFpsMap(int mapID)
    {
        foreach(var item in FpsMapDatasList)
        {
            if (item.mapID == mapID)
                return item;
        }

        Utility.LogError("Map ID not exsit!" + mapID.ToString());
        return null;
    }


    public EMCompetition GetCompetition(int competitionId)
    {
        if(this._competition.ContainsKey(competitionId))
        {
            EMCompetition cp = this._competition[competitionId];
            return cp;
        }
        return null;
    }

    public EMCompetition GetCompetition(int level, EMGameType game, EMDivision division)
    {
        foreach (var item in _competition)
        {
            CfgCompetition cfg = item.Value.Const;
            if (cfg.level == level && cfg.game == game && cfg.division == division)
            {
                return item.Value;
            }
        }
        return null;
    }

    public EMCompetition GetCompetitionBySeasonID(int seasonID)
    {
        int competitionId = seasonID % 1000;
        EMCompetition cp = GetCompetition(competitionId);
        return cp;
    }

    public EMSeason GetSeason(int seasonID)
    {
        int competitionId = seasonID % 1000;
        EMCompetition cp = GetCompetition(competitionId);
        EMSeason data = cp.GetSeason(seasonID);
        return data;
    }

    public EMClub GetClub(int clubId)
    {
        if (!this._club.ContainsKey(clubId))
        {
            Utility.LogError("GetClub have no club " + clubId.ToString());
            return null;
        }

        EMClub club = this._club[clubId];
        return club;
    }
        
    public EMTeam GetTeam(int teamId)
    {
        if (teamId <= 0)
            return null;

        if(!this._team.ContainsKey(teamId))
        {
            Utility.LogError("GetTeam have no team"+ teamId.ToString());
            return null;
        }

        EMTeam t = this._team[teamId];
        return t;
    }

    public EMTeamMember GetTeamMember(int memberId)
    {
        if(!this._teamMember.ContainsKey(memberId))
        {
            Utility.LogError("GetTeamMember have no teammember" + memberId.ToString());
            return null;
        }

        EMTeamMember t = this._teamMember[memberId];
        return t;
    }

    public EMStaff GetStaff(int staffId)
    {
        EMStaff staff = null;
        _staff.TryGetValue(staffId, out staff);
        return staff;
    }

    public List<EMTeam> GetTeamRank(EMGameType type)
    {
        var teams = _team.Where(n => n.Value._data.game == type);
        List<EMTeam> ts = new List<EMTeam>();
        foreach(var t in teams)
        {
            ts.Add(t.Value);
        }

        ts.Sort((x, y) => x._data.points.CompareTo(y._data.points));
        return ts;
    }

    public EMClub GetPlayerClub()
    {
        EMClub club;
        if (!_club.TryGetValue(_playerClubId,out club))
            return null;
        return club;
    }

    public EMTeam GetPlayerTeam()
    {
        return this._team[GetPlayerClub()._data.teams[this.CurrentTeam]];
    }

    public bool HasTeamType(EMGameType type)
    {
        List<int> teams = GetPlayerTeams();

        for(int i=0;i< teams.Count;i++)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(teams[i]);

            if (team._data.game == type)
                return true;
        }

        return false;
    }

    public int GetTeamIndex(EMGameType type)
    {
        List<int> teams = GetPlayerTeams();

        for (int i = 0; i < teams.Count; i++)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(teams[i]);
            if (team._data.game == type)
                return i;
        }

        return 0;
    }

    public List<int> GetPlayerTeams()
    {
        EMClub club = GetPlayerClub();
        if (null == club)
            return new List<int>();
        return  GetPlayerClub()._data.teams;
    }

    public bool IsPlayerTeam(int teamId)
    {
        List<int> ts = GetPlayerTeams();

        foreach(var t in ts)
        {
            if (t == teamId)
                return true;
        }

        return false;
    }

    public bool IsPlayerMatch(EMMatch m)
    {
        if (IsPlayerTeam(m.Team1Id) || IsPlayerTeam(m.Team2Id))
            return true;
        return false;
    }

    public bool IsPlayerTeamMember(int memberId)
    {
        List<int> ts = GetPlayerTeams();

        foreach (var t in ts)
        {
            EMTeam team = GetTeam(t);
            foreach(var m in team.GetAllTeamMember())
            {
                if (m._data.id == memberId)
                    return true;
            }
        }

        return false;
    }

    public void AddFriendMatch(EMGameType gameType,EMMatch match)
    {
        if(!_friendlyMatch.ContainsKey(gameType))
        {
            _friendlyMatch.Add(gameType, new List<EMMatch>());
        }

        _friendlyMatch[gameType].Add(match);
    }

    public void CancelFriendMatch(EMGameType gameType,EMMatch match)
    {
        if (_friendlyMatch.ContainsKey(gameType))
        {
            _friendlyMatch[gameType].Remove(match);
        }
    }

    public bool IsInTransferDate(int dayofyear)
    {
        for (int i = 0; i < LuaManager.Instance._cfgSeasonStartDay.Count; i++)
        {
            int startDay = LuaManager.Instance._cfgSeasonStartDay[i];
            int endDay = startDay + 30;
            if (dayofyear >= startDay && dayofyear < endDay)
                return true;
        }

        return false;
    }

    /// <summary>
    /// 获取转会期进行的天数0-30
    /// </summary>
    /// <returns>0转会期开�?? 29转会期结�?? 30非转会期开�?? 31非转会期</returns>
    public int TransferDay() 
    {
        int dayofyear = CurrentDate.DayOfYear;
        for (int i = 0; i < LuaManager.Instance._cfgSeasonStartDay.Count; i++)
        {
            int startDay = LuaManager.Instance._cfgSeasonStartDay[i];
            int endDay = startDay + 30;
            if (dayofyear >= startDay && dayofyear <= endDay)
            {
                return dayofyear - startDay;
            }
        }

        return 31;
    }

    /// <summary>
    /// 增加杯赛赞助积分
    /// </summary>
    public void AddCupSponsorScore(int score)
    {
        if (null == _cupSponsorScore)
            _cupSponsorScore = new Dictionary<int, int>();

        int key = CurrentDate.Year * 100 + CurrentDate.Month;
        if (_cupSponsorScore.ContainsKey(key))
            _cupSponsorScore[key] += score;
        else
            _cupSponsorScore.Add(key, score);
    }

    /// <summary>
    /// 获取杯赛赞助积分
    /// </summary>
    public int GetCupSponsorScore(DateTime time, int months = 3)
    {
        if(null == _cupSponsorScore)
        {
            _cupSponsorScore = new Dictionary<int, int>();
        }
        else
        {
            int year = time.Year;
            int month = time.Month;
            int score = 0;
            for (int i = 0; i <= months; i++)
            {
                int m = month - i;
                int y = year;
                if (m <= 0)
                {
                    y--;
                    m += 12;
                }
                int key = y * 100 + m;
                int s = 0;
                if (_cupSponsorScore.TryGetValue(key, out s))
                    score += s;
            }
            return score;
        }

        return 0;
    }

    /// <summary>
    /// 得到未开始的比赛
    /// </summary>
    public EMMatch GetPlayerTeamMatch(DateTime date)
    {
        DateTime CurrentDate = date;

        EMTeam myTeam = GameManager.Instance._game.GetPlayerTeam();
        EMMatch match = myTeam.GetTodayMatch(CurrentDate);
        if (match != null && !match.IsEnd)
        {
            return match;
        }
        
        foreach (var cup in GameManager.Instance._game._cup)
        {
            if (cup.playerJoin && cup.isUnderWay(CurrentDate))
            {
                List<EMMatch> matches = cup.GetTodayMatches(CurrentDate);
                for (int i = 0; i < matches.Count; i++)
                {
                    if (!matches[i].IsEnd && (GameManager.Instance._game.IsPlayerTeam(matches[i].Team1Id) || GameManager.Instance._game.IsPlayerTeam(matches[i].Team2Id)))
                    {
                        //UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.PerGame, UIManager.CanvasType.normal, matches[i], true);
                        return matches[i];
                    }
                }
            }
        }

        return null;
    }

    public void CostCommunicationTradeTimes()
    {
        if(communicationTimes > 0)
            communicationTimes--;
    }

    public void ResetCommunicationTradeTimes()
    {
        communicationTimes = LuaManager.Instance.tradeTimesLimitPerWeek;
    }

    //重新分配AI阵营
    public void ResetAIClubCamp(EMCompetition competition)
    {
        int opGroupsNum = 6;
        switch(competition.Const.level)
        {
            case 3:
                opGroupsNum = 4;
                break;
            case 4:
                opGroupsNum = 3;
                break;
        }

        List<int> allClubs = new List<int>();
        if (null == competition.GetCurrentSeason())
        {
            foreach (var c in competition.Const.fixedClubs)
            {
                allClubs.Add(c);
            }
        }
        else
        {
            foreach (var item in competition.GetCurrentSeason()._teams)
            {
                allClubs.Add(GetTeam(item).GetClub()._data.id);
            }
        }

        List<int> allClubsOp = Utility.Clone(allClubs);

        //对抗分组
        List<List<int>> opGroups = new List<List<int>>();
        for (int i = 0; i < opGroupsNum; i++)
        {
            List<int> op = new List<int>();
            for (int j = 0; j < 12 / opGroupsNum; j++)
            {
                int opID = allClubsOp[Utility.Random(GameManager.Instance._random, 0, allClubsOp.Count)];
                op.Add(opID);
                allClubsOp.Remove(opID);
            }
            opGroups.Add(op);
        }

        //合作分组
        List<List<int>> groups = new List<List<int>>();
        for (int i = 0; i < 6; i++)
        {
            List<int> group = new List<int>();
            int id = allClubs[Utility.Random(GameManager.Instance._random, 0, allClubs.Count)];
            group.Add(id);
            allClubs.Remove(id);
            int opGroup = GetOpGroup(id, opGroups);
            List<int> avaliable = new List<int>();
            foreach (var item in allClubs)
            {
                if (GetOpGroup(item, opGroups) != opGroup)
                    avaliable.Add(item);
            }
            if (avaliable.Count > 0)
            {
                id = avaliable[Utility.Random(GameManager.Instance._random, 0, avaliable.Count)];
                group.Add(id);
                allClubs.Remove(id);
            }
            groups.Add(group);
        }

        for (int h = 0; h < opGroups.Count; h++)
        {
            for (int i = 0; i < opGroups[h].Count; i++)
            {
                EMClub club = GetClub(opGroups[h][i]);
                List<int> co = new List<int>();
                foreach (var item in groups)
                {
                    if(item.Contains(opGroups[h][i]))
                    {
                        co = item;
                        break;
                    }
                }
                club.SetRelationData(co, opGroups[h]);
            }
        }

        foreach (var item in allClubs)
        {
            EMClub club = GetClub(item);
            club.SetRelationData(new List<int>(), new List<int>());
        }
    }

    int GetOpGroup(int id, List<List<int>> opGroups)
    {
        for (int i = 0; i < opGroups.Count; i++)
        {
            if (opGroups[i].Contains(id))
                return i;
        }
        return 0;
    }
    bool CheckForOp(int id, List<int> op, List<List<int>> groups)
    {
        int group = 0;
        for(int i = 0; i < groups.Count; i ++)
        {
            if(groups[i].Contains(id))
            {
                group = i;
                break;
            }
        }

        foreach(var item in op)
        {
            int opGroup = 0;
            for (int i = 0; i < groups.Count; i++)
            {
                if (groups[i].Contains(item))
                {
                    opGroup = i;
                    break;
                }
            }
            if (opGroup == group)
                return true;
        }

        return false;
    }

    #endregion

    public void Update()
    {
        if(null != _achivementManager)
            _achivementManager.Update();

        //if(Input.GetKeyDown(KeyCode.Keypad1))
        //{
        //    _achivementManager.SetStat("achivement000", 1);
        //}
        //else if (Input.GetKeyDown(KeyCode.Keypad2))
        //{
        //    _achivementManager.UnlockAchievement("achivement000");
        //}
        //else if (Input.GetKeyDown(KeyCode.Keypad4))
        //{
        //    _achivementManager.SetStat("achivement001", 5);
        //}
        //else if (Input.GetKeyDown(KeyCode.Keypad5))
        //{
        //    _achivementManager.UnlockAchievement("achivement001");
        //}
        //else if (Input.GetKeyDown(KeyCode.Keypad7))
        //{
        //    _achivementManager.SetStat("achivement002", 5);
        //}
        //else if (Input.GetKeyDown(KeyCode.Keypad8))
        //{
        //    _achivementManager.UnlockAchievement("achivement002");
        //}
    }
}
