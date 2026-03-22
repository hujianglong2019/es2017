using System;
using UnityEngine;
using System.Collections.Generic;


public enum MemberUpgradeState
{
    No,
    Avaliable,
    Doing,
    Failed,
    Success,
}

/// <summary>
/// 潜力突破
/// </summary>
public partial class EMTeamMember
{
    /// <summary>
    /// 条件是否满足
    /// </summary>
    /// <returns></returns>
    /// 
    public static bool IsClaimAchieve(EMTeamMember member, EMTeam team, int claimId)
    {
        LuaManager.CfgTeamMemberClaim claim = LuaManager.Instance.GetTeamMemberClaim(claimId);
        if (claim != null)
            return IsClaimAchieve(member, team, claim);
        return false;
    }
    public static bool IsClaimAchieve(EMTeamMember member, EMTeam team, LuaManager.CfgTeamMemberClaim claim)
    {
        try
        {
            switch (claim.IDType)
            {

                #region 战队的国籍
                case EMTeamMemberClaimID.TeamNation:

                    string tragetNation = claim.param[0];
                    EMNation teamNationName = EMNation.CHN;
                    if (tragetNation == "SELF")
                        teamNationName = member._data.nation;
                    else teamNationName = (EMNation)Enum.Parse(typeof(EMNation), tragetNation);

                    if (team.GetClub()._data.nation == teamNationName)
                        return true;

                    break;
                #endregion

                #region 队内选手的国籍（队内有3名中国选手）{国籍,人数}

                case EMTeamMemberClaimID.MemberNation:

                    string nationStr = claim.param[0];
                    int teamMemberCount = int.Parse(claim.param[1]);

                    EMNation name = member._data.nation;
                    if (nationStr != "SELF")
                        name = (EMNation)Enum.Parse(typeof(EMNation), nationStr);

                    int count = 0;
                    foreach (var m in team.GetAllTeamMember())
                    {
                        if (m._data.nation == name)
                            count++;
                    }

                    if (count >= teamMemberCount)
                        return true;

                    break;
                #endregion

                #region 俱乐部设施{0:S}等级{1:S}级 {设施名,等级}

                case EMTeamMemberClaimID.ClubLevel:
                    string facilityName = claim.param[0];
                    int facilityLevel = int.Parse(claim.param[1]);

                    EMRoomType roomType = (EMRoomType)Enum.Parse(typeof(EMRoomType), facilityName);
                    int roomLevel = GameManager.Instance._game.GetRoomLevel(roomType);
                    if (roomLevel >= facilityLevel)
                        return true;

                    break;
                #endregion

                #region 选手fans大于{0:S}

                case EMTeamMemberClaimID.MemberFans:
                         
                    int fans = int.Parse(claim.param[0]);
                    if (member.Followers >= fans)
                        return true;

                    break;
                #endregion

                #region 队内拥有{0:S}名{1:S}星教练 {几名,几星}
                case EMTeamMemberClaimID.CoachAbility:
                    int cocahNumber = int.Parse(claim.param[0]);
                    float cocahStar = float.Parse(claim.param[1]);

                    if (GameManager.Instance._game._staffManager.coaches.Count < cocahNumber)
                        return false;

                    int cocahcount = 0;
                    foreach (var cocahId in GameManager.Instance._game._staffManager.coaches)
                    {
                        EMStaff staff = GameManager.Instance._game._staff[cocahId];
                        if (staff._data.Overall >= cocahStar*20)
                            cocahcount++;
                    }

                    if (cocahcount >= cocahNumber)
                        return true;

                    break;
                #endregion

                #region 队内拥有{0:S}名{1:S}星{2:S}选手 {几名,几星,位置索引}

                case EMTeamMemberClaimID.MemberAbility:
                    int playerCount, positionIndex=0;
                    float overall=0;

                    if (!int.TryParse(claim.param[0],out playerCount) || !int.TryParse(claim.param[2], out positionIndex)
                        || !float.TryParse(claim.param[1], out overall))
                    {
                        Utility.LogError("TeamMemberClaim  param type error ID:" + claim.id.ToString());
                    }
                    else
                    {
                        string position = "";
                        if (team._data.game == EMGameType.MOBA)
                        {
                            EMGamePositionMoba mp = (EMGamePositionMoba)(positionIndex);
                            position = mp.ToString();
                        }
                        else if (team._data.game == EMGameType.FPS)
                        {
                            EMGamePositionFPS mp = (EMGamePositionFPS)(positionIndex);
                            position = mp.ToString();
                        }

                        int playerCountHave = 0;
                        foreach (var m in team.GetAllTeamMember())
                        {
                            if (m._data.position[0] == position && m.OverallStar >= overall)
                            {
                                playerCountHave++;
                            }
                        }
                        if (playerCountHave >= playerCount)
                            return true;
                    }

                    break;

                #endregion

                #region 不想离开现在的队伍
                case EMTeamMemberClaimID.DonotLeave:
                    if (member.GetTeam().IsPlayerTeam())
                        return true;
                    return false;
                #endregion

                #region 战队进行N场比赛
                case EMTeamMemberClaimID.TeamMatchTimes:
                    if (null == team)
                        team = GameManager.Instance._game.GetPlayerTeam();

                    int teamMatchCount = 0;
                    foreach (var item in team.MatchesCount)
                    {
                        teamMatchCount += item;
                    }
                    if (teamMatchCount >= Convert.ToInt32(claim.param[0]))
                        return true;

                    break;
                #endregion

                #region  战队获得N场比赛的胜利
                case EMTeamMemberClaimID.TeamWinMatchTimes:

                    if (null == team)
                        team = GameManager.Instance._game.GetPlayerTeam();

                    int teamMatchWinCount = 0;
                    foreach (var item in team.MatchesWinCount)
                    {
                        teamMatchWinCount += item;
                    }
                    if (teamMatchWinCount >= Convert.ToInt32(claim.param[0]))
                        return true;
             
                    break;
                #endregion

                #region LeagueIn 战队打入{0：S}联赛

                case EMTeamMemberClaimID.LeagueIn:
                    int leagueLevel = int.Parse(claim.param[0]);
                    int teamLeagueLevel = team.GetCurrentLeague().Const.level;
              
                    if (teamLeagueLevel < leagueLevel)
                        return false;
                    else return true;

                    break;
                #endregion

                #region LeagueRank 获得{0:S}前{1:S}名 {联赛,名次}

                case EMTeamMemberClaimID.LeagueRank:
                    leagueLevel = int.Parse(claim.param[0]);
                    int leagueRankTop = int.Parse(claim.param[1]);

                    teamLeagueLevel = team.GetCurrentLeague().Const.level;
                    if (teamLeagueLevel > leagueLevel)
                        return true;
                    if (teamLeagueLevel < leagueLevel)
                        return false;

                    int teamLeagueRank = team.GetCurrentLeagueRank();

                    //一场比赛都不打排名不稳定,Top 12 只判断是否在联赛忽略
                    if (team.GetCurrentLeagueRankData()[teamLeagueRank].win <= 0 && leagueRankTop != team.GetCurrentLeagueRankData().Count)
                    {
                        if (team.GetLastRank() > -1)
                        {
                            if (team.GetLastRank() <= leagueRankTop)
                                return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                  
                    if (teamLeagueRank <= leagueRankTop)
                        return true;

                    break;
                #endregion

                #region LeagueRankInSeaons 最近{2:S}个赛季是否获得过{0:S}前{1:S}名 {联赛,名次,几个赛季}

                case EMTeamMemberClaimID.LeagueRankInSeaons:

                    leagueLevel = int.Parse(claim.param[0]);
                    leagueRankTop = int.Parse(claim.param[1]);
                    int lastSeasonCount = int.Parse(claim.param[2]);

                    for (int i = 0; i < lastSeasonCount; i++)
                    {
                        if (GameManager.Instance._game._last3CompetionData.Count <= i)
                            break;

                        EMSeason season = GameManager.Instance._game._last3CompetionData[i];
                        int level = season.GetCompetitionConst().level;
                        if (level > leagueLevel)
                            return true;

                        if (level < leagueLevel)
                            continue;

                        int rank = season.GetTeamRankData(team._data.id).rank;
                        if (rank <= leagueRankTop)
                            return true;
                    }

                    break;

                #endregion

                #region CupRank 获得{0:S}级杯赛{1:S}前{2:S}名 {杯赛类型,杯赛ID,名次}

                case EMTeamMemberClaimID.CupRank:
              
                    int cupType = int.Parse(claim.param[0]);
                    int cupID = int.Parse(claim.param[1]);
                    int cupRankTop = int.Parse(claim.param[2]);

                    foreach (var cup in GameManager.Instance._game._cup)
                    {
                        if(cupID==0 && cupType!= (int)cup.Const.type)
                            continue;

                        if (cupID != 0 && cup.Const.id != cupID)
                            continue;


                        List<EMCup.EMCupHistoryDetail> historydatas = cup.PlayerHistory.GetHistoryData(new DateTime(1990, 1, 1), GameManager.Instance._game.CurrentDate);

                        foreach (var d in historydatas)
                        {
                            if (d._rank <= cupRankTop)
                                return true;
                        }
                    }

                    break;


                #endregion

                #region CupRankInMonths 最近{3:S}个月获得{0:S}级杯赛{1:S}前{2:S}名 {杯赛类型,杯赛ID,名次,几个月}
                case EMTeamMemberClaimID.CupRankInMonths:

                    cupType = int.Parse(claim.param[0]);
                    cupID = int.Parse(claim.param[1]);
                    cupRankTop = int.Parse(claim.param[2]);
                    int lastMonthCount = int.Parse(claim.param[3].ToString());

                    //EMCupType
                    DateTime lastDate = GameManager.Instance._game.CurrentDate.AddMonths(-lastMonthCount);

                    foreach (var cup in GameManager.Instance._game._cup)
                    {
                        if (cupID == 0 && cupType != (int)cup.Const.type)
                            continue;

                        if (cupID != 0 && cup.Const.id != cupID)
                            continue;

                        List<EMCup.EMCupHistoryDetail> historydatas = cup.PlayerHistory.GetHistoryData(lastDate, GameManager.Instance._game.CurrentDate);

                        foreach (var d in historydatas)
                        {
                            if (d._rank <= cupRankTop)
                                return true;
                        }
                    }

                    break;


                #endregion

                #region ToGetCupRank 在接下来的比赛中,获得{0:S}级杯赛{1:S}前{2:S}名
                case EMTeamMemberClaimID.ToGetCupRank:
                    if (member.upgradeData.claim != EMTeamMemberClaimID.ToGetCupRank || member.upgradeData.claimParam.Count <= 0)
                        return false;
                    if (member.upgradeData.claimParam[0] > 0)
                        return true;
                    break;
                #endregion

                #region ToGetCupRankTimes 在接下来的比赛中,获得{0:S}级杯赛{1:S}前{2:S}名{3:S}次
                case EMTeamMemberClaimID.ToGetCupRankTimes:
                    if (member.upgradeData.claimParam.Count < 1 || null == claim.param || claim.param.Length < 4 || member.upgradeData.claimParam.Count <= 0)
                        return false;
                    if (member.upgradeData.claimParam[0] >= Convert.ToInt32(claim.param[3]))
                        return true;
                    break;
                #endregion

                #region ToGetKills 在接下来的比赛中,获得{0:S}个击杀数据
                case EMTeamMemberClaimID.ToGetKills:
                    if (member.upgradeData.claim != EMTeamMemberClaimID.ToGetKills || member.upgradeData.claimParam.Count <= 0)
                        return false;
                    int needKill = Convert.ToInt32(claim.param[0]);
                    if (member.upgradeData.claimParam[0] >= needKill)
                        return true;
                    break;
                #endregion

                #region ToGetKillsInDays 在接下来{1:S}天的比赛中,获得{0:S}个击杀数据
                case EMTeamMemberClaimID.ToGetKillsInDays:
                    if (member.upgradeData.claim != EMTeamMemberClaimID.ToGetKillsInDays || member.upgradeData.claimParam.Count <= 0)
                        return false;

                    needKill = Convert.ToInt32(claim.param[0]);
                    int needKillInDays = Convert.ToInt32(claim.param[1]) + member.upgradeData.delayStartDay;

                    if ((GameManager.Instance._game.CurrentDate - member.upgradeData.time).Days <= needKillInDays)
                    {
                        if (member.upgradeData.claimParam[0] >= needKill)
                            return true;
                    }
                    else //超时
                    {
                        member.FailToUpgrade();
                        return false;
                    }
                    break;
                #endregion

                #region ToGetAssists 在接下来的比赛中,获得{0:S}个助攻数据
                case EMTeamMemberClaimID.ToGetAssists:
                    if (member.upgradeData.claim != EMTeamMemberClaimID.ToGetAssists || member.upgradeData.claimParam.Count <= 0)
                        return false;
                    int needAssits = Convert.ToInt32(claim.param[0]);
                    if (member.upgradeData.claimParam[0] >= needAssits)
                        return true;
                    break;
                #endregion

                #region ToGetAssistsInDays 在接下来{1:S}天的比赛中,获得{0:S}个助攻数据
                case EMTeamMemberClaimID.ToGetAssistsInDays:
                    if (member.upgradeData.claim != EMTeamMemberClaimID.ToGetAssistsInDays || member.upgradeData.claimParam.Count <= 0)
                        return false;
                    needAssits = Convert.ToInt32(claim.param[0]);
                    int needAssitsInDays = Convert.ToInt32(claim.param[1]) + member.upgradeData.delayStartDay;
                    if ((GameManager.Instance._game.CurrentDate - member.upgradeData.time).Days <= needAssitsInDays)
                    {
                        if (member.upgradeData.claimParam[0] >= needAssits)
                            return true;
                    }
                    else //超时
                    {
                        member.FailToUpgrade();
                        return false;
                    }
                    break;
                #endregion

                #region ToGetMatchTimes 在接下来的比赛中,获得{0:S}次出场比赛的机会
                case EMTeamMemberClaimID.ToGetMatchTimes:
         
                    if (member.upgradeData.claim != EMTeamMemberClaimID.ToGetMatchTimes || member.upgradeData.claimParam.Count <= 0)
                        return false;
                    int needMatchTimes = Convert.ToInt32(claim.param[0]);
                    if (member.upgradeData.claimParam[0] >= needMatchTimes)
                        return true;
         
                    break;
                #endregion

                #region ToGetMatchTimesInDays 在接下来{1:S}天的比赛中,获得{0:S}次出场比赛的机会
                case EMTeamMemberClaimID.ToGetMatchTimesInDays:
                    if (member.upgradeData.claim != EMTeamMemberClaimID.ToGetMatchTimesInDays || member.upgradeData.claimParam.Count <= 0)
                        return false;

                    needMatchTimes = Convert.ToInt32(claim.param[0]);
                    int needMatchTimesInDays = Convert.ToInt32(claim.param[1]) + member.upgradeData.delayStartDay;
                    if ((GameManager.Instance._game.CurrentDate - member.upgradeData.time).Days <= needMatchTimesInDays)
                    {
                        if (member.upgradeData.claimParam[0] >= needMatchTimes)
                            return true;
                    }
                    else //超时
                    {
                        member.FailToUpgrade();
                        return false;
                    }
                    break;
                #endregion

                #region ToGetWinMatchTimes 在接下来的比赛中,获得{0:S}次比赛胜利
                case EMTeamMemberClaimID.ToGetWinMatchTimes:
            
                    if (member.upgradeData.claim != EMTeamMemberClaimID.ToGetWinMatchTimes || member.upgradeData.claimParam.Count <= 0)
                        return false;
                    int needWinTimes = Convert.ToInt32(claim.param[0]);
                    if (member.upgradeData.claimParam[0] >= needWinTimes)
                        return true;
                  
                    break;
                #endregion

                #region ToGetWinMatchTimesInDays 在接下来{1:S}天的比赛中,获得{0:S}次比赛胜利
                case EMTeamMemberClaimID.ToGetWinMatchTimesInDays:

                    if (member.upgradeData.claim != EMTeamMemberClaimID.ToGetWinMatchTimesInDays || member.upgradeData.claimParam.Count <= 0)
                        return false;

                    needWinTimes = Convert.ToInt32(claim.param[0]);
                    int needWinTimesInDays = Convert.ToInt32(claim.param[1]) + member.upgradeData.delayStartDay;
                    if ((GameManager.Instance._game.CurrentDate - member.upgradeData.time).Days <= needWinTimesInDays)
                    {
                        if (member.upgradeData.claimParam[0] >= needWinTimes)
                            return true;
                    }
                    else //超时
                    {
                        member.FailToUpgrade();
                        return false;
                    }
                    break;
                #endregion

                #region ToGetLeagueKDARank 获得{0:S}选手KDA统计榜前{1:S}名
                case EMTeamMemberClaimID.ToGetLeagueKDARank:
                 
                    EMTeam TeamKDA = member.GetTeam();
                    if (null == TeamKDA)
                        return false;

                    leagueLevel = Convert.ToInt32(claim.param[0]);
                    int topRank = Convert.ToInt32(claim.param[1]);

                    EMSeason SeasonKDA = TeamKDA.GetCurrentLeague().GetCurrentSeason();
                    if (null == SeasonKDA || SeasonKDA.GetCompetition().Const.level < leagueLevel)
                        return false;

                    List<int> statsDataKDA = SeasonKDA.GetTeamMemberStatsRank(EMSeason.TeamMemberStatsType.rating);
                    for (int i = 0; i < topRank; i++)
                    {
                        if (member._data.id == statsDataKDA[i] && SeasonKDA._teamMemberStatsData[statsDataKDA[i]].rating > 0)
                        {
                            return true;
                        }
                    }
                    break;
                #endregion

                #region ToGetLeagueKillRank 获得{0:S}选手击杀统计榜前{1:S}名
                case EMTeamMemberClaimID.ToGetLeagueKillRank:
                    EMTeam TeamK = member.GetTeam();
                    if (null == TeamK)
                        return false;

                    leagueLevel = Convert.ToInt32(claim.param[0]);
                    topRank = Convert.ToInt32(claim.param[1]);

                    EMSeason SeasonK = TeamK.GetCurrentLeague().GetCurrentSeason();
                    if (null == SeasonK || SeasonK.GetCompetition().Const.level < leagueLevel)
                        return false;

                    List<int> statsDataK = SeasonK.GetTeamMemberStatsRank(EMSeason.TeamMemberStatsType.kill);
                    for (int i = 0; i < topRank; i++)
                    {
                        if (member._data.id == statsDataK[i] && SeasonK._teamMemberStatsData[statsDataK[i]].kills > 0)
                        {
                            return true;
                        }
                    }
                    break;
                #endregion

                #region ToGetLeagueAssistRank 获得{0:S}选手助攻统计榜前{1:S}名
                case EMTeamMemberClaimID.ToGetLeagueAssistRank:
                    EMTeam TeamA = member.GetTeam();
                    if (null == TeamA)
                        return false;

                    leagueLevel = Convert.ToInt32(claim.param[0]);
                    topRank = Convert.ToInt32(claim.param[1]);

                    EMSeason SeasonA = TeamA.GetCurrentLeague().GetCurrentSeason();
                    if (null == SeasonA || SeasonA.GetCompetition().Const.level < leagueLevel)
                        return false;

                    List<int> statsDataA = SeasonA.GetTeamMemberStatsRank(EMSeason.TeamMemberStatsType.assist);
                    for (int i = 0; i < topRank; i++)
                    {
                        if (member._data.id == statsDataA[i] && SeasonA._teamMemberStatsData[statsDataA[i]].assists > 0)
                        {
                            return true;
                        }
                    }
                    break;
                #endregion

                #region ToGetMatchTimesWithLimitDie 在接下来的比赛中,获得{0:S}次出场比赛的机会,死亡次数少于{1:S}
                case EMTeamMemberClaimID.ToGetMatchTimesWithLimitDie:

                    if (member.upgradeData.claim != EMTeamMemberClaimID.ToGetMatchTimesWithLimitDieInDays || member.upgradeData.claimParam.Count <= 0)
                        return false;

                    int matchTimes = Convert.ToInt32(claim.param[0]);
                    int deadTime = Convert.ToInt32(claim.param[1]);

                    if (member.upgradeData.claimParam[0] >= matchTimes && member.upgradeData.claimParam[1] < deadTime)
                        return true;
    
                    break;
                #endregion

                #region ToGetMatchTimesWithLimitDieInDays 在接下来{2:S}天的比赛中,获得{0:S}次出场比赛的机会,死亡次数少于{1:S}
                case EMTeamMemberClaimID.ToGetMatchTimesWithLimitDieInDays:
                    if (member.upgradeData.claim != EMTeamMemberClaimID.ToGetMatchTimesWithLimitDieInDays || member.upgradeData.claimParam.Count <= 0)
                        return false;

                    matchTimes = Convert.ToInt32(claim.param[0]);
                    deadTime = Convert.ToInt32(claim.param[1]);
                    int needDays= Convert.ToInt32(claim.param[2]) + member.upgradeData.delayStartDay;

                    if ((GameManager.Instance._game.CurrentDate - member.upgradeData.time).Days <= needDays)
                    {
                        if (member.upgradeData.claimParam[0] >= matchTimes && member.upgradeData.claimParam[1] < deadTime)
                            return true;
                    }
                    else //超时
                    {
                        member.FailToUpgrade();
                        return false;
                    }
                    break;
                    #endregion
            }
        }
        catch (Exception ex)
        {
            if(null != claim)
                Utility.LogError("claim error id=" + claim.id + ex.Message);
            else
                Utility.LogError("claim error claim = null " + ex.Message);
        }


        return false;
    }

    public static bool IsTeamClaimAchieve(EMTeamMember em)
    {
        if (em == null || em._data.teamClaim == null)
            return true;

        List<LuaManager.CfgTeamMemberClaim> _cfgTeamMemberClaim = new List<LuaManager.CfgTeamMemberClaim>();

        for (int i = 0; i < em._data.teamClaim.Length; i++)
        {
            _cfgTeamMemberClaim.Add(LuaManager.Instance.GetTeamMemberClaim(em._data.teamClaim[i]));
        }
        for (int i = 0; i < _cfgTeamMemberClaim.Count; i++)
        {
            if (!IsClaimAchieve(em, GameManager.Instance._game.GetPlayerTeam(), _cfgTeamMemberClaim[i]))
                return false;
        }
        return true;
    }

    public bool PotentialIsFull { get { return OverallAbility >= _data.potential; } } //能力是否达到潜力上限

    [Serializable]
    public class UpgradeData
    {
        public int level;
        public MemberUpgradeState state;
        public DateTime time;
        public int delayStartDay;//Some task will delay start.
        public int claimID;
        public EMTeamMemberClaimID claim;
        public List<float> claimParam;
        public List<object> claimRequest;

        public UpgradeData()
        {
            level = 0;
            state = MemberUpgradeState.No;
            claim = EMTeamMemberClaimID.NONE;
            claimParam = new List<float>();
            claimRequest = new List<object>();
        }

        public void ClearClaimInfo()
        {
            claim = EMTeamMemberClaimID.NONE;
            claimParam = new List<float>();
            claimRequest = new List<object>();
        }

        public void SetClaim(int claimID)
        {
            this.claimID = claimID;
            LuaManager.CfgTeamMemberClaim claimCfg = LuaManager.Instance.GetTeamMemberClaim(claimID);
            claim = claimCfg.IDType;
            claimParam = new List<float>();
            claimRequest = new List<object>(claimCfg.param);
        }
    }

    private UpgradeData _upgradeData;
    public UpgradeData upgradeData { get { if (null == _upgradeData) _upgradeData = new UpgradeData(); return _upgradeData; } }

    public void ContinueUpgradePotential()
    {
        ///突破
        if (upgradeData.state != MemberUpgradeState.Failed && upgradeData.level < _data.upgradeClaim.Length)
        {
            if (upgradeData.state == MemberUpgradeState.No)
            {
                //判断是否满潜力
                if (PotentialIsFull)
                {
                    upgradeData.state = MemberUpgradeState.Avaliable;
                }
            }
            else
            {
                //判断是否满足突破要求
                if (upgradeData.state == MemberUpgradeState.Doing)
                {
                    if (EMTeamMember.IsClaimAchieve(this, this.GetTeam(), _data.upgradeClaim[upgradeData.level]))
                    {
                        upgradeData.state = MemberUpgradeState.Success;
                    }
                }
            }
        }
    }


    public bool _sendMsgStartUpgrade;
    public bool _sendMsgSucceedToUpgrade;

    /// <summary>
    /// 开始潜力突破
    /// </summary>
    public void StartUpgrade()
    {
        if (upgradeData.level >= _data.upgradeClaim.Length)
            return;

        if (upgradeData.state != MemberUpgradeState.Avaliable)
            return;

        upgradeData.state = MemberUpgradeState.Doing;
        upgradeData.time = GameManager.Instance._game.CurrentDate;

        //12,1,6,7 no match
        if(GameManager.Instance._game.CurrentDate.Month == 1 || GameManager.Instance._game.CurrentDate.Month == 7)
        {
           int thisMd =  DateTime.DaysInMonth(GameManager.Instance._game.CurrentDate.Year, GameManager.Instance._game.CurrentDate.Month);
           upgradeData.delayStartDay =  thisMd- GameManager.Instance._game.CurrentDate.Day + 1;
        }

        if (GameManager.Instance._game.CurrentDate.Month == 12)
        {
            int thisMd = DateTime.DaysInMonth(GameManager.Instance._game.CurrentDate.Year, GameManager.Instance._game.CurrentDate.Month);
            int nextMonthDay = DateTime.DaysInMonth(GameManager.Instance._game.CurrentDate.Year + 1, 1);
            upgradeData.delayStartDay = nextMonthDay + thisMd - GameManager.Instance._game.CurrentDate.Day + 1;
        }

        if (GameManager.Instance._game.CurrentDate.Month == 6)
        {
            int thisMd = DateTime.DaysInMonth(GameManager.Instance._game.CurrentDate.Year, GameManager.Instance._game.CurrentDate.Month);
            int nextMonthDay = DateTime.DaysInMonth(GameManager.Instance._game.CurrentDate.Year, 7);
            upgradeData.delayStartDay = nextMonthDay + thisMd - GameManager.Instance._game.CurrentDate.Day + 1;
        }

        upgradeData.SetClaim(_data.upgradeClaim[upgradeData.level]);

        _sendMsgStartUpgrade = false;
    }

    /// <summary>
    /// 潜力突破 失败
    /// </summary>
    public void FailToUpgrade(bool sentFailedDialog = true)
    {
        upgradeData.state = MemberUpgradeState.Failed;
        upgradeData.ClearClaimInfo();
        _sendMsgStartUpgrade = false;
        if(sentFailedDialog)
            GameManager.Instance._game._dialogEventManager.SendPotentialBreakFail(_data.id, upgradeData.claimID);
    }

    /// <summary>
    /// 潜力突破 成功
    /// </summary>
    public void SucceedToUpgrade()
    {
        _data.potential = _data.upgradePotential[upgradeData.level];
        upgradeData.level++;
        upgradeData.state = MemberUpgradeState.No;
        upgradeData.ClearClaimInfo();
        _sendMsgSucceedToUpgrade = false;
    }

    /// <summary>
    /// 选手潜力系统 正在突破的项目
    /// </summary>
    /// <returns></returns>
    public LuaManager.CfgTeamMemberClaim GetUpgradeClaim()
    {
        int upgradeClaimIndex = upgradeData.level;

        if (upgradeClaimIndex >= 0 && upgradeClaimIndex< this._data.upgradeClaim.Length)
        {
            LuaManager.CfgTeamMemberClaim upgradeClaim = LuaManager.Instance.GetTeamMemberClaim(this._data.upgradeClaim[upgradeClaimIndex]);
            return upgradeClaim;
        }

        return null;
    }

    public int GetUpgradePotentialAdd()
    {
        if (upgradeData.level < _data.upgradePotential.Length)
            return _data.upgradePotential[upgradeData.level] - _data.potential;
        else
            return 0;
    }

    /// <summary>
    /// 选手潜力突破 固定增长(基于最高潜力和当前潜力)
    /// </summary>
    /// <returns></returns>
    public int GetFixedPotentialAdd()
    {
        int add = _data.upgradePotential[_data.upgradePotential.Length - 1] - _data.potential;
        if(add > 0)
        {
            add = (int)(add * LuaManager.Instance.GetMemberFixedPotentialAdd());
        }
        return add;
    }

    /// <summary>
    /// 开始 选手潜力突破 固定增长 todo
    /// </summary>
    /// <returns></returns>
    public void AddPlayerPotentialUpgradeFixed()
    {
        this._data.potential += GetFixedPotentialAdd();
    }

}