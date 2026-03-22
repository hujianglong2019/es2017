using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Text;

#if UNITY_EDITOR
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using Sirenix.Utilities;
#endif

namespace GameNet
{

    public enum CupStageType
    {
        GroupStage,
        Playoffs
    }

    public enum CupFormatType
    {
        RoundRobin = 0,
        KnockOut = 1,
    }

    public enum CupBOType
    {
        BO1 = 1,
        BO2 = 2,
        BO3 = 3,
        BO5 = 5
    }

    public enum CupTeamCount
    {
        Count4 = 4,
        Count8 = 8,
        Count16 = 16,
        Count32  = 32,
        Count64 = 64,
    }


    [Serializable]
    public class CupInfo
    {
        public string name;
        public string abbreviation;
        public string description;
        public Sprite logo;
    }

    [Serializable]
    public class Cup
    {
        public UInt32 id;
        public CupInfo info;

#if UNITY_EDITOR
        [ListDrawerSettings(NumberOfItemsPerPage = 10, ShowIndexLabels = true)]
#endif
        public UInt32[] bonus;
  
        public List<CupStage> stages;


        public List<UInt32> teams;
    }

    [Serializable]
    public class CupFormat
    {
        public CupFormatType formatType;
        public CupBOType boType;

#if UNITY_EDITOR
        [ShowIf("formatType", CupFormatType.RoundRobin)]
#endif
        public int rounds;


#if UNITY_EDITOR
        [ShowIf("formatType", CupFormatType.RoundRobin)]
#endif
        public int[] roundDay;




#if UNITY_EDITOR
        [ShowIf("formatType", CupFormatType.KnockOut)]
#endif
        public CupTeamCount teamCount;

        

 
    }

    [Serializable]
    public class CupStage
    {
        public CupStageType stageType;
        public CupFormat format;
        public UInt32 teamCount;
        public UInt32 groupCount;
    }

}








//    [Serializable]
//    public class CupPhase
//    {
//        public List<CupPhaseGroup> _group;
//        public CupPhase()
//        {
//            _group = new List<CupPhaseGroup>();
//        }
//    }

//    [Serializable]
//    public class CupPhaseGroup
//    {
//        public List<CupPhaseTeam> _team;
//        public List<List<Match>> _match;
//        public List<List<Match>> _commonMatch; //正常淘汰赛比�?
//        public List<List<Match>> _loserMatch; //败者组比赛，只有双败淘汰赛才有

//        public CupPhaseGroup()
//        {
//            _team = new List<CupPhaseTeam>();
//            _match = new List<List<Match>>();
//            _commonMatch = new List<List<Match>>();
//            _loserMatch = new List<List<Match>>();
//        }
//    }

//    [Serializable]
//    public class CupPhaseTeam
//    {
//        public int _teamId;
//        public int _score;
//        public int _win;
//        public int _lose;
//        public int _draw;
//        public int _gameCount;

//        public CupPhaseTeam(int teamId, int score)
//        {
//            this._teamId = teamId;
//            this._score = score;
//        }
//    }

//    public class Cup
//    {
//        /// <summary>
//        /// 杯赛ID
//        /// </summary>
//        public int _id;

//        /// <summary>
//        /// 杯赛名称
//        /// </summary>
//        public string _name;

//        /// <summary>
//        /// 杯赛缩写
//        /// </summary>
//        public string _abbreviation;

//        /// <summary>
//        /// 杯赛LOGO
//        /// </summary>
//        public string _logo;

//        /// <summary>
//        /// 杯赛开始时间
//        /// </summary>
//        public int _startDayOfYear;

//        /// <summary>
//        /// 杯赛持续时间
//        /// </summary>
//        public int _durationInDays;


//        public List<CupPhase> _phases;

//    }
//}



///// <summary>
///// 杯赛
///// </summary>
//[Serializable]
//public class EMCup
//{
//    [Serializable]
//    public class EMCupPhase
//    {
//        public List<EMCupPhaseGroup> _group;
//        public EMCupPhase()
//        {
//            _group = new List<EMCupPhaseGroup>();
//        }
//    }

//    [Serializable]
//    public class EMCupPhaseGroup
//    {
//        public List<List<EMMatch>> _match;
//        public List<List<EMMatch>> _commonMatch; //正常淘汰赛比�?
//        public List<List<EMMatch>> _loserMatch; //败者组比赛，只有双败淘汰赛才有
//        public List<EMCupPhaseTeam> _team;
//        public EMCupPhaseGroup()
//        {
//            _team = new List<EMCupPhaseTeam>();
//            _match = new List<List<EMMatch>>();
//            _commonMatch = new List<List<EMMatch>>();
//            _loserMatch = new List<List<EMMatch>>();
//        }
//    }

//    [Serializable]
//    public class EMCupPhaseTeam
//    {
//        public int _teamId;
//        public int _score;
//        public int _win;
//        public int _lose;
//        public int _draw;
//        public int _gameCount;
//        public float _kda;
//        public EMCupPhaseTeam(int teamId, int score)
//        {
//            _teamId = teamId;
//            _score = score;
//        }
//    }

//    [Serializable]
//    public class EMCupHistory
//    {
//        public List<EMCupHistoryDetail> _data = new List<EMCupHistoryDetail>();

//        public EMCupHistoryDetail _bestRank
//        {
//            get
//            {
//                EMCupHistoryDetail data = null;
//                int maxRank = int.MaxValue;

//                foreach (var d in _data)
//                {
//                    if (d._rank < maxRank)
//                    {
//                        maxRank = d._rank;
//                        data = d;
//                    }
//                }

//                return data;
//            }
//        }
//        public EMCupHistoryDetail _recentRank
//        {
//            get
//            {
//                if (_data.Count > 0)
//                    return _data[_data.Count - 1];
//                return null;
//            }
//        }



//        public List<EMCupHistoryDetail> GetHistoryData(DateTime from, DateTime end)
//        {
//            List<EMCupHistoryDetail> datas = new List<EMCupHistoryDetail>();
//            foreach (var d in _data)
//            {
//                if (d._time >= from && d._time <= end)
//                    datas.Add(d);
//            }

//            return datas;
//        }
//    }

//    [Serializable]
//    public class EMCupHistoryDetail
//    {
//        public DateTime _time;
//        public int _rank;
//        public EMCupHistoryDetail(DateTime time, int rank)
//        {
//            _time = time;
//            _rank = rank;
//        }
//    }

//    public bool playerJoin; //玩家参加标识
//    public int day; //年内第几天开始的
//    public int time; //持续时间天数
//    public int cupID;
//    public EMGameType game;
//    public List<EMCupPhase> phases;
//    public List<int> emptyDays;
//    public bool sponsorLocked;
//    public List<int> lastFinalPhaseRank; //记录最近一次杯赛决赛圈排名

//    private EMCupHistory history;
//    public EMCupHistory PlayerHistory { get { if (null == history) history = new EMCupHistory(); return history; } }

//    public LuaManager.CfgCup Const { get { if (null == cfgCupData) GenerateCfgCup(); return cfgCupData; } }
//    public LuaManager.CfgCupPhase PhaseConst(int phaseID) { if (null == cfgCupPhaseData) GenerateCfgCupPhase(); return cfgCupPhaseData[phaseID]; }

//    private LuaManager.CfgCup cfgCupData;
//    private Dictionary<int, LuaManager.CfgCupPhase> cfgCupPhaseData;

//    private bool finished;
//    public bool end { get { return finished; } }
//    private int seed;

//    private Dictionary<int, List<EMMatch>> matches; //全部比赛
//    private List<int> matchDays; //比赛�?

//    public bool inited { get { return phases != null && phases.Count > 0; } }
//    public bool locked { get { return phases.Count == 0; } } //是否显示参赛队伍
//    public bool avaliable { get { return GameManager.Instance._game.CurrentDate.DayOfYear >= day; } } //是否显示赛程

//    public bool isFinishDuringDate(DateTime start, DateTime end, ref int year) //是否结束于某段时间内
//    {
//        if (start.Year == end.Year)
//        {
//            year = start.Year;
//            if (day + time >= start.DayOfYear && day + time <= end.DayOfYear)
//                return true;
//        }
//        else if (start.Year + 1 == end.Year)
//        {
//            if (day + time >= start.DayOfYear)
//            {
//                year = start.Year;
//                return true;
//            }

//            if (day + time <= end.DayOfYear)
//            {
//                year = end.Year;
//                return true;
//            }
//        }

//        return false;
//    }
//    public bool isFirstDay(DateTime d) { return day == d.DayOfYear; } //是否是杯赛开始日
//    public bool isLastDay(DateTime d) { return day + time == d.DayOfYear; } //是否是杯赛结束日
//    public bool isUnderWay(DateTime d) { return d.DayOfYear >= day && d.DayOfYear <= day + time && matchDays.Contains(d.DayOfYear); }//是否是杯赛进行日
//    public bool isConflict(EMCup cup) { return !((day < cup.day && day + time < cup.day) || (day > cup.day + cup.time && day + time > cup.day + cup.time)); } //是否与其他杯赛冲�?
//    public bool havePlayerMatch(DateTime d) { return isUnderWay(d) && matches.ContainsKey(d.DayOfYear); } //是否有玩家参加的杯赛
//    public bool mustJoin //玩家是否强制参赛
//    {
//        get
//        {
//            if (phases.Count > 0)
//            {
//                int playerTeam = GameManager.Instance._game.GetPlayerTeam()._data.id;
//                foreach (var group in phases[0]._group)
//                {
//                    foreach (var team in group._team)
//                    {
//                        if (team._teamId == playerTeam)
//                            return true;
//                    }
//                }
//            }
//            return false;
//        }
//    }

