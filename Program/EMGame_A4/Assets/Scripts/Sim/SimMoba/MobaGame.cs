#if UNITY_EDITOR
    #define DEBUG_MOBAGAME
#endif

using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using UnityStandardAssets.ImageEffects;
using System.IO;
using System.Text;
using Photon.Pun;
using Photon.Realtime;
using GameNet;
using Hashtable = ExitGames.Client.Photon.Hashtable;

public class MobaGame : SingletonMonoBehaviour<MobaGame>
{
    /// <summary>
    /// 单独跑模拟
    /// </summary>
    public bool _inGameMode;

    /// <summary>
    /// 跳过英雄战斗
    /// </summary>
    public bool _skipBattle;

    /// <summary>
    /// 英雄数值 影响
    /// </summary>
    public bool _bChampionEffect;

    /// <summary>
    /// 英雄技巧 影响
    /// </summary>
    public bool _bChampionSkillEffect = true;


    /// <summary>
    /// 选手数值 影响
    /// </summary>
    public bool _bPlayerAttrbutionEffect;

    /// <summary>
    /// AI 使用的战术
    /// </summary>
    public string _AIUseTactic = "T00000";

    /// <summary>
    /// 模拟数据，在单独跑模拟时候测试用
    /// </summary>
    public MobaGameData _mobaGameData;

    /// <summary>
    /// 跑录像
    /// </summary>
    public bool _inReplay;

    /// <summary>
    /// 录像数据
    /// </summary>
    public MobaGameRecord _recordData;

    /// <summary>
    /// 游戏模拟核心
    /// </summary>
    private MobaCoreGame _coreGame;

    /// <summary>
    /// 游戏显示
    /// </summary>
    public MobaCoreGameRender _gameRender;

    /// <summary>
    /// 模拟播放速度  _tickWaitTime 一个tick的运行时间秒 _tickSpeed 速度
    /// </summary>
    public float _tickWaitTime = 1f;
    public bool _tickNoWaitTime = false;
    public int _tickSpeed = 1;
    public float TickWaitTime
    {
        get {
            if (_tickNoWaitTime)
                return 0;
            return _tickWaitTime / (Mathf.Pow(2,_tickSpeed));
        }
    }


    #region Utility
    public int RealTime
    {
        get
        {
            return _coreGame.RealTime;
        }
    }

    public int RealTimeMinute
    {
        get
        {
            return _coreGame.RealTimeMinute;
        }
    }

    public int PerTickTime
    {
        get
        {
            return  _coreGame._perTickTime;
        }
    }

    public int TickCount
    {
        get
        {
            return _coreGame._tickCount;
        }
    }

    public string GetTimeString(int type)
    {
        int t = _coreGame.RealTime;
        int m = t / 60;
        int s = t % 60;

        string time;

        if (type == 1)
        {
            time = string.Format("{0:D2}:{1:D2}", m, s);
        }
        else
        {
            time = string.Format("{0:D2}'{1:D2}''", m, s);
        }

        return time;
    }

    public static string GetTimeString(int timeCount, int type)
    {
        int t = timeCount;
        int m = t / 60;
        int s = t % 60;

        string time;
        if (type == 1)
        {
            time = string.Format("{0:D2}:{1:D2}", m, s);
        }
        else
        {
            time = string.Format("{0:D2}'{1:D2}''", m, s);
        }

        return time;
    }

    public int Seed
    {
       get { return _coreGame._seed; }
    }

    public MobaCoreGame GetCoreGame()
    {
        return _coreGame;
    }

    public MobaCoreTeam[] GetTeams()
    {
        return _coreGame._teams;
    }

    public MobaCoreTeam GetTeam(int side)
    {
        return _coreGame._teams[side];
    }

    public MobaCorePlayer GetPlayer(int side, MobaPlayerPosition position)
    {
        return GetPlayer(side,(int)position);
    }

    public MobaCorePlayer GetPlayer(int side, int position)
    {
        return _coreGame._teams[side]._players[position];
    }

    public MobaCorePlayerRender GetPlayerRender(int side, int position)
    {
        return _gameRender._teamRender[side]._playerRenders[position];
    }

