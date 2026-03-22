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
/// 联赛
/// </summary>
[Serializable]
public class EMCompetition
{
    public int competitionId;
    public List<EMSeason> season = new List<EMSeason>();
    public CfgCompetition Const
    {
        get { return LuaManager.Instance._cfgEMSeason[competitionId]; }
    }
    public EMSeason LastSeason
    {
        get
        {
            if (season.Count > 0)
                return season[season.Count - 1];
            return null;
        }
    }
 
    public EMSeason NewSeason(DateTime currentDate)
    {
        int startDayIndex = GetStartDayIndex(currentDate);
        EMSeason newSeason = new EMSeason(Const.id, currentDate.Year, startDayIndex);
        if(LastSeason == null)
        {
            //从配置表载入初始队伍,从强到弱
            for (int i = Const.teamCount-1; i>=0; i--)
            {
                newSeason.SignUp(Const.teams[i]);
            }
        }
        else
        {
            //晋级队伍
            if (LastSeason._promotionToHigherLevelTeams != null)
            {
                for (int pi = 0; pi < LastSeason._promotionToHigherLevelTeams.Count; pi++)
                {
                    int toHighTeamId = LastSeason._promotionToHigherLevelTeams[pi];//升级上去
                    int toThisTeamId = LastSeason._relegationToThisLevelTeams[pi];//降级下来

                    //交换阵营关系
                    if (GameManager.Instance._game.gameType == EMGameType.MOBA)
                    {
                        EMClub toHightClub = GameManager.Instance._game.GetTeam(toHighTeamId).GetClub();
                        EMClub toThisClub = GameManager.Instance._game.GetTeam(toThisTeamId).GetClub();

                        ClubRelation toHightRelation = Utility.Clone(toHightClub.relationData);
                        toHightClub.relationData.ExchangeCamp(toThisClub.relationData);
                        toThisClub.relationData.ExchangeCamp(toHightRelation);
                    }

                    for (int ti = 0; ti < LastSeason._teams.Count; ti++)
                    {
                        if (LastSeason._teams[ti] == toHighTeamId)
                        {
                            LastSeason._teams[ti] = toThisTeamId;
                            continue;
                        }
                    }
                }
            }


            //降级队伍
            if (LastSeason._relegationToLowerLevelTeams != null)
            {
                for (int pi = 0; pi < LastSeason._relegationToLowerLevelTeams.Count; pi++)
                {
                    int toLowerTeamId = LastSeason._relegationToLowerLevelTeams[pi];//降级下去
                    int toThisTeamId = LastSeason._promotionToThisLevelTeams[pi];//晋级上来

                    //交换阵营关系
                    if (GameManager.Instance._game.gameType == EMGameType.MOBA)
                    {
                        EMClub toLowerClub = GameManager.Instance._game.GetTeam(toLowerTeamId).GetClub();
                        EMClub toThisClub = GameManager.Instance._game.GetTeam(toThisTeamId).GetClub();

                        ClubRelation toLowerRelation = Utility.Clone(toLowerClub.relationData);
                        toLowerClub.relationData.ExchangeCamp(toThisClub.relationData);
                        toThisClub.relationData.ExchangeCamp(toLowerRelation);
                    }

                    for (int ti = 0; ti < LastSeason._teams.Count; ti++)
                    {
                        if (LastSeason._teams[ti] == toLowerTeamId)
                        {
                            LastSeason._teams[ti] = toThisTeamId;
                            continue;
                        }
                    }
                }
            }

            for (int i = 0; i < Const.teamCount; i++)
            {
                newSeason.SignUp(LastSeason._teams[i]);
            }
        }
        //是否是玩家参加的赛事,如果是记录最�???3个赛季的数据
        foreach(var t in newSeason._teams)
        {
            if (GameManager.Instance._game.IsPlayerTeam(t))
            {
                if (GameManager.Instance._game._firstSeason)
                {
                    GameManager.Instance._game._firstSeason = false;
                    bool haveIt = false;
                    GameManager.Instance._game.IdIndex++;
                    SeasonFinance thisFinance = new SeasonFinance();
                    thisFinance.ThisSeasonId = newSeason.EMSeasonId;
                    thisFinance.SeasonIndex = GameManager.Instance._game.IdIndex;
                    thisFinance.OriginalCapital = GameManager.Instance._game._finance.TotalMoney;

                    foreach (var item in GameManager.Instance._game._recordSeasonID)
                    {
                        if (item.Key == thisFinance.ThisSeasonId)
                            haveIt = true;
                    }
                    if (!haveIt)
                        GameManager.Instance._game._recordSeasonID.Add(thisFinance.ThisSeasonId, thisFinance);
                }
               
                GameManager.Instance._game._last3CompetionData.Add(newSeason);
                while (GameManager.Instance._game._last3CompetionData.Count > 3)
                {
                    GameManager.Instance._game._last3CompetionData.RemoveAt(GameManager.Instance._game._last3CompetionData.Count - 1);
                }
            }

            EMTeam team = GameManager.Instance._game.GetTeam(t);
            foreach (var m in team._data.members)
            {
                EMTeamMember teamMember = GameManager.Instance._game.GetTeamMember(m);

                //赛季开始时刷新所有选手的基础能力
                float[] _abilities = teamMember._data.abilityNew;
                teamMember.abilityBase = new float[_abilities.Length];
                for (int i = 0; i < _abilities.Length; i++)
                {
                    teamMember.abilityBase[i] = _abilities[i];
                }

                //刷新选手所属联赛等�?
                teamMember.leagueLevel = Const.level;
            }
            team._data.forceRetireLimit = 2; //重置退役人数限�? 
            team._data.notBuyMember = 0; //重置未成功买入次�?
        }

        newSeason.BuildRegularSchedule();
        newSeason.BuildRelegationSchedule();
        newSeason.SortStats();

        season.Add(newSeason);

        while (season.Count > 3) //单个联赛最多保�?3个赛季的数据
        {
            season.RemoveAt(0);
        }
        return newSeason;
    }

    //1.联赛报名注册 2.比赛预告（玩家） 3.比赛结果（玩家） 4.一轮结束报�??? 5.升降级报�??? 6.赛季总结 
    public void Continue(DateTime currentDate)
    {
        //0.赛事开�???
        EMSeason season = GetCurrentSeason();
        if (season == null)
        {
            season = NewSeason(currentDate);
            return;
        }

        //0赛事注册（报名截止）(第一场比赛开打前)
        //if(season.RegularBeginDay -1 == currentDate.DayOfYear)
        //    season.OnSeasonRegister(); 取消联赛注册机制

        //foreach (var t in season._teams)
        //{
        //    EMTeam team = GameManager.Instance._game.GetTeam(t);

        //    foreach (var mid in team._data.members)
        //    {
        //        EMTeamMember m = GameManager.Instance._game.GetTeamMember(mid);
        //        m._todayMatch = false;//今天有没有训练比赛，伤病计算�?
        //    }
        //}

        //0.明天是否有我的比赛，有的话发送比赛预�???
        List<EMMatch> matches = season.GetTodayMatches(currentDate.AddDays(1));
        for (int i = 0; i < matches.Count; i++)
        {
            matches[i].PreMatch();
        }

        //1.模拟今天的比�???
        matches = season.GetTodayMatches(currentDate);
        for(int i=0;i<matches.Count;i++)
        {
            if (!GameManager.Instance._simPlayMatch || !GameManager.Instance._game.IsPlayerMatch(matches[i]))
                matches[i].SimMatch();
        }

        
        //2.一轮比赛结�???
        for(int i=0;i < season._regularRoundDayOfYear.Count;i++ )
        {
           if(season._regularRoundDayOfYear[i]+1== currentDate.DayOfYear)
                season.OnRoundEnd(i);
        }
         

        //3.常规赛结�???
        if (season.RegularEndDay == currentDate.DayOfYear)
        {
            season.OnRegularEnd();
        }

        //4.晋级赛结�???
        if (season.PromotionEndDay == currentDate.DayOfYear)
        {
            season.OnPromotionEnd();
        }

        //5.降级赛结�???
        if (season.SeasonEndDay == currentDate.DayOfYear)
        {
            season.OnRelegationEnd();
        }

        //6.赛季结束
        if(season.SeasonEndDay == currentDate.DayOfYear - 1)
        {
            EMTeam MyTeam = GameManager.Instance._game.GetPlayerTeam();
            if (season._rankData[0].teamId == MyTeam._data.id)
            {
                for (int i = 0; i < MyTeam._data.members.Count; i++)
                {
                    GameManager.Instance._game.GetTeamMember(MyTeam._data.members[i]).CurrentContract.getSeasonChampion = true;
                }
            }
            season.OnSeasonEnd1();
        }

        if (season.SeasonEndDay == currentDate.DayOfYear - 3)
        {
            season.OnSeasonEnd2();
        }

        if (season.SeasonEndDay == currentDate.DayOfYear - 5)
        {
            season.OnSeasonEnd3();
        }

        if (season.SeasonEndDay == currentDate.DayOfYear - 2 && season.IsPlayerCompetition())
        {
            season.OnSeaondEndTeam();
        }

        if (season.StartDayOfYear == currentDate.DayOfYear && season.IsPlayerCompetition() && !GameManager.Instance._game._firstSeason)
        {
            bool haveIt = false;
            GameManager.Instance._game.IdIndex++;
            SeasonFinance thisFinance = new SeasonFinance();
            thisFinance.ThisSeasonId = season.EMSeasonId;
            thisFinance.SeasonIndex = GameManager.Instance._game.IdIndex;
            thisFinance.OriginalCapital = GameManager.Instance._game._finance.TotalMoney;

            foreach (var item in GameManager.Instance._game._recordSeasonID)
            {
                if (item.Key == thisFinance.ThisSeasonId)
                    haveIt = true;
            }
            if (!haveIt)
                GameManager.Instance._game._recordSeasonID.Add(thisFinance.ThisSeasonId, thisFinance);
        }
    }

    public int GetStartDayIndex(DateTime date)
    {
        int startDayIndex = 0;
        for (int i = 0; i < Const.startDay.Length; i++)
        {
            if (date.DayOfYear >= Const.startDay[i])
            {
                startDayIndex = i;
            }
        }
        return startDayIndex;
    }

    public EMSeason GetSeason(int dataId)
    {
        int id = dataId;

        foreach(var s in season)
        {
            if (EMSeason.GetSeasonId(s) == dataId)
                return s;
        }

        return null;

    }

    public EMSeason GetCurrentSeason()
    {
        DateTime currentDate = GameManager.Instance._game.CurrentDate;
        return GetSeason(currentDate) ;
    }

    public EMSeason GetSeason(int startYear, int startDayIndex)
    {
        int id = EMSeason.GetSeasonId(Const.id, startYear, startDayIndex);

        return GetSeason(id);
    }

    public EMSeason GetSeason(DateTime date)
    {
        int startDayIndex = GetStartDayIndex(date);
        return GetSeason(date.Year, startDayIndex);
    }

    public bool IsInTransferDate(int dayofyear)
    {
        for (int i = 0; i < Const.startDay.Length; i++)
        {
            int startDay = Const.startDay[i];
            int endDay = startDay + 30;
            if (dayofyear >= startDay && dayofyear < endDay)
                return true;
        }

        return false;
    }


    #region For Mod of Competition
    public class SimpleCompetitionData
    {
        public EMGameType game;
        public EMDivision division;
        public int level;
    }

    public static SimpleCompetitionData GetCompetitionDataForMod(string modContent)
    {
        SimpleCompetitionData data = new SimpleCompetitionData();
        switch(modContent)
        {
            case "AsiaChallengerLeagueFPS":
                data.game = EMGameType.FPS;
                data.division = EMDivision.AS;
                data.level = 2;
                break;

            case "AsiaMajorLeagueFPS":
                data.game = EMGameType.FPS;
                data.division = EMDivision.AS;
                data.level = 3;
                break;

            case "AsiaSuperLeagueFPS":
                data.game = EMGameType.FPS;
                data.division = EMDivision.AS;
                data.level = 4;
                break;

            case "EuropeChallengerLeagueFPS":
                data.game = EMGameType.FPS;
                data.division = EMDivision.EU;
                data.level = 2;
                break;

            case "EuropeMajorLeagueFPS":
                data.game = EMGameType.FPS;
                data.division = EMDivision.EU;
                data.level = 3;
                break;

            case "EuropeSuperLeagueFPS":
                data.game = EMGameType.FPS;
                data.division = EMDivision.EU;
                data.level = 4;
                break;


            case "NorthAmericaandSouthAmericaChallengerLeagueFPS":
                data.game = EMGameType.FPS;
                data.division = EMDivision.NASA;
                data.level = 2;
                break;

            case "NorthAmericaandSouthAmericaMajorLeagueFPS":
                data.game = EMGameType.FPS;
                data.division = EMDivision.NASA;
                data.level = 3;
                break;

            case "NorthAmericaandSouthAmericaSuperLeagueFPS":
                data.game = EMGameType.FPS;
                data.division = EMDivision.NASA;
                data.level = 4;
                break;


            case "AfricaAndMiddleEastChallengerLeagueFPS":
                data.game = EMGameType.FPS;
                data.division = EMDivision.AFME;
                data.level = 2;
                break;

            case "AfricaAndMiddleEastMajorLeagueFPS":
                data.game = EMGameType.FPS;
                data.division = EMDivision.AFME;
                data.level = 3;
                break;

            case "AfricaAndMiddleEastSuperLeagueFPS":
                data.game = EMGameType.FPS;
                data.division = EMDivision.AFME;
                data.level = 4;
                break;


            case "ChinaChallengerLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.CN;
                data.level = 2;
                break;

            case "ChinaMajorLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.CN;
                data.level = 3;
                break;

            case "ChinaSuperLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.CN;
                data.level = 4;
                break;


            case "KoreaChallengerLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.KR;
                data.level = 2;
                break;

            case "KoreaMajorLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.KR;
                data.level = 3;
                break;

            case "KoreaSuperLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.KR;
                data.level = 4;
                break;


            case "EuropeChallengerLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.EU;
                data.level = 2;
                break;

            case "EuropeMajorLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.EU;
                data.level = 3;
                break;

            case "EuropeSuperLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.EU;
                data.level = 4;
                break;


            case "NorthAmericaChallengerLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.NA;
                data.level = 2;
                break;

            case "NorthAmericaMajorLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.NA;
                data.level = 3;
                break;

            case "NorthAmericaSuperLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.NA;
                data.level = 4;
                break;


            case "WildCardChallengerLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.WC;
                data.level = 2;
                break;

            case "WildCardMajorLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.WC;
                data.level = 3;
                break;

            case "WildCardSuperLeagueMOBA":
                data.game = EMGameType.MOBA;
                data.division = EMDivision.WC;
                data.level = 4;
                break;
        }

        return data;
    }
    #endregion
}