//    public EMCup(int day, int time, int cupID, EMGameType game)
//    {
//        this.day = day;
//        this.time = time - day;
//        this.cupID = cupID;
//        this.game = game;

//        lastFinalPhaseRank = new List<int>();

//        EMCup cup = GetCup(cupID);
//        if (null != cup)
//        {
//            history = Utility.Clone(cup.PlayerHistory);
//        }
//        else
//            history = new EMCupHistory();

//        Reset();
//    }

//    public void Reset()
//    {
//        playerJoin = false;
//        phases = new List<EMCupPhase>();
//        emptyDays = new List<int>();
//        matches = new Dictionary<int, List<EMMatch>>();
//        matchDays = new List<int>();
//        finished = false;
//        sponsorLocked = false;
//        seed = GameManager.Instance._random.Next();
//    }

//    //玩家做出参赛选择前只生成参赛队伍
//    public void BuildTeams(int phaseIndex = 0)
//    {
//        LuaManager.CfgCup cfgCup = Const;
//        for (int i = 0; i < cfgCup.phase[phaseIndex].Length; i++)
//        {
//            LuaManager.CfgCupPhase cfgCupPhase = PhaseConst(cfgCup.phase[phaseIndex][i]);

//            //if(phase == 0)
//            {
//                GetTeams(cfgCupPhase, phaseIndex);
//            }
//        }

//        foreach (var g in phases[phaseIndex]._group)
//        {
//            foreach (var team in g._team)
//            {
//                team._score = 0;
//                team._lose = 0;
//                team._win = 0;
//            }
//        }
//    }

//    //替换一只原有队伍为新队伍
//    public void ReplaceTeam(int teamID)
//    {
//        if (!inited || phases[0]._group[0]._team.Count == 0)
//            return;

//        int oldTeam = phases[0]._group[0]._team[0]._teamId;
//        EMCupPhaseTeam team = new EMCupPhaseTeam(teamID, 0);

//        phases[0]._group[0]._team.RemoveAt(0);
//        phases[0]._group[0]._team.Add(team);

//        GameManager.Instance._game.GetTeam(oldTeam).GetClub().CupReplaced(cupID);
//    }

//    //玩家做出参赛选择后生成比赛
//    public void BuildMatches(int phaseIndex)
//    {
//        //if (!playerJoin) //玩家不参加的杯赛不进行比赛和模拟
//        //    return;

//        int playerTeam = GameManager.Instance._game.GetPlayerTeam()._data.id;
//        LuaManager.CfgCup cfgCup = Const;
//        for (int i = 0; i < cfgCup.phase[phaseIndex].Length; i++)
//        {
//            LuaManager.CfgCupPhase cfgCupPhase = PhaseConst(cfgCup.phase[phaseIndex][i]);

//            if (phaseIndex == 0 && phases[phaseIndex]._group[i]._team.Count < cfgCupPhase.teamCount)
//            {
//                if (playerJoin && !CheckTeamRepeated(playerTeam)) //加入玩家
//                {
//                    phases[phaseIndex]._group[i]._team.Add(new EMCupPhaseTeam(playerTeam, 0));
//                }

//                //Then 尝试加入替代队伍
//                if (phases[phaseIndex]._group[i]._team.Count < cfgCupPhase.teamCount)
//                {
//                    if (null != cfgCupPhase.replaceTeams)
//                    {
//                        int replaceIndex = 0;
//                        while (phases[phaseIndex]._group[i]._team.Count < cfgCupPhase.teamCount && replaceIndex < cfgCupPhase.replaceTeams.Length)
//                        {
//                            List<EMCup.EMCupPhaseTeam> temp = new List<EMCupPhaseTeam>();
//                            AnalysisTeamString(temp, cfgCupPhase.replaceTeams[replaceIndex].Split('-'), phaseIndex);
//                            if (temp.Count > 0)
//                            {
//                                if (null == phases[phaseIndex]._group[i]._team.Find((t) => (t._teamId == temp[0]._teamId)))
//                                {
//                                    phases[phaseIndex]._group[i]._team.Add(new EMCupPhaseTeam(temp[0]._teamId, 0));
//                                }
//                            }
//                            replaceIndex++;
//                        }
//                    }
//                    else
//                    {
//                        if (!string.IsNullOrEmpty(cfgCupPhase.replace))
//                        {
//                            AnalysisTeamString(phases[phaseIndex]._group[i]._team, cfgCupPhase.replace.Split('-'), phaseIndex);
//                        }
//                    }
//                }

//                //仍然不足时 尝试随机选队伍填充满
//                while (phases[phaseIndex]._group[i]._team.Count < cfgCupPhase.teamCount)
//                {
//                    List<EMCup.EMCupPhaseTeam> temp = new List<EMCupPhaseTeam>();
//                    AnalysisTeamString(temp, ("RAND-ALL-1").Split('-'), phaseIndex);
//                    if (temp.Count > 0)
//                    {
//                        if (null == phases[phaseIndex]._group[i]._team.Find((t) => (t._teamId == temp[0]._teamId)))
//                        {
//                            phases[phaseIndex]._group[i]._team.Add(new EMCupPhaseTeam(temp[0]._teamId, 0));
//                        }
//                    }
//                }
//            }

//            switch (cfgCupPhase.type)
//            {
//                case EMCupCompetitionType.KnockOut:
//                case EMCupCompetitionType.DET:
//                case EMCupCompetitionType.TIDET:
//                    phases[phaseIndex]._group[i]._match.Add(new List<EMMatch>());
//                    phases[phaseIndex]._group[i]._commonMatch.Add(new List<EMMatch>());
//                    int cupParam = 0;
//                    int count = phases[phaseIndex]._group[i]._team.Count;
//                    int total = Utility.GetMinPowerOf2(count, out cupParam);
//                    int maxRounds = cupParam;
//                    if (cfgCupPhase.rounds > 0 && cfgCupPhase.rounds <= cupParam)
//                        cupParam = cfgCupPhase.rounds;

//                    int day = cfgCup.date + 1;
//                    if (phaseIndex > 0)
//                    {
//                        for (int j = 0; j < phaseIndex; j++)
//                        {
//                            int maxDay = 0;
//                            for (int k = 0; k < cfgCup.phase[j].Length; k++)
//                            {
//                                LuaManager.CfgCupPhase cfgP = PhaseConst(cfgCup.phase[j][k]);
//                                if (cfgP.roundDay[cfgP.roundDay.Length - 1] > maxDay)
//                                    maxDay = cfgP.roundDay[cfgP.roundDay.Length - 1];
//                            }
//                            day += maxDay;
//                            day++;
//                        }
//                    }

//                    int firstDay = cfgCupPhase.roundDay[0];

//                    if (cfgCupPhase.type == EMCupCompetitionType.TIDET) //TI双败淘汰�?
//                    {
//                        //首轮比赛
//                        //上半区队伍进行胜者组比赛
//                        for (int j = 0; j < count / 2; j += 2)
//                        {
//                            EMMatch m = CreateMatch(phases[phaseIndex]._group[i]._team[j]._teamId, phases[phaseIndex]._group[i]._team[j + 1]._teamId, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
//                            phases[phaseIndex]._group[i]._match[0].Add(m);
//                            phases[phaseIndex]._group[i]._commonMatch[0].Add(m);
//                        }
//                        //下半区队伍进行败者组比赛
//                        phases[phaseIndex]._group[i]._loserMatch.Add(new List<EMMatch>());
//                        for (int j = count / 2; j < count; j += 2)
//                        {
//                            EMMatch m = CreateMatch(phases[phaseIndex]._group[i]._team[j]._teamId, phases[phaseIndex]._group[i]._team[j + 1]._teamId, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
//                            phases[phaseIndex]._group[i]._match[0].Add(m);
//                            phases[phaseIndex]._group[i]._loserMatch[0].Add(m);
//                        }
//                    }
//                    else //常规淘汰赛和常规双败淘汰�?
//                    {
//                        if (count == total)
//                        {
//                            for (int j = 0; j < count; j += 2)
//                            {
//                                EMMatch m = CreateMatch(phases[phaseIndex]._group[i]._team[j]._teamId, phases[phaseIndex]._group[i]._team[j + 1]._teamId, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
//                                phases[phaseIndex]._group[i]._match[0].Add(m);
//                                phases[phaseIndex]._group[i]._commonMatch[0].Add(m);
//                            }
//                        }
//                        else
//                        {
//                            if (cfgCupPhase.randomBye == 0) //不随机轮�?
//                            {
//                                int diff = total - count;
//                                //前面的队伍正常匹�?
//                                for (int j = 0; j < total - diff * 2; j += 2)
//                                {
//                                    EMMatch m = CreateMatch(phases[phaseIndex]._group[i]._team[j]._teamId, phases[phaseIndex]._group[i]._team[j + 1]._teamId, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
//                                    phases[phaseIndex]._group[i]._match[0].Add(m);
//                                    phases[phaseIndex]._group[i]._commonMatch[0].Add(m);
//                                }
//                                //安排靠后的队伍轮�?
//                                int index = total - diff * 2;
//                                for (int j = total - diff * 2; j < total; j += 2)
//                                {
//                                    EMMatch m = CreateMatch(phases[phaseIndex]._group[i]._team[index]._teamId, -1, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
//                                    phases[phaseIndex]._group[i]._match[0].Add(m);
//                                    phases[phaseIndex]._group[i]._commonMatch[0].Add(m);
//                                    index++;
//                                }
//                            }
//                            else //随机轮空
//                            {
//                                int diff = total - count;
//                                List<EMCupPhaseTeam> random = ListRandom(phases[phaseIndex]._group[i]._team);
//                                for (int j = 0; j < total - diff * 2; j += 2)
//                                {
//                                    EMMatch m = CreateMatch(random[j]._teamId, random[j + 1]._teamId, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
//                                    phases[phaseIndex]._group[i]._match[0].Add(m);
//                                    phases[phaseIndex]._group[i]._commonMatch[0].Add(m);
//                                }
//                                //安排靠后的队伍轮�?
//                                int index = total - diff * 2;
//                                for (int j = total - diff * 2; j < total; j += 2)
//                                {
//                                    EMMatch m = CreateMatch(random[index]._teamId, -1, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
//                                    phases[phaseIndex]._group[i]._match[0].Add(m);
//                                    phases[phaseIndex]._group[i]._commonMatch[0].Add(m);
//                                    index++;
//                                }
//                            }
//                        }

