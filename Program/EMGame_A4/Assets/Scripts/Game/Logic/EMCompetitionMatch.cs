using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Globalization;
using System.Reflection;
using LuaInterface;
using System.Linq;
using XL.Game.Language;


/// <summary>
/// 比赛
/// </summary>
[Serializable]
public class EMMatch : ICloneable
{
    public enum WinType
    {
        winBig,//大胜
        win,//�?
        winSmall,//险胜
        winCount,
        loseBig,//大败
        lose,//�?
        loseSmall,//险败
        loseCount
    }

    /// <summary>
    /// 单场比赛 个人结果  
    /// </summary>
    [Serializable]
    public class DMatchResultPerson
    {
        public int teamMemberId;
        public int teamId;
        public int kill;
        public int dead;
        public int assist;
        public int eco;
        public float rating
        {
            get { return Utility.GetRating(kill, dead, assist); }
        }
        private int addFans;
        public int AddFans
        {
            get
            {
                return addFans;
            }

            set
            {
                int valueFans = GameManager.Instance._game._mediaPublicityManager.GetImpression(EMMediaAudience.Audience);
                LuaManager.CfgImpressionLevel im = LuaManager.Instance.GetImpressionLevelByValue(valueFans);
                addFans = value;
                if (value>0)
                {
                    addFans_MediaImpression = (int)(addFans * (im.followAdd-1f));
                }
            }
        }

        public int addFans_MediaImpression;
        public int ratingRank;
        public int addEndurance;
        public float addExp;
        public string noAddExpReason;
        public string originalEmotion;
        public string addEmotion;
        public List<List<EMTeamMember.MemberSkillItem>> skillItems;
        public Dictionary<string, int> heroUnderstand;

        public void AddHeroUnderstand(string exp, int count)
        {
            if (count == 0)
                return;

            if (null == heroUnderstand)
                heroUnderstand = new Dictionary<string, int>();

            if (heroUnderstand.ContainsKey(exp))
                heroUnderstand[exp] += count;
            else
                heroUnderstand[exp] = count;
        }
    }

    /// <summary>
    /// 单场比赛结果  
    /// </summary>
    [Serializable]
    public class DMatchResult
    {
        public DMatchResultPerson[] team1 = new DMatchResultPerson[5];
        public DMatchResultPerson[] team2 = new DMatchResultPerson[5];
        public int[] scroe = new int[2];
        public List<int> history = new List<int>();
        public List<int[]> detailScore = new List<int[]>();
        public List<int> totalTickCount = new List<int>();
        public int matchRevenue;
        public WinType winType;
        public Dictionary<int, int> mapTacticEXP;

        public DMatchResult()
        {
            this.scroe = new int[2];
            this.team1 = new EMMatch.DMatchResultPerson[0];
            this.team2 = new EMMatch.DMatchResultPerson[0];
        }

        public DMatchResultPerson[] GetTargetTeam1Player(int index)
        {
            if (index < 0 || index * 5 + 5 > team1.Length)
                return team1;

            DMatchResultPerson[] result = new DMatchResultPerson[5];
            for (int i = index * 5; i < index * 5 + 5; i++)
            {
                result[i - index * 5] = team1[i];
            }

            return result;
        }

        public DMatchResultPerson[] GetTargetTeam2Player(int index)
        {
            if (index < 0 || index * 5 + 5 > team2.Length)
                return team2;

            DMatchResultPerson[] result = new DMatchResultPerson[5];
            for (int i = index * 5; i < index * 5 + 5; i++)
            {
                result[i - index * 5] = team2[i];
            }

            return result;
        }

        public DMatchResultPerson[] GetFinalTeam1Player()
        {
            if (team1.Length == 5)
                return team1;

            List<DMatchResultPerson> result = new List<DMatchResultPerson>();
            foreach (var item in team1)
            {
                if(null == result.Find((n)=>(n.teamMemberId == item.teamMemberId)))
                {
                    result.Add(item);
                }
            }
            return result.ToArray();
        }

        public DMatchResultPerson[] GetFinalTeam2Player()
        {
            if (team2.Length == 5)
                return team2;

            List<DMatchResultPerson> result = new List<DMatchResultPerson>();
            foreach (var item in team2)
            {
                if (null == result.Find((n) => (n.teamMemberId == item.teamMemberId)))
                {
                    result.Add(item);
                }
            }
            return result.ToArray();
        }

        public DMatchResultPerson[] GetTotalTeam1Player()
        {
            if (team1.Length == 5)
                return team1;

            List<DMatchResultPerson> result = new List<DMatchResultPerson>();
            foreach (var item in team1)
            {
                DMatchResultPerson person = result.Find((n) => (n.teamMemberId == item.teamMemberId));
                if (null == person)
                {
                    person = new DMatchResultPerson();
                    person.teamMemberId = item.teamMemberId;
                    person.teamId = item.teamId;
                    person.heroUnderstand = new Dictionary<string, int>();
                    result.Add(person);
                }

                person.addExp += item.addExp;
                person.addEndurance += item.addEndurance;

                if (GameManager.Instance._game.gameType == EMGameType.MOBA)
                {
                    foreach (var understand in item.heroUnderstand)
                        person.AddHeroUnderstand(understand.Key, understand.Value);
                }

                person.AddFans += item.AddFans;

                if (!string.IsNullOrEmpty(item.originalEmotion))
                    person.originalEmotion = item.originalEmotion;
                if (!string.IsNullOrEmpty(item.addEmotion))
                    person.addEmotion = item.addEmotion;
                if(!string.IsNullOrEmpty(item.noAddExpReason))
                    person.noAddExpReason = item.noAddExpReason;
            }

            return result.ToArray();
        }

        public DMatchResultPerson[] GetTotalTeam2Player()
        {
            if (team2.Length == 5)
                return team2;

            List<DMatchResultPerson> result = new List<DMatchResultPerson>();
            foreach (var item in team2)
            {
                DMatchResultPerson person = result.Find((n) => (n.teamMemberId == item.teamMemberId));
                if (null == person)
                {
                    person = new DMatchResultPerson();
                    person.teamMemberId = item.teamMemberId;
                    person.teamId = item.teamId;
                    person.heroUnderstand = new Dictionary<string, int>();
                    result.Add(person);
                }

                person.addExp += item.addExp;
                person.addEndurance += item.addEndurance;

                if (GameManager.Instance._game.gameType == EMGameType.MOBA)
                {
                    foreach (var understand in item.heroUnderstand)
                        person.AddHeroUnderstand(understand.Key, understand.Value);
                }

                person.AddFans += item.AddFans;

                if (!string.IsNullOrEmpty(item.originalEmotion))
                    person.originalEmotion = item.originalEmotion;
                if (!string.IsNullOrEmpty(item.addEmotion))
                    person.addEmotion = item.addEmotion;
                if (!string.IsNullOrEmpty(item.noAddExpReason))
                    person.noAddExpReason = item.noAddExpReason;
            }

            return result.ToArray();
        }
    }

    private List<string> _replayFile;
    public List<string> ReplayFile
    {
        get
        {
            if (null == _replayFile)
                _replayFile = new List<string>();

            return _replayFile;
        }
    }

    public int _matchId;
    public int _seasonId;//赛季id
    public DateTime _date;
    public CompetitionPhase _phase;
    public int _group;
    public int _round;

    public EMCupCompetitionSystem _gameSystem;
    public int WinCount { get { return (int)_gameSystem / 2 + 1; } }

    private List<int> _fpsMapIds;
    public List<int> FpsMapIds
    {
        get
        {
            if(_fpsMapIds==null)
                _fpsMapIds = new List<int>();
            return _fpsMapIds;
        }
    }

    public bool _isPractice;

    public bool _isCup;
    public int _cupID;
    public EMGameType _cupGameType;
    public EMCupCompetitionType _cupType;
    public int _cupParam;
    public bool _isDETLoserMatch; //双败赛败者组比赛标识

    public int _team1IdIndex;
    public int _team2IdIndex;

