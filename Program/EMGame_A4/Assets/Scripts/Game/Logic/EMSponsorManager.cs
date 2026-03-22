using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

[Serializable]
public class EMSponsorManager
{
    //赞助合同（唯一）等级，ID,开始年和赛�???
    public int _sponsorWeightIndex;//0,1,2 贫穷 普�? 困难
    public int _sponsorContractLevel;
    public int _sponsorContractId;
    public DateTime _sponsorStartDate;
    public DateTime _sponsorEndDate;
    public float _leagueSponsorAttractive;//not use anymore

    [Serializable]
    public class CupSponsorData
    {
        public int id;
        public EMCupType level;
        public int _leftCount;
        public DateTime _finishTime;
    }

    public bool[] _firstChooseCup;
    public CupSponsorData[] _cupSponsors;
    public int _cupSponsorSelectIndex = -1; //赛前选定的杯赛赞助奖励序�???
    public List<int> _refreshCupsponsors1;
    public List<int> _refreshCupsponsors2;
    public bool _couldRefresh1 = false;
    public bool _couldRefresh2 = false;

    public Dictionary<int, long> _bonusCupSponsor; //拿到奖励的赞�? key:id   value:mount

    public void NewGame(NewGameData newData)
    {
        _sponsorWeightIndex = newData.financeLevel;
        _cupSponsors = new CupSponsorData[2];
        _cupSponsors[0] = new CupSponsorData();
        _cupSponsors[1] = new CupSponsorData();
        _refreshCupsponsors1 = new List<int>();
        _refreshCupsponsors2 = new List<int>();
        _firstChooseCup = new bool[] { true,true};
        _cupSponsorSelectIndex = -1;
    }

    public void Init()
    {
        if (_cupSponsors == null)
        {
            _cupSponsors = new EMSponsorManager.CupSponsorData[2];
            _cupSponsors[0] = new EMSponsorManager.CupSponsorData();
            _cupSponsors[1] = new EMSponsorManager.CupSponsorData();
            _cupSponsorSelectIndex = -1;
        }

        if (_refreshCupsponsors1 == null)
            _refreshCupsponsors1 = new List<int>();
        if (_refreshCupsponsors2 == null)
            _refreshCupsponsors2 = new List<int>();

        if(_firstChooseCup == null)
            _firstChooseCup = new bool[] { true, true };
    }

    public void ReduceSponsorTime(EMCup cup, int rank)
    {
        _bonusCupSponsor = new Dictionary<int, long>();
        if (_cupSponsorSelectIndex == 0)
        {
            _bonusCupSponsor.Add(_cupSponsors[0].id, GetCupPrize(cup, rank)[0]);

            _cupSponsors[0]._leftCount--;
            if (_cupSponsors[0]._leftCount == 0)
            {
                _cupSponsors[0] = new CupSponsorData();
                _refreshCupsponsors1 = new List<int>();
                _cupSponsors[0]._finishTime = GameManager.Instance._game.CurrentDate;
            }
        }
        else if(_cupSponsorSelectIndex == 1)
        {
            _bonusCupSponsor.Add(_cupSponsors[1].id, GetCupPrize(cup, rank)[1]);

            _cupSponsors[1]._leftCount--;
            if (_cupSponsors[1]._leftCount == 0)
            {
                _cupSponsors[1] = new CupSponsorData();
                _refreshCupsponsors2 = new List<int>();
                _cupSponsors[1]._finishTime = GameManager.Instance._game.CurrentDate;
            }
        }
        _cupSponsorSelectIndex = -1;
    }

    public long[] GetCupPrize(EMCup cup, int rank)
    {
        long[] array = new long[2];
        for (int i = 0; i < _cupSponsors.Length; i++)
        {
            if (_cupSponsors[i].id == 0)
                continue;
            LuaManager.CfgCupSponser cupSponsor = LuaManager.Instance._cupSponser[_cupSponsors[i].id];
            int index = (int)cup.Const.type - 1;
            if (rank <= cupSponsor.requirment[index])
                array[i] = Convert.ToInt64(cupSponsor.prize[index]);
        }
        return array;
    }

