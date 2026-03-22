using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using UnityStandardAssets.ImageEffects;

public class CSGameStat
{
    public enum RoundWin
    {
        win_ct_defuse,
        win_ct_kill,
        win_ct_time,
        win_t_bomb,
        win_t_kill,
        none
    }

    public bool _c4Installed;//是否安包
    public CSMapTile _c4InstallSite;//安包位置
    public bool _c4Defused;//是否拆包
    public int  _c4DefusedPlayerIndex = -1; //-1 nobody 0-4 ct index
    public bool _c4Defusing;//是否在拆包
    public bool _c4Exploded;//是否爆炸
    public int  _c4ExplodeLeftTime;//爆炸剩余时间
    public bool _firstFire;//全场第一枪


    public int _overTimeTimes;//加时次数
    public int _currentRound;//当前第几局
    public int _currentRountTime;//当前局 剩余时间

    public int _totalRoundCount;//当前总共要打几局
    public int _roundCount; //局数统计

    public List<RoundWin> _winHistory = new List<RoundWin>();//过往局统计


    public int FakeCurrentRountTime
    {
        get
        {
            return (int)(_currentRountTime * (115f / CSGameCfg._roundTime));
        }
    }

    public void GameInit(int totolRound)
    {
        _totalRoundCount = totolRound;
        _currentRound = 0;
        _roundCount = 0;
        _winHistory = new List<RoundWin>();
        RoundInit();
    }

    public void GameInitOverTime(int totolRound)
    {
        _totalRoundCount = totolRound;
        _currentRound = 0;
        RoundInit();
    }

    public void RoundInit()
    {
        _c4Installed = false;
        _c4Defused = false;
        _c4Defusing = false;
        _c4Exploded = false;
        _c4DefusedPlayerIndex = -1;
        _currentRountTime = CSGameCfg._roundTime;
        _c4ExplodeLeftTime = CSGameCfg._c4ExplodeTime;
    }

}
 
public static class CSGameCfg
{
    public static int _totalRound = 30;
    public static int _totalOvertimeRound = 6;
    public static int _roundTime = 230;
    public static int _c4ExplodeTime = 80;

    public static int _c4InstallTime = 3;
    public static int _c4DefuseTime = 10;
    public static int _c4DefuseTimeWithKit = 5;

    public static int _maxMoney = 16000;
    public static int[] _loseMoney = new int[5] { 1400, 1900, 2400, 2900, 3400 };
    public static int _killAllMoney = 3250;
    public static int _killMoney = 300;

    public static int _defuseC4Money = 3500;
    public static int _defuseC4MoneyWho = 300;

    public static int _installC4ButFaildMoney = 800;
    public static int _explodeC4Money = 3500;
    public static int _installC4MoneyWho = 300;

    public static int _baseHp = 100;
    public static int _baseArmor = 100;
}

public class CSGame {

    public System.Random _random;
    public CSMap _map;
    public CSTeam[] _teams;
    public CSGameStat _stat;
    public bool _roundInit;
    public bool _bTestMode;

    /// <summary>
    /// 比赛初始化
    /// </summary>
    /// <param name="team1"></param>
    /// <param name="players1"></param>
    /// <param name="team2"></param>
    /// <param name="players2"></param>
    public void GameInit(CSMap map, EMTeam team1,EMTeamMember[] players1, EMTeam team2, EMTeamMember[] players2)
    {
#if UNITY_EDITOR
        _random = new System.Random(0);
#else 
        _random = new System.Random();
#endif

        _stat = new CSGameStat();
        _stat.GameInit(CSGameCfg._totalRound);

        _map = map;
        _map.Init();

        _teams = new CSTeam[2];
        _teams[0] = new CSTeam();
        _teams[0].GameInit(this, 0, CSTeamSide.CT, team1, players1, _map);
        _teams[1] = new CSTeam();
        _teams[1].GameInit(this, 1, CSTeamSide.T, team2, players2, _map);

        _roundInit = false;
    }


