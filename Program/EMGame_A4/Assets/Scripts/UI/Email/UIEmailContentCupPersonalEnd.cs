using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using System.Collections;
using XL.Game.Language;
using TMPro;

public class UIEmailContentCupPersonalEnd : UIEmailContentFinance
{
    public Text _cupPoints;

    private EmailData.CupPersonalEnd UseData;
    private int _points;

    public override void ShowContentCustom()
    {
        EMCup cup;
        if (_data.data is object[])
        {
            UseData = ((object[])_data.data)[0] as EmailData.CupPersonalEnd;
            cup = ((object[])_data.data)[1] as EMCup;
        }
        else
        {
            UseData = _data.data as EmailData.CupPersonalEnd;
            cup = EMCup.GetCup(UseData.CupID);
        }

        System.Random random = new System.Random(UseData.seed);

 
        LuaManager.CfgCup cfgCup = cup.Const;
        string TotleString = "";
        string thisRank = cup.GetMyCupRank().ToString();
        string lastRank = "";
        int myRank = int.MaxValue;
        int teamCount = LuaManager.Instance.GetCupTotalTeamCount(UseData.CupID);
        if (cup.PlayerHistory._recentRank != null)
            myRank = cup.PlayerHistory._recentRank._rank;
        else
            myRank = teamCount;

        if (myRank > teamCount)//假如上次rank没取到就取队伍数量。
            myRank = teamCount;
        lastRank = myRank.ToString();
        string cupName = Language.Instance.GetText(cfgCup.name);
        int index1 = Utility.Random(random, 0, LuaManager.Instance.GetEmailMediaContent(EmailType.CupSecretaryEnd, 1, cup).Count);
        string str1 = Language.Instance.GetText(LuaManager.Instance.GetEmailMediaContent(EmailType.CupSecretaryEnd, 1, cup)[index1]);
        str1 = string.Format(str1, cupName, thisRank, lastRank);
        TotleString += str1;
        if (cup.PlayerHistory._recentRank != null)
        {
            int index2 = Utility.Random(random, 0, LuaManager.Instance.GetEmailMediaContent(EmailType.CupSecretaryEnd, 2, cup).Count);
            string str2 = Language.Instance.GetText(LuaManager.Instance.GetEmailMediaContent(EmailType.CupSecretaryEnd, 2, cup)[index2]);
            str2 = string.Format(str2, cupName, thisRank, lastRank);
            TotleString += "\n" + str2;
        }
        int index3 = Utility.Random(random, 0, LuaManager.Instance.GetEmailMediaContent(EmailType.CupSecretaryEnd, 3, cup).Count);
        string str3 = Language.Instance.GetText(LuaManager.Instance.GetEmailMediaContent(EmailType.CupSecretaryEnd, 3, cup)[index3]);
        str3 = string.Format(str3, cupName, thisRank, lastRank);
        TotleString += "\n" + str3;
        _describe.ShowText(TotleString);


        _transactionItems = new List<TransactionItem>();

        if (UseData.CupPrize != 0)
        {
            TransactionItem aItem = new TransactionItem();
            aItem.cost = UseData.CupPrize;

            string s = Language.Instance.GetText("STRINGS.UI.EMAIL.CUPEND.CUPPRIZE");
            s = string.Format(s, Language.Instance.GetText(cfgCup.name));
            aItem.title = s;
            _transactionItems.Add(aItem);
        }

        if (UseData.SponsorPrize.Count > 0)
        {
            for (int i = 0; i < UseData.SponsorPrize.Count; i++)
            {
                TransactionItem sPrizeItem = new TransactionItem();
                sPrizeItem.cost = UseData.SponsorPrize[i];
                string s = Language.Instance.GetText("STRINGS.UI.EMAIL.CUPEND.CUPSPONSORFEE");
                LuaManager.CfgCupSponser sponsor = LuaManager.Instance._cupSponser[UseData.SponsorID[i]];
                s = string.Format(s, Language.Instance.GetText(sponsor.name));
                sPrizeItem.title = s;
                _transactionItems.Add(sPrizeItem);
            }
        }

        long sponsorBonusTotal = 0;
        foreach (var item in UseData.SponsorPrize)
        {
            sponsorBonusTotal += item;
        }

        TransactionItem totalItem = new TransactionItem();
        totalItem.cost = sponsorBonusTotal + UseData.CupPrize;
        totalItem.title = "STRINGS.UI.BUSINESS.TOTAL";
        _transactionItems.Add(totalItem);

        _transactionScrollView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), _transactionItems.Count);

        _points = LuaManager.Instance.GetCupScore(cfgCup.type, myRank);
        _cupPoints.text = _points.ToString();
    }

    public override void OnClickConfirm()
    {
        base.OnClickConfirm();
        GameManager.Instance._game._finance.Income(GameManager.Instance._game.CurrentDate, "STRINGS.UI.SPONSOR.SPONSOR", _transactionItems[_transactionItems.Count - 1].cost, TransactionItem.IncomeType.Sponsoring);
        GameManager.Instance._game._finance.CupPoints += _points;
    }
 
}