//                        if (cfgCupPhase.type == EMCupCompetitionType.DET) //双败赛要生成败者组比赛 双败赛暂时不支持首轮存在轮空队！
//                        {
//                            //生成败者组首轮比赛
//                            phases[phaseIndex]._group[i]._loserMatch.Add(new List<EMMatch>());
//                            for (int j = 0; j < count / 2; j += 2)
//                            {
//                                int match1 = phases[phaseIndex]._group[i]._match[0][j]._matchId;
//                                int match2 = phases[phaseIndex]._group[i]._match[0][j + 1]._matchId;
//                                EMMatch m = CreateMatchSpecial(match1, 1, match2, 1, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], day + firstDay, 0);
//                                phases[phaseIndex]._group[i]._match[0].Add(m);
//                                phases[phaseIndex]._group[i]._loserMatch[0].Add(m);
//                            }
//                        }
//                    }

//                    int mtotal = total / 2;
//                    if (cfgCupPhase.type == EMCupCompetitionType.TIDET) mtotal /= 2;
//                    int round = 1;
//                    int newDay = 0;
//                    while (round < cupParam)
//                    {
//                        phases[phaseIndex]._group[i]._match.Add(new List<EMMatch>());
//                        phases[phaseIndex]._group[i]._commonMatch.Add(new List<EMMatch>());
//                        newDay = day + cfgCupPhase.roundDay[round];
//                        if (cfgCupPhase.type != EMCupCompetitionType.TIDET || mtotal > 1)
//                        {
//                            for (int j = 0; j < mtotal; j += 2)
//                            {
//                                int match1 = phases[phaseIndex]._group[i]._match[round - 1][j]._matchId;
//                                int match2 = phases[phaseIndex]._group[i]._match[round - 1][j + 1]._matchId;
//                                EMMatch m = CreateMatchSpecial(match1, 0, match2, 0, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[round], newDay, round);
//                                phases[phaseIndex]._group[i]._match[round].Add(m);
//                                phases[phaseIndex]._group[i]._commonMatch[round].Add(m);
//                            }
//                        }

//                        if (cfgCupPhase.type == EMCupCompetitionType.DET || cfgCupPhase.type == EMCupCompetitionType.TIDET)
//                        {
//                            if (round == maxRounds - 1)
//                            {
//                                if (cfgCupPhase.type == EMCupCompetitionType.DET)
//                                {
//                                    //生成败者组最后一轮比�?
//                                    phases[phaseIndex]._group[i]._loserMatch.Add(new List<EMMatch>());
//                                    int match1 = phases[phaseIndex]._group[i]._match[round][0]._matchId;
//                                    int match2 = phases[phaseIndex]._group[i]._loserMatch[round - 1][phases[phaseIndex]._group[i]._loserMatch[round - 1].Count - 1]._matchId;
//                                    EMMatch m = CreateMatchSpecial(match1, 1, match2, 0, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[round], newDay, round);
//                                    phases[phaseIndex]._group[i]._match[round].Add(m);
//                                    phases[phaseIndex]._group[i]._loserMatch[round].Add(m);

//                                    //生成总决�?
//                                    phases[phaseIndex]._group[i]._match.Add(new List<EMMatch>());
//                                    phases[phaseIndex]._group[i]._commonMatch.Add(new List<EMMatch>());
//                                    newDay = day + cfgCupPhase.roundDay[round + 1];
//                                    EMMatch final = CreateMatchSpecial(match1, 0, m._matchId, 0, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[round + 1], newDay, round + 1);
//                                    phases[phaseIndex]._group[i]._match[maxRounds].Add(final);
//                                    phases[phaseIndex]._group[i]._commonMatch[maxRounds].Add(final);
//                                }
//                                else
//                                {
//                                    //生成败者组最后一轮比�?
//                                    phases[phaseIndex]._group[i]._loserMatch.Add(new List<EMMatch>());
//                                    int match1 = phases[phaseIndex]._group[i]._commonMatch[round - 1][0]._matchId;
//                                    int match2 = phases[phaseIndex]._group[i]._loserMatch[round - 1][phases[phaseIndex]._group[i]._loserMatch[round - 1].Count - 1]._matchId;
//                                    EMMatch m = CreateMatchSpecial(match1, 1, match2, 0, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[round - 1], newDay, round);
//                                    phases[phaseIndex]._group[i]._match[round].Add(m);
//                                    phases[phaseIndex]._group[i]._loserMatch[round].Add(m);

//                                    //生成总决�?
//                                    match2 = phases[phaseIndex]._group[i]._loserMatch[round][0]._matchId;
//                                    EMMatch final = CreateMatchSpecial(match1, 0, match2, 0, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[round], newDay, round + 1);
//                                    phases[phaseIndex]._group[i]._match[round].Add(final);
//                                    phases[phaseIndex]._group[i]._commonMatch[round].Add(final);
//                                }
//                            }
//                            else
//                            {
//                                phases[phaseIndex]._group[i]._loserMatch.Add(new List<EMMatch>());
//                                int mCount = (int)Mathf.Pow(2, cupParam - round + 1);
//                                List<EMMatch> ms = new List<EMMatch>();
//                                //生成败者组中间轮比�?
//                                for (int j = 0; j < mCount / 4; j++) //首先是本轮胜者组的失败者和前一轮败者组的胜利者交叉比�?
//                                {
//                                    int match1 = phases[phaseIndex]._group[i]._match[cfgCupPhase.type == EMCupCompetitionType.TIDET ? round - 1 : round][j]._matchId;
//                                    int match2 = phases[phaseIndex]._group[i]._match[round - 1][phases[phaseIndex]._group[i]._match[round - 1].Count - (mCount / 4 - 1 - j) - 1]._matchId;
//                                    EMMatch m = CreateMatchSpecial(match1, 1, match2, 0, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[round], newDay, cfgCupPhase.type == EMCupCompetitionType.TIDET ? round - 1 : round);
//                                    ms.Add(m);
//                                }
//                                phases[phaseIndex]._group[i]._match[round].AddRange(ms);
//                                phases[phaseIndex]._group[i]._loserMatch[round].AddRange(ms);
//                                ms.Clear();
//                                //然后是本轮败者组的二阶段比赛
//                                for (int j = mCount / 4 - 2; j >= 0; j -= 2)
//                                {
//                                    int match1 = phases[phaseIndex]._group[i]._loserMatch[round][phases[phaseIndex]._group[i]._loserMatch[round].Count - j - 2]._matchId;
//                                    int match2 = phases[phaseIndex]._group[i]._loserMatch[round][phases[phaseIndex]._group[i]._loserMatch[round].Count - j - 1]._matchId;
//                                    EMMatch m = CreateMatchSpecial(match1, 0, match2, 0, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[round], newDay, round);
//                                    ms.Add(m);
//                                }
//                                phases[phaseIndex]._group[i]._match[round].AddRange(ms);
//                                phases[phaseIndex]._group[i]._loserMatch[round].AddRange(ms);
//                            }
//                        }

//                        mtotal /= 2;
//                        round++;
//                    }

//                    break;
//                case EMCupCompetitionType.RoundRobin:
//                case EMCupCompetitionType.RoundRobinBO2:
//                    int rounds = cfgCupPhase.rounds;
//                    if (rounds == 0) rounds = 1;

//                    int startDate = cfgCup.date + 1;
//                    if (phaseIndex > 0)
//                    {
//                        for (int j = 0; j < phaseIndex; j++)
//                        {
//                            int maxDay = 0;
//                            for (int k = 0; k < cfgCup.phase[j].Length; k++)
//                            {
//                                LuaManager.CfgCupPhase cfgP = PhaseConst(cfgCup.phase[j][k]);
//                                if (cfgP.roundDay[cfgP.roundDay.Length - 1] > maxDay)
//                                    maxDay = cfgP.roundDay[cfgP.roundDay.Length - 1];
//                            }
//                            startDate += maxDay;
//                        }
//                    }