    public List<int> _team1CupIndex; //[0] Match ID [1] 0 win 1 lose
    public List<int> _team2CupIndex; //[0] Match ID [1] 0 win 1 lose

    public int _team1Id, _team2Id;

    private DMatchResult _result;
    public DMatchResult Result
    {
        get { return _result; }
        set { _result = value; }
    }

    public bool IsEnd
    {
        get { return Result != null && (Result.scroe[0] >= WinCount || Result.scroe[1] >= WinCount); }
    }

    public int Team1Id
    {
        get
        {
            if (GameManager.Instance._gameMode == GameMode.Club)
            {
                if (_phase == CompetitionPhase.Relegation)
                {
                    int t1 = RealTeam1Id, t2 = RealTeam2Id;
                    if (GameManager.Instance._game.IsPlayerTeam(t2))
                        _team1Id = t2;
                    else
                        _team1Id = t1;
                }

                if (_team1Id <= 0)
                {
                    int t1 = RealTeam1Id, t2 = RealTeam2Id;
                    if (GameManager.Instance._game.IsPlayerTeam(t2))
                        _team1Id = t2;
                    else
                        _team1Id = t1;
                }
            }
            return _team1Id;
        }
    }

    public int Team2Id
    {
        get
        {
            if (GameManager.Instance._gameMode == GameMode.Club)
            {
                if (_phase == CompetitionPhase.Relegation)
                {
                    int t1 = RealTeam1Id, t2 = RealTeam2Id;
                    if (GameManager.Instance._game.IsPlayerTeam(t2))
                        _team2Id = t1;
                    else
                        _team2Id = t2;
                }

                if (_team2Id <= 0)
                {
                    int t1 = RealTeam1Id, t2 = RealTeam2Id;
                    if (GameManager.Instance._game.IsPlayerTeam(t2))
                        _team2Id = t1;
                    else
                        _team2Id = t2;
                }
            }
            return _team2Id;
        }
    }

    public int RealTeam1Id
    {
        get
        {
            if (_isCup || IsFriendMatch)
            {
                return _team1IdIndex;
            }
            else if (_phase == CompetitionPhase.Relegation)
            {
                EMSeason cpData = GameManager.Instance._game.GetSeason(_seasonId);

                if (_team1IdIndex > cpData.GetCompetitionConst().teamCount / 2)
                {
                    //本联赛队�???
                    int teamid = cpData._rankData[_team1IdIndex].teamId;
                    return teamid;
                }
                else
                {
                    //低级联赛队伍
                    EMCompetition lowerCp = GameManager.Instance._game.GetCompetition(cpData.GetCompetitionConst().lastId);
                    EMSeason lowerCpData = lowerCp.GetSeason(cpData._startYear, cpData._startDayIndex);
                    int teamid = lowerCpData._rankData[_team1IdIndex].teamId;
                    return teamid;
                }
            }
            else
            {
                EMSeason cpData = GameManager.Instance._game.GetSeason(_seasonId);
                return cpData._teams[_team1IdIndex];
            }
        }
    }
    public int RealTeam2Id
    {
        get
        {
            if (_isCup || IsFriendMatch)
                return _team2IdIndex;
            else if (_phase == CompetitionPhase.Relegation)
            {
                EMSeason cpData = GameManager.Instance._game.GetSeason(_seasonId);

                if (_team2IdIndex > cpData.GetCompetitionConst().teamCount / 2)
                {
                    //本联赛队�???
                    int teamid = cpData._rankData[_team2IdIndex].teamId;
                    return teamid;
                }
                else
                {
                    //低级联赛队伍
                    EMCompetition lowerCp = GameManager.Instance._game.GetCompetition(cpData.GetCompetitionConst().lastId);
                    EMSeason lowerCpData = lowerCp.GetSeason(cpData._startYear, cpData._startDayIndex);
                    int teamid = lowerCpData._rankData[_team2IdIndex].teamId;
                    return teamid;
                }
            }
            else
            {
                EMSeason cpData = GameManager.Instance._game.GetSeason(_seasonId);
                return cpData._teams[_team2IdIndex];
            }
        }
    }

    public bool IsFriendMatch
    {
        get
        {
            if (_seasonId < (int)EMGameType.Count)
                return true;
            return false;
        }
    }

    [NonSerialized]
    public Action _onMatchEnd;
    [NonSerialized]
    public NodeCanvas.DialogueTrees.DialogueTree _loseEndDialogue;

    public int CompetitionId
    {
        get
        {
            return GameManager.Instance._game.GetSeason(_seasonId)._competitionId;
        }
    }

    public string phaseText
    {
        get
        {
            string phase = Language.Instance.GetText("STRINGS.UI.PREGAME.GAMEINFO." + _phase.ToString().ToUpper());
            return phase;
        }
    }

    public string roundText
    {
        get
        {
            string round = Language.Instance.GetText("STRINGS.UI.PREGAME.COMMON.GAMECOUNT");
            string roundtext = string.Format(round, (_round + 1).ToString());
            return roundtext;
        }
    }

    public string holdTypeText
    {
        get
        {
            return _gameSystem.ToString();
        }
    }

    public EMTeam Team1
    {
        get { return GameManager.Instance.GetTeam(Team1Id); }
    }

    public EMTeam Team2
    {
        get { return GameManager.Instance.GetTeam(Team2Id); }
    }

    public EMClub Club1
    {
        get
        {
            int clubId = GameManager.Instance.GetTeam(Team1Id)._data.clubId;
            EMClub club = GameManager.Instance.GetClub(clubId);
            return club;
        }
    }

    public EMClub Club2
    {
        get
        {
            int clubId = GameManager.Instance.GetTeam(Team2Id)._data.clubId;
            EMClub club = GameManager.Instance.GetClub(clubId);
            return club;
        }
    }

    public EMMatch()
    {
        _gameSystem = EMCupCompetitionSystem.BO1;
    }

    public void PreMatch()
    {
        int teamID = GameManager.Instance._game.GetPlayerTeam()._data.id;
        if (Team1Id == teamID || Team2Id == teamID)
        {
            GameManager.Instance._game._emailManager.SendPreMatch(this);
        }
    }

