using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;

//数据有关的所有接口


public static class EMUtility
{
    public static string GetRankStr(int rank)
    {
        if (rank == 0)
        {
            return  "1st";
        }
        else if (rank == 1)
        {
            return "2nd";
        }
        else if (rank == 2)
        {
            return "3rd";
        }
        else
        {
            return (rank + 1).ToString() + "th";
        }
    }
}

#region 选手有关

/// <summary>
/// 英雄技巧克制关系
/// </summary>
public enum HeroSkillCounter
{
    None, //无克制关系
    Win,  //克制
    Lose, //被克制
}

public static class EMDataFunctionTeamMember
{

    #region 身价

    //身价在俱乐部中的排名
    public static int GetPlaterValueRankInTeam(EMTeamMember member)
    {
        EMTeam team = member.GetTeam();

        int rank = 1;
        long myValue = GetPlayerValue(member);
        foreach (var t in team._data.members)
        {
            EMTeamMember m = GameManager.Instance._game.GetTeamMember(t);

            if (m._data.id != member._data.id)
            {
                if (myValue < GetPlayerValue(m))
                {
                    rank += 1;
                }
            }
        }

        return rank;
    }

    //身价
    public static long GetPlayerValue(EMTeamMember member)
    {
        //	身价 = 选手价值。表中单位为万（美元）
        return (long)(PlayerWorth(member) * 10000);
    }

    //价值
    static float PlayerWorth(EMTeamMember member)
    {
        float v = GameWorth(member) + BusinessWorth(member);
        return v;
    }

    //比赛价值
    static float GameWorth(EMTeamMember member)
    {
        //选手价值——属性=(选手星级-标准)*a*10+b,范围1~100

        float worth = 1f;
        float stand_OverallSar = 0f;
        float param_a = 0f;
        float param_b = 0f;

        if (3.8f <= member.OverallStar)
        {
            param_a = 7f;
            param_b = 30f;
            stand_OverallSar = 3.8f;
        }
        else if (2.8f <= member.OverallStar)
        {
            param_a = 2f;
            param_b = 10f;
            stand_OverallSar = 2.8f;
        }
        else if (1.8f <= member.OverallStar)
        {
            param_a = 0.6f;
            param_b = 4f;
            stand_OverallSar = 1.8f;
        }
        else if (1f <= member.OverallStar)
        {
            param_a = 0.375f;
            param_b = 1f;
            stand_OverallSar = 1f;
        }

        worth = (member.OverallStar - stand_OverallSar) * param_a * 10f + param_b;
        worth = (worth > 100f) ? 100f : worth;
        worth = (worth < 1f) ? 1f : worth;
        return worth;
    }

    //商业价值
    static float BusinessWorth(EMTeamMember member)
    {
        //选手价值——粉丝=(粉丝数-标准)*a/10000+b
        int unit_Followers = 10000;
        float worth = 1f;
        int stand_Followers = 0;
        float param_a = 0f;
        float param_b = 0f;

        if (500 * unit_Followers <= member.Followers)
        {
            param_a = 0.024f;
            param_b = 8f;
            stand_Followers = 500 * unit_Followers;
        }
        else if (100 * unit_Followers <= member.Followers)
        {
            param_a = 0.02f;
            param_b = 1f;
            stand_Followers = 100 * unit_Followers;
        }
        else
        {
            param_a = 0.01f;
            param_b = 0f;
            stand_Followers = 0;
        }

        worth = (member.Followers - stand_Followers) * param_a / unit_Followers + param_b;
        worth = (worth > 20f) ? 20f : worth;
        return worth;
    }

    #endregion

