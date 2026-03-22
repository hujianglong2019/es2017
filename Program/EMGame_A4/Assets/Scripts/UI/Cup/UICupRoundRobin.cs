using UnityEngine;
using System.Collections.Generic;

public class UICupRoundRobin : MonoBehaviour
{
    public UIScrollView2 _ranking, _record;
    //public GameObject _noRecord;

    private bool _init;
    private List<EMCup.EMCupPhaseTeam> _teams;
    private List<EMMatch> _matches;

    private bool _finished; //已结束并确定晋升名额
    private bool _finalPhase; //是否是最终阶段
    private int _bonusRank;
    private int _totalCount;
    private int _promotionCount;
    private LuaManager.CfgCupPhase _cfgPhase;
    private EMCup _cup;

    void Init()
    {
        if(!_init)
        {
            _ranking.Init(new UIScrollView2.ItemUpdateDeleget(OnRankingUpdate));
            _record.Init(new UIScrollView2.ItemUpdateDeleget(OnRecordUpdate));
            _init = true;
        }
    }

	public void Show(EMCup cup, int phaseIndex, int groupIndex)
    {
        Init();

        _cup = cup;
        LuaManager.CfgCup cfgCup = cup.Const;
        _cfgPhase = cup.PhaseConst(cfgCup.phase[phaseIndex][groupIndex]);

        _finalPhase = phaseIndex == cfgCup.phase.Count - 1;
        if(cfgCup.bonusRate.Length == 2 || (cfgCup.bonusRate.Length >= 3 && cfgCup.bonusRate[2] == 0))
        {
            _bonusRank = 2;
        }
        else
        {
            _bonusRank = 3;
        }

        _finished = true;
        if (cup.phases.Count > phaseIndex && cup.phases[phaseIndex]._group.Count > groupIndex)
        {
            if (cup.phases[phaseIndex]._group[groupIndex]._match.Count > 0)
            {
                foreach (var matches in cup.phases[phaseIndex]._group[groupIndex]._match)
                {
                    foreach (var m in matches)
                    {
                        if (!m.IsEnd)
                        {
                            _finished = false;
                            break;
                        }
                    }
                    if (!_finished)
                        break;
                }
            }
            else
            {
                _finished = false;
            }
        }

        _totalCount = _cfgPhase.teamCount;
        _promotionCount = _cfgPhase.promotionCount;

        //成绩
        _teams = new List<EMCup.EMCupPhaseTeam>();
        if (cup.phases.Count > phaseIndex)
        {
            for (int i = 0; i < cup.phases[phaseIndex]._group[groupIndex]._team.Count; i++)
            {
                _teams.Add(cup.phases[phaseIndex]._group[groupIndex]._team[i]);
            }
            _teams.Sort((x, y) =>
            {
                if (y._score != x._score)
                    return y._score.CompareTo(x._score);
                else
                {
                    if (y._gameCount != x._gameCount)
                        return x._gameCount.CompareTo(y._gameCount);

                    return y._kda.CompareTo(x._kda);
                }
            });
        }

        while(_teams.Count < _totalCount)
        {
            _teams.Add(new EMCup.EMCupPhaseTeam(0, 0));
        }

        int rounds = _cfgPhase.rounds > 0 ? _cfgPhase.rounds : 1;
        int matchCount = (_totalCount - 1) * ((_totalCount + 1) / 2) * rounds;

        //记录
        _matches = new List<EMMatch>();
        if (phaseIndex < cup.phases.Count && groupIndex < cup.phases[phaseIndex]._group.Count)
        {
            for (int i = 0; i < cup.phases[phaseIndex]._group[groupIndex]._match.Count; i++)
            {
                for (int j = 0; j < cup.phases[phaseIndex]._group[groupIndex]._match[i].Count; j++)
                {
                    EMMatch m = cup.phases[phaseIndex]._group[groupIndex]._match[i][j];
                    _matches.Add(m);
                }
            }
        }

        if(_matches.Count < matchCount) //生成空白赛程
        {
            List<EMMatch> empty = GetEmptyMatches(cfgCup, _cfgPhase, phaseIndex, rounds, _totalCount);
            _matches.AddRange(empty.GetRange(_matches.Count, matchCount - _matches.Count));
        }

        _ranking.Reload(_teams.Count);
        _record.Reload(_matches.Count);
        //_noRecord.SetActive(_matches.Count == 0);
    }

    bool OnRankingUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _teams.Count)
            return false;

        item.GetComponent<UICupRoundRobinTeamItem>().Show(_teams[index], index + 1, _finished, index < _promotionCount, _finalPhase, _bonusRank);

        return true;
    }

    bool OnRecordUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _matches.Count)
            return false;

        item.GetComponent<UICupRoundRobinRecordItem>().Show(index, _matches[index], _cfgPhase);

        return true;
    }

    List<EMMatch> GetEmptyMatches(LuaManager.CfgCup cfgCup, LuaManager.CfgCupPhase cfgCupPhase, int phaseIndex, int rounds, int teamCount)
    {
        List<EMMatch> result = new List<EMMatch>();
        int startDate = cfgCup.date + 1;
        if (phaseIndex > 0)
        {
            for (int j = 0; j < phaseIndex; j++)
            {
                int maxDay = 0;
                for (int k = 0; k < cfgCup.phase[j].Length; k++)
                {
                    LuaManager.CfgCupPhase cfgP = _cup.PhaseConst(cfgCup.phase[j][k]);
                    if (cfgP.roundDay[cfgP.roundDay.Length - 1] > maxDay)
                        maxDay = cfgP.roundDay[cfgP.roundDay.Length - 1];
                }
                startDate += maxDay;
            }
        }

        for (int loopIndex = 0; loopIndex < rounds; loopIndex++)
        {
            int n, m, team1, team2;
            n = teamCount;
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
                        team1 = 0;
                        team2 = 0;
                    }
                    else
                    {
                        team1 = 0;
                        team2 = 0;
                    }
                    EMMatch match = new EMMatch();
                    match._date = new System.DateTime(GameManager.Instance._game.CurrentDate.Year, 1, 1);
                    match._date = match._date.AddDays(startDate + cfgCupPhase.roundDay[loopIndex * (n - 1) + loop - 1] - 1);
                    result.Add(match);
                }
                else if (index > 1 && index <= m / 2)
                {
                    if (b > 1) b--;
                    else b = m - 1;
                    team1 = 0;
                    team2 = 0;
                    EMMatch match = new EMMatch();
                    match._date = new System.DateTime(GameManager.Instance._game.CurrentDate.Year, 1, 1);
                    match._date = match._date.AddDays(startDate + cfgCupPhase.roundDay[loopIndex * (n - 1) + loop - 1] - 1);
                    result.Add(match);
                }

                index++;
                a++;
            }
        }
        return result;
    }
}
