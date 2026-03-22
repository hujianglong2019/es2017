using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class EMCommunication
{
    const int REQUESTVALIDITY = 30; //请求有效期
    const long MAXMONEY = 300000; //最大交易资金

    public enum CommunicationTradeState
    {
        Waiting,
        Agreed,
        Refused,
    }

    [Serializable]
    public class CommunicationTrade
    {
        public int _club;
        public int _time;
        public CommunicationTradeState _state;
        public List<TradeData> _AIData;
        public List<TradeData> _playerData;
        public bool _beRead;
    }

    [Serializable]
    public class TradeData
    {
        public CommunicationResourceType type;
        public long money;
        public float amount;
        public int hero;
        public int member;

        public bool AffordToPay()
        {
            switch(type)
            {
                case CommunicationResourceType.Money:
                    return money <= GameManager.Instance._game._finance.TotalMoney;
                case CommunicationResourceType.Credit:
                    return amount <= GameManager.Instance._game._finance.Credit;
                case CommunicationResourceType.CupPoint:
                    return amount <= GameManager.Instance._game._finance.CupPoints;
                case CommunicationResourceType.Exp:
                    if(GameManager.Instance._game.GetPlayerTeam()._data.members.Contains(member))
                    {
                        if (GameManager.Instance._game.GetTeamMember(member).experienceCurrent >= amount)
                            return true;
                    }
                    break;
                case CommunicationResourceType.Skill:
                    if (GameManager.Instance._game.GetPlayerTeam()._data.members.Contains(member))
                    {
                        if (GameManager.Instance._game.GetTeamMember(member).GetTargetHeroUnderstandExp(hero.ToString()) >= amount)
                            return true;
                    }
                    break;
            }
            return false;
        }

        public void GiveOut()
        {
            switch (type)
            {
                case CommunicationResourceType.Money:
                    GameManager.Instance._game._finance.Expense(GameManager.Instance._game.CurrentDate, "STRINGS.UI.COMMUNICATION.TRADE", -money, TransactionItem.ExpensesType.TradeCosts);
                    break;
                case CommunicationResourceType.Credit:
                    GameManager.Instance._game._finance.Credit -= (int)amount;
                    break;
                case CommunicationResourceType.CupPoint:
                    GameManager.Instance._game._finance.CupPoints -= (int)amount;
                    break;
                case CommunicationResourceType.Exp:
                    if (GameManager.Instance._game.GetPlayerTeam()._data.members.Contains(member))
                    {
                        GameManager.Instance._game.GetTeamMember(member).AddExperience(-amount);
                    }
                    break;
                case CommunicationResourceType.Skill:
                    if (GameManager.Instance._game.GetPlayerTeam()._data.members.Contains(member))
                    {
                        GameManager.Instance._game.GetTeamMember(member).ChangeTargetHeroUnderstandExp(hero.ToString(), -(int)amount);
                    }
                    break;
            }
        }

        public void GetIn()
        {
            switch (type)
            {
                case CommunicationResourceType.Money:
                    GameManager.Instance._game._finance.Income(GameManager.Instance._game.CurrentDate, "STRINGS.UI.COMMUNICATION.TRADE", money, TransactionItem.IncomeType.TradeIn);
                    break;
                case CommunicationResourceType.Credit:
                    GameManager.Instance._game._finance.Credit += (int)amount;
                    break;
                case CommunicationResourceType.CupPoint:
                    GameManager.Instance._game._finance.CupPoints += (int)amount;
                    break;
                case CommunicationResourceType.Exp:
                    if (GameManager.Instance._game.GetPlayerTeam()._data.members.Contains(member))
                    {
                        GameManager.Instance._game.GetTeamMember(member).AddExperience(amount);
                    }
                    break;
                case CommunicationResourceType.Skill:
                    if (GameManager.Instance._game.GetPlayerTeam()._data.members.Contains(member))
                    {
                        GameManager.Instance._game.GetTeamMember(member).ChangeTargetHeroUnderstandExp(hero.ToString(), (int)amount);
                    }
                    break;
            }
        }
    }

    public enum CommunicationTrainState
    {
        Waiting,
        Doing,
        Refused
    }

    [Serializable]
    public class CommunicationTrain
    {
        public int _club;
        public int _time;
        public CommunicationTrainState _state;
        public int _trainPosition;      //集训位置
        public EMCharacter _trainHero;  //集训英雄role
        public List<int> _members;
        public bool _beRead;
    }

    public List<CommunicationTrade> _trades;    //交易列表
    public List<CommunicationTrain> _trains;    //集训列表

    protected int _tradeWeek, _trainWeek;
    protected int _tradeDay, _trainDay;

    public EMCommunication()
    {
        _trades = new List<CommunicationTrade>();
        _trains = new List<CommunicationTrain>();
    }

    public void Test()
    {
        CommunicationTrade trade = GenerateTrade();
        if (null != trade)
        {
            _trades.Add(trade);

            //发送交易邮件
            GameManager.Instance._game._emailManager.SendCommunicationTrade(trade);
        }

        //生成集训
        CommunicationTrain train = GenerateTrain();
        if (null != train)
        {
            _trains.Add(train);

            //发送集训邮件
            GameManager.Instance._game._emailManager.SendCommunicationTrain(train);
        }
    }

    public void Continue()
    {
        DateTime date = GameManager.Instance._game.CurrentDate;

        for (int i = _trades.Count - 1; i >= 0; i--)
        {
            _trades[i]._time--;
            if (_trades[i]._time <= 0)
            {
                if (_trades[i]._state == CommunicationTradeState.Waiting)
                {
                    _trades[i]._state = CommunicationTradeState.Refused;
                    if(!_trades[i]._beRead)
                        UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().UpdateUnreadCount();
                }
                _trades.RemoveAt(i);
            }
        }
        for (int i = _trains.Count - 1; i >= 0; i--)
        {
            _trains[i]._time--;
            if (_trains[i]._time <= 0)
            {
                if (_trains[i]._state == CommunicationTrainState.Waiting)
                {
                    _trains[i]._state = CommunicationTrainState.Refused;
                    if(!_trains[i]._beRead)
                        UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().UpdateUnreadCount();
                }
                _trains.RemoveAt(i);
            }
        }

        //每周会随机发送一个交易请求和一个集训请求
        int week = Utility.GetWeekOrderOfDate(date, true);
        if (_tradeWeek != week)
        {
            _tradeWeek = week;
            _tradeDay = Utility.Random(GameManager.Instance._random, 1, 8);
        }
        if (_trainWeek != week)
        {
            _trainWeek = week;
            _trainDay = Utility.Random(GameManager.Instance._random, 1, 8);
        }

        int day = ((int)date.DayOfWeek) + 1;
        if (day == _tradeDay)
        {
            //生成交易
            CommunicationTrade data = GenerateTrade();
            if(null != data)
            {
                _trades.Add(data);

                //发送交易邮件
                GameManager.Instance._game._emailManager.SendCommunicationTrade(data);
            }
        }
        if (day == _trainDay)
        {
            //生成集训
            CommunicationTrain data = GenerateTrain();
            if(null != data)
            {
                _trains.Add(data);

                //发送集训邮件
                GameManager.Instance._game._emailManager.SendCommunicationTrain(data);
            }
        }
    }

    /// <summary>
    /// 生成交易
    /// </summary>
    /// <returns></returns>
    private CommunicationTrade GenerateTrade()
    {
        int club = GetRandomClub(true);
        if (club <= 0)
        {
            for (int i = 0; i < 10; i++)
            {
                club = GetRandomClub(true);
                if (club > 0)
                    break;
            }

            if(club <= 0)
                return null;
        }

        CommunicationTrade data = new CommunicationTrade();
        data._club = club;
        data._time = REQUESTVALIDITY;
        data._playerData = new List<TradeData>();
        data._AIData = new List<TradeData>();

        EMTeam playerTeam = GameManager.Instance._game.GetPlayerTeam();
        LuaManager.CfgCommunicationValue cfgValue = LuaManager.Instance.GetCfgCommunicationValue(playerTeam.GetCurrentLeague().Const.level);

        float weightHero = 50, weightPlayer = 50, weightMoney = 20;

        //根据财政状况分配权重
        int finaceTime = GameManager.Instance._game._finance.GetFinanceRemainingMonth();
        if (finaceTime <= 1)
        {
            weightMoney = 400;
        }
        else if (finaceTime <= 2)
        {
            weightMoney = 100;
        }

        float weightTotal = weightHero + weightPlayer + weightMoney;
        float weight = Utility.Random(GameManager.Instance._random, 0, weightTotal);

        #region 交易英雄理解
        if (weight < weightHero)
        {
            //玩家资金的10% 上限$100W 最小单位为1交易价值对应的资金
            long money = GameManager.Instance._game._finance.TotalMoney / 10 / cfgValue.money * cfgValue.money;
            if (money > MAXMONEY) money = MAXMONEY;
            if (money > 0)
                data._AIData.Add(new TradeData() { type = CommunicationResourceType.Money, money = money });

            //A=Random(-3,10),玩家的选手经验值从高到低排序，每人取一半经验（取整）直到不小于A或没人了
            int count = Utility.Random(GameManager.Instance._random, -3, 11);
            if (count > 0)
            {
                List<EMTeamMember> members = playerTeam.GetAllTeamMember();
                members.Sort((y, x) => (x.experienceCurrent.CompareTo(y.experienceCurrent)));
                for (int i = 0; i < members.Count; i++)
                {
                    if (members[i].experienceCurrent >= 2)
                    {
                        int exp = (int)members[i].experienceCurrent / 2;
                        if (exp < count)
                        {
                            count -= exp;
                            data._AIData.Add(new TradeData() { type = CommunicationResourceType.Exp, amount = exp, member = members[i]._data.id });
                        }
                        else
                        {
                            data._AIData.Add(new TradeData() { type = CommunicationResourceType.Exp, amount = count, member = members[i]._data.id });
                            break;
                        }
                    }
                }
            }

            //30%概率 要求信用币(0-5)
            if (Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.3f))
            {
                int credit = Utility.Random(GameManager.Instance._random, 0, 6);
                if (credit > 0)
                    data._AIData.Add(new TradeData() { type = CommunicationResourceType.Credit, amount = credit });
            }

            //30%概率 要求杯赛积分(0,min(玩家拥有，50*联赛等级))
            if (Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.3f))
            {
                int cupScore = Utility.Random(GameManager.Instance._random, 0, Mathf.Min(GameManager.Instance._game._finance.CupPoints, 50 * playerTeam.GetCurrentLeague().Const.level));
                if (cupScore > 0)
                    data._AIData.Add(new TradeData() { type = CommunicationResourceType.CupPoint, amount = cupScore });
            }

            float value = GetTradeDataValue(data._AIData, cfgValue);
            if (value > 0)
            {
                //将AI获得折算成理解数量.5个首发随机1-2个，每人非满理解、非传奇熟练度的最高的前3熟练度英雄随机1个，每人平分英雄理解
                int understandCount = (int)(value * cfgValue.hero);
                if (understandCount > 0)
                {
                    List<EMTeamMember> members = new List<EMTeamMember>();
                    for (int i = 0; i < Math.Min(5, playerTeam._data.members.Count); i++)
                    {
                        members.Add(GameManager.Instance._game.GetTeamMember(playerTeam._data.members[i]));
                    }
                    int memberAmount = Utility.Random(GameManager.Instance._random, 1, 3);

                    for (int i = members.Count - 1; i >= memberAmount; i--)
                    {
                        int index = Utility.Random(GameManager.Instance._random, 0, members.Count);
                        members.RemoveAt(index);
                    }

                    if (members.Count > 0)
                    {
                        //拿到可用理解
                        for (int i = 0; i < members.Count; i++)
                        {
                            List<int> avaliableHero = new List<int>();
                            foreach (var item in members[i].GetHeroListSortedByLevel())
                            {
                                if (item.level < 5 && item.exp <= 900)
                                {
                                    avaliableHero.Add(item.hero);
                                    if (avaliableHero.Count >= 3)
                                        break;
                                }
                            }

                            if (avaliableHero.Count > 0)
                            {
                                int heroAmount = understandCount / members.Count;
                                if (members.Count > 1 && i == 0)
                                {
                                    heroAmount += understandCount % members.Count;
                                }
                                data._playerData.Add(new TradeData() { type = CommunicationResourceType.Skill, member = members[i]._data.id, hero = avaliableHero[Utility.Random(GameManager.Instance._random, 0, avaliableHero.Count)], amount = heroAmount });
                            }
                        }
                    }
                }
            }
        }
        #endregion
        #region 交易选手经验
        else if (weight < weightHero + weightPlayer)
        {
            //玩家资金的10% 上限$100W 最小单位为1交易价值对应的资金
            long money = GameManager.Instance._game._finance.TotalMoney / 10 / cfgValue.money * cfgValue.money;
            if (money > MAXMONEY) money = MAXMONEY;
            if (money > 0)
                data._AIData.Add(new TradeData() { type = CommunicationResourceType.Money, money = money });

            //60%的概率，随机一个玩家战队里的首发选手，该选手熟练度前1的英雄的60点理解
            if (Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.6f))
            {
                List<EMTeamMember> members = new List<EMTeamMember>();
                for (int i = 0; i < Math.Min(5, playerTeam._data.members.Count); i++)
                {
                    members.Add(GameManager.Instance._game.GetTeamMember(playerTeam._data.members[i]));
                }
                if (members.Count > 0)
                {
                    EMTeamMember member = members[Utility.Random(GameManager.Instance._random, 0, members.Count)];
                    List<PlayerHeroData> heroData = member.GetHeroListSortedByLevel();
                    if (heroData.Count > 0)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            if (i < heroData.Count && heroData[i].exp >= 60)
                            {
                                data._AIData.Add(new TradeData() { type = CommunicationResourceType.Skill, member = member._data.id, hero = heroData[i].hero, amount = Math.Min(heroData[i].exp, 60) });
                                break;
                            }
                        }
                    }
                }
            }

            //30%概率 要求信用币(0-5)
            if (Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.3f))
            {
                int credit = Utility.Random(GameManager.Instance._random, 0, 6);
                if (credit > 0)
                    data._AIData.Add(new TradeData() { type = CommunicationResourceType.Credit, amount = credit });
            }

            //30%概率 要求杯赛积分(0,min(玩家拥有，50*联赛等级))
            if (Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.3f))
            {
                int cupScore = Utility.Random(GameManager.Instance._random, 0, Mathf.Min(GameManager.Instance._game._finance.CupPoints, 50 * playerTeam.GetCurrentLeague().Const.level));
                if (cupScore > 0)
                    data._AIData.Add(new TradeData() { type = CommunicationResourceType.CupPoint, amount = cupScore });
            }

            float value = GetTradeDataValue(data._AIData, cfgValue);
            if (value > 0)
            {
                //将AI获得折算成经验。战队里经验空着的选手从高到低排序，每人分满，直到分完经验或没人了
                int exp = (int)(value / cfgValue.exp);
                if (exp > 0)
                {
                    List<EMTeamMember> members = playerTeam.GetAllTeamMember();
                    members.Sort((x, y) => (x.experienceCurrent.CompareTo(y.experienceCurrent)));
                    for (int i = 0; i < members.Count; i++)
                    {
                        int avaliable = (int)(members[i]._data.experienceMax - members[i].experienceCurrent);
                        if (avaliable > 0)
                        {
                            if (avaliable < exp)
                            {
                                exp -= avaliable;
                                data._playerData.Add(new TradeData() { type = CommunicationResourceType.Exp, member = members[i]._data.id, amount = avaliable });
                            }
                            else
                            {
                                data._playerData.Add(new TradeData() { type = CommunicationResourceType.Exp, member = members[i]._data.id, amount = exp });
                                break;
                            }
                        }
                    }
                }
            }
        }
        #endregion
        #region 交易资金
        else
        {
            //A=Random(-3,10),玩家的选手经验值从高到低排序，每人取一半经验（取整）直到不小于A或没人了
            int count = Utility.Random(GameManager.Instance._random, -3, 11);
            if (count > 0)
            {
                List<EMTeamMember> members = playerTeam.GetAllTeamMember();
                members.Sort((y, x) => (x.experienceCurrent.CompareTo(y.experienceCurrent)));
                for (int i = 0; i < members.Count; i++)
                {
                    if (members[i].experienceCurrent >= 2)
                    {
                        int exp = (int)members[i].experienceCurrent / 2;
                        if (exp < count)
                        {
                            count -= exp;
                            data._AIData.Add(new TradeData() { type = CommunicationResourceType.Exp, amount = exp, member = members[i]._data.id });
                        }
                        else
                        {
                            data._AIData.Add(new TradeData() { type = CommunicationResourceType.Exp, amount = count, member = members[i]._data.id });
                            break;
                        }
                    }
                }
            }

            //60%的概率，随机一个玩家战队里的首发选手，该选手熟练度前1的英雄的60点理解
            if (Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.6f))
            {
                List<EMTeamMember> members = new List<EMTeamMember>();
                for (int i = 0; i < Math.Min(5, playerTeam._data.members.Count); i++)
                {
                    members.Add(GameManager.Instance._game.GetTeamMember(playerTeam._data.members[i]));
                }
                if (members.Count > 0)
                {
                    EMTeamMember member = members[Utility.Random(GameManager.Instance._random, 0, members.Count)];
                    List<PlayerHeroData> heroData = member.GetHeroListSortedByLevel();
                    if (heroData.Count > 0)
                    {
                        if (heroData[0].exp > 0)
                        {
                            data._AIData.Add(new TradeData() { type = CommunicationResourceType.Skill, member = member._data.id, hero = heroData[0].hero, amount = Math.Min(heroData[0].exp, 60) });
                        }
                    }
                }
            }

            //30%概率 要求杯赛积分(0,min(玩家拥有，50*联赛等级))
            if (Utility.RandomValid(GameManager.Instance._random, 0, 1f, 0.3f))
            {
                int cupScore = Utility.Random(GameManager.Instance._random, 0, Mathf.Min(GameManager.Instance._game._finance.CupPoints, 50 * playerTeam.GetCurrentLeague().Const.level));
                if (cupScore > 0)
                    data._AIData.Add(new TradeData() { type = CommunicationResourceType.CupPoint, amount = cupScore });
            }

            float value = GetTradeDataValue(data._AIData, cfgValue);
            if (value > 0)
            {
                //将AI获得折算成资金
                long money = (long)value * cfgValue.money; 
                if(money > 0)
                {
                    data._playerData.Add(new TradeData() { type = CommunicationResourceType.Money, money = money });
                }
            }
        }
        #endregion

        if (data._AIData.Count == 0 || data._playerData.Count == 0)
            return null;

        return data;
    }

    /// <summary>
    /// 生成集训
    /// </summary>
    /// <returns></returns>
    private CommunicationTrain GenerateTrain()
    {
        int club = GetRandomClub(false);
        if (club <= 0)
        {
            for (int i = 0; i < 10; i++)
            {
                club = GetRandomClub(false);
                if (club > 0)
                    break;
            }

            if (club <= 0)
                return null;
        }

        CommunicationTrain data = new CommunicationTrain();
        data._club = club;
        data._time = REQUESTVALIDITY;
        data._trainPosition = Utility.Random(GameManager.Instance._random, 0, 5);
        data._trainHero = (EMCharacter)Utility.Random(GameManager.Instance._random, 1, 7);

        return data;
    }

    /// <summary>
    /// 本联赛随机俱乐部id
    /// </summary>
    /// <param name="isTrade"></param>
    /// <returns></returns>
    private int GetRandomClub(bool isTrade)
    {
        try
        {
            List<EMClub> clubs = new List<EMClub>();

            int exclude = 0;
            if (isTrade)
            {
                if (_trades.Count > 0)
                    exclude = _trades[_trades.Count - 1]._club;
            }
            else
            {
                if (_trains.Count > 0)
                    exclude = _trains[_trains.Count - 1]._club;
            }

            EMTeam playerTeam = GameManager.Instance._game.GetPlayerTeam();
            foreach (var team in playerTeam.GetCurrentLeague().GetCurrentSeason()._teams)
            {
                if (team != playerTeam._data.id)
                {
                    EMClub club = GameManager.Instance._game.GetTeam(team).GetClub();
                    if (club._data.id != exclude)
                        clubs.Add(club);
                }
            }

            if (clubs.Count > 0)
            {
                return clubs[Utility.Random(GameManager.Instance._random, 0, clubs.Count)]._data.id;
            }
        }
        catch (Exception e)
        {
            Debug.LogError(e.Message);
        }

        return 0;
    }

    /// <summary>
    /// 计算交易列表总价值
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    private float GetTradeDataValue(List<TradeData> data, LuaManager.CfgCommunicationValue cfgValue)
    {
        float value = 0;

        foreach (var item in data)
        {
            switch (item.type)
            {
                case CommunicationResourceType.Money:
                    value += (float)(item.money / cfgValue.money);
                    break;
                case CommunicationResourceType.Credit:
                    value += item.amount / cfgValue.credit;
                    break;
                case CommunicationResourceType.CupPoint:
                    value += item.amount / cfgValue.cupScore;
                    break;
                case CommunicationResourceType.Exp:
                    value += item.amount * cfgValue.exp;
                    break;
                case CommunicationResourceType.Skill:
                    value += item.amount / cfgValue.hero;
                    break;
            }
        }

        return value;
    }
}
