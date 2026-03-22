using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using XL.Game.Language;

public class UITeamHome : MonoBehaviour
{
    protected EMTeam _team;

    public UIClubIcon _clubIcon;
    public UICompetitionIcon _leagueIcon;

    public Image _teamTypeIcon;
    public Text _founded;
    public Image _nation;
    public Text _nationName;
    public Text _fans;
    public Text _points;

    public Button _editTeam;

    public UICompetitionScheduleItem _nextGame;
    public GameObject _noMatch;
    public Button _btnSchdule;

    public UIScrollView2 _players;
    public Text _playerNombre;
    public Button _btnRecruit;

    public UICompetitionIcon _cpIcon;
    public UIScrollView2 _league;
    public UIScrollView2 _cup;
    public UIScrollView2 _friend;
    public List<EMMatch> _friendMatches;
    public List<EMSeason.RankData> _leagueRankData;

    public UIScrollView2 _fightHistory;
    private List<EMMatch> _historyMatches = new List<EMMatch>();

    public Button _nextTeam;
    public Button _lastTeam;

    public UITeamCoach _coach;
    public Text _coachNomber;
    public RectTransform _teamMemberTitle, _teamMemberScroll;
    public float[] _teamMemberTitleY, _teamMemberScrollHeight;

    void Awake()
    {
        _players.Init(new UIScrollView2.ItemUpdateDeleget(this.OnPlayerItemUpdate));
        _btnRecruit.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, this.OnClickRecruit);
        _btnSchdule.OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, this.OnClickSchdule);
        _fightHistory.Init(new UIScrollView2.ItemUpdateDeleget(OnFightHistoryUpdate));

        _editTeam.onClick.AddListener(OnClickEditTeam);

        _nextTeam.onClick.AddListener(OnNextTeam);
        _lastTeam.onClick.AddListener(OnLastTeam);

        if (_friend!=null)
        {
            _friend.Init(new UIScrollView2.ItemUpdateDeleget(this.OnFirendItemUpdate));
            _friend.Reload(0);
        }

        if (_cup != null)
        {
           // _cup.Init(new UIScrollView2.ItemUpdateDeleget(this.OnCupItemUpdate));
           // _cup.Reload(0);
        }

        if(_league!=null)
        {
            _league.Init(new UIScrollView2.ItemUpdateDeleget(this.OnLeagueItemUpdate));
            _league.Reload(0);
        }

    }

    void OnClickEditTeam()
    {
        UIManager.Instance.Command(UIOperation.Show, UIModelName.UITeamEdit, UIManager.CanvasType.top,_team._data.id);
    }

    void OnNextTeam()
    {
        List<int> teams = _team.GetCurrentLeague().GetCurrentSeason()._teams;

        for(int i=0;i< teams.Count;i++)
        {
            int teamId = teams[i];

            if(teamId == _team._data.id)
            {
                UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Team, UIManager.CanvasType.normal, teams[(i + 1) % teams.Count]);
                break;
            }
           
        }
    }

    void OnLastTeam()
    {
        List<int> teams = _team.GetCurrentLeague().GetCurrentSeason()._teams;

        for (int i = 0; i < teams.Count; i++)
        {
            int teamId = teams[i];

            if (teamId == _team._data.id)
            {
                UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Team, UIManager.CanvasType.normal, teams[(i - 1) % teams.Count]);
                break;
            }

        }
    }

    bool OnFightHistoryUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _historyMatches.Count)
            return false;

        item.GetComponent<UICalenderDayMatchItem>().ShowMatch(_historyMatches[_historyMatches.Count - 1 - index]);
        return true;
    }

    void OnClickSchdule()
    {
        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Calendar, UIManager.CanvasType.normal);
    }

    void OnClickRecruit()
    {
        if (null == _team)
            return;

        UIManager.Instance.Command(UIOperation.ShowStack, UIModelName.Transfer, UIManager.CanvasType.normal);
    }

    bool OnPlayerItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (_team ==  null || index >= _team._data.members.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<Button>().onClick.RemoveAllListeners();
        item.GetComponent<Button>().OnClickWithAudio(AudioManager.Instance.PlayAudioEffectButtonEvent, AudioNameEnum.click1, delegate { OnClickPlayerItem(item); });
        item.GetComponent<UITeamMemberItem>().Show(GameManager.Instance._game.GetTeamMember(_team._data.members[index]));
        return true;
    }

    void OnClickPlayerItem(GameObject obj)
    {
        int index = int.Parse(obj.name);
        _players.SelectedIndex = index;
        UIManager.Instance.Command(UIOperation.Show, UIModelName.TeamMember, UIManager.CanvasType.normal, _team._data.members[index]);
    }

    bool OnLeagueItemUpdate(bool init, int index, GameObject item)
    {
        if (_team == null)
           return false;

        if (index >= _leagueRankData.Count)
            return false;

        item.GetComponent<UICompetitionTeamRankItem>().ShowRankData(index, _leagueRankData[index], null);
        return true;

    }

    bool OnFirendItemUpdate(bool init, int index, GameObject item)
    {
        if (_team == null)
            return false;

        if (index >= _friendMatches.Count)
            return false;

        item.GetComponent<UICompetitionScheduleItem>().ShowMatch(null, _friendMatches[index]);
        return true;
    }

    bool OnCupItemUpdate(bool init, int index, GameObject item)
    {
        if (_team == null)
            return false;

        if (index >= _team.GetLastFriendMatch().Count)
            return false;

        item.GetComponent<UIScheduleItem>().Show(_team.GetLastFriendMatch()[index]);
        return true;
    }

    void ShowTeamInfo()
    {
        _clubIcon.ShowIcon(_team.GetClub());
        EMCompetition cp = _team.GetCurrentLeague();
        _leagueIcon.Show(cp);

        if (_teamTypeIcon != null)
        {
            _teamTypeIcon.sprite = ResourceManager.FindSprite("UI/common", _team._data.game.ToString());
        }

        _founded.text = _team.GetClub()._data.founded;

        if (_nation != null)
        {
            _nation.sprite = ResourceManager.FindSprite("UI/nation", _team.GetClub()._data.nation.ToString());
        }

        if (_nationName != null)
        {
            _nationName.text = LuaManager.Instance.GetTable("CfgNation." + _team.GetClub()._data.nation.ToString())["name"].ToString();
        }

        if (_fans != null)
            _fans.text = _team._data.Followers.ToString();

        if (_points != null)
            _points.text = _team._data.points.ToString();
    }

    public void Show(EMTeam team)
    {
        _team = team;

        if(_team.IsPlayerTeam())
        {
            _btnSchdule.gameObject.SetActive(true);
            _btnRecruit.gameObject.SetActive(true);

            _coachNomber.text = GameManager.Instance._game._staffManager.coaches.Count.ToString() + "/" + GameManager.Instance._game._staffManager.MaxCoaches.ToString();

            _coach.Show();
            _coach.gameObject.SetActive(true);
            _teamMemberTitle.anchoredPosition = new Vector2(_teamMemberTitle.anchoredPosition.x, _teamMemberTitleY[0]);
            _teamMemberScroll.sizeDelta = new Vector2(_teamMemberScroll.sizeDelta.x, _teamMemberScrollHeight[0]);
        }
        else
        {
            _btnSchdule.gameObject.SetActive(false);
            _btnRecruit.gameObject.SetActive(false);

            _coach.gameObject.SetActive(false);
            _teamMemberTitle.anchoredPosition = new Vector2(_teamMemberTitle.anchoredPosition.x, _teamMemberTitleY[1]);
            _teamMemberScroll.sizeDelta = new Vector2(_teamMemberScroll.sizeDelta.x, _teamMemberScrollHeight[1]);
        }

        List<int> teams = _team.GetCurrentLeague().GetCurrentSeason()._teams;
        _lastTeam.interactable = true;
        _nextTeam.interactable = true;
        for (int i = 0; i < teams.Count; i++)
        {
            int teamId = teams[i];

            if (teamId == _team._data.id)
            {
                if(i==0)
                {
                    _lastTeam.interactable = false;
                }

                if(i== teams.Count-1)
                {
                    _nextTeam.interactable = false;
                }
            }

        }

        ShowTeamInfo();

        _players.Reload(_team._data.members.Count);
        _playerNombre.text  = _team._data.members.Count.ToString() + "/" + EMClub.GetPlayerNumber().ToString();

        _historyMatches = _team.GetPastRecordMatch();
        _fightHistory.Reload(_historyMatches.Count);

        if (_nextGame != null)
        {
            EMMatch match = _team.GetNextMatch();
            if (null != match)
            {
                _nextGame.ShowMatch(null, match);
                _nextGame.gameObject.SetActive(true);
                _noMatch.SetActive(false);
            }
            else
            {
                _nextGame.gameObject.SetActive(false);
                _noMatch.SetActive(true);
            }
        }

        if (_friend != null)
        {
            //_friendMatches = _team.GetLastFriendMatch();
            //_friend.Reload(_friendMatches.Count);
        }

        if (_cup != null)
        {
           
           // _cup.Reload(0);
        }

        if (_league != null)
        {
            //if(null != _team.GetCurrentLeague)

            _leagueRankData = _team.GetCurrentLeagueRankData();
            _league.Reload(_leagueRankData.Count);

            for(int i=0;i< _leagueRankData.Count;i++ )
            {
                if(  _leagueRankData[i].teamId == _team._data.id)
                {
                    _league.SetPosition(i+1);
                    break;
                }
            }
        }

        _cpIcon.Show(_team.GetCurrentLeague());
    }
}
