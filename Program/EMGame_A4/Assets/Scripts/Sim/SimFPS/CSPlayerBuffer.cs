using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;


public enum CSplayerCoverState //掩体状态
{
    AllExposed,     //完全暴露的
    HalfExposed,    //露半身
    HeadExposed,    //露头
    NoExposed,      //不露头
}

public enum CSPlayerBuffScource //buff资源类型
{
    PlayerSetting,     //选手设置 buffer
    Combat,           //交火 比赛中位置，朝向，掩体 buff
    Style,          //风格 buff
    Continuous,     //持续性 buff，闪光
}

public class CSPlayerBuff
{
    private Dictionary<EMCSPlayerBuffType, float> _buffs;

    public CSPlayerBuff()
    {
        _buffs = new Dictionary<EMCSPlayerBuffType, float>();
        Array types = Enum.GetValues(typeof(EMCSPlayerBuffType));
        for (int i = 1; i < types.Length; i++) //排除none
        {
            _buffs.Add((EMCSPlayerBuffType)types.GetValue(i), 0);
        }
    }

    public void Init()
    {
        List<EMCSPlayerBuffType> _temp = new List<EMCSPlayerBuffType>();
        _temp.AddRange(_buffs.Keys);
        foreach (var item in _temp)
        {
            _buffs[item] = 0;
        }
    }

    public float GetBuff(EMCSPlayerBuffType buffType)
    {
        return _buffs[buffType];
    }

    public void AddBuff(EMCSPlayerBuffType buffType, float value)
    {
        _buffs[buffType] += value;
    }
}

public class CSPlayerBuffContinuous
{
    public EMCSPlayerBuffType _type;
    public int _time;
    public float _value;

    public CSPlayerBuffContinuous(EMCSPlayerBuffType type, int time, float value)
    {
        _type = type;
        _time = time;
        _value = value;
    }
}

public partial class CSPlayer
{
    private CSPlayerBuff _buffPlayerSetting; //固定buff 每round刷新
    private CSPlayerBuff _buffCombat; //临时buff 每tick刷新
    private CSPlayerBuff _buffStyle; //队员风格buff 每tick刷新
    private List<CSPlayerBuffContinuous> _buffContinuous; //持续性buff 

    private int _playerMentaility, _playerFireStyle, _playerPushStyle;


    public void RoundInitBuffer()
    {
        _buffPlayerSetting = new CSPlayerBuff();
        _buffCombat = new CSPlayerBuff();
        _buffStyle = new CSPlayerBuff();
        _buffContinuous = new List<CSPlayerBuffContinuous>();

 
        TickPlayerSettingBuff();
 

    }

    public void TickBuffer()
    {
        //持续性buff
        for (int i = _buffContinuous.Count - 1; i >= 0; i--)
        {
            _buffContinuous[i]._time -= 1;
            if (_buffContinuous[i]._time <= 0)
            {
                _buffContinuous.RemoveAt(i);
            }
        }
    }
 
    /// <summary>
    /// 刷新选手设置 buffer
    /// </summary>
    private void TickPlayerSettingBuff()
    {
        _buffPlayerSetting.Init();

        ///队员个人指令设置
        //心态 保守：首发命中率+10%，反应-10%\n激进：反应+10%，交火敌方首发命中率+10%
        switch (_playerMentaility)
        {
            case 0: //保守
                _buffPlayerSetting.AddBuff(EMCSPlayerBuffType.FirstHitChanceAdd, 0.1f);
                _buffPlayerSetting.AddBuff(EMCSPlayerBuffType.ResponseSpeedAdd, -0.1f);
                break;
            case 2: //激进
                _buffPlayerSetting.AddBuff(EMCSPlayerBuffType.FirstHitChanceReduce, -0.1f);
                _buffPlayerSetting.AddBuff(EMCSPlayerBuffType.ResponseSpeedAdd, 0.1f);
                break;
        }
        //开火方式 点射爆头：爆头率+10%，命中率-10%\n压枪扫射：命中率+10%，爆头率-10%
        switch (_playerFireStyle)
        {
            case 0: //点射爆头
                _buffPlayerSetting.AddBuff(EMCSPlayerBuffType.CritChanceAdd, 0.1f);
                _buffPlayerSetting.AddBuff(EMCSPlayerBuffType.HitChanceAdd, -0.1f);
                break;
            case 2: //压枪扫射
                _buffPlayerSetting.AddBuff(EMCSPlayerBuffType.CritChanceAdd, -0.1f);
                _buffPlayerSetting.AddBuff(EMCSPlayerBuffType.HitChanceAdd, 0.1f);
                break;
        }
        //推进风格 快速：反应+10%，首发爆头率-5%，狙击枪命中率-5%\n谨慎：反应-10%，首发爆头率+5%，狙击枪命中率+5%
        switch (_playerPushStyle)
        {
            case 0: //快速
                _buffPlayerSetting.AddBuff(EMCSPlayerBuffType.ResponseSpeedAdd, 0.1f);
                _buffPlayerSetting.AddBuff(EMCSPlayerBuffType.FirstCritChanceAdd, -0.05f);
                _buffPlayerSetting.AddBuff(EMCSPlayerBuffType.AWPHitChanceAdd, -0.05f);
                break;
            case 2: //谨慎
                _buffPlayerSetting.AddBuff(EMCSPlayerBuffType.ResponseSpeedAdd, -0.1f);
                _buffPlayerSetting.AddBuff(EMCSPlayerBuffType.FirstCritChanceAdd, 0.05f);
                _buffPlayerSetting.AddBuff(EMCSPlayerBuffType.AWPHitChanceAdd, 0.05f);
                break;
        }
    }

