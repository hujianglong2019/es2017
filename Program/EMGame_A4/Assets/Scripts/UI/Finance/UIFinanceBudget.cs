using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System;
using System.Collections;

public class UIFinanceBudget : UIBase
{
    protected UICenterSide _centerSide;
    protected EMFinance _finance;

    public UIClubFinanceAdjust _adjust;
    public Text _originalPayroll;
    public Text _spentPayroll;
    public Text _availablePayroll;

    public Text _originalTransfer;
    public Text _spentTransfer;
    public Text _availableTransfer;

    public Text _spentCirculatingFund;
    public Text _availableCirculatingFund;

    public Button _btnCancel;
    public Button _btnConfirm;

    protected long _lastBudgetSalary;
    protected long _lastBudgetTransfer;


    protected override void Awake()
    {
        base.Awake();

        _centerSide = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenterSide") as GameObject).GetComponent<UICenterSide>();
        _centerSide.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _centerSide.GetComponent<RectTransform>().SetAsFirstSibling();
        _centerSide.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _centerSide._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _centerSide._title.text = "word.budgets";

        _adjust.OnAdjust = OnAdjustBudget;
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnClickConfirm);

        _lastBudgetSalary = -1;
        _lastBudgetTransfer = -1;
    }

    void OnClickCancel()
    {
        if (_lastBudgetSalary != -1 && _lastBudgetTransfer != -1)
        {
            _finance.TotalBudgetSalary = _lastBudgetSalary;
            _finance.TotalBudgetTransfer = _lastBudgetTransfer;
            _lastBudgetSalary = -1;
            _lastBudgetTransfer = -1;
        }
    }

    void OnClickConfirm()
    {
        _lastBudgetSalary = _finance.TotalBudgetSalary;
        _lastBudgetTransfer = _finance.TotalBudgetTransfer;
        BtnClose();
    }

    void OnAdjustBudget()
    {
        _originalPayroll.text = ((int)_finance.TotalBudgetSalary).ToString("C0");
        _spentPayroll.text = ((int)_finance.UsedBudgetSalary).ToString("C0");
        _availablePayroll.text = ((int)_finance.AvailableBudgetSalary).ToString("C0");

        _originalTransfer.text = ((int)_finance.TotalBudgetTransfer).ToString("C0");
        _spentTransfer.text = ((int)_finance.UsedBudgetTransfer).ToString("C0");
        _availableTransfer.text = ((int)_finance.AvailableBudgetTransfer).ToString("C0");

        _spentCirculatingFund.text = ((int)_finance._spentCirculatingFund).ToString("C0");
        _availableCirculatingFund.text = ((int)_finance._circulatingFund).ToString("C0");

        _btnCancel.interactable = true;
        _btnConfirm.interactable = true;
    }

    void BtnClose()
    {
        OnClickCancel();

        UIManager.Instance.Command(UIOperation.Hide, UIModelName.FinanceBudget, UIManager.CanvasType.normal);
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _finance = GameManager.Instance._game._finance;
        OnClickCancel();
       
        _adjust.Show();
        OnAdjustBudget();
        _btnCancel.interactable = false;
        _btnConfirm.interactable = false;

        _lastBudgetSalary = _finance.TotalBudgetSalary;
        _lastBudgetTransfer = _finance.TotalBudgetTransfer;
    }
}
