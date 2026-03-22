using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using XL.Game.Language;
using System.Linq;

public class UIPerGameOverviewFps : MonoBehaviour
{
    protected EMMatch _matchData;
    protected EMTeam _team1;
    protected EMTeam _team2;

    public UICompetitionScheduleItem _matchItem;
    public Text _noMatch;

    public UIScrollView2 _playerList1;
    public UIScrollView2 _playerList2;
    public UIPerGameOverviewFpsKeyPlayer _keyPlayer1;
    public UIPerGameOverviewFpsKeyPlayer _keyPlayer2;

    public UIScrollView2 _mediaPredication;
    public UIScrollViewLayoutGroup _maps;
    public UIScrollView2 _pastRecord;

    protected List<EMMatch> _matchRecord;
    protected List<EMMediaPredictionData> _mediaPreditionDatas;

    void Awake()
    {
        _playerList1.Init(new UIScrollView2.ItemUpdateDeleget(this.OnPlayer1ItemUpdate));
        _playerList2.Init(new UIScrollView2.ItemUpdateDeleget(this.OnPlayer2ItemUpdate));
        _pastRecord.Init(new UIScrollView2.ItemUpdateDeleget(this.OnPastRecordItemUpdate));
        _mediaPredication.Init(new UIScrollView2.ItemUpdateDeleget(this.OnMediaPredicationItemUpdate));
    }

    bool OnPlayer1ItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >=5 || index >= _team1.GetAllTeamMember().Count)
            return false;

        item.GetComponent<UITeamMemberItem>().Show(_team1.GetAllTeamMember()[index]);
        return true;
    }

    bool OnPlayer2ItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= 5 || index >= _team2.GetAllTeamMember().Count)
            return false;

        item.GetComponent<UITeamMemberItem>().Show(_team2.GetAllTeamMember()[index]);

        return true;
    }

    bool OnPastRecordItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _matchRecord.Count)
            return false;

        item.GetComponent<UICompetitionScheduleItem>().ShowMatch(null, _matchRecord[_matchRecord.Count - 1 - index]);

        return true;
    }

    bool OnMediaPredicationItemUpdate(bool init, int index, GameObject item)
    {
        if (init)
            return false;

        if (index >= _mediaPreditionDatas.Count)
            return false;

        item.GetComponent<UIMediaPredictionItem>().Show(_mediaPreditionDatas[index]);

        return true;
    }

    bool OnMapItemUpdate(int index, GameObject item)
    {
        if (index >= GameManager.Instance._game.FpsMapDatasList.Count)
            return false;

        item.name = index.ToString();
        item.GetComponent<UITeamTacticFPSNewMapItem>().Show(index, GameManager.Instance._game.FpsMapDatasList[index]);
        return false;
    }


    public void Show(EMMatch matchData)
    {
        if (matchData == null || matchData.Team1 == null || matchData.Team2 == null)
        {
            for (int i = 0; i < this.transform.childCount; i++)
            {
                this.transform.GetChild(i).gameObject.SetActive(false);
            }
            _noMatch.gameObject.SetActive(true);
            return;
        }
        else
        {
            for (int i = 0; i < this.transform.childCount; i++)
            {
                this.transform.GetChild(i).gameObject.SetActive(true);
            }
            _noMatch.gameObject.SetActive(false);
        }

        _matchData = matchData;
        _matchItem.ShowMatch(null, matchData);

        if(_matchData.Team1.GetClub()._data.id == GameManager.Instance._game.GetPlayerClub()._data.id)
        {
            _team1 = _matchData.Team1;
            _team2 = _matchData.Team2;
        }
        else
        {
            _team2 = _matchData.Team1;
            _team1 = _matchData.Team2;
        }

        _playerList1.Reload(_team1.GetAllTeamMember().Count);
        _playerList2.Reload(_team2.GetAllTeamMember().Count);
        _keyPlayer1.Show(_team1);
        _keyPlayer2.Show(_team2);

        _mediaPreditionDatas = EMMediaPrediction.Instance.GetMediaPrediction(_matchData);
        _mediaPredication.Reload(_mediaPreditionDatas.Count);

        _matchRecord = _team1.GetPastRecordMatch();
        _matchRecord = _matchRecord.Where(n => n.Team2Id == _matchData.Team2Id).ToList();
        _pastRecord.Reload(_matchRecord.Count);

        _maps.Init(new UIScrollViewLayoutGroup.ItemUpdateDeleget(OnMapItemUpdate), GameManager.Instance._game.FpsMapDatasList.Count);
        _maps.SelectedIndex = -1;
    }
}
