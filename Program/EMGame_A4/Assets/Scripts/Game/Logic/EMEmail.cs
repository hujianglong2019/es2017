using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using XL.Game.Language;
using LuaInterface;

public enum EmailCategory
{
    All,
    Competition,
    Team,
    Player,
    Sponsor,
    Transfer,
    Media,
    Endorsement,
    Finance,
    Facility
}

public enum EmailType
{
    OnlyText=0,//文本邮件
    Welcome=1,//欢迎邮件
    Event=2,//随机事件
    Finance = 3,

    FinanceMonthReport = 100,//每月财政报告
    FinanceMaintenanceFee = 101, //每月设施维护费
    FinanceBreakUP = 102,//破产

 
    ClubFacilityRomeLevelUp = 201,//俱乐部施建房间升级
    ClubPublicityResult = 202,//媒体宣传结果
    ClubEndorsementResult = 204,//产品代言结果

    PlayerMarket = 300,//近期选手市场观察
    HistoryTransfers = 301,//定期选手交易总览
    StaffRecruitResult = 302,//员工招聘结果
    MonthClubRemind = 303,//每月俱乐部提醒

    StaffEmail = 400,
    PlayerSale =401,
    PlayerRenewal = 402,//选手续约
    PlayerInjury = 403,//选手受伤
    PlayerTrainingResult = 404,//选手训练结果
    PlayerEmail = 405,//选手邮件
    PlayerResearch = 406, //选手技巧开发完成
    PlayerResearchFPS = 407, //选手技巧开发完成
    PlayerExtraPotential = 408,//选手潜力上限增加

    MatchPreAnalyze = 800,//赛前分析
    MatchResult = 801,//比赛结果
    
    LeagueSponsorGet = 900,//联赛赞助邮件
    LeagueRoundResult = 901,//本轮比赛结果
    LeagueSeasonResult = 902,//本赛季结果
    LeagueSeasonResultTeam = 903,//本赛季结果 战队
    LeagueSeasonEndSponsorPrize = 904,//本赛季结果 赞助奖金
    LeagueSeasonEndSponsor = 905,//本赛季结果 多赛季赞助费
    LeagueSeasonEndRetiredList = 906,//赛季结束后退役的选手

    CupOfficialEnd = 1000,//杯赛结束官方
    CupOfficialBegin = 1001,//杯赛开始官方
    CupSponsorRemind = 1002,//杯赛赞助
    CupSecretaryBegin = 1003,//杯赛结束官方 秘书提醒
    CupSecretaryEnd = 1004,//杯赛结束官方 秘书提醒
    CupRegister = 1005,//杯赛报名

    TeamBuildResult_Character =1100,//团建结果 性格
    TeamBuildResult_Mood = 1101,//团建结果 情绪
    TeamBuildResult_Morale = 1102,//团建结果 士气

    StaffPositionUnlock = 1200,//职员栏位解锁
    StaffRecruitStyleUnlock = 1201,//职员招募方式解锁

    QuickTrainingStart = 1300, //快速训练开始
    QuickTrainingEnd = 1301,//快速训练结束

    Tutorial_Skill = 1400, //新手引导-英雄技巧
    Tutorial_SearchPlayer = 1401, //新手引导-寻找选手

    Communication_Trade = 1500, //俱乐部外交-交易请求
    Communication_Train = 1501, //俱乐部外交-集训请求
}

[Serializable]
public class EmailData : EMData
{
    [Serializable]
    public class SponsorData
    {
        public int level;
        public int id;
        public float sponsorImpressionBonusAdd;//赞助商好感度
        public bool selected;
    }

    [Serializable]
    public class PublicityData
    {
        public int[] _mediaImpression;
        public int[] _addImpression;
        public int mediaId;
        public int mediaContentIndex;
        public DateTime startTime;
    }

    [Serializable]
    public class AttributeData
    {
        public int playerID;
        public float[] OriAttribute;
        public float[] LastMonthAdd;
        public float[] LastMonthReduce;
        public bool haveTrain;
        public int trainingPlanID;
    }

    [Serializable]
    public class GameResult
    {
        public EMMatch _match;
        public int _rank;
        public int _streakNum;
    }

    [Serializable]
    public class RoundResult
    {
        public int _seasonId;
        public int _round;
        public DateTime _dateTime;
        public int _strakaNum;
        public List<EMSeason.RankData> _rankData;
    }

    [Serializable]
    public class SeasonResult
    {
        public int _seasonId;
        public Dictionary<int,int> _promotionRank;
        public Dictionary<int,int> _relegationRank;
    }

    [Serializable]
    public class BreakUpData
    {
        public List<TransactionItem> _transactionItems;
        public bool _isBreakup;
    }

    [Serializable]
    public class SeasonEndTeamData
    {
        public int _seasonID;
        public int _rank;
        public bool _promotion;
        public bool _relegation;
        public int _totleGame;
        public int _winGame;
        public int[] _teamRank;
        public int _sponsorContractLevel;
        public int _sponsorContractID;
    }

    [Serializable]
    public class PreGameData
    {
        public int _seasonID;
        public int _nextTeamID;
        public bool _isPromotion;
        public bool _isRelegation;
    }

    [Serializable]
    public class CupPersonalEnd
    {
        public int CupID;
        public int seed;
        public long CupPrize;
        public List<int> SponsorID;
        public List<long> SponsorPrize;
    }

    [Serializable]
    public class ComprehensiveCharacter
    {
        public bool isSuccess;
        public float random;
        public EMStaffManager.TeamBuildingPlan plan;
    }

    [Serializable]
    public class ComprehensiveMood
    {
        public EMStaffManager.TeamBuildingPlan plan;
        public EMTeamMember.EventEmotion emotion;
        public int param;
        public bool _isSucced;
        public bool _isBig;
    }

    [Serializable]
    public class ComprehensiveMoral
    {
        public EMStaffManager.TeamBuildingPlan plan;
        public bool _isSucceed;
        public List<MoraleState> _before;
        public List<MoraleState> _after;
        public List<int> _decay;
    }

    [Serializable]
    public class MonthCupRemindData
    {
        [Serializable]
        public class MonthCupRemindRelationData
        {
            public int member1;
            public int member2;
            public float relationValue;

            public MonthCupRemindRelationData(int m1, int m2, float value)
            {
                member1 = m1;
                member2 = m2;
                relationValue = value;
            }
        }

        public List<int> _trainMembers;
        public List<MonthCupRemindRelationData> _relations;
        public List<int> _moraleMembers;
        public List<int> _observers;
    }

    [Serializable]
    public class StaffPositionUnlockData
    {
        public EMStaffType _type;
        public List<int> _param;
    }

    [Serializable]
    public class PlayerExtraPotential
    {
        public int cupID;
        public int memberID;
        public float addPotential;
        public float cost;
        public float morale;
        public bool seleted;
    }

    public DateTime time;
    public EmailCategory category;
    public EmailType tpye;
    public string title;
    public object[] titleValue;

    public string sender;
    public string content;

    public bool bRead;
    public bool bMustResponed;

    private bool bResponed;
    public bool Responed
    {
        get
        {
            return bResponed;
        }

        set
        {
            bResponed = value;
            if (bResponed)
                UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().OpenForEmailResponse();
        }
    }
    public object data;

    public EmailData()
    {
        title = "";
        sender = "Secretary";
        content = "";
    }

    public string GetTitle()
    {
        if (titleValue == null ||titleValue.Length <= 0)
            return Language.Instance.GetText(title);

        object[] param = new object[titleValue.Length];
        for (int i = 0; i < titleValue.Length; i++)
        {
            if(titleValue[i] is string)
            {
                param[i] = Language.Instance.GetText(titleValue[i].ToString());
            }
            else
            {
                param[i] = titleValue[i];
            }
        }
       return string.Format(Language.Instance.GetText(title), param);
    }
}

[Serializable]
public class EMEmail
{
    [NonSerialized]
    public static Action EmailChangeDelegte;

    public List<EmailData> _email = new List<EmailData>();

    #region Utily
    public List<EmailData> GetEmail(DateTime date)
    {
        List<EmailData> emails = new List<EmailData>();
        for (int i = 0; i < _email.Count; i++)
        {
            if (_email[i].time.Year == date.Year && _email[i].time.DayOfYear == date.DayOfYear)
            {
                emails.Add(_email[i]);
            }
        }
        return emails;
    }

