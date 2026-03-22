using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class MobaCoreGame
{
    /// <summary>
    /// 游戏地图
    /// </summary>
    public MobaCoreMap _map;

    /// <summary>
    /// 比赛双方战队
    /// </summary>
    public MobaCoreTeam[] _teams;

    /// <summary>
    /// 我方战队的索引 0 1
    /// </summary>
    public int _myTeamIndex;

    /// <summary>
    /// 比赛
    /// </summary>
    public EMMatch _match;

    /// <summary>
    /// 比赛BO第几场
    /// </summary>
    public int _matchBOIndex;

    /// <summary>
    /// 录像
    /// </summary>
    public bool _inReplay;

    /// <summary>
    /// 录像名称
    /// </summary>
    public string _replayFileName;

    /// <summary>
    /// Tick 计数
    /// </summary>
    public int _tickCount;

    /// <summary>
    /// 1Tick 代表的真实时间（秒）
    /// </summary>
    public int _perTickTime = 3;

    public int _addSpiritTicks = 60; //每60tick（3分钟）恢复一次选手的精神

    /// <summary>
    /// 真实时间（秒）
    /// </summary>
    public int RealTime
    {
        get { return _tickCount * _perTickTime; }
    }

    public int RealTimeMinute
    {
        get{ return RealTime / 60;}
    }

    public bool _bChampionEffect;
    public bool _bPlayerAttrbutionEffect;
    public bool _bSkillEffect;
    public bool _bOutputEnd;


    /// <summary>
    /// 团战世界
    /// </summary>
    public class TeamFightEvent
    {
        public List<MobaCorePlayer> players1;
        public List<MobaCorePlayer> players2;
        public Vector2 position;
        public int timeTick;
        public bool end;

        public TeamFightEvent(List<MobaCorePlayer> p1, List<MobaCorePlayer>p2,Vector2 pos,int time)
        {
            players1 = p1;
            players2 = p2;
            position = pos;
            timeTick = time;
            end = false;
        }

        /// <summary>
        /// player 加入团战
        /// </summary>
        /// <param name="player"></param>
        public void JoinCombat(MobaCorePlayer player)
        {
            if(players1[0]._side == player._side)
            {
                players1.Add(player);
            }
            else
            {
                players2.Add(player);
            }
        }

        /// <summary>
        /// 团战更新，一方死亡结束
        /// </summary>
        /// <param name="timeCount"></param>
        /// <returns></returns>
        public bool Tick(int timeCount)
        {
            bool isEnd1 = true;
            bool isInPosotion1 = false;
            foreach(var p in players1)
            {
                if (p.bCombat && !p.IsDead())
                {
                    isEnd1 = false;
                }

                if (p.Position == this.position)
                    isInPosotion1 = true;
            }

            bool isEnd2 = true;
            bool isInPosotion2 = false;
            foreach (var p in players2) 
            {
                if (p.bCombat && !p.IsDead())
                {
                    isEnd2 = false;
                }

                if (p.Position == this.position)
                    isInPosotion2 = true;
            }

            end = isEnd1 || isEnd2;
            if((isInPosotion1 && isInPosotion2) == false)
            {
                end = true;
            }

            if (end)
            {
                foreach (var p in players1)
                {
                    p.bCombat = false;
                }

                foreach (var p in players2)
                {
                    p.bCombat = false;
                }

                return true;
            }

            return false;
        }

        public bool IsTeamFight()
        {
            if (players1.Count > 1 && players2.Count > 1)
                return true;
            return false;
        }
    }

    public Action<TeamFightEvent> OnTeamFightEnd;
    public List<TeamFightEvent> _teamFightEvents;

    /// <summary>
    /// 记录玩家战术设置变化
    /// </summary>
    public Dictionary<int, int[]> _team1TacticSettings;

    #region Random

    public int _seed;
    public System.Random _random;

    public int Random(int aMin, int aMax)
    {
        int r;

        if (aMax - aMin == 0)
            r = aMin;

        else r = aMin + _random.Next() % (aMax - aMin);

        return r;
    }

    public float Random(float aMin, float aMax)
    {
        float r;

        if (aMax - aMin == 0)
            r = aMin;

        else r = aMin + ((float)_random.NextDouble()) * (aMax - aMin);

        return r;
    }

    #endregion

    /// <summary>
    /// 初始化游戏数据
    /// </summary>
    public bool Init(int seed, EMMatch match, int matchBOIndex,int myTeamIndex, EMTeam team1, EMTeamMember[] member1, EMTeam team2, EMTeamMember[] member2, MobaGameRecord RecordData, bool bChampionEffect = true, bool bChampionSkillEffect = true,bool bPlayerAttrbutionEffect = true,bool bOutputEnd =true,string AIUseTactic="")
    {
        _myTeamIndex = myTeamIndex;
        _bChampionEffect = bChampionEffect;
        _bPlayerAttrbutionEffect = bPlayerAttrbutionEffect;
        _bSkillEffect = bChampionSkillEffect;
        _bOutputEnd = bOutputEnd;


        _teamFightEvents = new List<TeamFightEvent>();

        _match = match;
        _matchBOIndex = matchBOIndex;
        _map = MobaCoreMap.LoadMapData("map_v2");
        _map.Init(this);

        _seed = seed;
        _random = new System.Random(_seed);
        _tickCount = 20;

        _teams = new MobaCoreTeam[2];
        _teams[0] = new MobaCoreTeam();
        _teams[1] = new MobaCoreTeam();

        _team1TacticSettings = new Dictionary<int, int[]>();

        _inReplay = RecordData != null;

        if (RecordData == null)
            _teams[0].Init(this, 0, team1, member1, AIUseTactic);
        else if (RecordData != null)
            _teams[0].Init(this, 0, team1, member1, AIUseTactic);

        if (GameManager.Exists)
            _teams[0]._team._club = RecordData == null ? team1.GetClub() : RecordData._club1;


        if (RecordData == null)
            _teams[1].Init(this, 1, team2, member2, AIUseTactic);
        else if (RecordData != null)
            _teams[1].Init(this, 1, team2, member2, AIUseTactic);

        if (GameManager.Exists)
            _teams[1]._team._club = RecordData == null ? team2.GetClub() : RecordData._club2;

        if (!_inReplay)
            RecordTeamTacticSettings(0);

        return true;
    }


    /// <summary>
    /// Tick游戏
    /// </summary>
    /// <returns>true 游戏结束</returns>
    public bool Tick()
    {
        LoadTeamTacticSettings(_tickCount);

        _tickCount++;

        #region Force End Game
        //60分钟强制结束战斗
        if (MobaGame.Instance.TickWaitTime <= 0)
        {
            if (_tickCount * _perTickTime >= 3600)
            {
#if UNITY_EDITOR
                Utility.LogError("Error Moba Sim Time...");
#endif
                foreach (var team in _teams)
                {
                    team._statistics._score = 1;
                    string str = "";
                    foreach (var player in team._players)
                    {
                        str += " " + team._side + player._playerPositionStr + player.Position;
                    }
                    str += " " + team.InEvent();

#if UNITY_EDITOR
                    Debug.LogError(str);
#endif
                }

                if (_teams[0]._statistics._kills >= _teams[1]._statistics._kills)
                    _teams[1]._statistics._score = 0;
                else
                    _teams[0]._statistics._score = 0;

                RecordResult();
                return true;
            }
        }
        //120分钟强制结束战斗
        else
        {
            if (_tickCount * _perTickTime >= 7200)
            {
                Utility.LogError("Error Moba Sim Time...");
                foreach (var team in _teams)
                {
                    string str = "";
                    foreach (var player in team._players)
                    {
                        str += " " + team._side + player._playerPositionStr + player.Position;
                    }
                    team._statistics._score = 1;
                    Debug.LogError(str);
                }

                if (_teams[0]._statistics._kills >= _teams[1]._statistics._kills)
                    _teams[1]._statistics._score = 0;
                else
                    _teams[0]._statistics._score = 0;

                RecordResult();
                return true;
            }
        }
        #endregion

        for (int i = 0; i < 2; i++)
        {
            this._teams[i]._statistics._score = 1;
            if (this._map._towers[i][MobaCoreTowerType.Nexus].IsDead())
            {
                this._teams[i]._statistics._score = 0;
                if(_bOutputEnd)
                {
                    RecordResult();
                }
                return true;
            }
        }

        _map.Tick(_tickCount);

        _teams[0].Tick(_tickCount);
        _teams[1].Tick(_tickCount);

        List<MobaCorePlayer> players = new List<MobaCorePlayer>();
        foreach(var t in _teams)
        {
            foreach(var p in t._players)
            {
                players.Add(p);
            }
        }

        players.Sort((x, y) => x.GetAgility().CompareTo(y.GetAgility()));

        bool addSpirit = _tickCount % _addSpiritTicks == 0;
        foreach (var p in players)
        {
            p.Tick(_tickCount);

            //每隔一段时间恢复选手精神
            if(addSpirit && p._spirit < 50)
            {
                float add = 10;
                if (p._spirit > 40)
                    add = 50 - p._spirit;

                p.ChangeSpirit(add);
            }
        }

        //团战
        for(int i=0;i< _teamFightEvents.Count;i++)
        {
            if(!_teamFightEvents[i].end)
            {
                if( _teamFightEvents[i].Tick(_tickCount))
                {
                    if (OnTeamFightEnd != null)
                        OnTeamFightEnd(_teamFightEvents[i]);
                }
            }
        }

        return false;
    }


    /// <summary>
    /// 团战爆发
    /// </summary>
    /// <returns></returns>
    public void Combat(List<MobaCorePlayer> allies, List<MobaCorePlayer> enemys, Vector2 position)
    {
        TeamFightEvent fight = new TeamFightEvent(allies, enemys, position, RealTime);
        this._teamFightEvents.Add(fight);

        foreach (var p in allies)
        {
            p.Combat(position,fight);
        }

        foreach (var p in enemys)
        {
            p.Combat(position,fight);
        }
    }

    public void RecordTeamTacticSettings(int key)
    {
        int[] settings = Utility.Clone(_teams[0]._team._data.mobaLineupData.teamInstruction);
        if (!_team1TacticSettings.ContainsKey(key))
            _team1TacticSettings.Add(key, settings);
        else _team1TacticSettings[key] = settings;
    }

    public void LoadTeamTacticSettings(int key)
    {
        if(_inReplay && null != _team1TacticSettings)
        {
            if(_team1TacticSettings.ContainsKey(key))
            {
                _teams[0]._team._data.mobaLineupData.teamInstruction = _team1TacticSettings[key];
                MobaGame.Instance.EventController.ChangeStrategy(false);
            }
        }
    }

    /// <summary>
    /// 比赛结果的统计
    /// </summary>
    /// <returns></returns>
    void RecordResult()
    {
        if (!_inReplay)
        {
            if (GameManager.Instance._gameMode == GameMode.Club)
            {
                MobaGameRecord record = new MobaGameRecord(this);
                _replayFileName = record._saveName;
                string filePath = record.Save();
                if (_match != null)
                    _match.ReplayFile.Add(filePath); //存储录像 并把录像file存到match里

                DebugManager.DebugWarning("Record saved as " + filePath);
            }
        }

        if (_match == null)
            return;


        EMMatch match = _match;
        MobaCoreTeam mobaTeam1 = _teams[0];
        MobaCoreTeam mobaTeam2 = _teams[1];
        if (_teams[1]._team._data.id == match.Team1Id)
        {
            mobaTeam1 = _teams[1];
            mobaTeam2 = _teams[0];
        }


        EMMatch.DMatchResult result;
        if (null == match.Result)
        {
            result = new EMMatch.DMatchResult();
            match.Result = result;
        }
        result = match.Result;
        

        //记录总时长
        if (null == result.totalTickCount)
        {
            result.totalTickCount = new List<int>();
        }
        result.totalTickCount.Add(_tickCount);

        result.scroe[0] += mobaTeam1._statistics._score;
        result.scroe[1] += mobaTeam2._statistics._score;

        int old = result.team1.Length;
        Array.Resize(ref result.team1, result.team1.Length + 5);
        Array.Resize(ref result.team2, result.team2.Length + 5);

        for (int i = old; i < old + 5; i++)
        {
            result.team1[i] = new EMMatch.DMatchResultPerson();
            EMMatch.DMatchResultPerson p = result.team1[i];
            p.kill = mobaTeam1._players[i - old]._playerStatistics.kill;
            p.dead = mobaTeam1._players[i - old]._playerStatistics.dead;
            p.assist = mobaTeam1._players[i - old]._playerStatistics.assist;
            p.eco = (int)mobaTeam1._players[i - old].GoldHave;
            p.teamId = mobaTeam1._team._data.id;
            p.teamMemberId = mobaTeam1._players[i - old]._teamMember._data.id;

            result.team2[i] = new EMMatch.DMatchResultPerson();
            p = result.team2[i];
            p.kill = mobaTeam2._players[i - old]._playerStatistics.kill;
            p.dead = mobaTeam2._players[i - old]._playerStatistics.dead;
            p.assist = mobaTeam2._players[i - old]._playerStatistics.assist;
            p.eco = (int)mobaTeam2._players[i - old].GoldHave;
            p.teamId = mobaTeam2._team._data.id;
            p.teamMemberId = mobaTeam2._players[i - old]._teamMember._data.id;
        }

        #region 获胜类型

        if (result.scroe[0] > result.scroe[1])
        {
            if ((float)mobaTeam1._statistics._towers > (float)mobaTeam2._statistics._towers * 1.3f)
            {
                result.winType = EMMatch.WinType.winBig;
            }
            else if ((float)mobaTeam1._statistics._towers > (float)mobaTeam2._statistics._towers * 1.15f)
            {
                result.winType = EMMatch.WinType.win;
            }
            else if ((float)mobaTeam1._statistics._towers > (float)mobaTeam2._statistics._towers * 0.95f)
            {
                result.winType = EMMatch.WinType.winSmall;
            }
        }
        else if (result.scroe[0] < result.scroe[1])
        {
            if ((float)mobaTeam2._statistics._towers > (float)mobaTeam1._statistics._towers * 1.3f)
            {
                result.winType = EMMatch.WinType.loseBig;
            }
            else if ((float)mobaTeam2._statistics._towers > (float)mobaTeam1._statistics._towers * 1.15f)
            {
                result.winType = EMMatch.WinType.lose;
            }
            else if ((float)mobaTeam2._statistics._towers > (float)mobaTeam1._statistics._towers * 0.95f)
            {
                result.winType = EMMatch.WinType.loseSmall;
            }
        }

        #endregion

        if (!_inReplay)
            match.SimMatch();
    }


    /// <summary>
    /// 得到我方战队
    /// </summary>
    /// <returns></returns>
    public MobaCoreTeam GetMyTeam()
    {
        return _teams[_myTeamIndex];
    }

    /// <summary>
    /// 得到敌方战队
    /// </summary>
    /// <returns></returns>
    public MobaCoreTeam GetMyOpTeam()
    {
        return _teams[1 -_myTeamIndex];
    }
}

   