    #region 选手俱乐部价值,挂牌概率, 转会费范围
    //	用来辅助俱乐部对一个选手的卖出报价，以及是否卖出
    public static long GetClubValue(EMTeamMember member, int rank)
    {
        //战队只有五人
        if (member.GetTeam().GetAllTeamMember().Count <= 5)
            return 1500;

        for (int i = 0; i < LuaManager.Instance._cfgPlayerValue.Count; i++)
        {
            if (LuaManager.Instance._cfgPlayerValue[i].rank >= rank)
            {
                return LuaManager.Instance._cfgPlayerValue[i].value;
            }
        }

        return 100;
    }

    //选手的单次计算的挂牌概率0.0f-1.0f
    public static float GetListingPro(EMTeamMember member, int rank)
    {
        //long clubValue = GetClubValue(member, rank);
        //if (clubValue >= 1500)
        //    return 0;
        //else if (clubValue >= 900)
        //    return 0.03f;
        //else if (clubValue >= 500)
        //    return 0.5f;

        for (int i = 0; i < LuaManager.Instance._cfgPlayerValue.Count; i++)
        {
            if (LuaManager.Instance._cfgPlayerValue[i].rank >= rank)
            {
                return LuaManager.Instance._cfgPlayerValue[i].TradeProbability;
            }
        }

        return 1f;
    }

    public static float[] GetTransferFee(int rank)
    {
        float[] fee = new float[2] { 1, 1 };

        for (int i = 0; i < LuaManager.Instance._cfgPlayerValue.Count; i++)
        {
            if (LuaManager.Instance._cfgPlayerValue[i].rank >= rank)
            {
                for (int j = 0; j < fee.Length; j++)
                {
                    fee[j] = LuaManager.Instance._cfgPlayerValue[i].AssessmentParam[j];
                }
                break;
            }
        }

        return fee;
    }
    #endregion

    #region 选手差异值

    //选手的差异值用来帮助AI交易时能尽量选择相似的目标
    public static float GetDifference(EMTeamMember member1, EMTeamMember member2)
    {
        float value = 0;
        float[] mAbilities = member1._data.abilityNew;
        float[] tAbilities = member2._data.abilityNew;
        for (int i = 0; i < mAbilities.Length; i++)
        {
            value += (mAbilities[i] - tAbilities[i]) * tAbilities[i];
        }
        return value;
    }

    #endregion

    #region 选手退役

    public static bool WantsToRetire(EMTeamMember member)
    {
        if (member.IsPlayerMember()) //玩家队伍中没有跟想退役选手同位置并且能力更好时 选手不退役
        {
            bool haveBench = false;
            foreach (var m in GameManager.Instance._game.GetPlayerTeam()._data.members)
            {
                if(member._data.id != m)
                {
                    EMTeamMember teammate = GameManager.Instance._game.GetTeamMember(m);
                    if(teammate.OverallAbility >= member.OverallAbility && teammate._data.position[0].Equals(member._data.position[0]))
                    {
                        haveBench = true;
                        break;
                    }
                }
            }

            if (!haveBench)
                return false;
        }

        float fage = 0;

        for (int i = 0; i < LuaManager.Instance._cfgRetireEffectAge.Count; i++)
        {
            if (member.Age >= LuaManager.Instance._cfgRetireEffectAge[i].age)
            {
                fage = LuaManager.Instance._cfgRetireEffectAge[i].probability;
                break;
            }
        }


        long salary = member.GetSalary();
        long expect = EMDataFunctionTeamMember.GetExpectSalary(member);

        double rat = (double)expect / salary;

        for (int i = 0; i < LuaManager.Instance._cfgRetireEffectSalary.Count; i++)
        {
            if (rat <= LuaManager.Instance._cfgRetireEffectSalary[i].rate)
            {
                rat = LuaManager.Instance._cfgRetireEffectSalary[i].probability;
                break;
            }
        }

        float random = UnityEngine.Random.Range(0, 1f);
        return fage - rat > random;
    }

    #endregion

    //期望工资
    public static long GetExpectSalary(EMTeamMember member)
    {
        //预期工资（月） = 选手身价 / A + 保底工资（0.04万美元）, A = 84
        long A = 84;
        return GetPlayerValue(member) / A + 400;
    }

