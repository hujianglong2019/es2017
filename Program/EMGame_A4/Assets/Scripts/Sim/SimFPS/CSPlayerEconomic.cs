using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;


 

public partial class CSPlayer
{
    public void ResetECO()
    {
        _playerGameStat.ResetMoney();
    }

    public void WinRound()
    {
        //ct 拆除C4：加$3,500，拆除者额外加$300。
        if (_team._side == CSTeamSide.CT)
        {
            if (_team._game._stat._c4Defused)
            {
                _playerGameStat.money += CSGameCfg._defuseC4Money;
                return;
            }
        }
        //t C4爆炸胜利：加$3,500，安装C4者额外加$300；
        else if (_team._game._stat._c4Installed && _team._game._stat._c4Exploded)
        {
            _playerGameStat.money += CSGameCfg._explodeC4Money;
            return;
        }

        //全部击杀赢
        if (_team._roundStatistics._kills == 5)
            _playerGameStat.money += CSGameCfg._killAllMoney;
        else //超时获胜
            _playerGameStat.money += CSGameCfg._killAllMoney;
    }

    public void LoseRound()
    {
        // T 若保枪，则保枪者在下一局不再得到金钱奖励。
        if (!_team._game._stat._c4Defused && _team._side == CSTeamSide.T && _playerRoundStat.CurrentHp > 0)
        {
            return;
        }

        //T  如果失败,当局下了包则额外+800
        if (_team._side == CSTeamSide.T)
        {
            if (_team._game._stat._c4Installed && _team._game._stat._c4Defused)
                _playerGameStat.money += CSGameCfg._installC4ButFaildMoney;
        }


        /*连续失败情况：从第一局开始加$1,400，依次每局增加$500到$3,400止。
        * 例如，第一局输掉后，第二局有$1,400，若不购买任何武器，输掉第二局，增加$1,900，即第三局开始一共有$3,300，如此类推，
        * 所以一般输掉手枪局会经历两盘ECO，若ECO没有起任何武器和安装C4，
        * 则第四局将拥有$1,400 +$1,900 +$2,400 =$5,700，能够起全装备。
        */
        if (_team._gameStatistics._loseRoundTimes < CSGameCfg._loseMoney.Length)
        {
            _playerGameStat.money += CSGameCfg._loseMoney[_team._gameStatistics._loseRoundTimes];
        }
        else
        {
            _playerGameStat.money += CSGameCfg._loseMoney[CSGameCfg._loseMoney.Length - 1];
        }
    }

    public void DefuseC4()
    {
        _game.C4Defused();
        _playerGameStat.money += CSGameCfg._defuseC4MoneyWho;
        _playerRoundStat._defuseC4 = true;
    }

    public void InstallC4(CSMapTileName type)
    {
        _game.C4Installed();
        
        _game._stat._c4InstallSite = _playerRoundStat._targetC4Site;
        _game._stat._c4ExplodeLeftTime = CSGameCfg._c4ExplodeTime;

        _playerGameStat.money += CSGameCfg._installC4MoneyWho;
        _playerRoundStat._installC4 = true;

        CSGameManager.Instance.RecordC4Install(_team._index, _index, type);
    }

    public void HaveC4(bool c4have, CSMapTile c4Site)
    {
        _playerRoundStat._haveC4 = c4have;
        _playerRoundStat._targetC4Site = c4Site;
    }

    //计算 金钱 加 装备的价值
    public int GetTotalMoney()
    {
        int total = _playerGameStat.money;

        if (PrimaryWeapon != EMWeapon.NONE)
        {
            total += CSWeapon.GetWeaponCost(PrimaryWeapon, _team._side);
        }

        if (SecondaryWeapon != EMWeapon.NONE)
        {
            total += CSWeapon.GetWeaponCost(SecondaryWeapon, _team._side);
        }

        foreach (var g in _gearAndGrenade)
        {
            for (int i = 0; i < g.Value; i++)
                total += CSWeapon.GetWeaponCost(g.Key, _team._side);
        }

        return total;
    }

    public int GetCanUseMoney()
    {
        if (_team._roundEcoType == CSRoundEcoType.eco)
        {
            int index = 0;
            if (_team._gameStatistics._winRoundTimes == 0)
            {
                index = _team._gameStatistics._loseRoundTimes;
                if (index > CSGameCfg._loseMoney.Length - 1) index = CSGameCfg._loseMoney.Length - 1;
            }
            int nextLostMoney = CSGameCfg._loseMoney[index];
            int m = _playerGameStat.money + nextLostMoney - _team._fullBuyAverageMoney[(int)_team._side];
            return m;
        }

        return _playerGameStat.money;
    }
 
}