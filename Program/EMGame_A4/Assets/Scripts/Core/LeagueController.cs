using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;

[Serializable]
public class LeagueController
{
    public void Continue(DLeague league,DateTime currentDate)
    {
        DSeasonLeague season = GetSeason(league,currentDate);
        if(season == null)
        {
            season = NewSeason(league, currentDate);
        }

        //0.明天是否有我的比赛，有的话发送比赛预告
        List<DMatch> tomorrowMatches = GetTodayMatches(season,currentDate.AddDays(1));
        for (int i = 0; i < tomorrowMatches.Count; i++)
        {
            PerMatch(tomorrowMatches[i],currentDate);
        }

        //1.模拟今天的比赛
        List<DMatch> todayMatches = GetTodayMatches(season, currentDate);
        for (int i = 0; i < todayMatches.Count; i++)
        {
            if (!IsPlayerMatch(todayMatches[i]))
                SimMatch(todayMatches[i]);
        }
    }

    DSeasonLeague NewSeason(DLeague cp, DateTime date)
    {
        CfgCompetition Const = GetCompetitionCfg(cp.competitionId);

        int startDayIndex = GetSeasonStartIndex(cp.competitionId,date);

        DSeasonLeague season = new DSeasonLeague(Const.id, date.Year, startDayIndex);

        if (cp.season.Count == 0)
        {
            //从配置表载入初始队伍
            for (int i = 0; i < Const.teamCount; i++)
            {
                SignUp(season, Const.teams[i]);
            }
        }
        else
        {
            DSeasonLeague lastSeason = cp.season[cp.season.Count-1];

            //晋级队伍的改变
            if (lastSeason.promotionToHigherLevelTeams != null)
            {
                for (int pi = 0; pi < lastSeason.promotionToHigherLevelTeams.Count; pi++)
                {
                    int toHighTeamId = lastSeason.promotionToHigherLevelTeams[pi];//升级上去
                    int toThisTeamId = lastSeason.relegationToThisLevelTeams[pi];//降级下来

                    for (int ti = 0; ti < lastSeason.teams.Count; ti++)
                    {
                        if (lastSeason.teams[ti] == toHighTeamId)
                        {
                            lastSeason.teams[ti] = toThisTeamId;
                            continue;
                        }
                    }
                }
            }


            //降级队伍的改变
            if (lastSeason.relegationToLowerLevelTeams != null)
            {
                for (int pi = 0; pi < lastSeason.relegationToLowerLevelTeams.Count; pi++)
                {
                    int toLowerTeamId = lastSeason.relegationToLowerLevelTeams[pi];//降级下去
                    int toThisTeamId = lastSeason.promotionToThisLevelTeams[pi];//晋级上来

                    for (int ti = 0; ti < lastSeason.teams.Count; ti++)
                    {
                        if (lastSeason.teams[ti] == toLowerTeamId)
                        {
                            lastSeason.teams[ti] = toThisTeamId;
                            continue;
                        }
                    }
                }
            }

            for (int i = 0; i < Const.teamCount; i++)
            {
                SignUp(season, lastSeason.teams[i]);
            }
        }

        BuildRegularSchedule(season);

        cp.season.Add( season);

        return season;
    }

    void SimMatch(DMatch match)
    {

    }

    void PerMatch(DMatch match, DateTime currentDate)
    {

    }

    void SignUp(DSeasonLeague season, int teamId)
    {
        CfgCompetition Const = GetCompetitionCfg(season.competitionId);

        if (season.teams.Count < Const.teamCount)
        {
            season.teams.Add(teamId);
        }
        else
        {
            Debug.LogError("赛事已完成报名.");
            season.teams[season.teams.Count - 1] = teamId;
        }

        //队伍统计
        DSeasonLeague.RankData data = null;
        foreach (var r in season.rankData)
        {
            if (r.teamId == teamId)
            {
                data = r;
                break;
            }
        }

        if (data == null)
            data = new DSeasonLeague.RankData(teamId);

        season.rankData.Add(data);

        //队员数据统计

        EMTeam team = GameManager.Instance._game.GetTeam(teamId);
        List<EMTeamMember> ms = team.GetAllTeamMember();

        foreach (var p in ms)
        {
            TeamMemberStatsData statData = null;
            foreach (var s in season.teamMemberStatsData)
            {
                if (s.Key == p._data.id)
                {
                    statData = s.Value;
                    break;
                }
            }

            if (!season.teamMemberStatsData.ContainsKey(p._data.id))
            {
                if (statData == null)
                    statData = new TeamMemberStatsData(p._data.id);

                season.teamMemberStatsData.Add(p._data.id, statData);
            }
        }
    }

    bool IsPlayerMatch(DMatch match)
    {
        if(GameManager.Instance._game.IsPlayerTeam(match.teamId[0]) || GameManager.Instance._game.IsPlayerTeam(match.teamId[1]))
            return true;
        return false;
    }