    #region 比赛数据模拟
   
    public static int[] GetMatchSimStats(EMTeamMember member, EMTeam team, EMMatch.WinType win)
    {
        int[] kda = new int[3] { 0,0,0}; //0:Kill 1:Dead 2:Assist

        if (team._data.game == EMGameType.FPS)
        {
            kda[0] = Utility.Random(GameManager.Instance._random, 10, 40);
            kda[1] = Utility.Random(GameManager.Instance._random, 0, 30);
            kda[2] = Utility.Random(GameManager.Instance._random, 0, 20);
        }
        else
        {
            kda[0] = Utility.Random(GameManager.Instance._random, 0, 30);
            kda[1] = Utility.Random(GameManager.Instance._random, 0, 30);
            kda[2] = Utility.Random(GameManager.Instance._random, 0, 30);
        }

        return kda; 
        //放弃下面的方法 太复杂了

        int rank = team.GetTeamMemberRank(member);

        ///**************************
        //  CfgMatchAISimParam  对应参数 key:value  by zjq
        //  0:FPSKillMin 1:FPSKillMax 2:FPSDeadMin 3:FPSDeadMax 4:FPSAssistMin 5:FPSAssistMax 6:FPSWinCorrectionMin 7:FPSWinCorrectionMax
        //  8:FPSLoseCorrectionMin 9:FPSLoseCorrectionMax 10:FPSEntryFraggerCorrectionMin 11:FPSEntryFraggerCorrectionMax 12:FPSSupportCorrectionMin
        //  13:FPSSupportCorrectionMax 14:FPSLurkerCorrectionMin 15:FPSLurkerCorrectionMax
        //  16:MobaKillMin 17:MobaKillMax 18:MobaDeadMin 19:MobaDeadMax 20:MobaAssistMin 21:MobaAssistMax 22:MobaWinCorrectionMin
        //  23:MobaWinCorrectionMax 24:MobaLoseCorrectionMin 25:MobaLoseCorrectionMax 26:MobaTopCorrectionMin 27:MobaTopCorrectionMax
        //  28:MobaMidCorrectionMin 29:MobaMidCorrectionMax 30:MobaAdcCorrectionMin 31:MobaAdcCorrectionMax 32:MobaSupportCorrectionMin
        //  33:MobaSupportCorrectionMax 34:MobaJungleCorrectionMin 35:MobaJungleCorrectionMax
        ///**************************
        /**
        if (team._data.game == EMGameType.FPS)
        {
            //base
            kda[0] = Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[0].value[rank], LuaManager.Instance._cfgMatchAISimParam[1].value[rank]);
            kda[1] = Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[2].value[rank], LuaManager.Instance._cfgMatchAISimParam[3].value[rank]);
            kda[2] = Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[4].value[rank], LuaManager.Instance._cfgMatchAISimParam[5].value[rank]);
            //win
            if((int)win < (int)EMMatch.WinType.winCount)
            {
                float coef = 1;
                if (win == EMMatch.WinType.winBig) coef = 1.5f;
                else if (win == EMMatch.WinType.winSmall) coef = 0.5f;

                kda[0] += (int)(Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[6].value[0], LuaManager.Instance._cfgMatchAISimParam[7].value[0]) * coef);
                kda[1] += (int)(Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[6].value[1], LuaManager.Instance._cfgMatchAISimParam[7].value[1]) * coef);
                kda[2] += (int)(Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[6].value[2], LuaManager.Instance._cfgMatchAISimParam[7].value[2]) * coef);
            }
            //lose
            else
            {
                float coef = 1;
                if (win == EMMatch.WinType.loseBig) coef = 1.5f;
                else if (win == EMMatch.WinType.loseSmall) coef = 0.5f;

                kda[0] += (int)(Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[8].value[0], LuaManager.Instance._cfgMatchAISimParam[9].value[0]) * coef);
                kda[1] += (int)(Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[8].value[1], LuaManager.Instance._cfgMatchAISimParam[9].value[1]) * coef);
                kda[2] += (int)(Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[8].value[2], LuaManager.Instance._cfgMatchAISimParam[9].value[2]) * coef);
            }
            //position
            switch(member._data.position[0])
            {
                case "EntryFragger":
                    kda[0] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[10].value[0], LuaManager.Instance._cfgMatchAISimParam[11].value[0]));
                    kda[1] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[10].value[1], LuaManager.Instance._cfgMatchAISimParam[11].value[1]));
                    kda[2] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[10].value[2], LuaManager.Instance._cfgMatchAISimParam[11].value[2]));
                    break;
                case "Support":
                    kda[0] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[12].value[0], LuaManager.Instance._cfgMatchAISimParam[13].value[0]));
                    kda[1] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[12].value[1], LuaManager.Instance._cfgMatchAISimParam[13].value[1]));
                    kda[2] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[12].value[2], LuaManager.Instance._cfgMatchAISimParam[13].value[2]));
                    break;
                case "Lurker":
                    kda[0] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[14].value[0], LuaManager.Instance._cfgMatchAISimParam[15].value[0]));
                    kda[1] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[14].value[1], LuaManager.Instance._cfgMatchAISimParam[15].value[1]));
                    kda[2] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[14].value[2], LuaManager.Instance._cfgMatchAISimParam[15].value[2]));
                    break;
            }

            for (int i = 0; i < kda.Length; i++)
            {
                if (kda[i] < 0)
                    kda[i] = 0;
            }
        }
        else
        {
            //base
            kda[0] = Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[16].value[rank], LuaManager.Instance._cfgMatchAISimParam[17].value[rank]);
            kda[1] = Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[18].value[rank], LuaManager.Instance._cfgMatchAISimParam[19].value[rank]);
            kda[2] = Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[20].value[rank], LuaManager.Instance._cfgMatchAISimParam[21].value[rank]);
            //win
            if ((int)win < (int)EMMatch.WinType.winCount)
            {
                float coef = 1;
                if (win == EMMatch.WinType.winBig) coef = 1.5f;
                else if (win == EMMatch.WinType.winSmall) coef = 0.5f;

                kda[0] += (int)(Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[22].value[0], LuaManager.Instance._cfgMatchAISimParam[23].value[0]) * coef);
                kda[1] += (int)(Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[22].value[1], LuaManager.Instance._cfgMatchAISimParam[23].value[1]) * coef);
                kda[2] += (int)(Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[22].value[2], LuaManager.Instance._cfgMatchAISimParam[23].value[2]) * coef);
            }
            //lose
            else
            {
                float coef = 1;
                if (win == EMMatch.WinType.loseBig) coef = 1.5f;
                else if (win == EMMatch.WinType.loseSmall) coef = 0.5f;

                kda[0] += (int)(Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[24].value[0], LuaManager.Instance._cfgMatchAISimParam[25].value[0]) * coef);
                kda[1] += (int)(Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[24].value[1], LuaManager.Instance._cfgMatchAISimParam[25].value[1]) * coef);
                kda[2] += (int)(Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[24].value[2], LuaManager.Instance._cfgMatchAISimParam[25].value[2]) * coef);
            }
            //position
            switch (member._data.position[0])
            {
                case "Top":
                    kda[0] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[26].value[0], LuaManager.Instance._cfgMatchAISimParam[27].value[0]));
                    kda[1] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[26].value[1], LuaManager.Instance._cfgMatchAISimParam[27].value[1]));
                    kda[2] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[26].value[2], LuaManager.Instance._cfgMatchAISimParam[27].value[2]));
                    break;
                case "Mid":
                    kda[0] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[28].value[0], LuaManager.Instance._cfgMatchAISimParam[29].value[0]));
                    kda[1] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[28].value[1], LuaManager.Instance._cfgMatchAISimParam[29].value[1]));
                    kda[2] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[28].value[2], LuaManager.Instance._cfgMatchAISimParam[29].value[2]));
                    break;
                case "Adc":
                    kda[0] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[30].value[0], LuaManager.Instance._cfgMatchAISimParam[31].value[0]));
                    kda[1] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[30].value[1], LuaManager.Instance._cfgMatchAISimParam[31].value[1]));
                    kda[2] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[30].value[2], LuaManager.Instance._cfgMatchAISimParam[31].value[2]));
                    break;
                case "Support":
                    kda[0] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[32].value[0], LuaManager.Instance._cfgMatchAISimParam[33].value[0]));
                    kda[1] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[32].value[1], LuaManager.Instance._cfgMatchAISimParam[33].value[1]));
                    kda[2] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[32].value[2], LuaManager.Instance._cfgMatchAISimParam[33].value[2]));
                    break;
                case "Jungle":
                    kda[0] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[34].value[0], LuaManager.Instance._cfgMatchAISimParam[35].value[0]));
                    kda[1] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[34].value[1], LuaManager.Instance._cfgMatchAISimParam[35].value[1]));
                    kda[2] += (Utility.Random(GameManager.Instance._random, LuaManager.Instance._cfgMatchAISimParam[34].value[2], LuaManager.Instance._cfgMatchAISimParam[35].value[2]));
                    break;
            }

            for (int i = 0; i < kda.Length; i++)
            {
                if (kda[i] < 0)
                    kda[i] = 0;
            }
        }
        **/
        Debug.Log(kda[0] + "        " + kda[1] + "        " + kda[2] + "   " + member._data.position[0] + "  " + win.ToString());

        return kda;
    }
    #endregion

