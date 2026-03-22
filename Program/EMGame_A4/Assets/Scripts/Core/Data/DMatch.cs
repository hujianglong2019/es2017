using UnityEngine;
using System;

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
    public int rating;
}

/// <summary>
/// 单场比赛结果  
/// </summary>
[Serializable]
public class DMatchResult
{
    public DMatchResultPerson[] team1;
    public DMatchResultPerson[] team2;
    public int[] scroe;
}

/// <summary>
/// 单场比赛
/// </summary>
[Serializable]
public class DMatch
{
    public int id;
    public DateTime date;
    public int[] teamId;
    public int matchType;
    public DMatchResult result;
}

/// <summary>
/// 单场比赛 常规赛
/// </summary>
[Serializable]
public class DMatchRegular : DMatch
{
    public int competitionId;
    public int round;
}

/// <summary>
/// 单场比赛 降级赛
/// </summary>
[Serializable]
public class DMatchRelegation : DMatch
{
    public int competitionId;
    public int competitionTeamRank;
    public int lowercompetitionId;
    public int lowercompetitionIdTeamRank;
}