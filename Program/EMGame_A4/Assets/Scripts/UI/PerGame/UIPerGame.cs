using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;

public class UIPerGame : UIBase
{
    public Button _btnStartMatch;
    public RectTransform _content;

    public UIPerGameCup _cupView;

    public UIPerGameOverviewFps _FPSOverview;
    public UIPerGameOverviewMoba _MOBAOverview;

    public UIFPSTacticManagerHome _FPSTactic;
    public UITeamTacticMOBA _MOBATactic;

    public UITeamBPSettingMoba _MOBABPSetting;

    public UITutorialSequence _tutorialSequenceMOBA;
    public UITutorialSequence _tutorialSequenceFPS;

    public UITutorialSequence _tutorialSequenceMOBA_CUP;
    public UITutorialSequence _tutorialSequenceFPS_CUP;

    protected UICenter _center;

    protected int _openIndex;
    protected int _totalIndex;
    protected bool _isStartGame;
    protected EMMatch _match;

    protected override void Awake()
    {
        base.Awake();

        _center = GameObject.Instantiate(Resources.Load("UIPrefabs/Base/UICenter") as GameObject).GetComponent<UICenter>();
        _center.GetComponent<RectTransform>().SetParent(this.GetComponent<RectTransform>(), false);
        _center.GetComponent<RectTransform>().SetAsFirstSibling();
        _center.GetComponent<RectTransform>().localPosition = Vector3.zero;

        _center._close.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, BtnClose);
        _center._title.ShowText("STRINGS.UI.PREGAME.COMMON.PERGAME");
        _center.ShowTime(false);