    int GetSeasonId(DSeasonLeague season)
    {
        return season.startYear * 1000000 + season.startDayIndex * 1000 + season.competitionId;
    }

    int GetSeasonId(int competitionId, int year, int startDayIndex)
    {
        return year * 1000000 + startDayIndex * 1000 + competitionId;
    }

    public int GetSeasonStartIndex(int competitionId, DateTime date)
    {
        int startDayIndex = 0;
        CfgCompetition Const = GetCompetitionCfg(competitionId);
        for (int i = 0; i < Const.startDay.Length; i++)
        {
            if (date.DayOfYear >= Const.startDay[i])
                startDayIndex = i;
        }

        return startDayIndex;
    }

    public CfgCompetition GetCompetitionCfg(int id)
    {
        return LuaManager.Instance._cfgEMSeason[id];
    }

    DSeasonLeague GetSeason(DLeague cp,DateTime date)
    {
        DateTime currentDate = GameManager.Instance._game.CurrentDate;

        int startDayIndex = GetSeasonStartIndex(cp.competitionId,date);
 
        int id = GetSeasonId(cp.competitionId, date.Year, startDayIndex);

        foreach(var s in cp.season)
        {
            int sid = GetSeasonId(s);

            if (sid == id)
                return s;
        }

        return null;
    }

    List<DMatch>  GetTodayMatches(DSeasonLeague season,DateTime date)
    {
        List<DMatch> matches = new List<DMatch>();
        if (season.regularSchedule.ContainsKey(date.DayOfYear))
        {
            foreach(var m in season.regularSchedule[date.DayOfYear])
            {
                matches.Add(m);
            }
        }
        return matches;
    }


    #region 赛程生成

    //常规赛赛程
    public void BuildRegularSchedule(DSeasonLeague season)
    {
        Dictionary<int, List<DMatchRegular>> schdule = new Dictionary<int, List<DMatchRegular>>();
        CfgCompetition cpCfg = GetCompetitionCfg(season.competitionId);

        int loopTimes = cpCfg.regularLoops;
        int matchType = cpCfg.regularMatchType;
        int[] roundGapDay = cpCfg.regularRoundDay;

        //---all rounds matchs one loop 单组单次循环赛
        /*1号队不动，每一轮，逆时针转动，让各队从1号头上依次跳过，每移位一次得出的对阵就是本轮对阵。
        无论有多少个队结果都是符合要求的
        具体实现时用一个数组来处理就好了*/

        DateTime startDay = new DateTime(season.startYear,1,1).AddDays(cpCfg.startDay[season.startDayIndex]-1);

        //循环次数  一轮比赛都安排在同一天，方便控制赛事的间隔，
        for (int loopIndex = 0; loopIndex < loopTimes; loopIndex++)
        {
            //轮数 teamsIndexs.Count - 1
            for (int i = 0; i < season.teams.Count - 1; i++)
            {
                //间隔天数 第l循环,第i轮
                int roundIndex = loopIndex * (season.teams.Count - 1) + i;

                int gapRoundDay = roundGapDay[roundGapDay.Length - 1];
                if (roundIndex < roundGapDay.Length)
                    gapRoundDay = roundGapDay[roundIndex];

                startDay = startDay.AddDays(gapRoundDay);

                for (int j = 0; j < season.teams.Count / 2; j++)
                {
                    int team1 = season.teams[j];
                    int team2 = season.teams[season.teams.Count - j - 1];

                    DMatchRegular match = CreateRegularMatch(season.competitionId, startDay, team1, team2, roundIndex, matchType);

                    if (schdule.ContainsKey(startDay.DayOfYear))
                        schdule[startDay.DayOfYear].Add(match);
                    else
                    {
                        List<DMatchRegular> matches = new List<DMatchRegular>();
                        matches.Add(match);
                        schdule.Add(startDay.DayOfYear, matches);
                    }
                }

                season.teams.Insert(1, season.teams[season.teams.Count - 1]);
                season.teams.RemoveAt(season.teams.Count - 1);
            }
        }

        season.regularSchedule = schdule;
    }

    private DMatchRegular CreateRegularMatch(int competitionId, DateTime date, int team1Id, int team2Id, int round, int matchType)
    {
        CfgCompetition cpCfg = GetCompetitionCfg(competitionId);

        //FPS AM8:00  MOBA AM11：00
        int hour = 8;
        if (cpCfg.game == EMGameType.MOBA)
            hour = 11;

        DMatchRegular match = new DMatchRegular();
        match.competitionId = competitionId;
        match.date = date.AddHours(hour);
        match.teamId = new int[2] { team1Id, team2Id };
        match.round = round;
        match.matchType = matchType;
        return match;

    }

    #endregion
}
