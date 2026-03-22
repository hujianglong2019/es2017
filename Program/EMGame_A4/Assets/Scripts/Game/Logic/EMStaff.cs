using UnityEngine;
using System;
using System.Collections.Generic;
using XL.Game.Language;

[Serializable]
public class StaffData : EMData
{
    public int id;
    public int dataRandomId;//数据模板ID
    public EMGameType game;
    public EMStaffType type;
    public string name = "";
    public EMNation nation;
    public string region;
    public string birth = "1986.1.1";
    public float[] ability;//游戏能力值
    public int[] skillPool;
    public int[] functionPool;
    public long salary;
    public int value;
    private int _patienceCurrent;
    public int patienceCurrent { get { return _patienceCurrent; } } //当前谈判耐心值
    public int patience;
    public int[] teamClaim;
    public int contractAttitude;
    public int conversationPoolID;
    public string head;
    public int clubID;

    public int Age
    {
        get
        {
            string[] str = birth.Split('.');

            int year = int.Parse(str[0]);

            if (GameManager.Exists && GameManager.Instance._game != null)
            {
                return GameManager.Instance._game.CurrentDate.Year - year;
            }

            return year;
        }
    }

    public float Overall
    {
        get
        {
            if (null == ability || ability.Length == 0)
                return 1;
            return OverallAbility / ability.Length;
        }
    }

    public float OverallAbility
    {
        get
        {
            float all = 0;
            foreach (var a in ability)
            {
                all += a;
            }
            return all;
        }
    }
    public void ResetContractPatience()
    {
        _patienceCurrent = patience;
    }

    public void ConsumeContractPatience()
    {
        if (_patienceCurrent > 0)
            _patienceCurrent--;
    }
}

[Serializable]
public class EMStaff
{
    public StaffData _data;

    public List<List<int>> _attitudeValue;

    private bool _retire;
    public bool retire { get { return _retire; } }

    private int _retireDays;

    #region Contract
    public List<ContractPlayerData> _contracts = new List<ContractPlayerData>();
    public ContractPlayerData CurrentContract
    {
        get
        {
            if (_contracts == null || _contracts.Count == 0)
                return null;

            for (int i = 0; i < _contracts.Count; i++)
            {
                if (_contracts[i].EndDate >= GameManager.Instance._game.CurrentDate)
                    return _contracts[i];
            }

            return null;
        }
    }

    public ContractPlayerData LastContract
    {
        get
        {
            if (_contracts == null || _contracts.Count == 0)
                return null;
            return _contracts[_contracts.Count - 1];
        }
    }

    public ContractPlayerData PreContract
    {
        get
        {
            if (_contracts == null || _contracts.Count < 2)
                return null;

            return _contracts[_contracts.Count - 2];
        }
    }
    #endregion

    private int _contractResponseParam;
    public NegotiateContractResponseType responseType = NegotiateContractResponseType.Interested;

    public virtual void Init()
    {
        _attitudeValue = new List<List<int>>();
        for (int i = 0; i < 3; i++)
        {
            _attitudeValue.Add(new List<int>());
        }
        _data.ResetContractPatience();
    }

    public virtual void ContinueRetire()
    {
        if(_retire)
        {
            _retireDays++;
            if(_retireDays >= 60)
            {
                //返老还童 回来工作
                _retireDays = 0;
                _data.birth = (GameManager.Instance._game.CurrentDate.Year - 25) + _data.birth.Substring(4, _data.birth.Length - 4);
                _retire = false;
            }
        }
    }

    public virtual void Continue(bool enterTransfer = false)
    {
        if (enterTransfer) //进入转会期重置谈判耐心数
        {
            _attitudeValue = new List<List<int>>();
            for (int i = 0; i < 3; i++)
            {
                _attitudeValue.Add(new List<int>());
            }
            _data.ResetContractPatience();
        }

        //合同谈判态度
        if (responseType != NegotiateContractResponseType.Interested)
        {
            switch (responseType)
            {
                case NegotiateContractResponseType.JustBeenFiredByPlayer:
                    _contractResponseParam--;
                    if (_contractResponseParam <= 0)
                    {
                        responseType = NegotiateContractResponseType.Interested;
                    }
                    break;
            }
        }

        if (null != CurrentContract)
        {
            if((CurrentContract.EndDate - GameManager.Instance._game.CurrentDate).Days == 90)
            {
                GameManager.Instance._game._emailManager.SendStaffContractEnd(this); //合同即将到期
            }
            if (CurrentContract.EndDate == GameManager.Instance._game.CurrentDate) //合同到期
            {
                if (CurrentContract != LastContract) //继续已签订合�?
                {
                }
                else //离职
                {
                    Terminate();

                    GameManager.Instance._game._emailManager.SendStaffLeft(this);
                }
            }
        }
    }

