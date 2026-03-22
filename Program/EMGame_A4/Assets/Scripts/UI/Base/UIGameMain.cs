using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using UnityEngine.EventSystems;

public class UIGameMain : UIBase
{
    public Button _btnUILast, _btnUINext;
    public Button _btnSetting,_btnRecord, _btnChamption;

    public Text _gameDate;
    public Text _week;

    #region Money
    public Text _moneyValue;
    public GameObject _moneyValueShineBG;
    public UITextDisapearLater _flyMoneyText;
    private long Currenmoney;
    private float ChangeTime = 1.5f;
    private long TargetMoney;
    private long ChangeSpeed_Money;
    #endregion

    #region Credit
    public Text _creditValue;
    public UITextDisapearLater _flyCredit;
    private int _currentCredit;
    private int _targetCredit;
    private float _changeTime_Credit;
    private float _changeTimer_Credit;
    #endregion

    #region CupPoints
    public Text _cupPointsValue;
    public UITextDisapearLater _flyCupPoints;
    private int _currentCupPoints;
    private int _targetCupPoints;
    private float _changeTime_CupPoints;
    private float _changeTimer_CupPoints;
    #endregion

    public UIClubIcon _myClub;

    public Button _btnContinue;
    public Text _btnContinueText;
    public Image _btnContinueBg;

    public Color _continueTextColor;
    public Color _mustResponedColor;
    public Color _continueBgColor;
    public Color _mustResponedBgColor;

    public Color _green;
    public Color _yellow;
    public Color _red;

    public UIDialogEventMainBtn _dialogEventBtn;


    #region MainBtns

    public UIGameMainBtn _mainBtn;
    public string[] _mainBtnName;
    protected Dictionary<string,UIGameMainBtn> _mainBtnDic;

    #endregion

    public UITutorialSequence _tutorialSequence;

    protected bool _init = false;

    protected override void Awake()
    {
        base.Awake();
    }