    #region 英雄技巧克制
    public static HeroSkillCounter GetHeroSkillCounter(EMMobaSkillType self, EMMobaSkillType op)
    {
        if (self == op)
            return HeroSkillCounter.None;

        if(self == EMMobaSkillType.Dart)
        {
            if (op == EMMobaSkillType.MeleeAttack)
                return HeroSkillCounter.Lose;
            else
                return HeroSkillCounter.Win;
        }
        else if(self == EMMobaSkillType.MeleeAttack)
        {
            if (op == EMMobaSkillType.RemotePoke)
                return HeroSkillCounter.Lose;
            else
                return HeroSkillCounter.Win;
        }
        else if (self == EMMobaSkillType.RemotePoke)
        {
            if (op == EMMobaSkillType.Dart)
                return HeroSkillCounter.Lose;
            else
                return HeroSkillCounter.Win;
        }
        else if(self == EMMobaSkillType.Protect)
        {
            if (op == EMMobaSkillType.Common || op == EMMobaSkillType.NONE)
                return HeroSkillCounter.Win;
            else
                return HeroSkillCounter.Lose;
        }
        else
        {
            return HeroSkillCounter.Lose;
        }
    }
    #endregion

    public static int HeroUnderstandMax
    {
        get
        {
            return 45;
        }
    }

