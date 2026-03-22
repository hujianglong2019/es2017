using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UnityEngine;
using rail;
 

[Serializable]
public class EMAchivementManager_Wegame
{
    public class AchievementInfo
    {
        public string name;
        public string description;
        public string display_name;
        public int achieved;
        public uint achieved_time;
        public int icon_index;
        public string icon_url;
        public string unachieved_icon_url;
        public bool is_process;
        public uint cur_value;
        public uint unlock_value;
    }

    public enum StatType
    {
        moba_world_champion,
        fps_world_champion,
        moba_league_champion,
        fps_league_champion,
        moba_mid_season_champion,
        fps_mid_season_champion,
    }

    public Dictionary<string, AchievementInfo> _achievementInfo = new Dictionary<string, AchievementInfo>();

    private IRailPlayerAchievement _player_achievement;
    private IRailPlayerStats _player_stats;
    private bool _init_player_stats;
    private bool _init_player_achievement;

    public void Init()
    {
        if (!WeGameManager.Initialized)
            return;

        IRailAchievementHelper achievement_helper = rail_api.RailFactory().RailAchievementHelper();

        RailID player = new RailID(0);
        _player_achievement = achievement_helper.CreatePlayerAchievement(player);

        WeGameModManager._callBackHelper.RegisterCallback(RAILEventID.kRailEventAchievementPlayerAchievementReceived, OnPlayerAchievementReceived);
        RailResult result = _player_achievement.AsyncRequestAchievement("AsyncRequestAchievement");
        _init_player_achievement = false;
        if (result!= RailResult.kSuccess)
        {
            Debug.Log("AsyncRequestAchievement - Failed!" + result.ToString());
        }

        IRailStatisticHelper stats_helper = rail_api.RailFactory().RailStatisticHelper();
        _player_stats = stats_helper.CreatePlayerStats(player);
        WeGameModManager._callBackHelper.RegisterCallback(RAILEventID.kRailEventStatsPlayerStatsReceived, OnPlayerStatsReceived);
        result = _player_stats.AsyncRequestStats("AsyncRequestStats");
        _init_player_stats = false;
        if (result != RailResult.kSuccess)
        {
            Debug.Log("AsyncRequestStats - Failed!" + result.ToString());
        }

    }

    public void SaveAchivement()
    {
        if (!WeGameManager.Initialized)
            return;

        if(_init_player_stats)
            _player_stats.AsyncStoreStats("AsyncStoreStats");

        if (_init_player_achievement)
            _player_achievement.AsyncStoreAchievement("AsyncStoreStats");
    }

    void OnPlayerAchievementReceived(RAILEventID event_id, EventBase resultdata)
    {
        if (event_id != RAILEventID.kRailEventAchievementPlayerAchievementReceived || !(resultdata is PlayerAchievementReceived))
            return;

        WeGameModManager._callBackHelper.UnregisterCallback(RAILEventID.kRailEventAchievementPlayerAchievementReceived, OnPlayerAchievementReceived);

        PlayerAchievementReceived result = resultdata as PlayerAchievementReceived;

        if (result.result == RailResult.kSuccess)
        {
            Debug.Log("PlayerAchievementReceived - Success!");

            List<string> achievementName = new List<string>();
            _player_achievement.GetAllAchievementsName(achievementName);

            for (int i=0;i< achievementName.Count; i++)
            {
                string name = achievementName[i];
                string info;
                _player_achievement.GetAchievementInfo(name, out info);
                DebugManager.Log(info);
                AchievementInfo achievementInfo = JsonUtility.FromJson<AchievementInfo>(info);
                _achievementInfo[name] = achievementInfo;
            }

            _init_player_achievement = true;

            GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement001");
            GameManager.Instance._achivementManager_Wegame.UpdateAchievement("achivement009");
        }
        else
        {
            Debug.Log("PlayerAchievementReceived - Failed!");
            _init_player_achievement = false;
        }
    }

    void OnPlayerStatsReceived(RAILEventID event_id, EventBase resultdata)
    {
        if (event_id != RAILEventID.kRailEventStatsPlayerStatsReceived || !(resultdata is PlayerStatsReceived))
            return;

        WeGameModManager._callBackHelper.UnregisterCallback(RAILEventID.kRailEventStatsPlayerStatsReceived, OnPlayerStatsReceived);

        PlayerStatsReceived result = resultdata as PlayerStatsReceived;

        if (result.result == RailResult.kSuccess)
        {
            Debug.Log("OnPlayerStatsReceived - Success!");
            _init_player_stats = true;
        }
        else
        {
            Debug.Log("OnPlayerStatsReceived - Failed!");
            _init_player_stats = false;
        }
    }


    #region Achievement

