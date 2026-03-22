using UnityEngine;
using System;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;
using System.Collections.Generic;

public class UIEmailContentMonthFinance : UIEmailContentFinance
{
    public override void ShowContentCustom()
    {
        _transactionItems = _data.data as List<TransactionItem>;
        _transactionScrollView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), _transactionItems.Count);

        _describe.text = Language.Instance.GetText(_data.content);
        _baseContent._sender.Show(_data.GetTitle(), _data.sender);
    }

    public override void OnClickConfirm()
    {
        base.OnClickConfirm();
        GameManager.Instance._game._finance.Expense(_data.time, "STRINGS.UI.EMAIL.FINANCE.PLAYERWAGES", _transactionItems[_transactionItems.Count-1].cost , TransactionItem.ExpensesType.PlayerWages);
    }
}