//                    for (int loopIndex = 0; loopIndex < rounds; loopIndex++)
//                    {
//                        int n, m, team1, team2;
//                        n = phases[phaseIndex]._group[i]._team.Count;
//                        if (n % 2 == 0) { m = n; }
//                        else { m = n + 1; }
//                        int a = 1, b = 1, index = 1, loop = 0;
//                        for (int j = 1; j <= (m - 1) * (m / 2); j++)
//                        {
//                            if (a >= m) a = 1;
//                            if (index > m / 2) index = 1;
//                            if (index == 1)
//                            {
//                                loop++;
//                                phases[phaseIndex]._group[i]._match.Add(new List<EMMatch>());
//                                if (j == 1)
//                                {
//                                    b = m;
//                                }
//                                else
//                                {
//                                    b = a;
//                                }
//                                if (((j - 1) / (m / 2) % 2) == 0)
//                                {
//                                    team1 = phases[phaseIndex]._group[i]._team[a - 1]._teamId;
//                                    team2 = phases[phaseIndex]._group[i]._team[m - 1]._teamId;
//                                }
//                                else
//                                {
//                                    team1 = phases[phaseIndex]._group[i]._team[m - 1]._teamId;
//                                    team2 = phases[phaseIndex]._group[i]._team[a - 1]._teamId;
//                                }
//                                EMMatch match = CreateMatch(team1, team2, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], startDate + cfgCupPhase.roundDay[loopIndex * (n - 1) + loop - 1], rounds);
//                                phases[phaseIndex]._group[i]._match[loopIndex * (n - 1) + loop - 1].Add(match);
//                            }
//                            else if (index > 1 && index <= m / 2)
//                            {
//                                if (b > 1) b--;
//                                else b = m - 1;
//                                team1 = phases[phaseIndex]._group[i]._team[a - 1]._teamId;
//                                team2 = phases[phaseIndex]._group[i]._team[b - 1]._teamId;
//                                EMMatch match = CreateMatch(team1, team2, CompetitionPhase.Cup, phaseIndex, i, cfgCupPhase.type, cfgCupPhase.system[0], startDate + cfgCupPhase.roundDay[loopIndex * (n - 1) + loop - 1], rounds);
//                                phases[phaseIndex]._group[i]._match[loopIndex * (n - 1) + loop - 1].Add(match);
//                            }

//                            index++;
//                            a++;
//                        }
//                    }
//                    break;
//            }
//        }
//    }

//    //public void AddTeamScore(int teamId, int score)
//    //{
//    //    if (phases.Count > 0)
//    //    {
//    //        foreach (var t in phases[phases.Count - 1]._group)
//    //        {
//    //            for (int i = 0; i < t._team.Count; i++)
//    //            {
//    //                if (t._team[i]._teamId == teamId)
//    //                {
//    //                    t._team[i]._score += score;
//    //                    return;
//    //                }
//    //            }
//    //        }
//    //    }
//    //}

//    //public int GetTeamScore(int teamId)
//    //{
//    //    int score = 0;
//    //    if(phases.Count > 0)
//    //    {
//    //        foreach(var t in phases[phases.Count - 1]._group)
//    //        {
//    //            for (int i = 0; i < t._team.Count; i++)
//    //            {
//    //                if (t._team[i]._teamId == teamId)
//    //                {
//    //                    return t._team[i]._score;
//    //                }
//    //            }
//    //        }
//    //    }
//    //    return score;
//    //}

//    private void GetTeams(LuaManager.CfgCupPhase phase, int phaseIndex)
//    {
//        if (phaseIndex > phases.Count)
//        {
//            Utility.LogError(" Phase overflow !!!");
//            return;
//        }

//        List<EMCupPhaseTeam> teams = new List<EMCupPhaseTeam>();
//        if (phaseIndex == phases.Count)
//        {
//            EMCupPhase cupPhase = new EMCupPhase();
//            phases.Add(cupPhase);
//            cupPhase._group = new List<EMCupPhaseGroup>();
//            EMCupPhaseGroup group = new EMCupPhaseGroup();
//            group._team = teams;
//            cupPhase._group.Add(group);
//        }
//        else
//        {
//            EMCupPhaseGroup group = new EMCupPhaseGroup();
//            group._team = teams;
//            phases[phaseIndex]._group.Add(group);
//        }

//        //队伍指代字符格式�?
//        //XXX - XX - XX
//        //第一段字符含义：
//        //SPC：指定ID的俱乐部的队�?
//        //SPR：指定名次的队伍
//        //TSR：联赛前若干名队�?
//        //BSR：联赛后若干名队�?
//        //APS：前一阶段全体队伍中指定排名队�?
//        //APT：前一阶段全体队伍中前若干名队�?
//        //APB：前一阶段全体队伍中后若干名队�?
//        //GPS：前一阶段指定组中指定排名的队�?
//        //GPT：前一阶段指定组中前若干名队伍
//        //GPB：前一阶段指定组中后若干名队伍
//        //RAND：从指定类型中随机若干个队伍
//        //第二段字符含义：
//        //CN1,KR2,EU2,NA3,WC3指代对应赛区及联赛等�?
//        //ALL全体
//        //NO
//        //在第一字段为指定组类型时该字段可为数字，代表组序号
//        //第三段字符含义：
//        //补充第一段的参数
//        for (int i = 0; i < phase.teams.Length; i++)
//        {
//            string[] result = phase.teams[i].Split('-');
//            AnalysisTeamString(teams, result, phaseIndex);
//        }

//        //初始阶段 判断预生成的队伍中是否有玩家队伍
//        if (phaseIndex == 0)
//        {
//            int playerTeam = GameManager.Instance._game.GetPlayerTeam()._data.id;
//            int replaceIndex = 0;
//            int phaseID = Const.phase[0][phases[phaseIndex]._group.Count - 1];
//            LuaManager.CfgCupPhase cfgPhase = PhaseConst(phaseID);

//            if (null != cfgPhase.replaceTeams && ((cfgPhase.forceEntry == 0 && teams.Count < cfgPhase.teamCount - 1) || (cfgPhase.forceEntry == 1 && teams.Count < cfgPhase.teamCount)))
//            {
//                List<EMCupPhaseTeam> temp = new List<EMCupPhaseTeam>();
//                AnalysisTeamString(temp, cfgPhase.replaceTeams[replaceIndex].Split('-'), phaseIndex);
//                if (temp.Count > 0)
//                {
//                    if (temp[0]._teamId != playerTeam && null == teams.Find((t) => { return t._teamId == temp[0]._teamId; }))
//                    {
//                        teams.Add(new EMCupPhaseTeam(temp[0]._teamId, 0));
//                    }
//                    replaceIndex++;
//                }
//                else
//                {
//                    Utility.LogError("Fail to generate replace team : " + cfgPhase.replaceTeams[replaceIndex] + " for Cup " + cupID);
//                }
//            }

//            for (int i = 0; i < teams.Count; i++)
//            {
//                //有玩家队伍存在并且非强制参赛时 用替代队伍 代替其位置
//                if (teams[i]._teamId == playerTeam && cfgPhase.forceEntry == 0)
//                {
//                    if (null != cfgPhase.replaceTeams)
//                    {
//                        if (replaceIndex < cfgPhase.replaceTeams.Length)
//                        {
//                            List<EMCupPhaseTeam> temp = new List<EMCupPhaseTeam>();
//                            AnalysisTeamString(temp, cfgPhase.replaceTeams[replaceIndex].Split('-'), phaseIndex);
//                            if (temp.Count > 0)
//                            {
//                                if (temp[0]._teamId != playerTeam && null == teams.Find((t) => { return t._teamId == temp[0]._teamId; }))
//                                {
//                                    teams[i]._teamId = temp[0]._teamId;
//                                }
//                                replaceIndex++;
//                            }
//                            else
//                            {
//                                Utility.LogError("Fail to generate replace team : " + cfgPhase.replaceTeams[replaceIndex] + " for Cup " + cupID);
//                            }
//                        }
//                        else
//                        {
//                            Utility.LogError("There is not enough replace team !!! Cup " + cupID);
//                        }
//                    }
//                    else
//                    {
//                        if (!string.IsNullOrEmpty(cfgPhase.replace))
//                        {
//                            List<EMCupPhaseTeam> temp = new List<EMCupPhaseTeam>();
//                            AnalysisTeamString(temp, cfgPhase.replace.Split('-'), phaseIndex);
//                            if (temp.Count > 0)
//                            {
//                                teams[i]._teamId = temp[0]._teamId;
//                            }
//                            else
//                            {
//                                Utility.LogError("Fail to generate replace team : " + cfgPhase.replace + " for Cup " + cupID);
//                            }
//                        }
//                    }
//                }
//            }
//        }

//        //检查并剔除重复的队伍
//        for (int i = teams.Count - 1; i >= 0; i--)
//        {
//            for (int j = i - 1; j >= 0; j--)
//            {
//                if (teams[i]._teamId == teams[j]._teamId)
//                {
//                    teams.RemoveAt(i);
//                    break;
//                }
//            }
//        }
//    }