    public void ShowBlurEffect(bool enable)
    {
        _blurEffect.enabled = enable;
    }

    #endregion


    public Camera _camera;
    public BlurOptimized _blurEffect;

    public bool _bPlay;
    public bool _bInit;
    private bool _matchEnd;
    public bool MatchEnd
    {
        get
        {
            return _matchEnd;
        }
    }

    public MobaLogger _mobaLogger;
    public Action OnMobaLoggerUpdate;

    public class KillEvent
    {
        public int side;
        public bool IsBlueTeam
        {
            get { return side == 0; }
        }
        public int Time;
        public MobaCorePlayer KillActor;
        public List<MobaCorePlayer> BeKillActor;
    }
    public class TowerEvent
    {
        public int side;
        public bool IsBlueTeam
        {
            get { return side == 0; }
        }

        public int Time;
        public int TowerNum;
        public MobaCorePlayer AttackActor;
    }
    public Dictionary<int, List<KillEvent>> AllKills;
    public Dictionary<int, List<TowerEvent>> AllTowers;


    private int lastMobaTime = 0;
    public Dictionary<int, int> AllEconomicGap;//由于事件产生的点
    public Dictionary<int, int> TimeEconomicGap;//每分钟取点，不一定会生成

    public MobaGamePun _gamePun;

    /// <summary>
    /// 比赛
    /// </summary>
    public EMMatch _match;

    public int _competitionID; //Used for game result

    private int _matchBOIndex; //BO赛制第几场比赛
    public int matchBOIndex { get { return _matchBOIndex; } }

    public MobaEventController EventController
    {
        private set;
        get;
    }


    protected override void Awake()
    {
        base.Awake();

        _blurEffect = _camera.GetComponent<BlurOptimized>();
    }

    void Start()
    {
        _inGameMode = !GameManager.Exists;

        if (_inGameMode)
        {
            StartGame_Test(_mobaGameData, 0);
        }
    }

    public void StartGame_Replay(EMMatch match, MobaGameRecord gamerecord)
    {
        _match = match;
        _recordData = gamerecord;
        _inReplay = true;

        _matchBOIndex = gamerecord._matchIndex;

        EMTeam team1, team2;
        EMTeamMember[] teammember1 = new EMTeamMember[5];
        EMTeamMember[] teammember2 = new EMTeamMember[5];

        team1 = gamerecord._team1;
        team2 = gamerecord._team2;

        for (int i = 0; i < 5; i++)
        {
            teammember1[i] = gamerecord._teamMember1[i];
            teammember2[i] = gamerecord._teamMember2[i];
        }

        Play(match, 0 ,team1, teammember1, team2, teammember2, gamerecord);

    }

    public void StartGame_Test(MobaGameData gamedata,int myTeamIndex)
    {
        _mobaGameData = gamedata;
        _inReplay = false;

        EMTeam team1, team2;
        EMTeamMember[] teammember1 = new EMTeamMember[5];
        EMTeamMember[] teammember2 = new EMTeamMember[5];

        team1 = _mobaGameData._team1;
        team2 = _mobaGameData._team2;

        for (int i = 0; i < 5; i++)
        {
            teammember1[i] = _mobaGameData._teamMember1[i];
            teammember2[i] = _mobaGameData._teamMember2[i];
        }

#if UNITY_EDITOR

        if (team1._data.tactics == null || team1._data.tactics.Count == 0)
        {
            team1._data.tactics = new List<string>();
            team1._data.tactics.Add("T00000");
        }

        if (team2._data.tactics == null || team2._data.tactics.Count == 0)
        {
            team2._data.tactics = new List<string>();
            team2._data.tactics.Add("T00000");
        }

       /* for (int i = 0; i < 1; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                team1._data.tactics[0] = "T0000" + i.ToString();
                team2._data.tactics[0] = "T0000" + j.ToString();
                string fileName = team1._data.tactics[0] + "vs" + team2._data.tactics[0];
                FileStream fs = new FileStream(Application.dataPath + "//" + fileName, FileMode.Create);   //打开一个写入流
                Debug.LogWarning(fileName + "win rate: " + GetWinRate(fs, 100, null, team1, teammember1, team2, teammember2, null));
                fs.Flush();     //流会缓冲，此行代码指示流不要缓冲数据，立即写入到文件。
                fs.Close();     //关闭流并释放所有资源，同时将缓冲区的没有写入的数据，写入然后再关闭。
                fs.Dispose();   //释放流所占用的资源，Dispose()会调用Close(),Close()会调用Flush();    也会写入缓冲区内的数据。
            }
        }*/
#endif

        Play(null, myTeamIndex , team1, teammember1, team2, teammember2);
    }

