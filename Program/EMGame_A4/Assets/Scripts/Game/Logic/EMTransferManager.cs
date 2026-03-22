using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using XL.Game.Language;

public enum TransferStatus
{
    TransferOffer,//1.提出转会协议
    AcceptTransferOffer,//2.接受转会协议
    RejectTransferCanNegotiate,//3.拒绝转会协议，可协商
    RejectTransfer,//4.拒绝转会协议
    TransferListing,//5.挂牌出售
    TransferDone,//转会完成
}

public enum TransferDateType
{
    immediately,
    endofseason
}

public enum PlayerResponsed
{
    none,
    agree,
    reject,
    cancel
}


[Serializable]
public class TransferOfferData
{
    public int offerId;//合同ID，方便查找
    public int offerTeamId;//报价队伍
    public TransferStatus transferStatus;//转会状态
    public ContractTransferData transferContract; //转会合同
    public PlayerResponsed playerresponsed;
    public DateTime date;//转会合同提供时间

    public TransferOfferData(TransferOfferData data)
    {
        this.offerTeamId = data.offerTeamId;
        this.transferStatus = data.transferStatus;
        this.date = data.date;

        this.transferContract = new ContractTransferData();
        this.transferContract.memberId = data.transferContract.memberId;
        this.transferContract.memberTeamId = data.transferContract.memberTeamId;
        this.transferContract.offerTeamId = data.transferContract.offerTeamId;

        this.transferContract.transferFee = data.transferContract.transferFee;
        this.transferContract.transferDateType = data.transferContract.transferDateType;
        this.transferContract.transferDate = data.transferContract.transferDate;

    }

    public TransferOfferData(int offerteam,EMTeamMember member,long transferFee, TransferDateType dateType, DateTime transferDate)
    {
        this.offerTeamId = offerteam;
        this.transferStatus = TransferStatus.TransferOffer;
        this.date = GameManager.Instance._game.CurrentDate;
        this.transferContract = new ContractTransferData();
        this.transferContract.memberId = member._data.id;
        this.transferContract.offerTeamId = offerteam;

        if (member.GetTeam() != null)
            this.transferContract.memberTeamId = member.GetTeam()._data.id;

        this.transferContract.transferFee = transferFee;
        this.transferContract.transferDateType = dateType;
        this.transferContract.transferDate = transferDate;
    }

}

[Serializable]
//关于一个选手的转会数据
public class TransferData
{
    public int memberId;//转会的选手
    public int memberTeamId; //转会的选手的队伍

    public ContractTransferData listingContract;
    public bool finished;
    public int targetTeamId;
    public TransferDateType dateTpye;//转会日期 

    public DateTime modifyDate;//合同最新进展时间

    //各个俱乐部提供的转会报价，已经合同的进展
    public Dictionary<int,List<TransferOfferData>> offerData = new Dictionary<int, List<TransferOfferData>>();//报价 key => offerTeamId

    public TransferData(EMTeamMember member, TransferOfferData offer)
    {
        this.memberId = member._data.id;
        if (member.GetTeam() != null)
            this.memberTeamId = member.GetTeam()._data.id;

        List<TransferOfferData> datas = new List<TransferOfferData>();
        if (offer!=null)
        {
            datas.Add(offer);
            offerData.Add(offer.offerTeamId, datas);
        }

        modifyDate = GameManager.Instance._game.CurrentDate;
    }

    public void Finish(TransferOfferData offer)
    {
        this.finished = true;
        this.targetTeamId = offer.offerTeamId;
        this.dateTpye = offer.transferContract.transferDateType;
    }
}

[Serializable]
public class TransferHistoryData
{
    public int _competitionDataId;
    public DateTime date;
    public int memberId;
    public int outTeamId;
    public int inTeamId;
    public long price;

    public TransferHistoryData(int competitionDataId, DateTime date, int memberId, int outTeamId, int inTeamId, long price)
    {
        this._competitionDataId = competitionDataId;
        this.date = date;
        this.memberId = memberId;
        this.outTeamId = outTeamId;
        this.inTeamId = inTeamId;
        this.price = price;
    }
}

[Serializable]
public class TransferInKeyData
{
    public int teamMemberId;
    public int teamMemberTeamId;
    public int offerTeamId;
    public int index;
}

[Serializable]
public class EMTransferManager
{
    //搜索条件
    public List<MarketFilterData> _filterDataList = new List<MarketFilterData>();

    public Dictionary<int, TransferData> _transferData = new Dictionary<int, TransferData>();//key => teamMemberId
    public List<TransferHistoryData> _rencentTransfersData;
    public List<int> _playerTransferDataIn;
    public List<int> _playerTransferDataOut;