//    //随机选队伍时要考虑队伍的重复�?
//    private bool AddRandomTeam(List<EMCupPhaseTeam> teams, EMCupPhaseTeam t)
//    {
//        if (CheckTeamRepeated(t._teamId) || teams.Contains(t))
//        {
//            return false;
//        }
//        else
//        {
//            teams.Add(new EMCupPhaseTeam(t._teamId, 0));
//            return true;
//        }
//    }

//    private void AnalysisTeamString(List<EMCupPhaseTeam> teams, string[] result, int phaseIndex)
//    {
//        List<EMCupPhaseTeam> allPrePhaseTeams;
//        switch (result[0])
//        {
//            case "SPC": //指定ID的俱乐部的队�?
//                int spcID = int.Parse(result[2]);
//                if (GameManager.Instance._game._club.ContainsKey(spcID))
//                {
//                    EMClub club = GameManager.Instance._game.GetClub(spcID);
//                    if (null != club)
//                    {
//                        foreach (var clubTeam in club._data.teams)
//                        {
//                            if (GameManager.Instance._game.GetTeam(clubTeam)._data.game == game)
//                            {
//                                teams.Add(new EMCupPhaseTeam(clubTeam, 0));
//                                continue;
//                            }
//                        }
//                    }
//                }
//                break;
//            case "SPR": //指定名次的队�?
//                List<int> SPRTeams = GetSpecificTeams(result[1]);
//                teams.Add(new EMCupPhaseTeam(SPRTeams[int.Parse(result[2]) - 1], 0));
//                break;
//            case "TSR": //联赛前若干名队伍
//                List<int> TSRTeams = GetSpecificTeams(result[1]);
//                List<EMCupPhaseTeam> TSRT = new List<EMCupPhaseTeam>();
//                for (int j = 0; j < TSRTeams.Count; j++)
//                {
//                    TSRT.Add(new EMCupPhaseTeam(TSRTeams[j], 0));
//                }
//                teams.AddRange(TSRT.GetRange(0, int.Parse(result[2])));
//                break;
//            case "BSR": //联赛后若干名队伍
//                List<int> BSRTeams = GetSpecificTeams(result[1]);
//                List<EMCupPhaseTeam> BSRT = new List<EMCupPhaseTeam>();
//                for (int j = 0; j < BSRTeams.Count; j++)
//                {
//                    BSRT.Add(new EMCupPhaseTeam(BSRTeams[j], 0));
//                }
//                int countBSR = int.Parse(result[2]);
//                teams.AddRange(BSRT.GetRange(BSRT.Count - countBSR, countBSR));
//                break;
//            case "APS": //前一阶段全体队伍中指定排名队�?
//                if (phaseIndex == 0)
//                {
//                    Utility.LogError(result[0] + " connot be used in phase 0 !!!");
//                    return;
//                }

//                //if (null == allPrePhaseTeams)
//                {
//                    allPrePhaseTeams = new List<EMCupPhaseTeam>();
//                    foreach (var group in phases[phaseIndex - 1]._group)
//                    {
//                        foreach (var t in group._team)
//                        {
//                            allPrePhaseTeams.Add(t);
//                        }
//                    }
//                    allPrePhaseTeams.Sort((x, y) =>
//                    {
//                        if (y._score != x._score)
//                            return y._score.CompareTo(x._score);
//                        else
//                        {
//                            return y._kda.CompareTo(x._kda);
//                        }
//                    });
//                }
//                EMCupPhaseTeam tAPS = new EMCupPhaseTeam(allPrePhaseTeams[int.Parse(result[2]) - 1]._teamId, 0);
//                teams.Add(tAPS);
//                break;
//            case "APT": //前一阶段全体队伍中前若干名队�?
//                if (phaseIndex == 0)
//                {
//                    Utility.LogError(result[0] + " connot be used in phase 0 !!!");
//                    return;
//                }

//                //if (null == allPrePhaseTeams)
//                {
//                    allPrePhaseTeams = new List<EMCupPhaseTeam>();
//                    foreach (var group in phases[phaseIndex - 1]._group)
//                    {
//                        foreach (var t in group._team)
//                        {
//                            allPrePhaseTeams.Add(t);
//                        }
//                    }
//                    allPrePhaseTeams.Sort((x, y) =>
//                    {
//                        if (y._score != x._score)
//                            return y._score.CompareTo(x._score);
//                        else
//                        {
//                            return y._kda.CompareTo(x._kda);
//                        }
//                    });
//                }
//                List<EMCupPhaseTeam> tsAPT = allPrePhaseTeams.GetRange(0, int.Parse(result[2]));
//                for (int i = 0; i < tsAPT.Count; i++)
//                {
//                    teams.Add(new EMCupPhaseTeam(tsAPT[i]._teamId, 0));
//                }
//                break;
//            case "APB": //前一阶段全体队伍中后若干名队�?
//                if (phaseIndex == 0)
//                {
//                    Utility.LogError(result[0] + " connot be used in phase 0 !!!");
//                    return;
//                }

//                //if (null == allPrePhaseTeams)
//                {
//                    allPrePhaseTeams = new List<EMCupPhaseTeam>();
//                    foreach (var group in phases[phaseIndex - 1]._group)
//                    {
//                        foreach (var t in group._team)
//                        {
//                            allPrePhaseTeams.Add(t);
//                        }
//                    }
//                    allPrePhaseTeams.Sort((x, y) =>
//                    {
//                        if (y._score != x._score)
//                            return y._score.CompareTo(x._score);
//                        else
//                        {
//                            return y._kda.CompareTo(x._kda);
//                        }
//                    });
//                }
//                int countAPB = int.Parse(result[2]);
//                List<EMCupPhaseTeam> tsAPB = allPrePhaseTeams.GetRange(allPrePhaseTeams.Count - countAPB, countAPB);
//                for (int i = 0; i < tsAPB.Count; i++)
//                {
//                    teams.Add(new EMCupPhaseTeam(tsAPB[i]._teamId, 0));
//                }
//                break;
//            case "GPS": //前一阶段指定组中指定排名的队�?
//                if (phaseIndex == 0)
//                {
//                    Utility.LogError(result[0] + " connot be used in phase 0 !!!");
//                    return;
//                }

//                List<EMCupPhaseTeam> groupTeams = new List<EMCupPhaseTeam>();
//                foreach (var t in phases[phaseIndex - 1]._group[int.Parse(result[1]) - 1]._team)
//                {
//                    groupTeams.Add(t);
//                }
//                groupTeams.Sort((x, y) =>
//                {
//                    if (y._score != x._score)
//                        return y._score.CompareTo(x._score);
//                    else
//                    {
//                        return y._kda.CompareTo(x._kda);
//                    }
//                });
//                teams.Add(new EMCupPhaseTeam(groupTeams[int.Parse(result[2]) - 1]._teamId, 0));
//                break;
//            case "GPT": //前一阶段指定组中前若干名队伍
//                if (phaseIndex == 0)
//                {
//                    Utility.LogError(result[0] + " connot be used in phase 0 !!!");
//                    return;
//                }
//                List<EMCupPhaseTeam> groupTeamt = new List<EMCupPhaseTeam>();
//                foreach (var t in phases[phaseIndex - 1]._group[int.Parse(result[1]) - 1]._team)
//                {
//                    groupTeamt.Add(t);
//                }
//                groupTeamt.Sort((x, y) =>
//                {
//                    if (y._score != x._score)
//                        return y._score.CompareTo(x._score);
//                    else
//                    {
//                        return y._kda.CompareTo(x._kda);
//                    }
//                });
//                List<EMCupPhaseTeam> tsGPT = groupTeamt.GetRange(0, int.Parse(result[2]));
//                for (int i = 0; i < tsGPT.Count; i++)
//                {
//                    teams.Add(new EMCupPhaseTeam(tsGPT[i]._teamId, 0));
//                }
//                break;
//            case "GPB": //前一阶段指定组中后若干名队伍
//                if (phaseIndex == 0)
//                {
//                    Utility.LogError(result[0] + " connot be used in phase 0 !!!");
//                    return;
//                }
//                List<EMCupPhaseTeam> groupTeamb = new List<EMCupPhaseTeam>();
//                foreach (var t in phases[phaseIndex - 1]._group[int.Parse(result[1]) - 1]._team)
//                {
//                    groupTeamb.Add(t);
//                }
//                groupTeamb.Sort((x, y) =>
//                {
//                    if (y._score != x._score)
//                        return y._score.CompareTo(x._score);
//                    else
//                    {
//                        return y._kda.CompareTo(x._kda);
//                    }
//                });
//                int countGPB = int.Parse(result[2]);
//                List<EMCupPhaseTeam> tsGPB = groupTeamb.GetRange(groupTeamb.Count - countGPB, countGPB);
//                for (int i = 0; i < tsGPB.Count; i++)
//                {
//                    teams.Add(new EMCupPhaseTeam(tsGPB[i]._teamId, 0));
//                }
//                break;
//            case "RAND": //从指定类型中随机若干个队�?
//                List<EMCupPhaseTeam> RANDT = new List<EMCupPhaseTeam>();
//                int groupID = 0;
//                if (int.TryParse(result[1], out groupID))
//                {
//                    if (phaseIndex == 0)
//                    {
//                        Utility.LogError(result[0] + " GROUP connot be used in phase 0 !!!");
//                        return;
//                    }

