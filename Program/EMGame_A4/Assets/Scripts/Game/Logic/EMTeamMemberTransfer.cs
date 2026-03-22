using System;
using System.Collections.Generic;

public enum NegotatiationType
{
    NewPlayer,
    RenewPlayer,
}

public partial class EMTeamMember
{

    private int _teamId = -1; //之前所处的队伍id

    //身价
    public long PlayerValue
    {
        get
        {
            return EMDataFunctionTeamMember.GetPlayerValue(this);
        }
    }

    [NonSerialized]
    public long _playerValueTemp; //临时身价 只用于市场ui排序

    public long ExpectSalary
    {
        get
        {
            return EMDataFunctionTeamMember.GetExpectSalary(this);
        }
    }

    /// <summary>
    /// 身价关系下的最小工资
    /// </summary>
    public long MinExpectSalary
    {
        get
        {
            return (long)(ExpectSalary * LuaManager.Instance.GetContractSelection(0)[0]);
        }
    }

    public long EmotionSalary
    {
        get
        {
            foreach (var item in _eventEmotion)
            {
                if (item.dialogType == EMDialogDataType.LowSalary && item.param > 0)
                    return (long)item.param;
            }
            return MinExpectSalary;
        }
    }

    public void ContractChanged()
    {
        if (IsWaitToTransfer()) //继续新合�?
        {
            // TransferToTeam(_transferToTeamId, _transferSeason, false, 0, _newContractData);
        }
        else if (CurrentContract != LastContract) //继续已签订合�?
        {
        }
        else //变为自由选手
        {
            if (IsPlayerMember()) //玩家的会离队
            {
                if (!EMAutoTestManager.Exists)
                {
                    int teamMemberCount = GetTeam()._data.members.Count;
                    //不满5人应该不允许继续 要求玩家必须招满5人才能继续游戏
                    //if (teamMemberCount <= 5) //离队后不�?5�? 自动补充
                    //{
                    //    EMTeamMember newMember = GameManager.Instance._game._regenManager.CreateTeamMember(this);
                    //    newMember.TransferToTeam(_data.teamId, 1);
                    //    //Debug.Log(GetClubName() + " 自动补充新成�? " + newMember._data.name + "(" + newMember._data.id + ")");
                    //}
                    Termination();

                    GameManager.Instance._game._emailManager.SendContractOver(GameManager.Instance._game.GetTeamMember(this._data.id));
                }
                else
                {
                    NewContractPlayer(); //自动测试时 自动续约
                }
            }
            else //AI自动续约
            {
                NewContractPlayer();
            }
        }
    }

    private ContractStatus _mContractStatus;
    public ContractStatus _contractStatus
    {
        set
        {
            if (_mContractStatus != value) //选手状态变�? 刷新交易�?
            {
                //Debug.Log(_data.name + "(" + _data.id + ") : " + _mContractStatus.ToString() + " ------> " + value.ToString());
                GameManager.Instance._game._transferManager.TransferPoolChanged(this, value);
            }

            _mContractStatus = value;
        }
        get
        {
            return _mContractStatus;
        }
    }

    public int _transferToTeamId;
    public int _transferSeason;

    public bool _bySeeked; //通过观察员探得标记，只有有该标记时 选手才会出现在自由市场

    public int freeAgentDays; //自由选手身份持续时间 长期保持自由身份超过一定时间后会被系统回收
    public int freeAgentRecyleTime;

    public long GetSalary()
    {
        if (CurrentContract != null)
            return CurrentContract.salary;
        return 0;
    }

    public long GetPenatly()
    {
        if (CurrentContract != null)
            return CurrentContract.penalty;
        return 0;
    }

    public ContractStatus ContractStatus
    {
        get
        {
            return _contractStatus;
        }
    }


    /// <summary>
    /// 特殊选手 特价选手可以0签约费签约
    /// </summary>
    /// <returns></returns>
    public bool IsSpecialFreeMember()
    {
        return _data.dataRandomId == 1999999 || _data.dataRandomId == 2999999;
    }

    public void ContinueTransfer()
    {
        //是否换队
        if (_data.teamId != _teamId)
        {
            TeamChanged();
        }
    }


    public void TeamChanged()
    {
        _teamId = _data.teamId;
        mentalInjuredId = 0; //换队后清空伤病数�? main for AI
        bodyInjuredId = 0;
        if (_teamId > 0) //更新所处联�?
        {
            leagueLevel = GetTeam().GetCurrentLeague().Const.level;
        }
    }

    public bool IsListing()
    {
        return _contractStatus == ContractStatus.Listing;
    }

    public long TransactionFee { private set; get; } //转会�?

    public void Listing(long fee)
    {
        _contractStatus = ContractStatus.Listing;
        //挂牌时随机一个转会费
        //float[] fees = EMDataFunctionTeamMember.GetTransferFee(rank);
        //float fee = 1;
        //if (fees[0] != fees[1])
        //    fee = UnityEngine.Random.Range(fees[0], fees[1]);
        //else
        //    fee = fees[0];

        TransactionFee = fee;

        //Debug.Log(_data.id + "  ---->   Listing  level:" + GetLeagueLevel());
    }