    public void ClearNullEmail()
    {
        //删除Null邮件
        for (int i = _email.Count - 1; i >= 0; i--)
        {
            if (null == _email[i])
            {
                _email.RemoveAt(i);
            }
        }
    }

    public void SendEmail(EmailData email, bool only = false)
    {

        bool enalbe = GameManager.Instance._game.GameSetting.GetEmailEnable(email.tpye);
        if (!enalbe)
            return;

        ClearNullEmail();

        //删除统一类型邮件
        if (only)
        {
            for (int i = _email.Count - 1; i >= 0; i--)
            {
                if (_email[i].tpye == email.tpye && _email[i].category == email.category)
                {
                    _email.RemoveAt(i);
                }
            }
        }

        _email.Insert(0, email);

        //删除30天前的邮�?
        DateTime deleteDateTime = GameManager.Instance._game.CurrentDate.AddDays(-30);
        int id = deleteDateTime.Year * 1000 + deleteDateTime.DayOfYear;

        for (int i = _email.Count - 1; i > 0; i--)
        {
            if (_email[i].time.Year < deleteDateTime.Year)
            {
                _email.RemoveAt(i);
            }
            else if (_email[i].time.Year == deleteDateTime.Year && _email[i].time.DayOfYear < deleteDateTime.DayOfYear)
            {
                _email.RemoveAt(i);
            }
        }

        if (EmailChangeDelegte != null)
            EmailChangeDelegte();
    }

    public void ReadEmail(EmailData email)
    {
        email.bRead = true;

        if (EmailChangeDelegte != null)
            EmailChangeDelegte();
    }

    public void RemoveEmail(EmailData email)
    {
        _email.Remove(email);
    }

    public EmailData GetEmailByType(EmailType type)
    {
        foreach(var item in _email)
        {
            if (item.tpye == type)
                return item;
        }
        return null;
    }

    public int GetEmailUnreadCount()
    {
        ClearNullEmail();

        int unreadCount = 0;
        foreach (var e in this._email)
        {
            if (e.bRead == false)
            {
                unreadCount++;
            }
        }
        return unreadCount;
    }

    public int GetEmaiUnRespondCount()
    {
        ClearNullEmail();

        int unResponed = 0;
        foreach (var e in this._email)
        {
            if (e.bMustResponed && !e.Responed)
            {
                unResponed++;
            }
        }
        return unResponed;
    }
    #endregion

    #region Sent Email

    #region Welcome
    /// <summary>
    /// 欢迎邮件 并安排两场友谊赛
    /// </summary>
    /// <param name="newData"></param>
    public void SentWelcomeEmail(NewGameData newData)
    {
        EMTeam myTeam = GameManager.Instance._game.GetPlayerTeam();
        EMCompetition cp = myTeam.GetCurrentLeague();

        List<int> avaliableClubPool = new List<int>();
        foreach (var item in LuaManager.Instance.GetFriendlyMatchOpponentClubPool())
        {
            if (GameManager.Instance._game._club.ContainsKey(item))
            {
                EMClub c = GameManager.Instance._game.GetClub(item);
                foreach (var t in c._data.teams)
                {
                    if (cp.Const.teams.Contains(t))
                    {
                        if (!avaliableClubPool.Contains(t) && t != myTeam._data.id)
                        {
                            avaliableClubPool.Add(t);
                            continue;
                        }
                    }
                }
            }
        }

        if (avaliableClubPool.Count < 2)
        {
            //得到友谊赛对手，规则本联赛随机取两只队伍
            List<int> friendlyteamsid = cp.GetCurrentSeason()._teams;
            foreach (var teamId in friendlyteamsid)
            {
                if (teamId != myTeam._data.id && !avaliableClubPool.Contains(teamId))
                    avaliableClubPool.Add(teamId);
            }
        }

        int friendlyTeam1 = avaliableClubPool[UnityEngine.Random.Range(0, avaliableClubPool.Count - 1)];
        int friendlyTeam2 = friendlyTeam1;
        while(friendlyTeam2 == friendlyTeam1)
        {
            friendlyTeam2 = avaliableClubPool[UnityEngine.Random.Range(0, avaliableClubPool.Count - 1)];
        }

        EMMatch match = new EMMatch();
        match._seasonId = (int)myTeam._data.game;
        match._date = GameManager.Instance._game.CurrentDate.AddDays(3).AddHours(8);
        match._team1IdIndex = myTeam._data.id;
        match._team2IdIndex = friendlyTeam1;
        GameManager.Instance._game.AddFriendMatch(myTeam._data.game, match);

        EMMatch match2 = new EMMatch();
        match2._seasonId = (int)myTeam._data.game;
        match2._date = GameManager.Instance._game.CurrentDate.AddDays(7).AddHours(8);
        match2._team1IdIndex = myTeam._data.id;
        match2._team2IdIndex = friendlyTeam2;
        GameManager.Instance._game.AddFriendMatch(myTeam._data.game, match2);


        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.WELCOME.TITLE";
        em.sender = "CraftsmanGames";
        em.category = EmailCategory.All;
        em.tpye = EmailType.Welcome;
        em.content = "STRINGS.UI.EMAIL.WELCOME.CONTENT";
        SendEmail(em);
    }
    #endregion

    #region Facility
    /// <summary>
    /// 设施升级 建设完毕
    /// </summary>
    /// <param name="title"></param>
    /// <param name="idLevel"></param>
    public void SendFacilityBuildComplete(string title,List<int> idLevel)
    {
        EmailData em = new EmailData();
        em.bMustResponed = true;
        em.bRead = false;
        em.category = EmailCategory.Facility;
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = title;
        em.tpye = EmailType.ClubFacilityRomeLevelUp;
        em.content = "";
        em.data = idLevel;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 媒体宣传结果
    /// </summary>
    /// <param name="data"></param>
    public void SendPublicityEnd(EmailData.PublicityData data)
    {
        EmailData em = new EmailData();
        em.bMustResponed = true;
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.PUBLICITY.RESULTSHORT";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Media;
        em.tpye = EmailType.ClubPublicityResult;
        em.content = "STRINGS.UI.EMAIL.PUBLICITY.PUBLICITYRESULT";
        em.data = data;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 产品代言结果
    /// </summary>
    /// <param name="resultProduct"></param>
    public void SendPeripheralProductEnd(List<PeripheralProductData> resultProduct)
    {
        EmailData em = new EmailData();
        em.bMustResponed = true;
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.ENDORSEMENT.RESULT";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Endorsement;
        em.tpye = EmailType.ClubEndorsementResult;
        em.content = ""; //Language.Instance.GetText("email.productendorsement");
        em.data = resultProduct;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    #endregion

    #region CUP

    /// <summary>
    /// 杯赛的相关 赞助合同
    /// </summary>
    /// <param name="Sponsors"></param>
    public void SendSponsorContractCup(List<int> Sponsors)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.SPONSOR.SPONSORREMIND";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Sponsor;
        em.tpye = EmailType.CupSponsorRemind;
        em.bMustResponed = true;
        em.content = "STRINGS.UI.EMAIL.SPONSOR.HAVECUPSPONSORCHOOSE";
        em.data = Sponsors;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 杯赛注册
    /// </summary>
    /// <param name="cups"></param>
    public void SendCupSingup(List<EMCup> cups)
    {
        //Send Email
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        string s = "STRINGS.UI.EMAIL.CUPSIGNUP.SIGNUP";
        em.title = s;
        em.category = EmailCategory.Competition;
        em.tpye = EmailType.CupRegister;
        em.bMustResponed = true;
        em.content = "";
        em.data = cups;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }


    /// <summary>
    /// 大杯赛开始
    /// </summary>
    /// <param name="cup"></param>
    public void SendBigCupStart(EMCup cup)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.CUPSIGNUP.ISABOUTTOBEGIN";
        em.titleValue = new object[1];
        em.titleValue[0] = cup.Const.name;
        em.sender = "";
        em.category = EmailCategory.Competition;
        em.tpye = EmailType.CupOfficialBegin;
        em.bMustResponed = true;
        em.content = "";

        object[] data = new object[2];
        data[0] = DateTime.Now.Millisecond;
        data[1] = Utility.Clone(cup);
        em.data = data;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 大杯赛结束
    /// </summary>
    /// <param name="cup"></param>
    public void SendBigCupEnd(EMCup cup)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.CUPSIGNUP.CUPISEND";
        em.titleValue = new object[1];
        em.titleValue[0] = cup.Const.name;
        em.sender = "";
        em.category = EmailCategory.Competition;
        em.tpye = EmailType.CupOfficialEnd;
        em.bMustResponed = true;
        em.content = "";

        object[] data = new object[3];
        data[0] = DateTime.Now.Millisecond;
        data[1] = Utility.Clone(cup);
        data[2] = Utility.Clone(cup.GetCupFinalBestFive());
        em.data = data;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }


    /// <summary>
    /// 杯赛开始 战队
    /// </summary>
    /// <param name="cup"></param>
    public void SendSecretaryCupStart(EMCup cup)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.CUPSTARTSECRETARY.CUPISSTARTPERSONAL";
        em.titleValue = new object[1];
        em.titleValue[0] = cup.Const.name;
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Competition;
        em.tpye = EmailType.CupSecretaryBegin;
        em.bMustResponed = false;
        em.content = "";

        object[] data = new object[2];
        data[0] = DateTime.Now.Millisecond;
        data[1] = Utility.Clone(cup);
        em.data = data;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }


    /// <summary>
    /// 杯赛结束 战队
    /// </summary>
    /// <param name="cup"></param>
    public void SendCupPersonalEnd(EMCup cup)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.CUPEND.CUPISENDPERSONAL";
        em.titleValue = new object[1];
        em.titleValue[0] = cup.Const.name;
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Competition;
        em.tpye = EmailType.CupSecretaryEnd;
        em.bMustResponed = true;
        em.content = "";

        EmailData.CupPersonalEnd data = new EmailData.CupPersonalEnd();
        int rank = cup.GetMyCupRank();
        data.CupID = cup.cupID;
        data.CupPrize = EMSponsorManager.CalculatePirze(cup, cup.Const, rank);
        data.seed = (int)DateTime.Now.Millisecond;
        data.SponsorID = new List<int>();
        data.SponsorPrize = new List<long>();
        if (null != GameManager.Instance._game._sponsorManager._bonusCupSponsor)
        {
            foreach (var item in GameManager.Instance._game._sponsorManager._bonusCupSponsor)
            {
                data.SponsorID.Add(item.Key);
                data.SponsorPrize.Add(item.Value);
            }
        }

        object[] mData = new object[2];
        mData[0] = data;
        mData[1] = Utility.Clone(cup);
        em.data = mData;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    #endregion

    #region  Transfer

    /// <summary>
    /// 搜寻到的 自由选手列表
    /// </summary>
    /// <param name="members"></param>
    public void SendFindFreeMemberList(EMStaff staff, List<int> members)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.STAFF.OBSERVERSEEKFINISH";
        em.sender = "Staff" + staff._data.id;
        em.category = EmailCategory.Transfer;
        em.tpye = EmailType.PlayerMarket;
        em.bMustResponed = true;
        em.content = "STRINGS.UI.EMAIL.STAFF.OBSERVERSEEKFINISHCONTENT";
        em.data = members;

        GameManager.Instance._game._emailManager.SendEmail(em);
    }


