using System;
using System.Collections.Generic;

public enum TeamMemberStatsType
{
    kill,
    dead,
    assist,
    rating
}

[Serializable]
public class TeamMemberStatsData
{
    public int teamMemberId;
    public int kill;
    public int dead;
    public int assist;
    public int rating;

    public TeamMemberStatsData(int memberId)
    {
        teamMemberId = memberId;
    }
}

[Serializable]
public class DSeason
{
    public int competitionId;
    public int startYear;
    public int startDayIndex;
    public List<int> teams = new List<int>();
}

public class DSeasonLeague : DSeason
{
    //个人数据统计 Key=>Player Id
    public Dictionary<int, TeamMemberStatsData> teamMemberStatsData = new Dictionary<int, TeamMemberStatsData>();

    [Serializable]
    public class RankData : IComparable<RankData>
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

        //排名规则 1.积分一样 按比赛得分排名 2.得分一样 按id排
        public int CompareTo(RankData rankData)
        {
            if (rankData.points.CompareTo(points) == 0)
            {
                return rankData.teamId.CompareTo(teamId);
            }
            return rankData.points.CompareTo(points);
        }

        public RankData(int teamId)
        {
            this.teamId = teamId;
        }
    }

    public List<RankData> rankData = new List<RankData>();//联赛排名

    public List<int> promotionToThisLevelTeams = new List<int>();//晋级到本联赛队伍
    public List<int> relegationToThisLevelTeams = new List<int>();//降级到本联赛队伍

    public List<int> promotionToHigherLevelTeams = new List<int>();//晋级到高联赛队伍
    public List<int> relegationToLowerLevelTeams = new List<int>();//降级到低联赛队伍

    public Dictionary<int, List<DMatchRegular>> regularSchedule = new Dictionary<int, List<DMatchRegular>>();//key=>dayfoyear
    public Dictionary<int, List<DMatchRelegation>> relegationSchedule = new Dictionary<int, List<DMatchRelegation>>();

    public DSeasonLeague(int cpId, int year, int dIndex)
    {
        competitionId = cpId;
        startYear = year;
        startDayIndex = dIndex;
    }

}
 