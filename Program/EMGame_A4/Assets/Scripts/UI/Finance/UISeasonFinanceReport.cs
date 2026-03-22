using UnityEngine;
using UnityEngine.UI;
using System;
using XL.Game.Language;
using System.Collections.Generic;
using TMPro;

public class UISeasonFinanceReport : MonoBehaviour
{
    protected EMFinance _finance;
    protected UICenter _center;
    private List<TransactionItem> IncomeFinance;
    private List<TransactionItem> PayFinance;

    public Dropdown _seasonDrop;
    public UIScrollView2 _incomeFinanceItems;
    public UIScrollView2 _payFinanceItems;

    public Text _originalSalary;
    public Text _incomeOrLoss;
    public Text _incomeOrLossNum;
    public Text _currentSalary;
    //public Text _incomeTotleNum;
    public Text _incomeTotleNum;
    public Text _lossTotleNum;
    public Text _incomeText;
    public Text _lossText;
    public Button _lastBTN;
    public Button _nextBTN;

    private int SeasonId;
    private int _pageNumber;
    private int _pageMax;
    private long incomeLossType = 0;

    private bool _init;

    void Init()
    {
        if (!_init)
        {
            _lastBTN.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, LastPage);
            _nextBTN.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, NextPage);

            _incomeFinanceItems.Init(new UIScrollView2.ItemUpdateDeleget(OnIncomeFianceItem));
            _payFinanceItems.Init(new UIScrollView2.ItemUpdateDeleget(OnPayFianceItem));
        }
    }

    bool OnIncomeFianceItem(bool init, int index, GameObject item)
    {
        if (init)
        {
            return false;
        }

        if (index >= (int)TransactionItem.IncomeType.Count)
            return false;


        string key = "STRINGS.UI.FINANCE.INCOMETYPE_" + ((TransactionItem.IncomeType)index).ToString().ToUpper();

        TransactionItem.IncomeType type = (TransactionItem.IncomeType)index;
        if (!_finance._allTransactionIncome.ContainsKey(type))
            _finance._allTransactionIncome.Add(type, new List<TransactionItem>());

        item.GetComponent<UIClubFinanceIncomeItem>().Show(key, _finance._allTransactionIncome[(TransactionItem.IncomeType)index],SeasonId);
        return true;
    }

    bool OnPayFianceItem(bool init, int index, GameObject item)
    {
        if (init)
        {
            return false;
        }

        if (index >= (int)TransactionItem.ExpensesType.Count)
            return false;

        string key = "STRINGS.UI.FINANCE.EXPENSESTYPE_" + ((TransactionItem.ExpensesType)index).ToString().ToUpper();

        TransactionItem.ExpensesType type = (TransactionItem.ExpensesType)index;
        if (!_finance._allTransactionExpense.ContainsKey(type))
            _finance._allTransactionExpense.Add(type, new List<TransactionItem>());

        item.GetComponent<UIClubFinanceIncomeItem>().Show(key, _finance._allTransactionExpense[(TransactionItem.ExpensesType)index],SeasonId);
        return true;
    }

    public void Open()
    {
        Init();

        Dropdown.OptionDataList dropData = new Dropdown.OptionDataList();
        dropData.options = new List<Dropdown.OptionData>();
        for (int i = 0; i < GameManager.Instance._game._recordSeasonID.Count; i++)
        {
            SeasonFinance f = null;
            foreach (var id in GameManager.Instance._game._recordSeasonID)
            {
                if (id.Value.SeasonIndex == i + 1)
                {
                    f = id.Value;
                }
            }

            if (f == null)
                continue;

            int seasonId = f.ThisSeasonId;
            EMCompetition cp = GameManager.Instance._game.GetCompetitionBySeasonID(seasonId);
            string cpName = Language.Instance.GetText(cp.Const.name);
            dropData.options.Add(new Dropdown.OptionData(Language.Instance.GetText("STRINGS.UI.FINANCE.SEASON")+(i+1).ToString()+" " + cpName));
        }
        _seasonDrop.ClearOptions();
        _seasonDrop.AddOptions(dropData.options);
        _seasonDrop.onValueChanged.AddListener(SeasonChange);
        _pageNumber = GameManager.Instance._game._recordSeasonID.Count-1;
        SeasonChange(GameManager.Instance._game._recordSeasonID.Count-1);
        _seasonDrop.GetComponent<Dropdown>().value = GameManager.Instance._game._recordSeasonID.Count - 1;

        //_originalSalary.transform.parent.GetComponent<Text>().text = Language.Instance.GetText("word.seasonoriginalsalary");
        //_currentSalary.transform.parent.GetComponent<Text>().text = Language.Instance.GetText("word.currentcapital");
        //_incomeOrLoss.text = Language.Instance.GetText("word.incomelossmoney");

    }

    void SeasonChange(int value)
    {
        foreach (var id in GameManager.Instance._game._recordSeasonID)
        {
            if (id.Value.SeasonIndex == value+1)
            {
                SeasonId = id.Key;
                _originalSalary.ShowText(Utility.GetMoneyWithSymbol(id.Value.OriginalCapital, GameConst.CurrencyType()));
                Show();
            }
        }
    }

    public void Show()
    {
        Init();

        long incomeTotle = 0;
        long lossTotle = 0;
        IncomeFinance = new List<TransactionItem>();
        PayFinance = new List<TransactionItem>();
        _finance = GameManager.Instance._game._finance;

        for(int i = 0;i < (int) TransactionItem.IncomeType.Count;i++)
        {
            if (!_finance._allTransactionIncome.ContainsKey((TransactionItem.IncomeType)i))
                _finance._allTransactionIncome.Add((TransactionItem.IncomeType)i, new List<TransactionItem>());

            List<TransactionItem> items = _finance._allTransactionIncome[(TransactionItem.IncomeType)i];

            foreach(var item in items)
            {
                if (item.seasonId == SeasonId)
                    incomeTotle += item.cost;
            }
        }

        for (int i = 0; i < (int)TransactionItem.ExpensesType.Count; i++)
        {
            if (!_finance._allTransactionExpense.ContainsKey((TransactionItem.ExpensesType)i))
                _finance._allTransactionExpense.Add((TransactionItem.ExpensesType)i, new List<TransactionItem>());

            List<TransactionItem> items = _finance._allTransactionExpense[(TransactionItem.ExpensesType)i];

            foreach (var item in items)
            {
                if (item.seasonId == SeasonId)
                {
                    lossTotle += item.cost;
                }
                    
            }
        }

        _incomeFinanceItems.Reload((int)TransactionItem.IncomeType.Count);
        _payFinanceItems.Reload((int)TransactionItem.ExpensesType.Count);

        incomeLossType = incomeTotle + lossTotle;

        
        if (incomeLossType > 0)
        {
            _incomeOrLossNum.color = new Color(166f/255f, 240f/255f,101f/255f);
        }
        else
        {
            _incomeOrLossNum.color = new Color(253f / 255f, 110f / 255f, 110f / 255f); ;
        }
        
        _incomeOrLossNum.ShowText(Utility.GetMoneyWithSymbol(incomeLossType, GameConst.CurrencyType()));
        foreach (var id in GameManager.Instance._game._recordSeasonID)
        {
            if (id.Key == SeasonId)
            {
                _currentSalary.ShowText(Utility.GetMoneyWithSymbol(id.Value.OriginalCapital + incomeLossType, GameConst.CurrencyType()));
            }
        }
        _incomeTotleNum.ShowText(Utility.GetMoneyWithSymbol(incomeTotle, GameConst.CurrencyType()));
        _lossTotleNum.ShowText(Utility.GetMoneyWithSymbol(lossTotle, GameConst.CurrencyType()));
        ShowPage();
    }

    void LastPage()
    {
        if (_pageNumber > 0)
        {
            _pageNumber--;
            ShowPage();
            _seasonDrop.GetComponent<Dropdown>().value -= 1;
            Show();
        }

    }

    void NextPage()
    {
        if (_pageNumber < _pageMax)
        {
            _pageNumber++;
            ShowPage();
            _seasonDrop.GetComponent<Dropdown>().value += 1;
            Show();
        }
    }

    void ShowPage()
    {
        _pageMax = GameManager.Instance._game._recordSeasonID.Count-1;
        if (_pageNumber == 0)
        {
            _lastBTN.interactable = false;
        }
        else
        {
            _lastBTN.interactable = true;
        }

        if (_pageNumber < _pageMax)
        {
            _nextBTN.interactable = true;
        }
        else
        {
            _nextBTN.interactable = false;
        }
    }

    void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack, UIModelName.FinanceReport, UIManager.CanvasType.normal, "");
    }
}
