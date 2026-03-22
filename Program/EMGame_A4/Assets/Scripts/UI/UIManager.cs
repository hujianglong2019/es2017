using UnityEngine;
using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using LuaInterface;

public enum UIModelName
{
    CreateClub = 0,
    CreateTeam = 1,
    GameMain = 2,
    Calendar = 4,
    Club = 5,
    Team = 6,
    Facility = 7,
    Email = 8,
    Setting = 9,
    Login = 10,
    Pause = 11,
    SaveGames = 12,
    CompetitionDetail = 13,
    LoginLoading = 14,
    TeamMember = 15,
    Training = 16,
    TeamAI = 17,
    NextDay = 18,
    EmailContent = 21,
    PerGame = 22,
    LoadingMatch = 23,
    TeamTacticFPSManager = 24,
    TrainingPlan = 25,
    Transfer = 29,
    ContractPlayer = 30,
    ContractTransfer = 31,
    FinanceBudget = 32,
    SaveGamesLoad = 33,//和SaveGames 分开
    TeamMemberListing = 36,  
    TeamMemberSell = 37,
    ClubAI = 39,
    StartGame = 40,
    Splash = 41,
    ShowFollows = 42,
    SaveLoadProgress = 43,
    FinanceReport = 44,
    LoginMode = 45,
    UITeamMemberEdit = 46,
    UITeamEdit = 47,
    UISetPublicity = 48,
    Tutorial = 49,
    HeroSelect = 50,
    HeroBanSelect = 51,
    BanPicksiMulation = 52,
    FPSTaticEditor = 53,
    Sponser = 54,
    Cup = 55,
    MobaUIRecord = 56,
    ChampionshipJourney = 57,
    Dialog = 58,
    FinanceExpense = 59,
    TeamShowCupSponsers = 60,
    DialogEvents = 61,
    StaffDetail = 62,
    ObserverTaskPanel = 63,
    DialogSystem = 65,
    StaffCenter = 66,
    StaffRecruit = 67,
    StaffNegotiate = 68,
    TeamBuilding = 69,
    UIStaffMemberEdit = 70,
    MemberHeroPool = 71,
    TacticsDevelop = 72,
    HeroSkillResearch = 73,
    ClubCommunication = 74,
    CommunicationTrade = 75,
    CommunicationTrain = 76,
    CommunicationTrainHeroSelect = 78,
    WorkshopMods = 100,
    WorkshopModsSubmit = 101,
    NetworkWait = 102,
    BPDetial = 103,
    HeroSkillRestraint = 104,
    HeroSkillForget = 105,
    LeagueSelect = 106,
    TeamInit = 107,
    TeamSelect = 108,
    HeroUnderstandResearch = 109,
    MobaTacticSettings = 110,
    LoadMoive = 111,

    HeroSelectPick = 150,

    FacilityPeripheralBuy = 200,
    FacilityPeripheralAdd= 201,

    FinanceExpenseCredit = 300,

    Business=400,

    CommunicationMoneyItemSelect=500,
    CommunicationExpItemSelect = 501,
    CommunicationSkillItemSelect = 502,
    CommunicationNew = 550,
    CommunicationNewTrade = 551,

    FpsMapEditor = 600,
    FpsMapEditorSelect = 601,
    FpsMapTacticEditor = 602,
    FpsBanPick = 603,
    FpsMapTacticEditorSetting = 604,

    TacticsDevelopFPS = 700,
    FPSMapSkillResearch = 701,
    FPSMapSkillForget = 702,
    FPSMapKnowledgeResearch = 703,
    FpsTeamTacticVS = 704,


    GameAdvise = 800,
    TeamMemberBeforeListingOrSell = 801,
    GameSetting = 802,

    FPSTacticMananger = 900,
    FPSTacticDevelop = 901,

    BlackScreenSubtitle = 1000,
    TutoriaDialog = 1001,

    TeamRelationManager = 1100,

    WorkshopMods_Wegame = 1200,
    WorkshopModsSubmit_Wegame = 1201,

    GameNetCockpit = 1300,
    GameNetJoinRoom = 1301,

    //Career Mod
    CareerMain = 2000,
    CareerDialogue = 2001,
    CareerMap = 2002,
    CareerTrain = 2003,//NOT USE
    CareerPreMatch = 2004,
    CareerNext = 2005,
    CareerInteractHint = 2006,
    CareerTeamMember = 2007,
    CareerChampion = 2008,
    CareerHeroPool = 2009,
    CareerHeroSelect = 2010,
    CareerDialogueCustom = 2011,
    CareerNavigationBar = 2012,
    CareerStartMatch = 2013,
    CareerScreeEffect = 2014,
    CareerTrainResult = 2015,
    CareerPractice = 2016,
    CareerMatchResult = 2017,
    CareerResearch = 2018,
    CareerAllocatePoints = 2019,
    CareerResearchResult = 2020,
    CareerSkillManage = 2021,
    CareerSaveLoad = 2022,
    CareerCreatePlayer = 2023,
    CareerCreateTeam = 2024,
    CareerBag = 2025,
    CareerStore = 2026,
    CareerRelationLevelResult = 2027,
    CareerLoadingMatch = 2028,
    CareerLoadingGame = 2029,
    CareerBanPickDetail = 2030,
    CareerNPCAppointmentSingle = 2031,
    CareerLadder = 2032,
    CareerLadderResult = 2033,
    CareerTrainPlanSelect = 2034,
    CareerSNSPhone = 2035,
    CareerChapter = 2036,
    CareerSkillInfo = 2037,

    CareerTutorialSkill = 2500,
    CareerTutorialBattle = 2501,

    //WarChessUI
    WarChessOverview = 3000,

    Final = 10000,
}

public enum UIOperation
{
    Hide,
    Show,
    HideStack,
    ShowStack,
}

public class UIManager : SingletonSpawningMonoBehaviour<UIManager>
{
    public enum CanvasType
    {
        bottom,
        normal,
        top,
        fps_normal,
        fps_top,
        moba_normal,
        moba_top,
        moba_warchess,
        moba_warchess_top,
    }

    [HideInInspector]
    public Dictionary<CanvasType, RectTransform> _canvas = new Dictionary<CanvasType, RectTransform>();
    [HideInInspector]
    public Camera _uiCamera;
    [HideInInspector]
    public EventSystem _eventSystem;

    public UIBase[] _UIPrefabs;
    protected Dictionary<UIModelName, UIBase> _UIPrefabsDic;
    protected Dictionary<UIModelName, UIBase> _UIObjectsDic;

    public UIHint _uiHintPrefab;
    protected UIHint _uiHint;

    public UITips _uiTipPrefab;
    protected UITips _uiTip;

    public UIEmotionDetail _uiEmotionDetailPrefab;
    protected UIEmotionDetail _uiEmotionDetail;

