using UnityEngine;
using UnityEngine.UI;
using System;
using XL.Game.Language;
using System.Collections.Generic;
using TMPro;

public enum FinanceStatus
{
    Good,
    Normal,
    Bad,
};

public class UICurrentFinance : MonoBehaviour {

    public Text _statusText;
    public Text _moneyValue;
    public Text _totalCostValueText;
    public Text _monthlyCostDetailText;
    public Text _monthlyCostText;

    public UIScrollViewLayoutGroup _costItem;
    public long _totalCost;
    public float _remainingMonths;

    private EMFinance _finance;
    private bool _init;

    private List<object> _costItemList;
    private List<EMTeamMember> _teamMembers;
    private Dictionary<int, int> _roomLevel;

    void Init()
    {
        if (!_init)
        {
            UpdateCost();
            _init = true;
        }
    }

    bool OnCostItem(int index, GameObject item)
    {
        if (_init)
        {
            return false;
        }

        if (index >= _costItemList.Count)
            return false;
        if (_costItemList[index].GetType() == typeof(EMTeamMember))
        {
            item.GetComponent<UIFinanceCostItem>().Show((EMTeamMember) _costItemList[index]);
        }
        else if (_costItemList[index].GetType() == typeof(EMStaffCoach))
        {
            item.GetComponent<UIFinanceCostItem>().Show((EMStaffCoach) _costItemList[index]);
        }
        else if (_costItemList[index].GetType() == typeof(EMStaffObserver))
        {
            item.GetComponent<UIFinanceCostItem>().Show((EMStaffObserver )_costItemList[index]);
        } else if (_costItemList[index].GetType() == typeof(List<int>))
        {
            item.GetComponent<UIFinanceCostItem>().Show((List<int>) _costItemList[index]);
        }


        return true;
    }

    void UpdateCost()
    {
        _costItemList = new List<object>();
        _totalCost = 0L;

        // Init team members
        _teamMembers = GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember();

        foreach (EMTeamMember member in _teamMembers)
        {
            _costItemList.Add(member);
            _totalCost += member.CurrentContract.salary;
        }

        // Init staff
        Dictionary<int, EMStaff> allStaffs = GameManager.Instance._game._staff;
        List<int> observers = GameManager.Instance._game._staffManager.observers;
        List<int> coaches = GameManager.Instance._game._staffManager.coaches;

        // only add staff with contract
        foreach (int id in allStaffs.Keys)
        {
            if (observers.Contains(id) || coaches.Contains(id))
            {
                _costItemList.Add(allStaffs[id]);
                _totalCost += allStaffs[id]._data.salary;
            }
        }

        // init facilities
        _roomLevel = GameManager.Instance._game._roomLevel;
        foreach (int id in _roomLevel.Keys)
        {
            var list = new List<int>();
            list.Add(id);
            list.Add(_roomLevel[id]);
            _costItemList.Add(list);
        }

        _costItem.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnCostItem), _costItemList.Count);
        _finance = GameManager.Instance._game._finance;
        _remainingMonths = _finance.TotalMoney / _totalCost;

        if (_remainingMonths >= 12)
        {
            _finance._status = FinanceStatus.Good;
        }
        else if (_remainingMonths >= 6 && _remainingMonths < 12)
        {
            _finance._status = FinanceStatus.Normal;
        }
        else
        {
            _finance._status = FinanceStatus.Bad;
        }
    }

    public void Show()
    {
        Init();

        UpdateCost();

        _moneyValue.text = (Utility.GetMoneyWithSymbol(_finance.TotalMoney, GameConst.CurrencyType()));
        _totalCostValueText.text = ("-" + Utility.GetMoneyWithSymbol(_totalCost, GameConst.CurrencyType(), false));

        string remainingMonthsString = Mathf.FloorToInt(_remainingMonths).ToString();

        if (_finance._status == FinanceStatus.Good)
            _statusText.text = string.Format(Language.Instance.GetText("STRINGS.UI.FINANCE.ADVICEGOOD"), remainingMonthsString);
        else if (_finance._status == FinanceStatus.Normal)
            _statusText.text = string.Format(Language.Instance.GetText("STRINGS.UI.FINANCE.ADVICENORMAL"), remainingMonthsString);
        else
            _statusText.text = string.Format(Language.Instance.GetText("STRINGS.UI.FINANCE.ADVICEBAD"), remainingMonthsString);

        
    }
}