/// <summary>
/// 联赛赛季
/// </summary>
[Serializable]
public class EMSeason
{
    public int _competitionId;//联赛Id
    public int _startYear;
    public int _startDayIndex;
    public List<int> _teams = new List<int>();

    public List<int> _relegationToThisLevelTeams = new List<int>();//降级到本联赛队伍
    public List<int> _promotionToHigherLevelTeams = new List<int>();//晋级到下一联赛队伍

    public List<int> _relegationToLowerLevelTeams = new List<int>();//降级到低联赛队伍
    public List<int> _promotionToThisLevelTeams = new List<int>();//晋级到本联赛队伍

    public List<int> _promotionGameTeams; //参加晋级赛的联赛队伍
    public List<int> _relegationGameTeams; //参加降级赛的联赛队伍


    //赛程一个赛�??? key (dayOfYear) value => match index in "_matches"
    public Dictionary<int, List<int>> _regularSchedule = new Dictionary<int, List<int>>();
    public List<int> _regularRoundDayOfYear = new List<int>();
    

    public Dictionary<int, List<int>> _relegationSchedule = new Dictionary<int, List<int>>();
    public List<int> _relegationRoundDayOfYear = new List<int>();

    //赛季所有比�???
    public List<EMMatch> _matches = new List<EMMatch>();

    public EMSeason(int competitionId, int startYear, int startDayIndex)
    {
        _competitionId = competitionId;
        _startYear = startYear;
        _startDayIndex = startDayIndex;
    }

    public int EMSeasonId
    {
        get { return EMSeason.GetSeasonId(this); }
    }

    public int StartDayOfYear
    {
        get { return this.GetCompetitionConst().startDay[_startDayIndex]; }
    }

    public string Season
    {
        get
        {
            return _startYear + ", S" + (_startDayIndex + 1).ToString();
        }
    }

    public int CurrentRound
    {
        get
        {
            int day = GameManager.Instance._game.CurrentDate.DayOfYear;

            for(int i=0;i< _regularRoundDayOfYear.Count;i++)
            {
                if (day <= _regularRoundDayOfYear[i])
                    return i;
            }

            return _regularRoundDayOfYear.Count-1;
        }
    }

    public string StartEndDate
    {
        get
        {
            DateTime start = new DateTime(_startYear, 1, 1);
            start = start.AddDays(RegularBeginDay - 1);

            DateTime end = new DateTime(_startYear, 1, 1);
            end = end.AddDays(SeasonEndDay - 1);

            return GameConst.CurrentTimeFormat(start) + " - " + GameConst.CurrentTimeFormat(end);
        }
    }

    public int RegularBeginDay
    {
        get
        {
            return _regularRoundDayOfYear[0];
        }
    }

    public int RegularEndDay
    {
        get
        {
           return  _regularRoundDayOfYear[_regularRoundDayOfYear.Count - 1] + 1;
        }
    }

    public int RelegationEndDay
    {
        get
        {
            if (GetCompetitionConst().relegationGame == 0)//无降级赛，最低联�???
                return RegularEndDay;


            return _relegationRoundDayOfYear[_relegationRoundDayOfYear.Count - 1];
        }
    }

    public int PromotionEndDay
    {
        get
        {
            if(GetCompetitionConst().promotionGame == 0)//无晋级赛，最高联�???
            {
                return RelegationEndDay;
            }
            else
            {
                if(GetHighLevelCompetitionSeason()!=null)
                {
                    EMSeason higherSeason = GetHighLevelCompetitionSeason();
                    if (this.RelegationEndDay > higherSeason.RelegationEndDay)
                        return this.RelegationEndDay;
                    else
                        return higherSeason.RelegationEndDay;
                }

                return this.RelegationEndDay;
            }
             
        }
    }

    public int SeasonEndDay
    {
        get
        {
            if (PromotionEndDay > RelegationEndDay)
                return PromotionEndDay;
            else return RelegationEndDay;
        }
    }

    public bool IsRegularEnd()
    {
        return GameManager.Instance._game.CurrentDate.DayOfYear > RegularEndDay;
    }

    public bool IsSeasonEnd()
    {
        return GameManager.Instance._game.CurrentDate.DayOfYear > SeasonEndDay;
    }

    public bool IsPlayerCompetition()
    {
        for(int i=0;i<_teams.Count;i++)
        {
            if (GameManager.Instance._game.IsPlayerTeam(_teams[i]))
                return true;
        }
        return false;
    }

    public void SortStats()
    {
        SortRankData();
        SortTeamMemberStatsRank();
        SortTeamStatsRank();
    }

    #region 赛程

    private EMMatch CreateMatch(int team1, int team2, CompetitionPhase phase, int group, int round, int matchType, int startDay)
    {

        //一场比赛数据，FPS AM8:00  AM11�???00
        int hour = 0;
        if (this.GetCompetitionConst().game == EMGameType.FPS)
            hour = 8;
        else if (this.GetCompetitionConst().game == EMGameType.MOBA)
            hour = 11;

        EMMatch match = new EMMatch();
        match._team1IdIndex = team1;
        match._team2IdIndex = team2;
        match._seasonId = this.EMSeasonId;
        match._date = new DateTime(this._startYear, 1, 1);
        match._date = match._date.AddDays(startDay - 1);
        match._date = match._date.AddHours(hour);
        match._phase = phase;
        match._group = group;
        match._round = round;
        return match;

    }

    //常规赛赛�???
    public void BuildRegularSchedule()
    {
        List<int> teamsIndexInSeason = new List<int>();
        for (int i = 0; i < this.GetCompetitionConst().teamCount; i++)
        {
            teamsIndexInSeason.Add(i);
        }

        int startDay = StartDayOfYear;
        int group = 0;
        int loopTimes = this.GetCompetitionConst().regularLoops;
        int matchType = this.GetCompetitionConst().regularMatchType;
        int[] roundGapDay = this.GetCompetitionConst().regularRoundDay;


        //---all rounds matchs one loop 单组单次循环�???
        /*1号队不动，每一轮，逆时针转动，让各队从1号头上依次跳过，每移位一次得出的对阵就是本轮对阵�???
        无论有多少个队结果都是符合要求的
        具体实现时用一个数组来处理就好�???*/
        int day = startDay;

        //循环次数  一轮比赛都安排在同一天，方便控制赛事的间隔，
        for (int loopIndex = 0; loopIndex < loopTimes; loopIndex++)
        {
            //轮数 teamsIndexs.Count - 1
            for (int i = 0; i < teamsIndexInSeason.Count - 1; i++)
            {
                //间隔天数 第l循环,第i�???
                int roundIndex = loopIndex * (teamsIndexInSeason.Count - 1) + i;

                int gapRoundDay = roundGapDay[roundGapDay.Length - 1];
                if (roundIndex < roundGapDay.Length)
                    gapRoundDay = roundGapDay[roundIndex];

                day += gapRoundDay;
                _regularRoundDayOfYear.Add(day);

                for (int j = 0; j < teamsIndexInSeason.Count / 2; j++)
                {
                    int team1 = teamsIndexInSeason[j];
                    int team2 = teamsIndexInSeason[teamsIndexInSeason.Count - j - 1];

                    EMMatch match = CreateMatch(team1, team2, CompetitionPhase.Regular, group, roundIndex, matchType, day);
                    match._matchId = _matches.Count;
                    _matches.Add(match);

                    if (_regularSchedule.ContainsKey(day))
                    {
                        _regularSchedule[day].Add(match._matchId);
                    }
                    else
                    {
                        List<int> matchesId = new List<int>();
                        matchesId.Add(match._matchId);
                        _regularSchedule.Add(day, matchesId);
                    }
                }

                teamsIndexInSeason.Insert(1, teamsIndexInSeason[teamsIndexInSeason.Count - 1]);
                teamsIndexInSeason.RemoveAt(teamsIndexInSeason.Count - 1);
            }
        }

    }

    //保级赛赛�???
    public void BuildRelegationSchedule()
    {
        //没有保级赛，最低联赛（半职业联盟）
        if (this.GetCompetitionConst().relegationGame == 0)
            return;

        //本联�??? 保级队伍
        List<int> myteams = new List<int>();
        int myTeamCount = this.GetCompetitionConst().relegationGameTeam.Length;
        for (int i = 0; i < myTeamCount; i++)
        {
            myteams.Add(this.GetCompetitionConst().relegationGameTeam[i] - 1);
        }
        
        //下级联赛 晋级队伍  
        EMCompetition lowCp = GetLowLevelCompetition();
        int outTeamCount = lowCp.Const.promotionGameTeam.Length;
        for (int i = 0; i < outTeamCount; i++)
        {
            myteams.Add(lowCp.Const.promotionGameTeam[i] - 1);
        }

        //确定比赛时间,本联赛常规赛结束，需要和下一联赛的时�??? 对上，需要注意配置表
        int startDay = GetPhaseEndDay(CompetitionPhase.Regular);
 
        //同一天结束比�???
        int group = 0;
        int loopTimes = 1;
        int matchType = this.GetCompetitionConst().relegationMatchType;
        int[] roundGapDay = this.GetCompetitionConst().relegationGameRoundDay;
 
        //---all rounds matchs one loop 单组单次循环�???
        /*1号队不动，每一轮，逆时针转动，让各队从1号头上依次跳过，每移位一次得出的对阵就是本轮对阵�???
        无论有多少个队结果都是符合要求的
        具体实现时用一个数组来处理就好�???*/
        int day = startDay;

        //循环次数  一轮比赛都安排在同一天，方便控制赛事的间隔，
        for (int loopIndex = 0; loopIndex < loopTimes; loopIndex++)
        {
            //轮数 teamsIndexs.Count - 1
            for (int i = 0; i < myteams.Count - 1; i++)
            {
                //间隔天数 第l循环,第i�???
                int roundIndex = loopIndex * (myteams.Count - 1) + i;

                int gapRoundDay = roundGapDay[roundGapDay.Length - 1];
                if (roundIndex < roundGapDay.Length)
                    gapRoundDay = roundGapDay[roundIndex];

                day += gapRoundDay;
                _relegationRoundDayOfYear.Add(day);

                for (int j = 0; j < myteams.Count / 2; j++)
                {
                    int team1 = myteams[j];
                    int team2 = myteams[myteams.Count - j - 1];

                    EMMatch match = CreateMatch(team1, team2, CompetitionPhase.Relegation, group, roundIndex, matchType, day);
                    match._matchId = _matches.Count;
                    _matches.Add(match);

                    if (_relegationSchedule.ContainsKey(day))
                    {
                        _relegationSchedule[day].Add(match._matchId);
                    }
                    else
                    {
                        List<int> matchesId = new List<int>();
                        matchesId.Add(match._matchId);
                        _relegationSchedule.Add(day, matchesId);
                    }
                }

                myteams.Insert(1, myteams[myteams.Count - 1]);
                myteams.RemoveAt(myteams.Count - 1);
            }
        }
    }

   

    #endregion

    #region 赛事事件