    public Dictionary<int, List<int>> _transferPool; //交易池 key:gameType * 1000 + leagueLevel
    protected Dictionary<int, List<int>> _preTransferPool; //预交易池 key:gameType * 1000 + leagueLevel
    protected Dictionary<int, List<List<int>>> _transferDistribution; //交易分布 key:gameType * 1000 + leagueLevel value:转会期第n天对应index n-1的交易完成名单
    protected Dictionary<int, int> _memberTrande; //选手交易情况 key memberID value teamID
    protected int _transferPoolLimit = 5000;
    protected List<List<int>> _myTransferPool; //交易池变动人员名单
    protected int _transferPoolChangeNum = 10; //交易池变动通知次数
     
    public void NewGame(EMGameType type)
    {
        _playerTransferDataIn = new List<int>();
        _playerTransferDataOut = new List<int>();

        _transferPool = new Dictionary<int, List<int>>();
        //for (int i = 0; i < (int)EMGameType.Count; i++)
        {
            for (int j = 1; j <= 4; j++) //TODO 这里写死的联赛最高四级
            {
                _transferPool.Add((int)type * 1000 + j, new List<int>());
            }
        }

        _rencentTransfersData = new List<TransferHistoryData>();

        _myTransferPool = new List<List<int>>();
        _myTransferPool.Add(new List<int>());
        _myTransferPool.Add(new List<int>());
    }

    public void NewSeason(int transferStartDay = 0, bool refreshTransferCenter = false) //赛季开始时会创建选手交易列表，并根据一定规则把选手交易分布到转会期中。即选手的卖出是在赛季开始的一刻决定好的，选手一定会在转会期的某一天被卖出去。
    {
        _preTransferPool = new Dictionary<int, List<int>>();
        _transferDistribution = new Dictionary<int, List<List<int>>>();

        //确定卖出名单
        foreach (var item in GameManager.Instance._game._competition)
        {
            int id = ((int)item.Value.Const.game) * 1000 + item.Value.Const.level;

            List<int> leaguePreTransferPool = new List<int>();

            List<int> teams = item.Value.season[item.Value.season.Count - 1]._teams;
            for (int i = 0; i < teams.Count; i++)
            {
                if(!GameManager.Instance._game.IsPlayerTeam(teams[i]))
                    leaguePreTransferPool.AddRange(GameManager.Instance._game.GetTeam(teams[i]).HandListingTeammember());
            }

            if (_preTransferPool.ContainsKey(id))
            {
                _preTransferPool[id].AddRange(leaguePreTransferPool);
            }
            else
                _preTransferPool.Add(id, leaguePreTransferPool);
        }

        //按规则分布名单 暂时按转会期transferDay天数来均匀分布
        foreach (var item in _preTransferPool)
        {
            List<List<int>> transferList = new List<List<int>>();
            _transferDistribution.Add(item.Key, transferList);

            List<int> allMembers = new List<int>();
            foreach (var member in item.Value)//打乱交易名单
            {
                allMembers.Insert(GameManager.Instance._random.Next(allMembers.Count + 1), member);
            }

            int count = allMembers.Count / (30 - transferStartDay); //每天交易个数
            if (count > 0) //每天确实可以交易count个
            {
                for (int i = 0; i < 30; i++)
                {
                    List<int> dayTransfer = new List<int>();
                    if (i >= transferStartDay)
                    {
                        for (int j = 0; j < count; j++)
                        {
                            dayTransfer.Add(allMembers[allMembers.Count - 1]);
                            allMembers.RemoveAt(allMembers.Count - 1);
                        }
                    }
                    transferList.Add(dayTransfer);
                }

                if (allMembers.Count > 0) //均分后余出来全部安排到最后一天
                    transferList[transferList.Count - 1].AddRange(allMembers);
            }
            else//不是每天都能有交易, 只在最后几天安排一天一个的交易
            {
                for (int i = 0; i < 30 - allMembers.Count; i++)
                {
                    transferList.Add(new List<int>());
                }
                for (int i = allMembers.Count; i < 30; i++)
                {
                    transferList.Add(new List<int> { allMembers[i - allMembers.Count] });
                }
            }
        }

        if(refreshTransferCenter)
        {
            RefreshTransferCenter();
        }
    }