    void SendSponsorContractLeague()
    {

        //赞助生成
        //1.根据玩家俱乐部等级和权重随机
        List<LuaManager.CfgSponsorContract> contracts = new List<LuaManager.CfgSponsorContract>();

        LuaManager.CfgSponsorContractWeight weight = GetLeagueSponsorAttractive();

        //2默认3个赞助商，实际数量受对外媒体信息-受众好感的影�???
        //GameManager.Instance._game._mediaImpression
        int value = GameManager.Instance._game._mediaPublicityManager.GetImpression(EMMediaAudience.Sponsor);
        LuaManager.CfgImpressionLevel im = LuaManager.Instance.GetImpressionLevelByValue(value);
        float weightAdd = 0;
        if (im != null)
            weightAdd = im.lowContractWeight;

        float weightTotalValue = 0;
        for (int i = 0; i < weight.contractWeight.Length; i++)
        {
            weightTotalValue += (weight.contractWeight[i] + weightAdd);
        }

        for (int i = 0; i < im.sponsorConut; i++)
        {
            float currentW = UnityEngine.Random.Range(0, weightTotalValue);

            float weightValue = 0;
            int selectLevel = 0;
            for (int levelIndex = 0; levelIndex < weight.contractWeight.Length; levelIndex++)
            {
                weightValue += (weight.contractWeight[levelIndex] + weightAdd);
                if (currentW < weightValue)
                {
                    selectLevel = weight.contractLevel[levelIndex];
                    break;
                }
            }

            //得到该等级的合约，然后随机出一个不重复�???
            List<LuaManager.CfgSponsorContract> allLevelcontracts = LuaManager.Instance.GetSponsorContract(selectLevel);
            int startIndex = UnityEngine.Random.Range(0, allLevelcontracts.Count);

            for (int j = startIndex; j < startIndex + allLevelcontracts.Count; j++)
            {
                int index = startIndex % allLevelcontracts.Count;
                bool bSame = false;
                foreach (var c in contracts)
                {
                    if (c.level == allLevelcontracts[index].level && c.id == allLevelcontracts[index].id)
                    {
                        bSame = true;
                        break;
                    }
                }

                if (!bSame)
                {
                    contracts.Add(allLevelcontracts[index]);
                    break;
                }
            }

        }

        List<EmailData.SponsorData> cdatas = new List<EmailData.SponsorData>();
        foreach (var c in contracts)
        {
            EmailData.SponsorData data = new EmailData.SponsorData();
            data.id = c.id;
            data.level = c.level;
            LuaManager.CfgSponsorContract contract = LuaManager.Instance.GetSponsorContract(c.level,c.id);
            data.sponsorImpressionBonusAdd = im.bonusAdd;
            cdatas.Add(data);
        }

        GameManager.Instance._game._emailManager.SendSponsorContractLeague(cdatas);
    }

    void SendSponsorContractCup()
    {
        List<int> Sponsors = new List<int>();
        if (_cupSponsors[0].id == 0)
        {
            for (int i = 0; i < GameManager.Instance._game._sponsorManager._refreshCupsponsors1.Count; i++)
            {
                Sponsors.Add(GameManager.Instance._game._sponsorManager._refreshCupsponsors1[i]);
            }
        }

        if (_cupSponsors[1].id == 0)
        {
            for (int i = 0; i < GameManager.Instance._game._sponsorManager._refreshCupsponsors2.Count; i++)
            {
                Sponsors.Add(GameManager.Instance._game._sponsorManager._refreshCupsponsors2[i]);
            }
        }
        GameManager.Instance._game._emailManager.SendSponsorContractCup(Sponsors);
    }

    public LuaManager.CfgSponsorContractWeight GetLeagueSponsorAttractive()
    {
        EMTeam highestTeam = GameManager.Instance._game.GetPlayerClub().GetHighestTeam();
        if (highestTeam.GetCurrentLeague().season.Count > 2)//上赛季有数据
        {
            EMSeason LastSeason = highestTeam.GetCurrentLeague().season[highestTeam.GetCurrentLeague().season.Count - 2];
            int competitionLevel = LastSeason.GetCompetitionConst().level;
            int rank = highestTeam.GetLastRank();

            int rankRange = 3;
            if (rank < LastSeason._rankData.Count / 3)
            {
                rankRange = 1;
            }
            else if (rank < LastSeason._rankData.Count * 2 / 3)
            {
                rankRange = 2;
            }
            LuaManager.CfgSponsorContractWeight weight = LuaManager.Instance.GetContractWeight(competitionLevel, rankRange);
            return weight;
        }
        else
        {
            EMSeason ThisSeason = highestTeam.GetCurrentLeague().GetCurrentSeason();
            int competitionLevel = ThisSeason.GetCompetitionConst().level;
            LuaManager.CfgSponsorContractWeight weight = LuaManager.Instance.GetContractWeight(competitionLevel, 3);
            return weight;
        }
    }