    public void NotListing()
    {
        _contractStatus = ContractStatus.NoFreeAgent;
        //Debug.Log(_data.id + "  ---->   NoFreeAgent (no listing)");
    }

    /// <summary>
    /// 转会需要的杯赛积分
    /// </summary>
    public int GetTransferCupPoints()
    {
        return LuaManager.Instance.GetPlayerCupPoints(OverallStar);
    }

    public bool IsWaitToTransfer()
    {
        return _transferToTeamId != 0;
    }

    public void WaitToTransfer(int teamId)
    {
        _transferToTeamId = teamId;
        _contractStatus = ContractStatus.NoFreeAgent;
        //Debug.Log(_data.id + "  ---->   NoFreeAgent (wait to transfer)");
    }

    public bool CanTransfer()
    {
        if (_contractStatus == ContractStatus.Traded) //已被交易后不可再被交�?
            return false;

        if (_contractStatus == ContractStatus.WillRetire) //准备退休的不可被交�?
            return false;

        if (null == CurrentContract || (CurrentContract.EndDate - GameManager.Instance._game.CurrentDate).Days <= 150) //合同剩余不足5个月时可交易
        {
            return true;
        }

        return false;
    }

    /// <summary>
    /// 带合同转会
    /// </summary>
    /// <param name="team"></param>
    public void TransferWithContract(int team, int recordPrice = 0)
    {
        if (null != CurrentContract)
        {
            DateTime start = CurrentContract.startDate;
            int days = CurrentContract.daylength;
            TransferToTeam(team, CurrentContract.seasons, true, recordPrice, CurrentContract);
            CurrentContract.startDate = start;
            CurrentContract.daylength = days;
        }
    }

    /// <summary>
    /// 立即转会
    /// </summary>
    /// <param name="teamId"></param>
    public void TransferToTeam(int teamId, int season = 0, bool record = false, int recordPrice = 0, ContractPlayerData contractData = null)
    {
        _bySeeked = false;

        GameManager.Instance._game._trainingManager.RemoveTrainingDataByTransfer(this, IsPlayerMember()); //离队影响训练计划

        bool joinPlayerTeam = GameManager.Instance._game.IsPlayerTeam(teamId);
        if (joinPlayerTeam)
        {
            //记录玩家转入
            TransferHistoryData data = new TransferHistoryData(GameManager.Instance._game._last3CompetionData[GameManager.Instance._game._last3CompetionData.Count - 1].EMSeasonId, GameManager.Instance._game.CurrentDate, _data.id, 0, _data.teamId == 0 ? -1 : _data.teamId, recordPrice);
            GameManager.Instance._game._transferManager.AddTransferHistoryData(true, data);
            GameManager.Instance._game.GetTeamMember(data.memberId).InitCharacterEffect();
            FacilityManager3D.Instance.RefreshTeamMember(); //刷新场景角色模型

            //刷新玩家队内选手关系值
            foreach (var m in GameManager.Instance._game.GetPlayerTeam()._data.members)
            {
                EMTeamMember teammate = GameManager.Instance._game.GetTeamMember(m);
                teammate.ResetRelationValue(this);
                ResetRelationValue(teammate);
            }
        }
        else if (IsPlayerMember()) //记录玩家转出
        {
            GetTeam().RecordTerminationTeamMember(_data.id);

            TransferHistoryData data = new TransferHistoryData(GameManager.Instance._game._last3CompetionData[GameManager.Instance._game._last3CompetionData.Count - 1].EMSeasonId, GameManager.Instance._game.CurrentDate, _data.id, teamId, 0, recordPrice);
            GameManager.Instance._game._transferManager.AddTransferHistoryData(false, data);

            GameManager.Instance._game._peripheralProductManager.InflunceFromTransfer(_data.id); //转会影响代言

            //移除队内选手关系值
            foreach (var m in GameManager.Instance._game.GetPlayerTeam()._data.members)
            {
                if (m != _data.id)
                {
                    EMTeamMember teammate = GameManager.Instance._game.GetTeamMember(m);
                    teammate.RemoveRelationValue(this);
                }
            }
            relationValue.Clear();
        }

        if(!joinPlayerTeam)
            GameManager.Instance._game._trainingManager.AddAITraningData(_data.id);

        if (record)//记录交易历史
        {
            EMTeam teamOut = GameManager.Instance._game.GetTeam(_data.teamId);
            EMTeam teamIn = GameManager.Instance._game.GetTeam(teamId);
            EMTeam playerTeam = GameManager.Instance._game.GetPlayerTeam();

            //同联赛的交易才被记录
            if ((null != teamOut && teamOut.GetCurrentLeague() == playerTeam.GetCurrentLeague()) ||
                (null != teamIn && teamIn.GetCurrentLeague() == playerTeam.GetCurrentLeague()))
            {
                TransferHistoryData data = new TransferHistoryData(GameManager.Instance._game._last3CompetionData[GameManager.Instance._game._last3CompetionData.Count - 1].EMSeasonId, GameManager.Instance._game.CurrentDate, _data.id, _data.teamId, teamId, recordPrice);
                GameManager.Instance._game._transferManager._rencentTransfersData.Add(data);
            }
        }

        EMTeam team = GameManager.Instance._game.GetTeam(teamId);

        int oldLeagueLevel = GetLeagueLevel();
        int newLeagueLevel = team.GetCurrentLeague().Const.level;
        if (oldLeagueLevel != newLeagueLevel)
        {
            ///处理联赛等级变动造成的影响
            //自由市场名单的影响
            if (_contractStatus == ContractStatus.FreeAgent)
            {
                GameManager.Instance._game._transferManager.InflunceFromRetire(this);
            }
            else
            {
                GameManager.Instance._game._transferManager.CancelSellMember(this, true);
            }
        }

        _transferToTeamId = 0;
        if (_data.teamId > 0)
        {
            GetTeam().RemoveTeamMember(_data.id);
        }
        _data.teamId = teamId;
        freeAgentDays = 0;

        team.AddTeamMember(_data.id);

        _contractStatus = ContractStatus.NoFreeAgent;
        //foreach (var c in _contracts)
        //{
        //    c.teamId = teamId;
        //}

        _contracts = new List<ContractPlayerData>(); //清空之前合同
        NewContractPlayer(season, contractData); //新合�?

        if (joinPlayerTeam)
        {
            GameManager.Instance._game._trainingManager.AddPlayerTraningData(_data.id);
            GameManager.Instance._game._emailManager.SendMemberJoined(GameManager.Instance._game.GetTeamMember(_data.id));
        }
        //Debug.Log(_data.name + "(" + _data.id + ") 立即转会�? " + team.GetClub()._data.name);
    }