    public void Continue()
    {
        DateTime curDate = GameManager.Instance._game.CurrentDate;

        //Warning 这里联赛休赛期计算按统一处理
        bool isTransferDate = false;

        GameManager.Instance._game.IsInTransferDate(curDate.DayOfYear);

        //自由选手
        //foreach(var member in GameManager.Instance._game._teamMember)
        //{
        //    if (member.Value.GetCompetition() != GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague()) continue;
        //    if (member.Value.IsFreeAgent())
        //    {
        //        if(!_transferData.ContainsKey(member.Value._data.id))
        //        {
        //            AddTransfer(member.Value, null);
        //        }
        //    }
        //}

        if (GameManager.Instance._game.TransferDay() == 0) //进入转会期
        {
            RefreshTransferCenter();
            GameManager.Instance._game._emailManager.SendTransferWindowOpen();

            if (!GameManager.Instance._game._firstSeason)
            {
                if (GameManager.Instance._game._sponsorManager._sponsorContractId != 0)
                {
                    if ((GameManager.Instance._game._sponsorManager._sponsorEndDate - GameManager.Instance._game.CurrentDate).Days > 30)
                        GameManager.Instance._game._emailManager.SendLeagueSponsorMoney();
                }
            }
        }

        //AI 转会 
        AITransfer(isTransferDate);

        //处理更新每一个交易(暂时简化取消)
        /**
        foreach (var item in _transferData)
        {
            TransferData transferData = item.Value;

            //把交易的处理分开来处理
            if((GameManager.Instance._game.CurrentDate - transferData.modifyDate).Days < _bReplyDays)
            //if (transferData.memberId % _bReplyDays == GameManager.Instance._game.CurrentDate.DayOfYear % _bReplyDays)
                continue;

            #region Not Finished
            if (transferData.finished == false)
            {
                //玩家转入
                if (_playerTransferDataIn.Contains(item.Key))
                {
                    HandleTransferIn(item.Value);
                }
                //玩家转出
                else if (_playerTransferDataOut.Contains(item.Key))
                {
                    HandleTransferOut(item.Value);
                }
                //AI之间
                else
                if (transferData.offerData.Count > 0)
                {
                    int index = transferData.memberId % transferData.offerData.Count;
                    int i = 0;
                    foreach (var offerItem in transferData.offerData)
                    {
                        //转会达成
                        if (i == index)
                        {
                            transferData.finished = true;
                            transferData.targetTeamId = offerItem.Key;
                            transferData.dateTpye = TransferDateType.endofseason;

                            EMTeamMember member = GameManager.Instance._game.GetTeamMember(transferData.memberId);
                            member.WaitToTransfer(transferData.targetTeamId);
                        }

                        i++;
                    }
                }
            }
            #endregion

            #region Finished

            //转会已经完成
            if (transferData.finished)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(transferData.memberId);

                if (transferData.dateTpye == TransferDateType.endofseason)
                {
                    if(member.IsFreeAgent())
                        member.TransferToTeam(transferData.targetTeamId);

                    if (member.GetCompetition().GetCurrentSeason().IsSeasonEnd())
                        member.TransferToTeam(transferData.targetTeamId);
                }
                else if (transferData.dateTpye == TransferDateType.immediately)
                {
                    member.TransferToTeam(transferData.targetTeamId);
                }
            }

            #endregion
        }

        **/

        if (curDate.Day == 15 || curDate.Day == DateTime.DaysInMonth(curDate.Year, curDate.Month))
        {
            //发送选手定期交易总览，每月15号跟月底最后一天会发送
            if (_rencentTransfersData.Count > 0)
            {
                GameManager.Instance._game._emailManager.SendHistoryTransfers(Utility.Clone(_rencentTransfersData));
                _rencentTransfersData.Clear();
            }
        }

        //交易池变动邮件通知
        for (int i = 0; i < _myTransferPool.Count; i++)
        {
           if (_myTransferPool[i].Count >= _transferPoolChangeNum)
            {
                List<int> myPool = new List<int>();
                myPool = Utility.Clone(_myTransferPool[i]);
                _myTransferPool[i].Clear();
                for (int j = myPool.Count - 1; j >= 0; j--)
                {
                    if(!GameManager.Instance._game._teamMember.ContainsKey(myPool[j])) //有选手被移出游戏
                    {
                        myPool.RemoveAt(j);
                    }
                    else
                    {
                        EMTeamMember m = GameManager.Instance._game.GetTeamMember(myPool[j]);
                        if(m.ContractStatus == ContractStatus.FreeAgent)
                        {
                            myPool.RemoveAt(j);
                        }
                    }
                }

                if(myPool.Count > 0)
                    GameManager.Instance._game._emailManager.SendRecentTransfers(myPool);
            }
        }

        //自由选手市场
        List<EMTeamMember> recycleMember = new List<EMTeamMember>();
        foreach (var list in _transferPool)
        {
            int freeAgentCount = 0;
            int specialFreeAgentCount = 0;
            for (int i = 0; i < list.Value.Count; i++)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(list.Value[i]);
                if (null != member && member.ContractStatus == ContractStatus.FreeAgent)
                {
                    freeAgentCount++;

                    if(member.IsSpecialFreeMember())
                    {
                        specialFreeAgentCount++;
                    }

                    //自由选手长期保持自由身份超过一定时间后会被系统回收
                    member.freeAgentDays++;
                    if(member.freeAgentDays >= member.freeAgentRecyleTime)
                    {
                        recycleMember.Add(member);
                    }
                }
            }

            //关闭默认自由市场选手刷新 改为由探子提供 但是留下免费自由选手
            int level = list.Key % 1000;
            //保底5个特价自由选手
            while (specialFreeAgentCount < 5)
            {
                EMTeamMember m = GameManager.Instance._game.CreateFreeMember(GameManager.Instance._game.GetPlayerTeam()._data.game, level, true);
                m.AddKnowledge(1,1);
                m._bySeeked = true;
                freeAgentCount++;
                specialFreeAgentCount++;
            }

            ////自由市场不满20人 自动补充一人
            //if (freeAgentCount < 20)
            //{
            //    GameManager.Instance._game.CreateFreeMember(GameManager.Instance._game.GetPlayerTeam()._data.game, level);
            //    freeAgentCount++;
            //}
        }