    /// <summary>
    /// 需要加时赛
    /// </summary>
    /// <returns></returns>
    public bool NeedOverTimeGame()
    {
        if (_stat._currentRound == _stat._totalRoundCount)
        {
            return true;
        }
        return false;
    }

    /// <summary>
    /// 加时赛初始化
    /// </summary>
    public void OverTimeGameInit()
    {
        _stat.GameInitOverTime(CSGameCfg._totalOvertimeRound);
        _stat._overTimeTimes++;

        _teams[0].GameInitOverTime();
        _teams[1].GameInitOverTime();
    }


    /// <summary>
    /// 比赛是否结束
    /// </summary>
    /// <returns></returns>
    public bool IsEnd()
    {
        // any team win the game
        for (int i = 0; i < 2; i++)
        {
            if (_teams[i]._gameStatistics._winRound > _stat._totalRoundCount / 2)
            {
                return true;
            }
        }

        return false;
    }

    public void End()
    {
        RecordResult();
    }

    /// <summary>
    /// 单局初始化 传入
    /// </summary>
    public void RoundInitTestMode( CSTeamTactic t_tactic, CSTeamTactic ct_tactic)
    {
        RoundInit();

        for (int i = 0; i < 2; i++)
        {
            _teams[i].RoundInitTactic(t_tactic, ct_tactic);
        }

        _bTestMode = true;
    }


    /// <summary>
    /// 单局初始化
    /// </summary>
    public void RoundInit()
    {
#if UNITY_EDITOR
        //_random = new System.Random();
        //OverTimeGameInit();
#endif
        _bTestMode = false;

        //换边后 经济清
        if (_stat._currentRound == _stat._totalRoundCount / 2)
        {
            _teams[0]._side = _teams[0]._sideD;
            _teams[1]._side = _teams[1]._sideD;

            foreach (var p in _teams[0]._players)
            {
                p.ResetECO();
                p.GameInitWeapon();
            }

            foreach (var p in _teams[1]._players)
            {
                p.ResetECO();
                p.GameInitWeapon();
            }
        }

        _stat.RoundInit();

        for (int i = 0; i < 2; i++)
        {
            _teams[i].RoundInit();
        }

        _map.RoundInit();

        _stat._roundCount++;
        _stat._currentRound++;

        _roundInit = true;
    }


    /// <summary>
    /// 单局运行
    /// </summary>
    /// <returns></returns>
    public CSGameStat.RoundWin TickRound()
    {
        if (!_roundInit)
            RoundInit();

        if (_stat._c4Installed)
            _stat._c4ExplodeLeftTime--;
        else _stat._currentRountTime--;

        CSGameStat.RoundWin winType = CheckRoundWin();
        if (winType != CSGameStat.RoundWin.none)
        {
            CSTeamSide winSide = CSTeamSide.CT;
            if (winType == CSGameStat.RoundWin.win_t_bomb || winType == CSGameStat.RoundWin.win_t_kill)
                winSide = CSTeamSide.T;

            for (int i = 0; i < _teams.Length; i++)
            {
                if (_teams[i]._side == winSide)
                {
                    _teams[i].WinRound();
                }
                else _teams[i].LoseRound();

                _teams[i].RoundEnd();
            }

            _stat._winHistory.Add(winType);
            _roundInit = false;
            return winType;
        }


        for (int i = 0; i < _teams.Length; i++)
        {
            CSTeam team = _teams[i];
            team.Tick(_stat._roundCount);
        }

        List<CSPlayer> playerForTick = GetPlayerForTick();
        for (int i = 0; i < playerForTick.Count; i++)
        {
            playerForTick[i].Tick(_stat._roundCount);
        }

        for (int i = 0; i < playerForTick.Count; i++)
        {
            playerForTick[i].TickCombat(_stat._roundCount);
            playerForTick[i].TickRenderMove();
        }

        _map.TicksMap();
        _stat._roundCount++;

        return winType;
    }

