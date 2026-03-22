using UnityEngine;
using System.Collections;
using XL.Game.Language;

public class UIStaffDetailCoach : MonoBehaviour
{
    public UIStaffHead _head;
    public UIStaffContract _contract;
    public UIStaffAbility _ability;
    public UIStaffCoachTraningPlan _trainingPlan;
    public UIStaffCoachTeamBuilding _teamBuilding;

    private EMStaff _staff;

    public void Show(EMStaff staff)
    {
        _staff = staff;

        _head.Show(staff);
        _contract.Show(staff);
        _ability.Show(staff);
        _trainingPlan.Show(staff);
        _teamBuilding.Show(staff);
    }

    public void OnSighBtnClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        if (!GameManager.Instance._game._staffManager.CanRecruitCoach)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.STAFF_DETAIL.COACHISFULL", UIDialogBtnStat.ok, null);
            return;
        }

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.StaffNegotiate, UIManager.CanvasType.normal, _staff._data.id, NegotatiationType.NewPlayer);
    }

    public void OnRenewalBtnClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.StaffNegotiate, UIManager.CanvasType.normal, _staff._data.id, NegotatiationType.RenewPlayer);
    }

    public void OnTerminateBtnClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        TransactionItem item = new TransactionItem();
        item.title = _staff._data.name + " " + Language.Instance.GetText("STRINGS.UI.STAFF_DETAIL.BREAKCLAUSE");
        item.cost = -_staff.CurrentContract.penalty;
        UIManager.Instance.Command(UIOperation.Show, UIModelName.FinanceExpense, UIManager.CanvasType.top, item, new UIFinanceExpense.UIFinanceExpenseCallBack(Terminate));
    }

    void Terminate(UIDialogBtnStat stat)
    {
        if (stat == UIDialogBtnStat.ok)
        {
            GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, "STRINGS.UI.STAFF_DETAIL.BREAKCLAUSE", -_staff.CurrentContract.penalty, TransactionItem.ExpensesType.Contract);
            _staff.Terminate();
            UIManager.Instance.RefreshActiveUI();
        }
    }

    public void ShowStaffEditPanel()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.UIStaffMemberEdit, UIManager.CanvasType.top, _staff._data.id);
    }
}