        for (int i = 0; i < recycleMember.Count; i++)
        {
            recycleMember[i].Retire(false, true);
        }
    }

    public void RefreshTransferCenter()
    {
        float priceBottom = LuaManager.Instance.GetAIListingPrice()[0];
        float priceTop = LuaManager.Instance.GetAIListingPrice()[1];
        foreach (var item in _preTransferPool)
        {
            foreach (var m in item.Value)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
                member.Listing(Convert.ToInt64(member.PlayerValue * Utility.Random(GameManager.Instance._random, priceBottom, priceTop)));
            }
        }
    }



    public void PlayerSellMember(EMTeamMember member, long price, int index)
    {
        member.Listing(price);

        //加入预交易池
        int key = (int)GameManager.Instance._game.GetPlayerTeam()._data.game * 1000 + GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level;
        _preTransferPool[key].Add(member._data.id);

        //分配交易
        int day = GameManager.Instance._game.TransferDay();
        bool trade = false;
        float[] percent = LuaManager.Instance.GetFactorLisingPricePercent();
        while(!trade && day < 30)
        {
            trade = Utility.RandomValid(GameManager.Instance._random, 0f, 1f, percent[index]);
            day++;
        }
        if(day < 30)
        {
            _transferDistribution[key][day].Add(member._data.id);
        }
    }

    public void CancelSellMember(EMTeamMember member, bool isAI = false)
    {
        int key = 0;
        if(!isAI)
            key = (int)GameManager.Instance._game.GetPlayerTeam()._data.game * 1000 + GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level;
        else
            key = (int)member.GetTeam()._data.game * 1000 + member.GetTeam().GetCurrentLeague().Const.level;
        int mI = -1, mJ = -1;
        bool done = false;
        foreach (var item in _transferDistribution[key])
        {
            for (int j = 0; j < _transferDistribution[key].Count; j++)
            {
                for (int i = _transferDistribution[key][j].Count - 1; i >= 0; i--)
                {
                    if(_transferDistribution[key][j][i] == member._data.id)
                    {
                        mI = i;
                        mJ = j;
                        done = true;
                        break;
                    }
                }
                if (done)
                    break;
            }
            if (done)
                break;
        }

        if(mJ >= 0 && mI >= 0)
            _transferDistribution[key][mJ].RemoveAt(mI);
        member._contractStatus = ContractStatus.NoFreeAgent;
    }



    void AITransfer(bool isTransferDate)
    {
        //选手的出售统一转移到转会期进行
        #region 出售选手
        //foreach (var cp in GameManager.Instance._game._competition)
        //{
        //    //if (cp.Value != GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague()) continue; //Test

        //    int teamIndex = GameManager.Instance._game.CurrentDate.DayOfYear %  cp.Value.Const.teamCount;
        //    for (int i = 0; i < computeSellTeamCount; i++)
        //    {
        //        int index = (teamIndex + i) % cp.Value.Const.teamCount;
        //        int t = cp.Value.GetCurrentSeason()._teams[index];
        //        EMTeam team = GameManager.Instance._game.GetTeam(t);
        //        if (!team.IsPlayerTeam())
        //        {
        //            team.HandListingTeammember();
        //        }
        //    }
        //}
        #endregion

        #region 购买选手
        {
            Dictionary<int, List<int[]>> offers = new Dictionary<int, List<int[]>>(); //本日的所有AI报价 key:member ID value: [0]team ID [1]offer value
            int transferDay = GameManager.Instance._game.TransferDay();

            foreach (var cp in GameManager.Instance._game._competition)
            {
                //if (cp.Value != GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague()) continue; //Test

                //按特定逻辑尝试购买补强(非必须)
                int computeBuyTeamCount = 1;//每天每个联赛更新的队伍数量
                int teamIndex = GameManager.Instance._game.CurrentDate.DayOfYear + computeBuyTeamCount % cp.Value.Const.teamCount;
                for (int i = 0; i < computeBuyTeamCount; i++)
                {
                    int index = (teamIndex + i) % cp.Value.Const.teamCount;
                    int t = cp.Value.GetCurrentSeason()._teams[index];
                    EMTeam team = GameManager.Instance._game.GetTeam(t);
                    if (!team.IsPlayerTeam())
                    {
                        team.HandBuyTeammember(isTransferDate);
                    }
                }

                //转会期按既定安排去购买
                if (transferDay < 30)//转会期内决定当天交易情况
                {
                    int key = (int)cp.Value.Const.game * 1000 + cp.Value.Const.level;
                    //if (transferDay < 30)
                    {
                        //决定队伍报价 暂定为全随机(是否考虑模板等因素?)
                        foreach (int t in cp.Value.GetCurrentSeason()._teams)
                        {
                            foreach (int m in _transferDistribution[key][transferDay])
                            {
                                //交给EMTeam处理是否需要、该出多少钱来报价该EMMember
                                if (!GameManager.Instance._game.IsPlayerTeam(t))
                                {
                                    int offerValue = GameManager.Instance._game.GetTeam(t).HandTeamMemberOffer(m);
                                    if (offerValue > 0)
                                    {
                                        if (!offers.ContainsKey(m))
                                            offers.Add(m, new List<int[]>());
                                        offers[m].Add(new int[2] { t, offerValue });
                                    }
                                }
                            }
                        }
                    }
                }
            }

            if (transferDay <= 30 && transferDay > 0)//转会期第二天到 非转会期第一天 决定交易第二天落实交易
            {
                if (null == _memberTrande)
                {
                    _memberTrande = new Dictionary<int, int>();
                }

                //落实交易
                List<TransferHistoryData> playerMemberTrade = new List<TransferHistoryData>();
                foreach (var item in _memberTrande)
                {
                    EMTeamMember member = GameManager.Instance._game.GetTeamMember(item.Key);
                    if (member.ContractStatus != ContractStatus.NoFreeAgent)
                    {
                        if (member.IsPlayerMember())
                        {
                            int seasonID = GameManager.Instance._game._last3CompetionData[GameManager.Instance._game._last3CompetionData.Count - 1].EMSeasonId;
                            TransferHistoryData transferData = new TransferHistoryData(seasonID, GameManager.Instance._game.CurrentDate, member._data.id, member.GetTeam()._data.id,item.Value, member.TransactionFee);
                            GameManager.Instance._game._achivementManager.SellMember();
                            GameManager.Instance._achivementManager_Wegame.AddAchievement("achivement007", 1);
                            playerMemberTrade.Add(transferData);
                        }
                        GameManager.Instance._game.GetTeam(item.Value).HandDoOffer(member);
                    }
                    else
                    {
                        //AI挂牌的选手被玩家买走
                        //Debug.LogError(member._data.id + " cannot be traded because it's " + member.ContractStatus);
                    }
                }

                if(playerMemberTrade.Count>0)
                {
                    GameManager.Instance._game._emailManager.SendPlayerSale(playerMemberTrade);
                }

                _memberTrande.Clear();

                if(transferDay == 30) //转会期结束后
                {
                    //如果预交易池里的选手没有被买完,全部取消挂牌,继续执行合同
                    foreach (var item in _preTransferPool)
                    {
                        foreach (var m in item.Value)
                        {
                            EMTeamMember member = GameManager.Instance._game.GetTeamMember(m);
                            if(member.ContractStatus == ContractStatus.Listing)
                            {
                                member.NotListing();
                            }
                        }
                    }

                    //如果卖出过选手的战队人数不组卖出前人数，尝试从自由市场签约
                    foreach (var team in GameManager.Instance._game._team)
                    {
                        if(!team.Value.IsPlayerTeam())
                            team.Value.HandEndTransfer();
                    }
                }
            }

            if (offers.Count > 0) //处理AI报价 按报价最高成交处理
            {
                if (null == _memberTrande)
                {
                    _memberTrande = new Dictionary<int, int>();
                }

                foreach (var item in offers)
                {
                    item.Value.Sort((x, y) => (y[1].CompareTo(x[1]))); //降序排列
                    _memberTrande.Add(item.Key, item.Value[0][0]); //加入交易名单 第二天落实交易
                }
            }
        }
        #endregion
    }

    void HandleTransferIn(TransferData transferData)
    {  
        //交易处理
        List<TransferOfferData> offers = new List<TransferOfferData>();

        foreach (var offerItem in transferData.offerData)
        {
            //只处理玩家的报价合同
            if (!GameManager.Instance._game.IsPlayerTeam(offerItem.Key))
                continue;

            TransferOfferData playerOffer = offerItem.Value[offerItem.Value.Count - 1];

            //处理转会玩家已经报价，等待Ai回复
            if (playerOffer.transferStatus == TransferStatus.TransferOffer)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(transferData.memberId);
                EMTeam team = GameManager.Instance._game.GetTeam(playerOffer.transferContract.memberTeamId);

                long transferFee = EMDataFunctionTransferContract.GetConvertTransferFee(playerOffer.transferContract);
                long transferFeeMax = EMDataFunctionTransferContract.GetExpectedTransferFee(member);
                long transferFeeMin= EMDataFunctionTransferContract.GetExpectedTransferFeeMin(member);

                if (transferFee  > transferFeeMax)
                {
                    //成功
                    TransferOfferData newoffer = new TransferOfferData(playerOffer);
                    newoffer.transferStatus = TransferStatus.AcceptTransferOffer;
                    offers.Add(newoffer);

                    //EmailData em = new EmailData();
                    //em.time = GameManager.Instance._game.CurrentDate;

                    //em.title = "sent.agreetransfer";

                    ////em.sender = "";

                    //em.category = EmailCategory.Transfer;
                    //em.tpye = EmailType.TransferContractIn;
                    //em.content = " \n";

                    //TransferInKeyData keyData = new TransferInKeyData();
                    //keyData.teamMemberId = playerOffer.transferContract.memberId;
                    //keyData.teamMemberTeamId = playerOffer.transferContract.memberTeamId;
                    //keyData.offerTeamId = playerOffer.offerTeamId;
                    //keyData.index = offerItem.Value.Count;
                    //em.data = keyData;
                    //GameManager.Instance._game._emailManager.SendEmail(em);
                }
                else if (transferFee < transferFeeMin)
                {
                    //失败
                    TransferOfferData newoffer = new TransferOfferData(playerOffer);
                    newoffer.transferStatus = TransferStatus.RejectTransfer;
                    offers.Add(newoffer);

                    //EmailData em = new EmailData();
                    //em.time = GameManager.Instance._game.CurrentDate;

                    //em.title = em.title = "sent.rejecttransfer";

                    ////em.sender = "";

                    //em.category = EmailCategory.Transfer;
                    //em.tpye = EmailType.TransferContractIn;
                    //em.content = " \n";

                    //TransferInKeyData keyData = new TransferInKeyData();
                    //keyData.teamMemberId = playerOffer.transferContract.memberId;
                    //keyData.teamMemberTeamId = playerOffer.transferContract.memberTeamId;
                    //keyData.offerTeamId = playerOffer.offerTeamId;
                    //keyData.index = offerItem.Value.Count;
                    //em.data = keyData;
                    //GameManager.Instance._game._emailManager.SendEmail(em);
                }
                else
                {
                    TransferOfferData newoffer = new TransferOfferData(playerOffer);
                    newoffer.transferStatus = TransferStatus.RejectTransferCanNegotiate;
                    offers.Add(newoffer);

                    //EmailData em = new EmailData();
                    //em.time = GameManager.Instance._game.CurrentDate;

                    //em.title = em.title = "sent.rejecttransfer";

                    ////em.sender = "";

                    //em.category = EmailCategory.Transfer;
                    //em.tpye = EmailType.TransferContractIn;
                    //em.content = " \n";

                    //TransferInKeyData keyData = new TransferInKeyData();
                    //keyData.teamMemberId = playerOffer.transferContract.memberId;
                    //keyData.teamMemberTeamId = playerOffer.transferContract.memberTeamId;
                    //keyData.offerTeamId = playerOffer.offerTeamId;
                    //keyData.index = offerItem.Value.Count;
                    //em.data = keyData;
                    //GameManager.Instance._game._emailManager.SendEmail(em);
                }
            }

            //AI接受转会,玩家确定,
            if (playerOffer.transferStatus == TransferStatus.TransferDone)
            {
                //1.发送转会成功邮件

            }
        }

        foreach (var o in offers)
        {
            if (!transferData.offerData.ContainsKey(o.offerTeamId))
            {
                List<TransferOfferData> datas = new List<TransferOfferData>();
                transferData.offerData.Add(o.offerTeamId, datas);
            }

            transferData.offerData[o.offerTeamId].Add(o);
        }
 
    }

    void HandleTransferOut(TransferData transferData)
    {
 

        foreach (var offerItem in transferData.offerData)
        {
            TransferOfferData offer = offerItem.Value[offerItem.Value.Count - 1];

            //挂牌,有没有俱乐部要购买
            if (offer.transferStatus == TransferStatus.TransferListing)
            {
                EMTeamMember member = GameManager.Instance._game.GetTeamMember(transferData.memberId);

                  
            }
        }
 
    }

    //球员转入
    public void AddPlayerTransferIn(EMTeamMember teamMember, TransferOfferData offer)
    {
        if (!_transferData.ContainsKey(teamMember._data.id))
        {
            _transferData.Add(teamMember._data.id, new TransferData(teamMember, offer));
        }
        else
        {
            if(! _transferData[teamMember._data.id].offerData.ContainsKey(offer.offerTeamId))
            {
                _transferData[teamMember._data.id].offerData.Add(offer.offerTeamId, new List<TransferOfferData>());
            }

            _transferData[teamMember._data.id].offerData[offer.offerTeamId].Add(offer);
        }

        _playerTransferDataIn.Add(teamMember._data.id);
    }

    public void RemovePlayerTransferIn(EMTeamMember teamMember)
    {
        if (_transferData.ContainsKey(teamMember._data.id))
        {
            int playerTeamId = GameManager.Instance._game.GetPlayerTeam()._data.id;
            if (_transferData[teamMember._data.id].offerData.ContainsKey(playerTeamId))
            {
                _transferData[teamMember._data.id].offerData.Remove(playerTeamId);
            }
        }
    }

    //球员转出
    public void AddPlayerTransferOut(EMTeamMember teamMember, ContractTransferData listingOffer)
    {
        if (!_transferData.ContainsKey(teamMember._data.id))
        {
            _transferData.Add(teamMember._data.id, new TransferData(teamMember, null));
        }
        _transferData[teamMember._data.id].listingContract = listingOffer;
        _playerTransferDataOut.Add(teamMember._data.id);
    }

    public void RemovePlayerTransferOut(EMTeamMember teamMember)
    {
        if (_transferData.ContainsKey(teamMember._data.id))
        {
            _transferData.Remove(teamMember._data.id);
        }
    }

    public void AddTransfer(EMTeamMember teamMember, TransferOfferData offer)
    {
        if(!_transferData.ContainsKey(teamMember._data.id))
        {
            _transferData.Add(teamMember._data.id, new TransferData(teamMember, offer));
        }
        else
        {
            if(offer!=null)
            {
                if (!_transferData[teamMember._data.id].offerData.ContainsKey(offer.offerTeamId))
                {
                    _transferData[teamMember._data.id].offerData.Add(offer.offerTeamId, new List<TransferOfferData>());
                }
                _transferData[teamMember._data.id].offerData[offer.offerTeamId].Add(offer);
            }
            //AI 挂牌选手
            else
            {
                _transferData.Remove(teamMember._data.id);
                _transferData.Add(teamMember._data.id, new TransferData(teamMember, offer));
            }

        }

        //有AI报价选手
        /*if (_playerTransferDataOut.Contains(teamMember._data.id))
        {
            EmailData em = new EmailData();
            em.time = GameManager.Instance._game.CurrentDate;

            EMTeam team = GameManager.Instance._game.GetTeam(offer.offerTeamId);

            string str = Language.Instance.GetText("sent.buyyourteammember{0:S}");
            str = string.Format(str, teamMember._data.nickName);
            em.title = str;

            em.sender = team.GetClub()._data.name;

            em.tpye = EmailType.TransferContractIn;
            em.content = " \n";

            TransferInKeyData keyData = new TransferInKeyData();
            keyData.teamMemberId = offer.transferContract.memberId;
            keyData.teamMemberTeamId = offer.transferContract.memberTeamId;
            keyData.offerTeamId = offer.offerTeamId;
            keyData.index = _transferData[teamMember._data.id].offerData[offer.offerTeamId].Count-1;
            em.data = keyData;
            GameManager.Instance._game.SendEmail(em);
        }
        */
     

        //测试 转会历史
        /* TransferHistoryData historyData = new TransferHistoryData();
         historyData.date = GameManager.Instance._game.CurrentDate;
         historyData.memberId = data.memberId;
         historyData.outTeamId = data.memberTeamId;
         historyData.inTeamId = data.memberTeamId;
         historyData.price = 212313;
         historyData._competitionDataId = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().GetCurrentSeason().EMSeasonId;
         AddTransferHistoryData(true, historyData);
         AddTransferHistoryData(false, historyData);*/
    }

    public void RemoveTransfer(EMTeamMember teamMember)
    {
        if (_transferData.ContainsKey(teamMember._data.id))
        {
            _transferData.Remove(teamMember._data.id);
        }
    }

    public void InflunceFromRetire(EMTeamMember member)
    {
        int[] data = null;
        foreach (var pool in _transferPool)
        {
            for(int i = 0; i < pool.Value.Count; i ++)
            {
                if(pool.Value[i] == member._data.id)
                {
                    data = new int[2] { pool.Key, i };
                    break;
                }
            }
        }

        if(null != data)
        {
            _transferPool[data[0]].RemoveAt(data[1]);
        }
    }

    //交易池变动
    public void TransferPoolChanged(EMTeamMember member, ContractStatus status)
    {
        if (member.GetLeagueLevel() == 0) //没有联赛的选手不计
            return;

        int level = member.GetLeagueLevel();
        int key = (int)member._data.game * 1000 + level;

        int index = -1;
        for (int i = 0; i < _transferPool[key].Count; i++)
        {
            if(_transferPool[key][i] == member._data.id)
            {
                index = i;
                break;
            }
        }

        if(status == ContractStatus.Listing || status == ContractStatus.FreeAgent)
        {
            if(index < 0)
            {
                _transferPool[key].Add(member._data.id);
                //if (GameManager.Instance._game.GetPlayerClub() != null)
                //{
                //    List<int> playerTeams = GameManager.Instance._game.GetPlayerTeams();
                //    for (int i = 0; i < playerTeams.Count; i++)
                //    {
                        EMTeam playerTeam = GameManager.Instance._game.GetPlayerTeam();
                        if (playerTeam.GetCurrentLeague().Const.level == level && playerTeam._data.game == member._data.game) //玩家队伍与交易池联赛一致
                        {
                            if (!_myTransferPool[0].Contains(member._data.id) && !member.IsPlayerMember())
                                _myTransferPool[0].Add(member._data.id);//记录交易池变动
                            //break;
                        }
                //    }
                //}
                if(_transferPool[key].Count > _transferPoolLimit)
                {
                    int delete = 0;
                    for (int i = 0; i < _transferPool[key].Count; i++)
                    {
                        if(!GameManager.Instance._game.GetTeamMember(_transferPool[key][i]).IsFreeAgent())
                        {
                            delete = i;
                            break;
                        }
                    }
                    _transferPool[key].RemoveAt(delete);
                }
            }
        }
        else
        {
            if(index >= 0)
            {
                _transferPool[key].RemoveAt(index);

                if (GameManager.Instance._game.GetPlayerClub() != null)
                {
                    List<int> playerTeams = GameManager.Instance._game.GetPlayerTeams();
                    for (int i = 0; i < playerTeams.Count; i++)
                    {
                        if(_myTransferPool[i].Contains(member._data.id))
                        {
                            _myTransferPool[i].Remove(member._data.id);
                        }
                    }
                }
            }
        }
    }



    //0 all  1 in  2 out
    public List<TransferData> GetAllTransfer(int type)
    {

        List<TransferData> testData = new List<TransferData>();

        foreach (var item in _transferData)
        {
            if (item.Value.offerData.Count>0)
            {
                testData.Add(item.Value);
            }
        }

        return testData;


        if (type == 1)
        {
            List<TransferData> data = new List<TransferData>();

            foreach(var item in _transferData)
            {
                if (!GameManager.Instance._game.IsPlayerTeam(item.Value.memberTeamId))
                {
                    data.Add(item.Value);
                }
            }

            return data;
        }
        else if (type == 2)
        {
            List<TransferData> data = new List<TransferData>();

            foreach (var item in _transferData)
            {
                if (!GameManager.Instance._game.IsPlayerTeam(item.Value.memberTeamId))
                {
                    data.Add(item.Value);
                }
            }

            return data;
        }
        else
        {
            List<TransferData> data = new List<TransferData>();

            foreach (var item in _transferData)
            {
               data.Add(item.Value);
            }

            return data;
        }
        
    }

    public List<TransferData> GetAllPlayerTransfer(int type)
    {
        //0 all  1 in  2 out
        if (type == 1)
        {
            List<TransferData> data = new List<TransferData>();

            foreach (var item in _playerTransferDataIn)
            {
                TransferData transferData = _transferData[item];
                if (!GameManager.Instance._game.IsPlayerTeam(transferData.memberTeamId))
                {
                    data.Add(transferData);
                }
            }

            return data;
        }
        else if (type == 2)
        {
            List<TransferData> data = new List<TransferData>();

            foreach (var item in _playerTransferDataOut)
            {
                TransferData transferData = _transferData[item];
                if (GameManager.Instance._game.IsPlayerTeam(transferData.memberTeamId))
                {
                    data.Add(transferData);
                }
            }

            return data;
        }
        else
        {
            List<TransferData> data = new List<TransferData>();

            foreach (var item in _playerTransferDataIn)
            {
                TransferData transferData = _transferData[item];
                if (!GameManager.Instance._game.IsPlayerTeam(transferData.memberTeamId))
                {
                    data.Add(transferData);
                }
            }

            foreach (var item in _playerTransferDataOut)
            {
                TransferData transferData = _transferData[item];
                if (GameManager.Instance._game.IsPlayerTeam(transferData.memberTeamId))
                {
                    data.Add(transferData);
                }
            }

            return data;
        }

    }

    #region Transfer History

    protected Dictionary<int,List<TransferHistoryData>> _transferHistoryInData = new  Dictionary<int, List<TransferHistoryData>>();
    protected Dictionary<int,List<TransferHistoryData>> _transferHistoryOutData = new  Dictionary<int, List<TransferHistoryData>>();
    public List<TransferHistoryData> _transferHistoryData = new List<TransferHistoryData>();

    public Dictionary<int, List<TransferHistoryData>> GetPlayerAllInTransfer()
    {
        return _transferHistoryInData;
    }

    public Dictionary<int, List<TransferHistoryData>> GetPlayerAllOutTransfer()
    {
        return _transferHistoryOutData;
    }

    public void AddTransferHistoryData(bool isIn,TransferHistoryData data)
    {
        if (isIn)
        {
            if (!_transferHistoryInData.ContainsKey(data._competitionDataId))
            {
                _transferHistoryInData.Add(data._competitionDataId,new List<TransferHistoryData>());
            }

            _transferHistoryInData[data._competitionDataId].Add(data);
        }
           
        else
        {
            if (!_transferHistoryOutData.ContainsKey(data._competitionDataId))
            {
                _transferHistoryOutData.Add(data._competitionDataId, new List<TransferHistoryData>());
            }

            _transferHistoryOutData[data._competitionDataId].Add(data);
        }
    }

    #endregion
}