    public void Termination()
    {
        EMTeam team = GetTeam();
        bool isPlayer = IsPlayerMember();
        if (isPlayer)
        {
            //记录离队历史
            team.RecordTerminationTeamMember(_data.id);
            TransferHistoryData historyData = new TransferHistoryData(GameManager.Instance._game._last3CompetionData[GameManager.Instance._game._last3CompetionData.Count - 1].EMSeasonId, GameManager.Instance._game.CurrentDate, _data.id, -1, 0, 0);
            GameManager.Instance._game._transferManager.AddTransferHistoryData(false, historyData);

            _contractResponse = NegotiateContractResponseType.JustBeenFiredByPlayer;
            _contractResponseParam = EMDataFunctionTransferContract.GetContractResponseTypeParam(NegotiateContractResponseType.JustBeenFiredByPlayer);

            FacilityManager3D.Instance.RefreshTeamMember(); //刷新场景角色模型

            bool angry = HaveAngryEmotion();
            foreach (var m in team._data.members)
            {
                if (m != _data.id)
                {
                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
                    if (null != member)
                    {
                        if (angry)
                        {
                            //如果情绪源头的选手在没有消除情绪的情况下被玩家离队，会给受影响的选手添加一个“伤心”情绪，持续时间为B。B = 20天
                            RelationState state = GetTeamMemberRelationState(member);
                            if (state == RelationState.Close || state == RelationState.Friendly)
                                member.EmotionChange(EmotionType.Match, EmotionState.Sad, 20, "STRINGS.CONFIG.EMOTION.SAD_FRIENDLEAVE");
                        }
                        //移除与选手相关的不满
                        //member.RemoveDiscontentBySource(_data.id, true);

                        //移除队内选手关系值
                        member.RemoveRelationValue(this);
                    }
                }
            }
            ResetEmotion();
            ResetTeamBuilding();
            ResetEndurance();
            _teamMemberEventManager = new EMEventManager(); //清空事件

            relationValue.Clear();

            GameManager.Instance._game._peripheralProductManager.InflunceFromTransfer(_data.id); //离队影响代言
            
            GameManager.Instance._game._staffManager.InflunceFromTransfer(this); //离队影响团建

            GameManager.Instance._game._researchManager.InflunceFromTransfer(this); //离队影响研究
        }

        TransactionFee = 0;
        _contractStatus = ContractStatus.FreeAgent;
        _contracts = new List<ContractPlayerData>();
        team.RemoveTeamMember(_data.id);
        _data.teamId = 0;
        GameManager.Instance._game._trainingManager.RemoveTrainingDataByTransfer(this, isPlayer); //离队影响训练计划
    }


    public bool IsFreeAgent()
    {
        /* 暂时直接买卖 zjq
        if (CurrentContract == null)
            return true;

        if(CurrentContract!=null)
        {
            TimeSpan d = CurrentContract.EndDate.Subtract(GameManager.Instance._game.CurrentDate);

            if (d.Days < 90)
                return true;
        }
        */

        if (_data.teamId == 0)
            _contractStatus = ContractStatus.FreeAgent;

        return _contractStatus == ContractStatus.FreeAgent;
    }
 

}