    public void EndAIMatch()
    {
        //AI 比赛的模拟是个问�??!
        if(null == Result)
            Result = new DMatchResult();

        #region 比分的模�??

        if (Team1Id <= 0)
        {
            Result.scroe[1] = WinCount;
        }
        else if (Team2Id <= 0)
        {
            Result.scroe[0] = WinCount;
        }
        else
        {
            //1.比分
            float t1Overall = Team1.GetTeamOverall();
            float t2Overall = Team2.GetTeamOverall();

            t1Overall = t1Overall * t1Overall;
            t2Overall = t2Overall * t2Overall;

            t1Overall = t1Overall * t1Overall;
            t2Overall = t2Overall * t2Overall; //总评的四次方来随机

            float current = UnityEngine.Random.Range(0f, t1Overall + t2Overall);
            //t1 win
            if (current < t1Overall)
            {
                //if (isMoba)
                {
                    Result.scroe[0] = WinCount;
                    Result.scroe[1] = Utility.Random(GameManager.Instance._random, 0, WinCount);
                    Result.winType = (WinType)UnityEngine.Random.Range(0, (int)WinType.winCount);
                }
                //else// if (Team1._data.game == EMGameType.FPS)
                //{
                //    Result.scroe[0] = 16;
                //    Result.scroe[1] = UnityEngine.Random.Range(1, 16);
                //}

            }
            //t2 win
            else
            {
                //if (Team1._data.game == EMGameType.MOBA)
                {
                    Result.scroe[0] = Utility.Random(GameManager.Instance._random, 0, WinCount);
                    Result.scroe[1] = WinCount;
                }
                //else if (Team1._data.game == EMGameType.FPS)
                //{
                //    Result.scroe[0] = UnityEngine.Random.Range(1, 16);
                //    Result.scroe[1] = 16;
                //}
            }
        }
        #endregion

        #region 获胜类型

        if (Team1._data.game == EMGameType.MOBA)
        {
            if(Result.scroe[0] > 0)
                Result.winType = (WinType)UnityEngine.Random.Range(0, (int)WinType.winCount);
            else
                Result.winType = (WinType)UnityEngine.Random.Range((int)WinType.winCount + 1, (int)WinType.loseCount);
        }
        else if (Team1._data.game == EMGameType.FPS)
        {
            int abs = Result.scroe[0] - Result.scroe[1];

            if(Result.scroe[0] + Result.scroe[1] == 1) //BO1
            {
                int result = Utility.Random(GameManager.Instance._random, 0, 3);
                if(abs > 0)
                {
                    if(result == 0) Result.winType = WinType.winBig;
                    else if (result == 1) Result.winType = WinType.winSmall;
                    else if (result == 2) Result.winType = WinType.win;
                }
                else
                {
                    if (result == 0) Result.winType = WinType.loseBig;
                    else if (result == 1) Result.winType = WinType.loseSmall;
                    else if (result == 2) Result.winType = WinType.lose;
                }
            }
            else
            {
                if(abs >= 3)
                    Result.winType = WinType.winBig;
                else if(abs >= 2)
                    Result.winType = WinType.win;
                else if(abs >= 1)
                    Result.winType = WinType.winSmall;
                else if (abs <= -3)
                    Result.winType = WinType.loseBig;
                else if (abs <= -2)
                    Result.winType = WinType.lose;
                else
                    Result.winType = WinType.loseSmall;
            }

            ////大胜
            //if (abs >= 8)
            //{
            //    Result.winType = WinType.winBig;
            //}
            ////小胜
            //else if (abs <= 3 && abs > 0)
            //{
            //    Result.winType = WinType.winSmall;
            //}
            ////一般胜�??
            //else if (abs > 3)
            //{
            //    Result.winType = WinType.win;
            //}
            //else if (abs <= -8)
            //{
            //    Result.winType = WinType.loseBig;
            //}
            //else if (abs < -3)
            //{
            //    Result.winType = WinType.loseSmall;
            //}
            //else
            //    Result.winType = WinType.lose;
        }

        if(GameManager.Instance._debugMode)
            Result.winType = WinType.win;

        #endregion

        Result.team1 = new DMatchResultPerson[5];
        Result.team2 = new DMatchResultPerson[5];

        //3.数据统计
        for (int i = 0; i < Result.team1.Length; i++)
        {
            if(null == Result.team1[i])
                Result.team1[i] = new EMMatch.DMatchResultPerson();
            EMMatch.DMatchResultPerson p = Result.team1[i];
            p.teamId = Team1Id;
            p.teamMemberId = Team1._data.members[i];

            EMTeamMember m = GameManager.Instance._game.GetTeamMember(p.teamMemberId);
            m._todayMatch = true;//今天有没有训练，伤病计算�?

            int[] kda = EMDataFunctionTeamMember.GetMatchSimStats(m, Team1, Result.winType);

            p.kill = kda[0];
            p.dead = kda[1];
            p.assist = kda[2];

            if (null == Result.team2[i])
                Result.team2[i] = new EMMatch.DMatchResultPerson();
            p = Result.team2[i];
            p.teamId = Team2Id;

            if (Team2Id > 0)
            {
                p.teamMemberId = Team2._data.members[i];

                m = GameManager.Instance._game.GetTeamMember(p.teamMemberId);
                m._todayMatch = true;//今天有没有训练，伤病计算�?

                WinType winType = WinType.lose;
                if ((int)Result.winType < (int)WinType.winCount)
                {
                    winType = (WinType)((int)Result.winType + 4);
                }
                else
                {
                    winType = (WinType)((int)Result.winType - 4);
                }
                kda = EMDataFunctionTeamMember.GetMatchSimStats(m, Team2, winType);

                p.kill = kda[0];
                p.dead = kda[1];
                p.assist = kda[2];
            }
            //p.kill = UnityEngine.Random.Range(0, 10);
            //p.dead = UnityEngine.Random.Range(0, 10);
            //p.assist = UnityEngine.Random.Range(0, 10);

        }
    }

    public void EndPlayerMatch()
    {
        DMatchResultPerson[] team1 = Result.GetTargetTeam1Player(Result.history.Count);
        DMatchResultPerson[] team2 = Result.GetTargetTeam2Player(Result.history.Count);

        #region  今天有没有比赛，伤病计算
        foreach (var i in Team1._data.members)
        {
            EMTeamMember m = GameManager.Instance._game.GetTeamMember(i);
            m._todayMatch = false;
        }

        foreach (var i in Team2._data.members)
        {
            EMTeamMember m = GameManager.Instance._game.GetTeamMember(i);
            m._todayMatch = false;
        }

        for (int i = 0; i < team1.Length; i++)
        {
            EMTeamMember m = GameManager.Instance._game.GetTeamMember(Team1._data.members[i]);
            m._todayMatch = true;
            m = GameManager.Instance._game.GetTeamMember(Team2._data.members[i]);
            m._todayMatch = true;
        }
        #endregion

        #region 记录BO赛制胜负记录
        bool isMoba = Team1._data.game == EMGameType.MOBA;
        bool Team1Win = isMoba ? MobaGame.Instance.GetTeam(0)._statistics._score > 0 : CSGameManager.Instance._teams[0]._gameStatistics._winRound > CSGameManager.Instance._teams[1]._gameStatistics._winRound;
        Result.history.Add(Team1Win ? 0 : 1); //记录BO赛制胜负记录
        #endregion

        #region 队内rating 排名计算

        for(int teamIndex=0; teamIndex < 2; teamIndex++)
        {
            DMatchResultPerson[] teammembers = team1;
            if (teamIndex==1)
                teammembers = team2;

            List<float> rating = new List<float>();
            for (int i = 0; i < teammembers.Length; i++)
            {
                rating.Add(teammembers[i].rating);
            }
            rating.Sort((x, y) => (y.CompareTo(x)));

            for (int i = 0; i < teammembers.Length; i++)
            {
                for (int j = 0; j < rating.Count; j++)
                {
                    if (teammembers[i].rating == rating[j])
                    {
                        teammembers[i].ratingRank = j + 1;
                        break;
                    }
                }
            }
        }




        #endregion

        #region 耐力消耗 突破相关数据记录 对手了解度增加

        for (int teamIndex = 0; teamIndex < 2; teamIndex++)
        {
            DMatchResultPerson[] teammembers = team1;
            if (teamIndex == 1)
                teammembers = team2;

            for (int i = 0; i < teammembers.Length; i++)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(teammembers[i].teamMemberId);
                if (member.IsPlayerMember())
                {
                    //耐力消耗
                    member.AddEndurance(-1);
                    teammembers[i].addEndurance += -1;

                    //突破相关数据记录
                    if (member.upgradeData.claim == EMTeamMemberClaimID.ToGetKills || member.upgradeData.claim == EMTeamMemberClaimID.ToGetKillsInDays)
                    {
                        if (member.upgradeData.claimParam.Count == 0)
                            member.upgradeData.claimParam.Add(0);
                        member.upgradeData.claimParam[0] += teammembers[i].kill;
                    }
                    else if (member.upgradeData.claim == EMTeamMemberClaimID.ToGetAssists || member.upgradeData.claim == EMTeamMemberClaimID.ToGetAssistsInDays)
                    {
                        if (member.upgradeData.claimParam.Count == 0)
                            member.upgradeData.claimParam.Add(0);
                        member.upgradeData.claimParam[0] += teammembers[i].assist;
                    }
                    else if (member.upgradeData.claim == EMTeamMemberClaimID.ToGetMatchTimes || member.upgradeData.claim == EMTeamMemberClaimID.ToGetMatchTimesInDays)
                    {
                        if (member.upgradeData.claimParam.Count == 0)
                            member.upgradeData.claimParam.Add(0);
                        member.upgradeData.claimParam[0] += 1;
                    }
                    else if (member.upgradeData.claim == EMTeamMemberClaimID.ToGetWinMatchTimes || member.upgradeData.claim == EMTeamMemberClaimID.ToGetWinMatchTimesInDays)
                    {
                        if (member.upgradeData.claimParam.Count == 0)
                            member.upgradeData.claimParam.Add(0);
                        if (Team1Win && teamIndex==0)
                            member.upgradeData.claimParam[0] += 1;
                        else if (!Team1Win && teamIndex==1)
                            member.upgradeData.claimParam[0] += 1;
                    }
                    else if (member.upgradeData.claim == EMTeamMemberClaimID.ToGetMatchTimesWithLimitDie || member.upgradeData.claim == EMTeamMemberClaimID.ToGetMatchTimesWithLimitDieInDays)
                    {
                        for (int j = member.upgradeData.claimParam.Count; j < 2; j++)
                            member.upgradeData.claimParam.Add(0);
                        member.upgradeData.claimParam[0] += 1;
                        member.upgradeData.claimParam[1] += teammembers[i].dead;
                    }
                }
                else ///对手了解度增加
                {
                    member.AddKnowledge(LuaManager.Instance.GetCurrentUnderstandPlayerByMatch(), LuaManager.Instance.GetPotentialUnderstandPlayerByMatch());
                }
            }
        }
        #endregion

