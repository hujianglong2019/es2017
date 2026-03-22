using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using XL.Game.Language;
using TMPro;

public class UIEmailContentLeagueSponsorMoney : UIEmailContentFinance
{
    public override void ShowContentCustom()
    {
        //_describe.ShowText("email.leaguemoneydialog");

        int[] myData = new int[2];
        myData = _data.data as int[];

        LuaManager.CfgSponsorContract Contract = LuaManager.Instance.GetSponsorContract(myData[1], myData[0]);
        LuaManager.CfgSponsor sponsor = LuaManager.Instance.GetSponsor(Contract.sponsorId);

        string senderName = Language.Instance.GetText("STRINGS.UI.EMAIL.FINANCE.SPONSORNAME");
        senderName = string.Format(senderName, Language.Instance.GetText(sponsor.name));
        _baseContent._sender.Show(_data.GetTitle(), senderName, ResourceManager.FindSprite("UI/UISponsorLogo/SponsorLogo", sponsor.icon));

      

        string prizeName = Language.Instance.GetText("STRINGS.UI.EMAIL.FINANCE.LEAGUESPONSORMONEY");
        prizeName = string.Format(prizeName, Language.Instance.GetText(sponsor.name));
        float sponsorWeight = LuaManager.Instance.sponsorWeight[GameManager.Instance._game._sponsorManager._sponsorWeightIndex];

        _transactionItems = new List<TransactionItem>();
        TransactionItem aItem = new TransactionItem();
        aItem.title = prizeName;
        aItem.cost = Convert.ToInt64(Contract.money * sponsorWeight);
        _transactionItems.Add(aItem);

        _describe.text = Language.Instance.GetText(_data.content);
        _transactionScrollView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), _transactionItems.Count);
    }

    public override void OnClickConfirm()
    {
        base.OnClickConfirm();
        GameManager.Instance._game._finance.Income(GameManager.Instance._game.CurrentDate, "STRINGS.UI.SPONSOR.SPONSOR", _transactionItems[_transactionItems.Count-1].cost, TransactionItem.IncomeType.Sponsoring);
    }
}
