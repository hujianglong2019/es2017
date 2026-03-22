using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using XL.Game.Language;

public class UIStaffDetailObserver : MonoBehaviour
{
    public UIStaffHead _head;
    public UIStaffContract _contract;
    public UIStaffAbility _ability;
    public UIStaffObserverArea _area;
    public UIStaffObserverSeek _seek;
    public UIStaffObserverInvestigate _investigate;
    public GameObject _taskBtnGo;

    public Button _abilityBtn, _taskBtn;

    private EMStaff _staff;
	
    public void Show(EMStaff staff)
    {
        _staff = staff;

        _head.Show(staff);
        _contract.Show(staff);
        _ability.Show(staff);
        _area.Show(staff);
        _seek.Show(staff);
        _investigate.Show(staff);

        _taskBtnGo.SetActive(GameManager.Instance._game._staffManager.StaffIsRecruited(staff._data.id));
        if(!_taskBtnGo.activeSelf)
            SelectAbilityPanel(false);
    }

    public void OnSighBtnClick()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        if(!GameManager.Instance._game._staffManager.CanRecruitObserver)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "", "STRINGS.UI.STAFF_DETAIL.OBSERVERISFULL", UIDialogBtnStat.ok, null);
            return;
        }

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.StaffNegotiate, UIManager.CanvasType.normal, _staff._data.id, NegotatiationType.NewPlayer);
        // _staff.SignUp(GameManager.Instance._game.GetPlayerTeam()._data.id);//Delete Me Later !!!
        //  _staff.NewContract(2);//Delete Me Later !!!
        UIManager.Instance.RefreshActiveUI();
    }

    public void OnRenewalBtnClick()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.StaffNegotiate, UIManager.CanvasType.normal, _staff._data.id, NegotatiationType.RenewPlayer);
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.RefreshActiveUI();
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

    public void SelectAbilityPanel(bool audio)
    {
        if (audio)
            AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        _abilityBtn.interactable = false;
        _taskBtn.interactable = true;

        _contract.gameObject.SetActive(true);
        _ability.gameObject.SetActive(true);
        _area.gameObject.SetActive(true);
        _seek.gameObject.SetActive(false);
        _investigate.gameObject.SetActive(false);
    }

    public void SelectTaskPanel(bool audio)
    {
        if (audio)
            AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);

        _abilityBtn.interactable = true;
        _taskBtn.interactable = false;

        _contract.gameObject.SetActive(false);
        _ability.gameObject.SetActive(false);
        _area.gameObject.SetActive(false);
        _seek.gameObject.SetActive(true);
        _investigate.gameObject.SetActive(true);
    }

    public void ShowStaffEditPanel()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Show, UIModelName.UIStaffMemberEdit, UIManager.CanvasType.top, _staff._data.id);
    }
}