    /// <summary>
    /// 刷新战斗 buffer
    /// </summary>
    private void TickCombatBuffer(CSPlayer target)
    {
        _buffCombat.Init();//清除

        ////持续性buff,闪光弹
        for (int i = _buffContinuous.Count - 1; i >= 0; i--)
        {
            _buffCombat.AddBuff(_buffContinuous[i]._type, _buffContinuous[i]._value);
        }

        if (this._team._side == CSTeamSide.CT && !_game._bTestMode)
        {
            if (_team._teamD._tacticUsedTimes.ContainsKey(_team._teamD._currentTactic._id))
            {
                int usedTimes = _team._teamD._tacticUsedTimes[_team._teamD._currentTactic._id] - 1;
                _buffCombat.AddBuff(EMCSPlayerBuffType.HitChanceAdd, Utility.Random(_game._random, 0, usedTimes * 0.1f));
                _buffCombat.AddBuff(EMCSPlayerBuffType.CritChanceAdd, Utility.Random(_game._random, 0, usedTimes * 0.1f));
                _buffCombat.AddBuff(EMCSPlayerBuffType.FirstHitChanceAdd, Utility.Random(_game._random, 0, usedTimes * 0.1f));
                _buffCombat.AddBuff(EMCSPlayerBuffType.FirstCritChanceAdd, Utility.Random(_game._random, 0, usedTimes * 0.1f));
                _buffCombat.AddBuff(EMCSPlayerBuffType.ResponseSpeedAdd, Utility.Random(_game._random, 0, usedTimes * 0.1f));
            }
        }

        //if (!_isMoving && GetShootCount(target)==1)
        //{
        //    _buffCombat.AddBuff(EMCSPlayerBuffType.HitChanceAdd, 1);
        //}

        //GetBuffFromCover();
        //GetBuffFromCover(target);

        ////被击方buff影响
        _buffCombat.AddBuff(EMCSPlayerBuffType.HitChanceAdd, -target.GetCurrentBuffValue(EMCSPlayerBuffType.HitChanceReduce));
        _buffCombat.AddBuff(EMCSPlayerBuffType.CritChanceAdd, -target.GetCurrentBuffValue(EMCSPlayerBuffType.CritChanceReduce));
        _buffCombat.AddBuff(EMCSPlayerBuffType.FirstHitChanceAdd, -target.GetCurrentBuffValue(EMCSPlayerBuffType.FirstHitChanceReduce));
        _buffCombat.AddBuff(EMCSPlayerBuffType.FirstCritChanceAdd, -target.GetCurrentBuffValue(EMCSPlayerBuffType.FirstCritChanceReduce));
        _buffCombat.AddBuff(EMCSPlayerBuffType.ResponseSpeedAdd, -target.GetCurrentBuffValue(EMCSPlayerBuffType.ResponseSpeedReduce));



        ////开枪风格&距离产生的buff 3格以内近战，4-7格中距离，8格以上远距离  
        //switch (_tacticFireStyle)
        //{
        //    case 0: //点射 7以上距离爆头率提高10%&伤害提高10%，4以下伤害降低20%
        //        if (distance <= 3)
        //        {
        //            _buffTemp.AddBuff(EMCSPlayerBuffType.AllDamageAdd, -0.2f);
        //        }
        //        else if (distance >= 8)
        //        {
        //            _buffTemp.AddBuff(EMCSPlayerBuffType.AllDamageAdd, 0.1f);
        //            _buffTemp.AddBuff(EMCSPlayerBuffType.CritChanceAdd, 0.1f);
        //        }
        //        break;
        //    case 1: //均衡 4-7距离伤害提高10%
        //        if (distance >= 4 && distance <= 7)
        //        {
        //            _buffTemp.AddBuff(EMCSPlayerBuffType.AllDamageAdd, 0.1f);
        //        }
        //        break;
        //    case 2: //连射 4以下伤害提高20%&爆头率提高5%，7以上爆头率降低10%
        //        if (distance <= 3)
        //        {
        //            _buffTemp.AddBuff(EMCSPlayerBuffType.AllDamageAdd, 0.2f);
        //            _buffTemp.AddBuff(EMCSPlayerBuffType.CritChanceAdd, 0.05f);
        //        }
        //        else if (distance >= 8)
        //        {
        //            _buffTemp.AddBuff(EMCSPlayerBuffType.CritChanceAdd, -0.1f);
        //        }
        //        break;
        //}

        //朝向对伤害影响buff
        //if (firstShoot)
        //{
        //    float dirDegree = GetTargetDegree(target);
        //    if (dirDegree > 180) dirDegree -= 180;

        //    if (dirDegree <= 90) //没有背朝对象
        //    {
        //        float dirDegree2 = target.GetTargetDegree(this);
        //        float alpha = dirDegree2 - dirDegree;
        //        CSGameManager.Instance.Log(CSLogType.Combat, "dirDegree:" + dirDegree + "   dirDegree2:" + dirDegree2 + "    alpha: " + alpha);
        //        if (_team._side == CSTeamSide.T)
        //        {
        //            T对CT时，如果45°< alpha < 60°，则第一枪伤害15 %
        //            if (alpha > 45 && alpha < 60)
        //            {
        //                _buffTemp.AddBuff(EMCSPlayerBuffType.AllDamageAdd, 0.15f);
        //            }
        //            T对CT时，如果60°< alpha < 90°，则伤害提高15 %，爆头率提高5 %
        //            else if (alpha >= 60 && alpha < 90)
        //            {
        //                _buffTemp.AddBuff(EMCSPlayerBuffType.AllDamageAdd, 0.15f);
        //                _buffTemp.AddBuff(EMCSPlayerBuffType.CritChanceAdd, 0.05f);
        //            }
        //            T对CT时，如果90°<= alpha < 180°，则伤害提高30 %，爆头率提高20 %
        //            else if (alpha >= 90 && alpha <= 180)
        //            {
        //                _buffTemp.AddBuff(EMCSPlayerBuffType.AllDamageAdd, 0.3f);
        //                _buffTemp.AddBuff(EMCSPlayerBuffType.CritChanceAdd, 0.2f);
        //            }
        //        }
        //        else
        //        {
        //            CT对T时，如果45°< alpha < 60°，则第一枪伤害25 %
        //            if (alpha > 45 && alpha < 60)
        //            {
        //                _buffTemp.AddBuff(EMCSPlayerBuffType.AllDamageAdd, 0.25f);
        //            }
        //            CT对T时，如果60°< alpha < 90°，则伤害提高15 %，爆头率提高15 %
        //            else if (alpha > 60 && alpha < 90)
        //            {
        //                _buffTemp.AddBuff(EMCSPlayerBuffType.AllDamageAdd, 0.15f);
        //                _buffTemp.AddBuff(EMCSPlayerBuffType.CritChanceAdd, 0.15f);
        //            }
        //            CT对T时，如果90°<= alpha < 180°，则伤害提高40 %，爆头率提高30 %
        //            else if (alpha >= 90 && alpha <= 180)
        //            {
        //                _buffTemp.AddBuff(EMCSPlayerBuffType.AllDamageAdd, 0.4f);
        //                _buffTemp.AddBuff(EMCSPlayerBuffType.CritChanceAdd, 0.3f);
        //            }
        //        }
        //        CSGameManager.Instance.Log(CSLogType.Combat, GetPlayerName() + " shoot " + target.GetPlayerName() + ". <color=blue>Shoot degree : " + alpha + "</color>");
        //    }
        //    else //背朝对象 无伤害
        //    {
        //        _buffTemp.AddBuff(EMCSPlayerBuffType.AllDamageAdd, -100);
        //        CSGameManager.Instance.Log(CSLogType.Combat, GetPlayerName() + " shoot " + target.GetPlayerName() + ". <color=blue>back to target, no damage !</color>");
        //    }
        //}

        //TODO other...
    }

