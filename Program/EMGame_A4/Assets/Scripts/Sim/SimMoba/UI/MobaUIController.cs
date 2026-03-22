using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
 
public class MobaUIController : SingletonMonoBehaviour<MobaUIController>
{
    public bool _careerMode;

    public Button _play;
    public Button _speed;
    public Text _speedValue;

    public Button _btnFinish, _btnBack, _btnPause, _statisticBtn, _economicBtn, _recordBtn, _loggerBtn, _gameresultBtn, _careerEndBtn;
    public Text _pauseText;

    public GameObject _pausePanel;

    public GameObject _endCover;

    protected Sprite _playIcon;
    protected Sprite _pauseIcon;

    protected override void Awake()
    {
        base.Awake();

        if (_careerMode)
        {
            _playIcon = ResourceManager.FindSprite("UI/CareerUI2", "icon_start");
            _pauseIcon = ResourceManager.FindSprite("UI/CareerUI", "icon_stop");
        }
        else
        {
            _playIcon = ResourceManager.FindSprite("UI/fps", "btn_play");
            _pauseIcon = ResourceManager.FindSprite("UI/fps", "btn_pause");
        }

        _play.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnPlay);
        _speed.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnSpeed);
        _btnFinish.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFinish);
        _btnBack.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFinish);
        _btnPause.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, CallTacticPause);
        _statisticBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ShowStatistic);
        _economicBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ShowEconomic);
        _recordBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ShowRecord);
        _loggerBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ShowLoggerDetail);
        _gameresultBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, ShowGameResult);

        if(null != _careerEndBtn)
            _careerEndBtn.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFinish);

        _btnBack.gameObject.SetActive(false);
    }

    void OnEnable()
    {
        if (null != _careerEndBtn)
            _careerEndBtn.gameObject.SetActive(false);
    }

    public void ShowRecordProgress()
    {
        _btnPause.interactable = false;
    }

    public void GameEnd()
    {
        _gameresultBtn.gameObject.SetActive(true);
        _endCover.SetActive(true);

        if (null != _careerEndBtn)
            _careerEndBtn.gameObject.SetActive(true);
    }

    void OnPlay()
    {
        MobaGame.Instance._bPlay = !MobaGame.Instance._bPlay;

        UITeamDetailsDynamicManager.Instance.HideAll();
    }

    void OnSpeed()
    {
        int sp = MobaGame.Instance._tickSpeed;
        MobaGame.Instance._tickSpeed = (sp) % 4 + 1;
        _speedValue.text = "X" + MobaGame.Instance._tickSpeed.ToString();

        UITeamDetailsDynamicManager.Instance.HideAll();
    }

    private bool _finishing;
    public bool Finishing { get { return _finishing; } set { _finishing = value; } }
    public void OnFinish()
    {
        if (MobaUIMain.Instance.End)
        {
            CloseMobaSim();
        }
        else
            OnFinish(false);
    }

    public void OnFinish(bool quickFinish)
    {
        UITeamDetailsDynamicManager.Instance._finishMatch.OnFinishMatch = OnFinishMatch;
        UITeamDetailsDynamicManager.Instance._finishMatch.Open(true, quickFinish);
        _finishing = true;
        if(quickFinish)
            _btnBack.gameObject.SetActive(true);
    }

    void OnFinishMatch()
    {
        if (MobaUIMain.Instance.End)
        {
            CloseMobaSim();
        }
        else
        {
            MobaGame.Instance._tickNoWaitTime = true;
            MobaGame.Instance._bPlay = true;
        }
    }

    void CloseMobaSim()
    {
        try
        {
            UIManager.Instance.ResetUIFromMoba();
        }
        catch(Exception e)
        {
            EMLogManager.Instance.Log(e.Message);
        }

        if(_careerMode)
            SceneManager.UnloadSceneAsync("SimMOBANew");
        else
            SceneManager.UnloadSceneAsync("SimMOBA");

        SceneManager.sceneUnloaded += OnSceneUnloaded;

        if (GameManager.Instance._gameMode == GameMode.Club)
        {
            if (GameManager.Instance._build3D)
            {
                FacilityManager3D.Instance.Show();
            }

            UIManager.Instance.Command(UIOperation.Show, UIModelName.GameMain, UIManager.CanvasType.normal);
        }
        else if (GameManager.Instance._gameMode == GameMode.Career)
        {
            AudioManager.Instance.StopAllAudioResource();

            //比赛结束时会把精神和压力应用到role上
            foreach (var player in MobaGame.Instance.GetCoreGame()._teams[0]._players)
            {
                EMCareerRole role = null;
                if(player._teamMember._data.id == 0)
                {
                    role = GameManager.Instance._careerGame._player;
                }
                else
                {
                    role = GameManager.Instance._careerGame.GetNPC((uint)player._teamMember._data.id);
                }

                if(null != role)
                {
                    role._spiritCurrent = player._spirit;
                    role._stressCurrent = player._stress;
                }
            }

            EMMatch match = GameManager.Instance.GetCurrentMatch();
            if (match.IsEnd)
            {
                EMCareerGameRender.Instance.Show();
                if (match._loseEndDialogue!=null && match.Result.scroe[0]<match.Result.scroe[1])
                {
                    List<UICareerDialogueCustom.DialogData> data = new List<UICareerDialogueCustom.DialogData>();
                    UICareerDialogueCustom.DialogData dataItem = new UICareerDialogueCustom.DialogData();
                    dataItem._type = UICareerDialogueCustom.DialogDataType.StartDialog;
                    dataItem._dialog = match._loseEndDialogue;
                    data.Add(dataItem);
                    UICareerDialogueCustom.ShowTop(data,null);
                }
                else
                {
                    if (null != match._onMatchEnd)
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerMatchResult, UIManager.CanvasType.top, match._onMatchEnd);
                    else
                        UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerMatchResult, UIManager.CanvasType.top, new Action(() => { GameManager.Instance._careerGame.OnEventEnd(); }));
                }

                GameManager.Instance._careerGame.ProceedAllPlayersBuff(CfgCareerItemBuff.TimeType.Match);

                CfgCareerTeam cfgTeam = GameManager.Instance._careerGame._teamManager.GetTeam((uint)match.Team2Id);
                if (null != cfgTeam)
                    GameManager.Instance._careerGame.ChangeTeamTitle(cfgTeam._title);
            }
            else
            {
                UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerPreMatch, UIManager.CanvasType.top);
            }

            GameManager.Instance._careerGame.ProceedAllPlayersBuff(CfgCareerItemBuff.TimeType.BO);
        }
        else if (GameManager.Instance._gameMode == GameMode.Online)
        {

        }
    }

    void OnSceneUnloaded(Scene scene)
    {
        UIManager.Instance._eventSystem.gameObject.SetActive(true);
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    public void UpdateStat()
    {
        if (!MobaGame.Instance._bPlay)
            _play.image.sprite = _playIcon;
        else
            _play.image.sprite = _pauseIcon;

        _speedValue.text ="X" + MobaGame.Instance._tickSpeed.ToString();
    }

    bool _pauseCooldown = false;
    public void EndTacticPause()
    {
        if (_careerMode)
            _pausePanel.SetActive(true);
        else
            _btnPause.interactable = false;
        _pauseCooldown = true;
    }

    public void ShowStatistic()
    {
        UITeamDetailsDynamicManager.Instance.ShowStatistic();
    }

    public void ShowEconomic()
    {
        UITeamDetailsDynamicManager.Instance.ShowEconomic();
    }

    void ShowRecord()
    {
        UITeamDetailsDynamicManager.Instance.ShowRecord();
    }

    void ShowLoggerDetail()
    {
        UITeamDetailsDynamicManager.Instance.ShowLoggerSetting();
    }

    void ShowGameResult()
    {
        UITeamDetailsDynamicManager.Instance.ShowGameResult();
    }

    int _pauseTime;
    public void CallTacticPause()
    {
        _pauseTime = MobaGame.Instance.TickCount * MobaGame.Instance.PerTickTime + 300;
        //MobaCoreTeam team = MobaGame.Instance.GetTeam(0);
        //UITeamDetailsDynamicManager.Instance.ShowTactic(team,team._taskSequences, team._useIndex);
        UITeamDetailsDynamicManager.Instance.ShowTacticSettings();
    }

    void Update()
    {
        if (_pauseCooldown)
        {
            int t = _pauseTime - MobaGame.Instance.TickCount * MobaGame.Instance.PerTickTime;
            if (t > 0)
            {
                int m = t / 60;
                int s = t % 60;

                string time = string.Format("{0:D2}:{1:D2}", m, s);
                _pauseText.text = string.Format(Language.Instance.GetText("STRINGS.UI.SIM_MOBA.BASE.MOBAPAUSETEXT_0S"), time);

                if(GameManager.Exists && GameManager.Instance._gameMode == GameMode.Career)
                    _pauseText.text = time;
            }
            else
            {
                _pauseText.text = "";
                _pauseCooldown = false;
                if (_careerMode)
                    _pausePanel.SetActive(false);
                else
                    _btnPause.interactable = true;
            }
        }

        if (!MobaGame.Instance._bPlay)
            _play.image.sprite = _playIcon;
        else
            _play.image.sprite = _pauseIcon;
    }

}