    public virtual void Retire()
    {
        _retire = true;
    }

    public virtual void SignUp(int teamID, int season = 0, ContractPlayerData contractData = null)
    {
        _data.clubID = GameManager.Instance._game.GetTeam(teamID)._data.clubId;
        NewContract(season, contractData);
    }

    public virtual void Terminate(bool contractResponse = true)
    {
        _contracts = new List<ContractPlayerData>();
        if(contractResponse)
            responseType = NegotiateContractResponseType.JustBeenFiredByPlayer;
        _contractResponseParam = EMDataFunctionTransferContract.GetContractResponseTypeParam(NegotiateContractResponseType.JustBeenFiredByPlayer);
    }

    public virtual void NewContract(int seasons = 0, ContractPlayerData contractData = null)
    {
        DateTime curDate = GameManager.Instance._game.CurrentDate;
        int dayOfYear = curDate.DayOfYear;

        List<int> seasonStartDays = LuaManager.Instance._cfgSeasonStartDay;
        List<int> seasonEndDays = LuaManager.Instance._cfgSeasonEndDay;

        bool isCompletContract = seasonStartDays.Contains(dayOfYear);

        ContractPlayerData contract = new ContractPlayerData();
        contract.memberId = _data.id;
        contract.teamId = GameManager.Instance._game.GetPlayerTeam()._data.id; // 暂时只会与玩家队伍签约

        if (null == contractData)
        {
            contract.salary = _data.salary;
            contract.penalty = _data.value;
        }
        else
        {
            contract.salary = contractData.salary;
            contract.penalty = contractData.penalty;
            contract.matchBonus = contractData.matchBonus;
            contract.seasonBonus = contractData.seasonBonus;
            contract.signOnFee = contractData.signOnFee;
            seasons = contractData.seasons;
        }

        if (null != CurrentContract && CurrentContract.EndDate != curDate)
        {
            DateTime newDate = curDate;
            while (!LuaManager.Instance._cfgSeasonStartDay.Contains(newDate.DayOfYear))
            {
                newDate = newDate.AddDays(1);
            }
            contract.startDate = newDate;//续约合同开始时间为下个赛季的第一�?
        }
        else
            contract.startDate = curDate;

        if (seasons <= 0)
        {
            int index = UnityEngine.Random.Range(0, EMDataFunctionRenewPlayerContract.gDuration.Length);
            seasons = EMDataFunctionRenewPlayerContract.gDuration[index];
        }

        contract.seasons = seasons;
        contract.daylength = EMDataFunctionRenewPlayerContract.GetContractDays(contract.startDate, seasons, isCompletContract);

        _contracts.Add(contract);
    }

    /// <summary>
    /// 玩家未履行谈判内容
    /// </summary>
    public void CanceledNegotiation()
    {
        responseType = NegotiateContractResponseType.CanceledNegotiation;
        _contractResponseParam = EMDataFunctionTransferContract.GetContractResponseTypeParam(NegotiateContractResponseType.CanceledNegotiation);
    }

    public bool IsContractInterested(NegotiateContractResponseType respones) { return respones == NegotiateContractResponseType.Failed || respones == NegotiateContractResponseType.Interested; }

    public NegotiateContractResponseType GetContractResponse(NegotatiationType type)
    {
        if (responseType == NegotiateContractResponseType.CanceledNegotiation || responseType == NegotiateContractResponseType.JustBeenFiredByPlayer)
        {
            return responseType;
        }

        if (type == NegotatiationType.RenewPlayer)
        {
            //续约在合同到期前3个月
            if (LastContract != CurrentContract || (null != CurrentContract && (CurrentContract.EndDate - GameManager.Instance._game.CurrentDate).Days > EMDataFunctionTransferContract.GetContractResponseTypeParam(NegotiateContractResponseType.WontRenewContractTooEarly)))
            {
                return NegotiateContractResponseType.WontRenewContractTooEarly;
            }
            //1.财政负数，不愿意续约  2.俱乐部好感度 低于一定程度，不愿意续约
            else if (GameManager.Instance._game._finance.CirculatingFund < 0)
            {
                return NegotiateContractResponseType.FinancePoor;
            }
            else if (GameManager.Instance._game._mediaPublicityManager.GetImpression(EMMediaAudience.Player) < EMDataFunctionTransferContract.GetContractResponseTypeParam(NegotiateContractResponseType.WontRenewContract))
            {
                return NegotiateContractResponseType.WontRenewContract;
            }
        }
        else
        {
            //刚刚开始一份新的合同
            if (null != CurrentContract && (CurrentContract.StartDate.Year > 2017) && (GameManager.Instance._game.CurrentDate - CurrentContract.StartDate).Days <= EMDataFunctionTransferContract.GetContractResponseTypeParam(NegotiateContractResponseType.JustStartedANewContract))
            {
                return NegotiateContractResponseType.JustStartedANewContract;
            }
        }

        if (_data.patienceCurrent <= 0)
            return NegotiateContractResponseType.NoPatience;

        if (!IsTeamClaimAchieve(this))
        {
            return NegotiateContractResponseType.NotClaim;
        }

        return NegotiateContractResponseType.Interested;
    }