    /// <summary>
    /// 选手考察结果
    /// </summary>
    /// <param name="members"></param>
    public void SendInvestigateResult(EMStaff staff, List<int> members)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.STAFF.INVESTIGATEFINISH";
        em.sender = "Staff" + staff._data.id;
        em.category = EmailCategory.Transfer;
        em.tpye = EmailType.PlayerMarket;
        em.bMustResponed = true;
        em.content = "STRINGS.UI.EMAIL.STAFF.INVESTIGATEFINISHCONTENT";
        em.data = members;

        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 转会期开始
    /// </summary>
    public void SendTransferWindowOpen()
    {
        EmailData em = new EmailData();
        em.bMustResponed = true;
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.TRANSFER.START";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Transfer;
        em.tpye = EmailType.OnlyText;
        em.content = "STRINGS.UI.EMAIL.TRANSFER.TRANSFERIFNEED";
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 最近可交易
    /// </summary>
    /// <param name="members"></param>
    public void SendRecentTransfers(List<int> members)
    {
        return;

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "email.playermarketview";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Transfer;
        em.tpye = EmailType.PlayerMarket;
        em.bMustResponed = false;
        em.content = "email.playermarketview{0:S}";
        em.data = members;

        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 最近的交易历史
    /// </summary>
    /// <param name="Historydata"></param>
    public void SendHistoryTransfers(List<TransferHistoryData> Historydata)
    {
        return;
            
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "email.historytransfers";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Transfer;
        em.tpye = EmailType.HistoryTransfers;
        em.bMustResponed = false;
        em.content = "email.historytransfers{0:S}{1:S}";
        em.data = Historydata;

        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 招聘员工邮件
    /// </summary>
    /// <param name="staffIDS"></param>
    public void SendStaffRecruitResult(List<int> staffIDS)
    {
        if (staffIDS == null)
        {
            staffIDS = new List<int>();
            int i = 0;
            foreach (var s in GameManager.Instance._game._staff)
            {
                staffIDS.Add(s.Key);
                i++;
                if (i > 10)
                    break;
            }
        }

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.STAFF.RECRUITOBSERVERRESULT";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Transfer;
        em.tpye = EmailType.StaffRecruitResult;
        em.bMustResponed = true;
        em.content = "STRINGS.UI.EMAIL.STAFF.RECRUITRESULTDESC";
        em.data = staffIDS;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 选手 交易成功
    /// </summary>
    public void SendPlayerSale(List<TransferHistoryData> TransferItem)
    {
        //发送卖出成功邮件
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.TRANSFER.LISTINGTRADE";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.content = "STRINGS.UI.EMAIL.TRANSFER.LISTINGTRADEDESC";
        em.category = EmailCategory.Transfer;
        em.tpye = EmailType.PlayerSale;
        em.bMustResponed = true;
        em.data = TransferItem;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 新员工加入
    /// </summary>
    /// <param name="staff"></param>
    public void SendStaffJoined(EMStaff staff)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;

        em.title = "STRINGS.UI.EMAIL.STAFF.NEWSTAFFJOINED";
        em.content = "STRINGS.UI.EMAIL.STAFF.NEWSTAFFJOINEDDESC";

        if (staff._data.type == EMStaffType.Coach)
        {
            em.title = "STRINGS.UI.EMAIL.STAFF.NEWCOACHJOINED";
            em.content = "STRINGS.UI.EMAIL.STAFF.NEWCOACHJOINEDDESC";
        }
          
        if (staff._data.type == EMStaffType.Observer)
        {
            em.title = "STRINGS.UI.EMAIL.STAFF.NEWOBSERVERJOINED";
            em.content = "STRINGS.UI.EMAIL.STAFF.NEWOBSERVERJOINEDDESC";
        }

        em.sender = "Staff" + staff._data.id;
        em.category = EmailCategory.Transfer;
        em.tpye = EmailType.StaffEmail;
 
        em.data = staff;
        em.bMustResponed = false;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 员工续约成功
    /// </summary>
    /// <param name="staff"></param>
    public void SendStaffRenewed(EMStaff staff)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;

        em.title = "STRINGS.UI.EMAIL.STAFF.STAFFRENEWED";
        em.content = "STRINGS.UI.EMAIL.STAFF.STAFFRENEWEDDESC";

        if (staff._data.type == EMStaffType.Coach)
        {
            em.title = "STRINGS.UI.EMAIL.STAFF.COACHRENEWED";
            em.content = "STRINGS.UI.EMAIL.STAFF.COACHRENEWEDDESC";
        }

        if (staff._data.type == EMStaffType.Observer)
        {
            em.title = "STRINGS.UI.EMAIL.STAFF.OBSERVERRENEWED";
            em.content = "STRINGS.UI.EMAIL.STAFF.OBSERVERRENEWEDDESC";
        }

        em.sender = "Staff" + staff._data.id;
        em.category = EmailCategory.Transfer;
        em.tpye = EmailType.StaffEmail;

        em.data = staff;
        em.bMustResponed = false;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 员工合同即将到期
    /// </summary>
    /// <param name="staff"></param>
    public void SendStaffContractEnd(EMStaff staff)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;

        em.title = "STRINGS.UI.EMAIL.STAFF.STAFFCONTRACTWILLEND";
        em.content = "STRINGS.UI.EMAIL.STAFF.STAFFCONTRACTWILLENDDESC";

        if (staff._data.type == EMStaffType.Coach)
        {
            em.title = "STRINGS.UI.EMAIL.STAFF.COACHCONTRACTWILLEND";
            em.content = "STRINGS.UI.EMAIL.STAFF.COACHCONTRACTWILLENDDESC";
        }

        if (staff._data.type == EMStaffType.Observer)
        {
            em.title = "STRINGS.UI.EMAIL.STAFF.OBSERVERCONTRACTWILLEND";
            em.content = "STRINGS.UI.EMAIL.STAFF.OBSERVERCONTRACTWILLENDDESC";
        }

        em.sender = "Staff" + staff._data.id;
        em.category = EmailCategory.Transfer;
        em.tpye = EmailType.StaffEmail;

        em.data = staff;
        em.bMustResponed = false;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 员工离职
    /// </summary>
    /// <param name="staff"></param>
    public void SendStaffLeft(EMStaff staff)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;

        em.title = "STRINGS.UI.EMAIL.STAFF.STAFFLEFT";
        em.content = "STRINGS.UI.EMAIL.STAFF.STAFFLEFTDESC";

        if (staff._data.type == EMStaffType.Coach)
        {
            em.title = "STRINGS.UI.EMAIL.STAFF.COACHLEFT";
            em.content = "STRINGS.UI.EMAIL.STAFF.COACHLEFTDESC";
        }

        if (staff._data.type == EMStaffType.Observer)
        {
            em.title = "STRINGS.UI.EMAIL.STAFF.OBSERVERLEFT";
            em.content = "STRINGS.UI.EMAIL.STAFF.OBSERVERLEFTDESC";
        }

        em.sender = "Staff" + staff._data.id;
        em.category = EmailCategory.Transfer;
        em.tpye = EmailType.StaffEmail;

        em.data = staff;
        em.bMustResponed = false;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 新选手加入
    /// </summary>
    /// <param name="member"></param>
    public void SendMemberJoined(EMTeamMember member)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.STAFF.NEWMEMBERJOINED";
        em.sender = "Member" + member._data.id;
        em.category = EmailCategory.Transfer;
        em.tpye = EmailType.PlayerEmail;
        em.bMustResponed = false;
        em.content = "STRINGS.UI.EMAIL.STAFF.NEWMEMBERJOINEDDESC";
        em.data = member;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    #endregion

    #region Contract

    /// <summary>
    /// 选手合约即将到期
    /// </summary>
    /// <param name="member"></param>
    public void SendContractEndRemind(List<int> memberIds)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.CONTRACT.CONTRACTREMIND";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Transfer;
        em.tpye = EmailType.PlayerRenewal;
        em.bMustResponed = true;
        em.content = "STRINGS.UI.EMAIL.CONTRACT.CONTRACTREMINDDESC";
        em.data = memberIds;

        SendEmail(em);
    }

    /// <summary>
    /// 选手合约到期，选手离队
    /// </summary>
    /// <param name="member"></param>
    public void SendContractOver(EMTeamMember member)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.CONTRACT.CONTRACTOVER";
        em.sender = "Member" + member._data.id;
        em.category = EmailCategory.Transfer;
        em.tpye = EmailType.PlayerEmail;
        em.bMustResponed = true;
        em.content = "STRINGS.UI.EMAIL.CONTRACT.CONTRACTOVERDESC";
        em.data = member;
        SendEmail(em);
    }

    /// <summary>
    /// 选手合约明天到期
    /// </summary>
    /// <param name="member"></param>
    public void SendContractTomorrowOver(List<int> memberIds)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.CONTRACT.CONTRACTTOMORROWOVER";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Player;
        em.tpye = EmailType.PlayerRenewal;
        em.bMustResponed = true;
        em.content = "STRINGS.UI.EMAIL.CONTRACT.CONTRACTTOMORROWOVERDESC";
        em.data = memberIds;
        SendEmail(em);
    }

    #endregion

    #region Finance
    /// <summary>
    /// 破产邮件
    /// </summary>
    public void SendBreakUP()
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.FINANCE.ALREADYBREAK";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Finance;
        em.tpye = EmailType.FinanceBreakUP;
        em.bMustResponed = true;
        em.content = "STRINGS.UI.EMAIL.FINANCE.UAREBREAKUP";
        em.data = GameManager.Instance._game._finance.GetBreakData(false);
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 游戏结束
    /// </summary>
    public void SendGameOver()
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.FINANCE.GAMEOVER";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Finance;
        em.tpye = EmailType.FinanceBreakUP;
        em.bMustResponed = true;
        em.content = "STRINGS.UI.EMAIL.FINANCE.BANKRUPT";
        em.data = GameManager.Instance._game._finance.GetBreakData(true);
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 工资月结
    /// </summary>
    public void SendMonthReport()
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.FINANCE.MONTHSALARY";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Finance;
        em.tpye = EmailType.FinanceMonthReport;
        em.bMustResponed = true;
        em.content = "STRINGS.UI.EMAIL.FINANCE.MONTHSALARYCONTENT";

        EMFinance _finance = GameManager.Instance._game._finance;
        List<TransactionItem> monthAction = new List<TransactionItem>();
        EMTeam myTeam = GameManager.Instance._game.GetPlayerTeam();
        for (int i = 0; i < myTeam._data.members.Count; i++)
        {
            EMTeamMember myMember = GameManager.Instance._game.GetTeamMember(myTeam._data.members[i]);
            TransactionItem item = new TransactionItem();
            item.title = myMember._data.nickName.ToString();
            item.cost = -myMember.GetSalary();
            monthAction.Add(item);

            //比赛奖金转移到赛后邮件中去了
            //TransactionItem itemBonus = new TransactionItem();
            //if (myMember.CurrentContract.bonusCount > 0 && myMember.CurrentContract.matchBonus > 0)
            //{
            //    itemBonus.title = myMember._data.nickName.ToString() + "(" + Language.Instance.GetText("word.winamatch") + "):";
            //    itemBonus.cost = -myMember.CurrentContract.matchBonus * myMember.CurrentContract.bonusCount;
            //    monthAction.Add(itemBonus);
            //    myMember.CurrentContract.bonusCount = 0;
            //}

            TransactionItem itemSeasonBonus = new TransactionItem();
            if (myMember.CurrentContract.getSeasonChampion == true && myMember.CurrentContract.seasonBonus > 0)
            {
                itemSeasonBonus.title = myMember._data.nickName.ToString() + "(" + Language.Instance.GetText("STRINGS.UI.EMAIL.FINANCE.SEASONCHAMPION") + "):";
                itemSeasonBonus.cost = -myMember.CurrentContract.seasonBonus;
                monthAction.Add(itemSeasonBonus);
                myMember.CurrentContract.getSeasonChampion = false;
            }
        }

        foreach (var c in GameManager.Instance._game._staffManager.coaches)
        {
            EMStaff coach = GameManager.Instance._game.GetStaff(c);
            if(null != coach && null != coach.CurrentContract)
            {
                TransactionItem item = new TransactionItem();
                item.title = coach._data.name;
                item.cost = -coach.CurrentContract.salary;
                monthAction.Add(item);
            }
        }

        foreach (var o in GameManager.Instance._game._staffManager.observers)
        {
            EMStaff observer = GameManager.Instance._game.GetStaff(o);
            if (null != observer && null != observer.CurrentContract)
            {
                TransactionItem item = new TransactionItem();
                item.title = observer._data.name;
                item.cost = -observer.CurrentContract.salary;
                monthAction.Add(item);
            }
        }


        TransactionItem totalItemSeasonBonus = new TransactionItem();

        totalItemSeasonBonus.title = "STRINGS.UI.BUSINESS.TOTAL";
        foreach(var a in monthAction)
        {
            totalItemSeasonBonus.cost += a.cost ;
        }
        monthAction.Add(totalItemSeasonBonus);

        em.data = monthAction;
        if (monthAction.Count > 0)
            GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 设施维护费用
    /// </summary>
    public void SendMonthMaintenanceFee()
    {
        List<TransactionItem> feeItem = new List<TransactionItem>();

        foreach (var item in GameManager.Instance._game._roomLevel)
        {
            if (item.Key != (int)EMRoomType.Home && item.Value > 0)
            {
                TransactionItem aitem = new TransactionItem();

                LuaManager.CfgRoomData data = LuaManager.Instance.GetFacilityRoomData(item.Key, item.Value);
                aitem.cost = -data.cost3;
                aitem.title = data.name;
                feeItem.Add(aitem);
            }
        }

        if (feeItem.Count > 0)
        {
            TransactionItem totalitem = new TransactionItem();
            totalitem.title = "STRINGS.UI.BUSINESS.TOTAL";
            foreach (var a in feeItem)
            {
                totalitem.cost += a.cost;
            }
            feeItem.Add(totalitem);

            EmailData em = new EmailData();
            em.bMustResponed = true;
            em.bRead = false;
            em.category = EmailCategory.Finance;
            em.time = GameManager.Instance._game.CurrentDate;
            em.title = "STRINGS.UI.EMAIL.FINANCE.MAINTENANCEFEEPERMONTH";
            em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
            em.tpye = EmailType.FinanceMaintenanceFee;
            em.content = "STRINGS.UI.EMAIL.FINANCE.MAINTENANCEFEEPERMONTHCONTENT";
            em.data = feeItem;
            GameManager.Instance._game._emailManager.SendEmail(em);
        }
    }

    #endregion

    #region Match
    /// <summary>
    /// 比赛赛前分析
    /// </summary>
    /// <param name="match"></param>
    public void SendPreMatch(EMMatch match)
    {
       
        EmailData em = new EmailData();
        em.bMustResponed = true;
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.PREGAME.PREGAME";

        em.category = EmailCategory.Competition;
        em.tpye = EmailType.MatchPreAnalyze;

        //string c = "email.precompetitionanelyze{0:S}";
        //em.content = string.Format(c, Language.Instance.GetText(season.GetCompetitionConst().name));
        EmailData.PreGameData myData = new EmailData.PreGameData();
        if (match._phase == CompetitionPhase.Relegation)
        {
            if (GameManager.Instance._game.GetSeason(match._seasonId).GetCompetitionConst().level == GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level + 1)
            {
                em.title = "STRINGS.UI.EMAIL.PREGAME.PROMOTION";
                myData._isPromotion = true;
            }
            else if (GameManager.Instance._game.GetSeason(match._seasonId).GetCompetitionConst().level == GameManager.Instance._game.GetPlayerTeam().GetCurrentLeague().Const.level)
            {
                em.title = "STRINGS.UI.EMAIL.PREGAME.RELEGATION";
                myData._isRelegation = true;
            }
        }

        if (match.Team1.IsPlayerTeam())
            myData._nextTeamID = match.Team2Id;
        else 
            myData._nextTeamID = match.Team1Id;

        myData._seasonID = match._seasonId;
        if (myData._isPromotion == true || myData._isRelegation == true)
            myData._seasonID = GameManager.Instance._game.GetTeam(myData._nextTeamID).GetCurrentLeague().GetCurrentSeason().EMSeasonId;

        em.data = myData;
        GameManager.Instance._game._emailManager.SendEmail(em);
     
    }

    /// <summary>
    /// 比赛结果
    /// </summary>
    /// <param name="match"></param>
    /// <param name="cpData"></param>
    public void SendMatchResult(EMMatch match, EMSeason cpData)
    {
        EmailData em = new EmailData();
        em.bMustResponed = true;
        em.time = GameManager.Instance._game.CurrentDate;

        string content = "";

        if (cpData == null)
        {
            if (match._isCup)
            {
                content = "word.cupmatchfinished";
            }
            else
            {
                content = "STRINGS.UI.EMAIL.GAMEEND.FRIENDLYMATCHCONTENT";
                content = string.Format(content, Language.Instance.GetText("STRINGS.UI.PREGAME.COMMON.FRIENDLYMATCH" + ":"));
            }
        }
        else
        {
            content = "STRINGS.UI.EMAIL.COMPETITIONRESULTCONTENT";
            content = string.Format(content, Language.Instance.GetText(cpData.GetCompetitionConst().name) + ":");
        }

        if (match.Result.scroe[0] > match.Result.scroe[1])
        {
            em.title = "STRINGS.UI.EMAIL.GAMEEND.GAMERESULTWIN";
        }
        else
        {
            em.title = "STRINGS.UI.EMAIL.GAMEEND.GAMERESULTDEFEATED";
        }
        em.titleValue = new object[2];
        em.titleValue[0] = match.Result.scroe[0] + "-" + match.Result.scroe[1];
        em.titleValue[1] = match.Club2._data.name;

        List<TransactionItem> _tran = new List<TransactionItem>();
        List<EMTeamMember> _emTeam = new List<EMTeamMember>();

        if (match.Result.scroe[0] > match.Result.scroe[1]) //赢了才发比赛奖金
        {
            EMTeam playerTeam = GameManager.Instance._game.GetPlayerTeam();
            for (int i = 0; i < playerTeam._data.members.Count; i++)
            {
                int memberID = playerTeam._data.members[i];
                bool have = false;
                foreach(var player in match.Result.team1)
                {
                    if(player.teamMemberId == memberID)
                    {
                        have = true;
                        break;
                    }
                }

                if (!have)
                    continue;

                TransactionItem item = new TransactionItem();

                EMTeamMember member = GameManager.Instance._game.GetTeamMember(memberID);
                item.title = member._data.nickName;
                item.cost = -member.CurrentContract.matchBonus;
                _tran.Add(item);
            }
        }
        EMTeam et = GameManager.Instance._game.GetPlayerTeam();

        for (int i = 0; i < 5; i++)
        {
            EMTeamMember m = GameManager.Instance._game.GetTeamMember(et._data.members[i]);
            _emTeam.Add(Utility.Clone(m));
        }

        em.category = EmailCategory.Competition;
        em.tpye = EmailType.MatchResult;
        em.content = content;
        EmailData.GameResult GameResult = new EmailData.GameResult();
        GameResult._match = (EMMatch)match.Clone();
        GameResult._rank = GameManager.Instance._game.GetPlayerTeam().GetCurrentLeagueRank();

        List<object> data = new List<object>();
        data.Add(GameResult);
        data.Add(_tran);
        data.Add(_emTeam);
        em.data = data;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }
    #endregion

    #region Team RelationShip
    /// <summary>
    /// 
    /// </summary>
    /// <param name="plan"></param>
    /// <param name="isSucceed"></param>
    /// <param name="befroe"></param>
    /// <param name="after"></param>
    public void SendMoralission(EMStaffManager.TeamBuildingPlan plan, bool isSucceed, List<MoraleState> befroe, List<MoraleState> after, List<int> decay = null)
    {
        if(plan==null)
        {
            plan = new EMStaffManager.TeamBuildingPlan(201,GameManager.Instance._game.GetPlayerTeam()._data.members,7);
            befroe = new List<MoraleState>();
            after = new List<MoraleState>();

            foreach (var i in GameManager.Instance._game.GetPlayerTeam()._data.members)
            {
                befroe.Add(MoraleState.Bad);
                after.Add(MoraleState.High);
            }
        }

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;

        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Team;
        em.tpye = EmailType.TeamBuildResult_Morale;
        em.bMustResponed = true;
        em.content = "";
        EmailData.ComprehensiveMoral data = new EmailData.ComprehensiveMoral();
        LuaManager.CfgTeamBuilding cfg = LuaManager.Instance.GetCfgTeamBuilding(plan.id);

        if (isSucceed)
        {
            em.title = "STRINGS.UI.EMAIL.TEAMBUILDING.CHARACTERMISSIONSUCCESS";
        }
        else
        {
            em.title = "STRINGS.UI.EMAIL.TEAMBUILDING.CHARACTERMISSIONFAIL";
        }
        em.titleValue = new object[1];
        em.titleValue[0] = cfg.name;
        data.plan = Utility.Clone<EMStaffManager.TeamBuildingPlan>(plan);
        data._before = befroe;
        data._after = after;
        data._isSucceed = isSucceed;
        data._decay = decay;
        em.data = data;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }


    public void SendCharacterMission(EMStaffManager.TeamBuildingPlan plan, float changeRandom, bool success)
    {
        if (plan == null)
        {
            plan = new EMStaffManager.TeamBuildingPlan(1, GameManager.Instance._game.GetPlayerTeam()._data.members, 7);
        }

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;

        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Team;
        em.tpye = EmailType.TeamBuildResult_Character;
        em.bMustResponed = true;
        em.content = "";
        EmailData.ComprehensiveCharacter data = new EmailData.ComprehensiveCharacter();
        LuaManager.CfgTeamBuilding cfg = LuaManager.Instance.GetCfgTeamBuilding(plan.id);
        if (success)
        {
            data.isSuccess = true;
            em.title = "STRINGS.UI.EMAIL.TEAMBUILDING.CHARACTERMISSIONSUCCESS";
        }
        else
        {
            data.isSuccess = false;
            em.title = "STRINGS.UI.EMAIL.TEAMBUILDING.CHARACTERMISSIONFAIL";
        }
        em.titleValue = new object[1];
        em.titleValue[0] = cfg.name;

        data.plan = Utility.Clone<EMStaffManager.TeamBuildingPlan>(plan);
        data.random = changeRandom;
        em.data = data;

        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    public void SendMoodMission(EMStaffManager.TeamBuildingPlan plan, EMTeamMember.EventEmotion emotion, int param, bool isSucceed, bool isBig)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;

        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Team;
        em.tpye = EmailType.TeamBuildResult_Mood;
        em.bMustResponed = true;
        em.content = "";
        EmailData.ComprehensiveMood data = new EmailData.ComprehensiveMood();
        LuaManager.CfgTeamBuilding cfg = LuaManager.Instance.GetCfgTeamBuilding(plan.id);

        if (isSucceed)
        {
            em.title = "STRINGS.UI.EMAIL.TEAMBUILDING.CHARACTERMISSIONSUCCESS";
        }
        else
        {
            em.title = "STRINGS.UI.EMAIL.TEAMBUILDING.CHARACTERMISSIONFAIL";
        }
        em.titleValue = new object[1];
        em.titleValue[0] = cfg.name;
        data.plan = Utility.Clone<EMStaffManager.TeamBuildingPlan>(plan);
        data.emotion = emotion;
        data.param = param;
        data._isSucced = isSucceed;
        data._isBig = isBig;
        em.data = data;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    #endregion

    #region Player

    /// <summary>
    /// 选手训练结果
    /// </summary>
    public void SendPlayerTrainingResult(List<EmailData.AttributeData> AttData)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.TRAIN.TRAININGREPORT";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Team;
        em.tpye = EmailType.PlayerTrainingResult;
        em.bMustResponed = true;
        em.content = "STRINGS.UI.EMAIL.TRAIN.TRAININGREPORTCONTENT";
        em.data = AttData;

        GameManager.Instance._game._emailManager.SendEmail(em);
        GameManager.Instance._game._sendAttriDay = 0;
    }

    /// <summary>
    /// 选手退役
    /// </summary>
    /// <param name="member"></param>
    public void SendMemberRetired(EMTeamMember member)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.PLAYER.RETIREMEMBER";
        em.category = EmailCategory.Team;
        em.tpye = EmailType.PlayerEmail;
        em.bMustResponed = true;
        em.content = "STRINGS.UI.EMAIL.PLAYER.RETIREDINTEAMDESC";
        em.data = member;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 选手状态恶化 心理
    /// </summary>
    /// <param name="id"></param>
    /// <param name="str"></param>
    /// <param name="title"></param>
    public void SendPlayerBadMental(EMTeamMember member)
    {
        string content = Language.Instance.GetText("STRINGS.UI.EMAIL.PLAYER.BADSTATUS");
        content = string.Format(content, member._data.nickName);

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.PLAYER.BADSTATUSTITLE";
        em.sender = "Member" + member._data.id;
        em.category = EmailCategory.Player;
        em.tpye = EmailType.PlayerInjury;
        em.bMustResponed = true;
        em.content = content;
        em.data = member;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }


    /// <summary>
    /// 选手状态恶化 生理
    /// </summary>
    /// <param name="id"></param>
    /// <param name="str"></param>
    /// <param name="title"></param>
    public void SendPlayerBadBody(EMTeamMember member)
    {
        string content = Language.Instance.GetText("STRINGS.UI.EMAIL.PLAYER.BADSTATUS");
        content = string.Format(content, member._data.nickName);
 
 
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.PLAYER.BADSTATUSTITLE";
        em.sender = "Member" + member._data.id;
        em.category = EmailCategory.Player;
        em.tpye = EmailType.PlayerInjury;
        em.bMustResponed = true;
        em.content = content;
        em.data = member;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }


    /// <summary>
    /// 选手受伤 心理
    /// </summary>
    /// <param name="id"></param>
    /// <param name="str"></param>
    /// <param name="title"></param>
    public void SendPlayerInjuryMental(EMTeamMember member)
    {
        string content = Language.Instance.GetText("STRINGS.UI.EMAIL.PLAYER.INJURED");
        content = string.Format(content, member._data.nickName, Language.Instance.GetText(LuaManager.Instance.GetMentalInjure(member.mentalInjuredId).name));

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.PLAYER.INJUREDTITLE";
        em.sender = "Member" + member._data.id;
        em.category = EmailCategory.Player;
        em.tpye = EmailType.PlayerInjury;
        em.bMustResponed = true;
        em.content = content;
        em.data = member;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }


    /// <summary>
    /// 选手受伤 生理
    /// </summary>
    /// <param name="id"></param>
    /// <param name="str"></param>
    /// <param name="title"></param>
    public void SendPlayerInjuryBody(EMTeamMember member)
    {
        string content = Language.Instance.GetText("STRINGS.UI.EMAIL.PLAYER.INJURED");
        content = string.Format(content, member._data.nickName, Language.Instance.GetText(LuaManager.Instance.GetMentalInjure(member.bodyInjuredId).name));

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.PLAYER.INJUREDTITLE";
        em.sender = "Member" + member._data.id;
        em.category = EmailCategory.Player;
        em.tpye = EmailType.PlayerInjury;
        em.bMustResponed = true;
        em.content = content;
        em.data = member;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 选手受伤 恢复心理
    /// </summary>
    /// <param name="id"></param>
    /// <param name="str"></param>
    /// <param name="title"></param>
    public void SendInjuryRecoverFromMentalHurt(EMTeamMember member)
    {
        string content = Language.Instance.GetText("STRINGS.UI.EMAIL.PLAYER.INJUREDRECOVERED");
        content = string.Format(content, member._data.nickName, Language.Instance.GetText(LuaManager.Instance.GetMentalInjure(member.mentalInjuredId).name));

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.PLAYER.INJUREDRECOVEREDTITLE";
        em.sender = "Member" + member._data.id;
        em.category = EmailCategory.Player;
        em.tpye = EmailType.PlayerInjury;
        em.bMustResponed = true;
        em.content = content;
        em.data = member;

        GameManager.Instance._game._emailManager.SendEmail(em);
    }


    /// <summary>
    /// 选手受伤 恢复生理
    /// </summary>
    /// <param name="id"></param>
    /// <param name="str"></param>
    /// <param name="title"></param>
    public void SendInjuryRecoverFromPhysicalHurt(EMTeamMember member)
    {
        string content = Language.Instance.GetText("STRINGS.UI.EMAIL.PLAYER.INJUREDRECOVERED");
        content = string.Format(content, member._data.nickName, Language.Instance.GetText(LuaManager.Instance.GetMentalInjure(member.bodyInjuredId).name));

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.PLAYER.INJUREDRECOVEREDTITLE";
        em.sender = "Member" + member._data.id;
        em.category = EmailCategory.Player;
        em.tpye = EmailType.PlayerInjury;
        em.bMustResponed = true;
        em.content = content;
        em.data = member;

        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 选手英雄技巧研究完成
    /// </summary>
    /// <param name="research"></param>
    public void SendPlayerHeroSkillResearchFinished(EMResearchManager.ResearchNew research)
    {
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(research.member);

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.PLAYER.SKILLRESEARCHCOMPLETE";
        em.sender = "Staff" + research.coach;
        em.category = EmailCategory.Player;
        em.tpye = EmailType.PlayerResearch;
        em.bMustResponed = true;
        em.content = "";
        List<object> data = new List<object>();
        data.Add(Utility.Clone(research));

        List<int> heroes = new List<int>();
        List<int> levels = new List<int>();
        int level = research.result.star;
        if (research.result.hero == 0) //通用技巧
        {
            foreach (var hero in LuaManager.Instance.GetHeroByCharacter(research.result.character))
            {
                int old = member.GetHeroSkillLevel(hero);
                if (level > old)
                {
                    heroes.Add(hero);
                    levels.Add(old);
                }
            }
        }
        else //专属技巧
        {
            int oldLevel = member.GetHeroSkillLevel(research.result.hero);
            if (level > oldLevel)
            {
                heroes.Add(research.result.hero);
                levels.Add(oldLevel);
            }
        }
        data.Add(heroes);
        data.Add(levels);

        em.data = data;

        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 选手潜力额外突破
    /// </summary>
    public void SendPlayerExtraPotential(List<EmailData.PlayerExtraPotential> emailData)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.EMAIL.PLAYER_EXTRA_POTENTIAL.TITLE";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Player;
        em.tpye = EmailType.PlayerExtraPotential;
        em.bMustResponed = true;
        em.content = "STRINGS.EMAIL.PLAYER_EXTRA_POTENTIAL.CONTENT";
        em.data = emailData;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 选手英雄理解研究完成
    /// </summary>
    /// <param name="research"></param>
    public void SendPlayerHeroUnderstandResearchFinished(EMResearchManager.Research research)
    {
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(research.member);

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.PLAYER.UNDERSTANDINGRESEARCHCOMPLETE";
        em.sender = "Member" + research.member;
        em.category = EmailCategory.Player;
        em.tpye = EmailType.PlayerResearch;
        em.bMustResponed = true;
        em.content = "";
        List<object> data = new List<object>();
        data.Add(Utility.Clone(research));
        em.data = data;

        GameManager.Instance._game._emailManager.SendEmail(em);
    }


    /// <summary>
    /// 选手英地图技巧研究完成
    /// </summary>
    /// <param name="research"></param>
    public void SendPlayerMapSkillResearchFinished(EMResearchManager.Research research)
    {
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(research.member);

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.PLAYER.PLAYERMAPSKILLRESEARCHFINISHEDTITLE";
        em.sender = "Staff" + research.coach;
        em.category = EmailCategory.Player;
        em.tpye = EmailType.PlayerResearchFPS;
        em.bMustResponed = true;
        em.content = "";
        List<object> data = new List<object>();
        data.Add(Utility.Clone(research));

 
        int newlevel = research.resultFps.skillLevel;
        int oldlevel = 0;

        EMTeamMember.FpsKnowlegde mapKnowledge = research.material[0].ChangeToFpsKnowlegde();
        if (mapKnowledge.IsMapKnowlegde())
        {
            int mapID = 0;
            if(int.TryParse(mapKnowledge.param,out mapID))
            {
                oldlevel = member.GetFpsMapProficiency(mapID).level;
            }
        }

        data.Add(oldlevel);
        data.Add(newlevel);

        em.data = data;

        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 选手地图理解研究完成
    /// </summary>
    /// <param name="research"></param>
    public void SendPlayerMapKnowledgeResearchFinished(EMResearchManager.Research research)
    {
        EMTeamMember member = GameManager.Instance._game.GetTeamMember(research.member);

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.PLAYER.PLAYEMAPKNOWLEDGERESEARCHFINISHEDTITLE";
        em.sender = "Member" + research.member;
        em.category = EmailCategory.Player;
        em.tpye = EmailType.PlayerResearchFPS;
        em.bMustResponed = true;
        em.content = "";
        List<object> data = new List<object>();
        data.Add(Utility.Clone(research));
        em.data = data;

        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    #endregion

    #region Quick Training

    public void SendQuickTrainingStart()
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "email.quicktrainingstart";
        em.category = EmailCategory.Team;
        em.tpye = EmailType.QuickTrainingStart;
        em.bMustResponed = true;
        em.content = "";
        //em.data = data;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    public void SendQuickTrainingEnd(List<QuickTrainingData> data)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.TRAIN.QUICKTRAININGEND";
        em.category = EmailCategory.Team;
        em.tpye = EmailType.QuickTrainingEnd;
        em.bMustResponed = true;
        em.content = "";
        em.data = data;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    #endregion

    #region League 


    /// <summary>
    /// 联赛的相关 赞助合同
    /// </summary>
    /// <param name="contracts"></param>
    public void SendSponsorContractLeague(List<EmailData.SponsorData> contracts)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.LEAGUE.LEAGUESPONSOR";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Sponsor;
        em.tpye = EmailType.LeagueSponsorGet;
        em.bMustResponed = true;
        em.data = contracts;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }


    /// <summary>
    /// 赛季结束
    /// </summary>
    /// <param name="season"></param>
    public void SendLeagueSeasonEnd(EMSeason season)
    {
        //发送赛事结�??? 邮件，升级级赛结果，升降名额�???
        EmailData em = new EmailData();
        em.bMustResponed = false;
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.LEAGUE.SEASONSUMMARIZE";

        em.category = EmailCategory.Competition;
        em.tpye = EmailType.LeagueSeasonResult;

        em.content = "STRINGS.UI.EMAIL.LEAGUE.SEASONSUMMARIZEDESC";

        EmailData.SeasonResult SeasonResult = new EmailData.SeasonResult();
        SeasonResult._promotionRank = new Dictionary<int, int>();
        SeasonResult._relegationRank = new Dictionary<int, int>();
        SeasonResult._seasonId = season.EMSeasonId;
        EMSeason _season = GameManager.Instance._game.GetSeason(season.EMSeasonId);
        if (_season._promotionToHigherLevelTeams != null && _season._promotionToHigherLevelTeams.Count > 0)
        {
            for (int i = 0; i < _season._promotionToHigherLevelTeams.Count; i++)
            {
                SeasonResult._promotionRank.Add(_season._promotionToHigherLevelTeams[i], GameManager.Instance._game.GetTeam(_season._promotionToHigherLevelTeams[i]).GetCurrentLeagueRank());
            }
        }
        if (_season._relegationToLowerLevelTeams != null && _season._relegationToLowerLevelTeams.Count > 0)
        {
            for (int i = 0; i < _season._relegationToLowerLevelTeams.Count; i++)
            {
                SeasonResult._relegationRank.Add(_season._relegationToLowerLevelTeams[i], GameManager.Instance._game.GetTeam(_season._relegationToLowerLevelTeams[i]).GetCurrentLeagueRank());
            }
        }

        em.data = SeasonResult;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 赛季 一轮结束
    /// </summary>
    /// <param name="season"></param>
    /// <param name="round"></param>
    public void SendLeagueSeasonRoundEnd(EMSeason season,int round)
    {
        int streak;
        EmailData em = new EmailData();
        em.bMustResponed = false;
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.LEAGUE.SEASONROUNDRESULT";

        em.category = EmailCategory.Competition;
        em.tpye = EmailType.LeagueRoundResult;

        string c = "STRINGS.UI.EMAIL.LEAGUE.SEASONROUNDRESULTDESC";
        em.content = string.Format(c, Language.Instance.GetText(season.GetCompetitionConst().name));

        EMMatch LongestMatch = GameManager.Instance._game.GetPlayerTeam().GetLongestWinStreakMatch(out streak);
        EmailData.RoundResult ThisRoundResult = new EmailData.RoundResult();
        ThisRoundResult._rankData = new List<EMSeason.RankData>();
        List<EMSeason.RankData> ThisRankData = GameManager.Instance._game.GetSeason(season.EMSeasonId)._rankData;
        ThisRoundResult._seasonId = season.EMSeasonId;
        ThisRoundResult._round = round;
        ThisRoundResult._dateTime = LongestMatch._date;
        ThisRoundResult._strakaNum = streak;
        for (int i = 0; i < ThisRankData.Count; i++)
        {
            ThisRoundResult._rankData.Add(ThisRankData[i].Clone() as EMSeason.RankData);
        }
        em.data = ThisRoundResult;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 赛季结束后发送队伍总结邮件
    /// </summary>
    /// <param name="title"></param>
    /// <param name="myData"></param>
    public void SendLeagueSeasonEndTeam(string title, EmailData.SeasonEndTeamData myData)
    {
        //赛季结束后发送队伍总结邮件
        EmailData em = new EmailData();
        em.bMustResponed = true;
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = title;
        em.category = EmailCategory.Team;
        em.tpye = EmailType.LeagueSeasonResultTeam;
        em.data = myData;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 赛季结束 发送退役选手名单邮件
    /// </summary>
    public void SendLeagueSeasonEndRetired()
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.PLAYER.RETIREDAFTERSEASON";
        em.category = EmailCategory.Team;
        em.tpye = EmailType.LeagueSeasonEndRetiredList;
        em.bMustResponed = false;
        em.content = "STRINGS.UI.EMAIL.PLAYER.RETIREDAFTERSEASONDESC";
        Dictionary<int, EMTeamMember> data = new Dictionary<int, EMTeamMember>();
        foreach (var item in GameManager.Instance._game._retiredMember)
        {
            EMTeamMember member2 = Utility.Clone(item.Value);
            data.Add(item.Key, member2);
        }
        em.data = data;
        if (data.Count > 0)
            GameManager.Instance._game._emailManager.SendEmail(em);
    }

    /// <summary>
    /// 联赛晋级 赞助商奖金
    /// </summary>
    /// <param name="s"></param>
    public void SendLeagueSeasonEndSponsorPrizes(int sponsorContractLevel, int sponsorContractID)
    {
        EmailData.SeasonEndTeamData myData = new EmailData.SeasonEndTeamData();
        EmailData em = new EmailData();
        em.category = EmailCategory.Sponsor;
        em.tpye = EmailType.LeagueSeasonEndSponsorPrize;
        em.title = "STRINGS.UI.EMAIL.LEAGUE.TEAMSUCCESS";
        em.time = GameManager.Instance._game.CurrentDate;
        em.bMustResponed = true;

        myData._sponsorContractLevel = sponsorContractLevel;
        myData._sponsorContractID = sponsorContractID;
        em.data = myData;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }


    /// <summary>
    /// 多赛季 联赛赞助奖金
    /// </summary>
    public void SendLeagueSponsorMoney()
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.LEAGUE.LEAGUESPONSORNEXTSEASON";
        em.content = "STRINGS.UI.EMAIL.LEAGUE.LEAGUESPONSORNEXTSEASONCONTENT";
        em.sender = "";
        em.category = EmailCategory.Sponsor;
        em.tpye = EmailType.LeagueSeasonEndSponsor;
        em.bMustResponed = true;

        int[] myData = new int[2];
        myData[0] = GameManager.Instance._game._sponsorManager._sponsorContractId;
        myData[1] = GameManager.Instance._game._sponsorManager._sponsorContractLevel;

        if (GameManager.Instance._game._sponsorManager._sponsorContractLevel == 0)
        {
            myData[0] = 1;
            myData[1] = 1;
        }

        em.data = myData;
        GameManager.Instance._game._emailManager.SendEmail(em);
    }


    #endregion

    #region Staff
    /// <summary>
    /// 职员槽解锁通知
    /// </summary>
    /// <param name="staffType"></param>
    public void SendStaffPositionUnlock(EMStaffType staffType, List<int> positions)
    {
        if (GameManager.Instance._game.IsNewGameFile)
            return;

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.STAFF.CANRECRUITMORETITLE";
        em.titleValue = new object[1];
        em.titleValue[0] = "STRINGS.UI.STAFF." + staffType.ToString().ToUpper();
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Team;
        em.tpye = EmailType.StaffPositionUnlock;
        em.bMustResponed = true;
        em.content = "";
        EmailData.StaffPositionUnlockData data = new EmailData.StaffPositionUnlockData();
        data._type = staffType;
        data._param = Utility.Clone(positions);
        em.data = data;

        GameManager.Instance._game._emailManager.SendEmail(em);
        GameManager.Instance._game._sendAttriDay = 0;
    }

    /// <summary>
    /// 职员招募方式解锁通知
    /// </summary>
    /// <param name="staffType"></param>
    public void SendStaffRecruitUnlock(int recruitID)
    {
        if (GameManager.Instance._game.IsNewGameFile)
            return;

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.STAFF.MORERECRUITWAYTITLE";
        em.titleValue = new object[1];
        em.titleValue[0] = "STRINGS.UI.STAFF." + LuaManager.Instance.GetStaffRecruit(recruitID).type.ToString().ToUpper();
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Team;
        em.tpye = EmailType.StaffRecruitStyleUnlock;
        em.bMustResponed = true;
        em.content = "";
        em.data = recruitID;

        GameManager.Instance._game._emailManager.SendEmail(em);
        GameManager.Instance._game._sendAttriDay = 0;
    }
    #endregion

    #region Month Club Remind
    /// <summary>
    /// 本月俱乐部提醒 触发条件：1.玩家新建存档时候的第二封邮件 2.每月的1号
    /// </summary>
    public void SendMonthClubRemind()
    {
        //左上角已经有提示功能，提示邮件关闭
        return;

        EmailData.MonthCupRemindData data = new EmailData.MonthCupRemindData();
        EMTeam team = GameManager.Instance._game.GetPlayerTeam();
        data._trainMembers = new List<int>();
        data._relations = new List<EmailData.MonthCupRemindData.MonthCupRemindRelationData>();
        data._moraleMembers = new List<int>();
        for (int i = 0; i < team._data.members.Count; i ++)
        {
            EMTeamMember member = GameManager.Instance._game.GetTeamMember(team._data.members[i]);
            if(null != member)
            {
                //队内所有经验 >=2 的暂时没有特训计划的选手
                if (member.experienceCurrent >= 2 && member._data.potential > member.OverallAbility && GameManager.Instance._game._trainingManager._trainingPlanData[member._data.id]._trainingPlan.id <= 0)
                {
                    data._trainMembers.Add(member._data.id);
                }
                //罗列所有关系普通以下（目前为 冷漠  和 恶劣）的组合
                for (int j = i + 1; j < team._data.members.Count; j++)
                {
                    float value = member.relationValue[team._data.members[j]];
                    if((int)EMTeamMember.GetRelationState(value) < 0)
                    {
                        data._relations.Add(new EmailData.MonthCupRemindData.MonthCupRemindRelationData(member._data.id, team._data.members[j], value));
                    }
                }
                //罗列所有 选手士气低于平常的
                if((int)member.moraleState < 0)
                {
                    data._moraleMembers.Add(member._data.id);
                }
            }
        }
        data._observers = new List<int>();
        //罗列所有 工作没安排满的分析师
        foreach (var o in GameManager.Instance._game._staffManager.observers)
        {
            EMStaffObserver observer = GameManager.Instance._game.GetStaff(o) as EMStaffObserver;
            if(!observer.IsSeeking || observer.CanInvestigate)
            {
                data._observers.Add(o);
            }
        }

        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "email.monthclubremindtitle";
        em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        em.category = EmailCategory.Team;
        em.tpye = EmailType.MonthClubRemind;
        em.bMustResponed = true;
        em.content = "";
        em.data = data;

        GameManager.Instance._game._emailManager.SendEmail(em);
        GameManager.Instance._game._sendAttriDay = 0;
    }
    #endregion

    #region Tutorial
    public void SendTutorialSkill()
    {
        //EmailData em = new EmailData();
        //em.time = GameManager.Instance._game.CurrentDate;
        //em.title = "email.tutorial_skill_title";
        //em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        //em.category = EmailCategory.Team;
        //em.tpye = EmailType.Tutorial_Skill;
        //em.bMustResponed = true;
        //em.content = "";

        //GameManager.Instance._game._emailManager.SendEmail(em);
        //GameManager.Instance._game._sendAttriDay = 0;
    }

    public void SendTutorialSearch()
    {
        //EmailData em = new EmailData();
        //em.time = GameManager.Instance._game.CurrentDate;
        //em.title = "email.tutorial_search_title";
        //em.sender = "STRINGS.UI.EMAIL.COMMON.SECRETARY";
        //em.category = EmailCategory.Team;
        //em.tpye = EmailType.Tutorial_SearchPlayer;
        //em.bMustResponed = true;
        //em.content = "";

        //GameManager.Instance._game._emailManager.SendEmail(em);
        //GameManager.Instance._game._sendAttriDay = 0;
    }
    #endregion

    #region Communication

    public void SendCommunicationTrade(EMCommunication.CommunicationTrade trade)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.TRADE.REQUEST";
        //em.titleValue = new object[1];
        //em.titleValue[0] = "俱乐部名字";
        em.sender = "Club" + trade._club;
        em.category = EmailCategory.Team;
        em.tpye = EmailType.Communication_Trade;
        em.bMustResponed = true;
        em.content = "";
        em.data = trade;

        GameManager.Instance._game._emailManager.SendEmail(em);
        GameManager.Instance._game._sendAttriDay = 0;
    }

    public void SendCommunicationTrain(EMCommunication.CommunicationTrain train)
    {
        EmailData em = new EmailData();
        em.time = GameManager.Instance._game.CurrentDate;
        em.title = "STRINGS.UI.EMAIL.TRAIN.REQUEST";
        //em.titleValue = new object[1];
        //em.titleValue[0] = "俱乐部名字";
        em.sender = "Club" + train._club;
        em.category = EmailCategory.Team;
        em.tpye = EmailType.Communication_Train;
        em.bMustResponed = true;
        em.content = "";
        em.data = train;

        GameManager.Instance._game._emailManager.SendEmail(em);
        GameManager.Instance._game._sendAttriDay = 0;
    }

    #endregion

    #endregion
}