        _btnStartMatch.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, StartMatch);


        GameObject fps = Resources.Load("UIPrefabs/Team/FPSTacticDevelop/UIFPSTacticManagerHome") as GameObject;
        _FPSTactic = GameObject.Instantiate(fps).GetComponent<UIFPSTacticManagerHome>();
        _FPSTactic.GetComponent<RectTransform>().SetParent(_content, false);
        _FPSTactic.GetComponent<RectTransform>().localPosition = Vector3.zero;
        _FPSTactic.gameObject.SetActive(false);

        GameObject moba = Resources.Load("UIPrefabs/PerGame/UITeamTacticMOBA") as GameObject;
        _MOBATactic = GameObject.Instantiate(moba).GetComponent<UITeamTacticMOBA>();
        _MOBATactic.GetComponent<RectTransform>().SetParent(_content, false);
        _MOBATactic.GetComponent<RectTransform>().localPosition = Vector3.zero;
        _MOBATactic.gameObject.SetActive(false);


        fps = Resources.Load("UIPrefabs/PerGame/UIPerGameOverviewFps") as GameObject;
        _FPSOverview = GameObject.Instantiate(fps).GetComponent<UIPerGameOverviewFps>();
        _FPSOverview.GetComponent<RectTransform>().SetParent(_content, false);
        _FPSOverview.GetComponent<RectTransform>().localPosition = Vector3.zero;

        moba = Resources.Load("UIPrefabs/PerGame/UIPerGameOverviewMoba") as GameObject;
        _MOBAOverview = GameObject.Instantiate(moba).GetComponent<UIPerGameOverviewMoba>();
        _MOBAOverview.GetComponent<RectTransform>().SetParent(_content, false);
        _MOBAOverview.GetComponent<RectTransform>().localPosition = Vector3.zero;

        moba = Resources.Load("UIPrefabs/PerGame/UITeamBPSettingMoba") as GameObject;
        _MOBABPSetting = GameObject.Instantiate(moba).GetComponent<UITeamBPSettingMoba>();
        _MOBABPSetting.GetComponent<RectTransform>().SetParent(_content, false);
        _MOBABPSetting.GetComponent<RectTransform>().localPosition = Vector3.zero;

    }

    void HideAllContent()
    {
        for(int i=0;i< _content.childCount;i++)
        {
            _content.GetChild(i).gameObject.SetActive(false);
        }
    }

    #region MOBA
    void ShowMoba()
    {
        _center._tabsName = new string[3];
        _center._tabsName[0] = "STRINGS.UI.PREGAME.COMMON.OVERVIEW";
        _center._tabsName[1] = "STRINGS.UI.PREGAME.COMMON.TACTIC";
        _center._tabsName[2] = "STRINGS.UI.PREGAME.COMMON.BPSETTING";

        _center._tabsView = new RectTransform[3];
        _center._tabsView[0] = _MOBAOverview.GetComponent<RectTransform>();
        _center._tabsView[1] = _MOBATactic.GetComponent<RectTransform>();
        _center._tabsView[2] = _MOBABPSetting.GetComponent<RectTransform>();
        _center.ShowTime(false);

        _center._tabs[0].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnMobaOverview);
        _center._tabs[1].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnMobaTactic);
        _center._tabs[2].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnMobaBPSetting);
        EventTriggerListener.Get(_center._tabs[0].gameObject).onClick.Invoke(_center._tabs[0].gameObject);
        _center._tabs[0].onClick.Invoke();
        _totalIndex = 3;

        if (_tutorialSequenceMOBA != null)
        {
            _tutorialSequenceMOBA.StartTutorial(this.gameObject,this._canvasType);
        }

    }

    void OnMobaOverview()
    {
        HideAllContent();
        _MOBAOverview.gameObject.SetActive(true);
        _MOBAOverview.Show(_match);
    }

    void OnMobaTactic()
    {
        HideAllContent();
        _MOBATactic.gameObject.SetActive(true);
        _MOBATactic.Show(GameManager.Instance._game.GetPlayerTeam());
    }

    void OnMobaBPSetting()
    {
        HideAllContent();
        _MOBABPSetting.gameObject.SetActive(true);
        _MOBABPSetting.Show(GameManager.Instance._game.GetPlayerTeam());
    }

    #endregion

    #region MOBA CUP
    void ShowMobaCUP()
    {
        _center._tabsName = new string[4];
        _center._tabsName[0] = "STRINGS.UI.PREGAME.COMMON.CUP_COMPETITION";
        _center._tabsName[1] = "STRINGS.UI.PREGAME.COMMON.OVERVIEW";
        _center._tabsName[2] = "STRINGS.UI.PREGAME.COMMON.TACTIC";
        _center._tabsName[3] = "STRINGS.UI.PREGAME.COMMON.BPSETTING";

        _center._tabsView = new RectTransform[4];
        _center._tabsView[0] = _cupView.GetComponent<RectTransform>();
        _center._tabsView[1] = _MOBAOverview.GetComponent<RectTransform>();
        _center._tabsView[2] = _MOBATactic.GetComponent<RectTransform>();
        _center._tabsView[3] = _MOBABPSetting.GetComponent<RectTransform>();
        _center.ShowTime(false);

        _center._tabs[0].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnMobaCUP);
        _center._tabs[1].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnMobaCUPOverview);
        _center._tabs[2].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnMobaCUPTactic);
        _center._tabs[3].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnMobaCUPBPSetting);
        EventTriggerListener.Get(_center._tabs[0].gameObject).onClick.Invoke(_center._tabs[0].gameObject);
        _center._tabs[0].onClick.Invoke();
        _totalIndex = 4;

    }

    void OnMobaCUP()
    {
        HideAllContent();
        _cupView.gameObject.SetActive(true);
        _cupView.Show(_match);
    }

    void OnMobaCUPOverview()
    {
        HideAllContent();
        _MOBAOverview.gameObject.SetActive(true);
        _MOBAOverview.Show(_match);
    }

    void OnMobaCUPTactic()
    {
        HideAllContent();
        _MOBATactic.gameObject.SetActive(true);
        _MOBATactic.Show(GameManager.Instance._game.GetPlayerTeam());
    }

    void OnMobaCUPBPSetting()
    {
        HideAllContent();
        _MOBABPSetting.gameObject.SetActive(true);
        _MOBABPSetting.Show(GameManager.Instance._game.GetPlayerTeam());
    }

    #endregion

    #region FPS
    void ShowFPS()
    {
        _center._tabsName = new string[2];
        _center._tabsName[0] = "STRINGS.UI.PREGAME.COMMON.OVERVIEW";
        _center._tabsName[1] = "STRINGS.UI.PREGAME.COMMON.TACTIC";

        _center._tabsView = new RectTransform[2];
        _center._tabsView[0] = _FPSOverview.GetComponent<RectTransform>();
        _center._tabsView[1] = _FPSTactic.GetComponent<RectTransform>();
        _center.ShowTime(false);

        _center._tabs[0].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFPSOverview);
        _center._tabs[1].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFPSTactic);
        EventTriggerListener.Get(_center._tabs[0].gameObject).onClick.Invoke(_center._tabs[0].gameObject);
        _center._tabs[0].onClick.Invoke();
        _totalIndex = 2;
    }

    void OnFPSOverview()
    {
        HideAllContent();
        _FPSOverview.gameObject.SetActive(true);
        _FPSOverview.Show(_match);
    }

    void OnFPSTactic()
    {
        HideAllContent();
        _FPSTactic.gameObject.SetActive(true);
        _FPSTactic.Show(GameManager.Instance._game.GetPlayerTeam());
    }

    #endregion

    #region FPS CUP
    void ShowFPSCUP()
    {
        _center._tabsName = new string[3];
        _center._tabsName[0] = "STRINGS.UI.PREGAME.COMMON.CUP_COMPETITION";
        _center._tabsName[1] = "STRINGS.UI.PREGAME.COMMON.OVERVIEW";
        _center._tabsName[2] = "STRINGS.UI.PREGAME.COMMON.TACTIC";

        _center._tabsView = new RectTransform[3];
        _center._tabsView[0] = _cupView.GetComponent<RectTransform>();
        _center._tabsView[1] = _FPSOverview.GetComponent<RectTransform>();
        _center._tabsView[2] = _FPSTactic.GetComponent<RectTransform>();
        _center.ShowTime(false);

        _center._tabs[0].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFPSCUP);
        _center._tabs[1].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFPSCUPOverview);
        _center._tabs[2].OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFPSCUPTactic);


        EventTriggerListener.Get(_center._tabs[0].gameObject).onClick.Invoke(_center._tabs[0].gameObject);
        _center._tabs[0].onClick.Invoke();
        _totalIndex = 3;
    }

    void OnFPSCUP()
    {
        HideAllContent();
        _cupView.gameObject.SetActive(true);
        _cupView.Show(_match);
    }

    void OnFPSCUPOverview()
    {
        HideAllContent();
        _FPSOverview.gameObject.SetActive(true);
        _FPSOverview.Show(_match);
    }

    void OnFPSCUPTactic()
    {
        HideAllContent();
        _FPSTactic.gameObject.SetActive(true);
        _FPSTactic.Show(GameManager.Instance._game.GetPlayerTeam());
    }

    #endregion

    public void ShowView(int index)
    {
        EventTriggerListener.Get(_center._tabs[index].gameObject).onClick.Invoke(_center._tabs[index].gameObject);
        _center._tabs[index].onClick.Invoke();
    }
    
    void OpenMobaBP()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.BanPicksiMulation, UIManager.CanvasType.normal, _match);
    }

    void OpenFPSBP()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.FpsBanPick, UIManager.CanvasType.top, _match);
    }

    void StartMatch()
    {
        if(_openIndex < _totalIndex-1)
        {
            _openIndex++;
            EventTriggerListener.Get(_center._tabs[_openIndex].gameObject).onClick.Invoke(_center._tabs[_openIndex].gameObject);
            _center._tabs[_openIndex].onClick.Invoke();
        }
        else  
        {
            if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.MOBA)
            {
                if (_match._isCup)
                {
                    EMCup cup = EMCup.GetCup(_match._cupID);
                    if(cup!=null && cup.isFirstDay(GameManager.Instance._game.CurrentDate))
                    {
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.LoadMoive, UIManager.CanvasType.normal, "cup_logo_movie_" + _match._cupID.ToString(), new UnityAction(OpenMobaBP));
                    }
                    else
                    {
                        OpenMobaBP();
                    }
                }
                else
                {
                    OpenMobaBP();
                }
            }
            else if (GameManager.Instance._game.GetPlayerTeam()._data.game == EMGameType.FPS)
            {
                if(GameManager.Instance._game._fpsMapDatas.Count>1)
                {
                    if (_match.FpsMapIds.Count == 0)
                    {
                        if (_match._isCup)
                        {
                            EMCup cup = EMCup.GetCup(_match._cupID);
                            if (cup != null && cup.isFirstDay(GameManager.Instance._game.CurrentDate))
                            {
                                UIManager.Instance.Command(UIOperation.Show, UIModelName.LoadMoive, UIManager.CanvasType.normal, "cup_logo_movie_" + _match._cupID.ToString(), new UnityAction(OpenFPSBP));
                            }
                            else OpenFPSBP();
                        }
                        else OpenFPSBP();
                    }
                    else
                    {
                        StartTrueGame();
                    }
                }  
                else
                {
                    if (GameManager.Instance._game._fpsMapDatas == null || GameManager.Instance._game._fpsMapDatas.Count == 0)
                    {
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.Dialog, UIManager.CanvasType.top, "word.error", "word.nofpsmapdata", UIDialogBtnStat.ok, null);
                    }
                    else
                    {
                        foreach(var it in GameManager.Instance._game._fpsMapDatas)
                        {
                            _match.FpsMapIds.Add(it.Key);
                        }

                        if (_match._isCup)
                        {
                            EMCup cup = EMCup.GetCup(_match._cupID);
                            if (cup != null && cup.isFirstDay(GameManager.Instance._game.CurrentDate))
                            {
                                UIManager.Instance.Command(UIOperation.Show, UIModelName.LoadMoive, UIManager.CanvasType.normal, "cup_logo_movie_" + _match._cupID.ToString(), new UnityAction(StartTrueGame));
                            }
                            else StartTrueGame();
                        }
                        else StartTrueGame();
                    }
                } 
            }
        }

    }


    /// <summary>
    /// 正式开始比赛
    /// </summary>
    public void StartTrueGame()
    {
        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            _match._cupGameType = GameManager.Instance._game.gameType;
            GameManager.Instance._game.CurrentMatch = _match;

            if (_match._isCup)
            {
                EMCup cup = EMCup.GetCup(_match._cupID);
                if (!cup.sponsorLocked)
                    cup.sponsorLocked = true;
            }
            UIManager.Instance.Command(UIOperation.Show, UIModelName.LoadingMatch, UIManager.CanvasType.top, GameManager.Instance.GetCurrentMatch());
        }
        else if (GameManager.Instance._gameMode == GameMode.Career)
        {
            UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerLoadingMatch, UIManager.CanvasType.normal, GameManager.Instance.GetCurrentMatch());
        }

        UIManager.Instance._eventSystem.gameObject.SetActive(false);
    }


    #region Close
    public void BtnClose()
    {
        UIManager.Instance.Command(UIOperation.HideStack,this._modleName, this._canvasType);
    }

    void OnDisable()
    {
        UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().HideContinue(true);
    }

    void OnEnable()
    {
        if(_isStartGame)
            UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().HideContinue(false);
    }
    #endregion

    public override void Open(params object[] argument)
    {
        base.Open(argument);

        _isStartGame = false;

        _FPSOverview.gameObject.SetActive(false);
        _MOBAOverview.gameObject.SetActive(false); 
        _FPSTactic.gameObject.SetActive(false);
        _MOBATactic.gameObject.SetActive(false);
        _MOBABPSetting.gameObject.SetActive(false);

        if (argument!=null && argument.Length > 0 && argument[0] is EMMatch)
        {
            _match = argument[0] as EMMatch;
        }

        if (GameManager.Instance._game.gameType == EMGameType.MOBA)
        {
            if(_match!=null && _match._isCup)
            {
                ShowMobaCUP();
            }
            else
            {
                ShowMoba();
            }
        }
        else
        {
            if (_match != null && _match._isCup)
            {
                ShowFPSCUP();
            }
            else
            {
                ShowFPS();
            }

        }

        //开始游戏
        if (argument!=null && argument.Length>1 && argument[1] is bool && (bool)argument[1])
        {
            UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().HideContinue(false);
            _openIndex = 0;
            _isStartGame = true;
            _btnStartMatch.gameObject.SetActive(true);
        }
        else
        {
            UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().HideContinue(true);
            _btnStartMatch.gameObject.SetActive(false);
        }
    }

    public override void Reopen()
    {
        base.Reopen();

        //Open(_match, _isStartGame);

        for (int i=0;i<_center._tabsView.Length;i++)
        {
            if(_center._tabsView[i].gameObject.activeSelf)
            {
                EventTriggerListener.Get(_center._tabs[i].gameObject).onClick.Invoke(_center._tabs[i].gameObject);
                _center._tabs[i].onClick.Invoke();
            }
        }

        if (_isStartGame)
            UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().HideContinue(false);
        else  
            UIManager.Instance.GetUI(UIModelName.GameMain, UIManager.CanvasType.normal).GetComponent<UIGameMain>().HideContinue(true);
    }
}
