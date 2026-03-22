using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UnityEngine;

public class GameAchievement : EMData
{
    //Common Data
    public string AchiveName;
    public int StatControl;
    public string StatName;
    public float StatParam;
    public string Description;

    //Local Data
    //public float Progress;
    //public bool IsSteamEarned;

    //public void CopyLocalData(GameAchievement source)
    //{
    //    Progress = source.Progress;
    //    IsSteamEarned = source.IsSteamEarned;
    //}

    //public void InitLocalData()
    //{
    //    Progress = 0;
    //    IsSteamEarned = false;
    //}
}

[Serializable]
public class EMAchivementManager
{
    [NonSerialized]
    public Dictionary<string, GameAchievement> Achivements;

    [NonSerialized]
    private CGameID m_GameID;
    [NonSerialized]
    private Steamworks.Callback<UserStatsReceived_t> m_UserStatsReceived;
    [NonSerialized]
    private Steamworks.Callback<UserStatsStored_t> m_UserStatsStored;
    [NonSerialized]
    private Steamworks.Callback<UserAchievementStored_t> m_UserAchievementStored;

    [NonSerialized]
    private bool SteamLoaded;
    [NonSerialized]
    private bool AchivementCompleted;
    [NonSerialized]
    private bool RequestFromSteam;

    public bool SteamActive
    {
        get
        {
#if UNITY_EDITOR
            return false;
#endif 
            return SteamManager.Initialized;
        }
    }
    public bool SteamOnline
    {
        get
        {
            return this.SteamActive && this.SteamLoaded;
        }
    }

    public void ResetAchievement()
    {

    }

    public GameAchievement GetAchievement(string key)
    {
        return null;
    }

    private void LoadAchivementCfg()
    {
        if (null == Achivements)
            Achivements = new Dictionary<string, GameAchievement>();

        LuaManager.Instance.DoFile("CfgAchivements.lua");
        LuaInterface.LuaDictTable achives = LuaManager.Instance.GetTable("CfgAchivements").ToDictTable();
        foreach (var achive in achives)
        {
            LuaInterface.LuaTable t = (LuaInterface.LuaTable)achive.Value;
            GameAchievement a = new GameAchievement();
            a.LoadCfg(t);

            //GameAchievement b;
            //if (Achivements.TryGetValue(a.AchiveName, out b))
            //{
            //    a.CopyLocalData(b);
            //    Achivements[a.AchiveName] = a;
            //}
            //else
            {
                //a.InitLocalData();
                Achivements.Add(a.AchiveName, a);
            }
        }
    }

    private void SteamInitialize()
    {
        if (!this.SteamActive)
        {
            return;
        }
        this.m_GameID = new CGameID(SteamUtils.GetAppID());
        this.m_UserStatsReceived = Steamworks.Callback<UserStatsReceived_t>.Create(new Steamworks.Callback<UserStatsReceived_t>.DispatchDelegate(this.OnUserStatsReceived));
        this.m_UserStatsStored = Steamworks.Callback<UserStatsStored_t>.Create(new Steamworks.Callback<UserStatsStored_t>.DispatchDelegate(this.OnUserStatsStored));
        this.m_UserAchievementStored = Steamworks.Callback<UserAchievementStored_t>.Create(new Steamworks.Callback<UserAchievementStored_t>.DispatchDelegate(this.OnAchievementStored));
        this.SteamLoaded = false;
    }

    private void OnUserStatsReceived(UserStatsReceived_t pCallback)
    {
        if (!this.SteamActive)
        {
            return;
        }
        if ((ulong)this.m_GameID == pCallback.m_nGameID)
        {
            if (pCallback.m_eResult == EResult.k_EResultOK)
            {
                this.SteamLoaded = true;
                AchivementCompleted = true;
                //Debug.LogError("RequestStats - successed, " + pCallback.m_eResult);
            }
            else
            {
                Utility.LogError("RequestStats - failed, " + pCallback.m_eResult);
            }
        }
    }
    private void OnUserStatsStored(UserStatsStored_t pCallback)
    {
        //if ((ulong)this.m_GameID != pCallback.m_nGameID || pCallback.m_eResult == EResult.k_EResultOK)
        //{
        //    Debug.LogError("Stats Stored Successfully!");
        //}
    }
    private void OnAchievementStored(UserAchievementStored_t pCallback)
    {
        //if ((ulong)this.m_GameID == pCallback.m_nGameID)
        //{
        //    Debug.LogError("Achievement Stored Successfully!");
        //}
    }

    void RefreshAchivement()
    {
        //foreach (var a in Achivements)
        //{
        //    bool achived = false;
        //    if (SteamUserStats.GetAchievement(a.Value.AchiveName, out achived))
        //    {
        //        a.Value.IsSteamEarned = achived;
        //    }
        //    else
        //    {
        //        Debug.LogError("Fail to find achivement " + a.Value.AchiveName);
        //    }
        //}
    }

    public void UnlockAchievement(string achivement)
    {
        if (!SteamActive)
        {
            return;
        }

        GameAchievement ach;
        if(!Achivements.TryGetValue(achivement, out ach))
        {
            Utility.LogError("SteamAchivement ----- Fail to find achivement " + achivement);
            return;
        }

        //if (ach.IsSteamEarned)
        //{
        //    return;
        //}
        //ach.IsSteamEarned = true;
        if(!SteamUserStats.SetAchievement(ach.AchiveName))
        {
            bool earn = false;
            if(!SteamUserStats.GetAchievement(ach.AchiveName, out earn))
            {
                Utility.LogError("SteamAchivement ----- Fail to find steam achivement " + ach.AchiveName);
                return;
            }

            if(!earn)
                Utility.LogError("SteamAchivement ----- Fail to unlock steam achivement " + ach.AchiveName);
            return;
        }
        if (!SteamUserStats.StoreStats())
        {
            Utility.LogError("SteamAchivement ----- Failed to store Steam achivement");
        }
    }

