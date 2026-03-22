using System;
using System.Collections.Generic;


public partial class EMTeamMember
{
    /// <summary>
    /// 谈判耐心值
    /// </summary>
    private int _patienceCurrent;
    public int patienceCurrent { get { return _patienceCurrent; } }

    /// <summary>
    /// 记录 谈判时 对条款的态度
    /// </summary>
    public List<List<int>> _attitudeValue;

    public bool IsContractInterested(NegotiateContractResponseType respones) { return respones == NegotiateContractResponseType.Failed || respones == NegotiateContractResponseType.Interested; }

    /// <summary>
    /// 选手合同
    /// </summary>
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


    public void NewContractPlayer(int seasons = 0, ContractPlayerData contractData = null)
    {
        DateTime curDate = GameManager.Instance._game.CurrentDate;
        int dayOfYear = curDate.DayOfYear;

        List<int> seasonStartDays = LuaManager.Instance._cfgSeasonStartDay;
        List<int> seasonEndDays = LuaManager.Instance._cfgSeasonEndDay;

        bool isCompletContract = seasonStartDays.Contains(dayOfYear);

        ContractPlayerData contract = new ContractPlayerData();
        contract.memberId = _data.id;
        contract.teamId = _data.teamId;

        if (null == contractData)
        {
            contract.salary = ExpectSalary;
            contract.penalty = (long)(ExpectSalary * LuaManager.Instance.GetContractSelection(2)[0]);
        }
        else
        {
            contract.lineUpType = contractData.lineUpType;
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
        _contractStatus = ContractStatus.NoFreeAgent;
    }


    /// <summary>
    /// 初始化 选手合同相关,新赛季开始刷新
    /// </summary>
    public void ResetContract()
    {
        _patienceCurrent = _data.patience;

        _attitudeValue = new List<List<int>>();
        for (int i = 0; i < 7; i++)
        {
            _attitudeValue.Add(new List<int>());
        }
        _contractResponse = NegotiateContractResponseType.Interested;
    }

    /// <summary>
    /// 谈判 耐心值消耗
    /// </summary>
    public void ConsumeContractPatience()
    {
        if (_patienceCurrent > 0)
            _patienceCurrent--;
    }

    /// <summary>
    /// 是否满意合同
    /// </summary>
    /// <param name="contract"></param>
    /// <returns></returns>
    public bool IsAcceptContract(List<int> contractOptions)
    {
        LuaManager.CfgTeamMemberContractAttitude cfgTeamMemberContractAttitude = LuaManager.Instance.GetTeamMemberContractClauseAttitude(_data.contractAttitude);
        int attitudeValue = 0;
        for (int i = 0; i < contractOptions.Count; i++)
        {
            attitudeValue += cfgTeamMemberContractAttitude.satisfaction[i][contractOptions[i]];
        }

        if (attitudeValue >= 0)
            return true;

        return false;
    }


    public bool IsAcceptContract(ContractPlayerData contract)
    {
        if (ExpectSalary > EMDataFunctionRenewPlayerContract.GetConvertSalary(contract))
            return false;
        else return true;
    }

    public LuaManager.CfgContractAttitude AttitudeToContract(ContractPlayerData contract, bool isSpecailFreeMember)
    {
        if (isSpecailFreeMember)
            return LuaManager.Instance.GetConctractAttitude(100);
        return LuaManager.Instance.GetConctractAttitude(EMDataFunctionRenewPlayerContract.GetConvertSalary(contract) /
            (ExpectSalary * LuaManager.Instance.GetImpressionLevelByValue(GameManager.Instance._game._mediaPublicityManager.GetImpression(EMMediaAudience.Player)).salaryAdd)); //预期工资受选手好感度影响
    }

    public NegotiateContractResponseType GetContractResponse(NegotatiationType type)
    {
        if(_contractResponse == NegotiateContractResponseType.CanceledNegotiation || _contractResponse == NegotiateContractResponseType.JustBeenFiredByPlayer)
        {
            return _contractResponse;
        }

        if (type == NegotatiationType.RenewPlayer)
        {
            //续约在合同到期前3个月
            if (LastContract != CurrentContract || (null != CurrentContract && (CurrentContract.EndDate - GameManager.Instance._game.CurrentDate).Days > EMDataFunctionTransferContract.GetContractResponseTypeParam(NegotiateContractResponseType.WontRenewContractTooEarly)))
            {
                return NegotiateContractResponseType.WontRenewContractTooEarly;
            }
            //0.存在不满、愤怒、观望情绪 1.财政负数，不愿意续约  2.选手好感度 低于一定程度，不愿意续约
            else if (HaveDiscontentEmotion())
            {
                return NegotiateContractResponseType.WontRenewContractDiscontentEmotion;
            }
            else if(GameManager.Instance._game._finance.CirculatingFund < 0)
            {
                return NegotiateContractResponseType.FinancePoor;
            }
            else if(GameManager.Instance._game._mediaPublicityManager.GetImpression(EMMediaAudience.Player) < EMDataFunctionTransferContract.GetContractResponseTypeParam(NegotiateContractResponseType.WontRenewContract))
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

        if (patienceCurrent <= 0)
            return NegotiateContractResponseType.NoPatience;

        if (!IsTeamClaimAchieve(this))
        {
            return NegotiateContractResponseType.NotClaim;
        }

        return NegotiateContractResponseType.Interested;
    }

    private int _contractResponseParam;
    private NegotiateContractResponseType _contractResponse;
    void ContinueContract()
    {
 
        if (_contractResponse != NegotiateContractResponseType.Interested)
        {
            switch (_contractResponse)
            {
                case NegotiateContractResponseType.JustBeenFiredByPlayer:
                case NegotiateContractResponseType.CanceledNegotiation:
                    _contractResponseParam--;
                    if (_contractResponseParam <= 0)
                    {
                        _contractResponse = NegotiateContractResponseType.Interested;
                    }
                    break;
            }
        }

        if (GameManager.Instance._game.TransferDay() == 0) //进入转会期重置谈判耐心数
        {
            _attitudeValue = new List<List<int>>();
            for (int i = 0; i < 7; i++)
            {
                _attitudeValue.Add(new List<int>());
            }
            ResetContract();
        }

        if (null != CurrentContract && CurrentContract.EndDate == GameManager.Instance._game.CurrentDate) //合同到期
        {
            ContractChanged();
        }

        //自己选手续约的时候可以有些宽容度
        if (IsPlayerMember() && _data.patience == 1)
        {
            _data.patience = UnityEngine.Random.Range(2, 4);
            ResetContract();
        }
    }

    /// <summary>
    /// 玩家未履行谈判内容
    /// </summary>
    public void CanceledNegotiation()
    {
        _contractResponse = NegotiateContractResponseType.CanceledNegotiation;
        _contractResponseParam = EMDataFunctionTransferContract.GetContractResponseTypeParam(NegotiateContractResponseType.CanceledNegotiation);
    }
}