        #region 经验获取
        //每人每个BO获得的比赛经验 = 基本经验 * (1 + 场上表现加成 + MVP加成 + 胜负加成)
        //基本经验 = if (选手能力星级 > 敌方最大能力星级 + A, true = B， false = 0)，A = 0.5, B = 0.34
        //场上表现加成 = if (选手KDA是同队KDA前2， true = A, false = 0),A = 0.5
        //MVP加成 = if (选手是单场MVP， true = A, false = 0),A = 0.5
        //胜负加成 = if (选手战队获胜， true = A, false = 0),A = 0.5

        for (int teamIndex = 0; teamIndex < 2; teamIndex++)
        {
            DMatchResultPerson[] teammembers = team1;
            DMatchResultPerson[] teammembersEnemy = Result.team2;
            if (teamIndex == 1)
            {
                teammembers = team2;
                teammembersEnemy = team1;
            }
                
            float maxEnemyOverall = 0;
            foreach (var m in teammembersEnemy)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(m.teamMemberId);
                if (member.OverallAbility > maxEnemyOverall)
                    maxEnemyOverall = member.OverallAbility;
            }

            for (int i = 0; i < teammembers.Length; i++)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(teammembers[i].teamMemberId);
                float baseExp = (member.OverallAbility > maxEnemyOverall + 240) ? 0 : 0.34f;
                float showExp = 0;
                float mvpExp = 0;
                float winExp = 0;
                showExp = teammembers[i].ratingRank <= 2 ? 0.5f : 0;
 
                if ((Team1Win && teamIndex==0) || (!Team1Win && teamIndex == 1))
                {
                    mvpExp = teammembers[i].ratingRank == 1 ? 0.5f : 0;
                    winExp = 0.5f;
                }

                float exp = baseExp * (1 + showExp + mvpExp + winExp);
                exp = member.AddExperience(exp);

                teammembers[i].addExp += exp;
                if (teammembers[i].addExp == 0)
                {
                    if (baseExp == 0)
                    {
                        teammembers[i].noAddExpReason = "STRINGS.UI.EMAIL.GAMEEND.RIVALSTOOWEAK";
                    }
                }
                if (member.PotentialIsFull)
                {
                    teammembers[i].addExp = 0;
                    teammembers[i].noAddExpReason = "STRINGS.UI.TRAINING.BASE.POTENTIALISFULL";
                }
            }
        }
        #endregion

        #region 技巧，理解材料产出(旧), 现产出英雄理解经验

        if(isMoba)
        {
            System.Random random = GameManager.Instance._random;

            foreach (var player in team1)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(player.teamMemberId);

                foreach (var skill in member.skills)
                {
                    if (skill.skill == member.mobaGameUseHeroSkill && skill.hideTimes > 0)
                        skill.hideTimes--;
                }

                if(null == player.heroUnderstand)
                    player.heroUnderstand = new Dictionary<string, int>();

                ////选手星级-0.8<对手平均星级时
                //bool satisfy = member.Overall - 16f < averageStar;
                ////基础产出
                //player.AddHeroUnderstand(member.mobaGameUseHero.ToString(), LuaManager.Instance.GetMobaHeroUnderstandOutPutBase(random, satisfy));
                ////胜利额外产出
                //if(Team1Win)
                //    player.AddHeroUnderstand(member.mobaGameUseHero.ToString(), LuaManager.Instance.GetMobaHeroUnderstandOutPutWin(random, satisfy));
                ////胜利通用产出(25%概率产出)
                //if (Team1Win)
                //{
                //    if(Utility.RandomValid(random, 0f, 1f, 0.25f))
                //    {
                //        LuaManager.CfgChampions cfgHero = LuaManager.Instance._cfgGetHeroData(member.mobaGameUseHero);
                //        string role = cfgHero.role[Utility.Random(random, 0, cfgHero.role.Length)];
                //        player.AddHeroUnderstand(role, LuaManager.Instance.GetMobaHeroUnderstandOutPutWinCommon(random, satisfy));
                //    }
                //}

                int skillLevel = 1;
                EMTeamMember.MemberSkill memberSkill = member.GetSkill(member.mobaGameUseHeroSkillIndex);
                if(null != memberSkill)
                {
                    skillLevel = memberSkill.star;
                }

                //英雄理解
                int heroUnderstandOutput = LuaManager.Instance.GetMobaMatchHeroUnderstandOutput(skillLevel, member.OverallStar, Team1Win, random);
                if (heroUnderstandOutput > 0)
                {
                    player.AddHeroUnderstand(member.mobaGameUseHero.ToString(), heroUnderstandOutput);
                }

                //通用理解
                int commonUnderstandOutput = LuaManager.Instance.GetMobaMatchCommonUnderstandOutput(skillLevel, Team1Win, random);
                if(commonUnderstandOutput > 0)
                {
                    LuaManager.CfgChampions cfgHero = LuaManager.Instance._cfgGetHeroData(member.mobaGameUseHero);
                    string role = cfgHero.role[Utility.Random(random, 0, cfgHero.role.Length)];
                    player.AddHeroUnderstand(role, commonUnderstandOutput);
                }

                //应用产出
                foreach (var understand in player.heroUnderstand)
                {
                    member.ChangeTargetHeroUnderstandExp(understand.Key, understand.Value);
                }

                /** 旧产出
                LuaManager.CfgMobaSkillMatchOutput cfgOutput = LuaManager.Instance.GetCfgMobaSkillMatchOutput(member.Overall / 20);
                LuaManager.CfgChampions cfgHero = LuaManager.Instance._cfgGetHeroData(member.mobaGameUseHero);

                if (player.skillItems == null)
                    player.skillItems = new List<List<EMTeamMember.MemberSkillItem>>();

                List<EMTeamMember.MemberSkillItem> items = new List<EMTeamMember.MemberSkillItem>();
                player.skillItems.Add(items);

                //英雄理解
                int num = Utility.Random(random, cfgOutput.heroNum[0], cfgOutput.heroNum[1] + 1);
                float heroWeightValue = member.Overall / 20 - cfgOutput.star;
                heroWeightValue = Mathf.Clamp(heroWeightValue, 0, 0.5f);

                List<int> weightBase = cfgOutput.weight[(int)(heroWeightValue / 0.1f)];
                int heroWeightTotal = weightBase[0] + weightBase[1] + weightBase[2];
                int[] heroWeight = new int[] { weightBase[0], weightBase[0] + weightBase[1], heroWeightTotal };

                int baseLevel = member.GetHeroSkillLevel(member.mobaGameUseHero);

                for (int i = 0; i < num; i++)
                {
                    if (Utility.RandomValid(random, 0, 1, cfgOutput.hero))
                    {
                        int weight = Utility.Random(random, 0, heroWeightTotal);
                        if (weight < heroWeight[0]) //同英雄同星级理解
                        {
                            member.AddSkillUnderstanding(EMMobaUnderstandType.HeroSpecified, Mathf.Clamp(baseLevel, 1, cfgOutput.materialLevel), member.mobaGameUseHero.ToString());
                            items.Add(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, Mathf.Clamp(baseLevel, 1, cfgOutput.materialLevel), member.mobaGameUseHero.ToString()));
                        }
                        else if (weight < heroWeight[1]) //同英雄+1星级理解
                        {
                            member.AddSkillUnderstanding(EMMobaUnderstandType.HeroSpecified, Mathf.Clamp(baseLevel + 1, 1, cfgOutput.materialLevel), member.mobaGameUseHero.ToString());
                            items.Add(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroSpecified, Mathf.Clamp(baseLevel + 1, 1, cfgOutput.materialLevel), member.mobaGameUseHero.ToString()));
                        }
                        else //同英雄-1星级通用定位理解
                        {
                            string[] idle = cfgHero.role;
                            string character = idle[Utility.Random(random, 0, idle.Length)];
                            member.AddSkillUnderstanding(EMMobaUnderstandType.HeroCharacter, Mathf.Clamp(baseLevel - 1, 1, cfgOutput.materialLevel > 3 ? 3 : cfgOutput.materialLevel), character);
                            items.Add(new EMTeamMember.MemberSkillItem(EMMobaUnderstandType.HeroCharacter, Mathf.Clamp(baseLevel - 1, 1, cfgOutput.materialLevel > 3 ? 3 : cfgOutput.materialLevel), character));
                        }
                    }
                }

                //定位技巧
                num = Utility.Random(random, cfgOutput.skillNum[0], cfgOutput.skillNum[1] + 1);
                List<EMMobaUnderstandType> skillTypes = new List<EMMobaUnderstandType>();
                foreach (var character in cfgHero.role)
                {
                    skillTypes.AddRange(LuaManager.Instance.GetMobaUnderstandTypeByHeroCharacter(character));
                }
                for (int i = 0; i < num; i++)
                {
                    if (Utility.RandomValid(random, 0, 1, cfgOutput.skill))
                    {
                        EMMobaUnderstandType type = skillTypes[Utility.Random(random, 0, skillTypes.Count)];
                        member.AddSkillUnderstanding(type, 1);
                        items.Add(new EMTeamMember.MemberSkillItem(type, 1));
                    }
                }

                //其他
                num = Utility.Random(random, cfgOutput.otherNum[0], cfgOutput.otherNum[1] + 1);
                skillTypes = LuaManager.Instance.GetMobaUnderstandTypeOther();
                for (int i = 0; i < num; i++)
                {
                    if (Utility.RandomValid(random, 0, 1, cfgOutput.other))
                    {
                        EMMobaUnderstandType type = skillTypes[Utility.Random(random, 0, skillTypes.Count)];
                        member.AddSkillUnderstanding(type, 1);
                        items.Add(new EMTeamMember.MemberSkillItem(type, 1));
                    }
                }
                **/
            }
        }


        #endregion

        #region FPS 理解产出

