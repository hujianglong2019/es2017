using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public enum MobaCoreCreepType
{
    MeleeMinion,//近战
    CasterMinion,//远程
    SiegeMinion,//攻城车
    SuperMinion//超级兵
}

public class CfgMobaCoreCreep
{
    public MobaCoreCreepType id;
    public float hpBase;
    public float hpAdd;
    public int   hpAddStep;

    public float atkBase;
    public float atkAdd;
    public int   atkAddStep;

    public float goldBase;
    public float goldAdd;
    public int   goldAddStep;

    public float exp;

    public CfgMobaCoreCreep(MobaCoreCreepType type)
    {
        id = type;
        switch(id)
        {
            case MobaCoreCreepType.MeleeMinion:
                hpBase = 455;
                hpAdd = 20;
                hpAddStep = 90;

                atkBase = 12;
                atkAdd = 0;
                atkAddStep =90;

                goldBase = 20.5f;
                goldAdd = 0.125f;
                goldAddStep = 90;

                exp = 59;
                break;
            case MobaCoreCreepType.CasterMinion:
                hpBase = 290;
                hpAdd = 15;
                hpAddStep = 90;

                atkBase = 22.5f;
                atkAdd = 1.5f;
                atkAddStep = 90;

                goldBase = 17.5f;
                goldAdd = 0.125f;
                goldAddStep = 90;

                exp = 29;
                break;
            case MobaCoreCreepType.SiegeMinion:
                hpBase = 805;
                hpAdd = 27;
                hpAddStep = 90;

                atkBase = 39.5f;
                atkAdd = 1.5f;
                atkAddStep = 90;

                goldBase = 45.5f;
                goldAdd = 0.35f;
                goldAddStep = 90;

                exp = 92;
                break;
            case MobaCoreCreepType.SuperMinion:
                hpBase = 1500;
                hpAdd = 200;
                hpAddStep = 180;

                atkBase = 190;
                atkAdd = 10;
                atkAddStep = 180;

                goldBase = 40;
                goldAdd = 1f;
                goldAddStep = 180;

                exp = 97;
                break;
        }
    }
 
}

[Serializable]
public class MobaCoreCreep : MobaCoreActor
{
    /// <summary>
    /// 配置信息
    /// </summary>
    public static CfgMobaCoreCreep CfgMobaCreep_Melee = new CfgMobaCoreCreep(MobaCoreCreepType.MeleeMinion);
    public static CfgMobaCoreCreep CfgMobaCreep_Caster = new CfgMobaCoreCreep(MobaCoreCreepType.CasterMinion);
    public static CfgMobaCoreCreep CfgMobaCreep_Siege = new CfgMobaCoreCreep(MobaCoreCreepType.SiegeMinion);
    public static CfgMobaCoreCreep CfgMobaCreep_Super = new CfgMobaCoreCreep(MobaCoreCreepType.SuperMinion);

    /// <summary>
    /// 刷新时间
    /// </summary>
    public int _time;

    /// <summary>
    /// 第几波小兵
    /// </summary>
    public int _waveCount;

    /// <summary>
    /// 小兵类型
    /// </summary>
    public MobaCoreCreepType _creepType;

    /// <summary>
    /// 补刀者获得
    /// </summary>
    public float _glod;

    /// <summary>
    /// 附近人分，附近一格内友方
    /// </summary>
    public float _exp;


    public MobaCoreCreep(MobaCoreCreepType type)
    {
        _creepType = type;
    }


    /// <summary>
    /// 根据时间波数，初始化小兵的数据
    /// </summary>
    public void Init(int time,int waveCount)
    {
        switch(_creepType)
        {
            case MobaCoreCreepType.MeleeMinion:
                Init(MobaCoreCreep.CfgMobaCreep_Melee, time, waveCount);
                break;
            case MobaCoreCreepType.CasterMinion:
                Init(MobaCoreCreep.CfgMobaCreep_Caster, time, waveCount);
                break;
            case MobaCoreCreepType.SiegeMinion:
                Init(MobaCoreCreep.CfgMobaCreep_Siege, time, waveCount);
                break;
            case MobaCoreCreepType.SuperMinion:
                Init(MobaCoreCreep.CfgMobaCreep_Super, time, waveCount);
                break;
        }
        ResetHp();
    }

    void Init(CfgMobaCoreCreep cfg,int time, int waveCount)
    {
        this._time = time;
        this._waveCount = waveCount;
        this._exp = cfg.exp;
        this._hp = cfg.hpBase + (cfg.hpAdd * time / cfg.hpAddStep);
        this._atk = cfg.atkBase + (cfg.atkAdd * time / cfg.atkAddStep); 
        this._glod = cfg.goldBase + (cfg.goldAdd * time / cfg.goldAddStep);
    }

}

 