    public static int SkillUnderstandMax
    {
        get
        {
            return 45;
        }
    }
}

#endregion

#region 转会

public static class EMDataFunctionRenewPlayerContract
{
    
    public static int[] gDuration = new int[4] { 1, 2, 3, 4 }; //续约合同 几个赛季可选

    public static double[] gPenalty = new double[3] { 0.8, 1, 1.5 }; //续约合同 几个违约金可选

    public static long GetExpectedSalary(EMTeamMember member)
    {
        //评估价（预期工资）*Random（A, B）, A = 1.5, B = 1.7
        double a = 1.5;
        double b = 1.7;
        System.Random r = new System.Random(member._data.id);
        double x = a + r.NextDouble() * (b - a);

        double salary = x * EMDataFunctionTeamMember.GetExpectSalary(member);
        return (long)salary;
    }

    public static long GetMaxExpectedSalary(EMTeamMember member)
    {
        return EMDataFunctionTeamMember.GetExpectSalary(member) * 3;
    }

    public static long GetPenalty(int index,EMTeamMember member)
    {
        double penalty = gPenalty[index] * EMDataFunctionTeamMember.GetPlayerValue(member);
        return (long)penalty; 
    }


    ///合同折算工资 = 月工资 * X + 合同长度 * Y + 签约费 * A + 比赛奖金 * B + 联赛奖金 * C + 违约金 * D
    //	X = 0.8, Y = 月工资 * 0.025, A = 0.03, B = 0.15, C = 0.01, D = 0.02
    public static float GetConvertSalary(ContractPlayerData contract)
    {
        return LuaManager.Instance.GetContractOfferRealValue(contract);
    }

