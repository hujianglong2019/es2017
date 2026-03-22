using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;


/// <summary>
/// 选手数据统计
/// </summary>
public class CSPlayerStatistics
{
    public int _killOne; //1杀次数
    public int _killTwo; //2杀次数
    public int _killThree; //3杀次数
    public int _killFour; //4杀次数
    public int _killFive; //5杀次数
    public int _firstKill; //首杀次数
    public int _kill; //击杀数
    public int _assist; //助攻次数
    public int _dead; //死亡次数
    public Dictionary<EMWeapon, int> _weaponKill; //各枪械击杀
    public int _fire; //开枪次数
    public int _hit; //命中次数
    public int _awpFire; //狙击枪开枪次数
    public int _awpHit; //狙击枪命中次数
    public int _critKill; //爆头击杀数
    public float _allDamage; //总伤害
    public int _allSpend; //总花费

    public CSPlayerStatistics()
    {
        _killOne = 0;
        _killTwo = 0;
        _killThree = 0;
        _killFour = 0;
        _killFive = 0;
        _firstKill = 0;
        _kill = 0;
        _assist = 0;
        _dead = 0;
        _weaponKill = new Dictionary<EMWeapon, int>();
        _fire = 0;
        _hit = 0;
        _awpFire = 0;
        _awpHit = 0;
        _critKill = 0;
        _allDamage = 0;
        _allSpend = 0;
    }

    public void AddWeaponKill(EMWeapon weapon)
    {
        if (_weaponKill.ContainsKey(weapon))
        {
            _weaponKill[weapon]++;
        }
        else
        {
            _weaponKill.Add(weapon, 1);
        }
    }

    public float GetRating(CSGame game)
    {
        float KillRating = _kill / (float)game._stat._roundCount;
        float SurvivalRating = (game._stat._roundCount - _dead) / (float)game._stat._roundCount;
        float RMKRating = (1 * _killOne + 4 * _killTwo + 9 * _killThree + 16 * _killFour + 25 * _killFive) / (float)game._stat._roundCount;
        return (KillRating + 0.7f * SurvivalRating + RMKRating) / 2.7f; //Rating = (KillRating + 0.7*SurvivalRating + RoundsWithMultipleKillsRating)/2.7
    }

    public float GetAverageDamage(CSGame game)
    {
        if (_allDamage == 0) return 0;
        return _allDamage / game._stat._roundCount;
    }

    public float GetCritRate()
    {
        if (_kill == 0) return 0;
        return (float)_critKill / _kill;
    }

    public float GetHitRate()
    {
        if (_fire == 0) return 0;
        return (float)_hit / _fire;
    }

    public float GetAWPHitRate()
    {
        if (_awpFire == 0) return 0;
        return (float)_awpHit / _awpFire;
    }
}

/// <summary>
/// 整场数据
/// </summary>
public class CSPlayerGameStat
{
    private int _money;
    public int money
    {
        get { return _money; }
        set
        {
            //上限16000
            if (value >= CSGameCfg._maxMoney)
                _money = CSGameCfg._maxMoney;
            else if (value <= 0)
                _money = 0;
            else _money = value;

            if (null != _statChangeEvent)
            {
                _statChangeEvent();
            }
        }
    }

    private int _spendMoney;
    public int spendMoney
    {
        get { return _spendMoney; }
        set
        {
            _spendMoney = value;

            if (null != _statChangeEvent)
            {
                _statChangeEvent();
            }
        }
    }

    private int _kill, _dead, _assist;

    public int kill
    {
        get { return _kill; }
        set
        {
            _kill = value;
            if (null != _statChangeEvent)
            {
                _statChangeEvent();
            }
        }
    }
    public int dead
    {
        get { return _dead; }
        set
        {
            _dead = value;
            if (null != _statChangeEvent)
            {
                _statChangeEvent();
            }
        }
    }
    public int assist
    {
        get { return _assist; }
        set
        {
            _assist = value;
            if (null != _statChangeEvent)
            {
                _statChangeEvent();
            }
        }
    }

    public float armor;

    public Action _statChangeEvent;

    public CSPlayerGameStat()
    {
        money = 800;
        kill = 0;
        dead = 0;
        assist = 0;
        armor = 0;
    }

    public void ResetMoney()
    {
        money = 800;
    }
}

/// <summary>
/// 单局数据
/// </summary>
public class CSPlayerRoundStat
{
    public bool _defuseC4;
    public bool _installC4;
    public int _kills;
    private float _currentHp;
    public float CurrentHp
    {
        get { return _currentHp; }
        set { _currentHp = value; }
    }

    public bool _haveC4;
    public CSMapTile _targetC4Site;// 0 ASITE  1 BSITE
    public int _currentC4InstallTime;

    public CSPlayerRoundStat()
    {
        _defuseC4 = false;
        _installC4 = false;
        _currentHp = CSGameCfg._baseHp;

        _haveC4 = false;
        _currentC4InstallTime = 0;
        _kills = 0;
    }

}