    /// <summary>
    /// 获得一个buff
    /// </summary>
    /// <param name="type"></param>
    /// <param name="value"></param>
    /// <param name="time">持续时间(Tick)</param>
    public void AddBuff(CSPlayerBuffScource scource, EMCSPlayerBuffType type, float value, int time = 0)
    {
        CSGameManager.Instance.Log(CSLogType.Buff, ("<color=red>" + GetPlayerName() + " gets a buff to " + scource.ToString() + ". type:" + type.ToString() + " value:" + value + "</color>"));
        if (scource == CSPlayerBuffScource.Style)
            _buffStyle.AddBuff(type, value);
        else if (scource == CSPlayerBuffScource.PlayerSetting)
            _buffPlayerSetting.AddBuff(type, value);
        else if (scource == CSPlayerBuffScource.Combat)
            _buffCombat.AddBuff(type, value);
        else if (scource == CSPlayerBuffScource.Continuous)
        {
            if (type == EMCSPlayerBuffType.Flash)
            {
                for (int i = 0; i < _buffContinuous.Count; i++)
                {
                    if (_buffContinuous[i]._type == EMCSPlayerBuffType.Flash) //闪白状态不会被刷新
                        return;
                }
            }
            else
                _buffContinuous.Add(new CSPlayerBuffContinuous(type, time, value));
        }
    }


