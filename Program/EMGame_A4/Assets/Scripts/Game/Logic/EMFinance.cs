using UnityEngine;
using UnityEngine.Events;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;





[Serializable]
public class TransactionItem
{
    public enum IncomeType
    {
        Sponsoring,//赞助商
        EndorseProduct,//代言产品
        TransferIncome,//转会收入
        GameRevenue,//比赛收入
        TournamentBonus,//赛事奖金
        TradeIn,//外交收入
        OtherIn,
        Count
    }

    public enum ExpensesType
    {
        PlayerWages,//选手职员工资
        BuildCosts,//设施维护费,设施建设费
        TransferExpenses,//转会支出
        MediaCosts,//代言,媒体宣传支出
        TradeCosts,//外交支出
        Contract,//违约金支付
        OtherOut,
        Count
    }

    public IncomeType incomeTpye;
    public ExpensesType expensesType;
    public DateTime date;
    public string title;
    public long cost;
    public int seasonId;
}

[Serializable]
public class SeasonFinance
{
    public int ThisSeasonId;
    public int SeasonIndex;
    public long OriginalCapital;
}

[Serializable]
public class EMFinance
{
    public Dictionary<TransactionItem.IncomeType,List<TransactionItem>> _allTransactionIncome = new Dictionary<TransactionItem.IncomeType, List<TransactionItem>>();
    public Dictionary<TransactionItem.ExpensesType, List<TransactionItem>> _allTransactionExpense= new Dictionary<TransactionItem.ExpensesType, List<TransactionItem>>();

    [NonSerialized]
    public UnityAction<long> OnFinanceChange;

    [NonSerialized]
    public UnityAction<int> OnCreditChange;

    [NonSerialized]
    public UnityAction<int> OnCupPointsChange;

    [NonSerialized]
    public Action OnBudgetChanged;
    [NonSerialized]
    public Action OnBreakUp;

    public long _circulatingFund;
    public long _spentCirculatingFund;
    protected long _budgetSalary;
    protected long _budgetSalaryUsed;

    protected long _budgetTransfer;
    protected long _budgetTransferUsed;

    public FinanceStatus _status;

    //信用度
    private int _credit;
    public int Credit
    {
        get
        {
            return _credit;
        }

        set
        {
            _credit = value;
            if (_credit < 0)
                _credit = 0;
            if (OnCreditChange != null)
                OnCreditChange(_credit);
        }
    }

    //杯赛总积分，一种货币资源
    private int _cupPoints;
    public int CupPoints
    {
        get
        {
            return _cupPoints;
        }

        set
        {
            _cupPoints = value;
            if (_cupPoints < 0)
                _cupPoints = 0;
            if (OnCupPointsChange != null)
                OnCupPointsChange(_cupPoints);
        }
    }


    public EMFinance(int financeLevel)
    {
        _budgetSalary    =  0;
        _budgetTransfer  =  0;
        _circulatingFund =  LuaManager.Instance.GetInitialFinance(financeLevel);
        Credit = LuaManager.Instance.GetInitialFinanceCredit(financeLevel);

        for (int i = 0; i < (int)TransactionItem.IncomeType.Count; i++)
        {
            _allTransactionIncome.Add((TransactionItem.IncomeType)i, new List<TransactionItem>());
        }

        for (int i = 0; i < (int)TransactionItem.ExpensesType.Count; i++)
        {
            _allTransactionExpense.Add((TransactionItem.ExpensesType)i, new List<TransactionItem>());
        }
    }

    public long CirculatingFund
    {
        get
        {
            return _circulatingFund;
        }
    }

    public long TotalMoney
    {
        get
        {
            return _circulatingFund + _budgetSalary + _budgetTransfer;
        }
    }

    public long TotalBudgetSalary
    {
        get { return _budgetSalary; }

        set
        {
            long total = TotalMoney;

            _budgetSalary = value;
            _circulatingFund = total - _budgetSalary - _budgetTransfer;

            if (OnBudgetChanged != null)
                OnBudgetChanged();
        }
    }
    public long UsedBudgetSalary
    {
        get { return _budgetSalaryUsed; }

        set { _budgetSalaryUsed = value; }
    }
    public long AvailableBudgetSalary
    {
        get { return TotalBudgetSalary - UsedBudgetSalary; }
    }

    public long TotalBudgetTransfer
    {
        get { return _budgetTransfer; }

        set
        {
            long total = TotalMoney;

            _budgetTransfer = value;
            _circulatingFund = total - _budgetSalary - _budgetTransfer;

            if (OnBudgetChanged != null)
                OnBudgetChanged();
        }
    }
    public long UsedBudgetTransfer
    {
        get { return _budgetTransferUsed; }

        set { _budgetTransferUsed = value; }
    }
    public long AvailableBudgetTransfer
    {
        get { return TotalBudgetTransfer - UsedBudgetTransfer; }
    }

    //expense
    public bool Expense(DateTime date, string title, long money, TransactionItem.ExpensesType type)
    {
        RecordExpense(date, title, money, type);
        _circulatingFund += money;
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.reduceFinance, false, 0);

        if (OnFinanceChange!=null)
            OnFinanceChange(money);

        if (money > 0)
        {
            _spentCirculatingFund += Math.Abs(money);
        }

