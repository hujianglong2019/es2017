using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.InteropServices;
using rail;
using UnityEngine;
using UnityEngine.Events;
using LuaInterface;
using Steamworks;
using UnityEngine.Analytics;
using mixpanel;
#if !UNITY_EDITOR
using UnityEngine.CrashLog;
#endif

public enum GameMode
{
    Club,
    Career,
    Online,
}

public class GameManager : SingletonSpawningMonoBehaviour<GameManager>
{
    [HideInInspector]
    public GameMode _gameMode;

    public bool IsCarrerGameExist
    {
        get
        {
            if (_gameMode == GameMode.Career && _careerGame != null)
                return true;
            return false;
        }
    }

    [HideInInspector]
    private EMGame _gameData;
    public EMGame _game
    {
        get
        {
            return _gameData;
        }

        set
        {
            _gameData = value;
        }
    }

    private EMCareerGame _careerGameData;
    public EMCareerGame _careerGame
    {
        get
        {
            return _careerGameData;
        }

        set
        {
            _careerGameData = value;
        }
    }

    [HideInInspector]
    public float _newGameProcess;
    [HideInInspector]
    public bool isHand = false;

    public SaveSystem _saveSystem;
    public Career.SaveLoad.SaveSystem _saveSystemCareer;
    public EMAchivementManager_Wegame _achivementManager_Wegame;
    public EMDialogSystem _dialogSystem;

    public bool _gameNet;
    public bool _isSteam;
    public bool _debugMode;
    public bool _closeSplash;
    public bool _build3D;
    public bool _fpsMapEdit;
    public bool _useAssetBundleCareer;
    public bool _closeNextTimeCareer;
    public bool _closeNpcCheckCondition;

    //选手设置
    public bool _playerStatusInfluenceAbility;
    public bool _playerCanHurt;
    public bool _playerCanRetire;

    //模拟控制
    public bool _simPlayMatch;
    public bool _simFacility;
    public bool _simFinance;
    public bool _simTeam;
    public bool _simTeamMember;
    public bool _simPeripheralProduct;
    public bool _simMediaPublicity;
    public bool _simTraining;
    public bool _simTransfer;
    public bool _simCompetition;
    public bool _simSponsor;
    public bool _simAITraning;
    public bool _simAIAgain;
    public bool _simCup;
    public bool _simEvent;
    public bool _simStaff;
    public bool _simTutorial;
    public bool _simWarChess;

    public bool _forceWin;
    public bool _forceLose;

    public bool _testConfig;

    public System.Random _random; //通用随机数

    protected override void Awake()
    {
        base.Awake();

        Application.targetFrameRate = 45;//此处限定60帧

        _saveSystem = new SaveSystem();
        _saveSystemCareer = new Career.SaveLoad.SaveSystem();
        _dialogSystem = EMDialogSystem.Load();
        _random = new System.Random();

        //run in background ? 
        Application.runInBackground = PlayerPrefs.GetInt("runinbackground", 0) == 1;

        SetHandleLog(false);

        //部分玩家启动游戏界面过小的BUG
        if(Screen.width<500)
            Screen.SetResolution(1024, 576, false);

        string bExist = Application.streamingAssetsPath + "/WeGame";
        if (File.Exists(bExist))
            _isSteam = false;
        else _isSteam = true;
    }

    public void SetHandleLog(bool enable)
    {
        if(enable)
        {
            Application.logMessageReceived += HandleLog;
        }
        else
        {
            Application.logMessageReceived -= HandleLog;
        }
    }

    void HandleLog(string logString, string stackTrace, LogType type)
    {
//#if UNITY_EDITOR
        if (type == LogType.Error || type == LogType.Exception)
        {
            if(UIManager.Exists)
            {
                UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "Error", logString + "\n" + stackTrace, UIDialogBtnStat.ok, null);
            }
        }
//#endif
    }


    void Start()
    {
        //if (SteamManager.Initialized)
        //{
        //    string buildID = SteamAppList.GetAppBuildId(new AppId_t(SteamManager.Instance._appId)).ToString();
        //    string userID = SteamUser.GetSteamID().m_SteamID.ToString();

        //    CrashReporting.Init("689f4875-7ca7-452c-a6db-2286da48e937", buildID, userID); //Unity Report
        //    EMLogManager.Instance.Init(buildID, userID);
        //}
        //else
        {
#if !UNITY_EDITOR
        CrashReporting.Init("689f4875-7ca7-452c-a6db-2286da48e937", _saveSystem.GameVerson,""); //Unity Report
        EMLogManager.Instance.Init(_saveSystem.GameVerson, "");
#endif
        }

        if (_closeSplash)
        {
            OnStartGameEnd();
        }
        else
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Splash, UIManager.CanvasType.normal, new UnityAction(OnSplashEnd));
        }

        _achivementManager_Wegame = new EMAchivementManager_Wegame();
        _achivementManager_Wegame.Init();