    public UIMoraleDetail _uiMoraleDetailPrefab;
    protected UIMoraleDetail _uiMoraleDetail;

    public UISkillDetail _uiSkillDetailPrefab;
    protected UISkillDetail _uiSkillDetail;

    public UISkillUnderstandDetail _uiSkillUnderstandDetailPrefab;
    protected UISkillUnderstandDetail _uiSkillUnderstandDetail;

    public UIHeroDetail _uiHeroDetailPrefab;
    protected UIHeroDetail _uiHeroDetail;

    public UIHeroDetail _uiHeroUnderstandDetailPrefab;
    protected UIHeroDetail _uiHeroUnderstandDetail;

    public UITutorialWindow _uiTutorialWindowPrefab;
    protected UITutorialWindow _uiTutorialWindow;

    public UICareerBottomBar _uiCareerBottomBarPrefab;
    protected UICareerBottomBar _uiCareerBottomBar;

    protected UICareerChampionWindow _uiCareerChampionWindow;

    protected UICareerSkillWindow _uiCareerSkillWindow;

    protected UICareerItemWindow _uiCareerItemWindow;

    protected UIBlackScreen _uiBlackScreen;

    protected UICareerTeamMemberSelect _uiCareerPlayerSelect;

    public RectTransform _uiTextUnknownPrefab; //“未知”字样Text，用于快速替换选手中的未知属�?

    public List<RaycastResult> UIObjectsAtMousePosition = new List<RaycastResult>();
    private PointerEventData pointerCache;
    private List<GameObject> cacheObjectsAtMousePosition = new List<GameObject>();

    private CursorManager mCursorManager = new CursorManager();
    public CursorManager CursorManager
    {
        get { return mCursorManager; }
    }

    [HideInInspector]
    public int _careerUICount;

    //ui stack
    [HideInInspector]
    public List<UIBase> _UIList = new List<UIBase>();

    [HideInInspector]
    public List<UIBase> _UIList_Career = new List<UIBase>();

    [HideInInspector]
    public List<UIBase> _UIListTop = new List<UIBase>();

    private int _currentIndex;
    public int CurrentUIIndex
    {
        get{                
            return _currentIndex;
        }

        set
        {
            _currentIndex = value;
        }
    }
    public UIBase CurrentUI
    {
        get{
            if(_UIList!=null && _UIList.Count>0 && CurrentUIIndex > -1)
                return _UIList[CurrentUIIndex];
            return null;
        }
    }
   
    protected override void Awake()
    {
        base.Awake();

        RectTransform canvas = GameObject.Find("Canvas").gameObject.GetComponent<RectTransform>();
        _canvas.Add(CanvasType.normal, canvas);

        RectTransform canvasBottom = GameObject.Find("CanvasBottom").gameObject.GetComponent<RectTransform>();
        _canvas.Add(CanvasType.bottom, canvasBottom);

        RectTransform canvasTop = GameObject.Find("CanvasTop").gameObject.GetComponent<RectTransform>();
        _canvas.Add(CanvasType.top, canvasTop);

        _uiCamera = GameObject.FindGameObjectWithTag("UICamera").gameObject.GetComponent<Camera>();
        _eventSystem = GameObject.Find("EventSystem").gameObject.GetComponent<EventSystem>();

        _UIObjectsDic = new Dictionary<UIModelName, UIBase>();

        _UIList = new List<UIBase>();

        _UIPrefabsDic = new Dictionary<UIModelName, UIBase>();
        foreach (var ui in _UIPrefabs)
        {
            if (ui != null)
            {
                if (_UIPrefabsDic.ContainsKey(ui._modleName))
                {
                    Debug.LogError(ui.name + ":" + ui._modleName + "has exist!");
                }
                else
                {
                    _UIPrefabsDic.Add(ui._modleName, ui);
                }
            }   
        }

        this.mCursorManager.Start();
    }

    //private void Start()
    //{
    //    foreach (var ui in _UIPrefabsDic)
    //    {
    //        if (ui.Value != null)
    //        {
    //            UIBase UI = GetUI(ui.Value._modleName);
    //            UI.gameObject.SetActive(true);
    //            UI.GetComponent<RectTransform>().SetParent(UI._canvas, false);
    //            UI.GetComponent<RectTransform>().SetAsLastSibling();
    //            UI.gameObject.SetActive(false);
    //        }
    //    }
    //}