    /// <summary>
    /// 需要tick的选手
    /// </summary>
    /// <returns></returns>
    List<CSPlayer> GetPlayerForTick()
    {
        List<CSPlayer> playerForTick = new List<CSPlayer>();

        for (int i = 0; i < _teams.Length; i++)
        {
            CSTeam team = _teams[i];
            for (int j = 0; j < team._players.Length; j++)
            {
                CSPlayer p = team._players[j];
                float w = p.GetResponseSpeed();

                for (int k = 0; k < playerForTick.Count; k++)
                {
                    if (playerForTick[k]._responseSpeed < w)
                    {
                        playerForTick.Insert(k, p);
                        break;
                    }

                    if (k == playerForTick.Count - 1)
                    {
                        playerForTick.Add(p);
                        break;
                    }
                }

                if (playerForTick.Count == 0)
                {
                    playerForTick.Add(p);
                }
            }
        }

        return playerForTick;
    }

    /// <summary>
    /// 检查单局是否结束
    /// </summary>
    /// <returns></returns>
    CSGameStat.RoundWin CheckRoundWin()
    {
        // CT 防守成功
        if (_stat._currentRountTime <= 0 && !_stat._c4Installed)
        {
            return CSGameStat.RoundWin.win_ct_time;
        }

        if (_stat._currentRountTime > 0)
        {
            //单局时间 2：30秒 
            //c4 install 1.defuse 2.explode 3.roundtime no add
            if (_stat._c4Installed)
            {
                if (_stat._c4Defused)
                {
                    return CSGameStat.RoundWin.win_ct_defuse;
                }
                else if (_stat._c4ExplodeLeftTime <= 0)
                {
                    C4Exploded();
                    return CSGameStat.RoundWin.win_t_bomb;
                }
            }

            //kill all enemy
            for (int i = 0; i < _teams.Length; i++)
            {
                if (_teams[i]._roundStatistics._kills == 5)
                {
                    if (_teams[i]._side == CSTeamSide.CT && !_stat._c4Installed)
                    {
                        return CSGameStat.RoundWin.win_ct_kill;
                    }
                    else if (_teams[i]._side == CSTeamSide.T)
                    {
                        return CSGameStat.RoundWin.win_t_kill;
                    }
                }
            }
        }

        return CSGameStat.RoundWin.none;
    }