    public void MakeAchievement(string name)
    {
        if(WeGameManager.Initialized && _player_achievement!=null)
        {
            if (!_achievementInfo.ContainsKey(name))
                return;

            if (_achievementInfo[name].achieved == 1)
                return;

            _player_achievement.MakeAchievement(name);
            _achievementInfo[name].achieved = 1;

            GameManager.Instance._achivementManager_Wegame.SaveAchivement();
        }
          
    }

    public void AddAchievement(string name,uint value)
    {
        if (WeGameManager.Initialized && _player_achievement != null)
        {
            if (!_achievementInfo.ContainsKey(name))
                return;

            if (!_achievementInfo[name].is_process)
                return;

            if (_achievementInfo[name].achieved==1)
                return;

            _achievementInfo[name].cur_value += value;
            if (_achievementInfo[name].cur_value > _achievementInfo[name].unlock_value)
                _achievementInfo[name].cur_value = _achievementInfo[name].unlock_value;

            _player_achievement.AsyncTriggerAchievementProgress(name, _achievementInfo[name].cur_value);

            GameManager.Instance._achivementManager_Wegame.SaveAchivement();
        }
    }

    public void SetAchievement(string name, uint value)
    {
        if (WeGameManager.Initialized && _player_achievement != null)
        {
            if (!_achievementInfo.ContainsKey(name))
                return;

            if (!_achievementInfo[name].is_process)
                return;

            if (_achievementInfo[name].achieved == 1)
                return;

            if (_achievementInfo[name].cur_value< value)
            {
                _achievementInfo[name].cur_value = value;
                if (_achievementInfo[name].cur_value > _achievementInfo[name].unlock_value)
                    _achievementInfo[name].cur_value = _achievementInfo[name].unlock_value;
                _player_achievement.AsyncTriggerAchievementProgress(name, _achievementInfo[name].cur_value);

                GameManager.Instance._achivementManager_Wegame.SaveAchivement();
            }
        }
    }

    public void ReSetAchievement(string name, uint value)
    {
        if (WeGameManager.Initialized && _player_achievement != null)
        {
            if (!_achievementInfo.ContainsKey(name))
                return;

            if (!_achievementInfo[name].is_process)
                return;

            _achievementInfo[name].cur_value = value;
            if (_achievementInfo[name].cur_value > _achievementInfo[name].unlock_value)
                _achievementInfo[name].cur_value = _achievementInfo[name].unlock_value;
            _player_achievement.AsyncTriggerAchievementProgress(name, _achievementInfo[name].cur_value);
            GameManager.Instance._achivementManager_Wegame.SaveAchivement();
        }
    }

    public void UpdateAchievement(string name)
    {
        if (!WeGameManager.Initialized)
            return;

        if (name== "achivement001")//MOBA和FPS都拿到世界赛冠军，季中赛冠军，超级联赛冠军总共6座奖杯
        {
           int score = _achievementInfo[StatType.fps_league_champion.ToString()].achieved;
            score += _achievementInfo[StatType.moba_league_champion.ToString()].achieved;
            score += _achievementInfo[StatType.fps_mid_season_champion.ToString()].achieved;
            score += _achievementInfo[StatType.moba_mid_season_champion.ToString()].achieved;
            score += _achievementInfo[StatType.fps_world_champion.ToString()].achieved;
            score += _achievementInfo[StatType.moba_world_champion.ToString()].achieved;
            ReSetAchievement(name, (uint)score);
        }
        else if (name == "achivement009")//MOBA和FPS都拿到世界赛冠军
        {
            int score = _achievementInfo[StatType.fps_world_champion.ToString()].achieved;
            score += _achievementInfo[StatType.moba_world_champion.ToString()].achieved;
            ReSetAchievement(name, (uint)score);
        }
    }
    #endregion


    #region Stat

    public int GetStat_Int(string name)
    {
        if (!WeGameManager.Initialized)
            return 0;

        int value = 0;
        _player_stats.GetStatValue(name, out value);
        return value;
    }

    public double GetStat_Double(string name)
    {
        if (!WeGameManager.Initialized)
            return 0;

        double value = 0;
        _player_stats.GetStatValue(name, out value);
        return value;
    }

    public void SetStat_Int(string name,int value)
    {
        if(WeGameManager.Initialized && _player_stats!= null && _init_player_stats)
        {
            _player_stats.SetStatValue(name, value);
            GameManager.Instance._achivementManager_Wegame.SaveAchivement();
        }
    }

    public void SetStat_Double(string name,double value)
    {
        if (WeGameManager.Initialized && _player_stats != null && _init_player_stats)
        {
            _player_stats.SetStatValue(name, value);
            GameManager.Instance._achivementManager_Wegame.SaveAchivement();
        }
    }

    #endregion
}