//                    RANDT.AddRange(phases[phaseIndex - 1]._group[groupID]._team);
//                }
//                else
//                {
//                    List<int> RANDTeams = GetSpecificTeams(result[1]);
//                    if (RANDTeams.Count == 0) RANDTeams = GetSpecificTeams("AL" + result[1].Substring(2));
//                    for (int j = 0; j < RANDTeams.Count; j++)
//                    {
//                        RANDT.Add(new EMCupPhaseTeam(RANDTeams[j], 0));
//                    }
//                }

//                int count = int.Parse(result[2]);
//                for (int j = 0; j < count; j++)
//                {
//                    //if (RANDT.Count > 1)
//                    {
//                        EMCupPhaseTeam randTeam = RANDT[Utility.Random(GameManager.Instance._random, 0, RANDT.Count)];
//                        if (randTeam._teamId == GameManager.Instance._game.GetPlayerTeam()._data.id || !AddRandomTeam(teams, randTeam))
//                            j--;
//                        RANDT.Remove(randTeam);
//                    }
//                }

//                break;
//        }
//    }

//    private bool CheckTeamRepeated(int team)
//    {
//        foreach (var g in phases[0]._group)
//        {
//            foreach (var t in g._team)
//            {
//                if (t._teamId == team)
//                    return true;
//            }
//        }

//        return false;
//    }

//    private List<int> GetSpecificTeams(string param)
//    {
//        List<int> result = new List<int>();

//        string p1 = param.Substring(0, 2);
//        string p2 = "";
//        if (param.Length > 2) p2 = param.Substring(2, param.Length - 2);

//        if (string.IsNullOrEmpty(p1) || p1.Equals("NO"))
//        {

//        }
//        else if (p1.Equals("AL"))
//        {
//            foreach (var t in GameManager.Instance._game._team)
//            {
//                if (t.Value._data.game == game)
//                    result.Add(t.Key);
//            }
//        }
//        else
//        {
//            //if(p1.Equals("CN"))
//            {
//                if (string.IsNullOrEmpty(p2))
//                {
//                    foreach (var c in GameManager.Instance._game._competition)
//                    {
//                        if (c.Value.Const.division.ToString().Contains(p1))
//                        {
//                            result.AddRange(c.Value.GetCurrentSeason()._teams);
//                        }
//                    }
//                }
//                else
//                {
//                    int level = int.Parse(p2);
//                    foreach (var c in GameManager.Instance._game._competition)
//                    {
//                        if (c.Value.Const.level == level && c.Value.Const.division.ToString().Substring(0, 2).Equals(p1))
//                        {
//                            List<EMSeason.RankData> rank = c.Value.GetCurrentSeason()._rankData;
//                            for (int i = 0; i < rank.Count; i++)
//                            {
//                                result.Add(rank[i].teamId);
//                            }
//                        }
//                    }
//                }
//            }
//        }

//        return result;
//    }

//    private List<EMCupPhaseTeam> ListRandom(List<EMCupPhaseTeam> myList)
//    {
//        List<EMCupPhaseTeam> newList = Utility.Clone(myList);
//        System.Random ran = GameManager.Instance._random;
//        int index = 0;
//        EMCupPhaseTeam temp;
//        for (int i = 0; i < newList.Count; i++)
//        {
//            index = ran.Next(0, newList.Count - 1);
//            if (index != i)
//            {
//                temp = newList[i];
//                newList[i] = newList[index];
//                newList[index] = temp;
//            }
//        }
//        return newList;
//    }

//    private EMMatch CreateMatch(int team1, int team2, CompetitionPhase phase, int group, int round, EMCupCompetitionType matchType, EMCupCompetitionSystem matchSystem, int startDay, int cupParam)
//    {

//        //一场比赛数据，FPS AM8:00  AM11�???00
//        int hour = 0;
//        if (game == EMGameType.FPS)
//            hour = 8;
//        else if (game == EMGameType.MOBA)
//            hour = 11;

//        EMMatch match = new EMMatch();
//        match._team1IdIndex = team1;
//        match._team2IdIndex = team2;
//        //match._seasonId = this.EMSeasonId;
//        match._date = new DateTime(GameManager.Instance._game.CurrentDate.Year, 1, 1);
//        match._date = match._date.AddDays(startDay - 1);// + round);
//        match._date = match._date.AddHours(hour);
//        match._phase = phase;
//        match._group = group;
//        match._round = round;

//        match._cupID = cupID;
//        match._isCup = true;
//        match._cupGameType = game;
//        match._cupType = matchType;
//        match._gameSystem = matchSystem;
//        match._cupParam = cupParam;

//        AddMatch(startDay, match);
//        match._matchId = startDay * 1000 + matches[startDay].Count;

//        return match;
//    }

//    private EMMatch CreateMatchSpecial(int match1, int team1, int match2, int team2, CompetitionPhase phase, int group, int round, EMCupCompetitionType matchType, EMCupCompetitionSystem matchSystem, int startDay, int cupParam)
//    {

//        //一场比赛数据，FPS AM8:00  AM11�???00
//        int hour = 0;
//        if (game == EMGameType.FPS)
//            hour = 8;
//        else if (game == EMGameType.MOBA)
//            hour = 11;

//        EMMatch match = new EMMatch();
//        match._team1CupIndex = new List<int> { match1, team1 };
//        match._team2CupIndex = new List<int> { match2, team2 };
//        //match._seasonId = this.EMSeasonId;
//        match._date = new DateTime(GameManager.Instance._game.CurrentDate.Year, 1, 1);
//        match._date = match._date.AddDays(startDay - 1);// + round);
//        match._date = match._date.AddHours(hour);
//        match._phase = phase;
//        match._group = group;
//        match._round = round;

//        match._cupID = cupID;
//        match._isCup = true;
//        match._cupGameType = game;
//        match._cupType = matchType;
//        match._gameSystem = matchSystem;
//        match._cupParam = cupParam;

//        AddMatch(startDay, match);
//        match._matchId = startDay * 1000 + matches[startDay].Count;

//        return match;
//    }

//    private void AddMatch(int day, EMMatch match)
//    {
//        List<EMMatch> value;
//        if (matches.TryGetValue(day, out value))
//        {
//            value.Add(match);
//        }
//        else
//        {
//            matches.Add(day, new List<EMMatch>());
//            matches[day].Add(match);
//        }
//    }

//    private void GenerateCfgCup()
//    {
//        cfgCupData = Utility.Clone(LuaManager.Instance.GetCup(cupID));
//    }

//    private void GenerateCfgCupPhase()
//    {
//        cfgCupPhaseData = new Dictionary<int, LuaManager.CfgCupPhase>();
//        foreach (var g in cfgCupData.phase)
//        {
//            foreach (var p in g)
//            {
//                cfgCupPhaseData.Add(p, Utility.Clone(LuaManager.Instance.GetCupPhase(p)));
//            }
//        }
//    }

//    public void GenerateCfgData()
//    {
//        GenerateCfgCup();
//        GenerateCfgCupPhase();
//    }

//    public void AddTeam(int team, int phase, int group)
//    {
//        phases[phase]._group[group]._team.Add(new EMCupPhaseTeam(team, 0));
//    }

//    public int GetMatchTeam(List<int> param)
//    {
//        foreach (var p in phases)
//        {
//            foreach (var g in p._group)
//            {
//                foreach (var matches in g._match)
//                {
//                    foreach (var m in matches)
//                    {
//                        if (m._matchId == param[0] && m.IsEnd)
//                        {
//                            if (m.Result.scroe[0] > m.Result.scroe[1])
//                            {
//                                if (param[1] == 0) return m.Team1Id;
//                                else return m.Team2Id;
//                            }
//                            else
//                            {
//                                if (param[1] == 0) return m.Team2Id;
//                                else return m.Team1Id;
//                            }
//                        }
//                    }
//                }
//            }
//        }

//        return 0;
//    }

//    public List<EMMatch> GetTodayMatches(DateTime today)
//    {
//        if (matches.ContainsKey(today.DayOfYear))
//        {
//            return matches[today.DayOfYear];
//        }

//        return new List<EMMatch>();
//    }

//    public EMMatch GetMatchByID(int id)
//    {
//        foreach (var m in matches)
//        {
//            foreach (var item in m.Value)
//            {
//                if (item._matchId == id)
//                    return item;
//            }
//        }

//        return null;
//    }

//    public bool PhaseFinished(int phaseIndex)
//    {
//        if (phaseIndex >= phases.Count)
//            return false;

//        foreach (var group in phases[phaseIndex]._group)
//        {
//            foreach (var item in group._match)
//            {
//                foreach (var m in item)
//                {
//                    if (!m.IsEnd)
//                        return false;
//                }
//            }
//        }

//        return true;
//    }

//    public int GetPhaseIndex(DateTime time, out bool createNextPhase)
//    {
//        int now = time.DayOfYear;
//        createNextPhase = false;

//        LuaManager.CfgCup cfgCup = Const;
//        int date = cfgCup.date + 1;

//        for (int i = 0; i < cfgCup.phase.Count; i++)
//        {
//            int max = 0;
//            for (int j = 0; j < cfgCup.phase[i].Length; j++)
//            {
//                LuaManager.CfgCupPhase cfgPhase = PhaseConst(cfgCup.phase[i][j]);
//                if (cfgPhase.roundDay[cfgPhase.roundDay.Length - 1] > max)
//                    max = cfgPhase.roundDay[cfgPhase.roundDay.Length - 1];
//            }