#if UNITY_EDITOR
        if (!isMoba)
        {
            for (int i = 0; i < 100; i++)
                FpsKnowledgeOutput(team1);
        }
#endif

#endregion

        #region 信用币产出 
        //邮件产出
        //GameManager.Instance._game._finance.Credit += 1;
        #endregion
    }

    void FpsKnowledgeOutput(DMatchResultPerson[] team1)
    {
        System.Random random = GameManager.Instance._random;
        foreach (var player in team1)
        {
            //选手星级 产出概率分布配置表
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(player.teamMemberId);
            LuaManager.CfgFpsKnowledgeMatchOutput cfgOutput = LuaManager.Instance.GetPlayerFpsKnowledgeMatchOutput(member.OverallStar);

            //产出概率分布
            float mapWeightValue = member.OverallStar - cfgOutput.star;
            mapWeightValue = Mathf.Clamp(mapWeightValue, 0, 0.5f);

            List<int> weightBase = cfgOutput.weight[(int)(mapWeightValue / 0.1f)];
            int mapWeightTotal = weightBase[0] + weightBase[1] + weightBase[2];
            int[] mapWeights = new int[] { weightBase[0], weightBase[0] + weightBase[1], mapWeightTotal };

            int weight = Utility.Random(random, 0, mapWeightTotal);
            if (weight < mapWeights[0]) //同星级地图理解
            {
                //地图理解
                if (Utility.RandomValid(random, 0, 1, cfgOutput.mapKnowledge))
                {
                    int mapNum = Utility.Random(random, cfgOutput.mapKnowledgeNum[0], cfgOutput.mapKnowledgeNum[1] + 1);
                    for (int i = 0; i < mapNum; i++)
                    {
                        //no level 0 map knowledge
                        int baseLevel = member.GetFpsMapProficiency(this.FpsMapIds[this.FpsMapIds.Count - 1]).level;
                        if (baseLevel == 0)
                            baseLevel = 1;
                        member.AddFpsMapKnowlegde(this.FpsMapIds[this.FpsMapIds.Count - 1], baseLevel);
                    }
                }
            }
            else if (weight < mapWeights[1]) //同星级地图理解 + 1
            {
                //no level 0 map knowledge
                int baseLevel = member.GetFpsMapProficiency(this.FpsMapIds[this.FpsMapIds.Count - 1]).level;
                if (baseLevel == 0)
                    baseLevel = 1;

                if (baseLevel < cfgOutput.mapKnowledgeLevel)
                {
                    //地图理解 + 1
                    if (Utility.RandomValid(random, 0, 1, cfgOutput.mapKnowledge))
                    {
                        int mapNum = Utility.Random(random, cfgOutput.mapKnowledgeNum[0], cfgOutput.mapKnowledgeNum[1] + 1);
                        for (int i = 0; i < mapNum; i++)
                        {
                            member.AddFpsMapKnowlegde(this.FpsMapIds[this.FpsMapIds.Count - 1], baseLevel + 1);
                        }
                    }
                }
            }
            else //技巧理解
            {
                if (Utility.RandomValid(random, 0, 1, cfgOutput.skillKnowledge))
                {
                    int knowledgeNum = Utility.Random(random, cfgOutput.skillKnowledgeNum[0], cfgOutput.skillKnowledgeNum[1] + 1);
                    for (int i = 0; i < knowledgeNum; i++)
                    {
                        List<LuaManager.CfgPlayerFpsKnowledge> knowledges = new List<LuaManager.CfgPlayerFpsKnowledge>();
                        foreach (var knowledge in LuaManager.Instance._allFPSKnowledge)
                        {
                            if (knowledge.Value.type != EMFPSKnowlegde.MapKnowledge)
                                knowledges.Add(knowledge.Value);
                        }
                        member.AddFpsKnowlegde(knowledges[Utility.Random(random, 0, knowledges.Count)]);
                    }
                }
            }
        }
    }

    public void SimMatch()
    {
        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            if (Result == null)
            {
                EndAIMatch();
            }
            else
            {
                EndPlayerMatch();
            }
        }
        else if(GameManager.Instance._gameMode == GameMode.Career)
        {
            bool Team1Win = MobaGame.Instance.GetTeam(0)._statistics._score > 0;
            Result.history.Add(Team1Win ? 0 : 1); //记录BO赛制胜负记录
        }

#if UNITY_EDITOR
        if(GameManager.Instance._forceWin)
        {
            Result.scroe[0] = WinCount;
            Result.scroe[1] = 0;
        }
        else if(GameManager.Instance._forceLose)
        {
            Result.scroe[1] = WinCount;
            Result.scroe[0] = 0;
        }