    /// <summary>
    /// 获取合同时长（天数）
    /// </summary>
    /// <param name="date"></param>
    /// <param name="seasons"></param>
    /// <returns></returns>
    public static int GetContractDays(DateTime date, int seasons, bool isComplet)
    {
        int totalDays = 0;

        List<int> seasonStartDays = LuaManager.Instance._cfgSeasonStartDay;
        List<int> seasonEndDays = LuaManager.Instance._cfgSeasonEndDay;
        int dayOfYear = date.DayOfYear;
        int year = date.Year;

        int index = 0;

        if (isComplet)
        {
            for (int i = 0; i < seasonStartDays.Count; i++)
            {
                if (dayOfYear == seasonStartDays[i])
                {
                    index = i;
                }
            }
        }
        else
        {
            if (dayOfYear > seasonStartDays[seasonStartDays.Count - 1]) //本年内最后一个赛季
            {
                year++;
                if (dayOfYear <= seasonStartDays[seasonStartDays.Count - 1] + (seasonEndDays[seasonEndDays.Count - 1] - seasonStartDays[seasonStartDays.Count - 1]) / 2)
                {
                    totalDays += seasonEndDays[seasonEndDays.Count - 1] - dayOfYear + 1;
                    seasons--; //赛季进行不足一半 本赛季计入合同赛季数
                    if (seasons <= 0)
                        totalDays--;
                    else
                        totalDays += (DateTime.IsLeapYear(date.Year) ? 366 : 365) - seasonEndDays[seasonEndDays.Count - 1];
                }
                else
                {
                    totalDays += (DateTime.IsLeapYear(date.Year) ? 366 : 365) - dayOfYear + 1;
                }
            }
            else
            {
                for (int i = 0; i < seasonStartDays.Count; i++)
                {
                    if (dayOfYear > seasonStartDays[i])
                    {
                        index = i;
                    }
                }

                if (dayOfYear > seasonStartDays[index] + (seasonEndDays[index] - seasonStartDays[index]) / 2) //当前赛季剩余不足一半 本赛季剩余时间不计入合同赛季数
                {
                    totalDays += seasonStartDays[index + 1] - dayOfYear;
                    index++;
                }
                else
                {
                    totalDays += seasonStartDays[index + 1] - dayOfYear;
                    seasons--; //赛季进行不足一半 本赛季计入合同赛季数
                    if (seasons <= 0)
                        totalDays--;
                    index++;
                }
            }
        }

        totalDays += GetCompletContractDays(year, index, seasons);

        return totalDays;
    }