//            date = date + max;
//            if (now <= date)
//            {
//                if (now == date) //阶段最后一�? 
//                {
//                    if (cfgCup.phase.Count > i + 1) //仍有后续阶段
//                    {
//                        createNextPhase = true;
//                    }
//                }
//                return i;
//            }
//            date++;
//        }

//        return -1;
//    }

//    public int GetMyCupRank()
//    {
//        int myTeamID = GameManager.Instance._game.GetPlayerTeam()._data.id;
//        for (int i = 0; i < GetCupTeamRanks().Count; i++)
//        {
//            if (GetCupTeamRanks()[i] == myTeamID)
//                return i + 1;
//        }

//        //未进入最后一轮
//        int rank = int.MaxValue;
//        int round = phases.Count - 2;
//        while (round >= 0)
//        {
//            List<int> teams = new List<int>();
//            foreach (var group in phases[round]._group)
//            {
//                foreach (var t in group._team)
//                {
//                    teams.Add(t._teamId);
//                }
//            }
//            if (teams.Contains(myTeamID))
//            {
//                rank = teams.Count;
//                break;
//            }
//            round--;
//        }
//        return rank;
//    }

//    public List<int> GetCupTeamRanks()
//    {
//        List<EMCupPhaseTeam> finalPhaseTeams = new List<EMCupPhaseTeam>();

//        if (phases == null || phases.Count == 0)
//        {
//            Utility.LogError("phases worry.");
//        }

//        for (int i = 0; i < phases[phases.Count - 1]._group.Count; i++)
//        {
//            finalPhaseTeams.AddRange(phases[phases.Count - 1]._group[i]._team);
//        }
//        finalPhaseTeams.Sort((x, y) =>
//        {
//            if (y._score != x._score)
//                return y._score.CompareTo(x._score);
//            else
//            {
//                return y._kda.CompareTo(x._kda);
//            }
//        });
//        List<int> teamsID = new List<int>();
//        for (int i = 0; i < finalPhaseTeams.Count; i++)
//        {
//            teamsID.Add(finalPhaseTeams[i]._teamId);
//        }

//        int round = phases.Count - 2;
//        while (round >= 0)
//        {
//            foreach (var group in phases[round]._group)
//            {
//                foreach (var t in group._team)
//                {
//                    if (!teamsID.Contains(t._teamId))
//                        teamsID.Add(t._teamId);
//                }
//            }
//            round--;
//        }

//        return teamsID;
//    }

//    public void CupFinish(DateTime date)
//    {
//        if (!finished && date.DayOfYear == day + time)
//        {
//            foreach (var m in matches[day + time])
//            {
//                if (!m.IsEnd)
//                    return;
//            }

//            finished = true;

//            LuaManager.CfgCup cfgCup = Const;

//            //世界级杯赛结束时重置AI战队选手士气
//            if (cfgCup.type == EMCupType.WORLD)
//            {
//                foreach (var group in phases[0]._group)
//                {
//                    foreach (var team in group._team)
//                    {
//                        EMTeam t = GameManager.Instance._game.GetTeam(team._teamId);
//                        if (!t.IsPlayerTeam())
//                        {
//                            for (int i = 0; i < 5; i++)
//                            {
//                                if (i < t._data.members.Count)
//                                {
//                                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(t._data.members[i]);
//                                    if (null != member)
//                                        member.ResetMorale();
//                                }
//                            }
//                        }
//                    }
//                }
//            }

//            //计算排名
//            int rank = int.MaxValue;
//            List<EMCupPhaseTeam> finalPhaseTeams = new List<EMCupPhaseTeam>();
//            for (int i = 0; i < phases[phases.Count - 1]._group.Count; i++)
//            {
//                finalPhaseTeams.AddRange(phases[phases.Count - 1]._group[i]._team);
//            }

//            finalPhaseTeams.Sort((x, y) =>
//            {
//                if (y._score != x._score)
//                    return y._score.CompareTo(x._score);
//                else
//                {
//                    return y._kda.CompareTo(x._kda);
//                }
//            });

//            lastFinalPhaseRank = new List<int>();
//            for (int i = 0; i < finalPhaseTeams.Count; i++)
//            {
//                lastFinalPhaseRank.Add(finalPhaseTeams[i]._teamId);
//            }

//            if (!playerJoin)
//            {
//                return;
//            }

//            int playerTeam = GameManager.Instance._game.GetPlayerTeam()._data.id;
//            if (null != finalPhaseTeams.Find((t) => { return t._teamId == playerTeam; }))
//            {
//                for (int i = 0; i < finalPhaseTeams.Count; i++)
//                {
//                    if (finalPhaseTeams[i]._teamId == playerTeam)
//                    {
//                        rank = i + 1;
//                        break;
//                    }
//                }
//            }
//            else
//            {
//                //未进入最后一轮
//                int round = phases.Count - 2;
//                while (round >= 0)
//                {
//                    List<int> teams = new List<int>();
//                    foreach (var group in phases[round]._group)
//                    {
//                        foreach (var t in group._team)
//                        {
//                            teams.Add(t._teamId);
//                        }
//                    }
//                    if (teams.Contains(playerTeam))
//                    {
//                        rank = teams.Count;
//                        break;
//                    }
//                    round--;
//                }
//            }

//            if (rank == 4)
//            {
//                if (PhaseConst(cfgCup.phase[cfgCup.phase.Count - 1][0]).type == EMCupCompetitionType.KnockOut) //淘汰赛记录的不是第三名而是四强
//                {
//                    rank = 3;
//                }
//            }

//            //记录杯赛历史
//            if (history._data == null)
//                history._data = new List<EMCupHistoryDetail>();
//            history._data.Add(new EMCupHistoryDetail(date, rank));

//            //TODO 结算联赛奖励 邮件？？�?

//            //杯赛积分
//            //GameManager.Instance._game._finance.CupPoints += LuaManager.Instance.GetCupScore(cfgCup.type, rank);

//            //结算赞助积分
//            GameManager.Instance._game.AddCupSponsorScore(LuaManager.Instance.GetCupSponsorScore(cfgCup.type, rank));

//            //结算杯赛赞助
//            GameManager.Instance._game._sponsorManager.ReduceSponsorTime(this, rank);

//            if (this.Const.id == 38 && rank == 1)
//            {
//                GameManager.Instance._achivementManager_Wegame.MakeAchievement(EMAchivementManager_Wegame.StatType.moba_world_champion.ToString());
//                GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement001");
//                GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement009");
//            }
//            else if (this.Const.id == 1038 && rank == 1)
//            {
//                GameManager.Instance._achivementManager_Wegame.MakeAchievement(EMAchivementManager_Wegame.StatType.fps_world_champion.ToString());
//                GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement001");
//                GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement009");
//            }
//            else if (this.Const.id == 37 && rank == 1)
//            {
//                GameManager.Instance._achivementManager_Wegame.MakeAchievement(EMAchivementManager_Wegame.StatType.moba_mid_season_champion.ToString());
//                GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement001");
//            }
//            else if (this.Const.id == 1037 && rank == 1)
//            {
//                GameManager.Instance._achivementManager_Wegame.MakeAchievement(EMAchivementManager_Wegame.StatType.fps_mid_season_champion.ToString());
//                GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement001");
//            }



//            //结算选手有关杯赛数据
//            foreach (var m in GameManager.Instance._game.GetPlayerTeam()._data.members)
//            {
//                EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
//                if (null != member)
//                {
//                    ///突破数据
//                    //在接下来的比赛中,获得{0:S}级杯赛{1:S}前{2:S}名
//                    if (member.upgradeData.claim == EMTeamMemberClaimID.ToGetCupRank || member.upgradeData.claim == EMTeamMemberClaimID.ToGetCupRankTimes)
//                    {
//                        int level = Convert.ToInt32(member.upgradeData.claimRequest[0]);
//                        int cupid = Convert.ToInt32(member.upgradeData.claimRequest[1]);
//                        int tragetRank = Convert.ToInt32(member.upgradeData.claimRequest[2]);

//                        if (cupid == 0 && (int)Const.type >= level && rank <= tragetRank)
//                        {
//                            if (member.upgradeData.claimParam.Count == 0)
//                                member.upgradeData.claimParam.Add(0);
//                            member.upgradeData.claimParam[0] += 1;
//                        }
//                        else if (cupid == cupID)
//                        {
//                            if (rank <= tragetRank)
//                            {
//                                if (member.upgradeData.claimParam.Count == 0)
//                                    member.upgradeData.claimParam.Add(0);
//                                member.upgradeData.claimParam[0] += 1;
//                            }
//                        }
//                    }

//                }
//            }
//        }
//    }

//    public List<int> GetCupFinalBestFive()
//    {
//        List<EMCupPhaseTeam> finalPhaseTeams = new List<EMCupPhaseTeam>();

//        if (phases == null || phases.Count == 0)
//        {
//            Utility.LogError("phases worry.");
//        }

//        for (int i = 0; i < phases[phases.Count - 1]._group.Count; i++)
//        {
//            finalPhaseTeams.AddRange(phases[phases.Count - 1]._group[i]._team);
//        }
//        finalPhaseTeams.Sort((x, y) =>
//        {
//            if (y._score != x._score)
//                return y._score.CompareTo(x._score);
//            else
//            {
//                return y._kda.CompareTo(x._kda);
//            }
//        });

