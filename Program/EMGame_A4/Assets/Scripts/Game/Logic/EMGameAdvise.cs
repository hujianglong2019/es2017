using UnityEngine;
using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using LuaInterface;
using System.Linq;
using XL.Game.Language;

[Serializable]
public class EMGameAdvise
{
    public enum AdviseType
    {
        PlayerDialog,
        PlayerWaitToSee,
        PlayerNoTraining,
        PlayerCanResearchSkill,
        PlayerCanResearchKnowledge,
        PlayerUpgrading,

        StaffSearchPlayers = 100,

        ClubFacilityBuild=200,
        ClubRecruitCoach,
        ClubRecruitAnalyst,
    }

    [Serializable]
    public class PlayerAdvise
    {
        public AdviseType _adviseType;
        public DateTime _adviseTime;

        public PlayerAdvise(AdviseType type, DateTime time)
        {
            this._adviseType = type;
            this._adviseTime = time;
        }
    }

    [Serializable]
    public class ClubAdvise
    {
        public AdviseType _adviseType;
        public DateTime _adviseTime;

        public ClubAdvise(AdviseType type, DateTime time)
        {
            this._adviseType = type;
            this._adviseTime = time;
        }
    }

    [Serializable]
    public class StaffAdvise
    {
        public AdviseType _adviseType;
        public DateTime _adviseTime;

        public StaffAdvise(AdviseType type, DateTime time)
        {
            this._adviseType = type;
            this._adviseTime = time;
        }
    }

    public Dictionary<int, List<PlayerAdvise>> _playerAdvises = new Dictionary<int, List<PlayerAdvise>>();
    public List<ClubAdvise> _clubAdvises = new List<ClubAdvise>();
    public Dictionary<int, List<StaffAdvise>> _staffAdvises = new Dictionary<int, List<StaffAdvise>>();

    /// <summary>
    /// 更新所有游戏提示
    /// </summary>
    public void UpdateGameAdvise()
    {
        List<EMTeamMember> members = GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember();
        for (int i = 0; i < members.Count; i++)
        {
            EMTeamMember member = members[i];
            if(PlayerNeedTraining(member))
            {
                AddPlayerAdvise(member,new PlayerAdvise(AdviseType.PlayerNoTraining,GameManager.Instance._game.CurrentDate));
            }
            else
            {
                RemovePlayerAdvise(member, new PlayerAdvise(AdviseType.PlayerNoTraining, GameManager.Instance._game.CurrentDate));
            }

            if(PlayerUpgrading(member))
            {
                AddPlayerAdvise(member, new PlayerAdvise(AdviseType.PlayerUpgrading, GameManager.Instance._game.CurrentDate));
            }
            else
            {
                RemovePlayerAdvise(member, new PlayerAdvise(AdviseType.PlayerUpgrading, GameManager.Instance._game.CurrentDate));
            }

            if (PlayerWaitToSee(member))
            {
                AddPlayerAdvise(member, new PlayerAdvise(AdviseType.PlayerWaitToSee, GameManager.Instance._game.CurrentDate));
            }
            else
            {
                RemovePlayerAdvise(member, new PlayerAdvise(AdviseType.PlayerWaitToSee, GameManager.Instance._game.CurrentDate));
            }

            if (CanResearchSkill(member))
            {
                AddPlayerAdvise(member, new PlayerAdvise(AdviseType.PlayerCanResearchSkill, GameManager.Instance._game.CurrentDate));
            }
            else
            {
                RemovePlayerAdvise(member, new PlayerAdvise(AdviseType.PlayerCanResearchSkill, GameManager.Instance._game.CurrentDate));
            }

            if (PlayerWantToTalk(member))
            {
                AddPlayerAdvise(member, new PlayerAdvise(AdviseType.PlayerDialog, GameManager.Instance._game.CurrentDate));
            }
            else
            {
                RemovePlayerAdvise(member, new PlayerAdvise(AdviseType.PlayerDialog, GameManager.Instance._game.CurrentDate));
            }
        }

        if(NeedBuildFacility())
            AddClubAdvise(new ClubAdvise(AdviseType.ClubFacilityBuild, GameManager.Instance._game.CurrentDate));
        else RemoveClubAdvise(new ClubAdvise(AdviseType.ClubFacilityBuild, GameManager.Instance._game.CurrentDate));

        if (NeedRecuritCoach())
            AddClubAdvise(new ClubAdvise(AdviseType.ClubRecruitCoach, GameManager.Instance._game.CurrentDate));
        else RemoveClubAdvise(new ClubAdvise(AdviseType.ClubRecruitCoach, GameManager.Instance._game.CurrentDate));

        if (NeedRecuritAnalyst())
            AddClubAdvise(new ClubAdvise(AdviseType.ClubRecruitAnalyst, GameManager.Instance._game.CurrentDate));
        else RemoveClubAdvise(new ClubAdvise(AdviseType.ClubRecruitAnalyst, GameManager.Instance._game.CurrentDate));

        for (int i=0;i<GameManager.Instance._game._staffManager.observers.Count;i++)
        {
            EMStaff staff = GameManager.Instance._game.GetStaff(GameManager.Instance._game._staffManager.observers[i]);

            if(IsObserverIdle(staff as EMStaffObserver))
                AddStaffAdvise(staff, new StaffAdvise(AdviseType.StaffSearchPlayers, GameManager.Instance._game.CurrentDate));
            else RemoveStaffAdvise(staff, new StaffAdvise(AdviseType.StaffSearchPlayers, GameManager.Instance._game.CurrentDate));
        }
        
    }