    void Init()
    {
        _mainBtnDic = new Dictionary<string, UIGameMainBtn>();
        _mainBtn.gameObject.SetActive(false);

        for (int i = 0; i < _mainBtnName.Length; i++)
        {
            UIGameMainBtn ui = GameObject.Instantiate(_mainBtn);
            ui.GetComponent<RectTransform>().SetParent(_mainBtn.transform.parent.GetComponent<RectTransform>());

            RectTransform mainBtnRect = _mainBtn.GetComponent<RectTransform>();
            ui.GetComponent<RectTransform>().localScale = mainBtnRect.localScale;

            ui.name = _mainBtnName[i];
            ui.GetComponent<UIHintCustom>()._content = "STRINGS.UI.GAMEMAIN.DESC_" + _mainBtnName[i].ToUpper();
            ui.gameObject.SetActive(true);
            _mainBtnDic.Add(ui.name, ui);
            EventTriggerListener.Get(ui.gameObject).onClick = OnClickMainBtn;
        }

        _btnRecord.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnRecord);
        _btnUILast.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnUILast);
        _btnUINext.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnUINext);
        _btnSetting.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnSetting);
        _btnChamption.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnChamption);
        _btnContinue.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnContinue);

        if (GameManager.Instance._debugMode)
        {
            _btnRecord.gameObject.SetActive(true);
        }
        else
        {
            _btnRecord.gameObject.SetActive(false);
        }

        EMGame.CurrentDateChangeDelegte = (Action)Delegate.Remove(EMGame.CurrentDateChangeDelegte, new Action(this.OnDateChanged));
        EMGame.CurrentDateChangeDelegte = (Action)Delegate.Combine(EMGame.CurrentDateChangeDelegte, new Action(this.OnDateChanged));
        EMEmail.EmailChangeDelegte = (Action)Delegate.Remove(EMEmail.EmailChangeDelegte, new Action(this.UpdateUnreadCount));
        EMEmail.EmailChangeDelegte = (Action)Delegate.Combine(EMEmail.EmailChangeDelegte, new Action(this.UpdateUnreadCount));

        _init = true;
    }

    #region  按钮事件

    void OnRecord()
    {
        UIManager.Instance.Command(UIOperation.Show,UIModelName.MobaUIRecord, UIManager.CanvasType.top);
    }

    public void OnUILast()
    {
        UIManager.Instance.Last();
    }

    public void OnUINext()
    {
        UIManager.Instance.Next();
    }

    public void OnSetting()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.Pause, UIManager.CanvasType.top);
    }

    public void OnChamption()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ChampionshipJourney, UIManager.CanvasType.normal);
    }

    void OnClickMainBtn(GameObject obj)
    {
        AudioManager.Instance.PlayAudioEffect(AudioNameEnum.click1, false, 0);
        foreach (var btn in _mainBtnDic)
        {
            btn.Value.Selected(false);
        }

        _mainBtnDic[obj.name].Selected(true);

        UIManager.Instance.ClearStackUI();

        if(obj.name == "email")
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Email, UIManager.CanvasType.normal);
        }
        else if (obj.name == "team")
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Team, UIManager.CanvasType.normal, GameManager.Instance._game.GetPlayerTeam()._data.id);
        }
        else if (obj.name == "construction")
        {
            //UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Club, UIManager.CanvasType.normal, GameManager.Instance._game.GetPlayerClub(),"");
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Facility, UIManager.CanvasType.normal);
        }
        else if (obj.name == "training")
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Training, UIManager.CanvasType.normal);
        }
        else if(obj.name == "business")
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Business, UIManager.CanvasType.normal);
        }
        else if (obj.name == "scouting")
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Transfer, UIManager.CanvasType.normal);
        }
        else if (obj.name == "setting")
        {
            //FacilityManager.Instance.ShowEditMode(true);
        }
        else if (obj.name == "competition")
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.CompetitionDetail, UIManager.CanvasType.normal);
        }
        else if (obj.name == "fpstactic")
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FPSTacticMananger, UIManager.CanvasType.normal);
        }
        else if (obj.name == "sponsor")
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Sponser, UIManager.CanvasType.normal);
        }
        else if(obj.name == "staff")
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.StaffCenter, UIManager.CanvasType.normal);
        }
        else if (obj.name == "artifice")
        {
            if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.FPS)
            {
                UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.TacticsDevelopFPS, UIManager.CanvasType.normal);
            }
            else UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.TacticsDevelop, UIManager.CanvasType.normal);
        }
        else if (obj.name == "communication")
        {
            //UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.ClubCommunication, UIManager.CanvasType.normal);
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.CommunicationNew, UIManager.CanvasType.normal);
        }
        else if(obj.name == "teamrelationmanager")
        {
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.TeamRelationManager, UIManager.CanvasType.normal);
        }
        else if (obj.name == "pergame")
        {
            EMMatch match =  GameManager.Instance._game.GetPlayerTeam().GetNextMatch();
            UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.PerGame, UIManager.CanvasType.normal, match);
        }
    }

    public void OpenTeam()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Team, UIManager.CanvasType.normal, GameManager.Instance._game.GetPlayerTeam()._data.id);
    }

    public void OpenFinance()
    {
        UIManager.Instance.ClearStackUI();
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FinanceReport, UIManager.CanvasType.normal);
    }

    public void OpenCalendar()
    {
        UIManager.Instance.ClearStackUI();
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Calendar, UIManager.CanvasType.normal);
    }

    public void OnContinue()
    {
        GameManager.Instance._game.Continue();
    }

    #endregion

    void OnCreditChanged(int credit)
    {
        //_creditValue.text = GameManager.Instance._game._finance.Credit.ToString();
        _targetCredit = GameManager.Instance._game._finance.Credit;
        int change = _targetCredit - _currentCredit;
        if (change != 0)
        {
            _changeTime_Credit = ChangeTime / Mathf.Abs(change);
            if (change > 0)
                _flyCredit.ShowText("+" + change.ToString(), true);
            else
                _flyCredit.ShowText(change.ToString(), false);
        }
    }

    void CupPointsChanged(int points)
    {
        //_cupPointsValue.text = GameManager.Instance._game._finance.CupPoints.ToString();
        _targetCupPoints = GameManager.Instance._game._finance.CupPoints;
        int change = _targetCupPoints - _currentCupPoints;
        if (change != 0)
        {
            _changeTime_CupPoints = ChangeTime / Mathf.Abs(change);
            if (change > 0)
                _flyCupPoints.ShowText("+" + change.ToString(), true);
            else
                _flyCupPoints.ShowText(change.ToString(), false);
        }
    }

    void OnDateChanged()
    {
        _gameDate.text = Utility.FormatDateTime(GameManager.Instance._game.CurrentDate);
        _week.ShowText("STRINGS.UI.CALENDAR." + GameManager.Instance._game.CurrentDate.DayOfWeek.ToString().ToUpper());
    }

    public void CalculateSponsorCount()
    {
        int count = 0;
        for (int i = 0; i < GameManager.Instance._game._sponsorManager._cupSponsors.Length; i++)
        {
            if (GameManager.Instance._game._sponsorManager._cupSponsors[i].id == 0)
            {
                if (i == 0)
                {
                    if (GameManager.Instance._game._sponsorManager._refreshCupsponsors1.Count > 0)
                    {
                        count += GameManager.Instance._game._sponsorManager._refreshCupsponsors1.Count;
                    }
                }
                else
                {
                    if (GameManager.Instance._game._sponsorManager._refreshCupsponsors2.Count > 0)
                    {
                        count += GameManager.Instance._game._sponsorManager._refreshCupsponsors2.Count;
                    }
                }
            }
        }
        if (count > 0)
        {
            _mainBtnDic["business"].transform.Find("unread").gameObject.SetActive(true);
            _mainBtnDic["business"].transform.Find("unread").Find("Text").GetComponent<Text>().text = count.ToString();
        }
        else
        {
            _mainBtnDic["business"].transform.Find("unread").gameObject.SetActive(false);
        }
    }

    #region  Money

    void MoneyChange(long money)
    {
        if (money == 0)
            return;

        TargetMoney = GameManager.Instance._game._finance.TotalMoney;

        if (TargetMoney > Currenmoney)
        {
            ChangeSpeed_Money = Convert.ToInt64((TargetMoney - Currenmoney) / ChangeTime);
            _flyMoneyText.ShowText(Utility.GetMoneyWithSymbol(money, GameConst.CurrencyType()),true);
        }
        else
        {
            ChangeSpeed_Money = Convert.ToInt64((Currenmoney-TargetMoney) / ChangeTime);
            _flyMoneyText.ShowText(Utility.GetMoneyWithSymbol(money, GameConst.CurrencyType()),false);
        }

        UpdateFinanceStatus();
       
    }

    void UpdateFinanceStatus()
    {
        // Init team members
        var _teamMembers = GameManager.Instance._game.GetPlayerTeam().GetAllTeamMember();
        float _totalCost = 0f;
        foreach (EMTeamMember member in _teamMembers)
        {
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
                _totalCost += allStaffs[id]._data.salary;
            }
        }

        // init facilities
        var _roomLevel = GameManager.Instance._game._roomLevel;
        foreach (int id in _roomLevel.Keys)
        {
            var list = new List<int>();
            list.Add(id);
            list.Add(_roomLevel[id]);
        }

        var _remainingMonths = GameManager.Instance._game._finance.TotalMoney / _totalCost;

        if (_remainingMonths >= 12)
        {
            GameManager.Instance._game._finance._status = FinanceStatus.Good;
        }
        else if (_remainingMonths >= 6 && _remainingMonths < 12)
        {
            GameManager.Instance._game._finance._status = FinanceStatus.Normal;
        }
        else
        {
            GameManager.Instance._game._finance._status = FinanceStatus.Bad;
        }
    }

    void UpdateMoneyButtonColor()
    {
        Currenmoney = GameManager.Instance._game._finance.TotalMoney;
        TargetMoney = Currenmoney;
        if (Currenmoney >= 0)
        {
            _moneyValueShineBG.SetActive(false);
        }
        else
        {
            _moneyValueShineBG.SetActive(true);
        }

        var status = GameManager.Instance._game._finance._status;
        if (status == FinanceStatus.Good)
            _moneyValue.GetComponent<Text>().color = _green;
        else if (status == FinanceStatus.Normal)
            _moneyValue.GetComponent<Text>().color = _yellow;
        else
            _moneyValue.GetComponent<Text>().color = _red;
    }

    void BreakUp()
    {
        UpdateFinanceStatus();
        UpdateMoneyButtonColor();
        GameManager.Instance._game._emailManager.SendBreakUP();
        GameManager.Instance._game._finance.OnBreakUp -= BreakUp;
    }
    #endregion

    protected override void Update()
    {
        if(UIManager.Instance._UIList.Count == 0)
        {
            _btnUILast.interactable = false;
            _btnUINext.interactable = false;
        }
        else
        {
            if (UIManager.Instance.CurrentUIIndex >= 0 )
            {
                _btnUILast.interactable = true;
            }
            else
            {
                _btnUILast.interactable = false;
            }

            if (UIManager.Instance.CurrentUIIndex < UIManager.Instance._UIList.Count-1 )
            {
                _btnUINext.interactable = true;
            }
            else
            {
                _btnUINext.interactable = false;
            }
        }
        
        if (Currenmoney != TargetMoney)
        {
            bool ifLess = TargetMoney > Currenmoney;
            if (!ifLess)
                Currenmoney -= Convert.ToInt64(ChangeSpeed_Money * Time.deltaTime);
            else
                Currenmoney += Convert.ToInt64(ChangeSpeed_Money * Time.deltaTime);
            if ((ifLess && Currenmoney > TargetMoney) || (!ifLess && Currenmoney < TargetMoney))
            {
                Currenmoney = TargetMoney;
                UpdateMoneyButtonColor();
            }
            _moneyValue.text = Utility.GetMoneyWithSymbol(Currenmoney,GameConst.CurrencyType(), false);
        }
     
        if(_currentCredit != _targetCredit)
        {
            _changeTimer_Credit += Time.deltaTime;
            if(_changeTimer_Credit >= _changeTime_Credit)
            {
                _changeTimer_Credit = 0;
                if(_targetCredit > _currentCredit)
                    _currentCredit++;
                else
                    _currentCredit--;
                _creditValue.text = _currentCredit.ToString();
            }
        }

        if (_currentCupPoints != _targetCupPoints)
        {
            _changeTimer_CupPoints += Time.deltaTime;
            if (_changeTimer_CupPoints >= _changeTime_CupPoints)
            {
                _changeTimer_CupPoints = 0;
                if (_targetCupPoints > _currentCupPoints)
                    _currentCupPoints++;
                else
                    _currentCupPoints--;
                _cupPointsValue.text = _currentCupPoints.ToString();
            }
        }
    }

    #region EMmail

    public void OpenEmail()
    {
        foreach (var btn in _mainBtnDic)
        {
            btn.Value.Selected(false);
        }
        _mainBtnDic["email"].Selected(true);
        UIManager.Instance.ClearStackUI();
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Email, UIManager.CanvasType.normal);
    }

    public void UpdateUnreadCount()
    {
        //EMail
        int unreadCount = GameManager.Instance._game._emailManager.GetEmailUnreadCount();
        _mainBtnDic["email"].ShowUnreadMail(unreadCount);

        if(GameManager.Instance._game.gameType == EMGameType.MOBA)
        {
            //Communication
            unreadCount = 0;
            foreach (var item in GameManager.Instance._game.Communication._trades)
            {
                if (!item._beRead)
                    unreadCount++;
            }
            foreach (var item in GameManager.Instance._game.Communication._trains)
            {
                if (!item._beRead)
                    unreadCount++;
            }
            _mainBtnDic["communication"].ShowUnreadMail(unreadCount);
        }
    }

    public void OpenForEmailResponse()
    {
        UpdateUnreadCount();
        Refresh();
    }

    #endregion

    #region ShowContinue

    public void HideContinue(bool show)
    {
        _btnContinue.gameObject.SetActive(show);
    }

    public void ShowContinue(bool mustResponse)
    {
        if(mustResponse)
        {
            ShowContinueText("STRINGS.UI.GAMEMAIN.MUSTRESPOND");
        }
        else
        {
            ShowContinueText("STRINGS.UI.GAMEMAIN.CONTINUE");
        }
    }

    void ShowContinueText(string text)
    {
        _btnContinueText.ShowText(text);

        if (text == "STRINGS.UI.GAMEMAIN.CONTINUE")
        {
            _btnContinueText.color = _continueTextColor;
            _btnContinueBg.color = _continueBgColor;
        }
        else if (text == "STRINGS.UI.GAMEMAIN.MUSTRESPOND")
        {
            _btnContinueText.color = _mustResponedColor;
            _btnContinueBg.color = _mustResponedBgColor;
        }
    }

    #endregion

    public override void Reopen()
    {
        base.Reopen();
        Refresh();
    }

    public override void Open(params object[] argument)
    {
        if (!_init)
            Init();

        GameManager.Instance._game._finance.OnFinanceChange -= MoneyChange;
        GameManager.Instance._game._finance.OnFinanceChange += MoneyChange;

        GameManager.Instance._game._finance.OnCreditChange -= OnCreditChanged;
        GameManager.Instance._game._finance.OnCreditChange += OnCreditChanged;

        GameManager.Instance._game._finance.OnCupPointsChange -= CupPointsChanged;
        GameManager.Instance._game._finance.OnCupPointsChange += CupPointsChanged;

        GameManager.Instance._game._finance.OnBreakUp -= BreakUp;
        GameManager.Instance._game._finance.OnBreakUp += BreakUp;

        //重新加载游戏时 关闭其他的UI
        if (null != argument && argument.Length > 0 && (bool)argument[0]) 
        {
            UIManager.Instance.ClearAllUI();
        }

        for (int i = 0; i < _mainBtnName.Length; i++)
        {
            UIGameMainBtn ui = _mainBtnDic[_mainBtnName[i]];

            if (_mainBtnName[i] == "communication" && GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.FPS)
            {
                ui.gameObject.SetActive(false);
                continue;
            }
            ui.gameObject.SetActive(true);
        }

        base.Open(argument);

        UIManager.Instance.Command(UIOperation.Show, UIModelName.GameAdvise, UIManager.CanvasType.normal);

        _dialogEventBtn.RefreshRedPoint();

        UpdateUnreadCount();

        if (GameManager.Instance._game._emailManager.GetEmailUnreadCount() > 0)
        {
            OpenEmail();
        }
           
        Refresh();

        if (_tutorialSequence == null)
        {
            Transform tutorial = this.transform.Find("Tutorial");
            if (tutorial != null)
            {
                _tutorialSequence = tutorial.GetComponent<UITutorialSequence>();
            }
        }

        if (_tutorialSequence != null)
        {
            _tutorialSequence.StartTutorial(this.gameObject, UIManager.CanvasType.normal);
        }
    }

    void Refresh()
    {
        _dialogEventBtn.RefreshRedPoint();
        UpdateUnreadCount();

        ShowContinue(false);

        _currentCredit = _targetCredit = GameManager.Instance._game._finance.Credit;
        _currentCupPoints = _targetCupPoints = GameManager.Instance._game._finance.CupPoints;

        _myClub.ShowIcon(GameManager.Instance._game.GetPlayerClub());
        _moneyValue.text = Utility.GetMoneyWithSymbol(GameManager.Instance._game._finance.TotalMoney, GameConst.CurrencyType(), false);
        _creditValue.text = _currentCredit.ToString();
        _cupPointsValue.text = _currentCupPoints.ToString();

        OnDateChanged();
        CalculateSponsorCount();
        UpdateFinanceStatus();
        UpdateMoneyButtonColor();
    }

    public override void Close(params object[] argument)
    {
        base.Close(argument);
    }

}