    /// <summary>
    /// 记录比赛结果
    /// </summary>
    void RecordResult()
    {
        CSTeam csTeam1 = _teams[0];
        CSTeam csTeam2 = _teams[1];

        EMMatch.DMatchResult result;

        EMMatch match = GameManager.Instance._game._currentMatch;
        if (_teams[1]._teamData._data.id == match.Team1Id)
        {
            csTeam1 = _teams[1];
            csTeam2 = _teams[0];
        }
        if (match.Result == null)
        {
            result = new EMMatch.DMatchResult();
            match.Result = result;
            result.scroe = new int[2];
            result.detailScore = new List<int[]>();
        }
        else
        {
            result = match.Result;
        }

        //result.scroe[0] = csTeam1._winRound; // TODO 是获胜局数还是轮数
        //result.scroe[1] = csTeam2._winRound;

        //if(overTime)
        //{
        //    result.scroe[0] += _stat._totalRound / 2 + (_stat._overTimeTimes - 1) * _stat._totalOvertimeRound / 2;
        //    result.scroe[1] += _stat._totalRound / 2 + (_stat._overTimeTimes - 1) * _stat._totalOvertimeRound / 2;
        //}

        int[] detailScore = new int[2];
        result.detailScore.Add(detailScore);
        detailScore[0] = csTeam1._gameStatistics._winRound;
        detailScore[1] = csTeam2._gameStatistics._winRound;

        if (_stat._overTimeTimes>0)
        {
            detailScore[0] += CSGameCfg._totalRound / 2 + (_stat._overTimeTimes - 1) * CSGameCfg._totalOvertimeRound / 2;
            detailScore[1] += CSGameCfg._totalRound / 2 + (_stat._overTimeTimes - 1) * CSGameCfg._totalOvertimeRound / 2;
        }

        if (csTeam1._gameStatistics._winRound > csTeam2._gameStatistics._winRound)
        {
            result.scroe[0]++;
        }
        else
        {
            result.scroe[1]++;
        }

        int old = result.team1.Length;
        Array.Resize(ref result.team1, result.team1.Length + 5);
        Array.Resize(ref result.team2, result.team2.Length + 5);

        for (int i = old; i < old + 5; i++)
        {
            result.team1[i] = new EMMatch.DMatchResultPerson();
            EMMatch.DMatchResultPerson p = result.team1[i];
            p.kill = csTeam1._players[i - old]._playerGameStat.kill;
            p.dead = csTeam1._players[i - old]._playerGameStat.dead;
            p.assist = csTeam1._players[i - old]._playerGameStat.assist;
            p.teamId = csTeam1._teamData._data.id;
            p.teamMemberId = csTeam1._players[i - old]._teamMember._data.id;

            result.team2[i] = new EMMatch.DMatchResultPerson();
            p = result.team2[i];
            p.kill = csTeam2._players[i - old]._playerGameStat.kill;
            p.dead = csTeam2._players[i - old]._playerGameStat.dead;
            p.assist = csTeam2._players[i - old]._playerGameStat.assist;
            p.teamId = csTeam2._teamData._data.id;
            p.teamMemberId = csTeam2._players[i - old]._teamMember._data.id;
        }

        #region 地图经验

        if (result.mapTacticEXP == null)
            result.mapTacticEXP = new Dictionary<int, int>();

        if(!result.mapTacticEXP.ContainsKey(_map._id))
        {
            result.mapTacticEXP.Add(_map._id,0);
        }

        int exp = UnityEngine.Random.Range(200, 2000);
        result.mapTacticEXP[_map._id] += exp;

        GameManager.Instance._game.FpsTacticDevelopManager.AddMapTacticExp(_map._id, exp);

        #endregion

        #region 获胜类型

        if (match._gameSystem == EMCupCompetitionSystem.BO1)
        {
            int abs = detailScore[0] - detailScore[1];
            //大胜
            if (abs >= 8)
            {
                result.winType = EMMatch.WinType.winBig;
            }
            //小胜
            else if (abs <= 3 && abs > 0)
            {
                result.winType = EMMatch.WinType.winSmall;
            }
            //一般胜�?
            else if (abs > 3)
            {
                result.winType = EMMatch.WinType.win;
            }
            else if (abs <= -8)
            {
                result.winType = EMMatch.WinType.loseBig;
            }
            else if (abs < -3)
            {
                result.winType = EMMatch.WinType.loseSmall;
            }
            else
                result.winType = EMMatch.WinType.lose;
        }
        else
        {
            int abs = result.scroe[0] - result.scroe[1];
            if (abs >= 3)
                result.winType = EMMatch.WinType.winBig;
            else if (abs >= 2)
                result.winType = EMMatch.WinType.win;
            else if (abs >= 1)
                result.winType = EMMatch.WinType.winSmall;
            else if (abs <= -3)
                result.winType = EMMatch.WinType.loseBig;
            else if (abs <= -2)
                result.winType = EMMatch.WinType.lose;
            else
                result.winType = EMMatch.WinType.loseSmall;
        }
        #endregion

        match.SimMatch();
    }



    public void C4Defused()
    {
        _stat._c4Defused = true;
    }

    void C4Exploded()
    {
        _stat._c4Exploded = true;

        for (int i = 0; i < _teams.Length; i++)
        {
            CSTeam team = _teams[i];
            for (int j = 0; j < team._players.Length; j++)
            {
                CSPlayer p = team._players[j];
                p.C4Explode();
            }
        }
    }

    public void C4Installed()
    {
        _stat._c4Installed = true;
        for (int i = 0; i < _teams.Length; i++) //下包成功 进入残局
        {
            _teams[i].EnterClutch();
        }
    }
}
