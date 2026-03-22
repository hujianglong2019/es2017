using System;
using System.Collections.Generic;


 
public partial class EMTeamMember
{
    /// <summary>
    /// 选手总评
    /// </summary>
    public float Overall
    {
        get { return OverallAbility / _data.abilityNew.Length * LuaManager.Instance.GetRatingMagnification(_data.game); }
    }

    /// <summary>
    /// 选手星级
    /// </summary>
    public float OverallStar
    {
        get { return Overall / 20; }
    }

    /// <summary>
    /// 选手潜力 总评
    /// </summary>
    public float Potential
    {
        get { return (float)_data.potential / _data.abilityNew.Length * LuaManager.Instance.GetRatingMagnification(_data.game); }
    }

    /// <summary>
    /// 属性总合
    /// </summary>
    public float OverallAbility
    {
        get
        {
            float all = 0;
            foreach (var a in _data.abilityNew)
            {
                all += a;
            }
            return all;
        }
    }

    /// <summary>
    /// 基础能力 每赛季开始时刷新,用于检测本赛季能力是否衰退
    /// </summary>
    public float[] abilityBase;

    /// <summary>
    /// 赛季基础属性总和
    /// </summary>
    public float OverallAbilityBase
    {
        get
        {
            float all = 0;
            foreach (var a in abilityBase)
            {
                all += a;
            }
            return all;
        }
    }

    /// <summary>
    /// 年龄衰减值
    /// </summary>
    public float[] abilityAging;

    /// <summary>
    /// 上一次衰减的量
    /// </summary>
    public float[] abilityAgingLast;

    public void ResetAbility()
    {
        //刷新所有选手的基础能力
        float[] _abilities = this._data.abilityNew;
        this.abilityBase = new float[_abilities.Length];
        for (int i = 0; i < _abilities.Length; i++)
        {
            this.abilityBase[i] = _abilities[i];
        }
    }

    public void ContinueAbility()
    {
        bool isPlayer = IsPlayerMember();

        //衰减
        /*每年开始（统一的第一个赛季第一天或者每个选手年龄增大那天）计算每条属性的衰退�?
        每条属性的衰退�? = Random(衰退范围（年龄）)
        每天的衰退�? = 每条属性的衰退�? / 365。润年则366
        选手的衰退值是每天计算衰减。玩家和AI选手都有效�?
        选手的每条属性有衰退有最小值，到达最小值后不在衰退
        每条属性的衰退最小�? = 选手总潜力�? / 属性数�? * A, A = 0.6*/

        //年龄衰减
        if ((GameManager.Instance._simAIAgain && !isPlayer) || isPlayer)
        {
            if (GameManager.Instance._game.CurrentDate.DayOfYear == 1)
            {
                LuaManager.TeamMemberAbilityAging agingCfg = LuaManager.Instance.GetTeamMemberAbilityAging(Age);
                if (agingCfg != null)
                {
                    abilityAging = new float[_data.abilityNew.Length];
                    for (int i = 0; i < abilityAging.Length; i++)
                    {
                        abilityAging[i] = UnityEngine.Random.Range(agingCfg.min, agingCfg.max);
                    }
                }
                else
                    abilityAging = null;
            }

            if (null != abilityAging && GameManager.Instance._game.CurrentDate.Day == 15)
            {
                if(isPlayer)
                {
                    abilityAgingLast = new float[_data.abilityNew.Length];
                }
                else
                {
                    abilityAgingLast = null;
                }

                for (int i = 0; i < _data.abilityNew.Length; i++)
                {
                    if (abilityAging[i] > 0)
                    {
                        float _agingReduce = 0;// GameManager.Instance._game.GetRoomFuncValue(EMRoomAddType.agefallingadd);
                        if (_data.abilityNew[i] > _data.potential / _data.abilityNew.Length * 0.6f)
                        {
                            float aging = abilityAging[i] / 12 * (1 - _agingReduce);
                            _data.abilityNew[i] -= aging;
                            if(isPlayer)
                            {
                                abilityAgingLast[i] = aging;
                            }
                        }
                    }
                }
            }
        }
    }


    #region Utility

    /// <summary>
    /// TOP count 的属性索引
    /// </summary>
    /// <param name="count"></param>
    /// <returns></returns>
    public List<int> GetTopAbilityIndex(int count)
    {
        List<int> result = new List<int>();

        for (int i = 0; i < count; i++)
        {
            float max = float.MinValue;
            int index = -1;
            for (int j = 0; j < _data.abilityNew.Length; j++)
            {
                if (!result.Contains(i) && _data.abilityNew[j] > max)
                {
                    index = i;
                    max = _data.abilityNew[j];
                }
            }
            result.Add(index);
        }

        return result;
    }

    /// <summary>
    /// 游戏属性
    /// </summary>
    /// <param name="abilityIndex"></param>
    /// <returns></returns>
    public float GetAblilityMoba(int abilityIndex)
    {
        //士气状态对数值的影响
        float moraleAdd = 0;
        if (GameManager.Exists && GameManager.Instance._playerStatusInfluenceAbility && GetMoraleAblilityBuffer().TryGetValue(abilityIndex, out moraleAdd))
        {
            return _data.abilityNew[abilityIndex] + moraleAdd;
        }

        return _data.abilityNew[abilityIndex];
    }

    public float GetAblilityMoba(EMGameAblilityMoba ablility)
    {
        return GetAblilityMoba((int)ablility - 1);
    }

    public float GetAblilityFps(int abilityIndex)
    {
        //士气对数值的影响
        float moraleAdd = 0;
        if (GameManager.Exists && GameManager.Instance._playerStatusInfluenceAbility && GetMoraleAblilityBuffer().TryGetValue(abilityIndex, out moraleAdd))
        {
            return _data.abilityNew[abilityIndex] + moraleAdd;
        }

        return _data.abilityNew[abilityIndex];
    }

    public float GetAblilityFps(EMGameAblilityFps ablility)
    {
        return GetAblilityFps((int)ablility - 1);
    }

    #endregion
}