    public static bool IsTeamClaimAchieve(EMStaff staff)
    {
        List<LuaManager.CfgTeamMemberClaim> _cfgTeamMemberClaim = new List<LuaManager.CfgTeamMemberClaim>();

        for (int i = 0; i < staff._data.teamClaim.Length; i++)
        {
            _cfgTeamMemberClaim.Add(LuaManager.Instance.GetTeamMemberClaim(staff._data.teamClaim[i]));
        }
        for (int i = 0; i < _cfgTeamMemberClaim.Count; i++)
        {
            if (!EMTeamMember.IsClaimAchieve(null, GameManager.Instance._game.GetPlayerTeam(), _cfgTeamMemberClaim[i]))
                return false;
        }
        return true;
    }
}

[Serializable]
public class EMStaffCoach : EMStaff
{
    public int _guideCount;
    public override void Continue(bool enterTransfer = false)
    {
        base.Continue(enterTransfer);
    }

    public override void SignUp(int teamID, int season = 0, ContractPlayerData contractData = null)
    {
        base.SignUp(teamID, season, contractData);

        _guideCount = 0;
        GameManager.Instance._game._staffManager.AddCoach(_data.id);

        for(int i = 0; i < _data.functionPool.Length; i ++)
        {
            GameManager.Instance._game._staffManager.AddAvaliableTeamBuilding(_data.functionPool[i]);
        }
    }

    public override void Terminate(bool contractResponse = true)
    {
        base.Terminate(contractResponse);

        _guideCount = 0;
        GameManager.Instance._game._staffManager.coaches.Remove(_data.id);

        for (int i = GameManager.Instance._game._staffManager._teamBuildingPlan.Count - 1; i >= 0 ; i--)
        {
            int id = GameManager.Instance._game._staffManager._teamBuildingPlan[i].id;
            bool otherEnable = false;
            foreach (var c in GameManager.Instance._game._staffManager.coaches)
            {
                if (c != _data.id)
                {
                    EMStaff other = GameManager.Instance._game.GetStaff(c);
                    foreach (var act in other._data.functionPool)
                    {
                        if (act == id) //其他在职教练有该团建时无法移除
                        {
                            otherEnable = true;
                            break;
                        }
                    }
                }
            }
            bool own = false;
            foreach (var item in _data.functionPool)
            {
                if(item == id)
                {
                    own = true;
                    break;
                }
            }

            if(own && !otherEnable && !LuaManager.Instance.GetInitialTeamBuilding().Contains(id)) //自身拥有且其他教练没有且不是基础活动的团建 要被终止
            {
                GameManager.Instance._game._staffManager._teamBuildingPlan.RemoveAt(i);
            }
        }

        for (int i = 0; i < _data.functionPool.Length; i++)
        {
            GameManager.Instance._game._staffManager.RemoveAvaliableTeamBuilding(this, _data.functionPool[i]);
        }

        foreach (var m in GameManager.Instance._game.GetPlayerTeam()._data.members)
        {
            TrainingData train = GameManager.Instance._game._trainingManager.GetTraningData(m);
            if(null != train && train._trainingPlan.id > 0 && train._trainingPlan.coach == _data.id)
            {
                train._trainingPlan.coach = 0;
            }
        }
    }
}

[Serializable]
public class EMStaffObserver : EMStaff
{
    [Serializable]
    public class Task
    {
        public int time;
        public int target;

        public Task(int time, int target)
        {
            this.time = time;
            this.target = target;
        }

        public void Reset()
        {
            this.time = 0;
            this.target = 0;
        }
    }

    public Task _seekTask;
    public List<Task> _investigateTask;

    public bool IsSeeking { get { return _seekTask.time > 0; } }
    public bool IsInvestigating { get { return _investigateTask.Count > 0; } }

    public override void Init()
    {
        base.Init();

        _seekTask = new Task(0, 0);
        _investigateTask = new List<Task>();
    }