#endif

        //////////////////这里是单BO结束要处理的//////////////////////

        if (Result.scroe[0] + Result.scroe[1] < (int)_gameSystem && Result.scroe[0] < WinCount && Result.scroe[1] < WinCount) //BO未决出胜负
        {
            return;
        }

        if (GameManager.Instance._gameMode != GameMode.Club)
            return;

        GameConst.CareerUnlock = true;

        /////////////////这里是整场比赛结束要处理的////////////////////

        if (Team1Id > 0)
            Team1.EndMatch(this, Result.scroe[0] > Result.scroe[1]);
        if (Team2Id > 0)
            Team2.EndMatch(this, Result.scroe[0] < Result.scroe[1]);

        DMatchResultPerson[] team1 = Result.GetFinalTeam1Player();
        DMatchResultPerson[] team2 = Result.GetFinalTeam2Player();

        #region 比赛奖金

        LuaManager.CfgMatchRevenue revenueData = LuaManager.Instance.GetMatchRevenue(0);
        if (!IsFriendMatch)
        {
            EMCompetition cp = GameManager.Instance._game.GetCompetition(CompetitionId);
            revenueData = LuaManager.Instance.GetMatchRevenue(cp.Const.level);
        }

        if (GameManager.Instance._game.IsPlayerTeam(Team1Id))
        {
            if (Result.scroe[0] > Result.scroe[1])
            {
                Result.matchRevenue = revenueData.revenueWin;

                if (!IsFriendMatch && !_isCup)
                {
                    CalculateBonus(Team1._data.members);
                    GameManager.Instance._game._achivementManager.GameWin();
                    GameManager.Instance._achivementManager_Wegame.AddAchievement("achivement003", 1);//常胜将军(累计20胜)
                    GameManager.Instance._achivementManager_Wegame.AddAchievement("achivement002", 1);//暴走(取得五连胜)
                }
            }
            else
            {
                Result.matchRevenue = revenueData.revenueLose;

                if (!IsFriendMatch && !_isCup)
                {
                    GameManager.Instance._game._achivementManager.GameLose();
                    GameManager.Instance._achivementManager_Wegame.ReSetAchievement("achivement002", 0);//暴走(取得五连胜)
                }
              
            }
        }

        if (GameManager.Instance._game.IsPlayerTeam(Team2Id))
        {
            if (Result.scroe[0] < Result.scroe[1])
            {
                Result.matchRevenue = revenueData.revenueWin;

                if (!IsFriendMatch && !_isCup)
                {
                    CalculateBonus(Team2._data.members);
                    GameManager.Instance._game._achivementManager.GameWin();
                    GameManager.Instance._achivementManager_Wegame.AddAchievement("achivement003", 1);//常胜将军(累计20胜)
                    GameManager.Instance._achivementManager_Wegame.AddAchievement("achivement002", 1);//暴走(取得五连胜)
                }
            }
            else
            {
                Result.matchRevenue = revenueData.revenueLose;

                if (!IsFriendMatch && !_isCup)
                {
                    GameManager.Instance._game._achivementManager.GameLose();
                    GameManager.Instance._achivementManager_Wegame.ReSetAchievement("achivement002", 0);//暴走(取得五连胜)
                }
                   
            }
        }
        #endregion

        #region 增加粉丝
        if (Result.scroe[0] > Result.scroe[1])
        {
            LuaManager.CfgFansAdd fansAdd = LuaManager.Instance._cfgFansAdd[Team1.GetCurrentLeague().Const.level];
            EMCompetition cp = Team1.GetCurrentLeague();
            int rank = Team1.GetCurrentLeagueRank();

            int a = cp.Const.teamCount / fansAdd.addFans.Length;
            int rankIndex = rank / a;//上中�??

            bool isPlayerTeam = Team1.IsPlayerTeam();

            int addFansValue = fansAdd.addFans[rankIndex];
            for(int i=0;i < team1.Length;i++)
            {
                EMTeamMember m = GameManager.Instance._game.GetTeamMember(team1[i].teamMemberId);
                float addFansRange = 0;
                if(!isPlayerTeam)
                    addFansRange = UnityEngine.Random.Range(fansAdd.addFansRange[0], fansAdd.addFansRange[1]);
                else
                    addFansRange = UnityEngine.Random.Range(fansAdd.GetAddFansByRatingRank(team1[i].ratingRank)[0], fansAdd.GetAddFansByRatingRank(team1[i].ratingRank)[1]);
                int addFans = (int)(addFansValue * addFansRange);
                if (m._data.fans < fansAdd.maxFans[rankIndex])
                {

                    #region Room Function 选手比赛后有概率获得额外的粉丝增长

                    LuaManager.CfgRoomFuncData roomData = GameManager.Instance._game.GetRoomFuncValue(EMRoomAddType.FansChangeAdd);
                    if (null != roomData)
                    {
                        if (Utility.RandomValid(new System.Random(), 0, 1, roomData.chance))
                        {
                            addFans = (int)((1+ roomData.value)* addFans);
                            DebugManager.Log("选手比赛后有概率获得额外的粉丝增长");
                        }
                    }

                    #endregion
 
                    team1[i].AddFans += addFans;
                }
                else
                {
                    team1[i].AddFans += (int)(addFans * 0.1f); //避免0涨粉
                }
            }

            if (Team2Id > 0)
            {
                fansAdd = LuaManager.Instance._cfgFansAdd[Team2.GetCurrentLeague().Const.level];
                cp = Team2.GetCurrentLeague();
                rank = Team2.GetCurrentLeagueRank();

                a = cp.Const.teamCount / fansAdd.addFans.Length;
                rankIndex = rank / a;//上中�??

                addFansValue = fansAdd.addFans[rankIndex];
                for (int i = 0; i < team2.Length; i++)
                {
                    float addFansRange = UnityEngine.Random.Range(fansAdd.reduceFansRange[0], fansAdd.reduceFansRange[1]);
                    team2[i].AddFans += (int)(addFansValue * addFansRange);

                    EMTeamMember m = GameManager.Instance._game.GetTeamMember(Result.team2[i].teamMemberId);
                    if (m._data.fans < team2[i].AddFans)
                    {
                        team2[i].AddFans += -m._data.fans;
                    }
                    else
                    {
                        team2[i].AddFans *= -1;
                    }
                }
            }
        }
        else
        {
            LuaManager.CfgFansAdd fansAdd = LuaManager.Instance._cfgFansAdd[Team1.GetCurrentLeague().Const.level];
            EMCompetition cp = Team1.GetCurrentLeague();
            int rank = Team1.GetCurrentLeagueRank();

            int a = cp.Const.teamCount / fansAdd.addFans.Length;
            int rankIndex = rank / a;//上中�??

            int addFansValue = fansAdd.addFans[rankIndex];
            for (int i = 0; i < team1.Length; i++)
            {
                float addFansRange = UnityEngine.Random.Range(fansAdd.reduceFansRange[0], fansAdd.reduceFansRange[1]);
                team1[i].AddFans += (int)(addFansValue * addFansRange);

                EMTeamMember m = GameManager.Instance._game.GetTeamMember(team1[i].teamMemberId);
                if (m._data.fans < team1[i].AddFans)
                {
                    team1[i].AddFans += -m._data.fans;
                }
                else
                {
                    team1[i].AddFans *= -1;
                }
            }

            fansAdd = LuaManager.Instance._cfgFansAdd[Team2.GetCurrentLeague().Const.level];
            cp = Team2.GetCurrentLeague();
            rank = Team2.GetCurrentLeagueRank();

            a = cp.Const.teamCount / fansAdd.addFans.Length;
            rankIndex = rank / a;//上中�??

            bool isPlayerTeam = Team2.IsPlayerTeam();

            addFansValue = fansAdd.addFans[rankIndex];
            for (int i = 0; i < team2.Length; i++)
            {
                EMTeamMember m = GameManager.Instance._game.GetTeamMember(team2[i].teamMemberId);
                float addFansRange = 0;
                if (!isPlayerTeam)
                    addFansRange = UnityEngine.Random.Range(fansAdd.addFansRange[0], fansAdd.addFansRange[1]);
                else
                    addFansRange = UnityEngine.Random.Range(fansAdd.GetAddFansByRatingRank(team2[i].ratingRank)[0], fansAdd.GetAddFansByRatingRank(team2[i].ratingRank)[1]);
                int addFans = (int)(addFansValue * addFansRange);
                if (m._data.fans < fansAdd.maxFans[rankIndex])
                {
                    #region Room Function 选手比赛后有概率获得额外的粉丝增长
                    LuaManager.CfgRoomFuncData roomData = GameManager.Instance._game.GetRoomFuncValue(EMRoomAddType.FansChangeAdd);
                    if (null != roomData)
                    {
                        if (Utility.RandomValid(new System.Random(), 0, 1, roomData.chance))
                        {
                            addFans = (int)((1 + roomData.value) * addFans);
                            DebugManager.Log("选手比赛后有概率获得额外的粉丝增长");
                        }
                    }
                    #endregion

                    team2[i].AddFans += addFans;
                }
                else
                {
                    team2[i].AddFans += (int)(addFans * 0.1f); //避免0涨粉
                }

            }
        }
        #endregion

        #region Emotion & Morale
        //比赛对情绪和士气的影响
        if (GameManager.Instance._game.IsPlayerTeam(Team1Id))
        {
            bool win = Result.scroe[0] > Result.scroe[1];
            for (int i = 0; i < team1.Length; i++)
            {
                EMTeamMember m = GameManager.Instance._game.GetTeamMember(team1[i].teamMemberId);
                //士气
                ///每赢一场比赛，所有上场的选手士气 + A， A = random(B, C)。 B = 1, C = 1.5。
                if(win)
                {
                    float winAddMorale = Utility.Random(GameManager.Instance._random, 1, 1.5f);

                    #region Room Function 比赛胜利后，概率获得额外的士气增长

                    LuaManager.CfgRoomFuncData roomData = GameManager.Instance._game.GetRoomFuncValue(EMRoomAddType.WinMoralChanceAdd);
                    if (null != roomData)
                    {
                        if (Utility.RandomValid(new System.Random(), 0, 1, roomData.chance))
                        {
                            winAddMorale += roomData.value;
                            DebugManager.Log("比赛胜利后，概率获得额外的士气增长");
                        }
                    }

                    #endregion

                    m.AddBaseMoraleForMatch(winAddMorale, "STRINGS.CONFIG.MORALE.WONMATCH");
                }
                    
                ///每输一场比赛，上场的人里KDA最低的3个，士气-A，A = 1。
                else
                {
                    if(team1[i].ratingRank >= 3)
                    {
                        m.AddBaseMoraleForMatch(-1, "STRINGS.CONFIG.MORALE.LOSTMATCH");
                    }
                }

                team1[i].originalEmotion = m.emotion.ToString();

                //情绪
                if (win)
                {
                    if(m.emotion == EmotionState.Low && Utility.RandomValid(GameManager.Instance._random, 0, 1f ,0.8f)) //原有低落的选手80%概率消除低落
                    {
                        if(m.EmotionChange(EmotionType.Match, EmotionState.Calm, 0) && m.emotion == EmotionState.Calm)
                        {
                            team1[i].addEmotion = EmotionState.Calm.ToString();
                        }
                    }

                    //5%获得一次3天的兴奋
                    if(Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.05f))
                    {
                        if(m.EmotionChange(EmotionType.Match, EmotionState.Excited, 3, "STRINGS.CONFIG.EMOTION.EXCITED_WINMATCH") && m.emotion == EmotionState.Excited)
                        {
                            team1[i].addEmotion = EmotionState.Excited.ToString();
                        }
                            
                    }
                }
                else
                {
                    if (m.emotion == EmotionState.Excited && Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.8f)) //原有兴奋的选手80%概率消除兴奋
                    {
                        if(m.EmotionChange(EmotionType.Match, EmotionState.Calm, 0) && m.emotion == EmotionState.Calm)
                            team1[i].addEmotion = EmotionState.Calm.ToString();
                    }

                    //5%获得一次3天的低落
                    if (Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.05f))
                    {
                        if(m.EmotionChange(EmotionType.Match, EmotionState.Low, 3, "STRINGS.CONFIG.EMOTION.EXCITED_LOSEMATCH") && m.emotion == EmotionState.Low)
                            team1[i].addEmotion = EmotionState.Low.ToString();
                    }
                }
            }
        }
        else if(GameManager.Instance._game.IsPlayerTeam(Team2Id))
        {
            bool win = Result.scroe[0] < Result.scroe[1];
            for (int i = 0; i < team2.Length; i++)
            {
                EMTeamMember m = GameManager.Instance._game.GetTeamMember(Result.team2[i].teamMemberId);
                //士气
                ///每赢一场比赛，所有上场的选手士气 + A， A = random(B, C)。 B = 1, C = 1.5。
                if (win)
                {
                    float winAddMorale = Utility.Random(GameManager.Instance._random, 1, 1.5f);

                    #region Room Function 比赛胜利后，概率获得额外的士气增长

                    LuaManager.CfgRoomFuncData roomData = GameManager.Instance._game.GetRoomFuncValue(EMRoomAddType.WinMoralChanceAdd);
                    if (null != roomData)
                    {
                        if (Utility.RandomValid(new System.Random(), 0, 1, roomData.chance))
                        {
                            winAddMorale += roomData.value;
                            DebugManager.Log("比赛胜利后，概率获得额外的士气增长");
                        }
                    }

                    #endregion

                    m.AddBaseMoraleForMatch(winAddMorale, "STRINGS.CONFIG.MORALE.WONMATCH");
                }
                ///每输一场比赛，上场的人里KDA最低的3个，士气-A，A = 1。
                else
                {
                    if (team2[i].ratingRank >= 3)
                    {
                        m.AddBaseMoraleForMatch(-1, "STRINGS.CONFIG.MORALE.LOSTMATCH");
                    }
                }


                team2[i].originalEmotion = m.emotion.ToString();

                //情绪
                if (win)
                {
                    if (m.emotion == EmotionState.Low && Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.8f)) //原有低落的选手80%概率消除低落
                    {
                        if(m.EmotionChange(EmotionType.Match, EmotionState.Calm, 0) && m.emotion == EmotionState.Calm)
                            team2[i].addEmotion = EmotionState.Calm.ToString();
                    }

                    //5%获得一次3天的兴奋
                    if (Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.05f))
                    {
                        if (m.EmotionChange(EmotionType.Match, EmotionState.Excited, 3, "STRINGS.CONFIG.EMOTION.EXCITED_WINMATCH") && m.emotion == EmotionState.Excited)
                            team2[i].addEmotion = EmotionState.Excited.ToString();
                    }
                }
                else
                {
                    if (m.emotion == EmotionState.Excited && Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.8f)) //原有兴奋的选手80%概率消除兴奋
                    {
                        if(m.EmotionChange(EmotionType.Match, EmotionState.Calm, 0) && m.emotion == EmotionState.Calm)
                            team2[i].addEmotion = EmotionState.Calm.ToString();
                    }

                    //5%获得一次3天的低落
                    if (Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.05f))
                    {
                        if(m.EmotionChange(EmotionType.Match, EmotionState.Low, 3, "STRINGS.CONFIG.EMOTION.EXCITED_LOSEMATCH") && m.emotion == EmotionState.Low)
                            team2[i].addEmotion = EmotionState.Low.ToString();
                    }
                }
            }
        }
        #endregion

        #region CUP
        if (_isCup)
        {
            EMCup cup = EMCup.GetCup(_cupID);
            float team1KDA = Result.team1.Sum((x) => (x.rating));
            float team2KDA = Result.team2.Sum((x) => (x.rating));

            EMCup.EMCupPhaseTeam cupTeam1 = null, cupTeam2 = null;
            foreach (var team in cup.phases[_group]._group[_round]._team)
            {
                if (team._teamId == _team1Id)
                {
                    cupTeam1 = team;
                }
                else if (team._teamId == _team2Id)
                {
                    cupTeam2 = team;
                }
            }

            cupTeam1._kda = (cupTeam1._kda * cupTeam1._gameCount + team1KDA) / (cupTeam1._gameCount + 1);
            if(null != cupTeam2)
                cupTeam2._kda = (cupTeam2._kda * cupTeam2._gameCount + team2KDA) / (cupTeam2._gameCount + 1);
            cupTeam1._gameCount++;
            if (null != cupTeam2)
                cupTeam2._gameCount++;

            switch (_cupType)
            {
                case EMCupCompetitionType.RoundRobin:
                    if(Result.scroe[0] > Result.scroe[1])
                    {
                        cupTeam1._score++;
                        cupTeam1._win++;
                        if (null != cupTeam2)
                        {
                            cupTeam2._score += 0;
                            cupTeam2._lose++;
                        }
                    }
                    else
                    {
                        if (null != cupTeam2)
                        {
                            cupTeam2._score++;
                            cupTeam2._win++;
                        }
                        cupTeam1._score += 0;
                        cupTeam1._lose++;
                    }
                    break;
                case EMCupCompetitionType.RoundRobinBO2:
                    cupTeam1._score += Result.scroe[0];
                    cupTeam2._score += Result.scroe[1];
                    if (Result.scroe[0] > Result.scroe[1])
                    {
                        cupTeam1._win++;
                        if (null != cupTeam2)
                            cupTeam2._lose++;
                    }
                    else if (Result.scroe[0] == Result.scroe[1])
                    {
                        cupTeam1._draw++;
                        if (null != cupTeam2)
                            cupTeam2._draw++;
                    }
                    else
                    {
                        if (null != cupTeam2)
                            cupTeam2._win++;
                        cupTeam1._lose++;
                    }
                    break;
                case EMCupCompetitionType.KnockOut:
                case EMCupCompetitionType.DET:
                case EMCupCompetitionType.TIDET:
                    if (Result.scroe[0] > Result.scroe[1])
                    {
                        cupTeam1._score = _cupParam + 1;
                        if (null != cupTeam2)
                            cupTeam2._score = _cupParam;

                        //玩家队伍获胜,则刷新杯赛对战情况
                        GameManager.Instance._game.SimCupKnockOut(null);
                    }
                    else
                    {
                        if (null != cupTeam2)
                            cupTeam2._score = _cupParam + 1;
                        cupTeam1._score = _cupParam;
                    }
                    break;
            }
            cup.CupFinish(_date);
            if (GameManager.Instance._game.IsPlayerMatch(this))
                GameManager.Instance._game._emailManager.SendMatchResult(this, null);
            return;
        }
        #endregion

        if (IsFriendMatch && !_isCup)
        {
            if (GameManager.Instance._game.IsPlayerMatch(this))
            {
                GameManager.Instance._game._emailManager.SendMatchResult(this, null);
            }
            return;
        }

        #region 联赛
        EMSeason cpData = GameManager.Instance._game.GetSeason(_seasonId);

        if (_phase == CompetitionPhase.Relegation)
        {
            //低级联赛队伍
            EMCompetition lowerCp = GameManager.Instance._game.GetCompetition(cpData.GetCompetitionConst().lastId);
            EMSeason lowerCpData = lowerCp.GetSeason(cpData._startYear, cpData._startDayIndex);

            if (Result.scroe[0] > Result.scroe[1])
            {
                //team1 获胜
                if (GameManager.Instance._game.GetTeam(_team1Id).GetCurrentLeagueRank() > cpData.GetCompetitionConst().teamCount / 2)
                {
                    //本联赛队伍_team1IdIndex获胜，不用降�???
                }
                else
                {
                    //低联赛队伍_team1IdIndex获胜,本联赛队伍_team2IdIndex降级
                    cpData.AddPromotionToThisLevel(Team1Id);
                    cpData.AddRelegationToLowerLevel(Team2Id);


                    //对于低级联赛，这是一�??? 晋级�???
                    lowerCpData.AddPromotionToHigherLevel(Team1Id);//Team1Id 晋级
                    lowerCpData.AddRelegationToThisLevel(Team2Id);//Team2Id 降级

                    //EMSeason.SendEmailRelegation(cpData, lowerCpData, Team2Id);
                    //EMSeason.SendEmailPromotion(lowerCpData, cpData, Team1Id);
                    //EMSeason.SendSponserBones(lowerCpData, cpData, Team1Id);

                }
            }
            else
            {
                //team2获胜
                if (GameManager.Instance._game.GetTeam(_team2Id).GetCurrentLeagueRank() > cpData.GetCompetitionConst().teamCount / 2)
                {
                    //本联赛队�???2获胜，不用降�???
                }
                else
                {
                    //低联�???2队伍获胜，本联赛1降级

                    cpData.AddRelegationToLowerLevel(Team1Id);
                    cpData.AddPromotionToThisLevel(Team2Id);

                    //对于低级联赛，这是一�??? 晋级�???
                    lowerCpData.AddPromotionToHigherLevel(Team2Id);
                    lowerCpData.AddRelegationToThisLevel(Team1Id);


                    //EMSeason.SendEmailRelegation(cpData, lowerCpData, Team1Id);
                    //EMSeason.SendEmailPromotion(lowerCpData, cpData, Team2Id);
                    //EMSeason.SendSponserBones(lowerCpData, cpData, Team2Id);
                }
            }
            if (GameManager.Instance._game.IsPlayerMatch(this))
            {
                GameManager.Instance._game._emailManager.SendMatchResult(this, null);
            }
        }
        else if (_phase == CompetitionPhase.Regular)
        {
            EMSeason.RankData t1Data = cpData.GetTeamRankData(Team1Id);
            EMSeason.RankData t2Data = cpData.GetTeamRankData(Team2Id);

            cpData._teamStatsData[Team1Id].totalGame += 1;
            cpData._teamStatsData[Team2Id].totalGame += 1;

            if (Result.scroe[0] > Result.scroe[1])
            {
                t1Data.win += 1;
                t2Data.lose += 1;
                cpData._teamStatsData[Team1Id].winGame += 1;
            }
            else if (Result.scroe[0] == Result.scroe[1])
            {
                t1Data.draw += 1;
                t2Data.draw += 1;
            }
            else
            {
                t1Data.lose += 1;
                t2Data.win += 1;
                cpData._teamStatsData[Team2Id].winGame += 1;
            }

            //WARNING 联赛都是BO1赛制的话直接取Team前5 否则需要FIX
            for (int i=0;i<5;i++)
            {
                int memberId = Team1._data.members[i];
                if (cpData._teamMemberStatsData.ContainsKey(memberId))
                {
                    cpData._teamMemberStatsData[memberId].kills += Result.team1[i].kill;
                    cpData._teamMemberStatsData[memberId].assists += Result.team1[i].assist;
                    cpData._teamMemberStatsData[memberId].deads += Result.team1[i].dead;
                    cpData._teamMemberStatsData[memberId].totalGame += 1;
                }
            }

            for (int i = 0; i < 5; i++)
            {
                int memberId = Team2._data.members[i];
                if (cpData._teamMemberStatsData.ContainsKey(memberId))
                {
                    cpData._teamMemberStatsData[memberId].kills += Result.team2[i].kill;
                    cpData._teamMemberStatsData[memberId].assists += Result.team2[i].assist;
                    cpData._teamMemberStatsData[memberId].deads += Result.team2[i].dead;
                    cpData._teamMemberStatsData[memberId].totalGame += 1;
                }
            }

            cpData.SortStats();

            if (GameManager.Instance._game.IsPlayerMatch(this))
            {
                GameManager.Instance._game._emailManager.SendMatchResult(this, cpData);
            }

            if (Team1.IsPlayerTeam())
            {
                Team1.AddPastRecordMatch(this);
            }
            else if (Team2.IsPlayerTeam())
            {
                Team2.AddPastRecordMatch(this);
            }

            #endregion

        }
    }

    void CalculateBonus(List<int> teamMember)
    {
        for (int i = 0; i < teamMember.Count; i++)
        {
            GameManager.Instance._game.GetTeamMember(teamMember[i]).CurrentContract.bonusCount++;
        }
    }

    #region ICloneable 成员
    public object Clone()
    {
        MemoryStream ms = new MemoryStream();

        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(ms, this);
        ms.Seek(0, 0);
        object value = bf.Deserialize(ms);
        ms.Close();
        return value;//this.MemberwiseClone();

    }
    #endregion
}