    public void SetStat(string stat, int inValue)
    {
        if (!SteamActive)
        {
            return;
        }

        if (!SteamUserStats.SetStat(stat, inValue))
        {
            int curValue = 0;
            if (!SteamUserStats.GetStat(stat, out curValue))
            {
                Utility.LogError("SteamAchivement ----- Failed to find Steam stat " + stat);
                return;
            }

            if (inValue > curValue)
                Utility.LogError("SteamAchivement ----- Failed to set Steam stat " + stat + " to " + inValue);
            return;
        }
        if (!SteamUserStats.StoreStats())
        {
            Utility.LogError("SteamAchivement ----- Failed to store Steam stats");
        }
    }

    public void SetStatByAchivement(string achivement, int inValue)
    {
        if (!SteamActive)
        {
            return;
        }

        GameAchievement ach;
        if (!Achivements.TryGetValue(achivement, out ach))
        {
            Utility.LogError("SteamAchivement ----- Fail to find achivement " + achivement);
            return;
        }

        SetStat(ach.StatName, inValue);
    }

    public void Init()
    {
        SteamInitialize();
        LoadAchivementCfg();
    }

    public void Init(EMAchivementManager other)
    {
        SteamInitialize();
        Achivements = other.Achivements;
    }

    public void Update()
    {
        if (!SteamActive)
        {
            return;
        }
        if (!RequestFromSteam)
        {
            if (!SteamActive)
            {
                RequestFromSteam = true;
                return;
            }
            bool odpowiedzSteama = SteamUserStats.RequestCurrentStats();
            RequestFromSteam = odpowiedzSteama;
        }
        //if (!SteamLoaded)
        //{
        //    return;
        //}
        if (AchivementCompleted)
        {
            InitSteamPublicStat();
            AchivementCompleted = false;
        }
    }

    #region Local Stat

    private int _mWinsInRow = 0;
    private int _mWins = 0;

    private int _signFreeMembers = 0;
    private int _sellMembers = 0;

    public void GameWin()
    {
        _mWins++;
        _mWinsInRow++;

        if(_mWins <= Achivements["achivement003"].StatParam)
            SetStatByAchivement("achivement003", _mWins); //总胜场统计
        if(_mWinsInRow <= Achivements["achivement002"].StatParam)
            SetStatByAchivement("achivement002", _mWinsInRow); //连胜统计
    }

    public void GameLose()
    {
        _mWinsInRow = 0;
    }

    public void SignFreeMember()
    {
        _signFreeMembers++;
        if (_signFreeMembers <= Achivements["achivement006"].StatParam)
            SetStatByAchivement("achivement006", _signFreeMembers); //招募自由选手统计
    }

    public void SellMember()
    {
        _sellMembers++;
        if (_sellMembers <= Achivements["achivement007"].StatParam)
            SetStatByAchivement("achivement007", _sellMembers); //出售选手统计
    }

    public void Income(long money)
    {
        money = GameManager.Instance._game._finance._circulatingFund;
        if (money > 100000000)
            money = 100000000;
        SetStatByAchivement("achivement010", Convert.ToInt32(money)); //总资金统计
    }

    #endregion

    #region Public Stat

    private int _steamCupNum, _steamTitleNum;
    private int _steamCupValue, _steamTitleValue;

    void InitSteamPublicStat()
    {
        if(!SteamUserStats.GetStat("stat_cupsbybinary", out _steamCupNum)) //奖杯数量参数值
        {
            Utility.LogError("SteamAchivement ----- Fail to get stat_cupsbybinary from steam");
        }

        if (!SteamUserStats.GetStat("stat_titlesbybinary", out _steamTitleNum)) //最高奖数量参数值
        {
            Utility.LogError("SteamAchivement ----- Fail to get stat_titlesbybinary from steam");
        }

        if (!SteamUserStats.GetStat("stat_achivement001", out _steamCupValue)) //奖杯成就参数值
        {
            Utility.LogError("SteamAchivement ----- Fail to get stat_achivement001 from steam");
        }

        if (!SteamUserStats.GetStat("stat_achivement009", out _steamTitleValue)) //最高级成就参数值
        {
            Utility.LogError("SteamAchivement ----- Fail to get stat_achivement009 from steam");
        }
    }

    public void WinCup(int level, int rank)
    {
        if(level == 4 && rank == 1)
        {
            int titleNum = 0;

            if(GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.FPS)
            {
                titleNum = 1;
            }
            else
            {
                titleNum = 2;
            }


            //记录双料冠军统计
            if(!Utility.ContainBinary(_steamTitleNum, titleNum))
            {
                _steamTitleNum += titleNum;
                _steamTitleValue++;

                if (_steamTitleNum > 3)
                    _steamTitleNum = 3;

                SetStat("stat_titlesbybinary", _steamTitleNum);

                if (_steamTitleValue <= Achivements["achivement009"].StatParam)
                    SetStatByAchivement("achivement009", _steamTitleValue);
            }

            //Debug.Log(_steamTitleNum + "   " + titleNum);
        }

        if (rank <= 3)
        {
            int cupNum = (level - 1) * 3 - rank;
            
            //获取新奖杯统计
            if(!Utility.ContainBinary(_steamCupNum, cupNum))
            {
                _steamCupNum += 1 << cupNum;
                _steamCupValue++;
                SetStat("stat_cupsbybinary", _steamCupNum);
                SetStatByAchivement("achivement001", _steamCupValue);
            }

            //Debug.Log(_steamCupNum + "   " + cupNum);
        }
    }

    #endregion
}
