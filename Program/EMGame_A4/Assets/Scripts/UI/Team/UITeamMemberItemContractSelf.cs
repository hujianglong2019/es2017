using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;
using XL.Game.Language;

//自己俱乐部队员的合同管理
public class UITeamMemberItemContractSelf : MonoBehaviour
{
    private EMTeamMember _member;

    public UIClubIcon _teamIcon;
    public TMPro.TMP_Text _teamNamePro;
    public Text _contractSalaryLimit;
    public Text _playervalue;

    public Button _btnSell;
    public Button _btnTerminate;
    public Button _btnRenewal;

    public Button _btnNegotiateContract;
    public Button _btnNegotiateTransfer;

    public GameObject _bg;
    public GameObject _shineBg;
    public GameObject _listingTips;

    public UIHintCustom _sellHint;

    public Text _contractStartTime, _contractEndTime, _contractSalary, _contractSignfee, _contractTransferFee, _contractPenalty, _contractMatchBonus, _contractSeasonBonus;// _contractLocational, _contractLocationalDesc;

    void Awake()
    {
        _btnTerminate.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickTerminate);
        _btnRenewal.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickRenewal);

        _btnNegotiateContract.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickNegotiateContract);
        _btnNegotiateTransfer.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickNegotiateTransfer);
    }

    //出售选手
    void OnClickSellPlayer()
    {
        List<EMTeamMember> _discontentPlayers = new List<EMTeamMember>();
        List<LuaManager.CfgTeamMemberClaim> _cfgTeamMemberClaim = new List<LuaManager.CfgTeamMemberClaim>();

        if (NeedWarningSellPlayer(out _discontentPlayers, out _cfgTeamMemberClaim))
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMemberBeforeListingOrSell, UIManager.CanvasType.top, new UITeamMemberBeforeListingOrFire.UIDialogCallBack(SellPlayer), _discontentPlayers, _cfgTeamMemberClaim);
        }
        else
        {
            SellPlayer(UIDialogBtnStat.ok);
        }
    }

    void SellPlayer(UIDialogBtnStat stat)
    {
        if(stat== UIDialogBtnStat.ok)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMemberListing, UIManager.CanvasType.top, new UITeamMemberListing.UIDialogCallBack(CallbackSell), _member);
        }
    }

    void CallbackSell(UIDialogBtnStat stat, long listingPrice, int index)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            GameManager.Instance._game._transferManager.PlayerSellMember(_member, listingPrice, index);

            //ContractTransferData transferContract = new ContractTransferData();
            //transferContract.memberId = _member._data.id;
            //transferContract.memberTeamId = _member.GetTeam()._data.id;
            //transferContract.offerTeamId = 0;
            //transferContract.transferFee = listingPrice;
            //transferContract.transferDateType = TransferDateType.immediately;
            //transferContract.transferDate = GameManager.Instance._game.CurrentDate;

            //GameManager.Instance._game._transferManager.AddPlayerTransferOut(_member, transferContract);

            Show(_member);
        }
    }

    //取消出售选手
    void OnClickCancelSellPlayer()
    {
        //UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Transfer, UIManager.CanvasType.normal);
        //(UIManager.Instance.GetUI(UIModelName.Transfer, UIManager.CanvasType.normal) as UITransfer)._market._transferCenter.isOn = true;
        UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"STRINGS.WORD.CANCEL", string.Format(Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.CANCELLISTING_0S"), _member._data.nickName), UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(CallbackSellPlayer));
    }

    void CallbackSellPlayer(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            GameManager.Instance._game._transferManager.CancelSellMember(_member);
            Show(_member);
        }
    }

    //出售选手可能引发不满，提示玩家
    bool NeedWarningSellPlayer(out List<EMTeamMember> _discontentPlayers, out List<LuaManager.CfgTeamMemberClaim> _cfgTeamMemberClaim)
    {
        EMTeamMember _sellmember = _member;
        EMTeam team = _sellmember.GetTeam();

        _discontentPlayers = new List<EMTeamMember>();
        _cfgTeamMemberClaim = new List<LuaManager.CfgTeamMemberClaim>();

        foreach (var m in team.GetAllTeamMember())
        {
            if (m != _sellmember)
            {
                List<LuaManager.CfgTeamMemberClaim> cfgTeamMemberClaim = new List<LuaManager.CfgTeamMemberClaim>();
                for (int i = 0; i < m._data.TeamClaim.Length; i++)
                {
                    LuaManager.CfgTeamMemberClaim claim = LuaManager.Instance.GetTeamMemberClaim(m._data.TeamClaim[i]);

                    if (claim.IDType != EMTeamMemberClaimID.MemberAbility)
                        continue;

                    if (EMTeamMember.IsClaimAchieve(m, GameManager.Instance._game.GetPlayerTeam(), claim))
                    {
                        cfgTeamMemberClaim.Add(claim);
                    }
                }

                for (int i = 0; i < cfgTeamMemberClaim.Count; i++)
                {
                    List<EMTeamMember> teammates = new List<EMTeamMember>();
                    foreach (var p in team.GetAllTeamMember())
                    {
                        if (p != _sellmember)
                            teammates.Add(p);
                    }

                    if (!CheckSellPlayer(m, teammates, cfgTeamMemberClaim[i]))
                    {
                        _discontentPlayers.Add(m);
                        _cfgTeamMemberClaim.Add(cfgTeamMemberClaim[i]);
                    }
                }
            }
        }

        if (_discontentPlayers.Count > 0)
            return true;
        return false;
    }

    bool CheckSellPlayer(EMTeamMember member, List<EMTeamMember> teammates, LuaManager.CfgTeamMemberClaim claim)
    {

        int playerCount, positionIndex = 0;
        float overall = 0;

        if (!int.TryParse(claim.param[0], out playerCount) || !int.TryParse(claim.param[2], out positionIndex)
            || !float.TryParse(claim.param[1], out overall))
        {
            Utility.LogError("TeamMemberClaim  param type error ID:" + claim.id.ToString());
        }
        else
        {
            string position = "";
            if (member._data.game == EMGameType.MOBA)
            {
                EMGamePositionMoba mp = (EMGamePositionMoba)(positionIndex);
                position = mp.ToString();
            }
            else if (member._data.game == EMGameType.FPS)
            {
                EMGamePositionFPS mp = (EMGamePositionFPS)(positionIndex);
                position = mp.ToString();
            }

            int playerCountHave = 0;
            foreach (var m in teammates)
            {
                if (m._data.position[0] == position && m.OverallStar >= overall)
                {
                    playerCountHave++;
                }
            }
            if (playerCountHave >= playerCount)
                return true;
        }

        return false;
    }



    //解雇选手
    void OnClickTerminate()
    {
        List<EMTeamMember> _discontentPlayers = new List<EMTeamMember>();
        List<LuaManager.CfgTeamMemberClaim> _cfgTeamMemberClaim = new List<LuaManager.CfgTeamMemberClaim>();

        if (NeedWarningSellPlayer(out _discontentPlayers,out _cfgTeamMemberClaim ))
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMemberBeforeListingOrSell, UIManager.CanvasType.top, new UITeamMemberBeforeListingOrFire.UIDialogCallBack(Terminate), _discontentPlayers, _cfgTeamMemberClaim);
        }
        else
        {
            Terminate(UIDialogBtnStat.ok);
        }

    }

    //解雇选手
    void Terminate(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            TransactionItem item = new TransactionItem();
            item.title = _member._data.nickName + " " + Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.BREAKCLAUSE");
            item.cost = -_member.GetPenatly();
            UIManager.Instance.Command(UIOperation.Show, UIModelName.FinanceExpense, UIManager.CanvasType.top, item, new UIFinanceExpense.UIFinanceExpenseCallBack(CallbackTerminate));
        }

    }

    void CallbackTerminate(UIDialogBtnStat stat)
    {
        if(stat== UIDialogBtnStat.ok)
        {
            GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, "STRINGS.UI.STAFF_DETAIL.BREAKCLAUSE", -_member.GetPenatly(),TransactionItem.ExpensesType.Contract);
            _member.Termination();
            UIManager.Instance.RefreshActiveUI();
        }
    }

    //续约选手
    void OnClickRenewal()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ContractPlayer, UIManager.CanvasType.normal, _member, NegotatiationType.RenewPlayer);
    }

    //查看选手合同
    void OnClickNegotiateContract()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ContractPlayer, UIManager.CanvasType.normal, _member);
    }

    //查看转会合同
    void OnClickNegotiateTransfer()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ContractTransfer, UIManager.CanvasType.normal, _member);
    }


    public void Show(EMTeamMember member)
    {
        _member = member;

        if (null != _bg)
            _bg.SetActive(_member.CurrentContract != null);

        if (_member.CurrentContract != null)
        {
            //自己的选手一定有合同
            EMTeam team = GameManager.Instance._game.GetTeam(_member.CurrentContract.teamId);
            EMClub club = team.GetClub();
            _teamIcon.ShowIcon(club._data.figure);
            _teamNamePro.text = "<link=\"ai_club:" + club._data.id.ToString() + "\">" + club._data.name + "</link>";

            _shineBg.SetActive(false);

            string salaryAndLimit = Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.SALARYUNTIL");
            salaryAndLimit = string.Format(salaryAndLimit, Utility.GetMoneyWithSymbol(_member.CurrentContract.salary, GameConst.CurrencyType(), false), GameConst.CurrentTimeFormat(_member.CurrentContract.EndDate));
            if(_member.LastContract != _member.CurrentContract) //已续约过
            {
                salaryAndLimit += " (" + Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.CONTRACTEXTENDED") + " " + GameConst.CurrentTimeFormat(_member.LastContract.EndDate) + ")";
            }
            else //未续约过
            {
                if ((_member.CurrentContract.EndDate - GameManager.Instance._game.CurrentDate).Days <= 90)
                {
                    _shineBg.SetActive(true);
                }
            }
            _contractSalaryLimit.text = salaryAndLimit;
            _playervalue.text = Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.PLAYERVALUE") +" " + Utility.GetMoneyWithSymbol(_member.PlayerValue, GameConst.CurrencyType(), false);

            //if(_member._contracts.Count>=2)
            //{
            //    _btnRenewal.gameObject.SetActive(false);
            //}
            //else
            //{
            //    _btnRenewal.gameObject.SetActive(true);
            //}

            //_btnSell.gameObject.SetActive(false); //暂时不允许玩家出售选手

            if((null == member.PreContract || _member.PreContract.startDate == _member.CurrentContract.startDate) && (GameManager.Instance._game.CurrentDate - _member.CurrentContract.startDate).Days < LuaManager.Instance.GetTransferUnlockTime())
            {
                _btnSell.interactable = false;
                _sellHint._content = "STRINGS.UI.STAFF_DETAIL.TRANSFERLOCKED";
            }
            else if (GameManager.Instance._game.IsInTransferDate(GameManager.Instance._game.CurrentDate.DayOfYear))
            {
                _btnSell.interactable = true;
                _sellHint._content = "";
            }
            else
            {
                _btnSell.interactable = false;
                _sellHint._content = "STRINGS.UI.STAFF_DETAIL.TRANSFERWINDOWCLOSED";
            }

            if (_member._contractStatus == ContractStatus.Listing)
            {
                _listingTips.SetActive(true);
                _btnSell.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.STAFF_DETAIL.CANCELLISTING");
                _btnSell.onClick.RemoveAllListeners();
                _btnSell.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickCancelSellPlayer);
            }
            else
            {
                _listingTips.SetActive(false);
                _btnSell.transform.GetChild(0).GetComponent<Text>().ShowText("STRINGS.UI.STAFF_DETAIL.SELLPLAYER");
                _btnSell.onClick.RemoveAllListeners();
                _btnSell.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickSellPlayer);
            }

            //合同细节
            _contractStartTime.text = GameConst.CurrentTimeFormat(_member.CurrentContract.startDate);
            _contractEndTime.text = GameConst.CurrentTimeFormat(_member.CurrentContract.EndDate);
            _contractSalary.text = Utility.GetMoneyWithSymbolNoFormat(_member.CurrentContract.salary);
            _contractSignfee.text = Utility.GetMoneyWithSymbolNoFormat(_member.CurrentContract.signOnFee);
            _contractTransferFee.text = Utility.GetMoneyWithSymbolNoFormat(_member.TransactionFee);
            _contractPenalty.text = Utility.GetMoneyWithSymbolNoFormat(_member.CurrentContract.penalty);
            _contractMatchBonus.text = Utility.GetMoneyWithSymbolNoFormat(_member.CurrentContract.matchBonus);
            _contractSeasonBonus.text = Utility.GetMoneyWithSymbolNoFormat(_member.CurrentContract.seasonBonus);
            //_contractLocational.text = Language.Instance.GetText("word." + _member.CurrentContract.lineUpType.ToString());
            //_contractLocationalDesc.text = string.Format(Language.Instance.GetText("emotion.requestappearancerate"), (_member.ExpectAppearanceRate * 100 + "%"));

            //bool contractMoreThan5m = (_member.CurrentContract.EndDate - GameManager.Instance._game.CurrentDate).Days > 150;

            //if (_member.GetTeam()._data.members.Count <= 5) //队伍选手不足5人时既不能出售也不能解雇
            //{
            //    _btnSell.interactable = false;
            //    _btnTerminate.interactable = false;
            //}
            //else if(contractMoreThan5m) //选手合同剩余超过5个月时 不能出售
            //{
            //    _btnSell.interactable = false;
            //    _btnTerminate.interactable = true;
            //}
            //else
            //{
            //    _btnSell.interactable = true;
            //    _btnTerminate.interactable = true;
            //}

            //_btnRenewal.interactable = !contractMoreThan5m; //不足5个月时才可续约
        }
    }
}