//        if (finalPhaseTeams.Count < 2)
//        {
//            Utility.LogError("finalPhaseTeams less than 2.");
//        }

//        EMTeam team1 = GameManager.Instance._game.GetTeam(finalPhaseTeams[0]._teamId);
//        EMTeam team2 = GameManager.Instance._game.GetTeam(finalPhaseTeams[1]._teamId);

//        List<int> result = new List<int>();
//        System.Random random = new System.Random(seed);
//        for (int i = 0; i < 5; i++)
//        {
//            List<int> best = new List<int>();
//            if (team1._data.members.Count > i)
//                best.Add(team1._data.members[i]);
//            if (team2._data.members.Count > i)
//                best.Add(team2._data.members[i]);
//            result.Add(best[Utility.Random(random, 0, best.Count)]);
//        }
//        return result;
//    }

//    public List<int> GetFinalPhaseTeams()
//    {
//        List<EMCupPhaseTeam> finalPhaseTeams = new List<EMCupPhaseTeam>();

//        if (phases == null || phases.Count == 0)
//        {
//            Utility.LogError(this.cfgCupData.name + "phases.Count==0 or null");
//        }

//        for (int i = 0; i < phases[phases.Count - 1]._group.Count; i++)
//        {
//            finalPhaseTeams.AddRange(phases[phases.Count - 1]._group[i]._team);
//        }
//        finalPhaseTeams.Sort((x, y) =>
//        {
//            if (y._score != x._score)
//                return y._score.CompareTo(x._score);
//            else
//            {
//                return y._kda.CompareTo(x._kda);
//            }
//        });

//        List<int> rank = new List<int>();
//        for (int i = 0; i < 3; i++)
//        {
//            rank.Add(finalPhaseTeams[i]._teamId);
//        }
//        return rank;
//    }

//    public List<int> GetMatchRoundIndex(EMMatch match)
//    {
//        List<int> result = new List<int>();
//        for (int phase = 0; phase < phases.Count; phase++)
//        {
//            for (int group = 0; group < phases[phase]._group.Count; group++)
//            {
//                for (int round = 0; round < phases[phase]._group[group]._match.Count; round++)
//                {
//                    foreach (var m in phases[phase]._group[group]._match[round])
//                    {
//                        if (m._matchId == match._matchId)
//                        {
//                            result = new List<int>() { phase, group, round };
//                            break;
//                        }
//                    }
//                }
//            }
//        }
//        return result;
//    }

//    public string GetMatchRoundIndexStr(EMMatch match)
//    {
//        string result = "";

//        for (int phase = 0; phase < phases.Count; phase++)
//        {
//            for (int group = 0; group < phases[phase]._group.Count; group++)
//            {
//                for (int round = 0; round < phases[phase]._group[group]._match.Count; round++)
//                {
//                    foreach (var m in phases[phase]._group[group]._match[round])
//                    {
//                        if (m._matchId == match._matchId)
//                        {
//                            LuaManager.CfgCup cfgCup = Const;
//                            LuaManager.CfgCupPhase cfgCupPhase = PhaseConst(cfgCup.phase[phase][group]);
//                            result += Language.Instance.GetText(cfgCup.phaseName[phase]);
//                            if (phases[phase]._group.Count > 1)
//                            {
//                                if (string.IsNullOrEmpty(cfgCupPhase.groupName))
//                                    result += "\t" + Language.Instance.GetText("STRINGS.UI.CHAMPION.GROUP" + group);
//                                else
//                                    result += "\t" + Language.Instance.GetText(cfgCupPhase.groupName);
//                            }
//                            switch (cfgCupPhase.type)
//                            {
//                                case EMCupCompetitionType.RoundRobin:
//                                case EMCupCompetitionType.RoundRobinBO2:
//                                    result += "\t" + string.Format(Language.Instance.GetText("STRINGS.UI.SPONSOR.CUPROUND"), (round + 1).ToString());
//                                    break;
//                                case EMCupCompetitionType.KnockOut:
//                                    result += "\t" + string.Format(Language.Instance.GetText("STRINGS.UI.CHAMPION.ROUND1_" + phases[phase]._group[group]._team.Count / (round + 1)));
//                                    break;
//                                case EMCupCompetitionType.DET:
//                                case EMCupCompetitionType.TIDET:
//                                    bool isWinner = false;
//                                    for (int win = 0; win < phases[phase]._group[group]._commonMatch.Count; win++)
//                                    {
//                                        foreach (var mm in phases[phase]._group[group]._commonMatch[win])
//                                        {
//                                            if (match._matchId == mm._matchId)
//                                            {
//                                                if (cfgCupPhase.type == EMCupCompetitionType.DET)
//                                                    result += "\t" + string.Format(Language.Instance.GetText("STRINGS.UI.CHAMPION.ROUND1_" + phases[phase]._group[group]._team.Count / (round + 1)));
//                                                else
//                                                    result += "\t" + string.Format(Language.Instance.GetText("STRINGS.UI.CHAMPION.ROUND1_" + phases[phase]._group[group]._team.Count / 2 / (round + 1)));
//                                                isWinner = true;
//                                                break;
//                                            }
//                                        }
//                                    }
//                                    if (!isWinner)
//                                    {
//                                        for (int loser = 0; loser < phases[phase]._group[group]._loserMatch.Count; loser++)
//                                        {
//                                            foreach (var mm in phases[phase]._group[group]._loserMatch[loser])
//                                            {
//                                                if (match._matchId == mm._matchId)
//                                                {
//                                                    result += "\t" + string.Format(Language.Instance.GetText("STRINGS.CHAMPION.CUPLOSER" + (round + 1)));
//                                                    isWinner = true;
//                                                    break;
//                                                }
//                                            }
//                                        }
//                                    }
//                                    break;
//                            }
//                            return result;
//                        }
//                    }
//                }
//            }
//        }

//        return result;
//    }

//    public float GetTeamPhaseKDA(int phase, int group, int teamID)
//    {
//        float result = 0;

//        foreach (var matches in phases[phase]._group[group]._match)
//        {
//            foreach (var match in matches)
//            {
//                if (null != match.Result && match.Team1Id == teamID)
//                {
//                    result += match.Result.team1.Sum((x) => (x.rating));
//                }
//            }
//        }

//        return result;
//    }

//    public static EMCup GetCup(int cupID)
//    {
//        if (null != GameManager.Instance._game._cup)
//        {
//            foreach (var c in GameManager.Instance._game._cup)
//            {
//                if (c.cupID == cupID)
//                    return c;
//            }
//        }

//        return null;
//    }

//    public static List<EMCup> GenerateCup(EMGameType game)
//    {
//        List<EMCup> cups = new List<EMCup>();

//        if (!GameManager.Instance._simCup)
//            return cups;

//        foreach (var c in LuaManager.Instance._cfgCup)
//        {
//            if (c.phase.Count <= 0)
//            {
//                Utility.LogError(c.id + " cup doesn't have any phase !!! (GenerateCup)");
//                continue;
//            }

//            if (c.game == game)
//            {
//                int now = c.date + 1;
//                int end = c.date + c.phase.Count - 1;
//                List<int> days = new List<int>();
//                for (int i = 0; i < c.phase.Count; i++)
//                {
//                    if (i != 0)
//                    {
//                        now++;
//                    }
//                    if (c.phase[i].Length == 1)
//                    {
//                        LuaManager.CfgCupPhase p = LuaManager.Instance.GetCupPhase(c.phase[i][0]);
//                        end += p.roundDay[p.roundDay.Length - 1];
//                        int first = now;
//                        for (int j = 0; j < p.roundDay.Length; j++)
//                        {
//                            if (j == 0)
//                            {
//                                now += first + p.roundDay[j] - now;
//                                days.Add(now);
//                            }
//                            else
//                            {
//                                if (p.roundDay[j] > p.roundDay[j - 1])
//                                {
//                                    now += first + p.roundDay[j] - now;
//                                    days.Add(now);
//                                }
//                            }
//                        }
//                    }
//                    else
//                    {
//                        int t = 0;
//                        int first = now;
//                        for (int j = 0; j < c.phase[i].Length; j++)
//                        {
//                            LuaManager.CfgCupPhase p = LuaManager.Instance.GetCupPhase(c.phase[i][j]);
//                            if (p.roundDay[p.roundDay.Length - 1] > t)
//                                t = p.roundDay[p.roundDay.Length - 1];

//                            for (int k = 0; k < p.roundDay.Length; k++)
//                            {
//                                if (k == 0)
//                                {
//                                    now += first + p.roundDay[k] - now;
//                                    if (!days.Contains(now))
//                                        days.Add(now);
//                                }
//                                else
//                                {
//                                    if (p.roundDay[k] > p.roundDay[k - 1])
//                                    {
//                                        now += first + p.roundDay[k] - now;
//                                        if (!days.Contains(now))
//                                            days.Add(now);
//                                    }
//                                }
//                            }
//                        }
//                        end += t;
//                    }
//                }
//                EMCup cup = new EMCup(c.date + 1, end + 1, c.id, c.game);
//                cups.Add(cup);
//                for (int i = 0; i < days.Count; i++)
//                {
//                    cup.matchDays.Add(days[i]);
//                }
//            }
//        }

//        return cups;
//    }
//}