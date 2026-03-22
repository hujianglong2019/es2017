using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class UICalenderFriendItem : MonoBehaviour {

    public int _heightStart;
    public int _heightShow;
    public int _currentHeight;

    public Button _btnShow;
    public Button _btnSign;

    public Text _btnTeamName;
    public Text _teamName;
    public UIClubIcon _clubIcon;
    public UICompetitionIcon _leagueName;
    public Text _rank;

    protected EMTeam _team;
    protected EMMatch _match;
    protected DateTime _date;
    private UIScrollViewFixed _scrollView2;

    void Awake()
    {
        _currentHeight = _heightStart;
        _btnShow.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, OnSelected);
        _btnSign.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, InviteFrientMatch);
    }

    void OnEnable()
    {
        Vector2 startSize = this.GetComponent<RectTransform>().sizeDelta;
        this.GetComponent<RectTransform>().sizeDelta = new Vector2(startSize.x, _currentHeight);
    }

    void Update()
    {
        Vector2 startSize = this.GetComponent<RectTransform>().sizeDelta;
        Vector2 c = Vector2.MoveTowards(startSize,new Vector2(startSize.x,(float)_currentHeight), 100f);
        this.GetComponent<RectTransform>().sizeDelta = c;
    }

    public void OnSelected()
    {
        foreach (var item in _scrollView2._items)
        {
            item.GetComponent<UICalenderFriendItem>().OnDisSelected();
        }

        _currentHeight = _heightShow;

        List<EMMatch> matchs = new List<EMMatch>();
        matchs.Add(_match);

        (UIManager.Instance.GetUI(UIModelName.Calendar,UIManager.CanvasType.normal) as UICalender).ShowMatch(matchs);
    }

    public void OnDisSelected()
    {
        _currentHeight =_heightStart;
        (UIManager.Instance.GetUI(UIModelName.Calendar, UIManager.CanvasType.normal) as UICalender).ShowMatch(null);
    }

    public void ShowTeamItem(UIScrollViewFixed scrollView,EMTeam team,DateTime date)
    {
        _scrollView2 = scrollView;
        _team = team;
        _btnTeamName.text = team.GetName();//GameManager.Instance._game.GetClub( team._data.clubId)._data.name;
        _teamName.text = team.GetName(); //GameManager.Instance._game.GetClub(team._data.clubId)._data.name;
        _leagueName.Show(team.GetCurrentLeague());
        _rank.text = EMUtility.GetRankStr(team.GetCurrentLeagueRank());

        _date = date;
        _clubIcon.ShowIcon(GameManager.Instance._game.GetClub(team._data.clubId)._data.figure);

        _match = new EMMatch();
        _match._seasonId = (int)team._data.game;
        _match._date = _date;
        _match._date = _match._date.AddHours(8);
        _match._team1IdIndex = GameManager.Instance._game.GetPlayerTeam()._data.id;
        _match._team2IdIndex = team._data.id;
    }

    public void InviteFrientMatch()
    {
        UIManager.Instance.Command(UIOperation.Show,UIModelName.Dialog,UIManager.CanvasType.top,"", "sent.creatfriendly", UIDialogBtnStat.ok_cancel, new UIDialog.UIDialogCallBack(this.InviteFrientMatchCallBack));
    }

    void InviteFrientMatchCallBack(UIDialogBtnStat stat)
    {
        if(stat == UIDialogBtnStat.ok)
        {
            EMTeam team = GameManager.Instance._game.GetPlayerTeam();
            GameManager.Instance._game.AddFriendMatch(team._data.game,_match);
            UIManager.Instance.GetUI(UIModelName.Calendar, UIManager.CanvasType.normal).Open(_date);
            //UIManager.Instance.GetUI(UIModelName.Calendar, UIManager.CanvasType.normal).GetComponent<UICalender>().CloseFriendlyMatchUI();
        }
    }
}