    /// <summary>
    /// 新增选手相关建议提示
    /// </summary>
    /// <param name="member"></param>
    /// <param name="advise"></param>
    void AddPlayerAdvise(EMTeamMember member, PlayerAdvise advise)
    {
        if (!this._playerAdvises.ContainsKey(member._data.id))
        {
            this._playerAdvises.Add(member._data.id, new List<PlayerAdvise>());
        }

        List<PlayerAdvise> advises = this._playerAdvises[member._data.id];
        if(advises.Find(x=>x._adviseType == advise._adviseType)==null)
        {
            advises.Add(advise);
        }
    }

   /// <summary>
   /// 删除这一类的提示
   /// </summary>
   /// <param name="member"></param>
   /// <param name="advise"></param>
    void RemovePlayerAdvise(EMTeamMember member, PlayerAdvise advise)
    {
        if (!this._playerAdvises.ContainsKey(member._data.id))
        {
            this._playerAdvises.Add(member._data.id, new List<PlayerAdvise>());
        }

        List<PlayerAdvise> advises = this._playerAdvises[member._data.id];
        PlayerAdvise a = advises.Find(x => x._adviseType == advise._adviseType);
        if (a != null)
        {
            advises.Remove(a);
        }
    }


    /// <summary>
    /// 新增选手相关建议提示
    /// </summary>
    /// <param name="member"></param>
    /// <param name="advise"></param>
    void AddStaffAdvise(EMStaff staff, StaffAdvise advise)
    {
        if (!this._staffAdvises.ContainsKey(staff._data.id))
        {
            this._staffAdvises.Add(staff._data.id, new List<StaffAdvise>());
        }

        List<StaffAdvise> advises = this._staffAdvises[staff._data.id];
        if (advises.Find(x => x._adviseType == advise._adviseType) == null)
        {
            advises.Add(advise);
        }
    }

    /// <summary>
    /// 删除这一类的提示
    /// </summary>
    /// <param name="member"></param>
    /// <param name="advise"></param>
    void RemoveStaffAdvise(EMStaff staff, StaffAdvise advise)
    {
        if (!this._staffAdvises.ContainsKey(staff._data.id))
        {
            this._staffAdvises.Add(staff._data.id, new List<StaffAdvise>());
        }

        List<StaffAdvise> advises = this._staffAdvises[staff._data.id];
        StaffAdvise a = advises.Find(x => x._adviseType == advise._adviseType);
        if (a != null)
        {
            advises.Remove(a);
        }
    }

    void AddClubAdvise(ClubAdvise advise)
    {
        if (this._clubAdvises.Find(x => x._adviseType == advise._adviseType) == null)
        {
            _clubAdvises.Add(advise);
        }
    }

    void RemoveClubAdvise(ClubAdvise advise)
    {
        ClubAdvise ad = this._clubAdvises.Find(x => x._adviseType == advise._adviseType);
        if(ad != null)
        {
            _clubAdvises.Remove(ad);
        }
    }


    #region Player 检测
    /// <summary>
    /// 选手是否在训练
    /// </summary>
    /// <param name="member"></param>
    /// <returns></returns>
    public static bool PlayerNeedTraining(EMTeamMember member)
    {
        if(!GameManager.Instance._game._trainingManager._trainingPlanData.ContainsKey(member._data.id))
            return false;

        TrainingData trainingData = GameManager.Instance._game._trainingManager._trainingPlanData[member._data.id];

        if(trainingData._trainingPlan.id==0)
        {
            if (member.experienceCurrent <= 6)
                return false;

            if (member.enduranceCurrent <= 4)
                return false;

            if (member.PotentialIsFull)
                return false;

            TimeSpan span = GameManager.Instance._game.CurrentDate.Subtract(member.LastTrainingDate);
            if (span.Days < 60)
                return false;

            return true;
        }
 
        return false;
    }