#if UNITY_EDITOR
        if (_testConfig)
        {
            LuaManager.Instance.TestTeammemberTample();
            LuaManager.Instance.TestTeammemberClaim();
            LuaManager.Instance.TestPlayerRandom();
            LuaManager.Instance.TestTrainingData();
        }
#endif
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
    }

    void OnApplicationFocus(bool focus)
    {
        //graphic quality set low when runInBackground
        //if (!focus && Application.runInBackground)
        //{
        //    QualitySettings.SetQualityLevel(0);
        //}
        //else if (focus && Application.runInBackground)
        //{
        //    //graphic quality
        //    QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("graphicquality"));
        //}
    }

    void Update()
    {
        _saveSystem.Update();
        _saveSystemCareer.Update();

#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.PageUp))
        {
            if (Time.timeScale > 10)
                return;
            Time.timeScale *= 10;
        }

        if(Input.GetKeyDown(KeyCode.PageDown))
        {
            Time.timeScale /= 10;
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            if (null != _game)
            {
                _game.Communication.Test();
                UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().UpdateUnreadCount();
            }
        }
#endif

        if (null != _game)
        {
            _game.Update();
        }
    }

    void OnSplashEnd()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.StartGame, UIManager.CanvasType.normal, new UnityAction(OnStartGameEnd));

        if (WeGameManager.Initialized)
        {
            foreach (var mod in WeGameManager.Instance.ModManager._allSubscribed)
            {
                if (mod.IsActive)
                    mod.Init();
            }
        }
        MODInit();

        if (WeGameManager.Initialized)
        {
            IRailPlayer player = rail_api.RailFactory().RailPlayer();
            RailID playerID = player.GetRailID();
            //Debug.Log("GetRailID" + playerID.id_.ToString());
            Analytics.SetUserId(playerID.id_.ToString());
            UnityAnalytics.AnalyticsReport(AnalyticsType.Platform, "type", "WEGAME");
            UnityAnalytics.AnalyticsReport(AnalyticsType.GameBehavior, "StartGame", "1");

            Mixpanel.Identify(playerID.id_.ToString());
            Mixpanel.people.Set("WEGAME PLAYER_ID", playerID.id_.ToString());
            Mixpanel.people.Set("platform", "WEGAME");
            Mixpanel.people.Set("last_login", DateTime.Now.ToString());
        }
        else if (SteamManager.Initialized)
        {
            Analytics.SetUserId(SteamManager.Instance._userId.ToString());
            UnityAnalytics.AnalyticsReport(AnalyticsType.Platform, "type", "STEAM");
            UnityAnalytics.AnalyticsReport(AnalyticsType.GameBehavior, "StartGame", "1");

            Mixpanel.Identify(SteamManager.Instance._userId.ToString());
            Mixpanel.people.Set("STEAM PLAYER_ID", SteamManager.Instance._userId.ToString());
            Mixpanel.people.Set("platform", "STEAM");
            Mixpanel.people.Set("last_login", DateTime.Now.ToString());
        }
    }

    void OnStartGameEnd()
    {
        if(_fpsMapEdit)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.NetworkWait, UIManager.CanvasType.top);
            StartCoroutine("StartFPSEditor");
        }
        else
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.Login, UIManager.CanvasType.normal);
        }
        
    }

    IEnumerator StartFPSEditor()
    {
        yield return new WaitForSeconds(0.1f);
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.FpsMapEditorSelect, UIManager.CanvasType.normal);
    }

    public bool IsGameActive()
    {
        return _game != null;
    }

    public void NewGame(NewGameData newData)
    {
        ClearCareerGameData();

        _saveSystem.ClearRecentlyFile();
        StartCoroutine("CreateGame", newData);
    }

    IEnumerator CreateGame(NewGameData newData)
    {
        _gameData = new EMGame(newData);

        yield return new WaitForSeconds(2f);
        _game.InitGame(newData);
        _newGameProcess = 10;

        yield return new WaitForSeconds(1f);
        yield return _game.InitGameData(newData);
        _newGameProcess = 60;

        _game.InitGameMapData(newData.gameType);

        yield return new WaitForSeconds(0.2f);

        _game.InitEarlyPlayerData();
        _newGameProcess = 70;

        yield return new WaitForSeconds(0.02f);

        //_game.ClearGameData(newData);
        _newGameProcess = 80;

        yield return new WaitForSeconds(0.02f);
        //_game._emailManager.SendMonthClubRemind();
        //_game._emailManager.SentWelcomeEmail(newData);
        _newGameProcess = 90;

        yield return new WaitForSeconds(0.2f);
        _newGameProcess = 100;

        UnityAnalytics.AnalyticsReport(AnalyticsType.UserGameType, "type", newData.gameType.ToString());
    }

    public void NewCareerGame()
    {
        ClearGameData();

        _careerGame = new EMCareerGame();
        _careerGame.Init(_useAssetBundleCareer);

        EMCareerGameRender.Instance.Show();
    }

    public void LoadCareerGame(EMCareerGame game)
    {
        _careerGame = game;
        _careerGame.Reload(_useAssetBundleCareer);
        EMCareerGameRender.Instance.Show();
    }

    public void ClearGameData()
    {
        if (null != _gameData)
        {
            _gameData = null;
            GC.Collect();
        }
    }

    public void ClearCareerGameData()
    {
        if (null != _careerGameData)
        {
            _careerGameData.UnloadConfig();
            _careerGameData = null;
        }
    }

    public EMTeamMember GetTeamMember(int id)
    {
        if (_gameMode == GameMode.Club)
            return _game.GetTeamMember(id);
        else if (_gameMode == GameMode.Career)
            return _careerGame.GetTeamMember(id);
        return null;
    }

    public EMClub GetClub(int id)
    {
        if (_gameMode == GameMode.Club)
            return _game.GetClub(id);
        else if (_gameMode == GameMode.Career)
            return _careerGame.GetClub(id);
        return null;
    }

    public EMTeam GetTeam(int id)
    {
        if (_gameMode == GameMode.Club)
            return _game.GetTeam(id);
        else if (_gameMode == GameMode.Career)
            return _careerGame.GetTeam(id);
        return null;
    }

    public EMTeam GetPlayerTeam()
    {
        if (_gameMode == GameMode.Club)
            return _game.GetPlayerTeam();
        else if (_gameMode == GameMode.Career)
            return _careerGame.GetTeam(0);
        return null;
    }

    public EMMatch GetCurrentMatch()
    {
        if (_gameMode == GameMode.Club)
            return _game.CurrentMatch;
        else if (_gameMode == GameMode.Career)
            return _careerGame._match;
        return null;
    }

    public EMTutorialManager GetTutorialManager()
    {
        if (_gameMode == GameMode.Club && null != _game)
            return _game._tutorialManager;

        if (_gameMode == GameMode.Career && null != _careerGame)
        {
            if (null == _careerGame._tutorialManager)
                _careerGame._tutorialManager = new EMTutorialManager();
            return _careerGame._tutorialManager;
        }

        return null;
    }

    #region MOD

    public void MODInit()
    {
        #region 英雄MOD
        //默认英雄
        LuaManager.Instance.LoadHeroCfg();

        if (SteamManager.Initialized)
        {
            SteamManager.Instance.ModManager.ModLoader.GetChampionModData();
            LuaManager.Instance.AddBeRestraint();
        }
        else if(WeGameManager.Initialized)
        {
            WeGameManager.Instance.ModManager.ModLoader.GetChampionModData();
            LuaManager.Instance.AddBeRestraint();
        }

        LuaManager.Instance.CheckChampionData();

        #endregion

        #region 联赛MOD

        LuaManager.Instance.ReloadCompetitionConfig();
        if (SteamManager.Initialized)
        {
            SteamManager.Instance.ModManager.ModLoader.GetCompetitionModData();
        }
        else if (WeGameManager.Initialized)
        {
            WeGameManager.Instance.ModManager.ModLoader.GetCompetitionModData();
        }

        #endregion
    }

    public void ShowModError(string type, string content)
    {
        if (SteamManager.Initialized)
            SteamManager.Instance.ModManager.ModLoader.ShowErrorDialog(type, content);
        else if(WeGameManager.Initialized)
            WeGameManager.Instance.ModManager.ShowErrorDialog(type, content);
    }

    #endregion
}


