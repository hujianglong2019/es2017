using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UIEmailContentItemBreakUP : UIEmailContentFinance
{
    protected EmailData.BreakUpData _myData;
 
    public override void ShowContentCustom()
    {
        _myData = _data.data as EmailData.BreakUpData;
        _transactionItems = _myData._transactionItems;
        _transactionScrollView.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnContractItem), _transactionItems.Count);

        long breakNum = LuaManager.Instance.GetBreakUpNum()[GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level - 1];
        _describe.text = string.Format(Language.Instance.GetText(_data.content), Utility.GetMoneyWithSymbol(breakNum, GameConst.CurrencyType()));

        if (!_myData._isBreakup)
        { 
            _describe.text = _describe.text + "\n" + Language.Instance.GetText("STRINGS.UI.EMAIL.FINANCE.BRKTIPS");
        }
    }

    public override void OnClickConfirm()
    {
        base.OnClickConfirm();

        if (_myData._isBreakup)
            UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,Language.Instance.GetText("STRINGS.UI.EMAIL.FINANCE.GAMEOVER"), Language.Instance.GetText("STRINGS.UI.EMAIL.FINANCE.BANKRUPT"), UIDialogBtnStat.ok, new UIDialog.UIDialogCallBack(BackMainMenuCallback));
    }

    void BackMainMenuCallback(UIDialogBtnStat stat)
    {
        UIManager.Instance.ClearAllUI();
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Login, UIManager.CanvasType.normal);
    }
}