    public void OnSeasonRegister()
    {
        if (!IsPlayerCompetition())
            return;

        foreach (var teamid in _teams)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(teamid);
            team.HandleStartOfSeason();
        }
    }

    public void OnRoundEnd(int round)
    {
        if (IsPlayerCompetition())
        {
            GameManager.Instance._game._emailManager.SendLeagueSeasonRoundEnd(this,round);
        }
    }

    public void OnRegularEnd()
    {

        //升级队伍
        if (this.GetCompetitionConst().promotionGame == 1)
        {
            EMSeason cpHigher = GameManager.Instance._game.GetCompetition(GetCompetitionConst().nextId).GetSeason(_startYear, _startDayIndex);

            if (cpHigher == null) { Utility.LogError("cpHigher is null!"); }

            //直接升级队伍
            int count = GetCompetitionConst().promotionTeam.Length;
            for (int i = 0; i < count; i++)
            {
                int rank = GetCompetitionConst().promotionTeam[i];
                int teamID = _rankData[rank - 1].teamId;
                AddPromotionToHigherLevel(teamID);
                cpHigher.AddPromotionToThisLevel(teamID);

                //EMSeason.SendEmailPromotion(this, cpHigher, teamID);
                //EMSeason.SendSponserBones(this, cpHigher, teamID);
            }

            //进入晋级�?
            count = GetCompetitionConst().promotionGameTeam.Length;
            for (int i = 0; i < count; i++)
            {
                int rank = GetCompetitionConst().promotionGameTeam[i];
                int teamID = _rankData[rank - 1].teamId;

                if (null == _promotionGameTeams) _promotionGameTeams = new List<int>();
                _promotionGameTeams.Add(teamID);
            }
        }

        //降级队伍
        if (this.GetCompetitionConst().relegationGame == 1)
        {
            EMSeason cpLower = GameManager.Instance._game.GetCompetition(this.GetCompetitionConst().lastId).GetSeason(this._startYear, this._startDayIndex);

            if (cpLower == null){ Utility.LogError("cpLower is null!");}

            //直接降级队伍
            int count = this.GetCompetitionConst().relegationTeam.Length;
            for (int i = 0; i < count; i++)
            {
                int rank = this.GetCompetitionConst().relegationTeam[i];
                int teamID = _rankData[rank - 1].teamId;
                AddRelegationToLowerLevel(teamID);
                cpLower.AddRelegationToThisLevel(teamID);

                //EMSeason.SendEmailRelegation(this, cpLower, teamID);
            }

            //进入降级赛队�?
            count = GetCompetitionConst().relegationGameTeam.Length;
            for (int i = 0; i < count; i++)
            {
                int rank = GetCompetitionConst().relegationGameTeam[i];
                int teamID = _rankData[rank - 1].teamId;

                if (null == _relegationGameTeams) _relegationGameTeams = new List<int>();
                _relegationGameTeams.Add(teamID);
            }
        }

    }

    public void OnPromotionEnd()
    {
    }

    public void OnRelegationEnd()
    {
    }

    public void OnSeasonEnd1()
    {
        if (IsPlayerCompetition())
        {
            GameManager.Instance._game._emailManager.SendLeagueSeasonEnd(this);
        }
    }

    public void OnSeasonEnd2()
    {
        foreach (var teamid in _teams)
        {
            EMTeam team = GameManager.Instance._game.GetTeam(teamid);
            team.HandleEndOfSeason();
        }
    }

    //退�?
    public void OnSeasonEnd3()
    {
        if (IsPlayerCompetition())
        {
            GameManager.Instance._game._emailManager.SendLeagueSeasonEndRetired();
        }
    }

    public void OnSeaondEndTeam()
    {
        EmailData.SeasonEndTeamData myData = new EmailData.SeasonEndTeamData();
        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        int teamID = team._data.id;
        EMSeason _season = GameManager.Instance._game.GetSeason(this.EMSeasonId);
        myData._rank = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeagueRank();
        int LeagueTeamCount = _season._teams.Count;
        string str = "STRINGS.UI.EMAIL.LEAGUE.ENDTITLE_NORMAL";
        myData._seasonID = this.EMSeasonId;
        bool isSuperFirst = false;
        if (myData._rank == 0)
        {
            str = "STRINGS.UI.EMAIL.LEAGUE.ENDTITLE_FIRSTFALID";//超级联赛冠军，不晋级
            isSuperFirst = true;
            for (int i = 0; i < _season._promotionToHigherLevelTeams.Count; i++)
            {
                if (_season._promotionToHigherLevelTeams[i] == teamID)
                {
                    str = "STRINGS.UI.EMAIL.LEAGUE.ENDTITLE_SEASONFIRST";//冠军，肯定晋级（除了已经是超级联赛）
                    myData._promotion = true;
                    isSuperFirst = false;

                    //联赛晋级 情绪变动
                    foreach (var item in team._data.members)
                    {
                        EMTeamMember m = GameManager.Instance._game.GetTeamMember(item);
                        if (null != m)
                        {
                            if (Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.2f)) //联赛晋级选手20%概率获得7天兴奋
                            {
                                m.EmotionChange(EmotionType.Promotion, EmotionState.Excited, 7, "STRINGS.CONFIG.EMOTION.EXCITED_LEAGUEPROMOTION");
                            }
                        }
                    }

                    break;
                }
            }
            EMCompetition c = _season.GetCompetition();
            if (null != c)
            {
                GameManager.Instance._game._achivementManager.WinCup(c.Const.level, 1);
                if(c.Const.level==4 && GameManager.Instance._game.gameType == EMGameType.MOBA)
                {
                    GameManager.Instance._achivementManager_Wegame.MakeAchievement(EMAchivementManager_Wegame.StatType.moba_league_champion.ToString());
                    GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement001");
                }
                else if (c.Const.level == 4 && GameManager.Instance._game.gameType == EMGameType.FPS)
                {
                    GameManager.Instance._achivementManager_Wegame.MakeAchievement(EMAchivementManager_Wegame.StatType.fps_league_champion.ToString());
                    GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement001");
                }
            }
               
        }
        else if (myData._rank == 1)
        {
            str = "STRINGS.UI.EMAIL.LEAGUE.ENDTITLE_SECONDPROMOTIONFAILD";//亚军，没晋级

            if (_season.GetCompetitionConst().level == 4)
                str = "STRINGS.UI.EMAIL.LEAGUE.ENDTITLE_SECONDNOPROMOTIONSUCCEED";

            for (int i = 0; i < _season._promotionToHigherLevelTeams.Count; i++)
            {
                if (_season._promotionToHigherLevelTeams[i] == teamID)
                {
                    str = "STRINGS.UI.EMAIL.LEAGUE.ENDTITLE_SECONDPROMOTIONSUCCEED";//亚军，晋级
                    myData._promotion = true;
                }
            }
            EMCompetition c = _season.GetCompetition();
            if (null != c)
                GameManager.Instance._game._achivementManager.WinCup(c.Const.level, 2);
        }
        else if (myData._rank == 2)
        {
            str = "STRINGS.UI.EMAIL.LEAGUE.ENDTITLE_SEASONTHIRD";//季军，没晋级

            EMCompetition c = _season.GetCompetition();
            if (null != c)
                GameManager.Instance._game._achivementManager.WinCup(c.Const.level, 3);
        }
        else if (myData._rank == LeagueTeamCount - 1)
        {
            str = "STRINGS.UI.EMAIL.LEAGUE.ENDTITLE_SEASONLAST";//最低级联赛，任然垫底
            for (int i = 0; i < _season._relegationToLowerLevelTeams.Count; i++)
            {
                if (_season._relegationToLowerLevelTeams[i] == teamID)
                {
                    str = "STRINGS.UI.EMAIL.LEAGUE.ENDTITLE_SEASONLAST_RELEGATION";//垫底，降级
                    myData._relegation = true;
                }
            }
        }
        else if (myData._rank == LeagueTeamCount - 2)
        {
            str = "STRINGS.UI.EMAIL.LEAGUE.ENDTITLE_SEASONBADLY";//倒数二
            for (int i = 0; i < _season._relegationToLowerLevelTeams.Count; i++)
            {
                if (_season._relegationToLowerLevelTeams[i] == teamID)
                {
                    str = "STRINGS.UI.EMAIL.LEAGUE.ENDTITLE_SEASONBADLY_RELEGATION";//倒数第二，降级
                    myData._relegation = true;
                }
            }
        }
        else if (myData._rank == LeagueTeamCount - 3)
        {
            str = "STRINGS.UI.EMAIL.LEAGUE.ENDTITLE_SEASONBADLY";//倒数第三
        }


        ////////////////////////////////////////////////计算比赛场次，胜利场�?

        int myMatchCount = 0;
        int myWinCount = 0;
        for (int i = 0; i < _season._matches.Count; i++)
        {
            if (_season._matches[i].Team1.IsPlayerTeam() || _season._matches[i].Team2.IsPlayerTeam())
            {
                myMatchCount++;
                if (_season._matches[i].Team1.IsPlayerTeam())
                {
                    if (_season._matches[i].Result.scroe[0] > _season._matches[i].Result.scroe[1])
                        myWinCount++;
                }
                else
                {
                    if (_season._matches[i].Result.scroe[0] < _season._matches[i].Result.scroe[1])
                        myWinCount++;
                }
            }
        }

        myData._totleGame = myMatchCount;
        myData._winGame = myWinCount;

        myData._teamRank = new int[3];
        for (int i = 0; i < 3; i++)
        {
            myData._teamRank[i] = _season._rankData[i].teamId;
        }
        LuaManager.CfgSponsorContract contract = LuaManager.Instance.GetSponsorContract(GameManager.Instance._game._sponsorManager._sponsorContractLevel, GameManager.Instance._game._sponsorManager._sponsorContractId);
        if (myData._promotion || isSuperFirst)
        {
            if (contract.promotionBonus > 0)
            {
               GameManager.Instance._game._emailManager.SendLeagueSeasonEndSponsorPrizes(contract.level,contract.id);
            }
        }

        GameManager.Instance._game._emailManager.SendLeagueSeasonEndTeam(str, myData);
    }


    #endregion

    #region 比赛查询

    public List<EMMatch> GetMatchs(CompetitionPhase phase)
    {
        List<EMMatch> matchs = new List<EMMatch>();

        /*foreach (var daysMatch in _schedule)
        {
            var ms = daysMatch.Value.Where(m => m._phase == phase);

            foreach (var m in ms)
            {
                matchs.Add(m);
            }
        }*/

        return matchs;
    }

    public List<EMMatch> GetMatchs(CompetitionPhase phase, int roundIndex)
    {
        List<EMMatch> matchs = new List<EMMatch>();

        if(phase == CompetitionPhase.Regular)
        {
            List<int> matchIds =  _regularSchedule[_regularRoundDayOfYear[roundIndex]];

            foreach (var id in matchIds)
            {
                matchs.Add(_matches[id]);
            }
        }
        else if (phase == CompetitionPhase.Relegation)
        {
            List<int> matchIds = _relegationSchedule[_relegationRoundDayOfYear[roundIndex]];

            foreach (var id in matchIds)
            {
                matchs.Add(_matches[id]);
            }
        }

        return matchs;
    }

    public List<EMMatch> GetTodayMatches(DateTime date)
    {
        List<EMMatch> matches = new List<EMMatch>();
        if (_regularSchedule.ContainsKey(date.DayOfYear))
        {
            foreach (var mid in _regularSchedule[date.DayOfYear])
            {
                matches.Add(_matches[mid]);
            }
        }

        if (_relegationSchedule.ContainsKey(date.DayOfYear))
        {
            foreach (var mid in _relegationSchedule[date.DayOfYear])
            {
                matches.Add(_matches[mid]);
            }
        }

        return matches;
    }

    public List<EMMatch> GetCurrentRoundMatchs()
    {
        List<EMMatch> matchs = new List<EMMatch>();

        foreach (var mid in _regularSchedule[_regularRoundDayOfYear[CurrentRound]])
        {
            matchs.Add( _matches[mid]);
        }

        return matchs;
    }

    public List<EMMatch> GetAllMatchs()
    {
        List<EMMatch> matchs = new List<EMMatch>();

        /* foreach (var daysMatch in _schedule)
         {
             foreach (var m in daysMatch.Value)
             {
                 matchs.Add(m);
             }
         }*/

        return matchs;
    }

    public List<EMMatch> GetAllMatchs(int teamId)
    {
        List<EMMatch> matchs = new List<EMMatch>();
        foreach (var daysMatch in _regularSchedule)
        {
            foreach (var m in daysMatch.Value)
            {
                if(_matches[m].Team1Id == teamId || _matches[m].Team2Id == teamId)
                    matchs.Add(_matches[m]);
            }
        }
        return matchs;
    }

    public List<EMMatch> GetRelegationMatches(int teamId)
    {
        List<EMMatch> matchs = new List<EMMatch>();
        foreach (var daysMatch in _relegationSchedule)
        {
            foreach (var m in daysMatch.Value)
            {
                if (_matches[m].Team1Id == teamId || _matches[m].Team2Id == teamId)
                    matchs.Add(_matches[m]);
            }
        }
        return matchs;
    }

    public List<EMMatch> GetTargetTeamMatches(int team1, int team2)
    {
        List<EMMatch> matches = new List<EMMatch>();
        foreach (var item in _matches)
        {
            if((item.Team1Id == team1 && item.Team2Id == team2) || (item.Team2Id == team1 && item.Team1Id == team2))
            {
                matches.Add(item);
            }
        }
        return matches;
    }

    #endregion

    #region 操作

    //赛事报名
    public void SignUp(int teamId)
    {
        if (_teams.Count < this.GetCompetitionConst().teamCount)
        {
            _teams.Add(teamId);
            AddStatsRank(teamId);
        }
        else
        {
            Debug.LogError("赛事已完成报�???.");
            _teams[_teams.Count - 1] = teamId;
        }

    }


    //降级到这个联�???
    public void AddRelegationToThisLevel(int teamId)
    {
        if (_relegationToThisLevelTeams == null)
            _relegationToThisLevelTeams = new List<int>();

        foreach (var t in _relegationToThisLevelTeams)
        {
            if (t == teamId)
            {
                Utility.LogError("add same teamid.");
            }
        }

        _relegationToThisLevelTeams.Add(teamId);
    }

    //降级到低级联�???
    public void AddRelegationToLowerLevel(int teamId)
    {
        if (GetCompetitionConst().level == 2) //乙级联赛不再降级
            return;

        if (_relegationToLowerLevelTeams == null)
            _relegationToLowerLevelTeams = new List<int>();

        foreach (var t in _relegationToLowerLevelTeams)
        {
            if (t == teamId)
            {
                Utility.LogError("add same teamid.");
            }
        }

        _relegationToLowerLevelTeams.Add(teamId);
    }

    //晋级到这个联�???
    public void AddPromotionToThisLevel(int teamId)
    {
        if (_promotionToThisLevelTeams == null)
            _promotionToThisLevelTeams = new List<int>();


        foreach (var t in _promotionToThisLevelTeams)
        {
            if (t == teamId)
            {
                Utility.LogError("add same teamid.");
            }
        }

        _promotionToThisLevelTeams.Add(teamId);
    }

    //晋级到高级联�???
    public void AddPromotionToHigherLevel(int teamId)
    {
        if (GetCompetitionConst().level == 4) //顶级联赛不再晋级
            return;

        if (_promotionToHigherLevelTeams == null)
            _promotionToHigherLevelTeams = new List<int>();

        foreach (var t in _promotionToHigherLevelTeams)
        {
            if (t == teamId)
            {
                Utility.LogError("add same teamid.");
            }
        }

        _promotionToHigherLevelTeams.Add(teamId);
    }


    #endregion

    #region 查询数据

    public int GetPhaseEndDay(CompetitionPhase phase)
    {
        if(phase == CompetitionPhase.Regular)
        {
            return _regularRoundDayOfYear[_regularRoundDayOfYear.Count - 1];
        }
        else if(phase == CompetitionPhase.Relegation)
        {
            return _relegationRoundDayOfYear[_relegationRoundDayOfYear.Count - 1];
        }

        return 0;
    }

    public static int GetSeasonId(int competitionId, int year, int startDayIndex)
    {
        return year * 1000000 + startDayIndex * 1000 + competitionId;
    }

    public static int GetSeasonId(EMSeason season)
    {
        return season._startYear * 1000000 + season._startDayIndex * 1000 + season._competitionId;
    }

    public EMCompetition GetCompetition()
    {
        return GameManager.Instance._game.GetCompetition(_competitionId);
    }

    public CfgCompetition GetCompetitionConst()
    {
        return GameManager.Instance._game.GetCompetition(_competitionId).Const;
    }

    public EMCompetition GetLowLevelCompetition()
    {
        return GameManager.Instance._game.GetCompetition(this.GetCompetitionConst().lastId);
    }

    public EMSeason GetLowLevelCompetitionSeason()
    {
        if (GetLowLevelCompetition() != null)
            return GetLowLevelCompetition().GetSeason(this._startYear, this._startDayIndex);
        return null;
    }

    public EMCompetition GetHighLevelCompetition()
    {
        return GameManager.Instance._game.GetCompetition(this.GetCompetitionConst().nextId);
    }

    public EMSeason GetHighLevelCompetitionSeason()
    {
        if (GetHighLevelCompetition() != null)
            return GetHighLevelCompetition().GetSeason(this._startYear, this._startDayIndex);
        return null;
    }

    #endregion

    #region 数据统计

    //积分排名
    [Serializable]
    public class RankData : IComparable<RankData>,ICloneable
    {
        public int teamId;
        public int groupId;
        public int win;
        public int draw;
        public int lose;
        public int points
        {
            get
            {
                return win * 3 + draw;
            }
        }
        public int rank;

        //排名规则 1.积分一�??? 按比赛得分排�??? 2.得分一�??? 按id�???
        public int CompareTo(RankData rankData)
        {
            if (rankData.points.CompareTo(points) == 0)
            {
                return rankData.teamId.CompareTo(teamId);
            }
            return rankData.points.CompareTo(points);
        }

        public object Clone()
        {
            RankData CloneData = new RankData(teamId);
            CloneData.groupId = groupId;
            CloneData.win = win;
            CloneData.lose = lose;
            CloneData.draw = draw;
            CloneData.rank = rank;
            return CloneData;
        }

        public RankData(int teamId)
        {
            this.teamId = teamId;
        }
    }

    //选手统计
    [Serializable]
    public class TeamMemberStatsData
    {
        public int teamMemberId;
        public int winGame;
        private int _totalGame;
        public int totalGame
        {
            get
            {
                if (_totalGame == 0)
                    _totalGame = 1;
                return _totalGame;
            }
            set
            {
                _totalGame = value;
            }
        }
        public int kills;
        public int deads;
        public int assists;
        public float rating
        {
            get { return ((float)(kills + assists)) / (deads + 1); }
        }

        public TeamMemberStatsData(int memberId)
        {
            teamMemberId = memberId;
        }
    }

    //战队统计
    [Serializable]
    public class TeamStatsData
    {
        public int teamId;
        public int winGame;
        public int totalGame;

        public float WinRating
        {
            get {
                if (totalGame == 0)
                    return 0;

                return (float)winGame / totalGame;
            }
        }

        public TeamStatsData(int teamId)
        {
            this.teamId = teamId;
        }
    }

    //选手统计类型
    public enum TeamMemberStatsType
    {
        rating,
        kill,
        assist,
        dead,
        count,
    }

    //战队统计类型
    public enum TeamStatsType
    {
        teamWinRating,
        count,
    }

    //联赛排名
    public List<RankData> _rankData = new List<RankData>();

    //个人数据
    public Dictionary<int, TeamMemberStatsData> _teamMemberStatsData = new Dictionary<int, TeamMemberStatsData>();
    //战队数据
    public Dictionary<int, TeamStatsData> _teamStatsData = new Dictionary<int, TeamStatsData>();

    //个人数据排行
    public Dictionary<TeamMemberStatsType, List<int>> _teamMemberStatsDataRank = new Dictionary<TeamMemberStatsType, List<int>>();
    //战队数据排行
    public Dictionary<TeamStatsType, List<int>> _teamStatsDataRank = new Dictionary<TeamStatsType, List<int>>();


    public void AddStatsRank(int teamId)
    {
        AddRankData(teamId);
        AddTeamMemberStatsRankData(teamId);
        AddTeamStatsRankData(teamId);
    }

    void AddRankData(int teamId)
    {
        if (GetTeamRankData(teamId) == null)
        {
            RankData data = new RankData(teamId);
            _rankData.Add(data);
        }
    }

    void AddTeamMemberStatsRankData(int teamId)
    {
        //队员数据统计
        EMTeam team = GameManager.Instance._game.GetTeam(teamId);
        List<EMTeamMember> ms = team.GetAllTeamMember();
        foreach (var p in ms)
        {
            if (!_teamMemberStatsData.ContainsKey(p._data.id))
            {
                TeamMemberStatsData statData = new TeamMemberStatsData(p._data.id);
                _teamMemberStatsData.Add(p._data.id, statData);

                for(int i=0;i< (int)TeamMemberStatsType.count;i++)
                {
                    TeamMemberStatsType type = (TeamMemberStatsType)i;
                    if(!_teamMemberStatsDataRank.ContainsKey(type))
                    {
                        _teamMemberStatsDataRank.Add(type, new List<int>());
                    }
                    _teamMemberStatsDataRank[type].Add(p._data.id);
                }
            }
        }
    }

    void AddTeamStatsRankData(int teamId)
    {
        //战队数据统计
        EMTeam team = GameManager.Instance._game.GetTeam(teamId);
        if (!_teamStatsData.ContainsKey(teamId))
        {
            TeamStatsData statData = new TeamStatsData(teamId);
            _teamStatsData.Add(teamId, statData);

            for (int i = 0; i < (int)TeamStatsType.count; i++)
            {
                TeamStatsType type = (TeamStatsType)i;
                if (!_teamStatsDataRank.ContainsKey(type))
                {
                    _teamStatsDataRank.Add(type, new List<int>());
                }
                _teamStatsDataRank[type].Add(teamId);
            }
        }
    }


    //刷新联赛排名
    void SortRankData()
    {
        _rankData.Sort();

        //跟玩家同名次时 玩家名次始终靠前
        int point = 0;
        int rank = -1;
        for (int i = 0; i < _rankData.Count; i++)
        {
            if (_rankData[i].teamId == GameManager.Instance._game.GetPlayerTeam()._data.id)
            {
                point = _rankData[i].points;
                rank = i;
                break;
            }
        }
        for (int i = 0; i < rank; i++)
        {
            if (_rankData[i].points == point)
            {
                var temp = _rankData[rank];
                _rankData[rank] = _rankData[i];
                _rankData[i] = temp;
                break;
            }
        }

        if (GameManager.Instance._debugMode)
        {
            for (int i = 0; i < _rankData.Count; i++)
            {
                if (_rankData[i].teamId == GameManager.Instance._game.GetPlayerTeam()._data.id)
                {
                    var temp = _rankData[1];
                    _rankData[1] = _rankData[i];
                    _rankData[i] = temp;
                    break;
                }
            }
        }


        for (int i = 0; i < _rankData.Count; i++)
        {
            _rankData[i].rank = i;
        }

   
    }
    //刷新个人统计排名
    void SortTeamMemberStatsRank()
    {
        //1.通用统计 
        foreach (var rankitem in _teamMemberStatsDataRank)
        {
            if (rankitem.Key == TeamMemberStatsType.kill)
            {
                rankitem.Value.Sort((left, right) =>
                {
                    if (_teamMemberStatsData[left].kills < _teamMemberStatsData[right].kills)
                        return 1;
                    else if (_teamMemberStatsData[left].kills == _teamMemberStatsData[right].kills)
                        return 0;
                    else
                        return -1;
                });
            }
            else if (rankitem.Key == TeamMemberStatsType.dead)
            {
                rankitem.Value.Sort((left, right) =>
                {
                    if (_teamMemberStatsData[left].deads < _teamMemberStatsData[right].deads)
                        return 1;
                    else if (_teamMemberStatsData[left].deads == _teamMemberStatsData[right].deads)
                        return 0;
                    else
                        return -1;
                });
            }
            else if (rankitem.Key == TeamMemberStatsType.assist)
            {
                rankitem.Value.Sort((left, right) =>
                {
                    if (_teamMemberStatsData[left].assists < _teamMemberStatsData[right].assists)
                        return 1;
                    else if (_teamMemberStatsData[left].assists == _teamMemberStatsData[right].assists)
                        return 0;
                    else
                        return -1;
                });
            }
            else if (rankitem.Key == TeamMemberStatsType.rating)
            {
                rankitem.Value.Sort((left, right) =>
                {
                    if (_teamMemberStatsData[left].rating < _teamMemberStatsData[right].rating)
                        return 1;
                    else if (_teamMemberStatsData[left].rating == _teamMemberStatsData[right].rating)
                        return 0;
                    else
                        return -1;
                });
            }
        }

        //2.特定统计
        if (GetCompetitionConst().game == EMGameType.FPS)
            SortTeamMemberStatsRankFPS();
        else if (GetCompetitionConst().game == EMGameType.MOBA)
            SortTeamMemberStatsRankMOBA();
    }
    //刷新战队统计排名
    void SortTeamStatsRank()
    {
        //1.通用统计 
        foreach (var rankitem in _teamStatsDataRank)
        {
            if (rankitem.Key == TeamStatsType.teamWinRating)
            {
                rankitem.Value.Sort((left, right) =>
                {
                    if (_teamStatsData[left].WinRating < _teamStatsData[right].WinRating)
                        return 1;
                    else if (_teamStatsData[left].WinRating == _teamStatsData[right].WinRating)
                        return 0;
                    else
                        return -1;
                });
            }
        }

        //2.特定统计
        if (GetCompetitionConst().game == EMGameType.FPS)
            SortTeamStatsRankFPS();
        else if (GetCompetitionConst().game == EMGameType.MOBA)
            SortTeamStatsRankMOBA();
    }

    void SortTeamMemberStatsRankFPS()
    {
        
    }

    void SortTeamMemberStatsRankMOBA()
    {

    }

    void SortTeamStatsRankFPS()
    {

    }

    void SortTeamStatsRankMOBA()
    {

    }


    public RankData GetTeamRankData(int teamid)
    {
        foreach (var r in _rankData)
        {
            if (r.teamId == teamid)
                return r;
        }

        return null;
    }

    public List<int> GetTeamMemberStatsRank(TeamMemberStatsType type)
    {
        return _teamMemberStatsDataRank[type];
    }

    public List<int> GetTeamStatsRank(TeamStatsType type)
    {
        return _teamStatsDataRank[type];
    }

    #endregion

}

