using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using LuaInterface;
using System.Linq;

public enum CompetitionPhase
{
    Regular,
    Group,
    Elimination,
    Relegation,
    Promotion,
    Cup,
}

public class CfgCompetition :  EMData
{
    public int id;
    public string name;
    public string icon;
    public string abbreviation;
    public EMCompetitionType type;
    public EMGameType game;
    public int[] startDay;
    public int[] endDay;
    public int[] transferDay;
    public int level;
    public EMDivision division;
    public int rankPoint;
    public int nextId;
    public int lastId;
 
    public int bonus;
    public float[] bonusRate;
    public int teamCount;
    public int[] fixedClubs;
    public string[] clubCommunication;
    public int[] randomTeams;
    public int[] teams;

    public string description;
    public string descriptionRule;

    //常规赛
    public int regularGame;
    public int regularHostType;
    public int regularMatchType;
    public int regularLoops;
    public int[] regularRoundDay;

    //小组赛
    public int groupGame;
    public int groupGameHostType;
    public int groupMatchType;
    public int groupCount;
    public int groupTeamCount;
    public int groupRounds;
    public int[] groupRoundDay;

    //淘汰赛
    public int eliminationGame;
    public int eliminationHostType;
    public int eliminationMatchType;
    public int eliminationTeamCount;
    public int[] eliminationRoundDay;

    //保级赛
    public int relegationGame;
    public int relegationHostType;
    public int relegationMatchType;
    public int[] relegationTeam;
    public int[] relegationGameTeam;
    public int[] relegationGameRoundDay;

    //晋级赛
    public int promotionGame;
    public int[] promotionTeam;
    public int[] promotionGameTeam;

    public override void InitData()
    {
        teams = new int[teamCount];
    }
}