    public void StartGame_Normal(EMMatch match)
    {
        _inGameMode = !GameManager.Exists;
        _inReplay = false;

        if (null != match.Result && null != match.Result.history)
            _matchBOIndex = match.Result.history.Count;

        EMTeam team1, team2;
        EMTeamMember[] teammember1 = new EMTeamMember[5];
        EMTeamMember[] teammember2 = new EMTeamMember[5];
        _match = match;
        if (_match.Team1.IsPlayerTeam())
        {
            team1 = _match.Team1;
            team2 = _match.Team2;
        }
        else
        {
            team1 = _match.Team2;
            team2 = _match.Team1;
        }

        for (int i = 0; i < 5; i++)
        {
            teammember1[i] = team1.GetAllTeamMember()[i];
            teammember2[i] = team2.GetAllTeamMember()[i];
        }

#if UNITY_EDITOR
        //Debug.LogWarning("win rate: " + GetWinRate(null, 100, match, team1,teammember1, team2, teammember2, null, _AIUseTactic));
#endif

        Play(match, 0 , team1, teammember1, team2, teammember2,null,_AIUseTactic);
    }

    public void Play(EMMatch match, int myTeamIndex, EMTeam team1, EMTeamMember[] member1, EMTeam team2, EMTeamMember[] member2, MobaGameRecord RecordData = null,string AIUseTactic="")
    {
        AudioManager.Instance.PlayerMusicBg(false, AudioNameEnum.mobaBg, true);

        int seed = 0;
#if !UNITY_EDITOR
        seed = UnityEngine.Random.Range(0, int.MaxValue);
#endif

        if (RecordData!=null)
            seed = RecordData._simSeed;

        _coreGame = new MobaCoreGame();
        _coreGame.Init(seed, match, matchBOIndex, myTeamIndex ,team1, member1, team2, member2, RecordData, _bChampionEffect,_bChampionSkillEffect, _bPlayerAttrbutionEffect, true, AIUseTactic);

        if (_gameRender != null)
            _gameRender.Init(_coreGame);

        _mobaLogger = new MobaLogger();
        _bInit = false;

        _tickSpeed = 1;
        _bPlay = true;
        _matchEnd = false;

        AllKills = new Dictionary<int, List<KillEvent>>();
        AllTowers = new Dictionary<int, List<TowerEvent>>();
        AllEconomicGap = new Dictionary<int, int>();
        TimeEconomicGap = new Dictionary<int, int>();
        lastMobaTime = 0;

        if (GameManager.Exists && GameManager.Instance._gameMode == GameMode.Career)
            EventController = new MobaEventControllerCareer(_coreGame);
        else
            EventController = new MobaEventController(_coreGame);

        //event

        _coreGame.OnTeamFightEnd = (Action<MobaCoreGame.TeamFightEvent>)Action.Combine(_coreGame.OnTeamFightEnd, new Action<MobaCoreGame.TeamFightEvent>(OnTeamFightEnd));

        foreach (var t in _coreGame._teams)
        {
            foreach(var p in t._players)
            {
                p.OnKillPlayer   = (Action<MobaCorePlayer, MobaCorePlayer>)Action.Combine(p.OnKillPlayer,new Action<MobaCorePlayer, MobaCorePlayer>(AddKillEvent));
            }
        }

        foreach(var towers in _coreGame._map._towers)
        {
            foreach(var t in towers.Values)
            {
                t.OnDestoryed = (Action<MobaCoreActor>)Action.Combine(t.OnDestoryed, new Action<MobaCoreActor>(AddTowerEvent));
            }
        }

        if (GameManager.Exists && GameManager.Instance._gameMode == GameMode.Club && team1.GetCurrentLeague()!=null)
            _competitionID = RecordData == null ? team1.GetCurrentLeague().competitionId : RecordData._leagueID;

        if(MobaUIMain.Exists)
            MobaUIMain.Instance.GameInit();

        if (_inReplay)
        {
            _coreGame._team1TacticSettings = RecordData._team1TacticSettings;
            _coreGame.LoadTeamTacticSettings(0);
            if(MobaUIController.Exists)
                MobaUIController.Instance.ShowRecordProgress();
        }
        _bInit = true;

        StopCoroutine("GameSim");
        StartCoroutine("GameSim");
    }