    static int GetCompletContractDays(int startYear, int index, int seaons)
    {
        int totalDays = 0;

        if (seaons <= 0) return totalDays;

        List<int> seasonStartDays = LuaManager.Instance._cfgSeasonStartDay;
        List<int> seasonEndDays = LuaManager.Instance._cfgSeasonEndDay;

        if(index + seaons > seasonStartDays.Count) //跨年
        {
            int years = (index + seaons) / seasonStartDays.Count;
            int num = (index + seaons) % seasonStartDays.Count;

            for (int i = 1; i < years; i++)
            {
                if (i == years - 1 && num == 0)
                    totalDays += seasonEndDays[seasonEndDays.Count - 1];
                else
                    totalDays += DateTime.IsLeapYear(startYear + i) ? 366 : 365;
            }
            
            totalDays += (DateTime.IsLeapYear(startYear) ? 366 : 365) - seasonStartDays[index]; //年内

            if (num > 0)
                totalDays += seasonEndDays[num - 1]; //年外
        }
        else //没跨年
        {
            totalDays = seasonEndDays[index + seaons - 1] - seasonStartDays[index];
        }

        return totalDays;
    }
}

public static class EMDataFunctionTransferContract
{
    //转会费 评估
    public static long GetExpectedTransferFee(EMTeamMember member)
    {
        //评估价（预期工资）*Random（A, B）, A = 1.5, B = 1.7
        double a = 1.5;
        double b = 1.7;
        System.Random r = new System.Random(member._data.id);
        double x = a + r.NextDouble() * (b - a);

        double salary = x * EMDataFunctionTeamMember.GetExpectSalary(member);
        return (long)salary;
    }

    public static long GetExpectedTransferFeeMin(EMTeamMember member)
    {
        //评估价（预期工资）*Random（A, B）, A = 1.5, B = 1.7
        double a = 1.5;
        double b = 1.7;
        System.Random r = new System.Random(member._data.id);
        double x = a + r.NextDouble() * (b - a);

        double salary = x * EMDataFunctionTeamMember.GetExpectSalary(member) * 0.7f;
        return (long)salary;
    }

    public static long GetMaxExpectedSalary(EMTeamMember member)
    {
        return EMDataFunctionTeamMember.GetExpectSalary(member) * 3;
    }

    //折算价 = 直接费用 – IF（日期 == 立即，True = 选手身价* A, False = 0） + 分期总额* 分期参数 + 出场加付* 出场参数 + 联赛升级加付* B + 下次出售百分比* 选手身价 * C
    public static long GetConvertTransferFee(ContractTransferData contract)
    {
        double fee = 0;
        double A = 8;
        double B = 0.2;
        double C = 0.2;
        double D = 0.2;

        fee = contract.transferFee;
        return (long)fee;
    }

    public static int GetContractResponseTypeParam(NegotiateContractResponseType type)
    {
        switch(type)
        {
            case NegotiateContractResponseType.JustBeenFiredByPlayer:
                return 30;    //JustBeenFiredByPlayer，上次合同被解雇，状态还没有过期，设定一个过期期限（30天）。
            case NegotiateContractResponseType.CanceledNegotiation:
                return 15;   //CanceledNegotiation, 上次商定的报价被拒绝，状态还没有过期，设定一个过期期限（15天）。
            case NegotiateContractResponseType.JustStartedANewContract:
                return 90; //合同刚签3个月
            case NegotiateContractResponseType.WontRenewContractTooEarly:
                return 90; //TooEarlyToRenew，续约在合同到期前3个月
            case NegotiateContractResponseType.WontRenewContract:
                return -5;
        }
        return 0;
    }


}

#endregion

#region 赛季

public static class EMDataFunctionLeague
{
    public static int gYearSeasonLength = 2; //一年有几个赛季
    public static int gSeasonMonthLength = 6; //一年有几个赛季

    /// <summary>
    /// 战队排名对应的声望
    /// </summary>
    /// <param name="rank"></param>
    /// <returns></returns>
    public static int LeagueTeamReputation(int rank)
    {
        int reputation = 0;
        if (rank <= 10)
        {
            reputation = 950 - 100 * (rank - 1);
        }
        else
        {
            reputation = 50 - (rank - 10);
        }
        return reputation;
    }
}

#endregion