    public static long CalculatePirze(EMCup cup, LuaManager.CfgCup cfgCup, int rank)
    {
        long prizeNum = 0;
        if (rank == 1)
            return prizeNum = Convert.ToInt64(cfgCup.bonus * cfgCup.bonusRate[0]);
        else if (rank == 2)
            return prizeNum = Convert.ToInt64(cfgCup.bonus * cfgCup.bonusRate[1]);
        else if (rank == 3)
        {
            if (cfgCup.bonusRate.Length < 3 || cfgCup.bonusRate[2] == 0)
            {
                return 0;
            }
            else
            {
                if (cup.PhaseConst(cfgCup.phase[cfgCup.phase.Count - 1][0]).type == EMCupCompetitionType.KnockOut)
                {
                    return prizeNum = Convert.ToInt64(cfgCup.bonus * cfgCup.bonusRate[2] / 2);
                }
                else
                {
                    return prizeNum = Convert.ToInt64(cfgCup.bonus * cfgCup.bonusRate[2]);
                }
            }
        }
        else if (rank == 4 && cup.PhaseConst(cfgCup.phase[cfgCup.phase.Count - 1][0]).type == EMCupCompetitionType.KnockOut)
            return prizeNum = Convert.ToInt64(cfgCup.bonus * cfgCup.bonusRate[2] / 2);
        return prizeNum;
    }

    void RefreshCupSponsor(int freshType)
    {
        int MyAttractLevel = 0;
        int MyIntergral = MyIntergral = GameManager.Instance._game.GetCupSponsorScore(GameManager.Instance._game.CurrentDate);
        int SponserCount = 0;
        foreach (var item in LuaManager.Instance._cupIntergral)//通过三个月内的杯赛积分拿到对应的赞助吸引力等�???
        {
            if (item.Value.inter[0] <= MyIntergral && MyIntergral <= item.Value.inter[1])
                MyAttractLevel = item.Key;
        }
        List<LuaManager.CfgCupSponser> Cups = new List<LuaManager.CfgCupSponser>();
        foreach (var item in LuaManager.Instance._cupSponser)
        {
            if (item.Value.level <= MyAttractLevel && !_refreshCupsponsors1.Contains(item.Value.id) && !_refreshCupsponsors2.Contains(item.Value.id))//吸引等级小于等于我现在所处的杯赛积分等级
                Cups.Add(item.Value);
        }

        if (Cups.Count <= 0)
        {
            Utility.LogError("RefreshCupSponsor Cup Sponser is 0");
            return;
        }
           
        if (freshType == 1)//不同格子显示的杯赛赞助个数不�??
        {
            SponserCount = LuaManager.Instance._cupIntergral[MyAttractLevel].num1;

            int count = 0;
            while (count < SponserCount)
            {
                if (Cups.Count <= 0)
                    break;
                int index = Utility.Random(GameManager.Instance._random, 0, Cups.Count);
                _refreshCupsponsors1.Add(Cups[index].id);//存好刷新赞助到manager�??
                Cups.RemoveAt(index);
                count++;
            }
        }
        else
        {
            SponserCount = LuaManager.Instance._cupIntergral[MyAttractLevel].num2;
            int count = 0;
            while (count < SponserCount)
            {
                if (Cups.Count <= 0)
                    break;
                int index = Utility.Random(GameManager.Instance._random, 0, Cups.Count);
                _refreshCupsponsors2.Add(Cups[index].id);//存好刷新赞助到manager�??
                Cups.RemoveAt(index);
                count++;
           
            }

        }
    }

    public void Continue()
    {
        if (this._sponsorContractLevel == 0)
        {
            SendSponsorContractLeague();
        }
        else
        {
            //赞助合约到期
            if (GameManager.Instance._game.CurrentDate > this._sponsorEndDate)
            {
                SendSponsorContractLeague();
            }
        }

        //if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.MOBA)//暂时只有MOBA开启杯赛内�??
        {
            if (GameManager.Instance._game.CurrentDate.Day == 1)
            {
                bool send = false;
                for (int i = 0; i < _cupSponsors.Length; i++)
                {
                    if (_cupSponsors[i]._leftCount == 0)
                    {
                        if (i == 0)
                        {
                            _refreshCupsponsors1 = new List<int>();
                            _cupSponsors[0] = new CupSponsorData();
                            RefreshCupSponsor(1);
                            send = true;
                        }
                        else
                        {
                            _refreshCupsponsors2 = new List<int>();
                            _cupSponsors[1] = new CupSponsorData();
                            RefreshCupSponsor(2);
                            send = true;
                        }
                    }
                }
                if (send)
                    SendSponsorContractCup();
            }
            if (((_refreshCupsponsors1.Count <= 0 && _cupSponsors[0].id == 0) || (_refreshCupsponsors2.Count <= 0 && _cupSponsors[1].id == 0)) && GameManager.Instance._game.CurrentDate.Month == 1)
            {
                RefreshCupSponsor(1);
                RefreshCupSponsor(2);
                SendSponsorContractCup();
            }
        }
    }
}