    private void OnDisable()
    {
        StopCoroutine("GameSim");
    }

    IEnumerator GameSim()
    {
        OnMatchStart();

        while (true)
        {
            if (TickWaitTime > 0)
                yield return new WaitForSeconds(TickWaitTime);

            #if GameNet
            if (!PhotonNetwork.IsMasterClient)
            {
                if (PhotonNetwork.LocalPlayer.CustomProperties.ContainsKey("MobaTickCount"))
                {
                    int tickCount = (int)PhotonNetwork.LocalPlayer.CustomProperties["MobaTickCount"];
                    if (tickCount >= _coreGame._tickCount)
                        yield return null;
                }
                else
                {
                    yield return null;
                }
            }
            #endif

            if (_bPlay)
            {
                int mobaTime = RealTimeMinute;
                if (mobaTime != lastMobaTime && (!MobaUIMain.Exists || !MobaUIMain.Instance.End))
                    AddEconomicByTime(mobaTime);
                lastMobaTime = mobaTime;

                if (TickCount == _forwardToTickNum) //到达快进位置 结束快进
                {
                    _tickNoWaitTime = false;
                    if (null != _forwardCallback)
                        _forwardCallback();
                }

                _matchEnd = _coreGame.Tick();

                EventController.Tick(_coreGame._tickCount);

                _gameRender.Tick(_coreGame._tickCount);

                #if GameNet
                if (PhotonNetwork.IsMasterClient)
                {
                    Hashtable hashTable = new Hashtable();
                    hashTable["MobaTickCount"] = _coreGame._tickCount;
                    PhotonNetwork.SetPlayerCustomProperties(hashTable);
                }
                #endif

                if (_matchEnd)
                {
                    for(int i=0;i<2;i++)
                    {
                        for (int j = 0; j < 5; j++)
                        {
                            Destroy(GetPlayer(i, j)._bhTree.gameObject);
                        }
                    }

                    AudioManager.Instance.PlayerMusicBg(false, AudioNameEnum.bg1, true);
                    MobaUIMain.Instance.GameEnd();
                    yield break;
                }
            }
        }
    }

    /// <summary>
    /// 胜率测试
    /// </summary>
    /// <returns>true 返回 team1 对 team2 的 testTimes 场的胜率 </returns>
    public float GetWinRate(FileStream fs,int testTimes,  EMMatch match, EMTeam team1, EMTeamMember[] member1, EMTeam team2, EMTeamMember[] member2, MobaGameRecord RecordData = null,string AIUseTactic ="")
    {
        int winTimes = 0;
        _tickNoWaitTime = true;
        for (int i=0;i< testTimes;i++)
        {
            int seed = 0;
            seed = UnityEngine.Random.Range(0, int.MaxValue);
            _coreGame = new MobaCoreGame();
            _coreGame.Init(seed, match, matchBOIndex, 0, team1, member1, team2, member2, RecordData,_bChampionEffect, _bChampionSkillEffect, _bPlayerAttrbutionEffect,false, AIUseTactic);
            EventController = new MobaEventController(_coreGame);
            while (true)
            {
                bool matchEnd = _coreGame.Tick();
                EventController.Tick(_coreGame._tickCount);
                if (matchEnd)
                {
                    for (int ti = 0; ti < 2; ti++)
                    {
                        for (int pj = 0; pj < 5; pj++)
                        {
                            Destroy(GetPlayer(ti, pj)._bhTree.gameObject);
                        }
                    }

                    winTimes += _coreGame._teams[0]._statistics._score;
                    break;
                }
            }

            //string str = _coreGame.RealTimeMinute.ToString()+",";//time
            //str += _coreGame._teams[0]._statistics._kills.ToString() + ",";//kill
            //str += _coreGame._teams[1]._statistics._kills.ToString() + ",";//kill
            //str += _coreGame._teams[0]._statistics._dragons.ToString() + ",";//dragons
            //str += _coreGame._teams[1]._statistics._dragons.ToString() + ",";//dragons
            //str += _coreGame._replayFileName;//dragons
            //str += "\r\n";
            //byte[] bytes = Encoding.UTF8.GetBytes(str);
            //if(fs!=null)
            //    fs.Write(bytes, 0, bytes.Length);
        }

        _tickNoWaitTime = false;

        float rate = (float)winTimes / testTimes;

        //string ratestr = rate.ToString() + "\r\n";
        //byte[] rateBytes = Encoding.UTF8.GetBytes(ratestr);
        //if (fs != null)
        //    fs.Write(rateBytes, 0, rateBytes.Length);

        return rate;
    }