        if(_circulatingFund < 0 && _circulatingFund > LuaManager.Instance.GetBreakUpNum()[GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level - 1])
        {
            //TODO 破产逻辑
            if (OnBreakUp != null)
                OnBreakUp();
        }

        return true;
    }

    public bool Income(DateTime date, string title, long money, TransactionItem.IncomeType type)
    {
        RecordIncome(date, title, money, type);
        _circulatingFund += money;
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.addFinance, false, 0);

        if (OnFinanceChange != null)
            OnFinanceChange(money);

        if (money > 0)
        {
            _spentCirculatingFund += Math.Abs(money);
            GameManager.Instance._game._achivementManager.Income(money); //成就
            GameManager.Instance._achivementManager_Wegame.AddAchievement("achivement010", (uint)money);

        }

        if (_circulatingFund < 0 && _circulatingFund > LuaManager.Instance.GetBreakUpNum()[GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level - 1])
        {
            //TODO 破产逻辑
            if (OnBreakUp != null)
                OnBreakUp();
        }

        return true;
    }

    public void RecordExpense(DateTime date, string title, long money, TransactionItem.ExpensesType type)
    {
        TransactionItem item = new TransactionItem();
        item.cost = money;
        item.date = date;

        item.title = title;
        item.expensesType = type;
        item.seasonId = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().GetCurrentSeason().EMSeasonId;


        if (!_allTransactionExpense.ContainsKey(type))
            _allTransactionExpense.Add(type, new List<TransactionItem>());

        _allTransactionExpense[type].Insert(0, item);
    }

    public void RecordIncome(DateTime date, string title, long money, TransactionItem.IncomeType type)
    {
        TransactionItem item = new TransactionItem();
        item.cost = money;
        item.date = date;

        item.title = title;
        item.incomeTpye = type;
        item.seasonId = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().GetCurrentSeason().EMSeasonId;

        if (!_allTransactionIncome.ContainsKey(type))
            _allTransactionIncome.Add(type,new List<TransactionItem>());

        _allTransactionIncome[type].Insert(0, item);
    }

    /// <summary>
    /// 预估财政可持续时长（月）
    /// </summary>
    /// <returns></returns>
    public int GetFinanceRemainingMonth()
    {
        long totalCost = 0L;

        // Init team members
        foreach (EMTeamMember member in GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember())
        {
            totalCost += member.CurrentContract.salary;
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
                totalCost += allStaffs[id]._data.salary;
            }
        }

        // init facilities
        foreach (var room in GameManager.Instance._game._roomLevel)
        {
            if(room.Value > 0)
            {
                totalCost += LuaManager.Instance.GetFacilityRoomData(room.Key, room.Value).cost3;
            }
        }

        float month = TotalMoney / totalCost;
        return (int)month;
    }

    public EmailData.BreakUpData GetBreakData(bool value)
    {

        EmailData.BreakUpData myData = new EmailData.BreakUpData();
        long incomeTotle = 0;
        long lossTotle = 0;
        EMFinance _finance = GameManager.Instance._game._finance;
        int SeasonId = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().GetCurrentSeason().EMSeasonId;
        for (int i = 0; i < (int)TransactionItem.IncomeType.Count; i++)
        {
            List<TransactionItem> items = _finance._allTransactionIncome[(TransactionItem.IncomeType)i];

            foreach (var item in items)
            {
                if (item.seasonId == SeasonId)
                    incomeTotle += item.cost;
            }
        }

        for (int i = 0; i < (int)TransactionItem.ExpensesType.Count; i++)
        {
            List<TransactionItem> items = _finance._allTransactionExpense[(TransactionItem.ExpensesType)i];

            foreach (var item in items)
            {
                if (item.seasonId == SeasonId)
                {
                    lossTotle += item.cost;
                }

            }
        }

        myData._transactionItems = new List<TransactionItem>();
        

        long incomeLossType = incomeTotle + lossTotle;
        TransactionItem aItem = new TransactionItem();
        aItem.cost = incomeLossType;
        aItem.title = "word.incomelossmoney";
        myData._transactionItems.Add(aItem);

        foreach (var id in GameManager.Instance._game._recordSeasonID)
        {
            if (id.Key == SeasonId)
            {
                TransactionItem aItem1 = new TransactionItem();
                aItem1.cost = id.Value.OriginalCapital;
                aItem1.title = "word.seasonoriginalsalary";
                myData._transactionItems.Add(aItem1);
                TransactionItem aItem2 = new TransactionItem();
                aItem2.cost = id.Value.OriginalCapital + incomeLossType;
                aItem2.title = "word.currentcapital";
                myData._transactionItems.Add(aItem2);
                break;
            }
        }
        myData._isBreakup = value;
        return myData;
    }

    public void Continue()
    {
        //1.计算工资
        DateTime currentDate = GameManager.Instance._game.CurrentDate;
        if (currentDate.Day == currentDate.AddDays(1 - currentDate.Day).AddMonths(1).AddDays(-1).Day)
        {
           GameManager.Instance._game._emailManager.SendMonthReport();
        }
        if (_circulatingFund <= LuaManager.Instance.GetBreakUpNum()[GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level - 1])
        {
            GameManager.Instance._game._emailManager.SendGameOver();
            GameManager.Instance._game._achivementManager.UnlockAchievement("achivement004"); //破产成就
            GameManager.Instance._achivementManager_Wegame.MakeAchievement("achivement004"); //破产成就
        }
    }



}