    /// <summary>
    /// 获得当前buff的加成值
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    public float GetCurrentBuffValue(EMCSPlayerBuffType type)
    {
        float result = _buffCombat.GetBuff(type) + _buffPlayerSetting.GetBuff(type) + _buffStyle.GetBuff(type);
        return result;
    }


    /// <summary>
    /// 获取队员所在地块
    /// </summary>
    /// <returns></returns>
    public CSMapTile GetPlayerMapTile()
    {
        return this._game._map._mapTiles[(int)_position.x, (int)_position.y];
    }

    //掩体遮挡情况
    private CSplayerCoverState GetCoverState(CSMapTile cover)
    {
        float difference = 0;// cover._height - GetPlayerMapTile()._height;

        if (difference < 1)      //全露
            return CSplayerCoverState.AllExposed;
        else if (difference < 3) //露半身
            return CSplayerCoverState.HalfExposed;
        else if (difference < 4) //露头
            return CSplayerCoverState.HeadExposed;
        else                     //不露
            return CSplayerCoverState.NoExposed;
    }

    /// <summary>
    /// 获取周围8个格子地块信息 0右边 逆时针递增(缺省参数为获取队员位置的周围地块)
    /// </summary>
    /// <returns></returns>
    public CSMapTile[] GetAroundMap(int mX = -1, int mY = -1)
    {
        CSMapTile[] map = new CSMapTile[8];
        CSMapTile[,] data = this._game._map._mapTiles;
        int x = mX < 0 ? (int)_position.x : mX;
        int y = mY < 0 ? (int)_position.y : mY;

        if (x + 1 < data.GetLongLength(0))
        {
            map[0] = data[x + 1, y];
            if (y + 1 < data.GetLongLength(1))
            {
                map[1] = data[x + 1, y + 1];
            }
            if (y - 1 >= 0)
            {
                map[7] = data[x + 1, y - 1];
            }
        }

        if (x - 1 >= 0)
        {
            map[4] = data[x - 1, y];
            if (y + 1 < data.GetLongLength(1))
            {
                map[3] = data[x - 1, y + 1];
            }
            if (y - 1 >= 0)
            {
                map[5] = data[x - 1, y - 1];
            }
        }

        if (y + 1 < data.GetLongLength(1))
        {
            map[2] = data[x, y + 1];
        }
        if (y - 1 >= 0)
        {
            map[6] = data[x, y - 1];
        }

        data = null;

        return map;
    }

    private void GetBuffFromCover(CSPlayer target)
    {
        CSMapTile coverMap = target.GetPlayerMapTile();

        if (coverMap._types.Contains(CSMapTileType.Cover))
        {
            if (PrimaryWeapon != EMWeapon.AWP)
            {
                _buffCombat.AddBuff(EMCSPlayerBuffType.HitChanceReduce, 0.2f);
                _buffCombat.AddBuff(EMCSPlayerBuffType.FirstHitChanceReduce, 0.2f);

                _buffCombat.AddBuff(EMCSPlayerBuffType.CritChanceReduce, 0.5f);
                _buffCombat.AddBuff(EMCSPlayerBuffType.FirstCritChanceReduce, 0.5f);
            }
                
        }
    }

    private void GetBuffFromCover()
    {
        CSMapTile coverMap = GetPlayerMapTile();

        if (coverMap._types.Contains(CSMapTileType.Cover))
        {
            if (PrimaryWeapon != EMWeapon.AWP)
            {
                _buffCombat.AddBuff(EMCSPlayerBuffType.HitChanceAdd, 0.5f);
                _buffCombat.AddBuff(EMCSPlayerBuffType.FirstHitChanceAdd, 0.5f);

                _buffCombat.AddBuff(EMCSPlayerBuffType.CritChanceAdd, 0.2f);
                _buffCombat.AddBuff(EMCSPlayerBuffType.FirstCritChanceAdd, 0.2f);
            }
        }
    }
}