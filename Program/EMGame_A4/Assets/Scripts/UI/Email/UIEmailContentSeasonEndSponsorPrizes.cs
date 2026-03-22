using UnityEngine;
using System.Collections;
using System;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentSeasonEndSponsorPrizes : UIEmailContentFinance
{
    protected EmailData.SeasonEndTeamData _myData;

    public override void ShowContentCustom()
    {
        _myData = _data.data as EmailData.SeasonEndTeamData;

        _transactionItems = new List<TransactionItem>();
        TransactionItem aItem = new TransactionItem();
        LuaManager.CfgSponsorContract contract = LuaManager.Instance.GetSponsorContract(_myData._sponsorContractLevel, _myData._sponsorContractID);
        LuaManager.CfgSponsor sponsor = LuaManager.Instance.GetSponsor(contract.sponsorId);
        aItem.title= string.Format(Language.Instance.GetText("STRINGS.UI.EMAIL.SPONSOR.SPONSORBONUSES_0S"), Language.Instance.GetText(sponsor.name));
        aItem.cost = contract.promotionBonus;
        _transactionItems.Add(aItem);

        _describe.text = Language.Instance.GetText("STRINGS.UI.EMAIL.SPONSOR.LEAGUESPROMOTEDBONUS");
        _transactionScrollView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), _transactionItems.Count);
         
        string senderName = Language.Instance.GetText("STRINGS.UI.EMAIL.FINANCE.SPONSORNAME");
        senderName = string.Format(senderName, Language.Instance.GetText(sponsor.name));
        _baseContent._sender.Show(_data.GetTitle(), senderName, ResourceManager.FindSprite("UI/UISponsorLogo/SponsorLogo", sponsor.icon));
    }

    public override void OnClickConfirm()
    {
        base.OnClickConfirm();
        GameManager.Instance._game._finance.Income(_data.time, "STRINGS.UI.SPONSOR.SPONSOR", _transactionItems[_transactionItems.Count-1].cost, TransactionItem.IncomeType.Sponsoring);
    }
}
