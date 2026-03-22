using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class SimUIGameEndResult : MonoBehaviour
{
    public RectTransform _common, _record;

    public UICompetitionKDA _mvp;
    public UIEmailContentGameEndResultStat _stat;
    public SimUIMobaGameEndResultStat _extroStatMoba;
    public SimUIFPSGameEndResultStat _extroStatFPS;

    public UIClubIcon _team1, _team2, _team1Top, _team2Top;

    public UICompetitionIcon _leagueIcon;
    public UICupIcon _cupIcon;

    public UIScrollView2 _recordScroll;

    public GameObject _leagueDetail, _cupDetail, _friendlyDetail;

    public Text _score1, _score2;
    public GameObject _resultWin, _resultLose;
    public Button _btnFinish;

    private EMSeason _season;
    private List<EMMatch> _recordMatches;

    private void Start()
    {
        if(null != _btnFinish)
            _btnFinish.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnFinish);
    }

    public void Show()
    {
        bool isMoba = MobaGame.Exists;

        EMMatch match = isMoba ? MobaGame.Instance._match : GameManager.Instance._game.CurrentMatch;

        bool team1Win = isMoba ? MobaGame.Instance.GetTeam(0)._statistics._score > 0: CSGameManager.Instance._teams[0]._gameStatistics._winRound > CSGameManager.Instance._teams[1]._gameStatistics._winRound;

        EMClub club1 = MobaGame.Exists ? MobaGame.Instance.GetTeam(0)._team.GetClub() : match.Team1.GetClub();
        EMClub club2 = MobaGame.Exists ? MobaGame.Instance.GetTeam(1)._team.GetClub() : match.Team2.GetClub();

        EMMatch.DMatchResultPerson[] team1 = match.Result.GetTargetTeam1Player(match.Result.history.Count - 1);
        EMMatch.DMatchResultPerson[] team2 = match.Result.GetTargetTeam2Player(match.Result.history.Count - 1);

        //MVP
        if (team1Win)
        {
            _mvp.Show(team1);
        }
        else
        {
            _mvp.Show(team2);
        }

        //Detail
        if (match._isCup)
        {
            _cupIcon.Show(match._cupID);

            if(null != _leagueDetail)
                _leagueDetail.SetActive(false);
            if(null != _cupDetail)
                _cupDetail.SetActive(true);
            if (null != _friendlyDetail)
                _friendlyDetail.SetActive(false);
        }
        else if(match.IsFriendMatch)
        {
            if (null != _leagueDetail)
                _leagueDetail.SetActive(false);
            if (null != _cupDetail)
                _cupDetail.SetActive(false);
            if (null != _friendlyDetail)
                _friendlyDetail.SetActive(true);
        }
        else
        {
            if(MobaGame.Exists)
                _leagueIcon.Show(MobaGame.Instance._competitionID);
            else
                _leagueIcon.Show(match.Team1.GetCurrentLeague());

            if (null != _leagueDetail)
                _leagueDetail.SetActive(true);
            if (null != _cupDetail)
                _cupDetail.SetActive(false);
            if (null != _friendlyDetail)
                _friendlyDetail.SetActive(false);
        }

        //Status
        _stat.Show(team1, team2);
        _team1.ShowIcon(club1);
        _team2.ShowIcon(club2);
        _team1Top.ShowIcon(club1);
        _team2Top.ShowIcon(club2);
        if (isMoba)
        {
            _extroStatMoba.Show();
        }
        else
        {
            _extroStatFPS.Show();
        }

        //Record
        //if(!match._isCup && !match.IsFriendMatch)
        //{
        //    _recordScroll.Init(new UIScrollView2.ItemUpdateDeleget(OnRecordUpdate));

        //    _season = match.Team1.GetCurrentLeague().GetCurrentSeason();
        //    _recordMatches = _season.GetMatchs(match._phase, match._round);
        //    for (int i = 0; i < _recordMatches.Count; i ++)
        //    {
        //        if(_recordMatches[i]._matchId == match._matchId)
        //        {
        //            _recordMatches.RemoveAt(i);
        //            break;
        //        }
        //    }

        //    if(_recordMatches.Count == 0)
        //    {
        //        _common.anchoredPosition = new Vector2(957.41f, -42);
        //        _record.gameObject.SetActive(false);
        //    }
        //    else
        //    {
        //        _common.anchoredPosition = new Vector2(474.88f, -42);
        //        _record.gameObject.SetActive(true);

        //        _recordScroll.Reload(_recordMatches.Count);
        //    }
        //}
        //else
        //{
        //    _common.anchoredPosition = new Vector2(957.41f, -42);
        //    _record.gameObject.SetActive(false);
        //}

        //Resoult
        _resultWin.SetActive(team1Win);
        _resultLose.SetActive(!team1Win);
        _score1.text = match.Result.scroe[0].ToString();
        _score2.text = match.Result.scroe[1].ToString();

        if(!isMoba)
        {
            _score1.text = CSGameManager.Instance._teams[0]._gameStatistics._winRound.ToString();
            _score2.text = CSGameManager.Instance._teams[1]._gameStatistics._winRound.ToString();
        }

        gameObject.SetActive(true);

        if (!MobaGame.Exists)
            CSUIFpsSimMain.Instance.UpdateCameraState();
    }

    bool OnRecordUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _recordMatches.Count)
            return false;

        item.GetComponent<UICompetitionScheduleItem>().ShowMatch(_season, _recordMatches[index]);

        return true;
    }

    void OnFinish()
    {
        if (GameManager.Exists)
        {
            SceneManager.sceneUnloaded += OnSceneUnloaded;

            if (CSGameManager.Exists)
            {
                CSGameManager.Instance.StopAllSound();
                SceneManager.UnloadSceneAsync("SimFPS");
            }

            if(MobaGame.Exists)
            {
                if(MobaUIController.Instance._careerMode)
                    SceneManager.UnloadSceneAsync("SimMOBANew");
                else
                    SceneManager.UnloadSceneAsync("SimMOBA");
            }

            if (GameManager.Instance._gameMode == GameMode.Club)
            {
                if (GameManager.Instance._build3D)
                {
                    FacilityManager3D.Instance.Show();
                }
                else
                {
                    //FacilityManager.Instance.Show();
                }

                UIManager.Instance.Command(UIOperation.Show, UIModelName.GameMain, UIManager.CanvasType.normal);
            }
            else if (GameManager.Instance._gameMode == GameMode.Career)
            {
                EMCareerGameRender.Instance.Show();

                if (null != GameManager.Instance.GetCurrentMatch()._onMatchEnd)
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerMatchResult, UIManager.CanvasType.top, GameManager.Instance.GetCurrentMatch()._onMatchEnd);
                else
                    UIManager.Instance.Command(UIOperation.Show, UIModelName.CareerMatchResult, UIManager.CanvasType.top, new Action(() => { GameManager.Instance._careerGame.OnEventEnd(); }));
            }
            else if (GameManager.Instance._gameMode == GameMode.Online)
            {

            }
        }
    }

    void OnSceneUnloaded(Scene scene)
    {
        UIManager.Instance._eventSystem.gameObject.SetActive(true);
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }
}