    //写入流
    void writeFile(string path, string fileName)
    {
        FileStream fs = new FileStream(Application.dataPath + "//" + fileName, FileMode.Create);   //打开一个写入流
        string str = "写入文件";
        byte[] bytes = Encoding.UTF8.GetBytes(str);
        fs.Write(bytes, 0, bytes.Length);
        fs.Flush();     //流会缓冲，此行代码指示流不要缓冲数据，立即写入到文件。
        fs.Close();     //关闭流并释放所有资源，同时将缓冲区的没有写入的数据，写入然后再关闭。
        fs.Dispose();   //释放流所占用的资源，Dispose()会调用Close(),Close()会调用Flush();    也会写入缓冲区内的数据。
    }

    #region game logger

    public void AddLogger(MobaLogData data)
    {
        _mobaLogger._logData.Add(data);

        if (OnMobaLoggerUpdate != null)
            OnMobaLoggerUpdate();
    }

    void OnMatchStart()
    {
        MobaLogData logData = new MobaLogData();
        logData.logType = MobaLogData.LogType.StartMatch;
        logData.time = GetTimeString(0, 0);
        logData.ToString();
        MobaGame.Instance.AddLogger(logData);
    }

    void OnTeamFightEnd(MobaCoreGame.TeamFightEvent teamFightEvent)
    {
        if(teamFightEvent.IsTeamFight())
        {
            MobaLogData logData = new MobaLogData();
            logData.logType = MobaLogData.LogType.Teamfight;
            logData.time = GetTimeString(teamFightEvent.timeTick, 0);
            logData.data = teamFightEvent;
            logData.ToString();
            MobaGame.Instance.AddLogger(logData);
        }
    }

    void AddKillEvent(MobaCorePlayer killActor, MobaCorePlayer beKillActor)
    {
        #region Kill Logo
        MobaLogData logData = new MobaLogData();
        logData.logType = MobaLogData.LogType.Kill;
        logData.time = MobaGame.Instance.GetTimeString(0);
        logData.side = killActor._side;
        logData.p1.Add(killActor);
        foreach (var p in beKillActor._attacksDamage)
        {
            if ( p.Key != killActor)
            {
                logData.p1.Add(p.Key);
            }
        }
        logData.p2.Add(beKillActor);
        logData.ToString();
        MobaGame.Instance.AddLogger(logData);
        #endregion


        KillEvent kill = new KillEvent();
        kill.side = killActor._side;
        kill.Time = RealTimeMinute;
        kill.KillActor = killActor;
        List<MobaCorePlayer> beKilled = new List<MobaCorePlayer>();
        beKilled.Add(beKillActor);
        kill.BeKillActor = beKilled;

        if (AllKills.ContainsKey(RealTimeMinute))//字典里有这个时间段的事件了
        {
            for (int i = 0; i < AllKills[RealTimeMinute].Count; i++)//遍历这个时间段里所有的杀人事件
            {
                if (AllKills[RealTimeMinute][i].KillActor == kill.KillActor)//如果是同一个人杀的，那么把被杀的人放入bekill list并返回
                {
                    AllKills[RealTimeMinute][i].BeKillActor.Add(kill.BeKillActor[0]);//新增时间的bekillactor list里只有一个人。
                    return;
                }
            }
            AllKills[RealTimeMinute].Add(kill);//遍历后没找到相同杀人者，此事件加入同一时间段的allkills list
        }
        else
        {
            List<KillEvent> kills = new List<KillEvent>();
            kills.Add(kill);
            AllKills.Add(RealTimeMinute, kills);//字典里没有这个时间段的杀人事件，新增时间点。
            AddEconomicEvent(RealTimeMinute);
        }
    }

