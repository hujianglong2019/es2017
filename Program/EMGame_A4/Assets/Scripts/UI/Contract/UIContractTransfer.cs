using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIContractTransfer : UIBase
{
    protected UICenter _center;
    protected EMTeamMember _member;

    public UITeamMemberItemBaseinfo _memberInfo;
    public UIClubIcon _club;
    public UITextEffect _talkMessage;
    public Image _attitudeIcon;

    public List<UIContractPlayerItem> _requires;

    public Text _contractStartTime, _contractEndTime, _contractSalary, _contractSignfee, _contractTransferFee, _contractPenalty, _contractMatchBonus, _contractSeasonBonus;

    public Text _cupCost;
    public Text _moneyCost;
    public TextMeshProUGUI _cupCostTip;
    public TextMeshProUGUI _moneyCostTip;
    public TextMeshProUGUI _moneyMediaImpressionTip;

    private bool _init;
    public Button _btnOffer;
    public Button _btnCancel;

    private float _cost;
    private int _cupPointsCost;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.TRANSFER.COMMON.NEGOTIATION_TRANSFER");
        _center.ShowTime(false);

        _btnOffer.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickOffer);
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickCancel);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        if (argument.Length > 0 && argument[0] is EMTeamMember)
        {
            _member = argument[0] as EMTeamMember;
        }
        
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _member._data.id);

        NegotiateContractResponseType response = NegotiateContractResponseType.ClubInterested;

        //合同细节
        _contractStartTime.text = GameConst.CurrentTimeFormat(_member.CurrentContract.startDate);
        _contractEndTime.text = GameConst.CurrentTimeFormat(_member.CurrentContract.EndDate);
        _contractSalary.text = Utility.GetMoneyWithSymbolNoFormat(_member.CurrentContract.salary);
        _contractSignfee.text = Utility.GetMoneyWithSymbolNoFormat(_member.CurrentContract.signOnFee);
        _contractTransferFee.text = Utility.GetMoneyWithSymbolNoFormat(_member.TransactionFee);
        _contractPenalty.text = Utility.GetMoneyWithSymbolNoFormat(_member.CurrentContract.penalty);
        _contractMatchBonus.text = Utility.GetMoneyWithSymbolNoFormat(_member.CurrentContract.matchBonus);
        _contractSeasonBonus.text = Utility.GetMoneyWithSymbolNoFormat(_member.CurrentContract.seasonBonus);

        _btnOffer.interactable = true;

        List<int> requires = new List<int>() { GameManager.Instance._game.GetTeam(_member._data.teamId).GetCurrentLeague().Const.level + 9999 };

        //战队要求
        for (int i = 0; i < requires.Count; i++)
        {
            if (i >= _requires.Count)
            {
                UIContractPlayerItem item = Instantiate(_requires[0]);
                item.transform.SetParent(_requires[0].transform.parent);
                item.transform.localScale = Vector3.one;
                item.transform.localPosition = Vector3.zero;
                _requires.Add(item);
            }

            Utility.SetActive(_requires[i].gameObject, true);
            LuaManager.CfgTeamMemberClaim claim = LuaManager.Instance.GetTeamMemberClaim(Mathf.Clamp(requires[i], 10001, 10003));
            bool achive = EMTeamMember.IsClaimAchieve(_member, GameManager.Instance._game.GetPlayerTeam(), claim);
            _requires[i].Show(claim.GetDesc(GameManager.Instance._game.gameType, _member._data.nation), achive);
            if (!achive)
            {
                if (response == NegotiateContractResponseType.ClubInterested)
                    response = NegotiateContractResponseType.ClubNotClaim;
                _btnOffer.interactable = false;
            }
        }
        for (int i = requires.Count; i < _requires.Count; i++)
        {
            Utility.SetActive(_requires[i].gameObject, false);
        }

        //挂牌系数
        float coef = 1;
        if (_member.ContractStatus == ContractStatus.Listing)
        {
            float[] param = LuaManager.Instance.GetAIListingPrice();
            coef = Utility.Random(new System.Random(_member._data.id), param[0], param[1]);
        }

        //资金出价 = 选手身价 * B , B = 0.2
        _cost = _member.PlayerValue * 0.2f * coef;

        //转会费
        float add =LuaManager.Instance.GetImpressionLevelByValue(GameManager.Instance._game._mediaPublicityManager.GetImpression(EMMediaAudience.Club)).transferAdd;
        float addMoney = _cost * (add-1f);
        _cost += addMoney;
        _moneyCost.text = Utility.GetMoneyWithSymbol((long)_cost, GameConst.CurrencyType(), false);
        _moneyCost.text += "(" + Utility.GetMoneyWithoutSymbol((long)addMoney) + ")";

        if (_moneyCost.GetComponent<UIHintCustom>() == null)
        {
            _moneyCost.gameObject.AddComponent<UIHintCustom>();
        }

        if (addMoney != 0)
        {
            string hint = "(" + Utility.GetMoneyWithoutSymbol(Convert.ToInt64(addMoney)) + ")";
            _moneyCost.GetComponent<UIHintCustom>()._content = Language.Instance.GetText("STRINGS.UI.BUSINESS.INFLUENCE_CLUB") + hint;
        }
        else
        {
            _moneyCost.GetComponent<UIHintCustom>()._content = "";
        }

        if (_cost > 0 && GameManager.Instance._game._finance.CirculatingFund < _cost)
        {
            _moneyCostTip.gameObject.SetActive(true);
            //_moneyCostTip.ShowTextMesh("STRINGS.UI.TRANSFER.CONTRACT_TRANSFER.MONEY_NOTENOUGH");
            _btnOffer.interactable = false;
            if (response == NegotiateContractResponseType.ClubInterested)
                response = NegotiateContractResponseType.ClubMoneyShortage;
        }
        else
        {
            _moneyCostTip.gameObject.SetActive(false);
        }

        //杯赛积分
        _cupPointsCost = (int)(_member.GetTransferCupPoints() * coef);
        _cupCost.text = _cupPointsCost.ToString();
        if(GameManager.Instance._game._finance.CupPoints < _cupPointsCost)
        {
            _cupCostTip.gameObject.SetActive(true);
            //_cupCostTip.ShowTextMesh("STRINGS.UI.TRANSFER.CONTRACT_TRANSFER.CUP_POINTS_NOTENOUGH");
            _btnOffer.interactable = false;
            if (response == NegotiateContractResponseType.ClubInterested)
                response = NegotiateContractResponseType.CupPointsShortage;
        }
        else
        {
            _cupCostTip.gameObject.SetActive(false);
        }

        string[] strings = LuaManager.Instance.GetContractResponseAttitude(response);
        _attitudeIcon.sprite = ResourceManager.FindSprite("UI/common", strings[1]);
        _talkMessage._textStr = Language.Instance.GetText(strings[0]);
        _talkMessage.ShowTypingEffect();

        _club.ShowIcon(_member.GetClub());
        _memberInfo.Show(_member);

        if (GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember().Count >= EMClub.GetPlayerNumber()) //已满员,只可查看
        {
            _btnOffer.interactable = false;
            _btnOffer.GetComponentInChildren<Text>().ShowText("STRINGS.UI.CONTRACTPLAYER.TEAMISFULL");
        }
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.ContractTransfer, UIManager.CanvasType.normal);
    }

    void OnClickOffer()
    {
        GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, "STRINGS.UI.GAMEMAIN.DESC_SCOUTING", -(long)_cost, TransactionItem.ExpensesType.TransferExpenses);
        GameManager.Instance._game._finance.CupPoints -= _cupPointsCost;

        //AI自动补充
        EMTeamMember newMember = GameManager.Instance._game._regenManager.CreateTeamMember(_member);
        newMember.TransferToTeam(_member._data.teamId);

        _member.TransferWithContract(GameManager.Instance._game.GetPlayerTeam()._data.id, (int)_cost);

        UIManager.Instance.RefreshActiveUI();

        BtnClose();
    }

    void OnClickCancel()
    {
        BtnClose();
    }
}