    void Update()
    {
#if UNITY_EDITOR
        if(Input.GetKeyDown(KeyCode.N))
        {
            //List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();
            //for (int i = 0; i < 3; i++)
            //    data.Add(new UICareerDialogueCustom.DialogData() { _type = UICareerDialogueCustom.DialogDataType.Subtitles, _content = Mathf.Pow(10, (i * i)).ToString() });
            //data.Add(new UICareerDialogueCustom.DialogData()
            //{
            //    _type = UICareerDialogueCustom.DialogDataType.MultipleChoice,
            //    _choices = new List<string>() { "Selection 1", "Selection 2" },
            //    _choiceEffect = new List<List<CfgCareerAction>>() { new List<CfgCareerAction>() { new CfgCareerAction() { _type = CareerActionType.ChangeScene, _scene = 2} } ,
            //new List<CfgCareerAction>() { new CfgCareerAction() { _type = CareerActionType.NextTime} } }
            //});
            //UICareerDialogueCustom.Show(data, null);

            //Command(UIOperation.Show, UIModelName.CareerHeroSelect, CanvasType.top, GameManager.Instance._careerGame._player, UICareerHeroSelectPanel.SelectType.Pick);
            //Command(UIOperation.Show, UIModelName.CareerResearch, CanvasType.top);
            //Command(UIOperation.Show, UIModelName.CareerSaveLoad, CanvasType.top,"Save");
            //Command(UIOperation.Show, UIModelName.CareerResearch, CanvasType.top);
            //Command(UIOperation.Show, UIModelName.CareerResearch, CanvasType.top);
            //Command(UIOperation.Show, UIModelName.CareerSaveLoad, CanvasType.top,"Save");
            //Command(UIOperation.Show, UIModelName.CareerCreatePlayer, CanvasType.normal);
            //Command(UIOperation.Show, UIModelName.CareerCreatePlayer, UIManager.CanvasType.normal);
            //Command(UIOperation.Show, UIModelName.CareerStore, CanvasType.top, EMCareerStoreType.Cinema, true);
            //GameManager.Instance._careerGame._player.AddRelationLevel(18);
            //Command(UIOperation.Show, UIModelName.CareerRelationLevelResult, CanvasType.top, 18);
            //Command(UIOperation.Show, UIModelName.CareerResearch, CanvasType.top);

            //Command(UIOperation.Show, UIModelName.CareerLadder, CanvasType.top);
            //UnityEngine.SceneManagement.SceneManager.LoadScene("SimMOBABattle", UnityEngine.SceneManagement.LoadSceneMode.Additive);

            //GameManager.Instance._careerGame.AddSNSNotice("1111", 1500);
            //GameManager.Instance._careerGame.AddSNSNoticeLevel(1, true);
            //Command(UIOperation.Show, UIModelName.CareerSNSPhone, CanvasType.normal);
            //Command(UIOperation.Show, UIModelName.CareerTutorialSkill, CanvasType.normal);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            Command(UIOperation.Show, UIModelName.CareerSaveLoad, CanvasType.top, "Save");
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            //Command(UIOperation.Show, UIModelName.CareerRelationLevelResult, CanvasType.top, 18);
            //Command(UIOperation.Show, UIModelName.CareerBag, CanvasType.top);
            //Command(UIOperation.Show, UIModelName.CareerSaveLoad, CanvasType.top, "Save");
            //EMCareerActionManager.TakeAction(new CfgCareerAction()
            //{
            //    _type = CareerActionType.TeamGetItem,
            //    _teamItem = new CfgCareerItem()
            //    {
            //        _type = CareerItemType.Buff,
            //        _buff = new CfgCareerItemBuff() { _type = CfgCareerItemBuff.Type.ExpValue, _timeType = CfgCareerItemBuff.TimeType.Day, _time = 1, _param = 5 }
            //    }
            //});
        }

        //if (Input.GetKeyDown(KeyCode.Z))
        //{
        //    ShowRelationEffect(CareerItemRelationEffect.Small);
        //}
        //if (Input.GetKeyDown(KeyCode.X))
        //{
        //    ShowRelationEffect(CareerItemRelationEffect.Middle);
        //}
        //if (Input.GetKeyDown(KeyCode.C))
        //{
        //    ShowRelationEffect(CareerItemRelationEffect.Big);
        //}

        if(Input.GetKeyDown(KeyCode.End))
        {
            if(GameManager.Instance.IsCarrerGameExist)
            {
                GameManager.Instance._careerGame.Continue();
            }
        }
#endif

        if (GameManager.Instance.IsCarrerGameExist)
        {
            if (_UIObjectsDic.ContainsKey(UIModelName.CareerDialogue) && _UIObjectsDic[UIModelName.CareerDialogue].gameObject.activeSelf && _UIObjectsDic[UIModelName.CareerDialogue]._canvasType == CanvasType.normal)
            {
                UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerMain, UIManager.CanvasType.normal);
            }
            else if (_UIObjectsDic.ContainsKey(UIModelName.CareerDialogueCustom) && null != _UIObjectsDic[UIModelName.CareerDialogueCustom] && _UIObjectsDic[UIModelName.CareerDialogueCustom].gameObject.activeSelf && _UIObjectsDic[UIModelName.CareerDialogueCustom]._canvasType == CanvasType.normal)
            {
                UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerMain, UIManager.CanvasType.normal);
            }
            else if (_UIListTop.Count > 0)
            {
                UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerMain, UIManager.CanvasType.normal);
            }
            else if (MobaGame.Exists)
            {
                UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerMain, UIManager.CanvasType.normal);
            }
            else if(EMMobaWarChessManager.Exists)
            {
                UIManager.Instance.Command(UIOperation.Hide, UIModelName.CareerMain, UIManager.CanvasType.normal);
            }
            else if (_UIListTop.Count == 0 && _UIList_Career.Count == 0 && !MobaGame.Exists)
            {
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerMain, UIManager.CanvasType.normal);
            }
            else if(_UIListTop.Count  == 0 && _UIList_Career.Count == 0 && !MobaGame.Exists)
            {
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerMain, UIManager.CanvasType.normal);
            }
        }
           

        if (_UIList.Count>0 && CurrentUIIndex!=-1)
        {
            UIManager.Instance.SetBackground(UIManager.CanvasType.bottom, UIBackground.Type.Scene);
        }
        else
        {
            UIManager.Instance.SetBackground(UIManager.CanvasType.bottom, UIBackground.Type.None);
        }

        if(_UIListTop.Count>0)
        {
            UIManager.Instance.SetBackground(UIManager.CanvasType.normal, UIBackground.Type.Scene);
        }
        else
        {
            UIManager.Instance.SetBackground(UIManager.CanvasType.normal, UIBackground.Type.None);
        }

        //检�?? ESC 按键
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            #region Club ESC function
            if (GameManager.Instance._gameMode == GameMode.Club)
            {
                if (null != _uiTutorialWindow && _uiTutorialWindow.gameObject.activeSelf)
                    return;

                if (GameManager.Instance._fpsMapEdit)
                {
                    if (_UIListTop.Count > 0)
                    {
                        for (int i = _UIListTop.Count - 1; i >= 0; i--)
                        {
                            Command(UIOperation.Hide, _UIListTop[i]._modleName, _UIListTop[i]._canvasType);
                        }
                    }
                    else
                    {
                        Command(UIOperation.Show, UIModelName.Setting, CanvasType.top);
                    }
                    return;
                }

                if (_UIObjectsDic.ContainsKey(UIModelName.LoginLoading) && GetUI(UIModelName.LoginLoading, CanvasType.normal).gameObject.activeSelf)
                {

                }
                else if (_UIObjectsDic.ContainsKey(UIModelName.LeagueSelect) && GetUI(UIModelName.LeagueSelect, CanvasType.top).gameObject.activeSelf)
                {

                }
                else if (_UIObjectsDic.ContainsKey(UIModelName.TeamInit) && GetUI(UIModelName.TeamInit, CanvasType.top).gameObject.activeSelf)
                {

                }
                else if (_UIObjectsDic.ContainsKey(UIModelName.Tutorial) && GetUI(UIModelName.Tutorial, CanvasType.top).gameObject.activeSelf)
                {

                }
                else
                {
                    if (_UIListTop.Count > 0)
                    {
                        for (int i = _UIListTop.Count - 1; i >= 0; i--)
                        {
                            if (_UIListTop[i] is UINextDay)
                            {
                                (_UIListTop[i] as UINextDay).OnClickManager();
                            }
                            else if (_UIListTop[i] is UIGameMain)
                            {
                                Command(UIOperation.Show, _UIListTop[i]._modleName, CanvasType.normal);
                            }
                            else
                            {
                                Command(UIOperation.Hide, _UIListTop[i]._modleName, _UIListTop[i]._canvasType);
                            }
                        }
                    }
                    else
                    {
                        if (_UIObjectsDic.ContainsKey(UIModelName.GameMain) && _UIObjectsDic[UIModelName.GameMain].gameObject.activeSelf)
                            Command(UIOperation.Show, UIModelName.Pause, CanvasType.top);
                    }
                }
            }
            #endregion
            else if (GameManager.Instance.IsCarrerGameExist)
            {
                #region Career ESC function
                if (_UIObjectsDic.ContainsKey(UIModelName.CareerDialogue) && _UIObjectsDic[UIModelName.CareerDialogue].gameObject.activeSelf && _UIObjectsDic[UIModelName.CareerDialogue]._canvasType == CanvasType.normal && _UIListTop.Count == 0)
                {

                }
                else if (_UIObjectsDic.ContainsKey(UIModelName.CareerDialogueCustom) && _UIObjectsDic[UIModelName.CareerDialogueCustom].gameObject.activeSelf && _UIObjectsDic[UIModelName.CareerDialogueCustom]._canvasType == CanvasType.normal && _UIListTop.Count == 0)
                {

                }else if(_UIObjectsDic.ContainsKey(UIModelName.Tutorial) && _UIObjectsDic[UIModelName.Tutorial].gameObject.activeSelf)// && (_UIObjectsDic[UIModelName.Tutorial] as UITutorial)._canvas)
                {

                }
                else
                {
                    if (_UIListTop.Count > 0)
                    {
                        if(_UIListTop[_UIListTop.Count - 1] is UICareerBase && !((UICareerBase)_UIListTop[_UIListTop.Count - 1])._closeByESC)
                        {

                        }
                        else
                        {
                            if (_UIListTop[_UIListTop.Count - 1] is UICareerHeroSelect && (((UICareerHeroSelect)_UIListTop[_UIListTop.Count - 1])._selectType == UICareerHeroSelectPanel.SelectType.Train || ((UICareerHeroSelect)_UIListTop[_UIListTop.Count - 1])._selectType == UICareerHeroSelectPanel.SelectType.Ladder))
                            {

                            }
                            else
                            {
                                Command(UIOperation.Hide, _UIListTop[_UIListTop.Count - 1]._modleName, _UIListTop[_UIListTop.Count - 1]._canvasType);
                            }
                        }
                        //if (_UIListTop.Count - 2 > 0)
                        //    _UIListTop[_UIListTop.Count - 2].Reopen();
                    }
                    else
                    {
                        if (_UIObjectsDic.ContainsKey(UIModelName.CareerMain) && _UIObjectsDic[UIModelName.CareerMain].gameObject.activeSelf)
                        {
                            if (GameManager.Instance._careerGame.DayIndex <= 1)
                                return;

                            Command(UIOperation.Show, UIModelName.CareerNavigationBar, CanvasType.top);
                        } 
                    }
                }
            }
            #endregion
        }

        this.UpdateUIObjectsAtMousePosition();
        this.mCursorManager.Update();
    }

    void UpdateUIObjectsAtMousePosition()
    {
        if (this.pointerCache == null)
        {
            this.pointerCache = new PointerEventData(EventSystem.current);
        }
        this.pointerCache.Reset();
        this.pointerCache.position = Input.mousePosition;
        this.UIObjectsAtMousePosition.Clear();

        if(EventSystem.current!=null)
            EventSystem.current.RaycastAll(this.pointerCache, this.UIObjectsAtMousePosition);

        this.cacheObjectsAtMousePosition.Clear();
        this.cacheObjectsAtMousePosition.Capacity = this.UIObjectsAtMousePosition.Count;
        for (int i = 0; i < this.UIObjectsAtMousePosition.Count; i++)
        {
            this.cacheObjectsAtMousePosition.Add(this.UIObjectsAtMousePosition[i].gameObject);
        }
    }

    public bool IsObjectAtMousePosition(GameObject inObject)
    {
        return this.cacheObjectsAtMousePosition.Contains(inObject);
    }

    public void ClearStackUI()
    {
        for(int i=_UIList.Count-1;i>=0;i--)
        {
            _UIList[i].Close();
        }

        _UIList.Clear();

        for (int i = _UIList_Career.Count - 1; i >= 0; i--)
        {
            _UIList_Career[i].Close();
        }

        _UIList_Career.Clear();
    }

    public void ClearAllUI()
    {
        HideBlackScreen();
        ClearStackUI();

        List<UIBase> uis = new List<UIBase>();
        foreach(var item in _UIObjectsDic)
        {
            uis.Add(item.Value);
        }

        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            for (int i = 0; i < uis.Count; i++)
            {
                if (uis[i] != null && uis[i].gameObject.activeSelf)
                    Command(UIOperation.Hide, uis[i]._modleName, uis[i]._canvasType);
            }
        }
        else
        {
            for (int i = 0; i < uis.Count; i++)
            {
                if (uis[i] != null && uis[i].gameObject.activeSelf)
                    Command(UIOperation.Hide, uis[i]._modleName, uis[i]._canvasType);
            }
        }
    }

    public void Command(UIOperation op, UIModelName uiName, CanvasType canvasType, params object[] argument)
    {
        switch (op)
        {
            case UIOperation.Hide:

                UIBase hideUI = GetUI(uiName, canvasType);
                if (hideUI == null)
                    return;

                if (GameManager.Instance.IsCarrerGameExist && canvasType == CanvasType.normal)
                {
                    if (_UIList_Career.Contains(hideUI))
                    {
                        _UIList_Career.Remove(hideUI);
                    }
                }

                if (_UIListTop.Contains(hideUI))
                {
                    _UIListTop.Remove(hideUI);    
                }

                hideUI.Close(argument);

                if (canvasType == CanvasType.top)
                {
                    if (_UIListTop.Count > 0)
                    {
                        _UIListTop[_UIListTop.Count - 1].SetCanvas(CanvasType.top, GetCanvas(CanvasType.top));
                        _UIListTop[_UIListTop.Count - 1].Reopen();
                    }
                }

                break;

            case UIOperation.Show:

                UIBase showUI = GetUI(uiName, canvasType);
                if (showUI == null)
                    return;

                showUI.GetComponent<RectTransform>().SetAsLastSibling();

                if(GameManager.Instance.IsCarrerGameExist && canvasType == CanvasType.normal && uiName != UIModelName.Tutorial)
                {
                    if (!_UIList_Career.Contains(showUI))
                        _UIList_Career.Add(showUI);
                }

                if(canvasType == CanvasType.top)
                {
                    if (uiName == UIModelName.Tutorial && GameManager.Instance._gameMode == GameMode.Career)
                    {

                    }
                    else
                    {
                        if (_UIListTop.Contains(showUI))
                        {
                            _UIListTop.Remove(showUI);
                        }

                        for (int i = 0; i < _UIListTop.Count; i++)
                        {
                            _UIListTop[i].SetCanvas(CanvasType.normal, GetCanvas(CanvasType.normal));
                            _UIListTop[i].Reopen();
                            _UIListTop[i].Hide();
                        }
                    }

                    _UIListTop.Add(showUI);
                }

                showUI.Open(argument);

                break;

            case UIOperation.HideStack:
               
                //从当前列表中移走，并显示前一个界�??
                //同一个窗口不在重复消�??
                if (CurrentUI != null && !CurrentUI.IsSameUI(uiName))
                    return;

                if(CurrentUI==null)
                    return;

                CurrentUI.Close(argument);
                _UIList.RemoveAt(CurrentUIIndex);

                CurrentUIIndex--;
                if(CurrentUIIndex >= 0)
                {
                    _UIList[CurrentUIIndex].Reopen();
                }


                if (CurrentUIIndex < 0)
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.GameAdvise, UIManager.CanvasType.normal);
                else UIManager.Instance.Command(UIOperation.Hide, UIModelName.GameAdvise, UIManager.CanvasType.normal);

                break;

            case UIOperation.ShowStack:

                //同一个窗口不在重复打开
                if (CurrentUI != null && CurrentUI.IsSameUI(uiName))
                {
                    CurrentUI.Open(argument);
                    return;
                }
                   
                showUI = GetUI(uiName, canvasType);

                if (showUI == null)
                    return;

                showUI.GetComponent<RectTransform>().SetAsLastSibling();
                showUI.Open(argument);

                if (CurrentUI != null && !CurrentUI.IsSameUI(uiName) && CurrentUI._modleName != UIModelName.TeamMember)
                {
                    CurrentUI.Close(null);
                }

                //移除当前栈中的在新界面之前的UI
                if (_UIList.Count>0)
                {
                    for (int i = CurrentUIIndex + 1 ; i < _UIList.Count;)
                    {
                        _UIList.RemoveAt(i);
                    }
                }

                _UIList.Add(showUI);
                CurrentUIIndex = _UIList.Count-1;


                if (CurrentUIIndex < 0)
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.GameAdvise, UIManager.CanvasType.normal);
                else UIManager.Instance.Command(UIOperation.Hide, UIModelName.GameAdvise, UIManager.CanvasType.normal);

                break;

            default:
                break;
        }



        /*   if (FacilityManager.Exists)
           {
               bool showUI = false;

               foreach (var vlaue in _allUIObejects)
               {
                   if (vlaue.Key != UIModelName.GameMain && vlaue.Key != UIModelName.TeamMember)
                   {
                       if (vlaue.Value.obj!=null && vlaue.Value.obj.activeSelf == true)
                       {
                           showUI = true;
                           break;
                       }
                   }
               }

               FacilityManager.Instance.ShowUI(showUI);

           }*/
    }

    public void SetBackground(CanvasType canvasType, UIBackground.Type type )
    {
        if (!_canvas.ContainsKey(canvasType))
            return;

        UIBackground backgroud = _canvas[canvasType].GetComponent<UIBackground>();
        if (backgroud != null)
        {
            backgroud.SetBackground(type);
        }
    }

    public void SetupCanvasCamera(Canvas inCanvas)
    {
        inCanvas.renderMode = RenderMode.ScreenSpaceCamera;
        inCanvas.worldCamera = this._uiCamera;
    }

    public UIBase GetUI(UIModelName uiName, CanvasType canvasType = CanvasType.normal)
    {
        UIBase ui = null;
        if (_UIObjectsDic.ContainsKey(uiName) && _UIObjectsDic[uiName]!=null)
        {
            ui = _UIObjectsDic[uiName];
        }
        else
        {
            if(_UIPrefabsDic.ContainsKey(uiName))
            {
                ui = GameObject.Instantiate(_UIPrefabsDic[uiName]).gameObject.GetComponent<UIBase>();
                ui.name = uiName.ToString();
                ui.GetComponent<RectTransform>().localScale = _UIPrefabsDic[uiName].GetComponent<RectTransform>().localScale;
                ui.GetComponent<RectTransform>().sizeDelta = _UIPrefabsDic[uiName].GetComponent<RectTransform>().sizeDelta;

                if (_UIObjectsDic.ContainsKey(uiName))
                    _UIObjectsDic[uiName] = ui;
                else _UIObjectsDic.Add(uiName, ui);
                Utility.SetActive(ui.gameObject,false);
            }
        }

        if (ui == null)
            return null;

        RectTransform canvas = GetCanvas(canvasType);
        if (canvas == null)
            return null;
        ui.SetCanvas(canvasType,canvas);

        return ui;
    }

    public RectTransform GetCanvas(CanvasType canvasType)
    {
        if (canvasType == CanvasType.normal)
            return _canvas[canvasType];
        else if (canvasType == CanvasType.top)
            return _canvas[canvasType];
        else if (canvasType == CanvasType.fps_normal)
        {
            if(!_canvas.ContainsKey(canvasType))
            {
                GameObject canvas = GameObject.FindGameObjectWithTag("fps_normal_canvas");
                if (canvas != null)
                {
                    _canvas.Add(canvasType, canvas.GetComponent<RectTransform>());
                    return _canvas[canvasType];
                }
            }
            if (_canvas.ContainsKey(canvasType))
                return _canvas[canvasType];
        }
        else if (canvasType == CanvasType.fps_top)
        {
            if (!_canvas.ContainsKey(canvasType) || _canvas[canvasType] == null)
            {
                GameObject canvas = GameObject.FindGameObjectWithTag("fps_top_canvas");
                if (canvas != null)
                {
                    _canvas[canvasType] = canvas.GetComponent<RectTransform>();
                    return _canvas[canvasType];
                }
            }

            if(_canvas.ContainsKey(canvasType))
                return _canvas[canvasType];
        }
        else if (canvasType == CanvasType.moba_top)
        {
            if (!_canvas.ContainsKey(canvasType) || _canvas[canvasType] == null)
            {
                GameObject canvas = GameObject.FindGameObjectWithTag("moba_top_canvas");
                if (canvas != null)
                {
                    _canvas[canvasType] = canvas.GetComponent<RectTransform>();
                    return _canvas[canvasType];
                }
            }

            if (_canvas.ContainsKey(canvasType))
                return _canvas[canvasType];
        }
        else if(canvasType == CanvasType.moba_warchess)
        {
            if (!_canvas.ContainsKey(canvasType) || _canvas[canvasType] == null)
            {
                GameObject canvas = GameObject.FindGameObjectWithTag("moba_warchess_canvas");
                if (canvas != null)
                {
                    _canvas[canvasType] = canvas.GetComponent<RectTransform>();
                    return _canvas[canvasType];
                }
            }

            if (_canvas.ContainsKey(canvasType))
                return _canvas[canvasType];
        }
        else if (canvasType == CanvasType.moba_warchess_top)
        {
            if (!_canvas.ContainsKey(canvasType) || _canvas[canvasType] == null)
            {
                GameObject canvas = GameObject.FindGameObjectWithTag("moba_warchess_canvas_top");
                if (canvas != null)
                {
                    _canvas[canvasType] = canvas.GetComponent<RectTransform>();
                    return _canvas[canvasType];
                }
            }

            if (_canvas.ContainsKey(canvasType))
                return _canvas[canvasType];
        }

        if (_canvas.ContainsKey(canvasType))
            return _canvas[canvasType];

        return null;
    }

    public bool UIExists(UIModelName ui)
    {
        return _UIObjectsDic.ContainsKey(ui);
    }

    public void RefreshActiveUI()
    {
        List<UIBase> activedUI = new List<UIBase>();
        foreach(var ui in _UIObjectsDic)
        {
            if(ui.Value == null)
            {
#if UNITY_EDITOR
                Debug.LogWarning("RefreshActiveUI _UIObjectsDic have null." + ui.Key.ToString());
#endif
                continue;
            }

            if(ui.Value.gameObject.activeSelf)
            {
                activedUI.Add(ui.Value);
            }
        }

        for (int i = 0; i < _UIList.Count; i++)
        {
            if(_UIList[i].gameObject.activeSelf && !activedUI.Contains(_UIList[i]))
            {
                activedUI.Add(_UIList[i]);
            }
        }

        for (int i = 0; i < activedUI.Count; i++)
        {
            activedUI[i].Reopen();
        }
        activedUI.Clear();
    }

    public void ResetUIFromMoba()
    {
        foreach (var ui in _UIObjectsDic)
        {
            if (null == ui.Value)
                continue;

            if(ui.Value._canvasType.ToString().Contains("moba"))
            {
                ui.Value.SetCanvas(CanvasType.normal, _canvas[CanvasType.normal]);
                Utility.SetParent(ui.Value.transform, _canvas[CanvasType.normal]);
            }
        }

        ResetCareerSkillWindow();
    }

    public bool CheckGuiRaycastObjects(CanvasType canvasType)
    {
        PointerEventData eventData = new PointerEventData(_eventSystem);
        eventData.pressPosition = Input.mousePosition;
        eventData.position = Input.mousePosition;

        List<RaycastResult> list = new List<RaycastResult>();
        GetCanvas(canvasType).GetComponent<BaseRaycaster>().Raycast(eventData, list);
        //Debug.Log(list.Count);
        return list.Count > 0;
    }

    #region UI Navigate

    public void Last()
    {
        if(CurrentUIIndex>=0 && CurrentUIIndex< _UIList.Count)
        {
            //关闭当前，打开前一�??
            if (CurrentUI != null)
            {
                CurrentUI.Close(null);
            }

            CurrentUIIndex--;

            if (CurrentUI != null)
            {
                CurrentUI.Reopen();
            }

            if(CurrentUIIndex < 0)
            {

            }
        }
    }

    public void Next()
    {
        if (CurrentUIIndex >= -1 && CurrentUIIndex < _UIList.Count-1)
        {
            //关闭当前，打开下一�??
            if (CurrentUI != null)
            {
                CurrentUI.Close(null);
            }

            CurrentUIIndex++;

            if (CurrentUI != null)
            {
                CurrentUI.Reopen();
            }

            if (CurrentUIIndex >= 0)
            {

            }
        }
    }

    #endregion

    #region hint tip
    public void ShowHint(string content, GameObject obj)
    {
        if (_uiHint == null)
        {
            _uiHint = GameObject.Instantiate(_uiHintPrefab).gameObject.GetComponent<UIHint>();
            Utility.SetActive(_uiHint.gameObject,false);
        }

        Canvas canvas = obj.GetComponentInParent<Canvas>();
        if (canvas == null)
            return;

        _uiHint.GetComponent<RectTransform>().SetParent(canvas.transform, false);
        _uiHint.GetComponent<RectTransform>().SetAsLastSibling();
        _uiHint.GetComponent<RectTransform>().localScale = _uiHintPrefab.GetComponent<RectTransform>().localScale;
        _uiHint.GetComponent<RectTransform>().sizeDelta = _uiHintPrefab.GetComponent<RectTransform>().sizeDelta;
        _uiHint._camera = canvas.worldCamera;
        Utility.SetActive(_uiHint.gameObject,false);

        if (content == "")
        {
            Utility.SetActive(_uiHint.gameObject,false);
            return;
        }

        _uiHint.GetComponent<RectTransform>().SetAsLastSibling();
        _uiHint.Show(content, obj);
        Utility.SetActive(_uiHint.gameObject,true);
    }

    public void ShowTip(LuaManager.UITipsStruct tip, GameObject obj)
    {
        if (_uiTip == null)
        {
            _uiTip = GameObject.Instantiate(_uiTipPrefab).gameObject.GetComponent<UITips>();
            Utility.SetActive(_uiTip.gameObject,false);
        }

        Canvas canvas = obj.GetComponentInParent<Canvas>();
        if (canvas == null)
            return;

        _uiTip.GetComponent<RectTransform>().SetParent(canvas.transform, false);
        _uiTip.GetComponent<RectTransform>().SetAsLastSibling();
        _uiTip.GetComponent<RectTransform>().localScale = _uiTipPrefab.GetComponent<RectTransform>().localScale;
        _uiTip.GetComponent<RectTransform>().sizeDelta = _uiTipPrefab.GetComponent<RectTransform>().sizeDelta;
        _uiTip._camera = canvas.worldCamera;

        if (tip == null)
        {
            Utility.SetActive(_uiTip.gameObject,false);
            return;
        }
        _uiTip.GetComponent<RectTransform>().SetAsLastSibling();
        _uiTip.Show(tip, obj);
        Utility.SetActive(_uiTip.gameObject,true);
    }

    public void ShowEmotionHint(EMTeamMember member, RectTransform target, Sprite icon, string text)
    {
        if(null == _uiEmotionDetail)
        {
            _uiEmotionDetail = Instantiate(_uiEmotionDetailPrefab);
            _uiEmotionDetail.transform.SetParent(GetCanvas(CanvasType.normal));
            _uiEmotionDetail.transform.localScale = Vector3.one;
            _uiEmotionDetail.transform.localPosition = Vector3.zero;
        }

        _uiEmotionDetail.Show(member, target, icon, text);
        Utility.SetActive(_uiEmotionDetail.gameObject, true);
    }

    public void HideEmotionHint()
    {
        if(null != _uiEmotionDetail)
            Utility.SetActive(_uiEmotionDetail.gameObject, false);
    }

    public void ShowMoraleHint(EMTeamMember member, RectTransform target)
    {
        if (null == _uiMoraleDetail)
        {
            _uiMoraleDetail = Instantiate(_uiMoraleDetailPrefab);
            _uiMoraleDetail.transform.SetParent(GetCanvas(CanvasType.normal));
            _uiMoraleDetail.transform.localScale = Vector3.one;
            _uiMoraleDetail.transform.localPosition = Vector3.zero;
        }

        _uiMoraleDetail.Show(member, target);
        Utility.SetActive(_uiMoraleDetail.gameObject, true);
    }

    public void HideMoraleHint()
    {
        if (null != _uiMoraleDetail)
            Utility.SetActive(_uiMoraleDetail.gameObject, false);
    }

    public void ShowSkillHint(EMTeamMember.MemberSkill skill, RectTransform target)
    {
        if(null == _uiSkillDetail)
        {
            _uiSkillDetail = Instantiate(_uiSkillDetailPrefab);
            _uiSkillDetail.transform.SetParent(GetCanvas(CanvasType.normal));
            _uiSkillDetail.transform.localScale = Vector3.one;
            _uiSkillDetail.transform.localPosition = Vector3.zero;
        }

        _uiSkillDetail.Show(skill, target);
        Utility.SetActive(_uiSkillDetail.gameObject, true);
    }

    public void HideSkillHint()
    {
        if(null != _uiSkillDetail)
            Utility.SetActive(_uiSkillDetail.gameObject, false);
    }

    public void ShowSkillUnderstandHint(EMTeamMember.MemberSkillItem skill, RectTransform target)
    {
        if (null == _uiSkillUnderstandDetail)
        {
            _uiSkillUnderstandDetail = Instantiate(_uiSkillUnderstandDetailPrefab);
            _uiSkillUnderstandDetail.transform.SetParent(GetCanvas(CanvasType.normal));
            _uiSkillUnderstandDetail.transform.localScale = Vector3.one;
            _uiSkillUnderstandDetail.transform.localPosition = Vector3.zero;
        }

        _uiSkillUnderstandDetail.Show(skill, target);
        Utility.SetActive(_uiSkillUnderstandDetail.gameObject, true);
    }

    public void HideSkillUnderstandHint()
    {
        if (null != _uiSkillUnderstandDetail)
            Utility.SetActive(_uiSkillUnderstandDetail.gameObject, false);
    }

    public void ShowHeroHint(EMTeamMember member, int heroID, RectTransform target)
    {
        if (null == _uiHeroDetail)
        {
            _uiHeroDetail = Instantiate(_uiHeroDetailPrefab);
            _uiHeroDetail.transform.SetParent(GetCanvas(CanvasType.normal));
            _uiHeroDetail.transform.localScale = Vector3.one;
            _uiHeroDetail.transform.localPosition = Vector3.zero;
        }

        _uiHeroDetail.Show(member, heroID, target);
        Utility.SetActive(_uiHeroDetail.gameObject, true);
    }

    public void HideHeroHint()
    {
        if (null != _uiHeroDetail)
            Utility.SetActive(_uiHeroDetail.gameObject, false);
    }

    public void ShowHeroUnderstandHint(EMTeamMember member, int heroID, RectTransform target)
    {
        if (null == _uiHeroUnderstandDetail)
        {
            _uiHeroUnderstandDetail = Instantiate(_uiHeroUnderstandDetailPrefab);
            _uiHeroUnderstandDetail.transform.SetParent(GetCanvas(CanvasType.normal));
            _uiHeroUnderstandDetail.transform.localScale = Vector3.one;
            _uiHeroUnderstandDetail.transform.localPosition = Vector3.zero;
        }

        _uiHeroUnderstandDetail.Show(member, heroID, target);
        Utility.SetActive(_uiHeroUnderstandDetail.gameObject, true);
    }

    public void HideHeroUnderstandHint()
    {
        if (null != _uiHeroUnderstandDetail)
            Utility.SetActive(_uiHeroUnderstandDetail.gameObject, false);
    }
    #endregion

    #region Text Unknown
    public RectTransform GenerateTextUnknown(RectTransform target)
    {
        RectTransform text = Instantiate(_uiTextUnknownPrefab);
        text.SetParent(target.parent);
        text.localScale = Vector3.one;
        text.anchorMin = target.anchorMin;
        text.anchorMax = target.anchorMax;
        text.pivot = target.pivot;
        text.anchoredPosition = target.anchoredPosition;
        text.sizeDelta = new Vector2(target.sizeDelta.x, 20);

        return text;
    }
    #endregion

    #region Career 

    public void ShowCareerBottomBar(UICareerBase careUI, bool showBack)
    {
        if(null == _uiCareerBottomBar)
        {
            _uiCareerBottomBar = Instantiate(_uiCareerBottomBarPrefab);
            _uiCareerBottomBar.transform.SetParent(GetCanvas(CanvasType.normal));
            _uiCareerBottomBar.transform.localScale = Vector3.one;
            _uiCareerBottomBar.transform.localPosition = Vector3.zero;
        }

        _uiCareerBottomBar.GetComponent<RectTransform>().SetParent(careUI.transform, false);
        _uiCareerBottomBar.GetComponent<RectTransform>().SetAsLastSibling();

        _uiCareerBottomBar.Show(showBack);
    }

    public void HideCareerBottomBar()
    {
        if (null != _uiCareerBottomBar)
            _uiCareerBottomBar.Hide();
    }

    public void ShowCareerChampionWindow(uint hero, RectTransform target)
    {
        if(null == _uiCareerChampionWindow)
        {
            _uiCareerChampionWindow = Instantiate(Resources.Load<UICareerChampionWindow>("UIPrefabs/Career/Champion/UICareerChampionWindow"));
            Utility.SetParent(_uiCareerChampionWindow.transform, GetCanvas(CanvasType.top));
        }

        _uiCareerChampionWindow.Show(hero, target);
        Utility.SetActive(_uiCareerChampionWindow.gameObject, true);
    }

    public void HideCareerChampionWindow()
    {
        if (null != _uiCareerChampionWindow)
        {
            Utility.SetActive(_uiCareerChampionWindow.gameObject, false);
        }
    }

    public void ResetCareerSkillWindow()
    {
        if (null != _uiCareerSkillWindow)
        {
            Destroy(_uiCareerSkillWindow);
        }
    }

    public void ShowCareerSkillWindow(uint skill, RectTransform target, CanvasType canvas)
    {
        if(null == _uiCareerSkillWindow)
        {
            _uiCareerSkillWindow = Instantiate(Resources.Load<UICareerSkillWindow>("UIPrefabs/Career/Skill/UICareerSkillWindow"));
            Utility.SetParent(_uiCareerSkillWindow.transform, GetCanvas(canvas));
        }

        _uiCareerSkillWindow.Show(skill, target, canvas);
        Utility.SetActive(_uiCareerSkillWindow.gameObject, true);
    }

    public void ShowCareerSkillWindow(EMTeamMember.MemberSkill skill, RectTransform target, CanvasType canvas)
    {
        if (null == _uiCareerSkillWindow)
        {
            _uiCareerSkillWindow = Instantiate(Resources.Load<UICareerSkillWindow>("UIPrefabs/Career/Skill/UICareerSkillWindow"));
            Utility.SetParent(_uiCareerSkillWindow.transform, GetCanvas(canvas));
        }

        _uiCareerSkillWindow.Show(skill, target, canvas);
        Utility.SetActive(_uiCareerSkillWindow.gameObject, true);
    }

    public void HideCareerSkillWindow()
    {
        if(null != _uiCareerSkillWindow)
            Utility.SetActive(_uiCareerSkillWindow.gameObject, false);
    }

    public void ShowCareerItemWindow(CfgCareerItem item, RectTransform target, CanvasType canvas)
    {
        if (null == _uiCareerItemWindow)
        {
            _uiCareerItemWindow = Instantiate(Resources.Load<UICareerItemWindow>("UIPrefabs/Career/StoreBag/UICareerItemWindow"));
            Utility.SetParent(_uiCareerItemWindow.transform, GetCanvas(canvas));
        }

        _uiCareerItemWindow.Show(item, target, canvas);
        Utility.SetActive(_uiCareerItemWindow.gameObject, true);
    }

    public void HideCareerItemWindow()
    {
        if (null != _uiCareerItemWindow)
            Utility.SetActive(_uiCareerItemWindow.gameObject, false);
    }

    public UICareerTeamMemberSelect GetareerPlayerSelect()
    {
        if(null == _uiCareerPlayerSelect)
        {
            _uiCareerPlayerSelect = Instantiate(Resources.Load<UICareerTeamMemberSelect>("UIPrefabs/Career/UICareerTeamMemberSelect"));
            Utility.SetParent(_uiCareerPlayerSelect.transform, GetCanvas(CanvasType.top));
        }
        _uiCareerPlayerSelect.transform.SetAsLastSibling();
        return _uiCareerPlayerSelect;
    }

    public void ShowBlackScreen()
    {
        if(null == _uiBlackScreen)
        {
            UIBlackScreen source = Resources.Load<UIBlackScreen>("UIPrefabs/Career/UIBlackScreen");
            _uiBlackScreen = Instantiate(source);
            _uiBlackScreen.transform.SetParent(GetCanvas(CanvasType.normal));
            _uiBlackScreen.GetComponent<RectTransform>().localScale = source.GetComponent<RectTransform>().localScale;
            _uiBlackScreen.GetComponent<RectTransform>().sizeDelta = source.GetComponent<RectTransform>().sizeDelta;
            _uiBlackScreen.transform.SetAsFirstSibling();
        }

        _uiBlackScreen.Show();
    }

    public void HideBlackScreen()
    {
        if(null != _uiBlackScreen)
            _uiBlackScreen.Hide();
    }

    protected GameObject _relationEffect;
    public void ShowRelationEffect(CareerItemRelationEffect effect)
    {
        return;

        if (effect == CareerItemRelationEffect.None)
            return;

        if(null == _relationEffect)
        {
            GameObject source = Resources.Load<GameObject>("UIPrefabs/Career/Effect/RelationEffect");
            _relationEffect = Instantiate(source);
            _relationEffect.transform.SetParent(GetCanvas(CanvasType.top));
            _relationEffect.GetComponent<RectTransform>().localScale = Vector3.one;
            _relationEffect.GetComponent<RectTransform>().sizeDelta = source.GetComponent<RectTransform>().sizeDelta;
            _relationEffect.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            _relationEffect.transform.SetAsFirstSibling();
        }

        for (int i = 0; i < _relationEffect.transform.childCount; i++)
        {
            _relationEffect.transform.GetChild(i).gameObject.SetActive(false);
        }

        _relationEffect.transform.Find(effect.ToString()).gameObject.SetActive(true);

        _relationEffect.SetActive(false);
        _relationEffect.SetActive(true);
    }

    public UICareerResult _careerResult;
    public void ShowRelationEffect(uint npcID, float value,Action callback)
    {
        if (null == _careerResult)
        {
            GameObject source = Resources.Load<GameObject>("UIPrefabs/Career/UICareerResult");
            _careerResult = Instantiate(source).GetComponent<UICareerResult>();
            _careerResult.transform.SetParent(GetCanvas(CanvasType.top));
            _careerResult.GetComponent<RectTransform>().localScale = Vector3.one;
            _careerResult.GetComponent<RectTransform>().sizeDelta = source.GetComponent<RectTransform>().sizeDelta;
            _careerResult.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            _careerResult.transform.SetAsFirstSibling();
        }
        _careerResult.ShowRelationEffect(npcID, value, callback);
    }

    public void ShowAbility(EMCareerCharacter c, float value, Action callback)
    {
        if (null == _careerResult)
        {
            GameObject source = Resources.Load<GameObject>("UIPrefabs/Career/UICareerResult");
            _careerResult = Instantiate(source).GetComponent<UICareerResult>();
            _careerResult.transform.SetParent(GetCanvas(CanvasType.top));
            _careerResult.GetComponent<RectTransform>().localScale = Vector3.one;
            _careerResult.GetComponent<RectTransform>().sizeDelta = source.GetComponent<RectTransform>().sizeDelta;
            _careerResult.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            _careerResult.transform.SetAsFirstSibling();
        }
        _careerResult.ShowAbility(c,value, callback);
    }

    public void ShowValue(string title, string value, Action callback)
    {
        if (null == _careerResult)
        {
            GameObject source = Resources.Load<GameObject>("UIPrefabs/Career/UICareerResult");
            _careerResult = Instantiate(source).GetComponent<UICareerResult>();
            _careerResult.transform.SetParent(GetCanvas(CanvasType.top));
            _careerResult.GetComponent<RectTransform>().localScale = Vector3.one;
            _careerResult.GetComponent<RectTransform>().sizeDelta = source.GetComponent<RectTransform>().sizeDelta;
            _careerResult.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            _careerResult.transform.SetAsFirstSibling();
        }
        _careerResult.ShowValue(title, value, callback);
    }

    #endregion

    #region Tutorial Window
    private BehaviorDesigner.Runtime.Tasks.TutorialWindow _task;
    public void ShowTutorialWindow(BehaviorDesigner.Runtime.Tasks.TutorialWindow task, UIModelName ui, string element, List<string> content, TutorialWindowType type)
    {
        _task = task;

        if (null == _uiTutorialWindow)
        {
            _uiTutorialWindow = Instantiate(_uiTutorialWindowPrefab);
            _uiTutorialWindow.transform.SetParent(GetCanvas(CanvasType.normal));
            _uiTutorialWindow.transform.localScale = Vector3.one;
            _uiTutorialWindow.transform.localPosition = Vector3.zero;
        }

        _uiTutorialWindow.transform.SetAsLastSibling();
        _uiTutorialWindow.StartTutorial(GetUI(ui), element, content, type);
    }

    public void EndTutorialWindow()
    {
        _task.SetActionDone();
        _task = null;
    }
    #endregion Tutorial Window
}
