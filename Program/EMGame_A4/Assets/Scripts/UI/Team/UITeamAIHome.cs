using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;

public class UITeamAIHome : MonoBehaviour
{
    protected EMTeam _team;

    public Image _teamTypeIcon;
    public Text _founded;
    public Image _nation;
    public Text _nationName;
    public Text _fans;
    public Text _points;

    public UICompetitionScheduleItem _nextGame;

    public UIScrollView2 _players;
    public Text _playerNombre;

    public UIScrollView2 _league;
    public UIScrollView2 _cup;
    public UIScrollView2 _friend;
    public List<EMMatch> _friendMatches;
    public List<EMSeason.RankData> _leagueRankData;

    void Awake()
    {
        _players.Init(new UIScrollView2.ItemUpdateDeleget(this.OnPlayerItemUpdate));
        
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
        if (_teamTypeIcon != null)
        {
            _teamTypeIcon.sprite = ResourceManager.FindSprite("UI/common", _team._data.game.ToString());
        }

        _founded.text = _team._data.founded;

        if (_nation != null)
        {
            _nation.sprite = ResourceManager.FindSprite("UI/nation", _team._data.nation.ToString());
        }

        if (_nationName != null)
        {
            _nationName.text = LuaManager.Instance.GetTable("CfgNation." + _team._data.nation.ToString())["name"].ToString();
        }

        if (_fans != null)
            _fans.text = _team._data.Followers.ToString();

        if (_points != null)
            _points.text = _team._data.points.ToString();
    }

    public void Show(EMTeam team)
    {
        _team = team;

        ShowTeamInfo();

        _players.Reload(_team._data.members.Count);
        _playerNombre.text  = _team._data.members.Count.ToString() + "/" + EMClub.GetPlayerNumber().ToString();

        if (_nextGame != null)
        {
            _nextGame.ShowMatch(null,_team.GetNextMatch());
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
            _leagueRankData = _team.GetCurrentLeagueRankData();
            _league.Reload(_leagueRankData.Count);
        }
    }
}
