using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using XL.Game.Language;

public class UITransferObserverSeekObserver : MonoBehaviour
{
    public UIScrollView2 _scroll;
    public Button _btnConfirm;

    private EMStaffType _staffType;

    private bool _init;
    private List<LuaManager.CfgStaffRecruit> _recruitList;

    void Init()
    {
        if (!_init)
        {
            _scroll.Init(new UIScrollView2.ItemUpdateDeleget(OnScrollUpdate));
            _init = true;
        }
    }

    void Update()
    {
        _btnConfirm.interactable = _scroll.SelectedIndex >= 0;
    }

    public void Show(EMStaffType staffType)
    {
        Init();

        _staffType = staffType;

        _recruitList = LuaManager.Instance.GetStaffRecruitList(GameManager.Instance._game.GetPlayerTeam()._data.game, _staffType);
        _scroll.Reload(_recruitList.Count);

        gameObject.SetActive(true);
    }

    bool OnScrollUpdate(bool init, int index, GameObject item)
    {
        if (init)
        {
            return false;
        }

        if (index >= _recruitList.Count)
            return false;

        item.GetComponent<UITransferObserverSeekItem>().Show(_recruitList[index], index);

        return true;
    }

    public void Recruit()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        if (_scroll.SelectedIndex < 0)
            return;

        TransactionItem item = new TransactionItem();
        item.title = Language.Instance.GetText("STRINGS.UI.STAFF.SEEK" + _staffType.ToString().ToUpper());
        item.cost = -_recruitList[_scroll.SelectedIndex].cost;
        UIManager.Instance.Command(UIOperation.Show, UIModelName.FinanceExpense, UIManager.CanvasType.top, item, new UIFinanceExpense.UIFinanceExpenseCallBack(RecruitFinanceCallback));
    }

    void RecruitFinanceCallback(UIDialogBtnStat stat)
    {
        if(stat == UIDialogBtnStat.ok)
        {
            GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, "STRINGS.UI.STAFF.SEEK" + _staffType.ToString().ToUpper(), -_recruitList[_scroll.SelectedIndex].cost, TransactionItem.ExpensesType.Contract);
            GameManager.Instance._game._staffManager.StartRecruit(_recruitList[_scroll.SelectedIndex]);
            UIManager.Instance.Command(UIOperation.HideStack, UIModelName.StaffRecruit, UIManager.CanvasType.normal);
            UIManager.Instance.RefreshActiveUI();
        }
    }
}
