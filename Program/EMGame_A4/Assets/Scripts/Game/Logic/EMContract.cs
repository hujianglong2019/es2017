using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;

public enum ContractStatus
{
    NoFreeAgent, //签约选手
    FreeAgent,   //自由选手
    Listing,     //待售选手
    Traded,      //已交易选手
    Retired,     //退役选手
    WillRetire,  //将要退役
}

 
[Serializable]
public class ContractPlayerData
{
    public int id;
    public int teamId;
    public int memberId;

    public TeamLineupType lineUpType;

    public long salary;
    public int seasons;
    public long penalty;

    public long signOnFee;
    public long matchBonus;
    public long seasonBonus;
    public int bonusCount;
    public bool getSeasonChampion;
    public DateTime startDate;
    public int daylength;

    public DateTime StartDate
    {
        get
        {
            return startDate;
        }
    }
    public DateTime EndDate
    {
        get
        {
            return startDate.AddDays(daylength);
        }
     
    }

    /// <summary>
    /// 该合同本赛季薪水奖金花费估值
    /// </summary>
    /// <returns></returns>
    public long GetMaxFeeForThisSeason()
    {
        long fee = 0;
        fee += salary * 6;
        fee += seasonBonus;
        fee += matchBonus * 22;
        DateTime now = GameManager.Instance._game.CurrentDate;
        fee = fee / 6 * (7 - now.Month % 6);
        return fee;
    }
}

[Serializable]
public class ContractTransferData
{
    public int offerTeamId;//转入
    public int memberTeamId;//转出
    public int memberId;//转出选手

    public long transferFee;
    public TransferDateType transferDateType;
    public DateTime transferDate;
}
