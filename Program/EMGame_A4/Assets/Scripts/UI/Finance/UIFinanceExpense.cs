using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIFinanceExpense : UIBase
{
    public Button _btnConfirm;
    public Button _btnCancel;

    public Text _singleTitle;
    public Text _singleCost;

    public Text[] _doubleTitle;
    public Text[] _doubleCost;

    public UIScrollView2 _multipleScroll;

    public GameObject _single, _double, _multiple;

    public Color _red;
    public Color _green;

    public Text _totalCost;
    public Text _circulatingfund;

    public delegate void UIFinanceExpenseCallBack(UIDialogBtnStat stat);
    protected UIFinanceExpenseCallBack _callback;

    List<TransactionItem> _transactionItems;

    protected override void Awake()
    {
        base.Awake();

        _btnConfirm.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnConfirm);
        _btnCancel.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnCancel);
        _multipleScroll.Init(new UIScrollView2.ItemUpdateDeleget(OnMultipleScrollItem));

        _single.SetActive(false);
        _double.SetActive(false);
        _multiple.SetActive(true);
    }

    bool OnMultipleScrollItem(bool init, int index, GameObject item)
    {
        if (init) return false;

        if (null == _transactionItems || index >= _transactionItems.Count) return false;

        item.name = index.ToString();
        item.transform.Find("name").GetComponent<Text>().text = Language.Instance.GetText(_transactionItems[index].title);
        Text cost = item.transform.Find("cost").GetComponent<Text>();
        cost.text = Utility.GetMoneyWithSymbol(_transactionItems[index].cost, GameConst.CurrencyType());
        cost.color = _transactionItems[index].cost > 0 ? _green : _red;

        return true;
    }

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        List<TransactionItem> acts = new List<TransactionItem>();

        if (argument[0] is TransactionItem)
        {
            acts.Add(argument[0] as TransactionItem);
        }
        else
        {
            acts.AddRange(argument[0] as List<TransactionItem>);
        }

        UIFinanceExpenseCallBack callback = null;
        if (argument[1] != null && argument[1] is UIFinanceExpenseCallBack)
        {
            callback = argument[1] as UIFinanceExpenseCallBack;
        }
        Show(acts, callback);
    }


    public void Show(List<TransactionItem> acts, UIFinanceExpenseCallBack callback)
    {
        _transactionItems = acts;
        _callback = callback;

        long totalCost = 0;
        if(acts.Count <= 0)
        {
            Utility.LogError("Expense Params is Null!");
            return;
        }
        else
        { 
            for (int i = 0; i < acts.Count; i++)
            {
                totalCost += acts[i].cost;
            }
            _multipleScroll.Reload(acts.Count);

        }

        _totalCost.text = Utility.GetMoneyWithSymbol(totalCost, GameConst.CurrencyType());
        _totalCost.color = totalCost > 0 ? _green : _red;

        _circulatingfund.text = Utility.GetMoneyWithSymbol(GameManager.Instance._game._finance.CirculatingFund, GameConst.CurrencyType(), false);

        if (totalCost >= 0 || (totalCost < 0 && -totalCost <= GameManager.Instance._game._finance.CirculatingFund))
        {
            _btnConfirm.interactable = true;
        }
        else
        {
            _btnConfirm.interactable = false;
        }
    }

    void OnConfirm()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, UIManager.CanvasType.top);

        if (_callback != null)
            _callback(UIDialogBtnStat.ok);
    }

    void OnCancel()
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        UIManager.Instance.Command(UIOperation.Hide, this._modleName, UIManager.CanvasType.top);

        if (_callback != null)
            _callback(UIDialogBtnStat.cancel);
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);
    }
}