    /// <summary>
    /// 对话
    /// </summary>
    /// <param name="member"></param>
    /// <returns></returns>
    public static bool PlayerWantToTalk(EMTeamMember member)
    {
        for (int i = GameManager.Instance._game._dialogEventManager._dialogEvents.Count - 1; i >= 0; i--)
        {
            EMTeamMember sender = GameManager.Instance._game.GetTeamMember(GameManager.Instance._game._dialogEventManager._dialogEvents[i].senderID);
            if (sender!=null  && sender._data.id == member._data.id)
            {
                return true;
            }
        }

        return false;
    }


    /// <summary>
    /// 是否有观望事件
    /// </summary>
    /// <param name="member"></param>
    /// <returns></returns>
    public static bool PlayerWaitToSee(EMTeamMember member)
    {
        if (member.HaveWaitAndSee())
            return true;

        return false;
    }

    /// <summary>
    /// 是否在潜力突破
    /// </summary>
    /// <param name="member"></param>
    /// <returns></returns>
    public static bool PlayerUpgrading(EMTeamMember member)
    {
        if (member.upgradeData.state == MemberUpgradeState.Doing)
        {
            LuaManager.CfgTeamMemberClaim upgradeClaim = member.GetUpgradeClaim();
            if (null != upgradeClaim)
            {
                return true;
            }
        }
        return false;
    }

    public static bool CanResearchSkill(EMTeamMember member)
    {
        if(member._data.game == EMGameType.MOBA)
        {
            if (GameManager.Instance._game._researchManager.IsMemberResearching(member._data.id))
                return false;

            List<EMTeamMember.MemberSkillData> heroSkills = member.HeroPool();
            foreach (var heroSkill in heroSkills)
            {
                int level =  member.GetHeroSkillLevel(heroSkill.id);
                int exp = member.GetTargetHeroUnderstandExp(heroSkill.id.ToString());
                if(level<5)
                {
                    int needExp = LuaManager.Instance.GetHeroUnderstandConsume(level + 1);
                    if (exp > needExp)
                        return true;
                }
            }
        }

        return false;
    }

    #endregion

    #region Staff 检测

    public bool IsObserverIdle(EMStaffObserver observer)
    {
        if(observer.IsInvestigating || observer.IsSeeking)
            return false;
        return true;
    }

    #endregion

    #region Club 检测


    bool NeedBuildFacility()
    {
        if (GameManager.Instance._game._roomBuilding > 0)
            return false;

        //home levelup
        if(LuaManager.Instance.CanHomeLevelUp())
        {
            LuaManager.CfgRoomData home = LuaManager.Instance.GetFacilityRoomData((int)EMRoomType.Home, GameManager.Instance._game._facilityLevel+1);

            if ( GameManager.Instance._game._finance.CirculatingFund >= home.cost2)
            {
                return true;
            }
        }

        //room build
        for (int i = 0; i < LuaManager.Instance._cfgFacilityData[GameManager.Instance._game._facilityLevel - 1].room.Length; i++)
        {
            EMRoomType roomType = (EMRoomType)Enum.Parse(typeof(EMRoomType), LuaManager.Instance._cfgFacilityData[GameManager.Instance._game._facilityLevel - 1].room[i]);

            if(LuaManager.Instance.GetRoomIsAvailable((int)roomType) && GameManager.Instance._game.GetRoomLevel(roomType) < UIFacility.MaxLevel)
            {
                LuaManager.CfgRoomData nextRoom = LuaManager.Instance.GetFacilityRoomData((int)roomType, GameManager.Instance._game.GetRoomLevel(roomType)+1);

                if (GameManager.Instance._game._finance.CirculatingFund >= nextRoom.cost2)
                    return true;
            }
               
        }

        return false;
    }

    bool NeedRecuritCoach()
    {
        if (!GameManager.Instance._game._staffManager.CanRecruitCoach)
            return false;

        if(GameManager.Instance._game._staffManager.CoachRecruitTime>0)
            return false;

        return true;
    }

    bool NeedRecuritAnalyst()
    {
        if (!GameManager.Instance._game._staffManager.CanRecruitObserver)
            return false;

        if (GameManager.Instance._game._staffManager.ObserverRecruitTime > 0)
            return false;

        return true;
    }

    #endregion
}
