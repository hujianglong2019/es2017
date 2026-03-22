using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentMaintenanceFee : UIEmailContentFinance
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
        GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, "STRINGS.UI.FACILITY.FEEPERWEEK", _transactionItems[_transactionItems.Count-1].cost, TransactionItem.ExpensesType.BuildCosts);
    }
}
