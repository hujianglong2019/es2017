using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public partial class EMCareerRole
{
    [Serializable]
    public class Buff
    {
        public CfgCareerItemBuff.TimeType _timeType;
        public int _time;
        public CfgCareerItemBuff.Type _type;
        public EMGameAblilityMoba _ability;
        public float _param;

        public Buff(CfgCareerItemBuff buff)
        {
            this._timeType = buff._timeType;
            this._time = buff._time;
            this._type = buff._type;
            this._ability = buff._ability;
            this._param = buff._param;
        }
    }
    protected List<Buff> _buffs;

    public void ProceedBuff(CfgCareerItemBuff.TimeType timeType)
    {
        if (null == _buffs)
            return;

        for (int i = _buffs.Count - 1; i >= 0; i--)
        {
            if(_buffs[i]._timeType == timeType)
            {
                _buffs[i]._time--;
                if(_buffs[i]._time <= 0)
                {
                    _buffs.RemoveAt(i);
                }
            }
        }
    }

    public void AddBuff(CfgCareerItemBuff buff)
    {
        if (null == _buffs)
            _buffs = new List<Buff>();

        if(buff!=null)
        {
           _buffs.Add(new Buff(buff));
        }
        else
        {
           Utility.LogError("AddBuffer buff is null!");
        }
    }

    float GetBuffValue(CfgCareerItemBuff.Type type)
    {
        float value = 0;
        foreach (var buff in _buffs)
        {
            if(buff._type == type)
                value += buff._param;
        }

        return value;
    }

    /// <summary>
    /// buff对比赛能力的加成
    /// </summary>
    /// <param name="ability"></param>
    /// <returns></returns>
    public float GetBuff_Ability(EMGameAblilityMoba ability)
    {
        float value = 0;
        foreach (var buff in _buffs)
        {
            if (buff._type == CfgCareerItemBuff.Type.AbilityValue && buff._ability == ability)
                value += buff._param;
            else if(buff._type == CfgCareerItemBuff.Type.AbilityPercent && buff._ability == ability)
                value += _gamerAbility[(int)ability - 1] * buff._param;
        }

        return value;
    }

    /// <summary>
    /// buff带来的加成经验值
    /// </summary>
    /// <param name="baseExp"></param>
    /// <returns></returns>
    public float GetBuff_Exp(float baseExp)
    {
        return GetBuffValue(CfgCareerItemBuff.Type.ExpValue) + baseExp * GetBuffValue(CfgCareerItemBuff.Type.ExpPercent);
    }

    /// <summary>
    /// buff带来的加成理解值
    /// </summary>
    /// <param name="baseExp"></param>
    /// <returns></returns>
    public float GetBuff_Understand(float baseUnderstand)
    {
        return GetBuffValue(CfgCareerItemBuff.Type.UnderstandValue) + baseUnderstand * GetBuffValue(CfgCareerItemBuff.Type.UnderstandPercent);
    }
}