/// <summary>
/// 杯赛
/// </summary>
[Serializable]
public class EMCup
{
    [Serializable]
    public class EMCupPhase
    {
        public List<EMCupPhaseGroup> _group;
        public EMCupPhase()
        {
            _group = new List<EMCupPhaseGroup>();
        }
    }

    [Serializable]
    public class EMCupPhaseGroup
    {
        public List<List<EMMatch>> _match;
        public List<List<EMMatch>> _commonMatch; //正常淘汰赛比�?
        public List<List<EMMatch>> _loserMatch; //败者组比赛，只有双败淘汰赛才有
        public List<EMCupPhaseTeam> _team;
        public EMCupPhaseGroup()
        {
            _team = new List<EMCupPhaseTeam>();
            _match = new List<List<EMMatch>>();
            _commonMatch = new List<List<EMMatch>>();
            _loserMatch = new List<List<EMMatch>>();
        }
    }

    [Serializable]
    public class EMCupPhaseTeam
    {
        public int _teamId;
        public int _score;
        public int _win;
        public int _lose;
        public int _draw;
        public int _gameCount;
        public float _kda;
        public EMCupPhaseTeam(int teamId, int score)
        {
            _teamId = teamId;
            _score = score;
        }
    }

    [Serializable]
    public class EMCupHistory
    {
        public List<EMCupHistoryDetail> _data = new List<EMCupHistoryDetail>();

