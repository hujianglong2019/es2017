using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using XL.Game.Language;

public class UIEmailContentPlayerSale : UIEmailContentHistoryTransfers
{

    public override void ShowContent(UIEmailContent baseContent, EmailData data)
    {
        base.ShowContent(baseContent, data);

        string names = "";
        for(int i=0;i< _Historytransfer.Count;i++)
        {
            EMTeamMember m = GameManager.Instance._game.GetTeamMember(_Historytransfer[i].memberId);
            names += m._data.fullname;

            if (i < _Historytransfer.Count - 1)
                names += " ,";
        }
        _descripetion.text = string.Format(Language.Instance.GetText(_data.content), names);
    }


    public override void OnClickConfirm()
    {
        long prize = 0;
        for (int i = 0; i < _Historytransfer.Count; i++)
        {
            prize += _Historytransfer[i].price;
        }
        base.OnClickConfirm();
        GameManager.Instance._game._finance.Income(GameManager.Instance._game.CurrentDate, "STRINGS.UI.CONTRACT.TRANSFERFEE", prize, TransactionItem.IncomeType.TransferIncome);
    }
}