    void AddTowerEvent(MobaCoreActor towerActor)
    {
        MobaCoreTower tower = towerActor as MobaCoreTower;

        #region Tower Destory logo
        MobaLogData logData = new MobaLogData();
        logData.side = towerActor._sideD;
        logData.logType = MobaLogData.LogType.Tower;
        logData.time = GetTimeString(0);
        foreach (var p in tower._attacksDamage)
        {
                logData.p1.Add(p.Key);
        }
        logData.p2.Add(tower);
        logData.ToString();
        MobaGame.Instance.AddLogger(logData);

        #endregion

        if (tower._lastAttacker == null)
            return;

        TowerEvent towerEvent = new TowerEvent();
        towerEvent.side = tower._sideD;
        towerEvent.Time = RealTimeMinute;
        towerEvent.TowerNum = 1;
        towerEvent.AttackActor = tower._lastAttacker ;

        if (AllTowers.ContainsKey(RealTimeMinute))//字典里有这个时间段的事件了
        {
            for (int i = 0; i < AllTowers[RealTimeMinute].Count; i++)//遍历这个时间段里所有的推塔事件  下同！！！ 
            {
                if (AllTowers[RealTimeMinute][i].AttackActor == towerEvent.AttackActor)//如果是同一个人推塔的，那么推塔+1并返回
                {
                    AllTowers[RealTimeMinute][i].TowerNum++;
                    return;
                }
            }
            AllTowers[RealTimeMinute].Add(towerEvent);//遍历后没找到相同推塔者，此事件加入同一时间段的AllTowers list
        }
        else
        {
            List<TowerEvent> towers = new List<TowerEvent>();
            towers.Add(towerEvent);
            AllTowers.Add(RealTimeMinute, towers);//字典里没有这个时间段的推塔事件，新增时间点。
            AddEconomicEvent(RealTimeMinute);
        }
    }

    public void AddEconomicEvent(int time)
    {
        int gap = (int)(MobaGame.Instance.GetTeam(0).GetTeamMoney() - MobaGame.Instance.GetTeam(1).GetTeamMoney());
        if (AllEconomicGap.ContainsKey(time))
            AllEconomicGap[time] = gap;
        else
            AllEconomicGap.Add(time, gap);
    }

    public void AddEconomicByTime(int time)
    {
        int gap = (int)(MobaGame.Instance.GetTeam(0).GetTeamMoney() - MobaGame.Instance.GetTeam(1).GetTeamMoney());
        if (TimeEconomicGap.ContainsKey(time))
            TimeEconomicGap[time] = gap;
        else
            TimeEconomicGap.Add(time, gap);
    }
    #endregion

    #region Func for Record Video

    private int _forwardToTickNum; //快进到的tick数
    private Action _forwardCallback; //快进完成回调

    public void FastForward(int tickCount, Action callback)
    {
        if (!_inReplay)
            return;

        if (tickCount <= 0)
            tickCount = 1;

        _forwardToTickNum = tickCount;
        _forwardCallback = callback;

        _tickNoWaitTime = true;
        MobaUIController.Instance._play.Select();
    }

    public void FastReverse(int tickCount, Action callback)
    {
        if (!_inReplay)
            return;

        MobaUIController.Instance._play.Select();
        StartGame_Replay(_match, _recordData);
        FastForward(tickCount, callback);
    }

    public int GetRecordVideoTickCount()
    {
        return _recordData._matchTickCount;
    }

    #endregion
}