        public EMCupHistoryDetail _bestRank
        {
            get
            {
                EMCupHistoryDetail data = null;
                int maxRank = int.MaxValue;

                foreach (var d in _data)
                {
                    if(d._rank < maxRank)
                    {
                        maxRank = d._rank;
                        data = d;
                    }
                }

                return data;
            }
        }
        public EMCupHistoryDetail _recentRank
        {
            get
            {
                if (_data.Count > 0)
                    return _data[_data.Count - 1];
                return null;
            }
        }
        public int _1stTimes
        {
            get
            {
                int count = 0;
                foreach (var d in _data)
                {
                    if (d._rank == 1)
                    {
                        count++;
                    }
                }
                return count;
            }
        }
        public int _2ndTimes
        {
            get
            {
                int count = 0;
                foreach (var d in _data)
                {
                    if (d._rank == 2)
                    {
                        count++;
                    }
                }
                return count;

            }
        }
        public int _3rdTimes
        {
            get
            {
                int count = 0;
                foreach (var d in _data)
                {
                    if (d._rank == 3)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        public List<EMCupHistoryDetail> GetHistoryData(DateTime from,DateTime end)
        {
            List<EMCupHistoryDetail> datas = new List<EMCupHistoryDetail>();
            foreach(var d in _data)
            {
                if (d._time >= from && d._time <= end)
                    datas.Add(d);
            }

            return datas;
        }
    }

    [Serializable]
    public class EMCupHistoryDetail
    {
        public DateTime _time;
        public int _rank;
        public EMCupHistoryDetail(DateTime time, int rank)
        {
            _time = time;
            _rank = rank;
        }
    }

    public bool playerJoin; //玩家参加标识
    public int day; //年内第几天开始的
    public int time; //持续时间天数
    public int cupID;
    public EMGameType game;
    public List<EMCupPhase> phases;
    public List<int> emptyDays;
    public bool sponsorLocked;
    public List<int> lastFinalPhaseRank; //记录最近一次杯赛决赛圈排名

    private EMCupHistory history;
    public EMCupHistory PlayerHistory { get { if (null == history) history = new EMCupHistory(); return history; } }

    public LuaManager.CfgCup Const { get { if (null == cfgCupData) GenerateCfgCup(); return cfgCupData; } }
    public LuaManager.CfgCupPhase PhaseConst(int phaseID) { if (null == cfgCupPhaseData) GenerateCfgCupPhase(); return cfgCupPhaseData[phaseID]; }

    private LuaManager.CfgCup cfgCupData;
    private Dictionary<int, LuaManager.CfgCupPhase> cfgCupPhaseData;

    private bool finished;
    public bool end { get { return finished; } }
    private int seed;

    private Dictionary<int, List<EMMatch>> matches; //全部比赛
    private List<int> matchDays; //比赛�?

    public bool inited { get { return phases != null && phases.Count > 0; } }
    public bool locked { get { return phases.Count == 0; } } //是否显示参赛队伍
    public bool avaliable { get { return GameManager.Instance._game.CurrentDate.DayOfYear >= day; } } //是否显示赛程

    public bool isFinishDuringDate(DateTime start, DateTime end, ref int year) //是否结束于某段时间内
    {
        if(start.Year == end.Year)
        {
            year = start.Year;
            if (day + time >= start.DayOfYear && day + time <= end.DayOfYear)
                return true;
        }
        else if(start.Year + 1 == end.Year)
        {
            if (day + time >= start.DayOfYear)
            {
                year = start.Year;
                return true;
            }

            if(day + time <= end.DayOfYear)
            {
                year = end.Year;
                return true;
            }
        }

        return false;
    }
    public bool isFirstDay(DateTime d) { return day == d.DayOfYear; } //是否是杯赛开始日
    public bool isLastDay(DateTime d) { return day + time == d.DayOfYear; } //是否是杯赛结束日
    public bool isUnderWay(DateTime d) { return d.DayOfYear >= day && d.DayOfYear <= day + time && matchDays.Contains(d.DayOfYear); }//是否是杯赛进行日
    public bool isConflict(EMCup cup) { return !((day < cup.day && day + time < cup.day) || (day > cup.day + cup.time && day + time > cup.day + cup.time)); } //是否与其他杯赛冲�?
    public bool havePlayerMatch(DateTime d) { return isUnderWay(d) && matches.ContainsKey(d.DayOfYear); } //是否有玩家参加的杯赛
    public bool mustJoin //玩家是否强制参赛
    {
        get
        {
            if (phases.Count > 0)
            {
                int playerTeam = GameManager.Instance._game.GetPlayerTeam()._data.id;
                foreach (var group in phases[0]._group)
                {
                    foreach (var team in group._team)
                    {
                        if (team._teamId == playerTeam)
                            return true;
                    }
                }
            }
            return false;
        }
    }

    public EMCup(int day, int time, int cupID, EMGameType game)
    {
        this.day = day;
        this.time = time - day;
        this.cupID = cupID;
        this.game = game;

        lastFinalPhaseRank = new List<int>();

        EMCup cup = GetCup(cupID);
        if(null != cup)
        {
            history = Utility.Clone(cup.PlayerHistory);
        }
        else
            history = new EMCupHistory();

        Reset();
    }

    public void Reset()
    {
        playerJoin = false;
        phases = new List<EMCupPhase>();
        emptyDays = new List<int>();
        matches = new Dictionary<int, List<EMMatch>>();
        matchDays = new List<int>();
        finished = false;
        sponsorLocked = false;
        seed = GameManager.Instance._random.Next();
    }

    //玩家做出参赛选择前只生成参赛队伍
    public void BuildTeams(int phaseIndex = 0)
    {
        LuaManager.CfgCup cfgCup = Const;
        for (int i = 0; i < cfgCup.phase[phaseIndex].Length; i++)
        {
            LuaManager.CfgCupPhase cfgCupPhase = PhaseConst(cfgCup.phase[phaseIndex][i]);

            //if(phase == 0)
            {
                GetTeams(cfgCupPhase, phaseIndex);
            }
        }

        foreach (var g in phases[phaseIndex]._group)
        {
            foreach (var team in g._team)
            {
                team._score = 0;
                team._lose = 0;
                team._win = 0;
            }
        }
    }

    //替换一只原有队伍为新队伍
    public void ReplaceTeam(int teamID)
    {
        if (!inited || phases[0]._group[0]._team.Count == 0)
            return;

        int oldTeam = phases[0]._group[0]._team[0]._teamId;
        EMCupPhaseTeam team = new EMCupPhaseTeam(teamID, 0);

        phases[0]._group[0]._team.RemoveAt(0);
        phases[0]._group[0]._team.Add(team);

        GameManager.Instance._game.GetTeam(oldTeam).GetClub().CupReplaced(cupID);
    }

    //玩家做出参赛选择后生成比赛
    public void BuildMatches(int phaseIndex)
    {
        //if (!playerJoin) //玩家不参加的杯赛不进行比赛和模拟
        //    return;

        int playerTeam = GameManager.Instance._game.GetPlayerTeam()._data.id;
        LuaManager.CfgCup cfgCup = Const;
        for (int i = 0; i < cfgCup.phase[phaseIndex].Length; i++)
        {
            LuaManager.CfgCupPhase cfgCupPhase = PhaseConst(cfgCup.phase[phaseIndex][i]);

            if(phaseIndex == 0 && phases[phaseIndex]._group[i]._team.Count < cfgCupPhase.teamCount)
            {
                if(playerJoin && !CheckTeamRepeated(playerTeam)) //加入玩家
                {
                    phases[phaseIndex]._group[i]._team.Add(new EMCupPhaseTeam(playerTeam, 0));
                }
                
                //Then 尝试加入替代队伍
                if(phases[phaseIndex]._group[i]._team.Count < cfgCupPhase.teamCount)
                {
                    if(null != cfgCupPhase.replaceTeams)
                    {
                        int replaceIndex = 0;
                        while(phases[phaseIndex]._group[i]._team.Count < cfgCupPhase.teamCount && replaceIndex < cfgCupPhase.replaceTeams.Length)
                        {
                            List<EMCup.EMCupPhaseTeam> temp = new List<EMCupPhaseTeam>();
                            AnalysisTeamString(temp, cfgCupPhase.replaceTeams[replaceIndex].Split('-'), phaseIndex);
                            if (temp.Count > 0)
                            {
                                if (null == phases[phaseIndex]._group[i]._team.Find((t) => (t._teamId == temp[0]._teamId)))
                                {
                                    phases[phaseIndex]._group[i]._team.Add(new EMCupPhaseTeam(temp[0]._teamId, 0));
                                }
                            }
                            replaceIndex++;
                        }
                    }
                    else
                    {
                        if(!string.IsNullOrEmpty(cfgCupPhase.replace))
                        {
                            AnalysisTeamString(phases[phaseIndex]._group[i]._team, cfgCupPhase.replace.Split('-'), phaseIndex);
                        }
                    }
                }

                //仍然不足时 尝试随机选队伍填充满
                while (phases[phaseIndex]._group[i]._team.Count < cfgCupPhase.teamCount)
                {
                    List<EMCup.EMCupPhaseTeam> temp = new List<EMCupPhaseTeam>();
                    AnalysisTeamString(temp, ("RAND-ALL-1").Split('-'), phaseIndex);
                    if (temp.Count > 0)
                    {
                        if (null == phases[phaseIndex]._group[i]._team.Find((t) => (t._teamId == temp[0]._teamId)))
                        {
                            phases[phaseIndex]._group[i]._team.Add(new EMCupPhaseTeam(temp[0]._teamId, 0));
                        }
                    }
                }
            }

            switch (cfgCupPhase.type)
            {
                case EMCupCompetitionType.KnockOut:
                case EMCupCompetitionType.DET:
                case EMCupCompetitionType.TIDET:
                    phases[phaseIndex]._group[i]._match.Add(new List<EMMatch>());
                    phases[phaseIndex]._group[i]._commonMatch.Add(new List<EMMatch>());
                    int cupParam = 0;
                    int count = phases[phaseIndex]._group[i]._team.Count;
                    int total = Utility.GetMinPowerOf2(count, out cupParam);
                    int maxRounds = cupParam;
                    if (cfgCupPhase.rounds > 0 && cfgCupPhase.rounds <= cupParam)
                        cupParam = cfgCupPhase.rounds;

                    int day = cfgCup.date + 1;
                    if (phaseIndex > 0)
                    {
                        for (int j = 0; j < phaseIndex; j++)
                        {
                            int maxDay = 0;
                            for (int k = 0; k < cfgCup.phase[j].Length; k++)
                            {
                                LuaManager.CfgCupPhase cfgP = PhaseConst(cfgCup.phase[j][k]);
                                if (cfgP.roundDay[cfgP.roundDay.Length - 1] > maxDay)
                                    maxDay = cfgP.roundDay[cfgP.roundDay.Length - 1];
                            }
                            day += maxDay;
                            day++;
                        }
                    }

                    int firstDay = cfgCupPhase.roundDay[0];

                    if (cfgCupPhase.type == EMCupCompetitionType.TIDET) //TI双败淘汰�?
                    {
                        //首轮比赛
                        //上半区队伍进行胜者组比赛
                        for (int j = 0; j < count / 2; j += 2)
                        {
                            EMMatch m = CreateMatch(phases[phaseIndex]._group[i]._team[j]._teamId, phases[phaseIndex]._group[i]._team[j + 1]._teamId, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
                            phases[phaseIndex]._group[i]._match[0].Add(m);
                            phases[phaseIndex]._group[i]._commonMatch[0].Add(m);
                        }
                        //下半区队伍进行败者组比赛
                        phases[phaseIndex]._group[i]._loserMatch.Add(new List<EMMatch>());
                        for (int j = count / 2; j < count; j += 2)
                        {
                            EMMatch m = CreateMatch(phases[phaseIndex]._group[i]._team[j]._teamId, phases[phaseIndex]._group[i]._team[j + 1]._teamId, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
                            phases[phaseIndex]._group[i]._match[0].Add(m);
                            phases[phaseIndex]._group[i]._loserMatch[0].Add(m);
                        }
                    }
                    else //常规淘汰赛和常规双败淘汰�?
                    {
                        if (count == total)
                        {
                            for (int j = 0; j < count; j += 2)
                            {
                                EMMatch m = CreateMatch(phases[phaseIndex]._group[i]._team[j]._teamId, phases[phaseIndex]._group[i]._team[j + 1]._teamId, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
                                phases[phaseIndex]._group[i]._match[0].Add(m);
                                phases[phaseIndex]._group[i]._commonMatch[0].Add(m);
                            }
                        }
                        else
                        {
                            if (cfgCupPhase.randomBye == 0) //不随机轮�?
                            {
                                int diff = total - count;
                                //前面的队伍正常匹�?
                                for (int j = 0; j < total - diff * 2; j += 2)
                                {
                                    EMMatch m = CreateMatch(phases[phaseIndex]._group[i]._team[j]._teamId, phases[phaseIndex]._group[i]._team[j + 1]._teamId, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
                                    phases[phaseIndex]._group[i]._match[0].Add(m);
                                    phases[phaseIndex]._group[i]._commonMatch[0].Add(m);
                                }
                                //安排靠后的队伍轮�?
                                int index = total - diff * 2;
                                for (int j = total - diff * 2; j < total; j += 2)
                                {
                                    EMMatch m = CreateMatch(phases[phaseIndex]._group[i]._team[index]._teamId, -1, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
                                    phases[phaseIndex]._group[i]._match[0].Add(m);
                                    phases[phaseIndex]._group[i]._commonMatch[0].Add(m);
                                    index++;
                                }
                            }
                            else //随机轮空
                            {
                                int diff = total - count;
                                List<EMCupPhaseTeam> random = ListRandom(phases[phaseIndex]._group[i]._team);
                                for (int j = 0; j < total - diff * 2; j += 2)
                                {
                                    EMMatch m = CreateMatch(random[j]._teamId, random[j + 1]._teamId, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
                                    phases[phaseIndex]._group[i]._match[0].Add(m);
                                    phases[phaseIndex]._group[i]._commonMatch[0].Add(m);
                                }
                                //安排靠后的队伍轮�?
                                int index = total - diff * 2;
                                for (int j = total - diff * 2; j < total; j += 2)
                                {
                                    EMMatch m = CreateMatch(random[index]._teamId, -1, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
                                    phases[phaseIndex]._group[i]._match[0].Add(m);
                                    phases[phaseIndex]._group[i]._commonMatch[0].Add(m);
                                    index++;
                                }
                            }
                        }

                        if (cfgCupPhase.type == EMCupCompetitionType.DET) //双败赛要生成败者组比赛 双败赛暂时不支持首轮存在轮空队！
                        {
                            //生成败者组首轮比赛
                            phases[phaseIndex]._group[i]._loserMatch.Add(new List<EMMatch>());
                            for (int j = 0; j < count / 2; j += 2)
                            {
                                int match1 = phases[phaseIndex]._group[i]._match[0][j]._matchId;
                                int match2 = phases[phaseIndex]._group[i]._match[0][j + 1]._matchId;
                                EMMatch m = CreateMatchSpecial(match1, 1, match2, 1, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
                                phases[phaseIndex]._group[i]._match[0].Add(m);
                                phases[phaseIndex]._group[i]._loserMatch[0].Add(m);
                            }
                        }
                    }

                    int mtotal = total / 2;
                    if (cfgCupPhase.type == EMCupCompetitionType.TIDET) mtotal /= 2;
                    int round = 1;
                    int newDay = 0;
                    while (round < cupParam)
                    {
                        phases[phaseIndex]._group[i]._match.Add(new List<EMMatch>());
                        phases[phaseIndex]._group[i]._commonMatch.Add(new List<EMMatch>());
                        newDay = day + cfgCupPhase.roundDay[round];
                        if (cfgCupPhase.type != EMCupCompetitionType.TIDET || mtotal > 1)
                        {
                            for (int j = 0; j < mtotal; j += 2)
                            {
                                int match1 = phases[phaseIndex]._group[i]._match[round - 1][j]._matchId;
                                int match2 = phases[phaseIndex]._group[i]._match[round - 1][j + 1]._matchId;
                                EMMatch m = CreateMatchSpecial(match1, 0, match2, 0, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[round], newDay, round);
                                phases[phaseIndex]._group[i]._match[round].Add(m);
                                phases[phaseIndex]._group[i]._commonMatch[round].Add(m);
                            }
                        }

                        if (cfgCupPhase.type == EMCupCompetitionType.DET || cfgCupPhase.type == EMCupCompetitionType.TIDET)
                        {
                            if (round == maxRounds - 1) 
                            {
                                if (cfgCupPhase.type == EMCupCompetitionType.DET)
                                {
                                    //生成败者组最后一轮比�?
                                    phases[phaseIndex]._group[i]._loserMatch.Add(new List<EMMatch>());
                                    int match1 = phases[phaseIndex]._group[i]._match[round][0]._matchId;
                                    int match2 = phases[phaseIndex]._group[i]._loserMatch[round - 1][phases[phaseIndex]._group[i]._loserMatch[round - 1].Count - 1]._matchId;
                                    EMMatch m = CreateMatchSpecial(match1, 1, match2, 0, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[round], newDay, round);
                                    phases[phaseIndex]._group[i]._match[round].Add(m);
                                    phases[phaseIndex]._group[i]._loserMatch[round].Add(m);

                                    //生成总决�?
                                    phases[phaseIndex]._group[i]._match.Add(new List<EMMatch>());
                                    phases[phaseIndex]._group[i]._commonMatch.Add(new List<EMMatch>());
                                    newDay = day + cfgCupPhase.roundDay[round + 1];
                                    EMMatch final = CreateMatchSpecial(match1, 0, m._matchId, 0, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[round + 1], newDay, round + 1);
                                    phases[phaseIndex]._group[i]._match[maxRounds].Add(final);
                                    phases[phaseIndex]._group[i]._commonMatch[maxRounds].Add(final);
                                }
                                else
                                {
                                    //生成败者组最后一轮比�?
                                    phases[phaseIndex]._group[i]._loserMatch.Add(new List<EMMatch>());
                                    int match1 = phases[phaseIndex]._group[i]._commonMatch[round - 1][0]._matchId;
                                    int match2 = phases[phaseIndex]._group[i]._loserMatch[round - 1][phases[phaseIndex]._group[i]._loserMatch[round - 1].Count - 1]._matchId;
                                    EMMatch m = CreateMatchSpecial(match1, 1, match2, 0, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[round - 1], newDay, round);
                                    phases[phaseIndex]._group[i]._match[round].Add(m);
                                    phases[phaseIndex]._group[i]._loserMatch[round].Add(m);

                                    //生成总决�?
                                    match2 = phases[phaseIndex]._group[i]._loserMatch[round][0]._matchId;
                                    EMMatch final = CreateMatchSpecial(match1, 0, match2, 0, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[round], newDay, round + 1);
                                    phases[phaseIndex]._group[i]._match[round].Add(final);
                                    phases[phaseIndex]._group[i]._commonMatch[round].Add(final);
                                }
                            }
                            else
                            {
                                phases[phaseIndex]._group[i]._loserMatch.Add(new List<EMMatch>());
                                int mCount = (int)Mathf.Pow(2, cupParam - round + 1);
                                List<EMMatch> ms = new List<EMMatch>();
                                //生成败者组中间轮比�?
                                for (int j = 0; j < mCount / 4; j++) //首先是本轮胜者组的失败者和前一轮败者组的胜利者交叉比�?
                                {
                                    int match1 = phases[phaseIndex]._group[i]._match[cfgCupPhase.type == EMCupCompetitionType.TIDET ? round - 1 : round][j]._matchId;
                                    int match2 = phases[phaseIndex]._group[i]._match[round - 1][phases[phaseIndex]._group[i]._match[round - 1].Count - (mCount / 4 - 1 - j) - 1]._matchId;
                                    EMMatch m = CreateMatchSpecial(match1, 1, match2, 0, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[round], newDay, cfgCupPhase.type == EMCupCompetitionType.TIDET ? round - 1 : round);
                                    ms.Add(m);
                                }
                                phases[phaseIndex]._group[i]._match[round].AddRange(ms);
                                phases[phaseIndex]._group[i]._loserMatch[round].AddRange(ms);
                                ms.Clear();
                                //然后是本轮败者组的二阶段比赛
                                for (int j = mCount / 4 - 2; j >= 0; j -= 2)
                                {
                                    int match1 = phases[phaseIndex]._group[i]._loserMatch[round][phases[phaseIndex]._group[i]._loserMatch[round].Count - j - 2]._matchId;
                                    int match2 = phases[phaseIndex]._group[i]._loserMatch[round][phases[phaseIndex]._group[i]._loserMatch[round].Count - j - 1]._matchId;
                                    EMMatch m = CreateMatchSpecial(match1, 0, match2, 0, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[round], newDay, round);
                                    ms.Add(m);
                                }
                                phases[phaseIndex]._group[i]._match[round].AddRange(ms);
                                phases[phaseIndex]._group[i]._loserMatch[round].AddRange(ms);
                            }
                        }

                        mtotal /= 2;
                        round++;
                    }
                    
                    break;
                case EMCupCompetitionType.RoundRobin:
                case EMCupCompetitionType.RoundRobinBO2:
                    int rounds = cfgCupPhase.rounds;
                    if (rounds == 0) rounds = 1;

                    int startDate = cfgCup.date + 1;
                    if (phaseIndex > 0)
                    {
                        for (int j = 0; j < phaseIndex; j++)
                        {
                            int maxDay = 0;
                            for (int k = 0; k < cfgCup.phase[j].Length; k++)
                            {
                                LuaManager.CfgCupPhase cfgP = PhaseConst(cfgCup.phase[j][k]);
                                if (cfgP.roundDay[cfgP.roundDay.Length - 1] > maxDay)
                                    maxDay = cfgP.roundDay[cfgP.roundDay.Length - 1];
                            }
                            startDate += maxDay;
                        }
                    }

                    for (int loopIndex = 0; loopIndex < rounds; loopIndex++)
                    {
                        int n, m, team1, team2;
                        n = phases[phaseIndex]._group[i]._team.Count;
                        if (n % 2 == 0) { m = n; }
                        else { m = n + 1; }
                        int a = 1, b = 1, index = 1, loop = 0;
                        for (int j = 1; j <= (m - 1) * (m / 2); j++)
                        {
                            if (a >= m) a = 1;
                            if (index > m / 2) index = 1;
                            if (index == 1)
                            {
                                loop++;
                                phases[phaseIndex]._group[i]._match.Add(new List<EMMatch>());
                                if (j == 1)
                                {
                                    b = m;
                                }
                                else
                                {
                                    b = a;
                                }
                                if (((j - 1) / (m / 2) % 2) == 0)
                                {
                                    team1 = phases[phaseIndex]._group[i]._team[a - 1]._teamId;
                                    team2 = phases[phaseIndex]._group[i]._team[m - 1]._teamId;
                                }
                                else
                                {
                                    team1 = phases[phaseIndex]._group[i]._team[m - 1]._teamId;
                                    team2 = phases[phaseIndex]._group[i]._team[a - 1]._teamId;
                                }
                                EMMatch match = CreateMatch(team1, team2, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], startDate + cfgCupPhase.roundDay[loopIndex * (n - 1) + loop - 1], rounds);
                                phases[phaseIndex]._group[i]._match[loopIndex * (n - 1) + loop - 1].Add(match);
                            }
                            else if (index > 1 && index <= m / 2)
                            {
                                if (b > 1) b--;
                                else b = m - 1;
                                team1 = phases[phaseIndex]._group[i]._team[a - 1]._teamId;
                                team2 = phases[phaseIndex]._group[i]._team[b - 1]._teamId;
                                EMMatch match = CreateMatch(team1, team2, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], startDate + cfgCupPhase.roundDay[loopIndex * (n - 1) + loop - 1], rounds);
                                phases[phaseIndex]._group[i]._match[loopIndex * (n - 1) + loop - 1].Add(match);
                            }

                            index++;
                            a++;
                        }
                    }
                    break;
            }
        }
    }

    //public void AddTeamScore(int teamId, int score)
    //{
    //    if (phases.Count > 0)
    //    {
    //        foreach (var t in phases[phases.Count - 1]._group)
    //        {
    //            for (int i = 0; i < t._team.Count; i++)
    //            {
    //                if (t._team[i]._teamId == teamId)
    //                {
    //                    t._team[i]._score += score;
    //                    return;
    //                }
    //            }
    //        }
    //    }
    //}

    //public int GetTeamScore(int teamId)
    //{
    //    int score = 0;
    //    if(phases.Count > 0)
    //    {
    //        foreach(var t in phases[phases.Count - 1]._group)
    //        {
    //            for (int i = 0; i < t._team.Count; i++)
    //            {
    //                if (t._team[i]._teamId == teamId)
    //                {
    //                    return t._team[i]._score;
    //                }
    //            }
    //        }
    //    }
    //    return score;
    //}

    private void GetTeams(LuaManager.CfgCupPhase phase, int phaseIndex)
    {
        if(phaseIndex > phases.Count )
        {
            Utility.LogError(" Phase overflow !!!");
            return;
        }

        List<EMCupPhaseTeam> teams = new List<EMCupPhaseTeam>();
        if (phaseIndex == phases.Count)
        {
            EMCupPhase cupPhase = new EMCupPhase();
            phases.Add(cupPhase);
            cupPhase._group = new List<EMCupPhaseGroup>();
            EMCupPhaseGroup group = new EMCupPhaseGroup();
            group._team = teams;
            cupPhase._group.Add(group);
        }
        else
        {
            EMCupPhaseGroup group = new EMCupPhaseGroup();
            group._team = teams;
            phases[phaseIndex]._group.Add(group);
        }

        //队伍指代字符格式�?
        //XXX - XX - XX
        //第一段字符含义：
        //SPC：指定ID的俱乐部的队�?
        //SPR：指定名次的队伍
        //TSR：联赛前若干名队�?
        //BSR：联赛后若干名队�?
        //APS：前一阶段全体队伍中指定排名队�?
        //APT：前一阶段全体队伍中前若干名队�?
        //APB：前一阶段全体队伍中后若干名队�?
        //GPS：前一阶段指定组中指定排名的队�?
        //GPT：前一阶段指定组中前若干名队伍
        //GPB：前一阶段指定组中后若干名队伍
        //RAND：从指定类型中随机若干个队伍
        //第二段字符含义：
        //CN1,KR2,EU2,NA3,WC3指代对应赛区及联赛等�?
        //ALL全体
        //NO
        //在第一字段为指定组类型时该字段可为数字，代表组序号
        //第三段字符含义：
        //补充第一段的参数
        for (int i = 0; i < phase.teams.Length; i++)
        {
            string[] result = phase.teams[i].Split('-');
            AnalysisTeamString(teams, result, phaseIndex);
        }

        //初始阶段 判断预生成的队伍中是否有玩家队伍
        if(phaseIndex == 0)
        {
            int playerTeam = GameManager.Instance._game.GetPlayerTeam()._data.id;
            int replaceIndex = 0;
            int phaseID = Const.phase[0][phases[phaseIndex]._group.Count - 1];
            LuaManager.CfgCupPhase cfgPhase = PhaseConst(phaseID);

            if(null != cfgPhase.replaceTeams && ((cfgPhase.forceEntry == 0 && teams.Count < cfgPhase.teamCount - 1) || (cfgPhase.forceEntry == 1 && teams.Count < cfgPhase.teamCount)))
            {
                List<EMCupPhaseTeam> temp = new List<EMCupPhaseTeam>();
                AnalysisTeamString(temp, cfgPhase.replaceTeams[replaceIndex].Split('-'), phaseIndex);
                if (temp.Count > 0)
                {
                    if (temp[0]._teamId != playerTeam && null == teams.Find((t) => { return t._teamId == temp[0]._teamId; }))
                    {
                        teams.Add(new EMCupPhaseTeam(temp[0]._teamId, 0));
                    }
                    replaceIndex++;
                }
                else
                {
                    Utility.LogError("Fail to generate replace team : " + cfgPhase.replaceTeams[replaceIndex] + " for Cup " + cupID);
                }
            }

            for (int i = 0; i < teams.Count; i ++)
            {
                //有玩家队伍存在并且非强制参赛时 用替代队伍 代替其位置
                if(teams[i]._teamId == playerTeam && cfgPhase.forceEntry == 0)
                {
                    if (null != cfgPhase.replaceTeams)
                    {
                        if (replaceIndex < cfgPhase.replaceTeams.Length)
                        {
                            List<EMCupPhaseTeam> temp = new List<EMCupPhaseTeam>();
                            AnalysisTeamString(temp, cfgPhase.replaceTeams[replaceIndex].Split('-'), phaseIndex);
                            if (temp.Count > 0)
                            {
                                if (temp[0]._teamId != playerTeam && null == teams.Find((t)=> { return t._teamId == temp[0]._teamId; }))
                                {
                                    teams[i]._teamId = temp[0]._teamId;
                                }
                                replaceIndex++;
                            }
                            else
                            {
                                Utility.LogError("Fail to generate replace team : " + cfgPhase.replaceTeams[replaceIndex] + " for Cup " + cupID);
                            }
                        }
                        else
                        {
                            Utility.LogError("There is not enough replace team !!! Cup " + cupID);
                        }
                    }
                    else
                    {
                        if(!string.IsNullOrEmpty(cfgPhase.replace))
                        {
                            List<EMCupPhaseTeam> temp = new List<EMCupPhaseTeam>();
                            AnalysisTeamString(temp, cfgPhase.replace.Split('-'), phaseIndex);
                            if (temp.Count > 0)
                            {
                                teams[i]._teamId = temp[0]._teamId;
                            }
                            else
                            {
                                Utility.LogError("Fail to generate replace team : " + cfgPhase.replace + " for Cup " + cupID);
                            }
                        }
                    }
                }
            }
        }

        //检查并剔除重复的队伍
        for (int i = teams.Count - 1; i >=0; i--)
        {
            for (int j = i - 1; j >= 0; j--)
            {
                if(teams[i]._teamId == teams[j]._teamId)
                {
                    teams.RemoveAt(i);
                    break;
                }
            }
        }
    }

    //随机选队伍时要考虑队伍的重复�?
    private bool AddRandomTeam(List<EMCupPhaseTeam> teams, EMCupPhaseTeam t)
    {
        if (CheckTeamRepeated(t._teamId) || teams.Contains(t))
        {
            return false;
        }
        else
        {
            teams.Add(new EMCupPhaseTeam(t._teamId, 0));
            return true;
        }
    }

    private void AnalysisTeamString(List<EMCupPhaseTeam> teams, string[] result, int phaseIndex)
    {
        List<EMCupPhaseTeam> allPrePhaseTeams;
        switch (result[0])
        {
            case "SPC": //指定ID的俱乐部的队�?
                int spcID = int.Parse(result[2]);
                if (GameManager.Instance._game._club.ContainsKey(spcID))
                {
                    EMClub club = GameManager.Instance._game.GetClub(spcID);
                    if (null != club)
                    {
                        foreach (var clubTeam in club._data.teams)
                        {
                            if (GameManager.Instance._game.GetTeam(clubTeam)._data.game == game)
                            {
                                teams.Add(new EMCupPhaseTeam(clubTeam, 0));
                                continue;
                            }
                        }
                    }
                }
                break;
            case "SPR": //指定名次的队�?
                List<int> SPRTeams = GetSpecificTeams(result[1]);
                teams.Add(new EMCupPhaseTeam(SPRTeams[int.Parse(result[2]) - 1], 0));
                break;
            case "TSR": //联赛前若干名队伍
                List<int> TSRTeams = GetSpecificTeams(result[1]);
                List<EMCupPhaseTeam> TSRT = new List<EMCupPhaseTeam>();
                for (int j = 0; j < TSRTeams.Count; j++)
                {
                    TSRT.Add(new EMCupPhaseTeam(TSRTeams[j], 0));
                }
                teams.AddRange(TSRT.GetRange(0, int.Parse(result[2])));
                break;
            case "BSR": //联赛后若干名队伍
                List<int> BSRTeams = GetSpecificTeams(result[1]);
                List<EMCupPhaseTeam> BSRT = new List<EMCupPhaseTeam>();
                for (int j = 0; j < BSRTeams.Count; j++)
                {
                    BSRT.Add(new EMCupPhaseTeam(BSRTeams[j], 0));
                }
                int countBSR = int.Parse(result[2]);
                teams.AddRange(BSRT.GetRange(BSRT.Count - countBSR, countBSR));
                break;
            case "APS": //前一阶段全体队伍中指定排名队�?
                if (phaseIndex == 0)
                {
                    Utility.LogError(result[0] + " connot be used in phase 0 !!!");
                    return;
                }

                //if (null == allPrePhaseTeams)
                {
                    allPrePhaseTeams = new List<EMCupPhaseTeam>();
                    foreach (var group in phases[phaseIndex - 1]._group)
                    {
                        foreach (var t in group._team)
                        {
                            allPrePhaseTeams.Add(t);
                        }
                    }
                    allPrePhaseTeams.Sort((x, y) =>
                    {
                        if (y._score != x._score)
                            return y._score.CompareTo(x._score);
                        else
                        {
                            return y._kda.CompareTo(x._kda);
                        }
                    });
                }
                EMCupPhaseTeam tAPS = new EMCupPhaseTeam(allPrePhaseTeams[int.Parse(result[2]) - 1]._teamId, 0);
                teams.Add(tAPS);
                break;
            case "APT": //前一阶段全体队伍中前若干名队�?
                if (phaseIndex == 0)
                {
                    Utility.LogError(result[0] + " connot be used in phase 0 !!!");
                    return;
                }

                //if (null == allPrePhaseTeams)
                {
                    allPrePhaseTeams = new List<EMCupPhaseTeam>();
                    foreach (var group in phases[phaseIndex - 1]._group)
                    {
                        foreach (var t in group._team)
                        {
                            allPrePhaseTeams.Add(t);
                        }
                    }
                    allPrePhaseTeams.Sort((x, y) =>
                    {
                        if (y._score != x._score)
                            return y._score.CompareTo(x._score);
                        else
                        {
                            return y._kda.CompareTo(x._kda);
                        }
                    });
                }
                List<EMCupPhaseTeam> tsAPT = allPrePhaseTeams.GetRange(0, int.Parse(result[2]));
                for (int i = 0; i < tsAPT.Count; i++)
                {
                    teams.Add(new EMCupPhaseTeam(tsAPT[i]._teamId, 0));
                }
                break;
            case "APB": //前一阶段全体队伍中后若干名队�?
                if (phaseIndex == 0)
                {
                    Utility.LogError(result[0] + " connot be used in phase 0 !!!");
                    return;
                }

                //if (null == allPrePhaseTeams)
                {
                    allPrePhaseTeams = new List<EMCupPhaseTeam>();
                    foreach (var group in phases[phaseIndex - 1]._group)
                    {
                        foreach (var t in group._team)
                        {
                            allPrePhaseTeams.Add(t);
                        }
                    }
                    allPrePhaseTeams.Sort((x, y) =>
                    {
                        if (y._score != x._score)
                            return y._score.CompareTo(x._score);
                        else
                        {
                            return y._kda.CompareTo(x._kda);
                        }
                    });
                }
                int countAPB = int.Parse(result[2]);
                List<EMCupPhaseTeam> tsAPB = allPrePhaseTeams.GetRange(allPrePhaseTeams.Count - countAPB, countAPB);
                for (int i = 0; i < tsAPB.Count; i++)
                {
                    teams.Add(new EMCupPhaseTeam(tsAPB[i]._teamId, 0));
                }
                break;
            case "GPS": //前一阶段指定组中指定排名的队�?
                if (phaseIndex == 0)
                {
                    Utility.LogError(result[0] + " connot be used in phase 0 !!!");
                    return;
                }

                List<EMCupPhaseTeam> groupTeams = new List<EMCupPhaseTeam>();
                foreach (var t in phases[phaseIndex - 1]._group[int.Parse(result[1]) - 1]._team)
                {
                    groupTeams.Add(t);
                }
                groupTeams.Sort((x, y) =>
                {
                    if (y._score != x._score)
                        return y._score.CompareTo(x._score);
                    else
                    {
                        return y._kda.CompareTo(x._kda);
                    }
                });
                teams.Add(new EMCupPhaseTeam(groupTeams[int.Parse(result[2]) - 1]._teamId, 0));
                break;
            case "GPT": //前一阶段指定组中前若干名队伍
                if (phaseIndex == 0)
                {
                    Utility.LogError(result[0] + " connot be used in phase 0 !!!");
                    return;
                }
                List<EMCupPhaseTeam> groupTeamt = new List<EMCupPhaseTeam>();
                foreach (var t in phases[phaseIndex - 1]._group[int.Parse(result[1]) - 1]._team)
                {
                    groupTeamt.Add(t);
                }
                groupTeamt.Sort((x, y) =>
                {
                    if (y._score != x._score)
                        return y._score.CompareTo(x._score);
                    else
                    {
                        return y._kda.CompareTo(x._kda);
                    }
                });
                List<EMCupPhaseTeam> tsGPT = groupTeamt.GetRange(0, int.Parse(result[2]));
                for (int i = 0; i < tsGPT.Count; i++)
                {
                    teams.Add(new EMCupPhaseTeam(tsGPT[i]._teamId, 0));
                }
                break;
            case "GPB": //前一阶段指定组中后若干名队伍
                if (phaseIndex == 0)
                {
                    Utility.LogError(result[0] + " connot be used in phase 0 !!!");
                    return;
                }
                List<EMCupPhaseTeam> groupTeamb = new List<EMCupPhaseTeam>();
                foreach (var t in phases[phaseIndex - 1]._group[int.Parse(result[1]) - 1]._team)
                {
                    groupTeamb.Add(t);
                }
                groupTeamb.Sort((x, y) =>
                {
                    if (y._score != x._score)
                        return y._score.CompareTo(x._score);
                    else
                    {
                        return y._kda.CompareTo(x._kda);
                    }
                });
                int countGPB = int.Parse(result[2]);
                List<EMCupPhaseTeam> tsGPB = groupTeamb.GetRange(groupTeamb.Count - countGPB, countGPB);
                for (int i = 0; i < tsGPB.Count; i++)
                {
                    teams.Add(new EMCupPhaseTeam(tsGPB[i]._teamId, 0));
                }
                break;
            case "RAND": //从指定类型中随机若干个队�?
                List<EMCupPhaseTeam> RANDT = new List<EMCupPhaseTeam>();
                int groupID = 0;
                if (int.TryParse(result[1], out groupID))
                {
                    if (phaseIndex == 0)
                    {
                        Utility.LogError(result[0] + " GROUP connot be used in phase 0 !!!");
                        return;
                    }

                    RANDT.AddRange(phases[phaseIndex - 1]._group[groupID]._team);
                }
                else
                {
                    List<int> RANDTeams = GetSpecificTeams(result[1]);
                    if (RANDTeams.Count == 0) RANDTeams = GetSpecificTeams("AL" + result[1].Substring(2));
                    for (int j = 0; j < RANDTeams.Count; j++)
                    {
                        RANDT.Add(new EMCupPhaseTeam(RANDTeams[j], 0));
                    }
                }

                int count = int.Parse(result[2]);
                for (int j = 0; j < count; j++)
                {
                    //if (RANDT.Count > 1)
                    {
                        EMCupPhaseTeam randTeam = RANDT[Utility.Random(GameManager.Instance._random, 0, RANDT.Count)];
                        if (randTeam._teamId == GameManager.Instance._game.GetPlayerTeam()._data.id || !AddRandomTeam(teams, randTeam))
                            j--;
                        RANDT.Remove(randTeam);
                    }
                }

                break;
        }
    }

    private bool CheckTeamRepeated(int team)
    {
        foreach (var g in phases[0]._group)
        {
            foreach (var t in g._team)
            {
                if (t._teamId == team)
                    return true;
            }
        }

        return false;
    }

    private List<int> GetSpecificTeams(string param)
    {
        List<int> result = new List<int>();

        string p1 = param.Substring(0, 2);
        string p2 = "";
        if (param.Length > 2) p2 = param.Substring(2, param.Length - 2);

        if(string.IsNullOrEmpty(p1) || p1.Equals("NO"))
        {
            
        }
        else if(p1.Equals("AL"))
        {
            foreach (var t in GameManager.Instance._game._team)
            {
                if(t.Value._data.game == game)
                    result.Add(t.Key);
            }
        }
        else
        {
            //if(p1.Equals("CN"))
            {
                if(string.IsNullOrEmpty(p2))
                {
                    foreach (var c in GameManager.Instance._game._competition)
                    {
                        if(c.Value.Const.division.ToString().Contains(p1))
                        {
                            result.AddRange(c.Value.GetCurrentSeason()._teams);
                        }
                    }
                }
                else
                {
                    int level = int.Parse(p2);
                    foreach (var c in GameManager.Instance._game._competition)
                    {
                        if (c.Value.Const.level == level && c.Value.Const.division.ToString().Substring(0, 2).Equals(p1))
                        {
                            List<EMSeason.RankData> rank = c.Value.GetCurrentSeason()._rankData;
                            for (int i = 0; i < rank.Count; i++)
                            {
                                result.Add(rank[i].teamId);
                            }
                        }
                    }
                }
            }
        }

        return result;
    }

    private List<EMCupPhaseTeam> ListRandom(List<EMCupPhaseTeam> myList)
    {
        List<EMCupPhaseTeam> newList = Utility.Clone(myList);
        System.Random ran = GameManager.Instance._random;
        int index = 0;
        EMCupPhaseTeam temp;
        for (int i = 0; i < newList.Count; i++)
        {
            index = ran.Next(0, newList.Count - 1);
            if (index != i)
            {
                temp = newList[i];
                newList[i] = newList[index];
                newList[index] = temp;
            }
        }
        return newList;
    }

    private EMMatch CreateMatch(int team1, int team2, CompetitionPhase phase, int group, int round, EMCupCompetitionType matchType, EMCupCompetitionSystem matchSystem, int startDay, int cupParam)
    {

        //一场比赛数据，FPS AM8:00  AM11�???00
        int hour = 0;
        if (game == EMGameType.FPS)
            hour = 8;
        else if (game == EMGameType.MOBA)
            hour = 11;

        EMMatch match = new EMMatch();
        match._team1IdIndex = team1;
        match._team2IdIndex = team2;
        //match._seasonId = this.EMSeasonId;
        match._date = new DateTime(GameManager.Instance._game.CurrentDate.Year, 1, 1);
        match._date = match._date.AddDays(startDay - 1);// + round);
        match._date = match._date.AddHours(hour);
        match._phase = phase;
        match._group = group;
        match._round = round;

        match._cupID = cupID;
        match._isCup = true;
        match._cupGameType = game;
        match._cupType = matchType;
        match._gameSystem = matchSystem;
        match._cupParam = cupParam;

        AddMatch(startDay, match);
        match._matchId = startDay * 1000 + matches[startDay].Count;

        return match;
    }

    private EMMatch CreateMatchSpecial(int match1, int team1, int match2, int team2, CompetitionPhase phase, int group, int round, EMCupCompetitionType matchType, EMCupCompetitionSystem matchSystem, int startDay, int cupParam)
    {

        //一场比赛数据，FPS AM8:00  AM11�???00
        int hour = 0;
        if (game == EMGameType.FPS)
            hour = 8;
        else if (game == EMGameType.MOBA)
            hour = 11;

        EMMatch match = new EMMatch();
        match._team1CupIndex = new List<int> { match1, team1 };
        match._team2CupIndex = new List<int> { match2, team2 };
        //match._seasonId = this.EMSeasonId;
        match._date = new DateTime(GameManager.Instance._game.CurrentDate.Year, 1, 1);
        match._date = match._date.AddDays(startDay - 1);// + round);
        match._date = match._date.AddHours(hour);
        match._phase = phase;
        match._group = group;
        match._round = round;

        match._cupID = cupID;
        match._isCup = true;
        match._cupGameType = game;
        match._cupType = matchType;
        match._gameSystem = matchSystem;
        match._cupParam = cupParam;

        AddMatch(startDay, match);
        match._matchId = startDay * 1000 + matches[startDay].Count;

        return match;
    }

    private void AddMatch(int day, EMMatch match)
    {
        List<EMMatch> value;
        if(matches.TryGetValue(day, out value))
        {
            value.Add(match);
        }
        else
        {
            matches.Add(day, new List<EMMatch>());
            matches[day].Add(match);
        }
    }

    private void GenerateCfgCup()
    {
        cfgCupData = Utility.Clone(LuaManager.Instance.GetCup(cupID));
    }

    private void GenerateCfgCupPhase()
    {
        cfgCupPhaseData = new Dictionary<int, LuaManager.CfgCupPhase>();
        foreach (var g in cfgCupData.phase)
        {
            foreach (var p in g)
            {
                cfgCupPhaseData.Add(p, Utility.Clone(LuaManager.Instance.GetCupPhase(p)));
            }
        }
    }

    public void GenerateCfgData()
    {
        GenerateCfgCup();
        GenerateCfgCupPhase();
    }

    public void AddTeam(int team, int phase, int group)
    {
        phases[phase]._group[group]._team.Add(new EMCupPhaseTeam(team, 0));
    }

    public int GetMatchTeam(List<int> param)
    {
        foreach (var p in phases)
        {
            foreach (var g in p._group)
            {
                foreach (var matches in g._match)
                {
                    foreach (var m in matches)
                    {
                        if(m._matchId == param[0] && m.IsEnd)
                        {
                            if(m.Result.scroe[0] > m.Result.scroe[1])
                            {
                                if (param[1] == 0) return m.Team1Id;
                                else return m.Team2Id;
                            }
                            else
                            {
                                if (param[1] == 0) return m.Team2Id;
                                else return m.Team1Id;
                            }
                        }
                    }
                }
            }
        }

        return 0;
    }

    public List<EMMatch> GetTodayMatches(DateTime today)
    {
        if(matches.ContainsKey(today.DayOfYear))
        {
            return matches[today.DayOfYear];
        }

        return new List<EMMatch>();
    }

    public EMMatch GetMatchByID(int id)
    {
        foreach (var m in matches)
        {
            foreach (var item in m.Value)
            {
                if (item._matchId == id)
                    return item;
            }
        }

        return null;
    }

    public bool PhaseFinished(int phaseIndex)
    {
        if (phaseIndex >= phases.Count)
            return false;

        foreach (var group in phases[phaseIndex]._group)
        {
            foreach (var item in group._match)
            {
                foreach (var m in item)
                {
                    if (!m.IsEnd)
                        return false;
                }
            }
        }

        return true;
    }

    public int GetPhaseIndex(DateTime time, out bool createNextPhase)
    {
        int now = time.DayOfYear;
        createNextPhase = false;

        LuaManager.CfgCup cfgCup = Const; 
        int date = cfgCup.date + 1;

        for (int i = 0; i < cfgCup.phase.Count; i++)
        {
            int max = 0;
            for (int j = 0; j < cfgCup.phase[i].Length; j++)
            {
                LuaManager.CfgCupPhase cfgPhase = PhaseConst(cfgCup.phase[i][j]);
                if (cfgPhase.roundDay[cfgPhase.roundDay.Length - 1] > max)
                    max = cfgPhase.roundDay[cfgPhase.roundDay.Length - 1];
            }

            date = date + max;
            if(now <= date)
            {
                if(now == date) //阶段最后一�? 
                {
                    if(cfgCup.phase.Count > i + 1) //仍有后续阶段
                    {
                        createNextPhase = true;
                    }
                }
                return i;
            }
            date++;
        }

        return -1;
    }

    public int GetMyCupRank()
    {
        int myTeamID = GameManager.Instance._game.GetPlayerTeam()._data.id;
        for (int i = 0; i < GetCupTeamRanks().Count; i++)
        {
            if (GetCupTeamRanks()[i] == myTeamID)
                return i + 1;
        }

        //未进入最后一轮
        int rank = int.MaxValue;
        int round = phases.Count - 2;
        while (round >= 0)
        {
            List<int> teams = new List<int>();
            foreach (var group in phases[round]._group)
            {
                foreach (var t in group._team)
                {
                    teams.Add(t._teamId);
                }
            }
            if (teams.Contains(myTeamID))
            {
                rank = teams.Count;
                break;
            }
            round--;
        }
        return rank;
    }

    public List<int> GetCupTeamRanks()
    {
        List<EMCupPhaseTeam> finalPhaseTeams = new List<EMCupPhaseTeam>();

        if (phases == null || phases.Count == 0)
        {
            Utility.LogError("phases worry.");
        }

        for (int i = 0; i<phases[phases.Count - 1]._group.Count; i++)
        {
            finalPhaseTeams.AddRange(phases[phases.Count - 1]._group[i]._team);
        }
        finalPhaseTeams.Sort((x, y) =>
        {
            if (y._score != x._score)
                return y._score.CompareTo(x._score);
            else
            {
                return y._kda.CompareTo(x._kda);
            }
        });
        List<int> teamsID = new List<int>();
        for (int i = 0; i < finalPhaseTeams.Count; i++)
        {
            teamsID.Add(finalPhaseTeams[i]._teamId);
        }

        int round = phases.Count - 2;
        while (round >= 0)
        {
            foreach (var group in phases[round]._group)
            {
                foreach (var t in group._team)
                {
                    if(!teamsID.Contains(t._teamId))
                        teamsID.Add(t._teamId);
                }
            }
            round--;
        }

        return teamsID;
    }

    public void CupFinish(DateTime date)
    {
        if(!finished && date.DayOfYear == day + time)
        {
            foreach (var m in matches[day + time])
            {
                if (!m.IsEnd)
                    return;
            }

            finished = true;

            LuaManager.CfgCup cfgCup = Const;

            //世界级杯赛结束时重置AI战队选手士气
            if(cfgCup.type == EMCupType.WORLD)
            {
                foreach (var group in phases[0]._group)
                {
                    foreach (var team in group._team)
                    {
                        EMTeam t = GameManager.Instance._game.GetTeam(team._teamId);
                        if(!t.IsPlayerTeam())
                        {
                            for (int i = 0; i < 5; i++)
                            {
                                if(i < t._data.members.Count)
                                {
                                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(t._data.members[i]);
                                    if (null != member)
                                        member.ResetMorale();
                                }
                            }
                        }
                    }
                }
            }

            //计算排名
            int rank = int.MaxValue;
            List<EMCupPhaseTeam> finalPhaseTeams = new List<EMCupPhaseTeam>();
            for (int i = 0; i < phases[phases.Count - 1]._group.Count; i++)
            {
                finalPhaseTeams.AddRange(phases[phases.Count - 1]._group[i]._team);
            }

            finalPhaseTeams.Sort((x, y) =>
            {
                if (y._score != x._score)
                    return y._score.CompareTo(x._score);
                else
                {
                    return y._kda.CompareTo(x._kda);
                }
            });

            lastFinalPhaseRank = new List<int>();
            for (int i = 0; i < finalPhaseTeams.Count; i++)
            {
                lastFinalPhaseRank.Add(finalPhaseTeams[i]._teamId);
            }

            if (!playerJoin)
            {
                return;
            }

            int playerTeam = GameManager.Instance._game.GetPlayerTeam()._data.id;
            if (null != finalPhaseTeams.Find((t)=> { return t._teamId == playerTeam; }))
            {
                for (int i = 0; i < finalPhaseTeams.Count; i++)
                {
                    if(finalPhaseTeams[i]._teamId == playerTeam)
                    {
                        rank = i + 1;
                        break;
                    }
                }
            }
            else
            {
                //未进入最后一轮
                int round = phases.Count - 2;
                while (round >= 0)
                {
                    List<int> teams = new List<int>();
                    foreach (var group in phases[round]._group)
                    {
                        foreach (var t in group._team)
                        {
                            teams.Add(t._teamId);
                        }
                    }
                    if (teams.Contains(playerTeam))
                    {
                        rank = teams.Count;
                        break;
                    }
                    round--;
                }
            }

            if(rank == 4)
            {
                if(PhaseConst(cfgCup.phase[cfgCup.phase.Count - 1][0]).type == EMCupCompetitionType.KnockOut) //淘汰赛记录的不是第三名而是四强
                {
                    rank = 3;
                }
            }

            //记录杯赛历史
            if (history._data == null)
                history._data = new List<EMCupHistoryDetail>();
            history._data.Add(new EMCupHistoryDetail(date, rank));

            //TODO 结算联赛奖励 邮件？？�?

            //杯赛积分
            //GameManager.Instance._game._finance.CupPoints += LuaManager.Instance.GetCupScore(cfgCup.type, rank);

            //结算赞助积分
            GameManager.Instance._game.AddCupSponsorScore(LuaManager.Instance.GetCupSponsorScore(cfgCup.type, rank));

            //结算杯赛赞助
            GameManager.Instance._game._sponsorManager.ReduceSponsorTime(this, rank);

            if(this.Const.id == 38 && rank==1)
            {
                GameManager.Instance._achivementManager_Wegame.MakeAchievement(EMAchivementManager_Wegame.StatType.moba_world_champion.ToString());
                GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement001");
                GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement009");

                UIManager.Instance.Command(UIOperation.Show, UIModelName.Final, UIManager.CanvasType.top);
            }
            else if (this.Const.id == 1038 && rank == 1)
            {
                GameManager.Instance._achivementManager_Wegame.MakeAchievement(EMAchivementManager_Wegame.StatType.fps_world_champion.ToString());
                GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement001");
                GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement009");

                UIManager.Instance.Command(UIOperation.Show, UIModelName.Final, UIManager.CanvasType.top);
            }
            else if(this.Const.id == 37 && rank == 1)
            {
                GameManager.Instance._achivementManager_Wegame.MakeAchievement(EMAchivementManager_Wegame.StatType.moba_mid_season_champion.ToString());
                GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement001");
            }
            else if (this.Const.id == 1037 && rank == 1)
            {
                GameManager.Instance._achivementManager_Wegame.MakeAchievement(EMAchivementManager_Wegame.StatType.fps_mid_season_champion.ToString());
                GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement001");
            }



            //结算选手有关杯赛数据
            foreach (var m in GameManager.Instance._game.GetPlayerTeam()._data.members)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
                if(null != member)
                {
                    ///突破数据
                    //在接下来的比赛中,获得{0:S}级杯赛{1:S}前{2:S}名
                    if (member.upgradeData.claim == EMTeamMemberClaimID.ToGetCupRank || member.upgradeData.claim == EMTeamMemberClaimID.ToGetCupRankTimes)
                    {
                        int level = Convert.ToInt32(member.upgradeData.claimRequest[0]);
                        int cupid = Convert.ToInt32(member.upgradeData.claimRequest[1]);
                        int tragetRank = Convert.ToInt32(member.upgradeData.claimRequest[2]);

                        if (cupid == 0 && (int)Const.type >= level && rank <= tragetRank)
                        {
                            if(member.upgradeData.claimParam.Count == 0)
                                member.upgradeData.claimParam.Add(0);
                            member.upgradeData.claimParam[0] += 1;
                        }
                        else if (cupid == cupID)
                        {
                            if (rank <= tragetRank)
                            {
                                if (member.upgradeData.claimParam.Count == 0)
                                    member.upgradeData.claimParam.Add(0);
                                member.upgradeData.claimParam[0] += 1;
                            }
                        }
                    }
            
                }
            }
        }
    }

    public List<int> GetCupFinalBestFive()
    {
        List<EMCupPhaseTeam> finalPhaseTeams = new List<EMCupPhaseTeam>();

        if(phases==null || phases.Count==0)
        {
            Utility.LogError("phases worry.");
        }

        for (int i = 0; i < phases[phases.Count - 1]._group.Count; i++)
        {
            finalPhaseTeams.AddRange(phases[phases.Count - 1]._group[i]._team);
        }
        finalPhaseTeams.Sort((x, y) =>
        {
            if (y._score != x._score)
                return y._score.CompareTo(x._score);
            else
            {
                return y._kda.CompareTo(x._kda);
            }
        });

        if (finalPhaseTeams.Count<2)
        {
            Utility.LogError("finalPhaseTeams less than 2.");
        }

        EMTeam team1 = GameManager.Instance._game.GetTeam(finalPhaseTeams[0]._teamId);
        EMTeam team2 = GameManager.Instance._game.GetTeam(finalPhaseTeams[1]._teamId);

        List<int> result = new List<int>();
        System.Random random = new System.Random(seed);
        for (int i = 0; i < 5; i++)
        {
            List<int> best = new List<int>();
            if(team1._data.members.Count > i)
                best.Add(team1._data.members[i]);
            if (team2._data.members.Count > i)
                best.Add(team2._data.members[i]);
            result.Add(best[Utility.Random(random, 0, best.Count)]);
        }
        return result;
    }

    public List<int> GetFinalPhaseTeams()
    {
        List<EMCupPhaseTeam> finalPhaseTeams = new List<EMCupPhaseTeam>();

        if(phases==null || phases.Count==0)
        {
            Utility.LogError(this.cfgCupData.name + "phases.Count==0 or null");
        }

        for (int i = 0; i < phases[phases.Count - 1]._group.Count; i++)
        {
            finalPhaseTeams.AddRange(phases[phases.Count - 1]._group[i]._team);
        }
        finalPhaseTeams.Sort((x, y) =>
        {
            if (y._score != x._score)
                return y._score.CompareTo(x._score);
            else
            {
                return y._kda.CompareTo(x._kda);
            }
        });

        List<int> rank = new List<int>();
        for (int i = 0; i < 3; i++)
        {
            rank.Add(finalPhaseTeams[i]._teamId);
        }
        return rank;
    }

    public List<int> GetMatchRoundIndex(EMMatch match)
    {
        List<int> result = new List<int>();
        for (int phase = 0; phase < phases.Count; phase++)
        {
            for (int group = 0; group < phases[phase]._group.Count; group++)
            {
                for (int round = 0; round < phases[phase]._group[group]._match.Count; round++)
                {
                    foreach (var m in phases[phase]._group[group]._match[round])
                    {
                        if(m._matchId == match._matchId)
                        {
                            result = new List<int>() { phase, group, round };
                            break;
                        }
                    }
                }
            }
        }
        return result;
    }

    public string GetMatchRoundIndexStr(EMMatch match)
    {
        string result = "";

        for (int phase = 0; phase < phases.Count; phase++)
        {
            for (int group = 0; group < phases[phase]._group.Count; group++)
            {
                for (int round = 0; round < phases[phase]._group[group]._match.Count; round++)
                {
                    foreach (var m in phases[phase]._group[group]._match[round])
                    {
                        if (m._matchId == match._matchId)
                        {
                            LuaManager.CfgCup cfgCup = Const;
                            LuaManager.CfgCupPhase cfgCupPhase = PhaseConst(cfgCup.phase[phase][group]);
                            result += Language.Instance.GetText(cfgCup.phaseName[phase]);
                            if(phases[phase]._group.Count > 1)
                            {
                                if (string.IsNullOrEmpty(cfgCupPhase.groupName))
                                    result += "\t" + Language.Instance.GetText("STRINGS.UI.CHAMPION.GROUP" + group);
                                else
                                    result += "\t" + Language.Instance.GetText(cfgCupPhase.groupName);
                            }
                            switch(cfgCupPhase.type)
                            {
                                case EMCupCompetitionType.RoundRobin:
                                case EMCupCompetitionType.RoundRobinBO2:
                                    result += "\t" + string.Format(Language.Instance.GetText("STRINGS.UI.SPONSOR.CUPROUND"), (round + 1).ToString());
                                    break;
                                case EMCupCompetitionType.KnockOut:
                                    result += "\t" + string.Format(Language.Instance.GetText("STRINGS.UI.CHAMPION.ROUND1_" + phases[phase]._group[group]._team.Count / (round + 1)));
                                    break;
                                case EMCupCompetitionType.DET:
                                case EMCupCompetitionType.TIDET:
                                    bool isWinner = false;
                                    for (int win = 0; win < phases[phase]._group[group]._commonMatch.Count; win++)
                                    {
                                        foreach (var mm in phases[phase]._group[group]._commonMatch[win])
                                        {
                                            if(match._matchId == mm._matchId)
                                            {
                                                if(cfgCupPhase.type == EMCupCompetitionType.DET)
                                                    result += "\t" + string.Format(Language.Instance.GetText("STRINGS.UI.CHAMPION.ROUND1_" + phases[phase]._group[group]._team.Count / (round + 1)));
                                                else
                                                    result += "\t" + string.Format(Language.Instance.GetText("STRINGS.UI.CHAMPION.ROUND1_" + phases[phase]._group[group]._team.Count / 2 / (round + 1)));
                                                isWinner = true;
                                                break;
                                            }
                                        }
                                    }
                                    if(!isWinner)
                                    {
                                        for (int loser = 0; loser < phases[phase]._group[group]._loserMatch.Count; loser++)
                                        {
                                            foreach (var mm in phases[phase]._group[group]._loserMatch[loser])
                                            {
                                                if (match._matchId == mm._matchId)
                                                {
                                                    result += "\t" + string.Format(Language.Instance.GetText("STRINGS.CHAMPION.CUPLOSER" + (round + 1)));
                                                    isWinner = true;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                    break;
                            }
                            return result;
                        }
                    }
                }
            }
        }

        return result;
    }

    public float GetTeamPhaseKDA(int phase, int group, int teamID)
    {
        float result = 0;

        foreach (var matches in phases[phase]._group[group]._match)
        {
            foreach (var match in matches)
            {
                if(null != match.Result && match.Team1Id == teamID)
                {
                    result += match.Result.team1.Sum((x) => (x.rating));
                }
            }
        }

        return result;
    }

    public static EMCup GetCup(int cupID)
    {
        if (null != GameManager.Instance._game._cup)
        {
            foreach (var c in GameManager.Instance._game._cup)
            {
                if (c.cupID == cupID)
                    return c;
            }
        }

        return null;
    }

    public static List<EMCup> GenerateCup(EMGameType game)
    {
        List<EMCup> cups = new List<EMCup>();

        if (!GameManager.Instance._simCup)
            return cups;

        foreach (var c in LuaManager.Instance._cfgCup)
        {
            if(c.phase.Count <= 0)
            {
                Utility.LogError(c.id + " cup doesn't have any phase !!! (GenerateCup)");
                continue;
            }

            if (c.game == game)
            {
                int now = c.date + 1;
                int end = c.date + c.phase.Count - 1;
                List<int> days = new List<int>();
                for (int i = 0; i < c.phase.Count; i++)
                {
                    if (i != 0)
                    {
                        now++;
                    }
                    if(c.phase[i].Length == 1)
                    {
                        LuaManager.CfgCupPhase p = LuaManager.Instance.GetCupPhase(c.phase[i][0]);
                        end += p.roundDay[p.roundDay.Length - 1];
                        int first = now;
                        for (int j = 0; j < p.roundDay.Length; j++)
                        {
                            if(j == 0)
                            {
                                now += first + p.roundDay[j] - now;
                                days.Add(now);
                            }
                            else
                            {
                                if(p.roundDay[j] > p.roundDay[j - 1])
                                {
                                    now += first + p.roundDay[j] - now;
                                    days.Add(now);
                                }
                            }
                        }
                    }
                    else
                    {
                        int t = 0;
                        int first = now;
                        for (int j = 0; j < c.phase[i].Length; j++)
                        {
                            LuaManager.CfgCupPhase p = LuaManager.Instance.GetCupPhase(c.phase[i][j]);
                            if (p.roundDay[p.roundDay.Length - 1] > t)
                                t = p.roundDay[p.roundDay.Length - 1];

                            for (int k = 0; k < p.roundDay.Length; k++)
                            {
                                if (k == 0)
                                {
                                    now += first + p.roundDay[k] - now;
                                    if (!days.Contains(now))
                                        days.Add(now);
                                }
                                else
                                {
                                    if (p.roundDay[k] > p.roundDay[k - 1])
                                    {
                                        now += first + p.roundDay[k] - now;
                                        if (!days.Contains(now))
                                            days.Add(now);
                                    }
                                }
                            }
                        }
                        end += t;
                    }
                }
                EMCup cup = new EMCup(c.date + 1, end + 1, c.id, c.game);
                cups.Add(cup);
                for (int i = 0; i < days.Count; i++)
                {
                    cup.matchDays.Add(days[i]);
                }
            }
        }

        return cups;
    }
}