    public override void Continue(bool enterTransfer = false)
    {
        base.Continue(enterTransfer);

        //Seek
        if(_seekTask.time > 0)
        {
            _seekTask.time--;
            if(_seekTask.time <= 0)
            {
                _seekTask.Reset();

                //Finish Seek & Send Seek Result
                List<LuaManager.CfgFreeMemberSeekPool> result = LuaManager.Instance.GetObserverFreeMemberPool(this);
                List<int> members = new List<int>();

                //分配名额
                for (int h = 0; h < result.Count; h++)
                {
                    int amountTotal = (int)(2.2f + Utility.Random(GameManager.Instance._random, _data.skillPool.Length / 4f, _data.skillPool.Length / 2f));
                    int amount = 0;
                    List<int> memberPool = new List<int>();

                    float totalWeight = 0;
                    foreach (var item in result[h].weight)
                    {
                        totalWeight += item;
                    }
                    while (amount < amountTotal)
                    {
                        for (int i = 0; i < result[h].memberPool.Length; i++)
                        {
                            if (Utility.RandomValid(GameManager.Instance._random, 0, totalWeight, result[h].weight[i]))
                            {
                                memberPool.Add(result[h].memberPool[i]);
                                amount++;
                                if (amount >= amountTotal)
                                    break;
                            }
                        }
                    }

                    //创造选手
                    int playerLeagueLevel = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level;
                    for (int j = 0; j < memberPool.Count; j++)
                    {
                        int templateID = memberPool[j];
                        EMTeamMember member = GameManager.Instance._game._regenManager.CreateTeamMember(result[h].game, result[h].division, templateID);
                        member.leagueLevel = playerLeagueLevel;
                        member._contractStatus = ContractStatus.FreeAgent;
                        member._bySeeked = true;
                        member.AddKnowledge(_data.ability[0] / 200, _data.ability[1] / 200);
                        members.Add(member._data.id);
                    }
                }
                if (members.Count > 0)
                    GameManager.Instance._game._emailManager.SendFindFreeMemberList(this, members);
            }
        }

        //Investigate
        List<int> investMembers = new List<int>();
        for (int i = _investigateTask.Count - 1; i >= 0 ; i--)
        {
            if(_investigateTask[i].time > 0)
            {
                _investigateTask[i].time--;
                if(_investigateTask[i].time <= 0)
                {
                    EMTeamMember member = GameManager.Instance._game._teamMember[_investigateTask[i].target];
                    if (null != member)
                    {
                        //每次考察了解度增加 = 属性值 / 属性最大值 * 100%
                        member.AddKnowledge(_data.ability[0] / 100, _data.ability[1] / 100);

                        investMembers.Add(member._data.id);
                    }
                    _investigateTask.RemoveAt(i);
                }
            }
            else
            {
                _investigateTask.RemoveAt(i);
            }
        }

        if(investMembers.Count>0)
            GameManager.Instance._game._emailManager.SendInvestigateResult(this, investMembers);
         
    }

    public override void SignUp(int teamID, int season = 0, ContractPlayerData contractData = null)
    {
        base.SignUp(teamID, season, contractData);

        GameManager.Instance._game._staffManager.AddObserver(_data.id);
    }

    public override void Terminate(bool contractResponse = true)
    {
        base.Terminate(contractResponse);

        GameManager.Instance._game._staffManager.observers.Remove(_data.id);

        CancelSeek();

        _investigateTask.Clear();
    }

    public void StartSeek()
    {
        _seekTask = new Task(LuaManager.Instance.GetSeekCostTime(), 0);
    }

    public void CancelSeek()
    {
        _seekTask.Reset();
    }

    public bool CanInvestigate { get { return _investigateTask.Count < 3; } }

    public void StartInvestigate(int memberId)
    {
        _investigateTask.Add(new Task(LuaManager.Instance.GetInvestigateCostTime(), memberId));
    }

    public void CancelInvestiage(int memberId)
    {
        for (int i = 0; i < _investigateTask.Count; i++)
        {
            if(_investigateTask[i].target == memberId)
            {
                _investigateTask.RemoveAt(i);
                break;
            }
        }
    }

    public bool IsFreeMemberPoolAvaliable(LuaManager.CfgFreeMemberSeekPool pool)
    {
        if (pool.game != _data.game)
            return false;

        for (int i = 0; i < _data.skillPool.Length; i++)
        {
            int knowledge = _data.skillPool[i];
            int divisionNum = _data.functionPool[i];
            EMDivision division = (EMDivision)(divisionNum / 10);
            int competitionLevel = divisionNum % 10;

            if (pool.division == division && pool.level == competitionLevel && pool.knowledge == knowledge)
                return true;
        }
        return false;
    }


}